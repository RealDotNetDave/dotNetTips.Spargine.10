## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark.OrderWithComparer()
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
       mov       rax,29F7DC01F90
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
       mov       rcx,29F7DC01FA0
       test      rdx,rdx
       cmove     rdx,[rcx]
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,[rdi+60]
       call      qword ptr [7FFC89CD7D08]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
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
       mov       rcx,29F7DC01F90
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
       vmovups   ymm0,[7FFC89DD0780]
       lea       rax,[rdx-20]
       nop
M00_L03:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,[7FFC89DD07A0]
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
       mov       rax,29F7DC01FA0
       cmp       rcx,[rax]
       je        near ptr M00_L22
M00_L06:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D0E4E0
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
       call      qword ptr [7FFC89A0D080]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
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
       call      qword ptr [7FFC896857A0]; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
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
       call      qword ptr [7FFC896857A0]; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       edi
       cmp       edi,r15d
       jl        short M00_L12
       jmp       short M00_L10
M00_L13:
       mov       ecx,11
       call      qword ptr [7FFC898AC6F0]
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
       call      qword ptr [7FFC896857A0]; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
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
       mov       r8,7FFC89CD8DB0
       call      qword ptr [7FFC89686BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       r13,[rsp+28]
       jmp       near ptr M00_L07
M00_L23:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+30],rax
       mov       rcx,rax
       mov       rdx,r13
       mov       r8,7FFC89CD8DC8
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
; Total bytes of code 1313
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
       jne       near ptr M01_L32
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89CD7D08]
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
M01_L02:
       mov       rsi,rax
       mov       r12d,edi
       mov       rax,[rsp+60]
       cmp       [rsi],rax
       jne       near ptr M01_L27
       mov       rcx,rsi
       mov       r8,[rcx+8]
       mov       [rsp+38],r8
       mov       rdx,29F7DC01F90
       cmp       r8,[rdx]
       jne       near ptr M01_L23
       lea       rcx,[rcx+20]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
M01_L03:
       mov       rcx,[rsi+18]
       test      rcx,rcx
       jne       near ptr M01_L26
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
       vmovups   ymm0,[7FFC89DD01C0]
       lea       rdx,[r8-20]
M01_L05:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,[7FFC89DD01E0]
       add       rcx,20
       cmp       rcx,rdx
       jbe       short M01_L05
       vmovd     edx,xmm0
M01_L06:
       cmp       rcx,r8
       jb        near ptr M01_L28
M01_L07:
       mov       rbp,[rsp+60]
       cmp       [rsi],rbp
       jne       near ptr M01_L31
       cmp       qword ptr [rsi+18],0
       jne       short M01_L08
       mov       rcx,[rsi+10]
       mov       rdx,29F7DC01FA0
       cmp       rcx,[rdx]
       je        near ptr M01_L29
M01_L08:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rsi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D0E4E0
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
       call      qword ptr [7FFC89A0D080]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M01_L10:
       xor       ebp,ebp
       test      r13d,r13d
       jle       short M01_L12
       cmp       edi,r13d
       jl        near ptr M01_L20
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
       call      qword ptr [7FFC896857A0]; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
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
       jne       near ptr M01_L33
M01_L15:
       test      rsi,rsi
       je        near ptr M01_L40
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L34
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
       jbe       short M01_L17
       mov       rcx,rax
       call      qword ptr [7FFC89C4F6D8]
       jmp       short M01_L18
M01_L17:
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
       call      qword ptr [7FFC896857A0]; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       ebp
       cmp       ebp,r13d
       jl        short M01_L20
       jmp       near ptr M01_L12
M01_L21:
       mov       rax,rbx
       jmp       near ptr M01_L13
M01_L22:
       mov       rcx,[rsi+68]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rsi,rax
       mov       rax,rsi
       jmp       near ptr M01_L02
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
       call      qword ptr [7FFC896857A0]; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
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
       jmp       near ptr M01_L03
M01_L26:
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L04
M01_L27:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r8d,r12d
       mov       r10,[rsi]
       mov       r10,[r10+40]
       call      qword ptr [r10+20]
       jmp       near ptr M01_L04
M01_L28:
       lea       r10d,[rdx+1]
       mov       [rcx],edx
       add       rcx,4
       cmp       rcx,r8
       mov       edx,r10d
       jb        short M01_L28
       jmp       near ptr M01_L07
M01_L29:
       cmp       byte ptr [rsi+28],0
       jne       short M01_L30
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89CD8DB0
       call      qword ptr [7FFC89686BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       jmp       near ptr M01_L09
M01_L30:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89CD8DC8
       call      qword ptr [7FFC89686BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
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
       jmp       near ptr M01_L15
M01_L34:
       mov       rcx,rsi
       mov       r11,7FFC895D0AD0
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L16
M01_L35:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L18
M01_L36:
       mov       rcx,rax
       call      qword ptr [7FFC89685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L18
M01_L37:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89CD7558]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L18
M01_L38:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895D0AD8
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L18
M01_L39:
       mov       rax,2E012A17140
       jmp       near ptr M01_L19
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
       jmp       qword ptr [7FFC89CDC900]
M01_L41:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1727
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
       mov       r9,29F7DC00A10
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
       call      qword ptr [7FFC89A0D0B0]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].IntroSort(System.Span`1<Int32>, Int32, System.Comparison`1<Int32>)
       nop
M03_L00:
       add       rsp,30
       pop       rbp
       ret
       sub       rsp,28
       mov       rcx,[rbp+18]
       call      qword ptr [7FFC89D6E880]
       lea       rax,[M03_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D6E898]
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
       jmp       qword ptr [7FFC89C4F6D8]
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
       call      qword ptr [7FFC89C4F660]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark.OrderByWithoutComparer()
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
       mov       rcx,1978A801F98
       mov       rsi,[rcx]
       test      rsi,rsi
       je        near ptr M00_L18
M00_L00:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rax,1978A800068
       mov       rbp,[rax]
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rdi+8],eax
       lea       rcx,[rdi+60]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       test      rbx,rbx
       je        near ptr M00_L19
       xor       ecx,ecx
       mov       [rdi+68],rcx
       lea       rcx,[rdi+70]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rbp
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,[rdi+60]
       call      qword ptr [7FFC89D277C8]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       rbx,rax
       mov       esi,[rbx+8]
       cmp       esi,1
       jle       near ptr M00_L20
       mov       edx,esi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rdi+78]
       mov       rcx,1978A800A08
       cmp       r13,[rcx]
       je        near ptr M00_L21
M00_L01:
       mov       r12,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       mov       rcx,r12
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+40],rax
       mov       rdx,[rdi+70]
       movzx     r8d,byte ptr [rdi+90]
       mov       [rsp+0B4],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+40]
       lea       rcx,[rax+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13,[rsp+40]
       mov       ecx,[rsp+0B4]
       mov       [r13+28],cl
       xor       ecx,ecx
       mov       [r13+18],rcx
       mov       rax,r13
       cmp       qword ptr [rdi+68],0
       jne       near ptr M00_L22
M00_L02:
       mov       rdi,rax
       mov       r13d,esi
       cmp       [rdi],r12
       jne       near ptr M00_L26
       mov       rax,[rdi+8]
       mov       [rsp+30],rax
       mov       rdx,1978A801F78
       cmp       rax,[rdx]
       je        near ptr M00_L24
       mov       edx,r13d
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+28],rax
       xor       r10d,r10d
       mov       r9,[rsp+30]
       test      r9,r9
       je        near ptr M00_L05
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r9+18],rdx
       jne       short M00_L05
M00_L03:
       mov       edx,r10d
       imul      rdx,50
       lea       r9,[rbx+rdx+10]
       mov       r8,[r9+28]
       vmovdqu   ymm0,ymmword ptr [r9]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [r9+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [r9+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       [rsp+0B0],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+0B0]
       inc       r10d
       cmp       esi,r10d
       jle       near ptr M00_L07
       mov       rax,[rsp+28]
       jmp       short M00_L03
M00_L04:
       mov       rax,[rsp+28]
M00_L05:
       cmp       r10d,esi
       jae       near ptr M00_L29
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
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r9+18],rdx
       jne       near ptr M00_L23
M00_L06:
       mov       edx,[rsp+0B0]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       esi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+30]
       jg        near ptr M00_L04
M00_L07:
       lea       rcx,[rdi+20]
       mov       rdx,[rsp+28]
       call      CORINFO_HELP_ASSIGN_REF
M00_L08:
       mov       rcx,[rdi+18]
       test      rcx,rcx
       jne       near ptr M00_L25
M00_L09:
       mov       edx,r13d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+38],rax
       lea       rcx,[rax+10]
       xor       edx,edx
       mov       r8d,r13d
       lea       r8,[rcx+r8*4]
       cmp       r13d,8
       jl        short M00_L11
       vmovups   ymm0,[7FFC89E1C100]
       lea       rdx,[r8-20]
M00_L10:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,[7FFC89E1C120]
       add       rcx,20
       cmp       rcx,rdx
       jbe       short M00_L10
       vmovd     edx,xmm0
M00_L11:
       cmp       rcx,r8
       jb        near ptr M00_L27
M00_L12:
       cmp       [rdi],r12
       jne       near ptr M00_L28
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rcx,rdi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D60C80
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+58],rax
       lea       rcx,[r12+8]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,[rsp+58]
       mov       [r12+18],rdi
       mov       rdi,[rsp+38]
       lea       rcx,[rdi+10]
       mov       [rsp+48],rcx
       mov       [rsp+50],r13d
       lea       rcx,[rsp+48]
       mov       rdx,r12
       call      qword ptr [7FFC89A4C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M00_L13:
       xor       r13d,r13d
       test      r15d,r15d
       jle       short M00_L15
       cmp       esi,r15d
       jl        short M00_L17
       xor       r13d,r13d
M00_L14:
       imul      rcx,r13,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r12d,[rdi+r13+10]
       cmp       r12d,esi
       jae       near ptr M00_L29
       mov       edx,r12d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       r13,4
       dec       r15d
       jne       short M00_L14
M00_L15:
       mov       rax,rbp
M00_L16:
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
M00_L17:
       mov       ecx,r13d
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       r13d,esi
       jae       near ptr M00_L29
       mov       edx,r13d
       mov       r12d,[rdi+rdx*4+10]
       cmp       r12d,esi
       jae       near ptr M00_L29
       mov       edx,r12d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       r13d
       cmp       r13d,r15d
       jl        short M00_L17
       jmp       short M00_L15
M00_L18:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,1978A801F90
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC896C6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1978A801F98
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L19:
       mov       ecx,11
       call      qword ptr [7FFC898E7E58]
       int       3
M00_L20:
       mov       rax,rbx
       jmp       near ptr M00_L16
M00_L21:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       call      qword ptr [7FFC898E5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,r13
       xor       r8d,r8d
       call      qword ptr [7FFC89A4C1F8]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M00_L01
M00_L22:
       mov       rcx,[rdi+68]
       mov       rdx,r13
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rdi,rax
       mov       rax,rdi
       jmp       near ptr M00_L02
M00_L23:
       mov       [rsp+88],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+28]
       jmp       near ptr M00_L06
M00_L24:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896C58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[rdi+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L08
M00_L25:
       mov       rdx,rbx
       mov       r8d,r13d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L09
M00_L26:
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,r13d
       mov       rax,[rdi]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L09
M00_L27:
       lea       r10d,[rdx+1]
       mov       [rcx],edx
       add       rcx,4
       cmp       rcx,r8
       mov       edx,r10d
       jb        short M00_L27
       jmp       near ptr M00_L12
M00_L28:
       mov       rax,[rsp+38]
       lea       r9d,[r13-1]
       mov       rcx,rdi
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[rdi]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       rdi,[rsp+38]
       jmp       near ptr M00_L13
M00_L29:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1466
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
       je        short M01_L01
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rdx
       je        short M01_L01
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
M01_L01:
       test      rsi,rsi
       je        near ptr M01_L15
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M01_L32
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89D277C8]
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M01_L23
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rsi+78]
       mov       rcx,1978A800A08
       cmp       r13,[rcx]
       je        near ptr M01_L24
M01_L02:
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
       jne       near ptr M01_L25
M01_L03:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M01_L29
       mov       r12,r13
       mov       rax,[r12+8]
       mov       [rsp+40],rax
       mov       rdx,1978A801F78
       cmp       rax,[rdx]
       je        near ptr M01_L27
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r12,rax
       xor       eax,eax
       mov       r10,[rsp+40]
       test      r10,r10
       je        near ptr M01_L20
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r10+18],rdx
       jne       near ptr M01_L20
M01_L04:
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
       jg        short M01_L04
M01_L05:
       lea       rcx,[r13+20]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
M01_L06:
       mov       rcx,[r13+18]
       test      rcx,rcx
       jne       near ptr M01_L28
M01_L07:
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,esi
       lea       rdx,[rcx+rdx*4]
       cmp       esi,8
       jl        short M01_L09
       vmovups   ymm0,[7FFC89E1BAC0]
       lea       rax,[rdx-20]
       nop       word ptr [rax+rax]
M01_L08:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,[7FFC89E1BAE0]
       add       rcx,20
       cmp       rcx,rax
       jbe       short M01_L08
       vmovd     eax,xmm0
M01_L09:
       cmp       rcx,rdx
       jb        near ptr M01_L30
M01_L10:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M01_L31
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D60C80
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
       call      qword ptr [7FFC89A4C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M01_L11:
       xor       esi,esi
       test      r15d,r15d
       jle       short M01_L13
       cmp       edi,r15d
       jl        near ptr M01_L22
       xor       esi,esi
M01_L12:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M01_L42
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rsi,4
       dec       r15d
       jne       short M01_L12
M01_L13:
       mov       rax,rbp
M01_L14:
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
M01_L20:
       cmp       eax,edi
       jae       near ptr M01_L42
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
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r10+18],rdx
       jne       near ptr M01_L26
M01_L21:
       mov       edx,[rsp+0B0]
       mov       rcx,r12
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       eax,ecx
       mov       r10,[rsp+40]
       jg        short M01_L20
       jmp       near ptr M01_L05
M01_L22:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M01_L42
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M01_L42
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       esi
       cmp       esi,r15d
       jl        short M01_L22
       jmp       near ptr M01_L13
M01_L23:
       mov       rax,rbx
       jmp       near ptr M01_L14
M01_L24:
       mov       rcx,offset MT_System.CultureAwareComparer
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       call      qword ptr [7FFC898E5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+30]
       mov       rdx,rax
       mov       rcx,r13
       xor       r8d,r8d
       call      qword ptr [7FFC89A4C1F8]; System.CultureAwareComparer..ctor(System.Globalization.CompareInfo, System.Globalization.CompareOptions)
       jmp       near ptr M01_L02
M01_L25:
       mov       rcx,[rsi+68]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M01_L03
M01_L26:
       mov       [rsp+88],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r10+8]
       call      qword ptr [r10+18]
       mov       r8,rax
       jmp       near ptr M01_L21
M01_L27:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896C58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[r12+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M01_L06
M01_L28:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L07
M01_L29:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L07
M01_L30:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M01_L30
       jmp       near ptr M01_L10
M01_L31:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M01_L11
M01_L32:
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
M01_L33:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M01_L16
M01_L34:
       mov       rcx,rsi
       mov       r11,7FFC89610988
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L17
M01_L35:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L18
M01_L36:
       mov       rcx,rax
       call      qword ptr [7FFC89C8ECA0]
       jmp       near ptr M01_L18
M01_L37:
       mov       rcx,rax
       call      qword ptr [7FFC896C5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L18
M01_L38:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89D27048]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L18
M01_L39:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC89610990
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L18
M01_L40:
       mov       rax,1D81F957140
       jmp       near ptr M01_L19
M01_L41:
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
       jmp       qword ptr [7FFC89D2C3C0]
M01_L42:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1767
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+28]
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
       call      qword ptr [7FFC89DA56F8]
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
       mov       r9,1978A800A10
       mov       r9,[r9]
       mov       r9,[r9+8]
       movsxd    r11,r10d
       mov       rbx,9E3779B97F4A7C15
       imul      r11,rbx
       movzx     ebx,byte ptr [r9+10]
       shrx      r11,r11,rbx
       xor       ebx,ebx
M04_L00:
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
       jne       short M04_L01
       mov       rbp,rax
       sub       rbp,r14
       mov       r14,rdx
       sub       r14,r15
       or        rbp,r14
       mov       r14,r8
       sub       r14,r13
       or        rbp,r14
       jne       short M04_L01
       mov       rax,[rsi+28]
       and       edi,0FFFFFFFE
       cmp       edi,[rsi]
       jne       short M04_L02
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M04_L01:
       test      edi,edi
       je        short M04_L02
       inc       ebx
       add       r11d,ebx
       mov       esi,[r9+8]
       add       esi,0FFFFFFFE
       and       r11d,esi
       cmp       ebx,8
       jl        short M04_L00
M04_L02:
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
       jle       short M05_L00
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
M05_L00:
       add       rsp,30
       pop       rbp
       ret
       sub       rsp,28
       mov       rcx,[rbp+18]
       call      qword ptr [7FFC89DA7D50]
       lea       rax,[M05_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89DA7D68]
       lea       rax,[M05_L00]
       add       rsp,28
       ret
; Total bytes of code 133
```
```assembly
; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       sub       rsp,28
       cmp       r8,4000
       ja        short M06_L02
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M06_L01
M06_L00:
       add       rsp,28
       ret
M06_L01:
       call      CORINFO_HELP_POLL_GC
       jmp       short M06_L00
M06_L02:
       add       rsp,28
       jmp       qword ptr [7FFC89C8ECA0]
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
       je        short M07_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M07_L00:
       call      qword ptr [7FFC89DA7990]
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
       jle       short M08_L03
       mov       rcx,[rcx+240]
       mov       rax,[rcx+10]
       test      rax,rax
       je        short M08_L03
M08_L00:
       mov       rbx,[rax+10]
       test      rbx,rbx
       je        short M08_L02
M08_L01:
       mov       rcx,7FFC89DE38A0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
M08_L02:
       mov       rcx,1978A800110
       mov       rbx,[rcx]
       test      rbx,rbx
       jne       short M08_L05
       mov       rcx,1978A8000F0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        short M08_L04
       mov       rcx,7FFC89DE38A8
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M08_L01
M08_L03:
       mov       ecx,2
       call      qword ptr [7FFC89DA7078]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M08_L00
M08_L04:
       mov       rcx,7FFC89DE38A4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFC89DE38A0
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFC898E5E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
M08_L05:
       mov       rcx,7FFC89DE38AC
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M08_L01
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
       jne       short M09_L00
       mov       [rbx+10],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M09_L00:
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
       je        near ptr M10_L05
       mov       rcx,[rbx]
       cmp       rcx,rsi
       je        near ptr M10_L04
       mov       rax,1978A800038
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
       mov       rcx,7FFC89E025CC
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFC896C6340]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny_NoCacheLookup(Void*, System.Object)
M10_L03:
       cmp       r9d,[r10]
       jne       short M10_L02
       cmp       r11d,1
       jne       short M10_L02
       mov       rcx,7FFC89E025C0
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M10_L05
M10_L04:
       mov       rcx,7FFC89E025C8
       call      CORINFO_HELP_COUNTPROFILE32
M10_L05:
       mov       rcx,7FFC89E025C4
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
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark.OrderWithComparer()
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
       mov       rax,2A7AE801F78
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
       mov       rcx,2A7AE801F88
       test      rdx,rdx
       cmove     rdx,[rcx]
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,[rdi+60]
       call      qword ptr [7FFC89CE77E0]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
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
       mov       rcx,2A7AE801F78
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
       vmovups   ymm0,[7FFC89DDB9E0]
       vbroadcastss ymm1,dword ptr [7FFC89DDBA00]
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
       mov       rax,2A7AE801F88
       cmp       rcx,[rax]
       je        near ptr M00_L22
M00_L06:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D10688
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
       mov       r8,7FFC89CE8888
       call      qword ptr [7FFC89686BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       r13,[rsp+28]
       jmp       near ptr M00_L07
M00_L23:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+30],rax
       mov       rcx,rax
       mov       rdx,r13
       mov       r8,7FFC89CE88A0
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
       call      qword ptr [7FFC89CE77E0]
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
       mov       rdx,2A7AE801F78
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
       vmovups   ymm0,[7FFC89DDB440]
       vbroadcastss ymm1,dword ptr [7FFC89DDB460]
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
       mov       rdx,2A7AE801F88
       cmp       rcx,[rdx]
       je        near ptr M01_L28
M01_L08:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rsi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D10688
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
       mov       r8,7FFC89CE8888
       call      qword ptr [7FFC89686BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       jmp       near ptr M01_L09
M01_L29:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89CE88A0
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
       mov       edi,eax
       jmp       near ptr M01_L16
M01_L34:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L17
M01_L35:
       call      qword ptr [7FFC89C4F138]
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
       mov       rax,2E843647140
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
       jmp       qword ptr [7FFC89CEC3D8]
M01_L41:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1731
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
       mov       r9,2A7AE800A10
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
       call      qword ptr [7FFC89D67D50]
       lea       rax,[M03_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D67D68]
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
       jmp       qword ptr [7FFC89C4F138]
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
       call      qword ptr [7FFC89D67990]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark.OrderByWithoutComparer()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0A8
       xor       eax,eax
       mov       [rsp+38],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+40],ymm4
       vmovdqu   ymmword ptr [rsp+60],ymm4
       vmovdqu   ymmword ptr [rsp+80],ymm4
       mov       rbx,[rcx+1B8]
       mov       rcx,211DA801F98
       mov       rsi,[rcx]
       test      rsi,rsi
       je        near ptr M00_L18
M00_L00:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rax,211DA800068
       mov       rbp,[rax]
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rdi+8],eax
       lea       rcx,[rdi+60]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       test      rbx,rbx
       je        near ptr M00_L19
       xor       ecx,ecx
       mov       [rdi+68],rcx
       lea       rcx,[rdi+70]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rbp
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,[rdi+60]
       call      qword ptr [7FFC89D177E0]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       rbx,rax
       mov       esi,[rbx+8]
       cmp       esi,1
       jle       near ptr M00_L20
       mov       edx,esi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rdi+78]
       mov       rcx,211DA800A08
       cmp       r13,[rcx]
       je        near ptr M00_L21
M00_L01:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rdx,[rdi+70]
       movzx     eax,byte ptr [rdi+90]
       mov       [rsp+0A4],eax
       lea       rcx,[r12+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r12+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13d,[rsp+0A4]
       mov       [r12+28],r13b
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       r13,r12
       cmp       qword ptr [rdi+68],0
       jne       near ptr M00_L22
M00_L02:
       mov       edi,esi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M00_L26
       mov       r12,[r13+8]
       mov       rdx,211DA801F78
       cmp       r12,[rdx]
       je        near ptr M00_L24
       mov       edx,edi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+30],rax
       xor       r10d,r10d
       test      r12,r12
       je        near ptr M00_L05
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       short M00_L05
       nop       dword ptr [rax]
M00_L03:
       mov       edx,r10d
       imul      rdx,50
       lea       r12,[rbx+rdx+10]
       mov       r8,[r12+28]
       vmovdqu   ymm0,ymmword ptr [r12]
       vmovdqu   ymmword ptr [rsp+50],ymm0
       vmovdqu   ymm0,ymmword ptr [r12+20]
       vmovdqu   ymmword ptr [rsp+70],ymm0
       vmovdqu   xmm0,xmmword ptr [r12+40]
       vmovdqu   xmmword ptr [rsp+90],xmm0
       mov       [rsp+0A0],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r12d,[rsp+0A0]
       inc       r12d
       cmp       esi,r12d
       mov       r10d,r12d
       jle       near ptr M00_L07
       mov       rax,[rsp+30]
       jmp       short M00_L03
       nop       dword ptr [rax]
M00_L04:
       mov       rax,[rsp+30]
M00_L05:
       cmp       r10d,esi
       jae       near ptr M00_L29
       mov       [rsp+0A0],r10d
       mov       edx,r10d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+28]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+50],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+70],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+90],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M00_L23
M00_L06:
       mov       edx,[rsp+0A0]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0A0]
       inc       ecx
       cmp       esi,ecx
       mov       r10d,ecx
       jg        short M00_L04
M00_L07:
       lea       rcx,[r13+20]
       mov       rdx,[rsp+30]
       call      CORINFO_HELP_ASSIGN_REF
M00_L08:
       mov       rcx,[r13+18]
       test      rcx,rcx
       jne       near ptr M00_L25
M00_L09:
       mov       edx,edi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,edi
       lea       rdx,[rcx+rdx*4]
       cmp       edi,8
       jl        short M00_L11
       vmovups   ymm0,[7FFC89E0BAE0]
       vbroadcastss ymm1,dword ptr [7FFC89E0BB00]
       lea       rax,[rdx-20]
M00_L10:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M00_L10
       vmovd     eax,xmm0
M00_L11:
       cmp       rcx,rdx
       jb        near ptr M00_L27
M00_L12:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M00_L28
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+28],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D40688
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+48],rax
       mov       r8,[rsp+28]
       lea       rcx,[r8+8]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13,[rsp+28]
       mov       rcx,[rsp+48]
       mov       [r13+18],rcx
       lea       rcx,[r12+10]
       mov       [rsp+38],rcx
       mov       [rsp+40],edi
       lea       rcx,[rsp+38]
       mov       rdx,r13
       call      qword ptr [7FFC89A3C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M00_L13:
       xor       edi,edi
       test      r15d,r15d
       jle       short M00_L15
       cmp       esi,r15d
       jl        short M00_L17
       xor       edi,edi
M00_L14:
       imul      rcx,rdi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rdi+10]
       cmp       r13d,esi
       jae       near ptr M00_L29
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rdi,4
       dec       r15d
       jne       short M00_L14
M00_L15:
       mov       rax,rbp
M00_L16:
       vzeroupper
       add       rsp,0A8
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
       mov       ecx,edi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       edi,esi
       jae       near ptr M00_L29
       mov       edx,edi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,esi
       jae       near ptr M00_L29
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       edi
       cmp       edi,r15d
       jl        short M00_L17
       jmp       short M00_L15
M00_L18:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,211DA801F90
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,211DA801F98
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L19:
       mov       ecx,11
       call      qword ptr [7FFC898D7E58]
       int       3
M00_L20:
       mov       rax,rbx
       jmp       near ptr M00_L16
M00_L21:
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
       jmp       near ptr M00_L01
M00_L22:
       mov       rcx,[rdi+68]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M00_L02
M00_L23:
       mov       [rsp+78],r8
       lea       rdx,[rsp+50]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r8,rax
       mov       rax,[rsp+30]
       jmp       near ptr M00_L06
M00_L24:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896B58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[r13+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L08
M00_L25:
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L09
M00_L26:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L09
M00_L27:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M00_L27
       jmp       near ptr M00_L12
M00_L28:
       lea       r9d,[rdi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M00_L13
M00_L29:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1450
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
       je        short M01_L01
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rdx
       je        short M01_L01
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
M01_L01:
       test      rsi,rsi
       je        near ptr M01_L15
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M01_L32
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89D177E0]
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M01_L23
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rsi+78]
       mov       rcx,211DA800A08
       cmp       r13,[rcx]
       je        near ptr M01_L24
M01_L02:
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
       jne       near ptr M01_L25
M01_L03:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M01_L29
       mov       r12,r13
       mov       rax,[r12+8]
       mov       [rsp+40],rax
       mov       rdx,211DA801F78
       cmp       rax,[rdx]
       je        near ptr M01_L27
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r12,rax
       xor       eax,eax
       mov       r10,[rsp+40]
       test      r10,r10
       je        near ptr M01_L20
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r10+18],rdx
       jne       near ptr M01_L20
M01_L04:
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
       jg        short M01_L04
M01_L05:
       lea       rcx,[r13+20]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
M01_L06:
       mov       rcx,[r13+18]
       test      rcx,rcx
       jne       near ptr M01_L28
M01_L07:
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,esi
       lea       rdx,[rcx+rdx*4]
       cmp       esi,8
       jl        short M01_L09
       vmovups   ymm0,[7FFC89E0B0C0]
       vbroadcastss ymm1,dword ptr [7FFC89E0B0E0]
       lea       rax,[rdx-20]
M01_L08:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M01_L08
       vmovd     eax,xmm0
M01_L09:
       cmp       rcx,rdx
       jb        near ptr M01_L30
M01_L10:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M01_L31
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D40688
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
M01_L11:
       xor       esi,esi
       test      r15d,r15d
       jle       short M01_L13
       cmp       edi,r15d
       jl        near ptr M01_L22
       xor       esi,esi
M01_L12:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M01_L42
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rsi,4
       dec       r15d
       jne       short M01_L12
M01_L13:
       mov       rax,rbp
M01_L14:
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
M01_L20:
       cmp       eax,edi
       jae       near ptr M01_L42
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
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r10+18],rdx
       jne       near ptr M01_L26
M01_L21:
       mov       edx,[rsp+0B0]
       mov       rcx,r12
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       eax,ecx
       mov       r10,[rsp+40]
       jg        short M01_L20
       jmp       near ptr M01_L05
M01_L22:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M01_L42
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M01_L42
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       esi
       cmp       esi,r15d
       jl        short M01_L22
       jmp       near ptr M01_L13
M01_L23:
       mov       rax,rbx
       jmp       near ptr M01_L14
M01_L24:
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
       jmp       near ptr M01_L02
M01_L25:
       mov       rcx,[rsi+68]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M01_L03
M01_L26:
       mov       [rsp+88],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r10+8]
       call      qword ptr [r10+18]
       mov       r8,rax
       jmp       near ptr M01_L21
M01_L27:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896B58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[r12+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M01_L06
M01_L28:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L07
M01_L29:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L07
M01_L30:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M01_L30
       jmp       near ptr M01_L10
M01_L31:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M01_L11
M01_L32:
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
M01_L33:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M01_L16
M01_L34:
       mov       rcx,rsi
       mov       r11,7FFC89600988
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L17
M01_L35:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L18
M01_L36:
       mov       rcx,rax
       call      qword ptr [7FFC89C7F138]
       jmp       near ptr M01_L18
M01_L37:
       mov       rcx,rax
       call      qword ptr [7FFC896B5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L18
M01_L38:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89D17078]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L18
M01_L39:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC89600990
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L18
M01_L40:
       mov       rax,2526F717140
       jmp       near ptr M01_L19
M01_L41:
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
M01_L42:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1763
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+28]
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
       call      qword ptr [7FFC89D95758]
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
       mov       r9,211DA800A10
       mov       r9,[r9]
       mov       r9,[r9+8]
       movsxd    r11,r10d
       mov       rbx,9E3779B97F4A7C15
       imul      r11,rbx
       movzx     ebx,byte ptr [r9+10]
       shrx      r11,r11,rbx
       xor       ebx,ebx
M04_L00:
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
       jne       short M04_L01
       mov       rbp,rax
       sub       rbp,r14
       mov       r14,rdx
       sub       r14,r15
       or        rbp,r14
       mov       r14,r8
       sub       r14,r13
       or        rbp,r14
       jne       short M04_L01
       mov       rax,[rsi+28]
       and       edi,0FFFFFFFE
       cmp       edi,[rsi]
       jne       short M04_L02
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M04_L01:
       test      edi,edi
       je        short M04_L02
       inc       ebx
       add       r11d,ebx
       mov       esi,[r9+8]
       add       esi,0FFFFFFFE
       and       r11d,esi
       cmp       ebx,8
       jl        short M04_L00
M04_L02:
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
       jle       short M05_L00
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
M05_L00:
       add       rsp,30
       pop       rbp
       ret
       sub       rsp,28
       mov       rcx,[rbp+18]
       call      qword ptr [7FFC89D97D50]
       lea       rax,[M05_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D97D68]
       lea       rax,[M05_L00]
       add       rsp,28
       ret
; Total bytes of code 133
```
```assembly
; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       sub       rsp,28
       cmp       r8,4000
       ja        short M06_L02
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M06_L01
M06_L00:
       add       rsp,28
       ret
M06_L01:
       call      CORINFO_HELP_POLL_GC
       jmp       short M06_L00
M06_L02:
       add       rsp,28
       jmp       qword ptr [7FFC89C7F138]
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
       je        short M07_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M07_L00:
       call      qword ptr [7FFC89D97990]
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
       jle       short M08_L03
       mov       rcx,[rcx+240]
       mov       rax,[rcx+10]
       test      rax,rax
       je        short M08_L03
M08_L00:
       mov       rbx,[rax+10]
       test      rbx,rbx
       je        short M08_L02
M08_L01:
       mov       rcx,7FFC89DD3118
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
M08_L02:
       mov       rcx,211DA800110
       mov       rbx,[rcx]
       test      rbx,rbx
       jne       short M08_L05
       mov       rcx,211DA8000F0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        short M08_L04
       mov       rcx,7FFC89DD3120
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M08_L01
M08_L03:
       mov       ecx,2
       call      qword ptr [7FFC89D97090]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M08_L00
M08_L04:
       mov       rcx,7FFC89DD311C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFC89DD3118
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFC898D5E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
M08_L05:
       mov       rcx,7FFC89DD3124
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M08_L01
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
       jne       short M09_L00
       mov       [rbx+10],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M09_L00:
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
       je        near ptr M10_L05
       mov       rcx,[rbx]
       cmp       rcx,rsi
       je        near ptr M10_L04
       mov       rax,211DA800038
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
       mov       rcx,7FFC89DF20EC
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFC896B6340]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny_NoCacheLookup(Void*, System.Object)
M10_L03:
       cmp       r9d,[r10]
       jne       short M10_L02
       cmp       r11d,1
       jne       short M10_L02
       mov       rcx,7FFC89DF20E0
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M10_L05
M10_L04:
       mov       rcx,7FFC89DF20E8
       call      CORINFO_HELP_COUNTPROFILE32
M10_L05:
       mov       rcx,7FFC89DF20E4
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
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark.OrderWithComparer()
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
       mov       rax,1C9BE001F78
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
       mov       rcx,1C9BE001F88
       test      rdx,rdx
       cmove     rdx,[rcx]
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,[rdi+60]
       call      qword ptr [7FFC89D17810]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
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
       mov       rcx,1C9BE001F78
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
       vmovups   ymm0,[7FFC89E0BD60]
       vbroadcastss ymm1,dword ptr [7FFC89E0BD80]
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
       mov       rax,1C9BE001F88
       cmp       rcx,[rax]
       je        near ptr M00_L22
M00_L06:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D40238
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
       call      qword ptr [7FFC898D7E58]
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
       mov       r8,7FFC89D188B8
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       r13,[rsp+28]
       jmp       near ptr M00_L07
M00_L23:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+30],rax
       mov       rcx,rax
       mov       rdx,r13
       mov       r8,7FFC89D188D0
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
       call      qword ptr [7FFC89D17810]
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
M01_L02:
       mov       rsi,rax
       mov       r12d,edi
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [rsi],rcx
       jne       near ptr M01_L27
       mov       rcx,rsi
       mov       rax,[rcx+8]
       mov       [rsp+40],rax
       mov       rdx,1C9BE001F78
       cmp       rax,[rdx]
       jne       near ptr M01_L23
       lea       rcx,[rcx+20]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
M01_L03:
       mov       rcx,[rsi+18]
       test      rcx,rcx
       jne       near ptr M01_L26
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
       vmovups   ymm0,[7FFC89E0B7C0]
       vbroadcastss ymm1,dword ptr [7FFC89E0B7E0]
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
       jb        near ptr M01_L28
M01_L07:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [rsi],rcx
       jne       near ptr M01_L31
       cmp       qword ptr [rsi+18],0
       jne       short M01_L08
       mov       rcx,[rsi+10]
       mov       rdx,1C9BE001F88
       cmp       rcx,[rdx]
       je        near ptr M01_L29
M01_L08:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rsi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D40238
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
       jl        near ptr M01_L20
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
       jl        short M01_L20
       jmp       near ptr M01_L12
M01_L21:
       mov       rax,rbx
       jmp       near ptr M01_L13
M01_L22:
       mov       rcx,[rsi+68]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rsi,rax
       mov       rax,rsi
       jmp       near ptr M01_L02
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
       jmp       near ptr M01_L03
M01_L26:
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L04
M01_L27:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rsi]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L04
M01_L28:
       lea       r10d,[rdx+1]
       mov       [rcx],edx
       add       rcx,4
       cmp       rcx,r8
       mov       edx,r10d
       jb        short M01_L28
       jmp       near ptr M01_L07
M01_L29:
       cmp       byte ptr [rsi+28],0
       jne       short M01_L30
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89D188B8
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       jmp       near ptr M01_L09
M01_L30:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89D188D0
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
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
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M01_L16
M01_L34:
       mov       rcx,rsi
       mov       r11,7FFC89600A18
       call      qword ptr [r11]
       mov       edi,eax
       jmp       near ptr M01_L17
M01_L35:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L18
M01_L36:
       call      qword ptr [7FFC89C7ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L18
M01_L37:
       call      qword ptr [7FFC896B5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L18
M01_L38:
       mov       [rsp+20],ebp
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rdi
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89D17048]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L18
M01_L39:
       mov       rcx,rsi
       mov       rdx,rdi
       mov       r11,7FFC89600A20
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L18
M01_L40:
       mov       rax,20A52EB7140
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
       jmp       qword ptr [7FFC89D1C408]
M01_L42:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1745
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
       mov       r9,1C9BE000A10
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
       call      qword ptr [7FFC89D97D98]
       lea       rax,[M03_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D97DB0]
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
       jmp       qword ptr [7FFC89C7ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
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
       call      qword ptr [7FFC89D97A50]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark.OrderByWithoutComparer()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0A8
       xor       eax,eax
       mov       [rsp+38],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+40],ymm4
       vmovdqu   ymmword ptr [rsp+60],ymm4
       vmovdqu   ymmword ptr [rsp+80],ymm4
       mov       rbx,[rcx+1B8]
       mov       rcx,211AD001F98
       mov       rsi,[rcx]
       test      rsi,rsi
       je        near ptr M00_L18
M00_L00:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rax,211AD000068
       mov       rbp,[rax]
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rdi+8],eax
       lea       rcx,[rdi+60]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       test      rbx,rbx
       je        near ptr M00_L19
       xor       ecx,ecx
       mov       [rdi+68],rcx
       lea       rcx,[rdi+70]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rbp
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,[rdi+60]
       call      qword ptr [7FFC89D07810]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       rbx,rax
       mov       esi,[rbx+8]
       cmp       esi,1
       jle       near ptr M00_L20
       mov       edx,esi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rdi+78]
       mov       rcx,211AD000A08
       cmp       r13,[rcx]
       je        near ptr M00_L21
M00_L01:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rdx,[rdi+70]
       movzx     eax,byte ptr [rdi+90]
       mov       [rsp+0A4],eax
       lea       rcx,[r12+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r12+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13d,[rsp+0A4]
       mov       [r12+28],r13b
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       r13,r12
       cmp       qword ptr [rdi+68],0
       jne       near ptr M00_L22
M00_L02:
       mov       edi,esi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M00_L26
       mov       r12,[r13+8]
       mov       rdx,211AD001F78
       cmp       r12,[rdx]
       je        near ptr M00_L24
       mov       edx,edi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+30],rax
       xor       r10d,r10d
       test      r12,r12
       je        near ptr M00_L05
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       short M00_L05
       nop       dword ptr [rax]
M00_L03:
       mov       edx,r10d
       imul      rdx,50
       lea       r12,[rbx+rdx+10]
       mov       r8,[r12+28]
       vmovdqu   ymm0,ymmword ptr [r12]
       vmovdqu   ymmword ptr [rsp+50],ymm0
       vmovdqu   ymm0,ymmword ptr [r12+20]
       vmovdqu   ymmword ptr [rsp+70],ymm0
       vmovdqu   xmm0,xmmword ptr [r12+40]
       vmovdqu   xmmword ptr [rsp+90],xmm0
       mov       [rsp+0A0],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r12d,[rsp+0A0]
       inc       r12d
       cmp       esi,r12d
       mov       r10d,r12d
       jle       near ptr M00_L07
       mov       rax,[rsp+30]
       jmp       short M00_L03
       nop       dword ptr [rax]
M00_L04:
       mov       rax,[rsp+30]
M00_L05:
       cmp       r10d,esi
       jae       near ptr M00_L29
       mov       [rsp+0A0],r10d
       mov       edx,r10d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+28]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+50],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+70],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+90],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M00_L23
M00_L06:
       mov       edx,[rsp+0A0]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0A0]
       inc       ecx
       cmp       esi,ecx
       mov       r10d,ecx
       jg        short M00_L04
M00_L07:
       lea       rcx,[r13+20]
       mov       rdx,[rsp+30]
       call      CORINFO_HELP_ASSIGN_REF
M00_L08:
       mov       rcx,[r13+18]
       test      rcx,rcx
       jne       near ptr M00_L25
M00_L09:
       mov       edx,edi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,edi
       lea       rdx,[rcx+rdx*4]
       cmp       edi,8
       jl        short M00_L11
       vmovups   ymm0,[7FFC89DFB280]
       vbroadcastss ymm1,dword ptr [7FFC89DFB2A0]
       lea       rax,[rdx-20]
M00_L10:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M00_L10
       vmovd     eax,xmm0
M00_L11:
       cmp       rcx,rdx
       jb        near ptr M00_L27
M00_L12:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M00_L28
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+28],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D40240
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+48],rax
       mov       r8,[rsp+28]
       lea       rcx,[r8+8]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13,[rsp+28]
       mov       rcx,[rsp+48]
       mov       [r13+18],rcx
       lea       rcx,[r12+10]
       mov       [rsp+38],rcx
       mov       [rsp+40],edi
       lea       rcx,[rsp+38]
       mov       rdx,r13
       call      qword ptr [7FFC89A2C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M00_L13:
       xor       edi,edi
       test      r15d,r15d
       jle       short M00_L15
       cmp       esi,r15d
       jl        short M00_L17
       xor       edi,edi
M00_L14:
       imul      rcx,rdi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rdi+10]
       cmp       r13d,esi
       jae       near ptr M00_L29
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rdi,4
       dec       r15d
       jne       short M00_L14
M00_L15:
       mov       rax,rbp
M00_L16:
       vzeroupper
       add       rsp,0A8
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
       mov       ecx,edi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       edi,esi
       jae       near ptr M00_L29
       mov       edx,edi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,esi
       jae       near ptr M00_L29
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       edi
       cmp       edi,r15d
       jl        short M00_L17
       jmp       short M00_L15
M00_L18:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,211AD001F90
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,211AD001F98
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L19:
       mov       ecx,11
       call      qword ptr [7FFC898C7E58]
       int       3
M00_L20:
       mov       rax,rbx
       jmp       near ptr M00_L16
M00_L21:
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
       jmp       near ptr M00_L01
M00_L22:
       mov       rcx,[rdi+68]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M00_L02
M00_L23:
       mov       [rsp+78],r8
       lea       rdx,[rsp+50]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r8,rax
       mov       rax,[rsp+30]
       jmp       near ptr M00_L06
M00_L24:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896A58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[r13+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L08
M00_L25:
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L09
M00_L26:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L09
M00_L27:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M00_L27
       jmp       near ptr M00_L12
M00_L28:
       lea       r9d,[rdi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M00_L13
M00_L29:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1450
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
       je        short M01_L01
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M01_L16
       xor       esi,esi
M01_L01:
       test      rsi,rsi
       je        near ptr M01_L17
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M01_L33
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89D07810]
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M01_L24
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rsi+78]
       mov       rcx,211AD000A08
       cmp       r13,[rcx]
       je        near ptr M01_L25
M01_L02:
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
       jne       near ptr M01_L26
M01_L03:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M01_L30
       mov       r12,r13
       mov       rax,[r12+8]
       mov       [rsp+40],rax
       mov       rdx,211AD001F78
       cmp       rax,[rdx]
       je        near ptr M01_L28
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r12,rax
       xor       eax,eax
       mov       r10,[rsp+40]
       test      r10,r10
       je        near ptr M01_L22
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r10+18],rdx
       jne       near ptr M01_L22
M01_L04:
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
       jg        short M01_L04
M01_L05:
       lea       rcx,[r13+20]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
M01_L06:
       mov       rcx,[r13+18]
       test      rcx,rcx
       jne       near ptr M01_L29
M01_L07:
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,esi
       lea       rdx,[rcx+rdx*4]
       cmp       esi,8
       jl        short M01_L09
       vmovups   ymm0,[7FFC89DFAC60]
       vbroadcastss ymm1,dword ptr [7FFC89DFAC80]
       lea       rax,[rdx-20]
       nop       dword ptr [rax]
       nop       dword ptr [rax+rax]
M01_L08:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M01_L08
       vmovd     eax,xmm0
M01_L09:
       cmp       rcx,rdx
       jb        near ptr M01_L31
M01_L10:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M01_L32
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D40240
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
M01_L11:
       xor       esi,esi
       test      r15d,r15d
       jle       short M01_L13
       cmp       edi,r15d
       jl        short M01_L15
       xor       esi,esi
M01_L12:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M01_L43
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rsi,4
       dec       r15d
       jne       short M01_L12
M01_L13:
       mov       rax,rbp
M01_L14:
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
M01_L15:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M01_L43
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M01_L43
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       esi
       cmp       esi,r15d
       jl        short M01_L15
       jmp       short M01_L13
M01_L16:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M01_L01
M01_L17:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M01_L18
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M01_L34
M01_L18:
       test      rsi,rsi
       je        near ptr M01_L42
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L35
       mov       ebx,[rsi+8]
M01_L19:
       test      ebx,ebx
       je        near ptr M01_L41
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L40
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M01_L39
       cmp       edi,[rsi+8]
       ja        near ptr M01_L39
       cmp       edi,[rbx+8]
       ja        near ptr M01_L39
       mov       r8d,edi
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
M01_L20:
       mov       rax,rbx
M01_L21:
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
M01_L22:
       cmp       eax,edi
       jae       near ptr M01_L43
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
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r10+18],rdx
       jne       near ptr M01_L27
M01_L23:
       mov       edx,[rsp+0B0]
       mov       rcx,r12
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       eax,ecx
       mov       r10,[rsp+40]
       jg        short M01_L22
       jmp       near ptr M01_L05
M01_L24:
       mov       rax,rbx
       jmp       near ptr M01_L14
M01_L25:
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
       jmp       near ptr M01_L02
M01_L26:
       mov       rcx,[rsi+68]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M01_L03
M01_L27:
       mov       [rsp+88],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r10+8]
       call      qword ptr [r10+18]
       mov       r8,rax
       jmp       near ptr M01_L23
M01_L28:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896A58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[r12+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M01_L06
M01_L29:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L07
M01_L30:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L07
M01_L31:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M01_L31
       jmp       near ptr M01_L10
M01_L32:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M01_L11
M01_L33:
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
M01_L34:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M01_L18
M01_L35:
       mov       rcx,rsi
       mov       r11,7FFC895F0988
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L19
M01_L36:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L20
M01_L37:
       mov       rcx,rax
       call      qword ptr [7FFC89C6F138]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L20
M01_L38:
       mov       rcx,rax
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L20
M01_L39:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89D07078]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L20
M01_L40:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895F0990
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L20
M01_L41:
       mov       rax,25241E27140
       jmp       near ptr M01_L21
M01_L42:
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
       jmp       qword ptr [7FFC89D0C408]
M01_L43:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1782
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+28]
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
       call      qword ptr [7FFC89D85788]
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
       mov       r9,211AD000A10
       mov       r9,[r9]
       mov       r9,[r9+8]
       movsxd    r11,r10d
       mov       rbx,9E3779B97F4A7C15
       imul      r11,rbx
       movzx     ebx,byte ptr [r9+10]
       shrx      r11,r11,rbx
       xor       ebx,ebx
M04_L00:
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
       jne       short M04_L01
       mov       rbp,rax
       sub       rbp,r14
       mov       r14,rdx
       sub       r14,r15
       or        rbp,r14
       mov       r14,r8
       sub       r14,r13
       or        rbp,r14
       jne       short M04_L01
       mov       rax,[rsi+28]
       and       edi,0FFFFFFFE
       cmp       edi,[rsi]
       jne       short M04_L02
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M04_L01:
       test      edi,edi
       je        short M04_L02
       inc       ebx
       add       r11d,ebx
       mov       esi,[r9+8]
       add       esi,0FFFFFFFE
       and       r11d,esi
       cmp       ebx,8
       jl        short M04_L00
M04_L02:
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
       jle       short M05_L00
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
M05_L00:
       add       rsp,30
       pop       rbp
       ret
       sub       rsp,28
       mov       rcx,[rbp+18]
       call      qword ptr [7FFC89D87D80]
       lea       rax,[M05_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D87D98]
       lea       rax,[M05_L00]
       add       rsp,28
       ret
; Total bytes of code 133
```
```assembly
; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       sub       rsp,28
       cmp       r8,4000
       ja        short M06_L02
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M06_L01
M06_L00:
       add       rsp,28
       ret
M06_L01:
       call      CORINFO_HELP_POLL_GC
       jmp       short M06_L00
M06_L02:
       add       rsp,28
       jmp       qword ptr [7FFC89C6F138]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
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
       je        short M07_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M07_L00:
       call      qword ptr [7FFC89D87A38]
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
       jle       short M08_L03
       mov       rcx,[rcx+240]
       mov       rax,[rcx+10]
       test      rax,rax
       je        short M08_L03
M08_L00:
       mov       rbx,[rax+10]
       test      rbx,rbx
       je        short M08_L02
M08_L01:
       mov       rcx,7FFC89DC3118
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
M08_L02:
       mov       rcx,211AD000110
       mov       rbx,[rcx]
       test      rbx,rbx
       jne       short M08_L05
       mov       rcx,211AD0000F0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        short M08_L04
       mov       rcx,7FFC89DC3120
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M08_L01
M08_L03:
       mov       ecx,2
       call      qword ptr [7FFC89D870C0]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M08_L00
M08_L04:
       mov       rcx,7FFC89DC311C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFC89DC3118
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFC898C5E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
M08_L05:
       mov       rcx,7FFC89DC3124
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M08_L01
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
       jne       short M09_L00
       mov       [rbx+10],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M09_L00:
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
       je        near ptr M10_L05
       mov       rcx,[rbx]
       cmp       rcx,rsi
       je        near ptr M10_L04
       mov       rax,211AD000038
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
       mov       rcx,7FFC89DE1E5C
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
       mov       rcx,7FFC89DE1E50
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M10_L05
M10_L04:
       mov       rcx,7FFC89DE1E58
       call      CORINFO_HELP_COUNTPROFILE32
M10_L05:
       mov       rcx,7FFC89DE1E54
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
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark.OrderWithComparer()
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
       mov       rax,2A92F401F78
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
       mov       rcx,2A92F401F88
       test      rdx,rdx
       cmove     rdx,[rcx]
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,[rdi+60]
       call      qword ptr [7FFC89D277E0]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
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
       mov       rcx,2A92F401F78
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
       vmovups   ymm0,[7FFC89E1BCC0]
       vbroadcastss ymm1,dword ptr [7FFC89E1BCE0]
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
       mov       rax,2A92F401F88
       cmp       rcx,[rax]
       je        near ptr M00_L22
M00_L06:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D60030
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
       mov       r8,7FFC89D28888
       call      qword ptr [7FFC896C6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       r13,[rsp+28]
       jmp       near ptr M00_L07
M00_L23:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+30],rax
       mov       rcx,rax
       mov       rdx,r13
       mov       r8,7FFC89D288A0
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
; Total bytes of code 1322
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
       call      qword ptr [7FFC89D277E0]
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
M01_L02:
       mov       rsi,rax
       mov       r12d,edi
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [rsi],rcx
       jne       near ptr M01_L27
       mov       rcx,rsi
       mov       rax,[rcx+8]
       mov       [rsp+40],rax
       mov       rdx,2A92F401F78
       cmp       rax,[rdx]
       jne       near ptr M01_L23
       lea       rcx,[rcx+20]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
M01_L03:
       mov       rcx,[rsi+18]
       test      rcx,rcx
       jne       near ptr M01_L26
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
       vmovups   ymm0,[7FFC89E1B720]
       vbroadcastss ymm1,dword ptr [7FFC89E1B740]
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
       jb        near ptr M01_L28
M01_L07:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [rsi],rcx
       jne       near ptr M01_L31
       cmp       qword ptr [rsi+18],0
       jne       short M01_L08
       mov       rcx,[rsi+10]
       mov       rdx,2A92F401F88
       cmp       rcx,[rdx]
       je        near ptr M01_L29
M01_L08:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rsi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D60030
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
       call      qword ptr [7FFC89A4C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M01_L10:
       xor       ebp,ebp
       test      r13d,r13d
       jle       short M01_L12
       cmp       edi,r13d
       jl        near ptr M01_L20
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
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       ebp
       cmp       ebp,r13d
       jl        short M01_L20
       jmp       near ptr M01_L12
M01_L21:
       mov       rax,rbx
       jmp       near ptr M01_L13
M01_L22:
       mov       rcx,[rsi+68]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rsi,rax
       mov       rax,rsi
       jmp       near ptr M01_L02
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
       jmp       near ptr M01_L03
M01_L26:
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L04
M01_L27:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rsi]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L04
M01_L28:
       lea       r10d,[rdx+1]
       mov       [rcx],edx
       add       rcx,4
       cmp       rcx,r8
       mov       edx,r10d
       jb        short M01_L28
       jmp       near ptr M01_L07
M01_L29:
       cmp       byte ptr [rsi+28],0
       jne       short M01_L30
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89D28888
       call      qword ptr [7FFC896C6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       jmp       near ptr M01_L09
M01_L30:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89D288A0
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
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M01_L16
M01_L34:
       mov       rcx,rsi
       mov       r11,7FFC89610A18
       call      qword ptr [r11]
       mov       edi,eax
       jmp       near ptr M01_L17
M01_L35:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L18
M01_L36:
       call      qword ptr [7FFC89C8ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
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
       call      qword ptr [7FFC89D27030]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L18
M01_L39:
       mov       rcx,rsi
       mov       rdx,rdi
       mov       r11,7FFC89610A20
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L18
M01_L40:
       mov       rax,2E9C4557140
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
       jmp       qword ptr [7FFC89D2C3D8]
M01_L42:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1750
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
       mov       r9,2A92F400A10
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
       call      qword ptr [7FFC89DA7D98]
       lea       rax,[M03_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89DA7DB0]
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
       jmp       qword ptr [7FFC89C8ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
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
       call      qword ptr [7FFC89DA7A50]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark.OrderByWithoutComparer()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0A8
       xor       eax,eax
       mov       [rsp+38],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+40],ymm4
       vmovdqu   ymmword ptr [rsp+60],ymm4
       vmovdqu   ymmword ptr [rsp+80],ymm4
       mov       rbx,[rcx+1B8]
       mov       rcx,2B177401F98
       mov       rsi,[rcx]
       test      rsi,rsi
       je        near ptr M00_L19
M00_L00:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rax,2B177400068
       mov       rbp,[rax]
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rdi+8],eax
       lea       rcx,[rdi+60]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       test      rbx,rbx
       je        near ptr M00_L20
       xor       ecx,ecx
       mov       [rdi+68],rcx
       lea       rcx,[rdi+70]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rbp
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,[rdi+60]
       call      qword ptr [7FFC89CF7810]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       rbx,rax
       mov       esi,[rbx+8]
       cmp       esi,1
       jle       near ptr M00_L21
       mov       edx,esi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rdi+78]
       mov       rcx,2B177400A08
       cmp       r13,[rcx]
       je        near ptr M00_L22
M00_L01:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rdx,[rdi+70]
       movzx     eax,byte ptr [rdi+90]
       mov       [rsp+0A4],eax
       lea       rcx,[r12+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r12+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13d,[rsp+0A4]
       mov       [r12+28],r13b
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       r13,r12
       cmp       qword ptr [rdi+68],0
       jne       near ptr M00_L23
M00_L02:
       mov       edi,esi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M00_L27
       mov       r12,[r13+8]
       mov       rdx,2B177401F78
       cmp       r12,[rdx]
       je        near ptr M00_L25
       mov       edx,edi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+30],rax
       xor       r10d,r10d
       test      r12,r12
       je        near ptr M00_L05
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       short M00_L05
       nop       dword ptr [rax]
M00_L03:
       mov       edx,r10d
       imul      rdx,50
       lea       r12,[rbx+rdx+10]
       mov       r8,[r12+28]
       vmovdqu   ymm0,ymmword ptr [r12]
       vmovdqu   ymmword ptr [rsp+50],ymm0
       vmovdqu   ymm0,ymmword ptr [r12+20]
       vmovdqu   ymmword ptr [rsp+70],ymm0
       vmovdqu   xmm0,xmmword ptr [r12+40]
       vmovdqu   xmmword ptr [rsp+90],xmm0
       mov       [rsp+0A0],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r12d,[rsp+0A0]
       inc       r12d
       cmp       esi,r12d
       mov       r10d,r12d
       jle       near ptr M00_L07
       mov       rax,[rsp+30]
       jmp       short M00_L03
       nop       dword ptr [rax]
M00_L04:
       mov       rax,[rsp+30]
M00_L05:
       cmp       r10d,esi
       jae       near ptr M00_L29
       mov       [rsp+0A0],r10d
       mov       edx,r10d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+28]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+50],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+70],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+90],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M00_L24
M00_L06:
       mov       edx,[rsp+0A0]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0A0]
       inc       ecx
       cmp       esi,ecx
       mov       r10d,ecx
       jg        short M00_L04
M00_L07:
       lea       rcx,[r13+20]
       mov       rdx,[rsp+30]
       call      CORINFO_HELP_ASSIGN_REF
M00_L08:
       mov       rcx,[r13+18]
       test      rcx,rcx
       jne       near ptr M00_L26
M00_L09:
       mov       edx,edi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,edi
       lea       rdx,[rcx+rdx*4]
       cmp       edi,8
       jl        short M00_L11
       vmovups   ymm0,[7FFC89DEB2E0]
       vbroadcastss ymm1,dword ptr [7FFC89DEB300]
       lea       rax,[rdx-20]
M00_L10:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M00_L10
       vmovd     eax,xmm0
M00_L11:
       cmp       rcx,rdx
       jb        near ptr M00_L17
M00_L12:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M00_L28
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+28],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D30238
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+48],rax
       mov       r8,[rsp+28]
       lea       rcx,[r8+8]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13,[rsp+28]
       mov       rcx,[rsp+48]
       mov       [r13+18],rcx
       lea       rcx,[r12+10]
       mov       [rsp+38],rcx
       mov       [rsp+40],edi
       lea       rcx,[rsp+38]
       mov       rdx,r13
       call      qword ptr [7FFC89A1C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M00_L13:
       xor       edi,edi
       test      r15d,r15d
       jle       short M00_L15
       cmp       esi,r15d
       jl        short M00_L18
       xor       edi,edi
M00_L14:
       imul      rcx,rdi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rdi+10]
       cmp       r13d,esi
       jae       near ptr M00_L29
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rdi,4
       dec       r15d
       jne       short M00_L14
M00_L15:
       mov       rax,rbp
M00_L16:
       vzeroupper
       add       rsp,0A8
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
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M00_L17
       jmp       near ptr M00_L12
M00_L18:
       mov       ecx,edi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       edi,esi
       jae       near ptr M00_L29
       mov       edx,edi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,esi
       jae       near ptr M00_L29
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       edi
       cmp       edi,r15d
       jl        short M00_L18
       jmp       short M00_L15
M00_L19:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,2B177401F90
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC89696BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,2B177401F98
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L20:
       mov       ecx,11
       call      qword ptr [7FFC898B7E58]
       int       3
M00_L21:
       mov       rax,rbx
       jmp       near ptr M00_L16
M00_L22:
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
       jmp       near ptr M00_L01
M00_L23:
       mov       rcx,[rdi+68]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M00_L02
M00_L24:
       mov       [rsp+78],r8
       lea       rdx,[rsp+50]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r8,rax
       mov       rax,[rsp+30]
       jmp       near ptr M00_L06
M00_L25:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896958D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[r13+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L08
M00_L26:
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L09
M00_L27:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L09
M00_L28:
       lea       r9d,[rdi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M00_L13
M00_L29:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1450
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
       je        short M01_L01
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rdx
       jne       near ptr M01_L16
M01_L01:
       test      rsi,rsi
       je        near ptr M01_L17
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M01_L33
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89CF7810]
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M01_L24
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rsi+78]
       mov       rcx,2B177400A08
       cmp       r13,[rcx]
       je        near ptr M01_L25
M01_L02:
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
       jne       near ptr M01_L26
M01_L03:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M01_L30
       mov       r12,r13
       mov       rax,[r12+8]
       mov       [rsp+40],rax
       mov       rdx,2B177401F78
       cmp       rax,[rdx]
       je        near ptr M01_L28
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r12,rax
       xor       eax,eax
       mov       r10,[rsp+40]
       test      r10,r10
       je        near ptr M01_L22
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r10+18],rdx
       jne       near ptr M01_L22
M01_L04:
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
       jg        short M01_L04
M01_L05:
       lea       rcx,[r13+20]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
M01_L06:
       mov       rcx,[r13+18]
       test      rcx,rcx
       jne       near ptr M01_L29
M01_L07:
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,esi
       lea       rdx,[rcx+rdx*4]
       cmp       esi,8
       jl        short M01_L09
       vmovups   ymm0,[7FFC89DEACC0]
       vbroadcastss ymm1,dword ptr [7FFC89DEACE0]
       lea       rax,[rdx-20]
M01_L08:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M01_L08
       vmovd     eax,xmm0
M01_L09:
       cmp       rcx,rdx
       jb        near ptr M01_L31
M01_L10:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M01_L32
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D30238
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
M01_L11:
       xor       esi,esi
       test      r15d,r15d
       jle       short M01_L13
       cmp       edi,r15d
       jl        short M01_L15
       xor       esi,esi
M01_L12:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M01_L43
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rsi,4
       dec       r15d
       jne       short M01_L12
M01_L13:
       mov       rax,rbp
M01_L14:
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
M01_L15:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M01_L43
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M01_L43
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       esi
       cmp       esi,r15d
       jl        short M01_L15
       jmp       short M01_L13
M01_L16:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M01_L01
M01_L17:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M01_L18
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M01_L34
M01_L18:
       test      rsi,rsi
       je        near ptr M01_L42
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L35
       mov       ebx,[rsi+8]
M01_L19:
       test      ebx,ebx
       je        near ptr M01_L41
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L40
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M01_L39
       cmp       edi,[rsi+8]
       ja        near ptr M01_L39
       cmp       edi,[rbx+8]
       ja        near ptr M01_L39
       mov       r8d,edi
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
M01_L20:
       mov       rax,rbx
M01_L21:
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
M01_L22:
       cmp       eax,edi
       jae       near ptr M01_L43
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
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r10+18],rdx
       jne       near ptr M01_L27
M01_L23:
       mov       edx,[rsp+0B0]
       mov       rcx,r12
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       eax,ecx
       mov       r10,[rsp+40]
       jg        short M01_L22
       jmp       near ptr M01_L05
M01_L24:
       mov       rax,rbx
       jmp       near ptr M01_L14
M01_L25:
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
       jmp       near ptr M01_L02
M01_L26:
       mov       rcx,[rsi+68]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M01_L03
M01_L27:
       mov       [rsp+88],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r10+8]
       call      qword ptr [r10+18]
       mov       r8,rax
       jmp       near ptr M01_L23
M01_L28:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896958D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[r12+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M01_L06
M01_L29:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L07
M01_L30:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L07
M01_L31:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M01_L31
       jmp       near ptr M01_L10
M01_L32:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M01_L11
M01_L33:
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
M01_L34:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M01_L18
M01_L35:
       mov       rcx,rsi
       mov       r11,7FFC895E0988
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L19
M01_L36:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L20
M01_L37:
       mov       rcx,rax
       call      qword ptr [7FFC89C5ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L20
M01_L38:
       mov       rcx,rax
       call      qword ptr [7FFC89695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L20
M01_L39:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89CF7030]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L20
M01_L40:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895E0990
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L20
M01_L41:
       mov       rax,2F20C487140
       jmp       near ptr M01_L21
M01_L42:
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
M01_L43:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1765
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+28]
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
       call      qword ptr [7FFC89D75740]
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
       mov       r9,2B177400A10
       mov       r9,[r9]
       mov       r9,[r9+8]
       movsxd    r11,r10d
       mov       rbx,9E3779B97F4A7C15
       imul      r11,rbx
       movzx     ebx,byte ptr [r9+10]
       shrx      r11,r11,rbx
       xor       ebx,ebx
M04_L00:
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
       jne       short M04_L01
       mov       rbp,rax
       sub       rbp,r14
       mov       r14,rdx
       sub       r14,r15
       or        rbp,r14
       mov       r14,r8
       sub       r14,r13
       or        rbp,r14
       jne       short M04_L01
       mov       rax,[rsi+28]
       and       edi,0FFFFFFFE
       cmp       edi,[rsi]
       jne       short M04_L02
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M04_L01:
       test      edi,edi
       je        short M04_L02
       inc       ebx
       add       r11d,ebx
       mov       esi,[r9+8]
       add       esi,0FFFFFFFE
       and       r11d,esi
       cmp       ebx,8
       jl        short M04_L00
M04_L02:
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
       jle       short M05_L00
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
M05_L00:
       add       rsp,30
       pop       rbp
       ret
       sub       rsp,28
       mov       rcx,[rbp+18]
       call      qword ptr [7FFC89D77D80]
       lea       rax,[M05_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D77D98]
       lea       rax,[M05_L00]
       add       rsp,28
       ret
; Total bytes of code 133
```
```assembly
; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       sub       rsp,28
       cmp       r8,4000
       ja        short M06_L02
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M06_L01
M06_L00:
       add       rsp,28
       ret
M06_L01:
       call      CORINFO_HELP_POLL_GC
       jmp       short M06_L00
M06_L02:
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
       je        short M07_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M07_L00:
       call      qword ptr [7FFC89D77A38]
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
       jle       short M08_L03
       mov       rcx,[rcx+240]
       mov       rax,[rcx+10]
       test      rax,rax
       je        short M08_L03
M08_L00:
       mov       rbx,[rax+10]
       test      rbx,rbx
       je        short M08_L02
M08_L01:
       mov       rcx,7FFC89DB3118
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
M08_L02:
       mov       rcx,2B177400110
       mov       rbx,[rcx]
       test      rbx,rbx
       jne       short M08_L05
       mov       rcx,2B1774000F0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        short M08_L04
       mov       rcx,7FFC89DB3120
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M08_L01
M08_L03:
       mov       ecx,2
       call      qword ptr [7FFC89D770C0]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M08_L00
M08_L04:
       mov       rcx,7FFC89DB311C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFC89DB3118
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFC898B5E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
M08_L05:
       mov       rcx,7FFC89DB3124
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M08_L01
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
       jne       short M09_L00
       mov       [rbx+10],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M09_L00:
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
       je        near ptr M10_L05
       mov       rcx,[rbx]
       cmp       rcx,rsi
       je        near ptr M10_L04
       mov       rax,2B177400038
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
       mov       rcx,7FFC89DD2184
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
       mov       rcx,7FFC89DD2178
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M10_L05
M10_L04:
       mov       rcx,7FFC89DD2180
       call      CORINFO_HELP_COUNTPROFILE32
M10_L05:
       mov       rcx,7FFC89DD217C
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
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark.OrderWithComparer()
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
       mov       rax,288A4401F50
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
       mov       rcx,288A4401F60
       test      rdx,rdx
       cmove     rdx,[rcx]
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,[rdi+60]
       call      qword ptr [7FFC89C5FBA0]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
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
       mov       rcx,288A4401F50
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
       vmovups   ymm0,[7FFC8973A000]
       vbroadcastss ymm1,dword ptr [7FFC8973A020]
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
       mov       rax,288A4401F60
       cmp       rcx,[rax]
       je        near ptr M00_L22
M00_L06:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89CCA510
       call      qword ptr [7FFC89695920]; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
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
       call      qword ptr [7FFC89A1C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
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
       call      qword ptr [7FFC898B7E58]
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
       mov       r8,7FFC89CD0C60
       call      qword ptr [7FFC89696BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       r13,[rsp+28]
       jmp       near ptr M00_L07
M00_L23:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+30],rax
       mov       rcx,rax
       mov       rdx,r13
       mov       r8,7FFC89CD0C78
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
       jne       near ptr M01_L16
       xor       esi,esi
M01_L01:
       test      rsi,rsi
       je        near ptr M01_L17
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [rsi],rcx
       jne       near ptr M01_L32
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89C5FBA0]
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
       mov       rdx,288A4401F50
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
       vmovups   ymm0,[7FFC89739780]
       vbroadcastss ymm1,dword ptr [7FFC897397A0]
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
       jb        near ptr M01_L14
M01_L07:
       mov       rbp,[rsp+60]
       cmp       [rsi],rbp
       jne       near ptr M01_L31
       cmp       qword ptr [rsi+18],0
       jne       short M01_L08
       mov       rcx,[rsi+10]
       mov       rdx,288A4401F60
       cmp       rcx,[rdx]
       je        near ptr M01_L29
M01_L08:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rsi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89CCA510
       call      qword ptr [7FFC89695920]; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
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
       call      qword ptr [7FFC89A1C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M01_L10:
       xor       ebp,ebp
       test      r13d,r13d
       jle       short M01_L12
       cmp       edi,r13d
       jl        short M01_L15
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
       lea       r10d,[rdx+1]
       mov       [rcx],edx
       add       rcx,4
       cmp       rcx,r8
       mov       edx,r10d
       jb        short M01_L14
       jmp       near ptr M01_L07
M01_L15:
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
       jl        short M01_L15
       jmp       short M01_L12
M01_L16:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M01_L01
M01_L17:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M01_L18
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M01_L33
M01_L18:
       test      rsi,rsi
       je        near ptr M01_L41
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L34
       mov       ebx,[rsi+8]
M01_L19:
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
M01_L20:
       mov       rax,rbx
M01_L21:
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
       mov       r8,7FFC89CD0C60
       call      qword ptr [7FFC89696BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       jmp       near ptr M01_L09
M01_L30:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89CD0C78
       call      qword ptr [7FFC89696BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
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
       call      qword ptr [7FFC8980F618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M01_L18
M01_L34:
       mov       rcx,rsi
       mov       r11,7FFC895E0958
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L19
M01_L35:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L20
M01_L36:
       mov       rcx,rax
       call      qword ptr [7FFC89CD49F0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L20
M01_L37:
       mov       rcx,rax
       call      qword ptr [7FFC89695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L20
M01_L38:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89C5F300]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L20
M01_L39:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895E0960
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L20
M01_L40:
       mov       rax,2C939317140
       jmp       near ptr M01_L21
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
       jmp       qword ptr [7FFC89CD4798]
M01_L42:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1742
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
       mov       r9,288A4400A10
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
       call      qword ptr [7FFC89D55098]
       lea       rax,[M03_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D550B0]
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
       jmp       qword ptr [7FFC89CD49F0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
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
       call      qword ptr [7FFC89D54FA8]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark.OrderByWithoutComparer()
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
       mov       rcx,202DA001F98
       mov       rsi,[rcx]
       test      rsi,rsi
       je        near ptr M00_L20
M00_L00:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rax,202DA000068
       mov       rbp,[rax]
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rdi+8],eax
       lea       rcx,[rdi+60]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       test      rbx,rbx
       je        near ptr M00_L21
       xor       ecx,ecx
       mov       [rdi+68],rcx
       lea       rcx,[rdi+70]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rbp
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,[rdi+60]
       call      qword ptr [7FFC89CE7810]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       rbx,rax
       mov       esi,[rbx+8]
       cmp       esi,1
       jle       near ptr M00_L22
       mov       edx,esi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rdi+78]
       mov       rcx,202DA000A08
       cmp       r13,[rcx]
       je        near ptr M00_L23
M00_L01:
       mov       r12,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       mov       rcx,r12
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+40],rax
       mov       rdx,[rdi+70]
       movzx     r8d,byte ptr [rdi+90]
       mov       [rsp+0B4],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+40]
       lea       rcx,[rax+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13,[rsp+40]
       mov       ecx,[rsp+0B4]
       mov       [r13+28],cl
       xor       ecx,ecx
       mov       [r13+18],rcx
       mov       rax,r13
       cmp       qword ptr [rdi+68],0
       jne       near ptr M00_L24
M00_L02:
       mov       rdi,rax
       mov       r13d,esi
       cmp       [rdi],r12
       jne       near ptr M00_L26
       mov       rax,[rdi+8]
       mov       [rsp+30],rax
       mov       rdx,202DA001F78
       cmp       rax,[rdx]
       je        near ptr M00_L17
       mov       edx,r13d
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+28],rax
       xor       r10d,r10d
       mov       r9,[rsp+30]
       test      r9,r9
       je        near ptr M00_L05
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r9+18],rdx
       jne       short M00_L05
M00_L03:
       mov       edx,r10d
       imul      rdx,50
       lea       r9,[rbx+rdx+10]
       mov       r8,[r9+28]
       vmovdqu   ymm0,ymmword ptr [r9]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [r9+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [r9+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       [rsp+0B0],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+0B0]
       inc       r10d
       cmp       esi,r10d
       jle       near ptr M00_L07
       mov       rax,[rsp+28]
       jmp       short M00_L03
       nop       dword ptr [rax]
       nop       dword ptr [rax]
M00_L04:
       mov       rax,[rsp+28]
M00_L05:
       cmp       r10d,esi
       jae       near ptr M00_L28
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
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r9+18],rdx
       jne       near ptr M00_L25
M00_L06:
       mov       edx,[rsp+0B0]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       esi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+30]
       jg        near ptr M00_L04
M00_L07:
       lea       rcx,[rdi+20]
       mov       rdx,[rsp+28]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rdi+18]
       test      rcx,rcx
       jne       near ptr M00_L16
M00_L08:
       mov       edx,r13d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+38],rax
       lea       rcx,[rax+10]
       xor       edx,edx
       mov       r8d,r13d
       lea       r8,[rcx+r8*4]
       cmp       r13d,8
       jl        short M00_L10
       vmovups   ymm0,[7FFC89DDC680]
       vbroadcastss ymm1,dword ptr [7FFC89DDC6A0]
       lea       rdx,[r8-20]
M00_L09:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rdx
       jbe       short M00_L09
       vmovd     edx,xmm0
M00_L10:
       cmp       rcx,r8
       jb        near ptr M00_L18
M00_L11:
       cmp       [rdi],r12
       jne       near ptr M00_L27
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rcx,rdi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D20238
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+58],rax
       lea       rcx,[r12+8]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,[rsp+58]
       mov       [r12+18],rdi
       mov       rdi,[rsp+38]
       lea       rcx,[rdi+10]
       mov       [rsp+48],rcx
       mov       [rsp+50],r13d
       lea       rcx,[rsp+48]
       mov       rdx,r12
       call      qword ptr [7FFC89A0C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M00_L12:
       xor       r13d,r13d
       test      r15d,r15d
       jle       short M00_L14
       cmp       esi,r15d
       jl        near ptr M00_L19
       xor       r13d,r13d
M00_L13:
       imul      rcx,r13,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r12d,[rdi+r13+10]
       cmp       r12d,esi
       jae       near ptr M00_L28
       mov       edx,r12d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       r13,4
       dec       r15d
       jne       short M00_L13
M00_L14:
       mov       rax,rbp
M00_L15:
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
M00_L16:
       mov       rdx,rbx
       mov       r8d,r13d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L08
M00_L17:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896858D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       int       3
M00_L18:
       lea       r10d,[rdx+1]
       mov       [rcx],edx
       add       rcx,4
       cmp       rcx,r8
       mov       edx,r10d
       jb        short M00_L18
       jmp       near ptr M00_L11
M00_L19:
       mov       ecx,r13d
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       r13d,esi
       jae       near ptr M00_L28
       mov       edx,r13d
       mov       r12d,[rdi+rdx*4+10]
       cmp       r12d,esi
       jae       near ptr M00_L28
       mov       edx,r12d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       r13d
       cmp       r13d,r15d
       jl        short M00_L19
       jmp       near ptr M00_L14
M00_L20:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,202DA001F90
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC89686BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,202DA001F98
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L21:
       mov       ecx,11
       call      qword ptr [7FFC898A7E58]
       int       3
M00_L22:
       mov       rax,rbx
       jmp       near ptr M00_L15
M00_L23:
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
       jmp       near ptr M00_L01
M00_L24:
       mov       rcx,[rdi+68]
       mov       rdx,r13
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rdi,rax
       mov       rax,rdi
       jmp       near ptr M00_L02
M00_L25:
       mov       [rsp+88],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+28]
       jmp       near ptr M00_L06
M00_L26:
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,r13d
       mov       rax,[rdi]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L08
M00_L27:
       mov       rax,[rsp+38]
       lea       r9d,[r13-1]
       mov       rcx,rdi
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[rdi]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       rdi,[rsp+38]
       jmp       near ptr M00_L12
M00_L28:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1476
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
       je        short M01_L01
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rdx
       je        short M01_L01
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
M01_L01:
       test      rsi,rsi
       je        near ptr M01_L05
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M01_L32
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89CE7810]
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M01_L26
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rsi+78]
       mov       rcx,202DA000A08
       cmp       r13,[rcx]
       je        near ptr M01_L27
M01_L02:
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
       jne       near ptr M01_L28
M01_L03:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M01_L30
       mov       rdx,r13
       mov       r12,[rdx+8]
       mov       rdx,202DA001F78
       cmp       r12,[rdx]
       je        near ptr M01_L23
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+40],rax
       xor       r10d,r10d
       test      r12,r12
       je        near ptr M01_L11
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M01_L11
M01_L04:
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
       jle       near ptr M01_L13
       mov       rax,[rsp+40]
       jmp       short M01_L04
       nop       dword ptr [rax+rax]
M01_L05:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M01_L06
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M01_L33
M01_L06:
       test      rsi,rsi
       je        near ptr M01_L41
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L34
       mov       ebx,[rsi+8]
M01_L07:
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
M01_L08:
       mov       rax,rbx
M01_L09:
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
M01_L10:
       mov       rax,[rsp+40]
M01_L11:
       cmp       r10d,edi
       jae       near ptr M01_L42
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
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M01_L29
M01_L12:
       mov       edx,[rsp+0B0]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       jg        short M01_L10
M01_L13:
       lea       rcx,[r13+20]
       mov       rdx,[rsp+40]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[r13+18]
       test      rcx,rcx
       jne       near ptr M01_L22
M01_L14:
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,esi
       lea       rdx,[rcx+rdx*4]
       cmp       esi,8
       jl        short M01_L16
       vmovups   ymm0,[7FFC89DDB240]
       vbroadcastss ymm1,dword ptr [7FFC89DDB260]
       lea       rax,[rdx-20]
M01_L15:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M01_L15
       vmovd     eax,xmm0
M01_L16:
       cmp       rcx,rdx
       jb        near ptr M01_L24
M01_L17:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M01_L31
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D20238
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
M01_L18:
       xor       esi,esi
       test      r15d,r15d
       jle       short M01_L20
       cmp       edi,r15d
       jl        near ptr M01_L25
       xor       esi,esi
M01_L19:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M01_L42
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rsi,4
       dec       r15d
       jne       short M01_L19
M01_L20:
       mov       rax,rbp
M01_L21:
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
M01_L22:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L14
M01_L23:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896858D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       int       3
M01_L24:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M01_L24
       jmp       near ptr M01_L17
M01_L25:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M01_L42
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M01_L42
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       esi
       cmp       esi,r15d
       jl        short M01_L25
       jmp       near ptr M01_L20
M01_L26:
       mov       rax,rbx
       jmp       near ptr M01_L21
M01_L27:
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
       jmp       near ptr M01_L02
M01_L28:
       mov       rcx,[rsi+68]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M01_L03
M01_L29:
       mov       [rsp+88],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r8,rax
       mov       rax,[rsp+40]
       jmp       near ptr M01_L12
M01_L30:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L14
M01_L31:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M01_L18
M01_L32:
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
M01_L33:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M01_L06
M01_L34:
       mov       rcx,rsi
       mov       r11,7FFC895D0988
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L07
M01_L35:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L08
M01_L36:
       mov       rcx,rax
       call      qword ptr [7FFC89C4ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L08
M01_L37:
       mov       rcx,rax
       call      qword ptr [7FFC89685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L08
M01_L38:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89CE7030]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L08
M01_L39:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895D0990
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L08
M01_L40:
       mov       rax,2436EE67140
       jmp       near ptr M01_L09
M01_L41:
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
M01_L42:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1779
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+28]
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
       call      qword ptr [7FFC89D657D0]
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
       mov       r9,202DA000A10
       mov       r9,[r9]
       mov       r9,[r9+8]
       movsxd    r11,r10d
       mov       rbx,9E3779B97F4A7C15
       imul      r11,rbx
       movzx     ebx,byte ptr [r9+10]
       shrx      r11,r11,rbx
       xor       ebx,ebx
M04_L00:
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
       jne       short M04_L01
       mov       rbp,rax
       sub       rbp,r14
       mov       r14,rdx
       sub       r14,r15
       or        rbp,r14
       mov       r14,r8
       sub       r14,r13
       or        rbp,r14
       jne       short M04_L01
       mov       rax,[rsi+28]
       and       edi,0FFFFFFFE
       cmp       edi,[rsi]
       jne       short M04_L02
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M04_L01:
       test      edi,edi
       je        short M04_L02
       inc       ebx
       add       r11d,ebx
       mov       esi,[r9+8]
       add       esi,0FFFFFFFE
       and       r11d,esi
       cmp       ebx,8
       jl        short M04_L00
M04_L02:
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
       jle       short M05_L00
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
M05_L00:
       add       rsp,30
       pop       rbp
       ret
       sub       rsp,28
       mov       rcx,[rbp+18]
       call      qword ptr [7FFC89D67DF8]
       lea       rax,[M05_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D67E10]
       lea       rax,[M05_L00]
       add       rsp,28
       ret
; Total bytes of code 133
```
```assembly
; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       sub       rsp,28
       cmp       r8,4000
       ja        short M06_L02
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M06_L01
M06_L00:
       add       rsp,28
       ret
M06_L01:
       call      CORINFO_HELP_POLL_GC
       jmp       short M06_L00
M06_L02:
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
       je        near ptr M07_L05
       mov       rcx,[rbx]
       cmp       rcx,rsi
       je        near ptr M07_L04
       mov       rax,202DA000038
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
       mov       rcx,7FFC89DC2B84
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFC89686340]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny_NoCacheLookup(Void*, System.Object)
M07_L03:
       cmp       r9d,[r10]
       jne       short M07_L02
       cmp       r11d,1
       jne       short M07_L02
       mov       rcx,7FFC89DC2B78
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M07_L05
M07_L04:
       mov       rcx,7FFC89DC2B80
       call      CORINFO_HELP_COUNTPROFILE32
M07_L05:
       mov       rcx,7FFC89DC2B7C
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
       je        short M08_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M08_L00:
       call      qword ptr [7FFC89D67AC8]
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
       jle       short M09_L03
       mov       rcx,[rcx+240]
       mov       rax,[rcx+10]
       test      rax,rax
       je        short M09_L03
M09_L00:
       mov       rbx,[rax+10]
       test      rbx,rbx
       je        short M09_L02
M09_L01:
       mov       rcx,7FFC89DA3150
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
M09_L02:
       mov       rcx,202DA000110
       mov       rbx,[rcx]
       test      rbx,rbx
       jne       short M09_L05
       mov       rcx,202DA0000F0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        short M09_L04
       mov       rcx,7FFC89DA3158
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M09_L01
M09_L03:
       mov       ecx,2
       call      qword ptr [7FFC89D67108]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M09_L00
M09_L04:
       mov       rcx,7FFC89DA3154
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFC89DA3150
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFC898A5E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
M09_L05:
       mov       rcx,7FFC89DA315C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M09_L01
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
       jne       short M10_L00
       mov       [rbx+10],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M10_L00:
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
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark.OrderWithComparer()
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
       mov       rax,2662D001F78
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
       mov       rcx,2662D001F88
       test      rdx,rdx
       cmove     rdx,[rcx]
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,[rdi+60]
       call      qword ptr [7FFC89D177B0]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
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
       mov       rcx,2662D001F78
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
       vmovups   ymm0,[7FFC89E0B7E0]
       vbroadcastss ymm1,dword ptr [7FFC89E0B800]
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
       mov       rax,2662D001F88
       cmp       rcx,[rax]
       je        near ptr M00_L22
M00_L06:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D50030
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
       mov       r8,7FFC89D18858
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       r13,[rsp+28]
       jmp       near ptr M00_L07
M00_L23:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+30],rax
       mov       rcx,rax
       mov       rdx,r13
       mov       r8,7FFC89D18870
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
       mov       rbx,[rsi]
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       rbx,rcx
       jne       near ptr M01_L33
       mov       edi,[rsi+8]
M01_L03:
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
M01_L04:
       mov       rax,rdi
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
       call      qword ptr [7FFC89D177B0]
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
       mov       rdx,2662D001F78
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
       vmovups   ymm0,[7FFC89E0AEA0]
       vbroadcastss ymm1,dword ptr [7FFC89E0AEC0]
       lea       rdx,[r8-20]
       nop       dword ptr [rax]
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
       jb        near ptr M01_L19
M01_L12:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [rsi],rcx
       jne       near ptr M01_L30
       cmp       qword ptr [rsi+18],0
       jne       short M01_L13
       mov       rcx,[rsi+10]
       mov       rdx,2662D001F88
       cmp       rcx,[rdx]
       je        near ptr M01_L28
M01_L13:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rsi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D50030
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+0C8],rax
       lea       rcx,[rbp+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rsi,[rsp+0C8]
       mov       [rbp+18],rsi
M01_L14:
       mov       rsi,[rsp+48]
       lea       rcx,[rsi+10]
       mov       [rsp+68],rcx
       mov       [rsp+70],r12d
       lea       rcx,[rsp+68]
       mov       rdx,rbp
       call      qword ptr [7FFC89A3C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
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
       mov       r8,7FFC89D18858
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       jmp       near ptr M01_L14
M01_L29:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89D18870
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       jmp       near ptr M01_L14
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
       mov       r11,7FFC89600A18
       call      qword ptr [r11]
       mov       edi,eax
       jmp       near ptr M01_L03
M01_L34:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L04
M01_L35:
       call      qword ptr [7FFC89C7F120]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L04
M01_L36:
       call      qword ptr [7FFC896B5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L04
M01_L37:
       mov       [rsp+20],ebp
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rdi
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89D16FD0]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L04
M01_L38:
       mov       rcx,rsi
       mov       rdx,rdi
       mov       r11,7FFC89600A20
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L04
M01_L39:
       mov       rax,2A6C21A7140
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
       jmp       qword ptr [7FFC89D1C3A8]
M01_L41:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1734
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
       mov       r9,2662D000A10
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
       call      qword ptr [7FFC89D97D80]
       lea       rax,[M03_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D97D98]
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
       jmp       qword ptr [7FFC89C7F120]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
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
       call      qword ptr [7FFC89D97A50]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark.OrderByWithoutComparer()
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
       mov       rcx,15209C01F98
       mov       rsi,[rcx]
       test      rsi,rsi
       je        near ptr M00_L20
M00_L00:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rax,15209C00068
       mov       rbp,[rax]
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rdi+8],eax
       lea       rcx,[rdi+60]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       test      rbx,rbx
       je        near ptr M00_L21
       xor       ecx,ecx
       mov       [rdi+68],rcx
       lea       rcx,[rdi+70]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rbp
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,[rdi+60]
       call      qword ptr [7FFC89D177E0]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       rbx,rax
       mov       esi,[rbx+8]
       cmp       esi,1
       jle       near ptr M00_L22
       mov       edx,esi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rdi+78]
       mov       rcx,15209C00A08
       cmp       r13,[rcx]
       je        near ptr M00_L23
M00_L01:
       mov       r12,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       mov       rcx,r12
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+40],rax
       mov       rdx,[rdi+70]
       movzx     r8d,byte ptr [rdi+90]
       mov       [rsp+0B4],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+40]
       lea       rcx,[rax+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13,[rsp+40]
       mov       ecx,[rsp+0B4]
       mov       [r13+28],cl
       xor       ecx,ecx
       mov       [r13+18],rcx
       mov       rax,r13
       cmp       qword ptr [rdi+68],0
       jne       near ptr M00_L24
M00_L02:
       mov       rdi,rax
       mov       r13d,esi
       cmp       [rdi],r12
       jne       near ptr M00_L26
       mov       rax,[rdi+8]
       mov       [rsp+30],rax
       mov       rdx,15209C01F78
       cmp       rax,[rdx]
       je        near ptr M00_L17
       mov       edx,r13d
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+28],rax
       xor       r10d,r10d
       mov       r9,[rsp+30]
       test      r9,r9
       je        near ptr M00_L05
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r9+18],rdx
       jne       short M00_L05
M00_L03:
       mov       edx,r10d
       imul      rdx,50
       lea       r9,[rbx+rdx+10]
       mov       r8,[r9+28]
       vmovdqu   ymm0,ymmword ptr [r9]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [r9+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [r9+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       [rsp+0B0],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+0B0]
       inc       r10d
       cmp       esi,r10d
       jle       near ptr M00_L07
       mov       rax,[rsp+28]
       jmp       short M00_L03
       nop       dword ptr [rax]
       nop       dword ptr [rax]
M00_L04:
       mov       rax,[rsp+28]
M00_L05:
       cmp       r10d,esi
       jae       near ptr M00_L28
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
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r9+18],rdx
       jne       near ptr M00_L25
M00_L06:
       mov       edx,[rsp+0B0]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       esi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+30]
       jg        near ptr M00_L04
M00_L07:
       lea       rcx,[rdi+20]
       mov       rdx,[rsp+28]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rdi+18]
       test      rcx,rcx
       jne       near ptr M00_L16
M00_L08:
       mov       edx,r13d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+38],rax
       lea       rcx,[rax+10]
       xor       edx,edx
       mov       r8d,r13d
       lea       r8,[rcx+r8*4]
       cmp       r13d,8
       jl        short M00_L10
       vmovups   ymm0,[7FFC89E0B200]
       vbroadcastss ymm1,dword ptr [7FFC89E0B220]
       lea       rdx,[r8-20]
M00_L09:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rdx
       jbe       short M00_L09
       vmovd     edx,xmm0
M00_L10:
       cmp       rcx,r8
       jb        near ptr M00_L18
M00_L11:
       cmp       [rdi],r12
       jne       near ptr M00_L27
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rcx,rdi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D50030
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+58],rax
       lea       rcx,[r12+8]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,[rsp+58]
       mov       [r12+18],rdi
       mov       rdi,[rsp+38]
       lea       rcx,[rdi+10]
       mov       [rsp+48],rcx
       mov       [rsp+50],r13d
       lea       rcx,[rsp+48]
       mov       rdx,r12
       call      qword ptr [7FFC89A3C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M00_L12:
       xor       r13d,r13d
       test      r15d,r15d
       jle       short M00_L14
       cmp       esi,r15d
       jl        near ptr M00_L19
       xor       r13d,r13d
M00_L13:
       imul      rcx,r13,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r12d,[rdi+r13+10]
       cmp       r12d,esi
       jae       near ptr M00_L28
       mov       edx,r12d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       r13,4
       dec       r15d
       jne       short M00_L13
M00_L14:
       mov       rax,rbp
M00_L15:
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
M00_L16:
       mov       rdx,rbx
       mov       r8d,r13d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L08
M00_L17:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896B58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       int       3
M00_L18:
       lea       r10d,[rdx+1]
       mov       [rcx],edx
       add       rcx,4
       cmp       rcx,r8
       mov       edx,r10d
       jb        short M00_L18
       jmp       near ptr M00_L11
M00_L19:
       mov       ecx,r13d
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       r13d,esi
       jae       near ptr M00_L28
       mov       edx,r13d
       mov       r12d,[rdi+rdx*4+10]
       cmp       r12d,esi
       jae       near ptr M00_L28
       mov       edx,r12d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       r13d
       cmp       r13d,r15d
       jl        short M00_L19
       jmp       near ptr M00_L14
M00_L20:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,15209C01F90
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,15209C01F98
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L21:
       mov       ecx,11
       call      qword ptr [7FFC898D7E58]
       int       3
M00_L22:
       mov       rax,rbx
       jmp       near ptr M00_L15
M00_L23:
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
       jmp       near ptr M00_L01
M00_L24:
       mov       rcx,[rdi+68]
       mov       rdx,r13
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rdi,rax
       mov       rax,rdi
       jmp       near ptr M00_L02
M00_L25:
       mov       [rsp+88],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+28]
       jmp       near ptr M00_L06
M00_L26:
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,r13d
       mov       rax,[rdi]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L08
M00_L27:
       mov       rax,[rsp+38]
       lea       r9d,[r13-1]
       mov       rcx,rdi
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[rdi]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       rdi,[rsp+38]
       jmp       near ptr M00_L12
M00_L28:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1476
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
       je        short M01_L01
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M01_L05
       xor       esi,esi
M01_L01:
       test      rsi,rsi
       je        near ptr M01_L06
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M01_L33
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89D177E0]
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M01_L27
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rsi+78]
       mov       rcx,15209C00A08
       cmp       r13,[rcx]
       je        near ptr M01_L28
M01_L02:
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
       jne       near ptr M01_L29
M01_L03:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M01_L31
       mov       rdx,r13
       mov       r12,[rdx+8]
       mov       rdx,15209C01F78
       cmp       r12,[rdx]
       je        near ptr M01_L24
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+40],rax
       xor       r10d,r10d
       test      r12,r12
       je        near ptr M01_L12
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M01_L12
M01_L04:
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
       jle       near ptr M01_L14
       mov       rax,[rsp+40]
       jmp       short M01_L04
M01_L05:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M01_L01
M01_L06:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M01_L07
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M01_L34
M01_L07:
       test      rsi,rsi
       je        near ptr M01_L42
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L35
       mov       ebx,[rsi+8]
M01_L08:
       test      ebx,ebx
       je        near ptr M01_L41
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L40
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M01_L39
       cmp       edi,[rsi+8]
       ja        near ptr M01_L39
       cmp       edi,[rbx+8]
       ja        near ptr M01_L39
       mov       r8d,edi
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
M01_L09:
       mov       rax,rbx
M01_L10:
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
M01_L11:
       mov       rax,[rsp+40]
M01_L12:
       cmp       r10d,edi
       jae       near ptr M01_L43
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
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M01_L30
M01_L13:
       mov       edx,[rsp+0B0]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       jg        short M01_L11
M01_L14:
       lea       rcx,[r13+20]
       mov       rdx,[rsp+40]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[r13+18]
       test      rcx,rcx
       jne       near ptr M01_L23
M01_L15:
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,esi
       lea       rdx,[rcx+rdx*4]
       cmp       esi,8
       jl        short M01_L17
       vmovups   ymm0,[7FFC89E0A7E0]
       vbroadcastss ymm1,dword ptr [7FFC89E0A800]
       lea       rax,[rdx-20]
M01_L16:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M01_L16
       vmovd     eax,xmm0
M01_L17:
       cmp       rcx,rdx
       jb        near ptr M01_L25
M01_L18:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M01_L32
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D50030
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
M01_L19:
       xor       esi,esi
       test      r15d,r15d
       jle       short M01_L21
       cmp       edi,r15d
       jl        near ptr M01_L26
       xor       esi,esi
M01_L20:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M01_L43
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rsi,4
       dec       r15d
       jne       short M01_L20
M01_L21:
       mov       rax,rbp
M01_L22:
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
M01_L23:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L15
M01_L24:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896B58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       int       3
M01_L25:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M01_L25
       jmp       near ptr M01_L18
M01_L26:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M01_L43
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M01_L43
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       esi
       cmp       esi,r15d
       jl        short M01_L26
       jmp       near ptr M01_L21
M01_L27:
       mov       rax,rbx
       jmp       near ptr M01_L22
M01_L28:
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
       jmp       near ptr M01_L02
M01_L29:
       mov       rcx,[rsi+68]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M01_L03
M01_L30:
       mov       [rsp+88],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r8,rax
       mov       rax,[rsp+40]
       jmp       near ptr M01_L13
M01_L31:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L15
M01_L32:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M01_L19
M01_L33:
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
M01_L34:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M01_L07
M01_L35:
       mov       rcx,rsi
       mov       r11,7FFC89600988
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L08
M01_L36:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L09
M01_L37:
       mov       rcx,rax
       call      qword ptr [7FFC89C7ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L09
M01_L38:
       mov       rcx,rax
       call      qword ptr [7FFC896B5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L09
M01_L39:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89D16FE8]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L09
M01_L40:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC89600990
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L09
M01_L41:
       mov       rax,1929EC17140
       jmp       near ptr M01_L10
M01_L42:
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
M01_L43:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1782
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+28]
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
       call      qword ptr [7FFC89D957E8]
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
       mov       r9,15209C00A10
       mov       r9,[r9]
       mov       r9,[r9+8]
       movsxd    r11,r10d
       mov       rbx,9E3779B97F4A7C15
       imul      r11,rbx
       movzx     ebx,byte ptr [r9+10]
       shrx      r11,r11,rbx
       xor       ebx,ebx
M04_L00:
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
       jne       short M04_L01
       mov       rbp,rax
       sub       rbp,r14
       mov       r14,rdx
       sub       r14,r15
       or        rbp,r14
       mov       r14,r8
       sub       r14,r13
       or        rbp,r14
       jne       short M04_L01
       mov       rax,[rsi+28]
       and       edi,0FFFFFFFE
       cmp       edi,[rsi]
       jne       short M04_L02
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M04_L01:
       test      edi,edi
       je        short M04_L02
       inc       ebx
       add       r11d,ebx
       mov       esi,[r9+8]
       add       esi,0FFFFFFFE
       and       r11d,esi
       cmp       ebx,8
       jl        short M04_L00
M04_L02:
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
       jle       short M05_L00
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
M05_L00:
       add       rsp,30
       pop       rbp
       ret
       sub       rsp,28
       mov       rcx,[rbp+18]
       call      qword ptr [7FFC89D97DC8]
       lea       rax,[M05_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D97DE0]
       lea       rax,[M05_L00]
       add       rsp,28
       ret
; Total bytes of code 133
```
```assembly
; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       sub       rsp,28
       cmp       r8,4000
       ja        short M06_L02
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M06_L01
M06_L00:
       add       rsp,28
       ret
M06_L01:
       call      CORINFO_HELP_POLL_GC
       jmp       short M06_L00
M06_L02:
       add       rsp,28
       jmp       qword ptr [7FFC89C7ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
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
       je        near ptr M07_L05
       mov       rcx,[rbx]
       cmp       rcx,rsi
       je        near ptr M07_L04
       mov       rax,15209C00038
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
       mov       rcx,7FFC89DF2D84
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
       mov       rcx,7FFC89DF2D78
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M07_L05
M07_L04:
       mov       rcx,7FFC89DF2D80
       call      CORINFO_HELP_COUNTPROFILE32
M07_L05:
       mov       rcx,7FFC89DF2D7C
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
       je        short M08_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M08_L00:
       call      qword ptr [7FFC89D97A68]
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
       jle       short M09_L03
       mov       rcx,[rcx+240]
       mov       rax,[rcx+10]
       test      rax,rax
       je        short M09_L03
M09_L00:
       mov       rbx,[rax+10]
       test      rbx,rbx
       je        short M09_L02
M09_L01:
       mov       rcx,7FFC89DD3548
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
M09_L02:
       mov       rcx,15209C00110
       mov       rbx,[rcx]
       test      rbx,rbx
       jne       short M09_L05
       mov       rcx,15209C000F0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        short M09_L04
       mov       rcx,7FFC89DD3550
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M09_L01
M09_L03:
       mov       ecx,2
       call      qword ptr [7FFC89D970A8]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M09_L00
M09_L04:
       mov       rcx,7FFC89DD354C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFC89DD3548
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFC898D5E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
M09_L05:
       mov       rcx,7FFC89DD3554
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M09_L01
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
       jne       short M10_L00
       mov       [rbx+10],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M10_L00:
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
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark.OrderWithComparer()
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
       mov       rax,1A398401F78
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
       mov       rcx,1A398401F88
       test      rdx,rdx
       cmove     rdx,[rcx]
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,[rdi+60]
       call      qword ptr [7FFC89D17840]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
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
       mov       rcx,1A398401F78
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
       vmovups   ymm0,[7FFC89E0BCA0]
       vbroadcastss ymm1,dword ptr [7FFC89E0BCC0]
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
       mov       rax,1A398401F88
       cmp       rcx,[rax]
       je        near ptr M00_L22
M00_L06:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D40240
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
       mov       r8,7FFC89D188E8
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       r13,[rsp+28]
       jmp       near ptr M00_L07
M00_L23:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+30],rax
       mov       rcx,rax
       mov       rdx,r13
       mov       r8,7FFC89D18900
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
       call      qword ptr [7FFC89D17840]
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
       mov       rdx,1A398401F78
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
       vmovups   ymm0,[7FFC89E0B540]
       vbroadcastss ymm1,dword ptr [7FFC89E0B560]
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
       mov       rdx,1A398401F88
       cmp       rcx,[rdx]
       je        near ptr M01_L28
M01_L13:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rsi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D40240
       call      qword ptr [7FFC896B5920]; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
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
       call      qword ptr [7FFC89A3C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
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
       mov       r8,7FFC89D188E8
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       jmp       near ptr M01_L14
M01_L29:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89D18900
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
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
       mov       r11,7FFC89600A18
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L03
M01_L34:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L04
M01_L35:
       mov       rcx,rax
       call      qword ptr [7FFC89C7ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L04
M01_L36:
       mov       rcx,rax
       call      qword ptr [7FFC896B5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L04
M01_L37:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89D17060]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L04
M01_L38:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC89600A20
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L04
M01_L39:
       mov       rax,1E42D597140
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
       jmp       qword ptr [7FFC89D1C438]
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
       mov       r9,1A398400A10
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
       call      qword ptr [7FFC89D97E40]
       lea       rax,[M03_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D97E58]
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
       jmp       qword ptr [7FFC89C7ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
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
       call      qword ptr [7FFC89D97AE0]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark.OrderByWithoutComparer()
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
       mov       rcx,16607401F98
       mov       rsi,[rcx]
       test      rsi,rsi
       je        near ptr M00_L20
M00_L00:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rax,16607400068
       mov       rbp,[rax]
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rdi+8],eax
       lea       rcx,[rdi+60]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       test      rbx,rbx
       je        near ptr M00_L21
       xor       ecx,ecx
       mov       [rdi+68],rcx
       lea       rcx,[rdi+70]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rbp
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,[rdi+60]
       call      qword ptr [7FFC89CE7810]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       rbx,rax
       mov       esi,[rbx+8]
       cmp       esi,1
       jle       near ptr M00_L22
       mov       edx,esi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rdi+78]
       mov       rcx,16607400A08
       cmp       r13,[rcx]
       je        near ptr M00_L23
M00_L01:
       mov       r12,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       mov       rcx,r12
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+40],rax
       mov       rdx,[rdi+70]
       movzx     r8d,byte ptr [rdi+90]
       mov       [rsp+0B4],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+40]
       lea       rcx,[rax+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13,[rsp+40]
       mov       ecx,[rsp+0B4]
       mov       [r13+28],cl
       xor       ecx,ecx
       mov       [r13+18],rcx
       mov       rax,r13
       cmp       qword ptr [rdi+68],0
       jne       near ptr M00_L24
M00_L02:
       mov       rdi,rax
       mov       r13d,esi
       cmp       [rdi],r12
       jne       near ptr M00_L26
       mov       rax,[rdi+8]
       mov       [rsp+30],rax
       mov       rdx,16607401F78
       cmp       rax,[rdx]
       je        near ptr M00_L19
       mov       edx,r13d
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+28],rax
       xor       r10d,r10d
       mov       r9,[rsp+30]
       test      r9,r9
       je        near ptr M00_L05
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r9+18],rdx
       jne       short M00_L05
M00_L03:
       mov       edx,r10d
       imul      rdx,50
       lea       r9,[rbx+rdx+10]
       mov       r8,[r9+28]
       vmovdqu   ymm0,ymmword ptr [r9]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [r9+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [r9+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       [rsp+0B0],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+0B0]
       inc       r10d
       cmp       esi,r10d
       jle       near ptr M00_L07
       mov       rax,[rsp+28]
       jmp       short M00_L03
       nop       dword ptr [rax]
       nop       dword ptr [rax]
M00_L04:
       mov       rax,[rsp+28]
M00_L05:
       cmp       r10d,esi
       jae       near ptr M00_L28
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
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r9+18],rdx
       jne       near ptr M00_L25
M00_L06:
       mov       edx,[rsp+0B0]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       esi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+30]
       jg        near ptr M00_L04
M00_L07:
       lea       rcx,[rdi+20]
       mov       rdx,[rsp+28]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rdi+18]
       test      rcx,rcx
       jne       near ptr M00_L18
M00_L08:
       mov       edx,r13d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+38],rax
       lea       rcx,[rax+10]
       xor       edx,edx
       mov       r8d,r13d
       lea       r8,[rcx+r8*4]
       cmp       r13d,8
       jl        short M00_L10
       vmovups   ymm0,[7FFC89DDB460]
       vbroadcastss ymm1,dword ptr [7FFC89DDB480]
       lea       rdx,[r8-20]
M00_L09:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rdx
       jbe       short M00_L09
       vmovd     edx,xmm0
M00_L10:
       cmp       rcx,r8
       jb        near ptr M00_L16
M00_L11:
       cmp       [rdi],r12
       jne       near ptr M00_L27
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rcx,rdi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D20CB0
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+58],rax
       lea       rcx,[r12+8]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,[rsp+58]
       mov       [r12+18],rdi
       mov       rdi,[rsp+38]
       lea       rcx,[rdi+10]
       mov       [rsp+48],rcx
       mov       [rsp+50],r13d
       lea       rcx,[rsp+48]
       mov       rdx,r12
       call      qword ptr [7FFC89A0C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M00_L12:
       xor       r13d,r13d
       test      r15d,r15d
       jle       short M00_L14
       cmp       esi,r15d
       jl        short M00_L17
       xor       r13d,r13d
M00_L13:
       imul      rcx,r13,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r12d,[rdi+r13+10]
       cmp       r12d,esi
       jae       near ptr M00_L28
       mov       edx,r12d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       r13,4
       dec       r15d
       jne       short M00_L13
M00_L14:
       mov       rax,rbp
M00_L15:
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
M00_L16:
       lea       r10d,[rdx+1]
       mov       [rcx],edx
       add       rcx,4
       cmp       rcx,r8
       mov       edx,r10d
       jb        short M00_L16
       jmp       near ptr M00_L11
M00_L17:
       mov       ecx,r13d
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       r13d,esi
       jae       near ptr M00_L28
       mov       edx,r13d
       mov       r12d,[rdi+rdx*4+10]
       cmp       r12d,esi
       jae       near ptr M00_L28
       mov       edx,r12d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       r13d
       cmp       r13d,r15d
       jl        short M00_L17
       jmp       short M00_L14
M00_L18:
       mov       rdx,rbx
       mov       r8d,r13d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L08
M00_L19:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896858D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       int       3
M00_L20:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,16607401F90
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC89686BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,16607401F98
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L21:
       mov       ecx,11
       call      qword ptr [7FFC898A7E58]
       int       3
M00_L22:
       mov       rax,rbx
       jmp       near ptr M00_L15
M00_L23:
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
       jmp       near ptr M00_L01
M00_L24:
       mov       rcx,[rdi+68]
       mov       rdx,r13
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rdi,rax
       mov       rax,rdi
       jmp       near ptr M00_L02
M00_L25:
       mov       [rsp+88],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+28]
       jmp       near ptr M00_L06
M00_L26:
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,r13d
       mov       rax,[rdi]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L08
M00_L27:
       mov       rax,[rsp+38]
       lea       r9d,[r13-1]
       mov       rcx,rdi
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[rdi]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       rdi,[rsp+38]
       jmp       near ptr M00_L12
M00_L28:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1469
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
       je        short M01_L01
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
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
       jne       near ptr M01_L33
M01_L02:
       test      rsi,rsi
       je        near ptr M01_L41
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L34
       mov       ebx,[rsi+8]
M01_L03:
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
M01_L04:
       mov       rax,rbx
M01_L05:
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
M01_L06:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M01_L32
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89CE7810]
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M01_L26
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rsi+78]
       mov       rcx,16607400A08
       cmp       r13,[rcx]
       je        near ptr M01_L27
M01_L07:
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
       jne       near ptr M01_L28
M01_L08:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M01_L30
       mov       rdx,r13
       mov       r12,[rdx+8]
       mov       rdx,16607401F78
       cmp       r12,[rdx]
       je        near ptr M01_L25
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+40],rax
       xor       r10d,r10d
       test      r12,r12
       je        near ptr M01_L11
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       short M01_L11
       nop       dword ptr [rax]
M01_L09:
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
       jle       near ptr M01_L13
       mov       rax,[rsp+40]
       jmp       short M01_L09
       nop       dword ptr [rax+rax]
M01_L10:
       mov       rax,[rsp+40]
M01_L11:
       cmp       r10d,edi
       jae       near ptr M01_L42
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
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M01_L29
M01_L12:
       mov       edx,[rsp+0B0]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       jg        short M01_L10
M01_L13:
       lea       rcx,[r13+20]
       mov       rdx,[rsp+40]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[r13+18]
       test      rcx,rcx
       jne       near ptr M01_L24
M01_L14:
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,esi
       lea       rdx,[rcx+rdx*4]
       cmp       esi,8
       jl        short M01_L16
       vmovups   ymm0,[7FFC89DDA860]
       vbroadcastss ymm1,dword ptr [7FFC89DDA880]
       lea       rax,[rdx-20]
M01_L15:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M01_L15
       vmovd     eax,xmm0
M01_L16:
       cmp       rcx,rdx
       jb        near ptr M01_L22
M01_L17:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M01_L31
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D20CB0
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
M01_L18:
       xor       esi,esi
       test      r15d,r15d
       jle       short M01_L20
       cmp       edi,r15d
       jl        short M01_L23
       xor       esi,esi
M01_L19:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M01_L42
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rsi,4
       dec       r15d
       jne       short M01_L19
M01_L20:
       mov       rax,rbp
M01_L21:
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
M01_L22:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M01_L22
       jmp       near ptr M01_L17
M01_L23:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M01_L42
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M01_L42
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       esi
       cmp       esi,r15d
       jl        short M01_L23
       jmp       short M01_L20
M01_L24:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L14
M01_L25:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896858D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       int       3
M01_L26:
       mov       rax,rbx
       jmp       near ptr M01_L21
M01_L27:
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
       jmp       near ptr M01_L07
M01_L28:
       mov       rcx,[rsi+68]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M01_L08
M01_L29:
       mov       [rsp+88],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r8,rax
       mov       rax,[rsp+40]
       jmp       near ptr M01_L12
M01_L30:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L14
M01_L31:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M01_L18
M01_L32:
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
M01_L33:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M01_L02
M01_L34:
       mov       rcx,rsi
       mov       r11,7FFC895D0988
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L03
M01_L35:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L04
M01_L36:
       mov       rcx,rax
       call      qword ptr [7FFC89C4ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L04
M01_L37:
       mov       rcx,rax
       call      qword ptr [7FFC89685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L04
M01_L38:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89CE7048]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L04
M01_L39:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895D0990
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L04
M01_L40:
       mov       rax,1A69C517140
       jmp       near ptr M01_L05
M01_L41:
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
M01_L42:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1773
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+28]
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
       call      qword ptr [7FFC89D657D0]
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
       mov       r9,16607400A10
       mov       r9,[r9]
       mov       r9,[r9+8]
       movsxd    r11,r10d
       mov       rbx,9E3779B97F4A7C15
       imul      r11,rbx
       movzx     ebx,byte ptr [r9+10]
       shrx      r11,r11,rbx
       xor       ebx,ebx
M04_L00:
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
       jne       short M04_L01
       mov       rbp,rax
       sub       rbp,r14
       mov       r14,rdx
       sub       r14,r15
       or        rbp,r14
       mov       r14,r8
       sub       r14,r13
       or        rbp,r14
       jne       short M04_L01
       mov       rax,[rsi+28]
       and       edi,0FFFFFFFE
       cmp       edi,[rsi]
       jne       short M04_L02
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M04_L01:
       test      edi,edi
       je        short M04_L02
       inc       ebx
       add       r11d,ebx
       mov       esi,[r9+8]
       add       esi,0FFFFFFFE
       and       r11d,esi
       cmp       ebx,8
       jl        short M04_L00
M04_L02:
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
       jle       short M05_L00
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
M05_L00:
       add       rsp,30
       pop       rbp
       ret
       sub       rsp,28
       mov       rcx,[rbp+18]
       call      qword ptr [7FFC89D67E10]
       lea       rax,[M05_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D67E28]
       lea       rax,[M05_L00]
       add       rsp,28
       ret
; Total bytes of code 133
```
```assembly
; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       sub       rsp,28
       cmp       r8,4000
       ja        short M06_L02
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M06_L01
M06_L00:
       add       rsp,28
       ret
M06_L01:
       call      CORINFO_HELP_POLL_GC
       jmp       short M06_L00
M06_L02:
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
       je        near ptr M07_L05
       mov       rcx,[rbx]
       cmp       rcx,rsi
       je        near ptr M07_L04
       mov       rax,16607400038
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
       mov       rcx,7FFC89DB3384
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFC89686340]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny_NoCacheLookup(Void*, System.Object)
M07_L03:
       cmp       r9d,[r10]
       jne       short M07_L02
       cmp       r11d,1
       jne       short M07_L02
       mov       rcx,7FFC89DB3378
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M07_L05
M07_L04:
       mov       rcx,7FFC89DB3380
       call      CORINFO_HELP_COUNTPROFILE32
M07_L05:
       mov       rcx,7FFC89DB337C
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
       je        short M08_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M08_L00:
       call      qword ptr [7FFC89D67AE0]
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
       jle       short M09_L03
       mov       rcx,[rcx+240]
       mov       rax,[rcx+10]
       test      rax,rax
       je        short M09_L03
M09_L00:
       mov       rbx,[rax+10]
       test      rbx,rbx
       je        short M09_L02
M09_L01:
       mov       rcx,7FFC89DA3C08
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
M09_L02:
       mov       rcx,16607400110
       mov       rbx,[rcx]
       test      rbx,rbx
       jne       short M09_L05
       mov       rcx,166074000F0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        short M09_L04
       mov       rcx,7FFC89DA3C10
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M09_L01
M09_L03:
       mov       ecx,2
       call      qword ptr [7FFC89D67108]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M09_L00
M09_L04:
       mov       rcx,7FFC89DA3C0C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFC89DA3C08
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFC898A5E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
M09_L05:
       mov       rcx,7FFC89DA3C14
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M09_L01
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
       jne       short M10_L00
       mov       [rbx+10],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M10_L00:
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
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark.OrderWithComparer()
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
       mov       rax,14C18C01F78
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
       mov       rcx,14C18C01F88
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
       mov       rcx,14C18C01F78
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
       vmovups   ymm0,[7FFC89DFB660]
       vbroadcastss ymm1,dword ptr [7FFC89DFB680]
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
       mov       rax,14C18C01F88
       cmp       rcx,[rax]
       je        near ptr M00_L22
M00_L07:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D40238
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
       call      qword ptr [7FFC89A2C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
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
       call      qword ptr [7FFC898C7E58]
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
       mov       r8,7FFC89D088B8
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       r13,[rsp+28]
       jmp       near ptr M00_L08
M00_L23:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+30],rax
       mov       rcx,rax
       mov       rdx,r13
       mov       r8,7FFC89D088D0
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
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
       mov       rdx,14C18C01F78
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
       vmovups   ymm0,[7FFC89DFAF20]
       vbroadcastss ymm1,dword ptr [7FFC89DFAF40]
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
       mov       rdx,14C18C01F88
       cmp       rcx,[rdx]
       je        near ptr M01_L28
M01_L14:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rsi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D40238
       call      qword ptr [7FFC896A5920]; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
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
       call      qword ptr [7FFC89A2C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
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
       mov       r8,7FFC89D088B8
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       jmp       near ptr M01_L15
M01_L29:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89D088D0
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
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
       call      qword ptr [7FFC89D07048]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L04
M01_L38:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895F0A20
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L04
M01_L39:
       mov       rax,18CADDE7140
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
       mov       r9,14C18C00A10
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
       call      qword ptr [7FFC89D87DF8]
       lea       rax,[M03_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D87E10]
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
       call      qword ptr [7FFC89D87AC8]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark.OrderByWithoutComparer()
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
       mov       rcx,18C87C01F98
       mov       rsi,[rcx]
       test      rsi,rsi
       je        near ptr M00_L20
M00_L00:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rax,18C87C00068
       mov       rbp,[rax]
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rdi+8],eax
       lea       rcx,[rdi+60]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       test      rbx,rbx
       je        near ptr M00_L21
       xor       ecx,ecx
       mov       [rdi+68],rcx
       lea       rcx,[rdi+70]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rbp
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,[rdi+60]
       call      qword ptr [7FFC89CE7840]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       rbx,rax
       mov       esi,[rbx+8]
       cmp       esi,1
       jle       near ptr M00_L22
       mov       edx,esi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rdi+78]
       mov       rcx,18C87C00A08
       cmp       r13,[rcx]
       je        near ptr M00_L23
M00_L01:
       mov       r12,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       mov       rcx,r12
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+40],rax
       mov       rdx,[rdi+70]
       movzx     r8d,byte ptr [rdi+90]
       mov       [rsp+0B4],r8d
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rsp+40]
       lea       rcx,[rax+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13,[rsp+40]
       mov       ecx,[rsp+0B4]
       mov       [r13+28],cl
       xor       ecx,ecx
       mov       [r13+18],rcx
       mov       rax,r13
       cmp       qword ptr [rdi+68],0
       jne       near ptr M00_L24
M00_L02:
       mov       rdi,rax
       mov       r13d,esi
       cmp       [rdi],r12
       jne       near ptr M00_L26
       mov       rax,[rdi+8]
       mov       [rsp+30],rax
       mov       rdx,18C87C01F78
       cmp       rax,[rdx]
       je        near ptr M00_L19
       mov       edx,r13d
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+28],rax
       xor       r10d,r10d
       mov       r9,[rsp+30]
       test      r9,r9
       je        near ptr M00_L05
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r9+18],rdx
       jne       short M00_L05
M00_L03:
       mov       edx,r10d
       imul      rdx,50
       lea       r9,[rbx+rdx+10]
       mov       r8,[r9+28]
       vmovdqu   ymm0,ymmword ptr [r9]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [r9+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [r9+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       [rsp+0B0],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r10d,[rsp+0B0]
       inc       r10d
       cmp       esi,r10d
       jle       near ptr M00_L07
       mov       rax,[rsp+28]
       jmp       short M00_L03
       nop       dword ptr [rax]
       nop       dword ptr [rax]
M00_L04:
       mov       rax,[rsp+28]
M00_L05:
       cmp       r10d,esi
       jae       near ptr M00_L28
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
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r9+18],rdx
       jne       near ptr M00_L25
M00_L06:
       mov       edx,[rsp+0B0]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       esi,ecx
       mov       r10d,ecx
       mov       r9,[rsp+30]
       jg        near ptr M00_L04
M00_L07:
       lea       rcx,[rdi+20]
       mov       rdx,[rsp+28]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rdi+18]
       test      rcx,rcx
       jne       near ptr M00_L18
M00_L08:
       mov       edx,r13d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+38],rax
       lea       rcx,[rax+10]
       xor       edx,edx
       mov       r8d,r13d
       lea       r8,[rcx+r8*4]
       cmp       r13d,8
       jl        short M00_L10
       vmovups   ymm0,[7FFC89DDBD80]
       vbroadcastss ymm1,dword ptr [7FFC89DDBDA0]
       lea       rdx,[r8-20]
M00_L09:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rdx
       jbe       short M00_L09
       vmovd     edx,xmm0
M00_L10:
       cmp       rcx,r8
       jae       short M00_L12
M00_L11:
       lea       r10d,[rdx+1]
       mov       [rcx],edx
       add       rcx,4
       cmp       rcx,r8
       mov       edx,r10d
       jb        short M00_L11
M00_L12:
       cmp       [rdi],r12
       jne       near ptr M00_L27
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rcx,rdi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D102D8
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+58],rax
       lea       rcx,[r12+8]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,[rsp+58]
       mov       [r12+18],rdi
       mov       rdi,[rsp+38]
       lea       rcx,[rdi+10]
       mov       [rsp+48],rcx
       mov       [rsp+50],r13d
       lea       rcx,[rsp+48]
       mov       rdx,r12
       call      qword ptr [7FFC89A0C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M00_L13:
       xor       r13d,r13d
       test      r15d,r15d
       jle       short M00_L15
       cmp       esi,r15d
       jl        short M00_L17
       xor       r13d,r13d
M00_L14:
       imul      rcx,r13,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r12d,[rdi+r13+10]
       cmp       r12d,esi
       jae       near ptr M00_L28
       mov       edx,r12d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       r13,4
       dec       r15d
       jne       short M00_L14
M00_L15:
       mov       rax,rbp
M00_L16:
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
M00_L17:
       mov       ecx,r13d
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       r13d,esi
       jae       near ptr M00_L28
       mov       edx,r13d
       mov       r12d,[rdi+rdx*4+10]
       cmp       r12d,esi
       jae       near ptr M00_L28
       mov       edx,r12d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       r13d
       cmp       r13d,r15d
       jl        short M00_L17
       jmp       short M00_L15
M00_L18:
       mov       rdx,rbx
       mov       r8d,r13d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L08
M00_L19:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896858D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       int       3
M00_L20:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,18C87C01F90
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC89686BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,18C87C01F98
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L21:
       mov       ecx,11
       call      qword ptr [7FFC898A7E58]
       int       3
M00_L22:
       mov       rax,rbx
       jmp       near ptr M00_L16
M00_L23:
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
       jmp       near ptr M00_L01
M00_L24:
       mov       rcx,[rdi+68]
       mov       rdx,r13
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rdi,rax
       mov       rax,rdi
       jmp       near ptr M00_L02
M00_L25:
       mov       [rsp+88],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r9+8]
       call      qword ptr [r9+18]
       mov       r8,rax
       mov       rax,[rsp+28]
       jmp       near ptr M00_L06
M00_L26:
       mov       rcx,rdi
       mov       rdx,rbx
       mov       r8d,r13d
       mov       rax,[rdi]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L08
M00_L27:
       mov       rax,[rsp+38]
       lea       r9d,[r13-1]
       mov       rcx,rdi
       mov       rdx,rax
       xor       r8d,r8d
       mov       r10,[rdi]
       mov       r10,[r10+40]
       call      qword ptr [r10+30]
       mov       rdi,[rsp+38]
       jmp       near ptr M00_L13
M00_L28:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1460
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
       je        short M01_L01
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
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
       jne       near ptr M01_L33
M01_L02:
       test      rsi,rsi
       je        near ptr M01_L41
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L34
       mov       ebx,[rsi+8]
M01_L03:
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
M01_L04:
       mov       rax,rbx
M01_L05:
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
M01_L06:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M01_L32
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89CE7840]
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M01_L26
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rsi+78]
       mov       rcx,18C87C00A08
       cmp       r13,[rcx]
       je        near ptr M01_L27
M01_L07:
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
       jne       near ptr M01_L28
M01_L08:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M01_L30
       mov       rdx,r13
       mov       r12,[rdx+8]
       mov       rdx,18C87C01F78
       cmp       r12,[rdx]
       je        near ptr M01_L25
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+40],rax
       xor       r10d,r10d
       test      r12,r12
       je        near ptr M01_L11
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       short M01_L11
       nop       dword ptr [rax]
M01_L09:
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
       jle       near ptr M01_L13
       mov       rax,[rsp+40]
       jmp       short M01_L09
       nop       dword ptr [rax+rax]
M01_L10:
       mov       rax,[rsp+40]
M01_L11:
       cmp       r10d,edi
       jae       near ptr M01_L42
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
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M01_L29
M01_L12:
       mov       edx,[rsp+0B0]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       jg        short M01_L10
M01_L13:
       lea       rcx,[r13+20]
       mov       rdx,[rsp+40]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[r13+18]
       test      rcx,rcx
       jne       near ptr M01_L24
M01_L14:
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,esi
       lea       rdx,[rcx+rdx*4]
       cmp       esi,8
       jl        short M01_L16
       vmovups   ymm0,[7FFC89DDAA00]
       vbroadcastss ymm1,dword ptr [7FFC89DDAA20]
       lea       rax,[rdx-20]
M01_L15:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M01_L15
       vmovd     eax,xmm0
M01_L16:
       cmp       rcx,rdx
       jae       short M01_L18
M01_L17:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M01_L17
M01_L18:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M01_L31
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D102D8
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
M01_L19:
       xor       esi,esi
       test      r15d,r15d
       jle       short M01_L21
       cmp       edi,r15d
       jl        short M01_L23
       xor       esi,esi
M01_L20:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M01_L42
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rsi,4
       dec       r15d
       jne       short M01_L20
M01_L21:
       mov       rax,rbp
M01_L22:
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
M01_L23:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M01_L42
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M01_L42
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       esi
       cmp       esi,r15d
       jl        short M01_L23
       jmp       short M01_L21
M01_L24:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L14
M01_L25:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896858D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       int       3
M01_L26:
       mov       rax,rbx
       jmp       near ptr M01_L22
M01_L27:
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
       jmp       near ptr M01_L07
M01_L28:
       mov       rcx,[rsi+68]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M01_L08
M01_L29:
       mov       [rsp+88],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r8,rax
       mov       rax,[rsp+40]
       jmp       near ptr M01_L12
M01_L30:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L14
M01_L31:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M01_L19
M01_L32:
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
M01_L33:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M01_L02
M01_L34:
       mov       rcx,rsi
       mov       r11,7FFC895D0988
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L03
M01_L35:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L04
M01_L36:
       mov       rcx,rax
       call      qword ptr [7FFC89C4ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L04
M01_L37:
       mov       rcx,rax
       call      qword ptr [7FFC89685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L04
M01_L38:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89CE7048]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L04
M01_L39:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895D0990
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L04
M01_L40:
       mov       rax,1CD1CD97140
       jmp       near ptr M01_L05
M01_L41:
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
       jmp       qword ptr [7FFC89CEC438]
M01_L42:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1764
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+28]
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
       call      qword ptr [7FFC89D657E8]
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
       mov       r9,18C87C00A10
       mov       r9,[r9]
       mov       r9,[r9+8]
       movsxd    r11,r10d
       mov       rbx,9E3779B97F4A7C15
       imul      r11,rbx
       movzx     ebx,byte ptr [r9+10]
       shrx      r11,r11,rbx
       xor       ebx,ebx
M04_L00:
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
       jne       short M04_L01
       mov       rbp,rax
       sub       rbp,r14
       mov       r14,rdx
       sub       r14,r15
       or        rbp,r14
       mov       r14,r8
       sub       r14,r13
       or        rbp,r14
       jne       short M04_L01
       mov       rax,[rsi+28]
       and       edi,0FFFFFFFE
       cmp       edi,[rsi]
       jne       short M04_L02
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M04_L01:
       test      edi,edi
       je        short M04_L02
       inc       ebx
       add       r11d,ebx
       mov       esi,[r9+8]
       add       esi,0FFFFFFFE
       and       r11d,esi
       cmp       ebx,8
       jl        short M04_L00
M04_L02:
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
       jle       short M05_L00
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
M05_L00:
       add       rsp,30
       pop       rbp
       ret
       sub       rsp,28
       mov       rcx,[rbp+18]
       call      qword ptr [7FFC89D67E40]
       lea       rax,[M05_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D67E58]
       lea       rax,[M05_L00]
       add       rsp,28
       ret
; Total bytes of code 133
```
```assembly
; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       sub       rsp,28
       cmp       r8,4000
       ja        short M06_L02
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M06_L01
M06_L00:
       add       rsp,28
       ret
M06_L01:
       call      CORINFO_HELP_POLL_GC
       jmp       short M06_L00
M06_L02:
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
       je        near ptr M07_L05
       mov       rcx,[rbx]
       cmp       rcx,rsi
       je        near ptr M07_L04
       mov       rax,18C87C00038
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
       mov       rcx,7FFC89DC2EE4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFC89686340]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny_NoCacheLookup(Void*, System.Object)
M07_L03:
       cmp       r9d,[r10]
       jne       short M07_L02
       cmp       r11d,1
       jne       short M07_L02
       mov       rcx,7FFC89DC2ED8
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M07_L05
M07_L04:
       mov       rcx,7FFC89DC2EE0
       call      CORINFO_HELP_COUNTPROFILE32
M07_L05:
       mov       rcx,7FFC89DC2EDC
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
       je        short M08_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M08_L00:
       call      qword ptr [7FFC89D67AE0]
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
       jle       short M09_L03
       mov       rcx,[rcx+240]
       mov       rax,[rcx+10]
       test      rax,rax
       je        short M09_L03
M09_L00:
       mov       rbx,[rax+10]
       test      rbx,rbx
       je        short M09_L02
M09_L01:
       mov       rcx,7FFC89DA3750
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
M09_L02:
       mov       rcx,18C87C00110
       mov       rbx,[rcx]
       test      rbx,rbx
       jne       short M09_L05
       mov       rcx,18C87C000F0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        short M09_L04
       mov       rcx,7FFC89DA3758
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M09_L01
M09_L03:
       mov       ecx,2
       call      qword ptr [7FFC89D67120]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M09_L00
M09_L04:
       mov       rcx,7FFC89DA3754
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFC89DA3750
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFC898A5E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
M09_L05:
       mov       rcx,7FFC89DA375C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M09_L01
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
       jne       short M10_L00
       mov       [rbx+10],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M10_L00:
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

