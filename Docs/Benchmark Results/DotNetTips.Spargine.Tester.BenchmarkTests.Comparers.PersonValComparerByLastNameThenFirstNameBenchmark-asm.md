## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark.OrderWithComparer()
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
       mov       rax,17FDC001F80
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
       mov       rcx,17FDC001F90
       test      rdx,rdx
       cmove     rdx,[rcx]
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,[rdi+60]
       call      qword ptr [7FFC89CE7798]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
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
       mov       rcx,17FDC001F80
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
       vmovups   ymm0,[7FFC89DEF3E0]
       lea       rax,[rdx-20]
       nop
M00_L03:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,[7FFC89DEF400]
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
       mov       rax,17FDC001F90
       cmp       rcx,[rax]
       je        near ptr M00_L22
M00_L06:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D19320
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
       jl        short M00_L12
       jmp       short M00_L10
M00_L13:
       mov       ecx,11
       call      qword ptr [7FFC898BC6F0]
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
       call      qword ptr [7FFC896957A0]; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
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
       mov       r8,7FFC89CE8840
       call      qword ptr [7FFC89696BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       r13,[rsp+28]
       jmp       near ptr M00_L07
M00_L23:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+30],rax
       mov       rcx,rax
       mov       rdx,r13
       mov       r8,7FFC89CE8858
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
       call      qword ptr [7FFC89CE7798]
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
       mov       rdx,17FDC001F80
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
       vmovups   ymm0,[7FFC89DEEE20]
       lea       rdx,[r8-20]
       nop       dword ptr [rax+rax]
M01_L05:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,[7FFC89DEEE40]
       add       rcx,20
       cmp       rcx,rdx
       jbe       short M01_L05
       vmovd     edx,xmm0
M01_L06:
       cmp       rcx,r8
       jb        near ptr M01_L29
M01_L07:
       mov       rbp,[rsp+60]
       cmp       [rsi],rbp
       jne       near ptr M01_L32
       cmp       qword ptr [rsi+18],0
       jne       short M01_L08
       mov       rcx,[rsi+10]
       mov       rdx,17FDC001F90
       cmp       rcx,[rdx]
       je        near ptr M01_L30
M01_L08:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rsi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D19320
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
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M01_L35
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
       jbe       short M01_L18
       mov       rcx,rax
       call      qword ptr [7FFC89D75CE0]
       jmp       short M01_L19
M01_L18:
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M01_L36
M01_L19:
       mov       rax,rbx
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
       call      qword ptr [7FFC896957A0]; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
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
       mov       r8,7FFC89CE8840
       call      qword ptr [7FFC89696BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       jmp       near ptr M01_L09
M01_L31:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89CE8858
       call      qword ptr [7FFC89696BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       jmp       near ptr M01_L09
M01_L32:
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
       mov       ebx,eax
       jmp       near ptr M01_L17
M01_L36:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L19
M01_L37:
       mov       rcx,rax
       call      qword ptr [7FFC89695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L19
M01_L38:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89CE6FE8]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L19
M01_L39:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895E0AD0
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L19
M01_L40:
       mov       rax,1C070FB7140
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
       jmp       qword ptr [7FFC89CEC390]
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
       mov       r9,17FDC000A10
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
       call      qword ptr [7FFC89D7E8E0]
       lea       rax,[M03_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D7E8F8]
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
       jmp       qword ptr [7FFC89D75CE0]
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
       call      qword ptr [7FFC89D75C68]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark.OrderByWithoutComparer()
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
       mov       rcx,1445CC01F98
       mov       rsi,[rcx]
       test      rsi,rsi
       je        near ptr M00_L27
M00_L00:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rax,1445CC00068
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
       mov       rcx,1445CC01FA0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        near ptr M00_L28
M00_L01:
       mov       rcx,rdi
       mov       rdx,offset MT_System.Linq.IOrderedEnumerable<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D39F58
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
       jne       near ptr M00_L07
       xor       esi,esi
M00_L02:
       test      rsi,rsi
       je        near ptr M00_L08
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M00_L41
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89D077E0]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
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
       mov       rcx,1445CC00A08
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
       call      qword ptr [7FFC89D39A88]; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       r13,rax
M00_L04:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M00_L38
       mov       r12,[r13+8]
       mov       rdx,1445CC01F78
       cmp       r12,[rdx]
       je        near ptr M00_L36
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+40],rax
       xor       r10d,r10d
       test      r12,r12
       je        near ptr M00_L14
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M00_L14
M00_L05:
       mov       edx,r10d
       imul      rdx,50
       lea       r12,[rbx+rdx+10]
       mov       r8,[r12+18]
       vmovdqu   ymm0,ymmword ptr [r12]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [r12+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [r12+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       test      r8,r8
       je        near ptr M00_L33
M00_L06:
       mov       [rsp+0B0],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r12d,[rsp+0B0]
       inc       r12d
       cmp       edi,r12d
       mov       r10d,r12d
       jle       near ptr M00_L16
       mov       rax,[rsp+40]
       jmp       short M00_L05
M00_L07:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M00_L02
       nop       dword ptr [rax]
       nop       dword ptr [rax+rax]
M00_L08:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M00_L09
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M00_L42
M00_L09:
       test      rsi,rsi
       je        near ptr M00_L50
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L43
       mov       ebx,[rsi+8]
M00_L10:
       test      ebx,ebx
       je        near ptr M00_L49
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L48
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M00_L47
       cmp       edi,[rsi+8]
       ja        near ptr M00_L47
       cmp       edi,[rbx+8]
       ja        near ptr M00_L47
       mov       r8d,edi
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M00_L46
       cmp       r8,4000
       ja        near ptr M00_L45
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M00_L44
M00_L11:
       mov       rax,rbx
M00_L12:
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
M00_L13:
       mov       rax,[rsp+40]
M00_L14:
       cmp       r10d,edi
       jae       near ptr M00_L51
       mov       [rsp+0B0],r10d
       mov       edx,r10d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+18]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M00_L34
       test      r8,r8
       je        near ptr M00_L35
M00_L15:
       mov       edx,[rsp+0B0]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       jg        near ptr M00_L13
M00_L16:
       lea       rcx,[r13+20]
       mov       rdx,[rsp+40]
       call      CORINFO_HELP_ASSIGN_REF
M00_L17:
       mov       rcx,[r13+18]
       test      rcx,rcx
       je        short M00_L18
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M00_L37
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFC89D3A798]; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
M00_L18:
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,esi
       lea       rdx,[rcx+rdx*4]
       cmp       esi,8
       jl        short M00_L20
       vmovups   ymm0,[7FFC89DFD400]
       vbroadcastss ymm1,dword ptr [7FFC89DFD420]
       lea       rax,[rdx-20]
M00_L19:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M00_L19
       vmovd     eax,xmm0
M00_L20:
       cmp       rcx,rdx
       jb        near ptr M00_L39
M00_L21:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M00_L40
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D30D68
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
M00_L22:
       xor       esi,esi
       test      r15d,r15d
       jle       short M00_L24
       cmp       edi,r15d
       jl        short M00_L26
       xor       esi,esi
M00_L23:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M00_L51
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rsi,4
       dec       r15d
       jne       short M00_L23
M00_L24:
       mov       rax,rbp
M00_L25:
       jmp       near ptr M00_L12
M00_L26:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M00_L51
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M00_L51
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
       jmp       short M00_L24
M00_L27:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,1445CC01F90
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1445CC01F98
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L28:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rdx,1445CC01F90
       mov       rdx,[rdx]
       mov       rcx,rbx
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1445CC01FA0
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L01
M00_L29:
       mov       ecx,11
       call      qword ptr [7FFC898C7E58]
       int       3
M00_L30:
       mov       rax,rbx
       jmp       near ptr M00_L25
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
       mov       r8,184F1A60008
       jmp       near ptr M00_L06
M00_L34:
       mov       [rsp+78],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r8,rax
       mov       rax,[rsp+40]
       jmp       near ptr M00_L15
M00_L35:
       mov       r8,184F1A60008
       jmp       near ptr M00_L15
M00_L36:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896A58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[r13+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L17
M00_L37:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L18
M00_L38:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L18
M00_L39:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M00_L39
       jmp       near ptr M00_L21
M00_L40:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M00_L22
M00_L41:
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
M00_L42:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M00_L09
M00_L43:
       mov       rcx,rsi
       mov       r11,7FFC895F09E8
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M00_L10
M00_L44:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M00_L11
M00_L45:
       mov       rcx,rax
       call      qword ptr [7FFC89C6ECA0]
       jmp       near ptr M00_L11
M00_L46:
       mov       rcx,rax
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L11
M00_L47:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89D07048]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M00_L11
M00_L48:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895F09F0
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M00_L11
M00_L49:
       mov       rax,184F1A67140
       jmp       near ptr M00_L12
M00_L50:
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
M00_L51:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 2239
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
       mov       r9,1445CC00A10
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
       jne       near ptr M02_L18
       xor       esi,esi
M02_L01:
       test      rsi,rsi
       je        near ptr M02_L19
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M02_L33
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89D077E0]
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
       mov       rcx,1445CC00A08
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
       call      qword ptr [7FFC89D39A88]; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       r13,rax
M02_L03:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M02_L30
       mov       r12,r13
       mov       rax,[r12+8]
       mov       [rsp+38],rax
       mov       rdx,1445CC01F78
       cmp       rax,[rdx]
       je        near ptr M02_L28
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r12,rax
       xor       eax,eax
       jmp       short M02_L06
M02_L04:
       test      r8,r8
       je        near ptr M02_L27
M02_L05:
       movsxd    rdx,dword ptr [rsp+40]
       mov       rcx,r12
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       rcx,[rsp+40]
       inc       ecx
       cmp       edi,ecx
       mov       rax,rcx
       jle       near ptr M02_L08
M02_L06:
       mov       [rsp+40],rax
       imul      rdx,rax,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+18]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       r10,[rsp+38]
       cmp       [r10+18],rdx
       je        short M02_L04
       mov       [rsp+78],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r10+8]
       call      qword ptr [r10+18]
       mov       r8,rax
       jmp       near ptr M02_L05
M02_L07:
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
       jl        short M02_L07
       jmp       near ptr M02_L16
M02_L08:
       lea       rcx,[r13+20]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
M02_L09:
       mov       rcx,[r13+18]
       test      rcx,rcx
       je        short M02_L10
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M02_L29
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFC89D3A798]; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
M02_L10:
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,esi
       lea       rdx,[rcx+rdx*4]
       cmp       esi,8
       jl        short M02_L12
       vmovups   ymm0,[7FFC89DFC5A0]
       vbroadcastss ymm1,dword ptr [7FFC89DFC5C0]
       lea       rax,[rdx-20]
M02_L11:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M02_L11
       vmovd     eax,xmm0
M02_L12:
       cmp       rcx,rdx
       jb        near ptr M02_L31
M02_L13:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M02_L32
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+30],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D30D68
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
M02_L14:
       xor       esi,esi
       test      r15d,r15d
       jle       short M02_L16
       cmp       edi,r15d
       jl        near ptr M02_L07
       xor       esi,esi
M02_L15:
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
       jne       short M02_L15
M02_L16:
       mov       rax,rbp
M02_L17:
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
M02_L18:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M02_L01
M02_L19:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M02_L20
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M02_L34
M02_L20:
       test      rsi,rsi
       je        near ptr M02_L42
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M02_L35
       mov       ebx,[rsi+8]
M02_L21:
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
M02_L22:
       mov       rax,rbx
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
       mov       rax,rbx
       jmp       near ptr M02_L17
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
       mov       r8,184F1A60008
       jmp       near ptr M02_L05
M02_L28:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896A58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[r12+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M02_L09
M02_L29:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M02_L10
M02_L30:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M02_L10
M02_L31:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M02_L31
       jmp       near ptr M02_L13
M02_L32:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M02_L14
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
       jmp       near ptr M02_L20
M02_L35:
       mov       rcx,rsi
       mov       r11,7FFC895F09D8
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M02_L21
M02_L36:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M02_L22
M02_L37:
       mov       rcx,rax
       call      qword ptr [7FFC89C6ECA0]
       jmp       near ptr M02_L22
M02_L38:
       mov       rcx,rax
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M02_L22
M02_L39:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89D07048]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M02_L22
M02_L40:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895F09E0
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M02_L22
M02_L41:
       mov       rax,184F1A67140
       jmp       near ptr M02_L23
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
       jmp       qword ptr [7FFC89D0C3D8]
M02_L43:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1710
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
       mov       rcx,1445CC00A08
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
       mov       rcx,1445CC00A08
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
       call      qword ptr [7FFC89D39A88]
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
       mov       rdx,7FFC89D43FF8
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
       mov       rdx,7FFC89D44010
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
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+18]
       mov       rcx,184F1A60008
       test      rax,rax
       cmove     rax,rcx
       ret
; Total bytes of code 22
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
       call      qword ptr [7FFC89D858F0]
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
       mov       rcx,1445CC01F78
       cmp       rbp,[rcx]
       je        near ptr M07_L13
       mov       rcx,[rsi]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx+8]
       mov       rax,[rdx+18]
       test      rax,rax
       je        near ptr M07_L07
       mov       rcx,rax
M07_L01:
       movsxd    rdx,edi
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       xor       r15d,r15d
       mov       r13d,[r14+8]
       test      r13d,r13d
       jle       near ptr M07_L04
       test      rbx,rbx
       je        near ptr M07_L08
       test      rbp,rbp
       je        near ptr M07_L08
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [rbp+18],rdx
       jne       near ptr M07_L08
       cmp       [rbx+8],r13d
       jl        near ptr M07_L08
M07_L02:
       mov       edx,r15d
       imul      rdx,50
       lea       rbp,[rbx+rdx+10]
       mov       r8,[rbp+18]
       vmovdqu   ymm0,ymmword ptr [rbp]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       vmovdqu   ymm0,ymmword ptr [rbp+20]
       vmovdqu   ymmword ptr [rsp+48],ymm0
       vmovdqu   xmm0,xmmword ptr [rbp+40]
       vmovdqu   xmmword ptr [rsp+68],xmm0
       test      r8,r8
       je        near ptr M07_L10
M07_L03:
       movsxd    rdx,r15d
       mov       rcx,r14
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       inc       r15d
       cmp       r13d,r15d
       jg        short M07_L02
M07_L04:
       lea       rcx,[rsi+20]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
M07_L05:
       mov       rcx,[rsi+18]
       test      rcx,rcx
       je        short M07_L06
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M07_L16
       mov       rdx,rbx
       mov       r8d,edi
       call      qword ptr [7FFC89D3A798]
M07_L06:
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
M07_L07:
       mov       rdx,7FFC89D44148
       call      qword ptr [7FFC896AC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M07_L01
M07_L08:
       cmp       r15d,[rbx+8]
       jae       near ptr M07_L17
       mov       edx,r15d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+18]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+48],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+68],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [rbp+18],rdx
       jne       short M07_L11
       test      r8,r8
       je        short M07_L12
M07_L09:
       mov       edx,r15d
       mov       rcx,r14
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       inc       r15d
       cmp       r13d,r15d
       jg        short M07_L08
       jmp       near ptr M07_L04
M07_L10:
       mov       r8,184F1A60008
       jmp       near ptr M07_L03
M07_L11:
       mov       [rsp+40],r8
       lea       rdx,[rsp+28]
       mov       rcx,[rbp+8]
       call      qword ptr [rbp+18]
       mov       r8,rax
       jmp       short M07_L09
M07_L12:
       mov       r8,184F1A60008
       jmp       short M07_L09
M07_L13:
       mov       rcx,[rsi]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx+8]
       mov       rdx,[rdx+18]
       test      rdx,rdx
       je        short M07_L14
       jmp       short M07_L15
M07_L14:
       mov       rdx,7FFC89D44148
       call      qword ptr [7FFC896AC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rdx,rax
M07_L15:
       mov       rcx,rdx
       mov       rdx,rbx
       call      qword ptr [7FFC896A58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[rsi+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M07_L05
M07_L16:
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M07_L06
M07_L17:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 608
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
       jmp       qword ptr [7FFC89C6ECA0]
; Total bytes of code 49
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+28]
       mov       rcx,184F1A60008
       test      rax,rax
       cmove     rax,rcx
       ret
; Total bytes of code 22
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
       call      qword ptr [7FFC89D87B70]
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
       mov       rcx,7FFC89DC51E8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
M12_L02:
       mov       rcx,1445CC00110
       mov       rbx,[rcx]
       test      rbx,rbx
       jne       short M12_L05
       mov       rcx,1445CC000F0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        short M12_L04
       mov       rcx,7FFC89DC51F0
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M12_L01
M12_L03:
       mov       ecx,2
       call      qword ptr [7FFC89D87270]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M12_L00
M12_L04:
       mov       rcx,7FFC89DC51EC
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFC89DC51E8
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFC898C5E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
M12_L05:
       mov       rcx,7FFC89DC51F4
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
       mov       rax,1445CC00038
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
       mov       rcx,7FFC89DD3FA4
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
       mov       rcx,7FFC89DD3F98
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M14_L05
M14_L04:
       mov       rcx,7FFC89DD3FA0
       call      CORINFO_HELP_COUNTPROFILE32
M14_L05:
       mov       rcx,7FFC89DD3F9C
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
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark.OrderWithComparer()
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
       mov       rax,202BD801F78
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
       mov       rcx,202BD801F88
       test      rdx,rdx
       cmove     rdx,[rcx]
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,[rdi+60]
       call      qword ptr [7FFC89D177E0]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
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
       mov       rcx,202BD801F78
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
       vmovups   ymm0,[7FFC89E0C580]
       vbroadcastss ymm1,dword ptr [7FFC89E0C5A0]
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
       mov       rax,202BD801F88
       cmp       rcx,[rax]
       je        near ptr M00_L22
M00_L06:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D40D78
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
       mov       r8,7FFC89D18888
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       r13,[rsp+28]
       jmp       near ptr M00_L07
M00_L23:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+30],rax
       mov       rcx,rax
       mov       rdx,r13
       mov       r8,7FFC89D188A0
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
       call      qword ptr [7FFC89D177E0]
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
       mov       rdx,202BD801F78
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
       vmovups   ymm0,[7FFC89E0BFE0]
       vbroadcastss ymm1,dword ptr [7FFC89E0C000]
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
       mov       rdx,202BD801F88
       cmp       rcx,[rdx]
       je        near ptr M01_L28
M01_L08:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rsi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D40D78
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
       call      qword ptr [7FFC89A3C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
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
       mov       r8,7FFC89D18888
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       jmp       near ptr M01_L09
M01_L29:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89D188A0
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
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
       mov       r11,7FFC89600A18
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L16
M01_L34:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L17
M01_L35:
       mov       rcx,rax
       call      qword ptr [7FFC89C7ECA0]
       jmp       near ptr M01_L17
M01_L36:
       mov       rcx,rax
       call      qword ptr [7FFC896B5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L17
M01_L37:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89D17030]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L17
M01_L38:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC89600A20
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L17
M01_L39:
       mov       rax,243527D7140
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
       jmp       qword ptr [7FFC89D1C3D8]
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
       mov       r9,202BD800A10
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
       call      qword ptr [7FFC89D97F30]
       lea       rax,[M03_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D97F48]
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
       jmp       qword ptr [7FFC89C7ECA0]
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
       call      qword ptr [7FFC89D97B70]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark.OrderByWithoutComparer()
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
       mov       rcx,2A026001F98
       mov       rsi,[rcx]
       test      rsi,rsi
       je        near ptr M00_L27
M00_L00:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rax,2A026000068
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
       mov       rcx,2A026001FA0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        near ptr M00_L28
M00_L01:
       mov       rcx,rdi
       mov       rdx,offset MT_System.Linq.IOrderedEnumerable<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D49B48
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
       jne       near ptr M00_L07
       xor       esi,esi
M00_L02:
       test      rsi,rsi
       je        near ptr M00_L08
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M00_L41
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
       mov       rcx,2A026000A08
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
       call      qword ptr [7FFC89D49678]; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       r13,rax
M00_L04:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M00_L38
       mov       r12,[r13+8]
       mov       rdx,2A026001F78
       cmp       r12,[rdx]
       je        near ptr M00_L36
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+40],rax
       xor       r10d,r10d
       test      r12,r12
       je        near ptr M00_L14
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M00_L14
M00_L05:
       mov       edx,r10d
       imul      rdx,50
       lea       r12,[rbx+rdx+10]
       mov       r8,[r12+18]
       vmovdqu   ymm0,ymmword ptr [r12]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [r12+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [r12+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       test      r8,r8
       je        near ptr M00_L33
M00_L06:
       mov       [rsp+0B0],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r12d,[rsp+0B0]
       inc       r12d
       cmp       edi,r12d
       mov       r10d,r12d
       jle       near ptr M00_L16
       mov       rax,[rsp+40]
       jmp       short M00_L05
M00_L07:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M00_L02
       nop       dword ptr [rax]
       nop       dword ptr [rax+rax]
M00_L08:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M00_L09
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M00_L42
M00_L09:
       test      rsi,rsi
       je        near ptr M00_L50
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L43
       mov       ebx,[rsi+8]
M00_L10:
       test      ebx,ebx
       je        near ptr M00_L49
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L48
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M00_L47
       cmp       edi,[rsi+8]
       ja        near ptr M00_L47
       cmp       edi,[rbx+8]
       ja        near ptr M00_L47
       mov       r8d,edi
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M00_L46
       cmp       r8,4000
       ja        near ptr M00_L45
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M00_L44
M00_L11:
       mov       rax,rbx
M00_L12:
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
M00_L13:
       mov       rax,[rsp+40]
M00_L14:
       cmp       r10d,edi
       jae       near ptr M00_L51
       mov       [rsp+0B0],r10d
       mov       edx,r10d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+18]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M00_L34
       test      r8,r8
       je        near ptr M00_L35
M00_L15:
       mov       edx,[rsp+0B0]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       jg        near ptr M00_L13
M00_L16:
       lea       rcx,[r13+20]
       mov       rdx,[rsp+40]
       call      CORINFO_HELP_ASSIGN_REF
M00_L17:
       mov       rcx,[r13+18]
       test      rcx,rcx
       je        short M00_L18
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M00_L37
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFC89D4A388]; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
M00_L18:
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,esi
       lea       rdx,[rcx+rdx*4]
       cmp       esi,8
       jl        short M00_L20
       vmovups   ymm0,[7FFC89E0C460]
       vbroadcastss ymm1,dword ptr [7FFC89E0C480]
       lea       rax,[rdx-20]
M00_L19:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M00_L19
       vmovd     eax,xmm0
M00_L20:
       cmp       rcx,rdx
       jb        near ptr M00_L39
M00_L21:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M00_L40
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D40958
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
M00_L22:
       xor       esi,esi
       test      r15d,r15d
       jle       short M00_L24
       cmp       edi,r15d
       jl        short M00_L26
       xor       esi,esi
M00_L23:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M00_L51
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rsi,4
       dec       r15d
       jne       short M00_L23
M00_L24:
       mov       rax,rbp
M00_L25:
       jmp       near ptr M00_L12
M00_L26:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M00_L51
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M00_L51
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
       jmp       short M00_L24
M00_L27:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,2A026001F90
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,2A026001F98
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L28:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rdx,2A026001F90
       mov       rdx,[rdx]
       mov       rcx,rbx
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,2A026001FA0
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L01
M00_L29:
       mov       ecx,11
       call      qword ptr [7FFC898D7E58]
       int       3
M00_L30:
       mov       rax,rbx
       jmp       near ptr M00_L25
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
       mov       r8,2E0BB150008
       jmp       near ptr M00_L06
M00_L34:
       mov       [rsp+78],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r8,rax
       mov       rax,[rsp+40]
       jmp       near ptr M00_L15
M00_L35:
       mov       r8,2E0BB150008
       jmp       near ptr M00_L15
M00_L36:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896B58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[r13+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L17
M00_L37:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L18
M00_L38:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L18
M00_L39:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M00_L39
       jmp       near ptr M00_L21
M00_L40:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M00_L22
M00_L41:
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
M00_L42:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M00_L09
M00_L43:
       mov       rcx,rsi
       mov       r11,7FFC896009E8
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M00_L10
M00_L44:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M00_L11
M00_L45:
       mov       rcx,rax
       call      qword ptr [7FFC89C7F138]
       jmp       near ptr M00_L11
M00_L46:
       mov       rcx,rax
       call      qword ptr [7FFC896B5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L11
M00_L47:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89D17078]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M00_L11
M00_L48:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC896009F0
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M00_L11
M00_L49:
       mov       rax,2E0BB157140
       jmp       near ptr M00_L12
M00_L50:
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
M00_L51:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 2239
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
       mov       r9,2A026000A10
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
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rdx
       je        short M02_L01
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
M02_L01:
       test      rsi,rsi
       je        near ptr M02_L17
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M02_L32
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89D177E0]
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M02_L23
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rsi+78]
       mov       rcx,2A026000A08
       cmp       r13,[rcx]
       je        near ptr M02_L24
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
       jne       near ptr M02_L25
       mov       rdx,r12
       call      qword ptr [7FFC89D49678]; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       r13,rax
M02_L03:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M02_L29
       mov       r12,r13
       mov       rax,[r12+8]
       mov       [rsp+38],rax
       mov       rdx,2A026001F78
       cmp       rax,[rdx]
       je        near ptr M02_L27
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r12,rax
       xor       eax,eax
       jmp       short M02_L06
M02_L04:
       test      r8,r8
       je        near ptr M02_L26
M02_L05:
       movsxd    rdx,dword ptr [rsp+40]
       mov       rcx,r12
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       rcx,[rsp+40]
       inc       ecx
       cmp       edi,ecx
       mov       rax,rcx
       jle       short M02_L07
M02_L06:
       mov       [rsp+40],rax
       imul      rdx,rax,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+18]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       r10,[rsp+38]
       cmp       [r10+18],rdx
       je        short M02_L04
       mov       [rsp+78],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r10+8]
       call      qword ptr [r10+18]
       mov       r8,rax
       jmp       short M02_L05
M02_L07:
       lea       rcx,[r13+20]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
M02_L08:
       mov       rcx,[r13+18]
       test      rcx,rcx
       je        short M02_L09
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M02_L28
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFC89D4A388]; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
M02_L09:
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,esi
       lea       rdx,[rcx+rdx*4]
       cmp       esi,8
       jl        short M02_L11
       vmovups   ymm0,[7FFC89E0B600]
       vbroadcastss ymm1,dword ptr [7FFC89E0B620]
       lea       rax,[rdx-20]
M02_L10:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M02_L10
       vmovd     eax,xmm0
M02_L11:
       cmp       rcx,rdx
       jb        near ptr M02_L30
M02_L12:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M02_L31
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+30],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D40958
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
       call      qword ptr [7FFC89A3C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M02_L13:
       xor       esi,esi
       test      r15d,r15d
       jle       short M02_L15
       cmp       edi,r15d
       jl        near ptr M02_L22
       xor       esi,esi
M02_L14:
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
       jne       short M02_L14
M02_L15:
       mov       rax,rbp
M02_L16:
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
M02_L17:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M02_L18
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M02_L33
M02_L18:
       test      rsi,rsi
       je        near ptr M02_L41
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M02_L34
       mov       ebx,[rsi+8]
M02_L19:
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
M02_L20:
       mov       rax,rbx
M02_L21:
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
M02_L22:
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
       jl        short M02_L22
       jmp       near ptr M02_L15
M02_L23:
       mov       rax,rbx
       jmp       near ptr M02_L16
M02_L24:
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
M02_L25:
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M02_L03
M02_L26:
       mov       r8,2E0BB150008
       jmp       near ptr M02_L05
M02_L27:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896B58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[r12+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M02_L08
M02_L28:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M02_L09
M02_L29:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M02_L09
M02_L30:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M02_L30
       jmp       near ptr M02_L12
M02_L31:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M02_L13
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
       jmp       near ptr M02_L18
M02_L34:
       mov       rcx,rsi
       mov       r11,7FFC896009D8
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M02_L19
M02_L35:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M02_L20
M02_L36:
       mov       rcx,rax
       call      qword ptr [7FFC89C7F138]
       jmp       near ptr M02_L20
M02_L37:
       mov       rcx,rax
       call      qword ptr [7FFC896B5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M02_L20
M02_L38:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89D17078]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M02_L20
M02_L39:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC896009E0
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M02_L20
M02_L40:
       mov       rax,2E0BB157140
       jmp       near ptr M02_L21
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
       jmp       qword ptr [7FFC89D1C3D8]
M02_L42:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1692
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
       mov       rcx,2A026000A08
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
       mov       rcx,2A026000A08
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
       call      qword ptr [7FFC89D49678]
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
       mov       rdx,7FFC89D53FF8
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
       mov       rdx,7FFC89D54010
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
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+18]
       mov       rcx,2E0BB150008
       test      rax,rax
       cmove     rax,rcx
       ret
; Total bytes of code 22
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
       call      qword ptr [7FFC89D95938]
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
       mov       rcx,2A026001F78
       cmp       rbp,[rcx]
       je        near ptr M07_L13
       mov       rcx,[rsi]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx+8]
       mov       rax,[rdx+18]
       test      rax,rax
       je        near ptr M07_L07
       mov       rcx,rax
M07_L01:
       movsxd    rdx,edi
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       xor       r15d,r15d
       mov       r13d,[r14+8]
       test      r13d,r13d
       jle       near ptr M07_L04
       test      rbx,rbx
       je        near ptr M07_L08
       test      rbp,rbp
       je        near ptr M07_L08
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [rbp+18],rdx
       jne       near ptr M07_L08
       cmp       [rbx+8],r13d
       jl        near ptr M07_L08
M07_L02:
       mov       edx,r15d
       imul      rdx,50
       lea       rbp,[rbx+rdx+10]
       mov       r8,[rbp+18]
       vmovdqu   ymm0,ymmword ptr [rbp]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       vmovdqu   ymm0,ymmword ptr [rbp+20]
       vmovdqu   ymmword ptr [rsp+48],ymm0
       vmovdqu   xmm0,xmmword ptr [rbp+40]
       vmovdqu   xmmword ptr [rsp+68],xmm0
       test      r8,r8
       je        near ptr M07_L10
M07_L03:
       movsxd    rdx,r15d
       mov       rcx,r14
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       inc       r15d
       cmp       r13d,r15d
       jg        short M07_L02
M07_L04:
       lea       rcx,[rsi+20]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
M07_L05:
       mov       rcx,[rsi+18]
       test      rcx,rcx
       je        short M07_L06
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M07_L16
       mov       rdx,rbx
       mov       r8d,edi
       call      qword ptr [7FFC89D4A388]
M07_L06:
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
M07_L07:
       mov       rdx,7FFC89D54148
       call      qword ptr [7FFC896BC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M07_L01
M07_L08:
       cmp       r15d,[rbx+8]
       jae       near ptr M07_L17
       mov       edx,r15d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+18]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+48],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+68],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [rbp+18],rdx
       jne       short M07_L11
       test      r8,r8
       je        short M07_L12
M07_L09:
       mov       edx,r15d
       mov       rcx,r14
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       inc       r15d
       cmp       r13d,r15d
       jg        short M07_L08
       jmp       near ptr M07_L04
M07_L10:
       mov       r8,2E0BB150008
       jmp       near ptr M07_L03
M07_L11:
       mov       [rsp+40],r8
       lea       rdx,[rsp+28]
       mov       rcx,[rbp+8]
       call      qword ptr [rbp+18]
       mov       r8,rax
       jmp       short M07_L09
M07_L12:
       mov       r8,2E0BB150008
       jmp       short M07_L09
M07_L13:
       mov       rcx,[rsi]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx+8]
       mov       rdx,[rdx+18]
       test      rdx,rdx
       je        short M07_L14
       jmp       short M07_L15
M07_L14:
       mov       rdx,7FFC89D54148
       call      qword ptr [7FFC896BC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rdx,rax
M07_L15:
       mov       rcx,rdx
       mov       rdx,rbx
       call      qword ptr [7FFC896B58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[rsi+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M07_L05
M07_L16:
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M07_L06
M07_L17:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 608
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
       jmp       qword ptr [7FFC89C7F138]
; Total bytes of code 49
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+28]
       mov       rcx,2E0BB150008
       test      rax,rax
       cmove     rax,rcx
       ret
; Total bytes of code 22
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
       call      qword ptr [7FFC89D97B70]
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
       mov       rcx,7FFC89DD40C8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
M12_L02:
       mov       rcx,2A026000110
       mov       rbx,[rcx]
       test      rbx,rbx
       jne       short M12_L05
       mov       rcx,2A0260000F0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        short M12_L04
       mov       rcx,7FFC89DD40D0
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M12_L01
M12_L03:
       mov       ecx,2
       call      qword ptr [7FFC89D97270]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M12_L00
M12_L04:
       mov       rcx,7FFC89DD40CC
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFC89DD40C8
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFC898D5E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
M12_L05:
       mov       rcx,7FFC89DD40D4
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
       mov       rax,2A026000038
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
       mov       rcx,7FFC89DE2FBC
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
       mov       rcx,7FFC89DE2FB0
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M14_L05
M14_L04:
       mov       rcx,7FFC89DE2FB8
       call      CORINFO_HELP_COUNTPROFILE32
M14_L05:
       mov       rcx,7FFC89DE2FB4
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
       jmp       qword ptr [7FFC896B66E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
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
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark.OrderWithComparer()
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
       mov       rax,23ECB401F78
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
       mov       rcx,23ECB401F88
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
       mov       rcx,23ECB401F78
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
       vmovups   ymm0,[7FFC89DFC900]
       vbroadcastss ymm1,dword ptr [7FFC89DFC920]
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
       mov       rax,23ECB401F88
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
       call      qword ptr [7FFC89A2C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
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
       call      qword ptr [7FFC898C7E58]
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
       call      qword ptr [7FFC89D07810]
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
       mov       rdx,23ECB401F78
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
       vmovups   ymm0,[7FFC89DFC360]
       vbroadcastss ymm1,dword ptr [7FFC89DFC380]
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
       mov       rdx,23ECB401F88
       cmp       rcx,[rdx]
       je        near ptr M01_L28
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
       mov       r8,7FFC89D088B8
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       jmp       near ptr M01_L09
M01_L29:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89D088D0
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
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
       mov       r11,7FFC895F0A18
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L16
M01_L34:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L17
M01_L35:
       mov       rcx,rax
       call      qword ptr [7FFC89C6ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L17
M01_L36:
       mov       rcx,rax
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L17
M01_L37:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89D07030]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L17
M01_L38:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895F0A20
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L17
M01_L39:
       mov       rax,27F60227140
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
       jmp       qword ptr [7FFC89D0C408]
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
       mov       r9,23ECB400A10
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
       call      qword ptr [7FFC89D87C18]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark.OrderByWithoutComparer()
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
       mov       rcx,1DA69801F98
       mov       rsi,[rcx]
       test      rsi,rsi
       je        near ptr M00_L27
M00_L00:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rax,1DA69800068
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
       mov       rcx,1DA69801FA0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        near ptr M00_L28
M00_L01:
       mov       rcx,rdi
       mov       rdx,offset MT_System.Linq.IOrderedEnumerable<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D29878
       call      System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       r8,rbp
       mov       rcx,rdi
       mov       rdx,rbx
       xor       r9d,r9d
       call      rax
       mov       rbx,rax
       mov       rsi,rbx
       test      rsi,rsi
       je        short M00_L03
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       short M00_L02
       xor       esi,esi
       jmp       short M00_L03
M00_L02:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
M00_L03:
       test      rsi,rsi
       jne       near ptr M00_L08
       mov       rsi,rbx
       test      rsi,rsi
       je        short M00_L04
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M00_L42
M00_L04:
       test      rsi,rsi
       je        near ptr M00_L50
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L43
       mov       ebx,[rsi+8]
M00_L05:
       test      ebx,ebx
       je        near ptr M00_L49
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L48
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M00_L47
       cmp       edi,[rsi+8]
       ja        near ptr M00_L47
       cmp       edi,[rbx+8]
       ja        near ptr M00_L47
       mov       r8d,edi
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M00_L46
       cmp       r8,4000
       ja        near ptr M00_L45
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M00_L44
M00_L06:
       mov       rax,rbx
M00_L07:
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
M00_L08:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M00_L41
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89CF7810]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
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
       mov       rcx,1DA69800A08
       cmp       r13,[rcx]
       je        near ptr M00_L31
M00_L09:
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
       je        short M00_L10
       mov       rcx,[rsi+68]
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M00_L32
       mov       rdx,r12
       call      qword ptr [7FFC89D293A8]; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       r13,rax
M00_L10:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M00_L38
       mov       r12,[r13+8]
       mov       rdx,1DA69801F78
       cmp       r12,[rdx]
       je        near ptr M00_L36
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+40],rax
       xor       r10d,r10d
       test      r12,r12
       je        near ptr M00_L14
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M00_L14
M00_L11:
       mov       edx,r10d
       imul      rdx,50
       lea       r12,[rbx+rdx+10]
       mov       r8,[r12+18]
       vmovdqu   ymm0,ymmword ptr [r12]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [r12+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [r12+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       test      r8,r8
       je        near ptr M00_L33
M00_L12:
       mov       [rsp+0B0],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r12d,[rsp+0B0]
       inc       r12d
       cmp       edi,r12d
       mov       r10d,r12d
       jle       near ptr M00_L16
       mov       rax,[rsp+40]
       jmp       short M00_L11
M00_L13:
       mov       rax,[rsp+40]
M00_L14:
       cmp       r10d,edi
       jae       near ptr M00_L51
       mov       [rsp+0B0],r10d
       mov       edx,r10d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+18]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M00_L34
       test      r8,r8
       je        near ptr M00_L35
M00_L15:
       mov       edx,[rsp+0B0]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       jg        near ptr M00_L13
M00_L16:
       lea       rcx,[r13+20]
       mov       rdx,[rsp+40]
       call      CORINFO_HELP_ASSIGN_REF
M00_L17:
       mov       rcx,[r13+18]
       test      rcx,rcx
       je        short M00_L18
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M00_L37
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFC89D2A0B8]; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
M00_L18:
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,esi
       lea       rdx,[rcx+rdx*4]
       cmp       esi,8
       jl        short M00_L20
       vmovups   ymm0,[7FFC89DEC440]
       vbroadcastss ymm1,dword ptr [7FFC89DEC460]
       lea       rax,[rdx-20]
M00_L19:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M00_L19
       vmovd     eax,xmm0
M00_L20:
       cmp       rcx,rdx
       jb        near ptr M00_L39
M00_L21:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M00_L40
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D20688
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
M00_L22:
       xor       esi,esi
       test      r15d,r15d
       jle       short M00_L24
       cmp       edi,r15d
       jl        short M00_L26
       xor       esi,esi
M00_L23:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M00_L51
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rsi,4
       dec       r15d
       jne       short M00_L23
M00_L24:
       mov       rax,rbp
M00_L25:
       jmp       near ptr M00_L07
M00_L26:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M00_L51
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M00_L51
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
       jmp       short M00_L24
M00_L27:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,1DA69801F90
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC89696BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1DA69801F98
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L28:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rdx,1DA69801F90
       mov       rdx,[rdx]
       mov       rcx,rbx
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC89696BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1DA69801FA0
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L01
M00_L29:
       mov       ecx,11
       call      qword ptr [7FFC898B7E58]
       int       3
M00_L30:
       mov       rax,rbx
       jmp       near ptr M00_L25
M00_L31:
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
       jmp       near ptr M00_L09
M00_L32:
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M00_L10
M00_L33:
       mov       r8,21AFE790008
       jmp       near ptr M00_L12
M00_L34:
       mov       [rsp+78],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r8,rax
       mov       rax,[rsp+40]
       jmp       near ptr M00_L15
M00_L35:
       mov       r8,21AFE790008
       jmp       near ptr M00_L15
M00_L36:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896958D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[r13+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L17
M00_L37:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L18
M00_L38:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L18
M00_L39:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M00_L39
       jmp       near ptr M00_L21
M00_L40:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M00_L22
M00_L41:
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
M00_L42:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M00_L04
M00_L43:
       mov       rcx,rsi
       mov       r11,7FFC895E09D8
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M00_L05
M00_L44:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M00_L06
M00_L45:
       mov       rcx,rax
       call      qword ptr [7FFC89C5F138]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L06
M00_L46:
       mov       rcx,rax
       call      qword ptr [7FFC89695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L06
M00_L47:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89CF7078]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M00_L06
M00_L48:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895E09E0
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M00_L06
M00_L49:
       mov       rax,21AFE797140
       jmp       near ptr M00_L07
M00_L50:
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
M00_L51:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 2217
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
       mov       r9,1DA69800A10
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
       je        near ptr M03_L16
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M03_L35
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89CF7810]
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
       mov       rcx,1DA69800A08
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
       call      qword ptr [7FFC89D293A8]; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       r13,rax
M03_L03:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M03_L32
       mov       r12,r13
       mov       rax,[r12+8]
       mov       [rsp+40],rax
       mov       rdx,1DA69801F78
       cmp       rax,[rdx]
       je        near ptr M03_L30
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r12,rax
       xor       eax,eax
       mov       r10,[rsp+40]
       test      r10,r10
       je        near ptr M03_L21
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r10+18],rdx
       jne       near ptr M03_L21
M03_L04:
       mov       edx,eax
       imul      rdx,50
       lea       r10,[rbx+rdx+10]
       mov       r8,[r10+18]
       vmovdqu   ymm0,ymmword ptr [r10]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [r10+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [r10+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       test      r8,r8
       je        near ptr M03_L27
M03_L05:
       mov       [rsp+0B0],eax
       movsxd    rdx,eax
       mov       rcx,r12
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       eax,[rsp+0B0]
       inc       eax
       cmp       edi,eax
       jg        short M03_L04
M03_L06:
       lea       rcx,[r13+20]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
M03_L07:
       mov       rcx,[r13+18]
       test      rcx,rcx
       je        short M03_L08
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M03_L31
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFC89D2A0B8]; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
M03_L08:
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,esi
       lea       rdx,[rcx+rdx*4]
       cmp       esi,8
       jl        short M03_L10
       vmovups   ymm0,[7FFC89DEB5E0]
       vbroadcastss ymm1,dword ptr [7FFC89DEB600]
       lea       rax,[rdx-20]
M03_L09:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M03_L09
       vmovd     eax,xmm0
M03_L10:
       cmp       rcx,rdx
       jb        near ptr M03_L33
M03_L11:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M03_L34
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D20688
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
M03_L12:
       xor       esi,esi
       test      r15d,r15d
       jle       short M03_L14
       cmp       edi,r15d
       jl        near ptr M03_L23
       xor       esi,esi
M03_L13:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M03_L45
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rsi,4
       dec       r15d
       jne       short M03_L13
M03_L14:
       mov       rax,rbp
M03_L15:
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
M03_L16:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M03_L17
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M03_L36
M03_L17:
       test      rsi,rsi
       je        near ptr M03_L44
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M03_L37
       mov       ebx,[rsi+8]
M03_L18:
       test      ebx,ebx
       je        near ptr M03_L43
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M03_L42
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M03_L41
       cmp       edi,[rsi+8]
       ja        near ptr M03_L41
       cmp       edi,[rbx+8]
       ja        near ptr M03_L41
       mov       r8d,edi
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M03_L40
       cmp       r8,4000
       ja        near ptr M03_L39
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M03_L38
M03_L19:
       mov       rax,rbx
M03_L20:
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
M03_L21:
       cmp       eax,edi
       jae       near ptr M03_L45
       mov       [rsp+0B0],eax
       mov       edx,eax
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+18]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r10+18],rdx
       jne       near ptr M03_L28
       test      r8,r8
       je        near ptr M03_L29
M03_L22:
       mov       edx,[rsp+0B0]
       mov       rcx,r12
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       eax,ecx
       mov       r10,[rsp+40]
       jg        near ptr M03_L21
       jmp       near ptr M03_L06
M03_L23:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M03_L45
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M03_L45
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
       jmp       near ptr M03_L14
M03_L24:
       mov       rax,rbx
       jmp       near ptr M03_L15
M03_L25:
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
       jmp       near ptr M03_L02
M03_L26:
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M03_L03
M03_L27:
       mov       r8,21AFE790008
       jmp       near ptr M03_L05
M03_L28:
       mov       [rsp+78],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r10+8]
       call      qword ptr [r10+18]
       mov       r8,rax
       jmp       near ptr M03_L22
M03_L29:
       mov       r8,21AFE790008
       jmp       near ptr M03_L22
M03_L30:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896958D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[r12+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M03_L07
M03_L31:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M03_L08
M03_L32:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M03_L08
M03_L33:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M03_L33
       jmp       near ptr M03_L11
M03_L34:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M03_L12
M03_L35:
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
M03_L36:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M03_L17
M03_L37:
       mov       rcx,rsi
       mov       r11,7FFC895E09C8
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M03_L18
M03_L38:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M03_L19
M03_L39:
       mov       rcx,rax
       call      qword ptr [7FFC89C5F138]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M03_L19
M03_L40:
       mov       rcx,rax
       call      qword ptr [7FFC89695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M03_L19
M03_L41:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89CF7078]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M03_L19
M03_L42:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895E09D0
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M03_L19
M03_L43:
       mov       rax,21AFE797140
       jmp       near ptr M03_L20
M03_L44:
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
M03_L45:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1866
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
       mov       rcx,1DA69800A08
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
       mov       rcx,1DA69800A08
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
       call      qword ptr [7FFC89D293A8]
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
       mov       rdx,7FFC89D33FF8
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
       mov       rdx,7FFC89D34010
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
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+18]
       mov       rcx,21AFE790008
       test      rax,rax
       cmove     rax,rcx
       ret
; Total bytes of code 22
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
       call      qword ptr [7FFC89D75968]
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
       mov       rcx,1DA69801F78
       cmp       rbp,[rcx]
       je        near ptr M07_L13
       mov       rcx,[rsi]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx+8]
       mov       rax,[rdx+18]
       test      rax,rax
       je        near ptr M07_L07
       mov       rcx,rax
M07_L01:
       movsxd    rdx,edi
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       xor       r15d,r15d
       mov       r13d,[r14+8]
       test      r13d,r13d
       jle       near ptr M07_L04
       test      rbx,rbx
       je        near ptr M07_L08
       test      rbp,rbp
       je        near ptr M07_L08
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [rbp+18],rdx
       jne       near ptr M07_L08
       cmp       [rbx+8],r13d
       jl        near ptr M07_L08
M07_L02:
       mov       edx,r15d
       imul      rdx,50
       lea       rbp,[rbx+rdx+10]
       mov       r8,[rbp+18]
       vmovdqu   ymm0,ymmword ptr [rbp]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       vmovdqu   ymm0,ymmword ptr [rbp+20]
       vmovdqu   ymmword ptr [rsp+48],ymm0
       vmovdqu   xmm0,xmmword ptr [rbp+40]
       vmovdqu   xmmword ptr [rsp+68],xmm0
       test      r8,r8
       je        near ptr M07_L10
M07_L03:
       movsxd    rdx,r15d
       mov       rcx,r14
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       inc       r15d
       cmp       r13d,r15d
       jg        short M07_L02
M07_L04:
       lea       rcx,[rsi+20]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
M07_L05:
       mov       rcx,[rsi+18]
       test      rcx,rcx
       je        short M07_L06
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M07_L16
       mov       rdx,rbx
       mov       r8d,edi
       call      qword ptr [7FFC89D2A0B8]
M07_L06:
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
M07_L07:
       mov       rdx,7FFC89D34148
       call      qword ptr [7FFC8969C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M07_L01
M07_L08:
       cmp       r15d,[rbx+8]
       jae       near ptr M07_L17
       mov       edx,r15d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+18]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+48],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+68],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [rbp+18],rdx
       jne       short M07_L11
       test      r8,r8
       je        short M07_L12
M07_L09:
       mov       edx,r15d
       mov       rcx,r14
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       inc       r15d
       cmp       r13d,r15d
       jg        short M07_L08
       jmp       near ptr M07_L04
M07_L10:
       mov       r8,21AFE790008
       jmp       near ptr M07_L03
M07_L11:
       mov       [rsp+40],r8
       lea       rdx,[rsp+28]
       mov       rcx,[rbp+8]
       call      qword ptr [rbp+18]
       mov       r8,rax
       jmp       short M07_L09
M07_L12:
       mov       r8,21AFE790008
       jmp       short M07_L09
M07_L13:
       mov       rcx,[rsi]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx+8]
       mov       rdx,[rdx+18]
       test      rdx,rdx
       je        short M07_L14
       jmp       short M07_L15
M07_L14:
       mov       rdx,7FFC89D34148
       call      qword ptr [7FFC8969C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rdx,rax
M07_L15:
       mov       rcx,rdx
       mov       rdx,rbx
       call      qword ptr [7FFC896958D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[rsi+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M07_L05
M07_L16:
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M07_L06
M07_L17:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 608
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
       call      qword ptr [7FFC89D77F60]
       lea       rax,[M08_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D77F78]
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
       jmp       qword ptr [7FFC89C5F138]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 49
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+28]
       mov       rcx,21AFE790008
       test      rax,rax
       cmove     rax,rcx
       ret
; Total bytes of code 22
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
       call      qword ptr [7FFC89D77C18]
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
       mov       rcx,7FFC89DB38A0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
M12_L02:
       mov       rcx,1DA69800110
       mov       rbx,[rcx]
       test      rbx,rbx
       jne       short M12_L05
       mov       rcx,1DA698000F0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        short M12_L04
       mov       rcx,7FFC89DB38A8
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M12_L01
M12_L03:
       mov       ecx,2
       call      qword ptr [7FFC89D772A0]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M12_L00
M12_L04:
       mov       rcx,7FFC89DB38A4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFC89DB38A0
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFC898B5E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
M12_L05:
       mov       rcx,7FFC89DB38AC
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
       mov       rax,1DA69800038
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
       jmp       qword ptr [7FFC89696340]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny_NoCacheLookup(Void*, System.Object)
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
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark.OrderWithComparer()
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
       mov       rax,2B608C01F78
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
       mov       rcx,2B608C01F88
       test      rdx,rdx
       cmove     rdx,[rcx]
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,[rdi+60]
       call      qword ptr [7FFC89D27810]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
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
       mov       rcx,2B608C01F78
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
       vmovups   ymm0,[7FFC89E1C560]
       vbroadcastss ymm1,dword ptr [7FFC89E1C580]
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
       mov       rax,2B608C01F88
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
       mov       r8,7FFC89D288B8
       call      qword ptr [7FFC896C6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       r13,[rsp+28]
       jmp       near ptr M00_L07
M00_L23:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+30],rax
       mov       rcx,rax
       mov       rdx,r13
       mov       r8,7FFC89D288D0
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
       call      qword ptr [7FFC89D27810]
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
       mov       rdx,2B608C01F78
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
       vmovups   ymm0,[7FFC89E1BFC0]
       vbroadcastss ymm1,dword ptr [7FFC89E1BFE0]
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
       mov       rdx,2B608C01F88
       cmp       rcx,[rdx]
       je        near ptr M01_L28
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
       mov       rsi,[rsp+40]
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
       imul      rdx,rcx,50
       add       rdx,r15
       cmp       [rdx],dl
       cmp       ebp,edi
       jae       near ptr M01_L41
       mov       r12d,[rsi+rcx*4+10]
       cmp       r12d,edi
       jae       near ptr M01_L41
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
       mov       r8,7FFC89D288B8
       call      qword ptr [7FFC896C6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       jmp       near ptr M01_L09
M01_L29:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89D288D0
       call      qword ptr [7FFC896C6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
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
       mov       r11,7FFC89610A18
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L16
M01_L34:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L17
M01_L35:
       mov       rcx,rax
       call      qword ptr [7FFC89C8ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L17
M01_L36:
       mov       rcx,rax
       call      qword ptr [7FFC896C5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L17
M01_L37:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89D27018]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L17
M01_L38:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC89610A20
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L17
M01_L39:
       mov       rax,2F69DE57140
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
       jmp       qword ptr [7FFC89D2C408]
M01_L41:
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
       mov       r9,2B608C00A10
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
       call      qword ptr [7FFC89DA7F48]
       lea       rax,[M03_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89DA7F60]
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
       call      qword ptr [7FFC89DA7BD0]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark.OrderByWithoutComparer()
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
       mov       rcx,1E464401F98
       mov       rsi,[rcx]
       test      rsi,rsi
       je        near ptr M00_L26
M00_L00:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rax,1E464400068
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
       mov       rcx,1E464401FA0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        near ptr M00_L27
M00_L01:
       mov       rcx,rdi
       mov       rdx,offset MT_System.Linq.IOrderedEnumerable<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D19B48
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
       je        near ptr M00_L07
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M00_L40
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89CE7840]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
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
       mov       rcx,1E464400A08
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
       call      qword ptr [7FFC89D19678]; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       r13,rax
M00_L04:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M00_L37
       mov       r12,[r13+8]
       mov       rdx,1E464401F78
       cmp       r12,[rdx]
       je        near ptr M00_L35
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+40],rax
       xor       r10d,r10d
       test      r12,r12
       je        near ptr M00_L13
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M00_L13
M00_L05:
       mov       edx,r10d
       imul      rdx,50
       lea       r12,[rbx+rdx+10]
       mov       r8,[r12+18]
       vmovdqu   ymm0,ymmword ptr [r12]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [r12+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [r12+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       test      r8,r8
       je        near ptr M00_L32
M00_L06:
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
M00_L07:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M00_L08
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M00_L41
M00_L08:
       test      rsi,rsi
       je        near ptr M00_L49
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L42
       mov       ebx,[rsi+8]
M00_L09:
       test      ebx,ebx
       je        near ptr M00_L48
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L47
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M00_L46
       cmp       edi,[rsi+8]
       ja        near ptr M00_L46
       cmp       edi,[rbx+8]
       ja        near ptr M00_L46
       mov       r8d,edi
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M00_L45
       cmp       r8,4000
       ja        near ptr M00_L44
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M00_L43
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
       jae       near ptr M00_L50
       mov       [rsp+0B0],r10d
       mov       edx,r10d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+18]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M00_L33
       test      r8,r8
       je        near ptr M00_L34
M00_L14:
       mov       edx,[rsp+0B0]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       jg        near ptr M00_L12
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
       jne       near ptr M00_L36
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFC89D1A388]; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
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
       vmovups   ymm0,[7FFC89DDD080]
       vbroadcastss ymm1,dword ptr [7FFC89DDD0A0]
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
       jb        near ptr M00_L38
M00_L20:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M00_L39
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D10958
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
       jae       near ptr M00_L50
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
       jae       near ptr M00_L50
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M00_L50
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
       mov       rdx,1E464401F90
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC89686BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1E464401F98
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L27:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rdx,1E464401F90
       mov       rdx,[rdx]
       mov       rcx,rbx
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC89686BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1E464401FA0
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L01
M00_L28:
       mov       ecx,11
       call      qword ptr [7FFC898A7E58]
       int       3
M00_L29:
       mov       rax,rbx
       jmp       near ptr M00_L24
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
       mov       r8,224F9540008
       jmp       near ptr M00_L06
M00_L33:
       mov       [rsp+78],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r8,rax
       mov       rax,[rsp+40]
       jmp       near ptr M00_L14
M00_L34:
       mov       r8,224F9540008
       jmp       near ptr M00_L14
M00_L35:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896858D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[r13+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L16
M00_L36:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L17
M00_L37:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L17
M00_L38:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M00_L38
       jmp       near ptr M00_L20
M00_L39:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M00_L21
M00_L40:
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
M00_L41:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M00_L08
M00_L42:
       mov       rcx,rsi
       mov       r11,7FFC895D09D8
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M00_L09
M00_L43:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M00_L10
M00_L44:
       mov       rcx,rax
       call      qword ptr [7FFC89C4F138]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L10
M00_L45:
       mov       rcx,rax
       call      qword ptr [7FFC89685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L10
M00_L46:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89CE7048]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M00_L10
M00_L47:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895D09E0
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M00_L10
M00_L48:
       mov       rax,224F9547140
       jmp       near ptr M00_L11
M00_L49:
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
M00_L50:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 2213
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
       mov       r9,1E464400A10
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
       je        near ptr M03_L16
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M03_L35
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89CE7840]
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
       mov       rcx,1E464400A08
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
       call      qword ptr [7FFC89D19678]; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       r13,rax
M03_L03:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M03_L32
       mov       r12,r13
       mov       rax,[r12+8]
       mov       [rsp+40],rax
       mov       rdx,1E464401F78
       cmp       rax,[rdx]
       je        near ptr M03_L30
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r12,rax
       xor       eax,eax
       mov       r10,[rsp+40]
       test      r10,r10
       je        near ptr M03_L21
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r10+18],rdx
       jne       near ptr M03_L21
M03_L04:
       mov       edx,eax
       imul      rdx,50
       lea       r10,[rbx+rdx+10]
       mov       r8,[r10+18]
       vmovdqu   ymm0,ymmword ptr [r10]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [r10+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [r10+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       test      r8,r8
       je        near ptr M03_L27
M03_L05:
       mov       [rsp+0B0],eax
       movsxd    rdx,eax
       mov       rcx,r12
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       eax,[rsp+0B0]
       inc       eax
       cmp       edi,eax
       jg        short M03_L04
M03_L06:
       lea       rcx,[r13+20]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
M03_L07:
       mov       rcx,[r13+18]
       test      rcx,rcx
       je        short M03_L08
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M03_L31
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFC89D1A388]; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
M03_L08:
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,esi
       lea       rdx,[rcx+rdx*4]
       cmp       esi,8
       jl        short M03_L10
       vmovups   ymm0,[7FFC89DDBB40]
       vbroadcastss ymm1,dword ptr [7FFC89DDBB60]
       lea       rax,[rdx-20]
M03_L09:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M03_L09
       vmovd     eax,xmm0
M03_L10:
       cmp       rcx,rdx
       jb        near ptr M03_L33
M03_L11:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M03_L34
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D10958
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
M03_L12:
       xor       esi,esi
       test      r15d,r15d
       jle       short M03_L14
       cmp       edi,r15d
       jl        near ptr M03_L23
       xor       esi,esi
M03_L13:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M03_L45
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rsi,4
       dec       r15d
       jne       short M03_L13
M03_L14:
       mov       rax,rbp
M03_L15:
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
M03_L16:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M03_L17
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M03_L36
M03_L17:
       test      rsi,rsi
       je        near ptr M03_L44
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M03_L37
       mov       ebx,[rsi+8]
M03_L18:
       test      ebx,ebx
       je        near ptr M03_L43
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M03_L42
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M03_L41
       cmp       edi,[rsi+8]
       ja        near ptr M03_L41
       cmp       edi,[rbx+8]
       ja        near ptr M03_L41
       mov       r8d,edi
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M03_L40
       cmp       r8,4000
       ja        near ptr M03_L39
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M03_L38
M03_L19:
       mov       rax,rbx
M03_L20:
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
M03_L21:
       cmp       eax,edi
       jae       near ptr M03_L45
       mov       [rsp+0B0],eax
       mov       edx,eax
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+18]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r10+18],rdx
       jne       near ptr M03_L28
       test      r8,r8
       je        near ptr M03_L29
M03_L22:
       mov       edx,[rsp+0B0]
       mov       rcx,r12
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       eax,ecx
       mov       r10,[rsp+40]
       jg        near ptr M03_L21
       jmp       near ptr M03_L06
M03_L23:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M03_L45
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M03_L45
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
       jmp       near ptr M03_L14
M03_L24:
       mov       rax,rbx
       jmp       near ptr M03_L15
M03_L25:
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
M03_L26:
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M03_L03
M03_L27:
       mov       r8,224F9540008
       jmp       near ptr M03_L05
M03_L28:
       mov       [rsp+78],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r10+8]
       call      qword ptr [r10+18]
       mov       r8,rax
       jmp       near ptr M03_L22
M03_L29:
       mov       r8,224F9540008
       jmp       near ptr M03_L22
M03_L30:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896858D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[r12+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M03_L07
M03_L31:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M03_L08
M03_L32:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M03_L08
M03_L33:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M03_L33
       jmp       near ptr M03_L11
M03_L34:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M03_L12
M03_L35:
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
M03_L36:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M03_L17
M03_L37:
       mov       rcx,rsi
       mov       r11,7FFC895D09C8
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M03_L18
M03_L38:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M03_L19
M03_L39:
       mov       rcx,rax
       call      qword ptr [7FFC89C4F138]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M03_L19
M03_L40:
       mov       rcx,rax
       call      qword ptr [7FFC89685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M03_L19
M03_L41:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89CE7048]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M03_L19
M03_L42:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895D09D0
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M03_L19
M03_L43:
       mov       rax,224F9547140
       jmp       near ptr M03_L20
M03_L44:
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
M03_L45:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1866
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
       mov       rcx,1E464400A08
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
       mov       rcx,1E464400A08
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
       call      qword ptr [7FFC89D19678]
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
       mov       rdx,7FFC89D23FF8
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
       mov       rdx,7FFC89D24010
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
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+18]
       mov       rcx,224F9540008
       test      rax,rax
       cmove     rax,rcx
       ret
; Total bytes of code 22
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
       call      qword ptr [7FFC89D65980]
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
       mov       rcx,1E464401F78
       cmp       rbp,[rcx]
       je        near ptr M07_L13
       mov       rcx,[rsi]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx+8]
       mov       rax,[rdx+18]
       test      rax,rax
       je        near ptr M07_L07
       mov       rcx,rax
M07_L01:
       movsxd    rdx,edi
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       xor       r15d,r15d
       mov       r13d,[r14+8]
       test      r13d,r13d
       jle       near ptr M07_L04
       test      rbx,rbx
       je        near ptr M07_L08
       test      rbp,rbp
       je        near ptr M07_L08
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [rbp+18],rdx
       jne       near ptr M07_L08
       cmp       [rbx+8],r13d
       jl        near ptr M07_L08
M07_L02:
       mov       edx,r15d
       imul      rdx,50
       lea       rbp,[rbx+rdx+10]
       mov       r8,[rbp+18]
       vmovdqu   ymm0,ymmword ptr [rbp]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       vmovdqu   ymm0,ymmword ptr [rbp+20]
       vmovdqu   ymmword ptr [rsp+48],ymm0
       vmovdqu   xmm0,xmmword ptr [rbp+40]
       vmovdqu   xmmword ptr [rsp+68],xmm0
       test      r8,r8
       je        near ptr M07_L10
M07_L03:
       movsxd    rdx,r15d
       mov       rcx,r14
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       inc       r15d
       cmp       r13d,r15d
       jg        short M07_L02
M07_L04:
       lea       rcx,[rsi+20]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
M07_L05:
       mov       rcx,[rsi+18]
       test      rcx,rcx
       je        short M07_L06
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M07_L16
       mov       rdx,rbx
       mov       r8d,edi
       call      qword ptr [7FFC89D1A388]
M07_L06:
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
M07_L07:
       mov       rdx,7FFC89D24148
       call      qword ptr [7FFC8968C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M07_L01
M07_L08:
       cmp       r15d,[rbx+8]
       jae       near ptr M07_L17
       mov       edx,r15d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+18]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+48],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+68],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [rbp+18],rdx
       jne       short M07_L11
       test      r8,r8
       je        short M07_L12
M07_L09:
       mov       edx,r15d
       mov       rcx,r14
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       inc       r15d
       cmp       r13d,r15d
       jg        short M07_L08
       jmp       near ptr M07_L04
M07_L10:
       mov       r8,224F9540008
       jmp       near ptr M07_L03
M07_L11:
       mov       [rsp+40],r8
       lea       rdx,[rsp+28]
       mov       rcx,[rbp+8]
       call      qword ptr [rbp+18]
       mov       r8,rax
       jmp       short M07_L09
M07_L12:
       mov       r8,224F9540008
       jmp       short M07_L09
M07_L13:
       mov       rcx,[rsi]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx+8]
       mov       rdx,[rdx+18]
       test      rdx,rdx
       je        short M07_L14
       jmp       short M07_L15
M07_L14:
       mov       rdx,7FFC89D24148
       call      qword ptr [7FFC8968C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rdx,rax
M07_L15:
       mov       rcx,rdx
       mov       rdx,rbx
       call      qword ptr [7FFC896858D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       lea       rcx,[rsi+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M07_L05
M07_L16:
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M07_L06
M07_L17:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 608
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
       call      qword ptr [7FFC89D67FA8]
       lea       rax,[M08_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D67FC0]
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
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+28]
       mov       rcx,224F9540008
       test      rax,rax
       cmove     rax,rcx
       ret
; Total bytes of code 22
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
       call      qword ptr [7FFC89D67C30]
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
       mov       rcx,7FFC89DA49A8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
M12_L02:
       mov       rcx,1E464400110
       mov       rbx,[rcx]
       test      rbx,rbx
       jne       short M12_L05
       mov       rcx,1E4644000F0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        short M12_L04
       mov       rcx,7FFC89DA49B0
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M12_L01
M12_L03:
       mov       ecx,2
       call      qword ptr [7FFC89D672B8]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M12_L00
M12_L04:
       mov       rcx,7FFC89DA49AC
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFC89DA49A8
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFC898A5E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
M12_L05:
       mov       rcx,7FFC89DA49B4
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
       mov       rax,1E464400038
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
       mov       rcx,7FFC89DB3B1C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rsi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFC89686340]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny_NoCacheLookup(Void*, System.Object)
M14_L03:
       cmp       r9d,[r10]
       jne       short M14_L02
       cmp       r11d,1
       jne       short M14_L02
       mov       rcx,7FFC89DB3B10
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M14_L05
M14_L04:
       mov       rcx,7FFC89DB3B18
       call      CORINFO_HELP_COUNTPROFILE32
M14_L05:
       mov       rcx,7FFC89DB3B14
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
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark.OrderWithComparer()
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
       mov       rax,24BE2801F50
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
       mov       rcx,24BE2801F60
       test      rdx,rdx
       cmove     rdx,[rcx]
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,[rdi+60]
       call      qword ptr [7FFC89C6FB70]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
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
       mov       rcx,24BE2801F50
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
       vmovups   ymm0,[7FFC8974AF00]
       vbroadcastss ymm1,dword ptr [7FFC8974AF20]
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
       mov       rax,24BE2801F60
       cmp       rcx,[rax]
       je        near ptr M00_L22
M00_L06:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89CDA5A0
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
       mov       r8,7FFC89CE0C30
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       r13,[rsp+28]
       jmp       near ptr M00_L07
M00_L23:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+30],rax
       mov       rcx,rax
       mov       rdx,r13
       mov       r8,7FFC89CE0C48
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
       je        short M01_L02
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       short M01_L01
       xor       esi,esi
       jmp       short M01_L02
       nop       dword ptr [rax+rax]
M01_L01:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
M01_L02:
       test      rsi,rsi
       jne       near ptr M01_L07
       mov       rsi,rbx
       test      rsi,rsi
       je        short M01_L03
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M01_L33
M01_L03:
       test      rsi,rsi
       je        near ptr M01_L41
       mov       rbx,[rsi]
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       rbx,rcx
       jne       near ptr M01_L34
       mov       edi,[rsi+8]
M01_L04:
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
M01_L05:
       mov       rax,rdi
M01_L06:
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
M01_L07:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       cmp       [rsi],rcx
       jne       near ptr M01_L32
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89C6FB70]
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
M01_L08:
       mov       rsi,rax
       mov       r12d,edi
       mov       rax,[rsp+60]
       cmp       [rsi],rax
       jne       near ptr M01_L28
       mov       rcx,rsi
       mov       r8,[rcx+8]
       mov       [rsp+38],r8
       mov       rdx,24BE2801F50
       cmp       r8,[rdx]
       jne       near ptr M01_L24
       lea       rcx,[rcx+20]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
M01_L09:
       mov       rcx,[rsi+18]
       test      rcx,rcx
       jne       near ptr M01_L27
M01_L10:
       mov       edx,r12d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+40],rax
       lea       rcx,[rax+10]
       xor       edx,edx
       lea       r8,[rcx+rbp*4]
       cmp       r12d,8
       jl        short M01_L12
       vmovups   ymm0,[7FFC8974A6C0]
       vbroadcastss ymm1,dword ptr [7FFC8974A6E0]
       lea       rdx,[r8-20]
M01_L11:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rdx
       jbe       short M01_L11
       vmovd     edx,xmm0
M01_L12:
       cmp       rcx,r8
       jb        near ptr M01_L20
M01_L13:
       mov       rbp,[rsp+60]
       cmp       [rsi],rbp
       jne       near ptr M01_L31
       cmp       qword ptr [rsi+18],0
       jne       short M01_L14
       mov       rcx,[rsi+10]
       mov       rdx,24BE2801F60
       cmp       rcx,[rdx]
       je        near ptr M01_L29
M01_L14:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rsi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89CDA5A0
       call      qword ptr [7FFC896A5920]; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
       mov       [rsp+0C8],rax
       lea       rcx,[rbp+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rsi,[rsp+0C8]
       mov       [rbp+18],rsi
M01_L15:
       mov       rsi,[rsp+40]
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
       jl        short M01_L21
       xor       ebp,ebp
M01_L17:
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
       lea       r10d,[rdx+1]
       mov       [rcx],edx
       add       rcx,4
       cmp       rcx,r8
       mov       edx,r10d
       jb        short M01_L20
       jmp       near ptr M01_L13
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
       jmp       short M01_L18
M01_L22:
       mov       rax,rbx
       jmp       short M01_L19
M01_L23:
       mov       rcx,[rsi+68]
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       rsi,rax
       mov       rax,rsi
       jmp       near ptr M01_L08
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
       jmp       near ptr M01_L09
M01_L27:
       mov       rdx,rbx
       mov       r8d,r12d
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M01_L10
M01_L28:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r8d,r12d
       mov       r10,[rsi]
       mov       r10,[r10+40]
       call      qword ptr [r10+20]
       jmp       near ptr M01_L10
M01_L29:
       cmp       byte ptr [rsi+28],0
       jne       short M01_L30
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89CE0C30
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       jmp       near ptr M01_L15
M01_L30:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89CE0C48
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       jmp       near ptr M01_L15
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
       jmp       near ptr M01_L16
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
       jmp       near ptr M01_L03
M01_L34:
       mov       rcx,rsi
       mov       r11,7FFC895F0958
       call      qword ptr [r11]
       mov       edi,eax
       jmp       near ptr M01_L04
M01_L35:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L05
M01_L36:
       call      qword ptr [7FFC89CE49C0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L05
M01_L37:
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L05
M01_L38:
       mov       [rsp+20],ebp
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rdi
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89C6F318]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L05
M01_L39:
       mov       rcx,rsi
       mov       rdx,rdi
       mov       r11,7FFC895F0960
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L05
M01_L40:
       mov       rax,28C775F7140
       jmp       near ptr M01_L06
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
       jmp       qword ptr [7FFC89CE4768]
M01_L42:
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
       mov       r9,24BE2800A10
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
       call      qword ptr [7FFC89D65260]
       lea       rax,[M03_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D65278]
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
       jmp       qword ptr [7FFC89CE49C0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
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
       call      qword ptr [7FFC89D65170]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark.OrderByWithoutComparer()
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
       mov       rcx,2AADB801F98
       mov       rsi,[rcx]
       test      rsi,rsi
       je        near ptr M00_L28
M00_L00:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rax,2AADB800068
       mov       rbp,[rax]
       mov       r14,rbp
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [rdi+8],eax
       lea       rcx,[rdi+60]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       test      rbx,rbx
       je        near ptr M00_L30
       xor       ecx,ecx
       mov       [rdi+68],rcx
       lea       rcx,[rdi+70]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,r14
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,2AADB801FA0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        near ptr M00_L29
M00_L01:
       mov       rcx,rdi
       mov       rdx,offset MT_System.Linq.IOrderedEnumerable<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D29428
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
       jne       near ptr M00_L07
       xor       esi,esi
M00_L02:
       test      rsi,rsi
       je        near ptr M00_L08
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M00_L40
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89CF7768]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M00_L31
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rsi+78]
       mov       rcx,2AADB800A08
       cmp       r13,[rcx]
       je        near ptr M00_L32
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
       jne       near ptr M00_L33
       mov       rdx,r12
       call      qword ptr [7FFC89D28F58]; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       r13,rax
M00_L04:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M00_L38
       mov       r12,[r13+8]
       mov       rdx,2AADB801F78
       cmp       r12,[rdx]
       je        near ptr M00_L25
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+40],rax
       xor       r10d,r10d
       test      r12,r12
       je        near ptr M00_L14
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M00_L14
M00_L05:
       mov       edx,r10d
       imul      rdx,50
       lea       r12,[rbx+rdx+10]
       mov       r8,[r12+18]
       vmovdqu   ymm0,ymmword ptr [r12]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [r12+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [r12+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       test      r8,r8
       je        near ptr M00_L34
M00_L06:
       mov       [rsp+0B0],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r12d,[rsp+0B0]
       inc       r12d
       cmp       edi,r12d
       mov       r10d,r12d
       jle       near ptr M00_L16
       mov       rax,[rsp+40]
       jmp       short M00_L05
M00_L07:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M00_L02
       nop       dword ptr [rax]
       nop       dword ptr [rax+rax]
M00_L08:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M00_L09
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M00_L41
M00_L09:
       test      rsi,rsi
       je        near ptr M00_L49
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L42
       mov       ebx,[rsi+8]
M00_L10:
       test      ebx,ebx
       je        near ptr M00_L48
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L47
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M00_L46
       cmp       edi,[rsi+8]
       ja        near ptr M00_L46
       cmp       edi,[rbx+8]
       ja        near ptr M00_L46
       mov       r8d,edi
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M00_L45
       cmp       r8,4000
       ja        near ptr M00_L44
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M00_L43
M00_L11:
       mov       rax,rbx
M00_L12:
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
M00_L13:
       mov       rax,[rsp+40]
M00_L14:
       cmp       r10d,edi
       jae       near ptr M00_L50
       mov       [rsp+0B0],r10d
       mov       edx,r10d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+18]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M00_L35
       test      r8,r8
       je        near ptr M00_L36
M00_L15:
       mov       edx,[rsp+0B0]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       jg        near ptr M00_L13
M00_L16:
       lea       rcx,[r13+20]
       mov       rdx,[rsp+40]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[r13+18]
       test      rcx,rcx
       je        short M00_L17
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M00_L37
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFC89D29C68]; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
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
       vmovups   ymm0,[7FFC89DE86A0]
       vbroadcastss ymm1,dword ptr [7FFC89DE86C0]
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
       jb        near ptr M00_L26
M00_L20:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M00_L39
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
       call      qword ptr [7FFC89A1C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M00_L21:
       xor       esi,esi
       test      r15d,r15d
       jle       short M00_L23
       cmp       edi,r15d
       jl        short M00_L27
       xor       esi,esi
M00_L22:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M00_L50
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
       jmp       near ptr M00_L12
M00_L25:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896958D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       int       3
M00_L26:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M00_L26
       jmp       near ptr M00_L20
M00_L27:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M00_L50
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M00_L50
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       esi
       cmp       esi,r15d
       jl        short M00_L27
       jmp       short M00_L23
M00_L28:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,2AADB801F90
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC89696BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,2AADB801F98
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L29:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rdx,2AADB801F90
       mov       rdx,[rdx]
       mov       rcx,rbx
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC89696BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,2AADB801FA0
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L01
M00_L30:
       mov       ecx,11
       call      qword ptr [7FFC898B7E58]
       int       3
M00_L31:
       mov       rax,rbx
       jmp       near ptr M00_L24
M00_L32:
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
M00_L33:
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M00_L04
M00_L34:
       mov       r8,2EB709C0008
       jmp       near ptr M00_L06
M00_L35:
       mov       [rsp+78],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r8,rax
       mov       rax,[rsp+40]
       jmp       near ptr M00_L15
M00_L36:
       mov       r8,2EB709C0008
       jmp       near ptr M00_L15
M00_L37:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L17
M00_L38:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L17
M00_L39:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M00_L21
M00_L40:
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
M00_L41:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M00_L09
M00_L42:
       mov       rcx,rsi
       mov       r11,7FFC895E09C8
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M00_L10
M00_L43:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M00_L11
M00_L44:
       mov       rcx,rax
       call      qword ptr [7FFC89C5ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L11
M00_L45:
       mov       rcx,rax
       call      qword ptr [7FFC89695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L11
M00_L46:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89CF6FA0]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M00_L11
M00_L47:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895E09D0
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M00_L11
M00_L48:
       mov       rax,2EB709C7140
       jmp       near ptr M00_L12
M00_L49:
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
       jmp       qword ptr [7FFC89CFC360]
M00_L50:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 2223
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
       mov       r9,2AADB800A10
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
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rdx
       je        short M02_L01
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
M02_L01:
       test      rsi,rsi
       jne       near ptr M02_L06
       mov       rsi,rbx
       test      rsi,rsi
       je        short M02_L02
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M02_L36
M02_L02:
       test      rsi,rsi
       je        near ptr M02_L44
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M02_L37
       mov       ebx,[rsi+8]
M02_L03:
       test      ebx,ebx
       je        near ptr M02_L43
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M02_L42
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M02_L41
       cmp       edi,[rsi+8]
       ja        near ptr M02_L41
       cmp       edi,[rbx+8]
       ja        near ptr M02_L41
       mov       r8d,edi
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M02_L40
       cmp       r8,4000
       ja        near ptr M02_L39
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M02_L38
M02_L04:
       mov       rax,rbx
M02_L05:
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
M02_L06:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M02_L35
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89CF7768]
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
       mov       rcx,2AADB800A08
       cmp       r13,[rcx]
       je        near ptr M02_L27
M02_L07:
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
       je        short M02_L08
       mov       rcx,[rsi+68]
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M02_L28
       mov       rdx,r12
       call      qword ptr [7FFC89D28F58]; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       r13,rax
M02_L08:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M02_L33
       mov       rdx,r13
       mov       r12,[rdx+8]
       mov       rdx,2AADB801F78
       cmp       r12,[rdx]
       je        near ptr M02_L23
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+40],rax
       xor       r10d,r10d
       test      r12,r12
       je        near ptr M02_L12
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M02_L12
M02_L09:
       mov       edx,r10d
       imul      rdx,50
       lea       r12,[rbx+rdx+10]
       mov       r8,[r12+18]
       vmovdqu   ymm0,ymmword ptr [r12]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [r12+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [r12+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       test      r8,r8
       je        near ptr M02_L29
M02_L10:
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
       jmp       short M02_L09
M02_L11:
       mov       rax,[rsp+40]
M02_L12:
       cmp       r10d,edi
       jae       near ptr M02_L45
       mov       [rsp+0B0],r10d
       mov       edx,r10d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+18]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M02_L30
       test      r8,r8
       je        near ptr M02_L31
M02_L13:
       mov       edx,[rsp+0B0]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       jg        near ptr M02_L11
M02_L14:
       lea       rcx,[r13+20]
       mov       rdx,[rsp+40]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[r13+18]
       test      rcx,rcx
       je        short M02_L15
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M02_L32
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFC89D29C68]; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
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
       vmovups   ymm0,[7FFC89DE7820]
       vbroadcastss ymm1,dword ptr [7FFC89DE7840]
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
       jb        near ptr M02_L24
M02_L18:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M02_L34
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
       call      qword ptr [7FFC89A1C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
M02_L19:
       xor       esi,esi
       test      r15d,r15d
       jle       short M02_L21
       cmp       edi,r15d
       jl        near ptr M02_L25
       xor       esi,esi
M02_L20:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M02_L45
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
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896958D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       int       3
M02_L24:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M02_L24
       jmp       near ptr M02_L18
M02_L25:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M02_L45
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M02_L45
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       esi
       cmp       esi,r15d
       jl        short M02_L25
       jmp       near ptr M02_L21
M02_L26:
       mov       rax,rbx
       jmp       near ptr M02_L22
M02_L27:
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
       jmp       near ptr M02_L07
M02_L28:
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M02_L08
M02_L29:
       mov       r8,2EB709C0008
       jmp       near ptr M02_L10
M02_L30:
       mov       [rsp+78],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r8,rax
       mov       rax,[rsp+40]
       jmp       near ptr M02_L13
M02_L31:
       mov       r8,2EB709C0008
       jmp       near ptr M02_L13
M02_L32:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M02_L15
M02_L33:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M02_L15
M02_L34:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M02_L19
M02_L35:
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
M02_L36:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M02_L02
M02_L37:
       mov       rcx,rsi
       mov       r11,7FFC895E09B8
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M02_L03
M02_L38:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M02_L04
M02_L39:
       mov       rcx,rax
       call      qword ptr [7FFC89C5ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M02_L04
M02_L40:
       mov       rcx,rax
       call      qword ptr [7FFC89695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M02_L04
M02_L41:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89CF6FA0]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M02_L04
M02_L42:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895E09C0
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M02_L04
M02_L43:
       mov       rax,2EB709C7140
       jmp       near ptr M02_L05
M02_L44:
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
       jmp       qword ptr [7FFC89CFC360]
M02_L45:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1874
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
       mov       rcx,2AADB800A08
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
       mov       rcx,2AADB800A08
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
       call      qword ptr [7FFC89D28F58]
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
       mov       rdx,7FFC89D34008
       call      qword ptr [7FFC8969C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M03_L02
M03_L07:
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
       je        short M03_L08
       jmp       short M03_L09
M03_L08:
       mov       rcx,rbp
       mov       rdx,7FFC89D34020
       call      qword ptr [7FFC8969C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
M03_L09:
       mov       rdx,rdi
       call      qword ptr [7FFC896958D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       rdi,rax
       jmp       near ptr M03_L01
M03_L10:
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
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+18]
       mov       rcx,2EB709C0008
       test      rax,rax
       cmove     rax,rcx
       ret
; Total bytes of code 22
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
       call      qword ptr [7FFC89D75998]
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
       jmp       qword ptr [7FFC8969D8F0]; System.Runtime.CompilerServices.CastHelpers.StelemRef_Helper(System.Object ByRef, Void*, System.Object)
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
       mov       rcx,2AADB801F78
       cmp       rbp,[rcx]
       je        near ptr M07_L10
       mov       rcx,[rsi]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx+8]
       mov       rax,[rdx+18]
       test      rax,rax
       je        near ptr M07_L07
       mov       rcx,rax
M07_L01:
       movsxd    rdx,edi
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       xor       r15d,r15d
       mov       r13d,[r14+8]
       test      r13d,r13d
       jle       near ptr M07_L04
       test      rbx,rbx
       je        near ptr M07_L08
       test      rbp,rbp
       je        near ptr M07_L08
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [rbp+18],rdx
       jne       near ptr M07_L08
       cmp       [rbx+8],r13d
       jl        near ptr M07_L08
M07_L02:
       mov       edx,r15d
       imul      rdx,50
       lea       rbp,[rbx+rdx+10]
       mov       r8,[rbp+18]
       vmovdqu   ymm0,ymmword ptr [rbp]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       vmovdqu   ymm0,ymmword ptr [rbp+20]
       vmovdqu   ymmword ptr [rsp+48],ymm0
       vmovdqu   xmm0,xmmword ptr [rbp+40]
       vmovdqu   xmmword ptr [rsp+68],xmm0
       test      r8,r8
       je        near ptr M07_L13
M07_L03:
       movsxd    rdx,r15d
       mov       rcx,r14
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       inc       r15d
       cmp       r13d,r15d
       jg        short M07_L02
M07_L04:
       lea       rcx,[rsi+20]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
M07_L05:
       mov       rcx,[rsi+18]
       test      rcx,rcx
       je        short M07_L06
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M07_L18
       mov       rdx,rbx
       mov       r8d,edi
       call      qword ptr [7FFC89D29C68]
M07_L06:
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
M07_L07:
       mov       rdx,7FFC89D34158
       call      qword ptr [7FFC8969C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M07_L01
M07_L08:
       cmp       r15d,[rbx+8]
       jae       near ptr M07_L19
       mov       edx,r15d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+18]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+48],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+68],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [rbp+18],rdx
       jne       short M07_L14
       test      r8,r8
       je        short M07_L15
M07_L09:
       mov       edx,r15d
       mov       rcx,r14
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       inc       r15d
       cmp       r13d,r15d
       jg        short M07_L08
       jmp       near ptr M07_L04
M07_L10:
       mov       rcx,[rsi]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx+8]
       mov       rax,[rdx+18]
       test      rax,rax
       je        short M07_L16
       mov       rcx,rax
M07_L11:
       mov       rdx,rbx
       test      rdx,rdx
       je        short M07_L12
       cmp       [rdx],rcx
       jne       short M07_L17
M07_L12:
       lea       rcx,[rsi+20]
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M07_L05
M07_L13:
       mov       r8,2EB709C0008
       jmp       near ptr M07_L03
M07_L14:
       mov       [rsp+40],r8
       lea       rdx,[rsp+28]
       mov       rcx,[rbp+8]
       call      qword ptr [rbp+18]
       mov       r8,rax
       jmp       short M07_L09
M07_L15:
       mov       r8,2EB709C0008
       jmp       short M07_L09
M07_L16:
       mov       rdx,7FFC89D34158
       call      qword ptr [7FFC8969C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       short M07_L11
M07_L17:
       mov       rdx,rbx
       call      qword ptr [7FFC896958D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       rdx,rax
       jmp       short M07_L12
M07_L18:
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M07_L06
M07_L19:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 623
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
       call      qword ptr [7FFC89D77990]
       lea       rax,[M08_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D779A8]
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
       mov       rax,2AADB800038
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
       mov       rcx,7FFC89DBB72C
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
       mov       rcx,7FFC89DBB720
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M10_L05
M10_L04:
       mov       rcx,7FFC89DBB728
       call      CORINFO_HELP_COUNTPROFILE32
M10_L05:
       mov       rcx,7FFC89DBB724
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 246
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+28]
       mov       rcx,2EB709C0008
       test      rax,rax
       cmove     rax,rcx
       ret
; Total bytes of code 22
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
       call      qword ptr [7FFC89D77660]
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
       mov       rcx,7FFC89DAB7D8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
M13_L02:
       mov       rcx,2AADB800110
       mov       rbx,[rcx]
       test      rbx,rbx
       jne       short M13_L05
       mov       rcx,2AADB8000F0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        short M13_L04
       mov       rcx,7FFC89DAB7E0
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M13_L01
M13_L03:
       mov       ecx,2
       call      qword ptr [7FFC89D76C88]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M13_L00
M13_L04:
       mov       rcx,7FFC89DAB7DC
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFC89DAB7D8
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFC898B5E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
M13_L05:
       mov       rcx,7FFC89DAB7E4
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
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark.OrderWithComparer()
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
       mov       rax,2C1D5C01F78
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
       mov       rcx,2C1D5C01F88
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
       mov       rcx,2C1D5C01F78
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
       vmovups   ymm0,[7FFC89E0CB00]
       vbroadcastss ymm1,dword ptr [7FFC89E0CB20]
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
       mov       rax,2C1D5C01F88
       cmp       rcx,[rax]
       je        near ptr M00_L22
M00_L06:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D50238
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
       call      qword ptr [7FFC89D17810]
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
       mov       rdx,2C1D5C01F78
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
       vmovups   ymm0,[7FFC89E0C0C0]
       vbroadcastss ymm1,dword ptr [7FFC89E0C0E0]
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
       mov       rdx,2C1D5C01F88
       cmp       rcx,[rdx]
       je        near ptr M01_L29
M01_L08:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rsi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D50238
       call      qword ptr [7FFC896B5920]; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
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
       mov       r11,7FFC89600A18
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L17
M01_L35:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L18
M01_L36:
       mov       rcx,rax
       call      qword ptr [7FFC89C7ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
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
       call      qword ptr [7FFC89D17048]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L18
M01_L39:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC89600A20
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L18
M01_L40:
       mov       rax,3026AB87140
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
; Total bytes of code 1748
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
       mov       r9,2C1D5C00A10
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
       call      qword ptr [7FFC89D97FD8]
       lea       rax,[M03_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D9C000]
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
       call      qword ptr [7FFC89D97CA8]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark.OrderByWithoutComparer()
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
       mov       rcx,23FD9C01F98
       mov       rsi,[rcx]
       test      rsi,rsi
       je        near ptr M00_L27
M00_L00:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rax,23FD9C00068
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
       mov       rcx,23FD9C01FA0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        near ptr M00_L28
M00_L01:
       mov       rcx,rdi
       mov       rdx,offset MT_System.Linq.IOrderedEnumerable<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D49F78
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
       je        near ptr M00_L07
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M00_L39
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89D17810]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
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
       mov       rcx,23FD9C00A08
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
       call      qword ptr [7FFC89D49AA8]; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       r13,rax
M00_L04:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M00_L37
       mov       r12,[r13+8]
       mov       rdx,23FD9C01F78
       cmp       r12,[rdx]
       je        near ptr M00_L24
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+40],rax
       xor       r10d,r10d
       test      r12,r12
       je        near ptr M00_L13
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M00_L13
M00_L05:
       mov       edx,r10d
       imul      rdx,50
       lea       r12,[rbx+rdx+10]
       mov       r8,[r12+18]
       vmovdqu   ymm0,ymmword ptr [r12]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [r12+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [r12+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       test      r8,r8
       je        near ptr M00_L33
M00_L06:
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
M00_L07:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M00_L08
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M00_L40
M00_L08:
       test      rsi,rsi
       je        near ptr M00_L48
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L41
       mov       ebx,[rsi+8]
M00_L09:
       test      ebx,ebx
       je        near ptr M00_L47
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L46
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M00_L45
       cmp       edi,[rsi+8]
       ja        near ptr M00_L45
       cmp       edi,[rbx+8]
       ja        near ptr M00_L45
       mov       r8d,edi
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M00_L44
       cmp       r8,4000
       ja        near ptr M00_L43
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M00_L42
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
       jae       near ptr M00_L49
       mov       [rsp+0B0],r10d
       mov       edx,r10d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+18]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M00_L34
       test      r8,r8
       je        near ptr M00_L35
M00_L14:
       mov       edx,[rsp+0B0]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       jg        near ptr M00_L12
M00_L15:
       lea       rcx,[r13+20]
       mov       rdx,[rsp+40]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[r13+18]
       test      rcx,rcx
       je        short M00_L16
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M00_L36
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFC89D4A7B8]; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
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
       vmovups   ymm0,[7FFC89E0CE40]
       vbroadcastss ymm1,dword ptr [7FFC89E0CE60]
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
       jb        near ptr M00_L25
M00_L19:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M00_L38
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D40D88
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
M00_L20:
       xor       esi,esi
       test      r15d,r15d
       jle       short M00_L22
       cmp       edi,r15d
       jl        short M00_L26
       xor       esi,esi
M00_L21:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M00_L49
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
       jmp       near ptr M00_L11
M00_L24:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896B58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       int       3
M00_L25:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M00_L25
       jmp       near ptr M00_L19
M00_L26:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M00_L49
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M00_L49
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
       jmp       short M00_L22
M00_L27:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,23FD9C01F90
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,23FD9C01F98
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L28:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rdx,23FD9C01F90
       mov       rdx,[rdx]
       mov       rcx,rbx
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,23FD9C01FA0
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L01
M00_L29:
       mov       ecx,11
       call      qword ptr [7FFC898D7E58]
       int       3
M00_L30:
       mov       rax,rbx
       jmp       near ptr M00_L23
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
       mov       r8,2806ECA0008
       jmp       near ptr M00_L06
M00_L34:
       mov       [rsp+78],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r8,rax
       mov       rax,[rsp+40]
       jmp       near ptr M00_L14
M00_L35:
       mov       r8,2806ECA0008
       jmp       near ptr M00_L14
M00_L36:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L16
M00_L37:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L16
M00_L38:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M00_L20
M00_L39:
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
M00_L40:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M00_L08
M00_L41:
       mov       rcx,rsi
       mov       r11,7FFC896009C8
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M00_L09
M00_L42:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M00_L10
M00_L43:
       mov       rcx,rax
       call      qword ptr [7FFC89C7ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L10
M00_L44:
       mov       rcx,rax
       call      qword ptr [7FFC896B5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L10
M00_L45:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89D17048]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M00_L10
M00_L46:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC896009D0
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M00_L10
M00_L47:
       mov       rax,2806ECA7140
       jmp       near ptr M00_L11
M00_L48:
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
       jmp       qword ptr [7FFC89D1C408]
M00_L49:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 2197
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
       mov       r9,23FD9C00A10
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
       jne       near ptr M03_L06
       xor       esi,esi
M03_L01:
       test      rsi,rsi
       je        near ptr M03_L07
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M03_L36
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89D17810]
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M03_L27
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rsi+78]
       mov       rcx,23FD9C00A08
       cmp       r13,[rcx]
       je        near ptr M03_L28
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
       jne       near ptr M03_L29
       mov       rdx,r12
       call      qword ptr [7FFC89D49AA8]; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       r13,rax
M03_L03:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M03_L34
       mov       rdx,r13
       mov       r12,[rdx+8]
       mov       rdx,23FD9C01F78
       cmp       r12,[rdx]
       je        near ptr M03_L24
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+40],rax
       xor       r10d,r10d
       test      r12,r12
       je        near ptr M03_L13
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M03_L13
M03_L04:
       mov       edx,r10d
       imul      rdx,50
       lea       r12,[rbx+rdx+10]
       mov       r8,[r12+18]
       vmovdqu   ymm0,ymmword ptr [r12]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [r12+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [r12+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       test      r8,r8
       je        near ptr M03_L30
M03_L05:
       mov       [rsp+0B0],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r12d,[rsp+0B0]
       inc       r12d
       cmp       edi,r12d
       mov       r10d,r12d
       jle       near ptr M03_L15
       mov       rax,[rsp+40]
       jmp       short M03_L04
M03_L06:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Linq.Enumerable+Iterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M03_L01
       nop       dword ptr [rax+rax]
       nop       dword ptr [rax+rax]
M03_L07:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M03_L08
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M03_L37
M03_L08:
       test      rsi,rsi
       je        near ptr M03_L45
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M03_L38
       mov       ebx,[rsi+8]
M03_L09:
       test      ebx,ebx
       je        near ptr M03_L44
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M03_L43
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M03_L42
       cmp       edi,[rsi+8]
       ja        near ptr M03_L42
       cmp       edi,[rbx+8]
       ja        near ptr M03_L42
       mov       r8d,edi
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M03_L41
       cmp       r8,4000
       ja        near ptr M03_L40
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M03_L39
M03_L10:
       mov       rax,rbx
M03_L11:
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
M03_L12:
       mov       rax,[rsp+40]
M03_L13:
       cmp       r10d,edi
       jae       near ptr M03_L46
       mov       [rsp+0B0],r10d
       mov       edx,r10d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+18]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M03_L31
       test      r8,r8
       je        near ptr M03_L32
M03_L14:
       mov       edx,[rsp+0B0]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       jg        near ptr M03_L12
M03_L15:
       lea       rcx,[r13+20]
       mov       rdx,[rsp+40]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[r13+18]
       test      rcx,rcx
       je        short M03_L16
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M03_L33
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFC89D4A7B8]; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
M03_L16:
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,esi
       lea       rdx,[rcx+rdx*4]
       cmp       esi,8
       jl        short M03_L18
       vmovups   ymm0,[7FFC89E0B840]
       vbroadcastss ymm1,dword ptr [7FFC89E0B860]
       lea       rax,[rdx-20]
M03_L17:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M03_L17
       vmovd     eax,xmm0
M03_L18:
       cmp       rcx,rdx
       jb        near ptr M03_L25
M03_L19:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M03_L35
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D40D88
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
M03_L20:
       xor       esi,esi
       test      r15d,r15d
       jle       short M03_L22
       cmp       edi,r15d
       jl        near ptr M03_L26
       xor       esi,esi
M03_L21:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M03_L46
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rsi,4
       dec       r15d
       jne       short M03_L21
M03_L22:
       mov       rax,rbp
M03_L23:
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
M03_L24:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896B58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       int       3
M03_L25:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M03_L25
       jmp       near ptr M03_L19
M03_L26:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M03_L46
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M03_L46
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       esi
       cmp       esi,r15d
       jl        short M03_L26
       jmp       near ptr M03_L22
M03_L27:
       mov       rax,rbx
       jmp       near ptr M03_L23
M03_L28:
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
       jmp       near ptr M03_L02
M03_L29:
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M03_L03
M03_L30:
       mov       r8,2806ECA0008
       jmp       near ptr M03_L05
M03_L31:
       mov       [rsp+78],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r8,rax
       mov       rax,[rsp+40]
       jmp       near ptr M03_L14
M03_L32:
       mov       r8,2806ECA0008
       jmp       near ptr M03_L14
M03_L33:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M03_L16
M03_L34:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M03_L16
M03_L35:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M03_L20
M03_L36:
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
M03_L37:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M03_L08
M03_L38:
       mov       rcx,rsi
       mov       r11,7FFC896009B8
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M03_L09
M03_L39:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M03_L10
M03_L40:
       mov       rcx,rax
       call      qword ptr [7FFC89C7ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M03_L10
M03_L41:
       mov       rcx,rax
       call      qword ptr [7FFC896B5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M03_L10
M03_L42:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89D17048]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M03_L10
M03_L43:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC896009C0
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M03_L10
M03_L44:
       mov       rax,2806ECA7140
       jmp       near ptr M03_L11
M03_L45:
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
       jmp       qword ptr [7FFC89D1C408]
M03_L46:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1898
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
       mov       rcx,23FD9C00A08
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
       mov       rcx,23FD9C00A08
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
       call      qword ptr [7FFC89D49AA8]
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
       mov       rdx,7FFC89D54008
       call      qword ptr [7FFC896BC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M04_L02
M04_L07:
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
       je        short M04_L08
       jmp       short M04_L09
M04_L08:
       mov       rcx,rbp
       mov       rdx,7FFC89D54020
       call      qword ptr [7FFC896BC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
M04_L09:
       mov       rdx,rdi
       call      qword ptr [7FFC896B58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       rdi,rax
       jmp       near ptr M04_L01
M04_L10:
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
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+18]
       mov       rcx,2806ECA0008
       test      rax,rax
       cmove     rax,rcx
       ret
; Total bytes of code 22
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
       call      qword ptr [7FFC89D959B0]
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
       jmp       qword ptr [7FFC896BD8F0]; System.Runtime.CompilerServices.CastHelpers.StelemRef_Helper(System.Object ByRef, Void*, System.Object)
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
       mov       rcx,23FD9C01F78
       cmp       rbp,[rcx]
       je        near ptr M07_L10
       mov       rcx,[rsi]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx+8]
       mov       rax,[rdx+18]
       test      rax,rax
       je        near ptr M07_L07
       mov       rcx,rax
M07_L01:
       movsxd    rdx,edi
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       xor       r15d,r15d
       mov       r13d,[r14+8]
       test      r13d,r13d
       jle       near ptr M07_L04
       test      rbx,rbx
       je        near ptr M07_L08
       test      rbp,rbp
       je        near ptr M07_L08
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [rbp+18],rdx
       jne       near ptr M07_L08
       cmp       [rbx+8],r13d
       jl        near ptr M07_L08
M07_L02:
       mov       edx,r15d
       imul      rdx,50
       lea       rbp,[rbx+rdx+10]
       mov       r8,[rbp+18]
       vmovdqu   ymm0,ymmword ptr [rbp]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       vmovdqu   ymm0,ymmword ptr [rbp+20]
       vmovdqu   ymmword ptr [rsp+48],ymm0
       vmovdqu   xmm0,xmmword ptr [rbp+40]
       vmovdqu   xmmword ptr [rsp+68],xmm0
       test      r8,r8
       je        near ptr M07_L13
M07_L03:
       movsxd    rdx,r15d
       mov       rcx,r14
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       inc       r15d
       cmp       r13d,r15d
       jg        short M07_L02
M07_L04:
       lea       rcx,[rsi+20]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
M07_L05:
       mov       rcx,[rsi+18]
       test      rcx,rcx
       je        short M07_L06
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M07_L18
       mov       rdx,rbx
       mov       r8d,edi
       call      qword ptr [7FFC89D4A7B8]
M07_L06:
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
M07_L07:
       mov       rdx,7FFC89D54158
       call      qword ptr [7FFC896BC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M07_L01
M07_L08:
       cmp       r15d,[rbx+8]
       jae       near ptr M07_L19
       mov       edx,r15d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+18]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+48],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+68],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [rbp+18],rdx
       jne       short M07_L14
       test      r8,r8
       je        short M07_L15
M07_L09:
       mov       edx,r15d
       mov       rcx,r14
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       inc       r15d
       cmp       r13d,r15d
       jg        short M07_L08
       jmp       near ptr M07_L04
M07_L10:
       mov       rcx,[rsi]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx+8]
       mov       rax,[rdx+18]
       test      rax,rax
       je        short M07_L16
       mov       rcx,rax
M07_L11:
       mov       rdx,rbx
       test      rdx,rdx
       je        short M07_L12
       cmp       [rdx],rcx
       jne       short M07_L17
M07_L12:
       lea       rcx,[rsi+20]
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M07_L05
M07_L13:
       mov       r8,2806ECA0008
       jmp       near ptr M07_L03
M07_L14:
       mov       [rsp+40],r8
       lea       rdx,[rsp+28]
       mov       rcx,[rbp+8]
       call      qword ptr [rbp+18]
       mov       r8,rax
       jmp       short M07_L09
M07_L15:
       mov       r8,2806ECA0008
       jmp       short M07_L09
M07_L16:
       mov       rdx,7FFC89D54158
       call      qword ptr [7FFC896BC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       short M07_L11
M07_L17:
       mov       rdx,rbx
       call      qword ptr [7FFC896B58D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       rdx,rax
       jmp       short M07_L12
M07_L18:
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M07_L06
M07_L19:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 623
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
       call      qword ptr [7FFC89D9C000]
       lea       rax,[M08_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D9C018]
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
       mov       rax,23FD9C00038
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
       mov       rcx,7FFC89DE394C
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
       mov       rcx,7FFC89DE3940
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M10_L05
M10_L04:
       mov       rcx,7FFC89DE3948
       call      CORINFO_HELP_COUNTPROFILE32
M10_L05:
       mov       rcx,7FFC89DE3944
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 246
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+28]
       mov       rcx,2806ECA0008
       test      rax,rax
       cmove     rax,rcx
       ret
; Total bytes of code 22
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
       call      qword ptr [7FFC89D97CC0]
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
       mov       rcx,7FFC89DD41B8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
M13_L02:
       mov       rcx,23FD9C00110
       mov       rbx,[rcx]
       test      rbx,rbx
       jne       short M13_L05
       mov       rcx,23FD9C000F0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        short M13_L04
       mov       rcx,7FFC89DD41C0
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M13_L01
M13_L03:
       mov       ecx,2
       call      qword ptr [7FFC89D97300]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M13_L00
M13_L04:
       mov       rcx,7FFC89DD41BC
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFC89DD41B8
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFC898D5E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
M13_L05:
       mov       rcx,7FFC89DD41C4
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
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark.OrderWithComparer()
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
       mov       rax,2307FC01F78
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
       mov       rcx,2307FC01F88
       test      rdx,rdx
       cmove     rdx,[rcx]
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,[rdi+60]
       call      qword ptr [7FFC89CF7810]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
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
       mov       rcx,2307FC01F78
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
       vmovups   ymm0,[7FFC89DEC0E0]
       vbroadcastss ymm1,dword ptr [7FFC89DEC100]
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
       mov       rax,2307FC01F88
       cmp       rcx,[rax]
       je        near ptr M00_L22
M00_L06:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+38],rax
       mov       rcx,r13
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D30CB0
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
       mov       r8,7FFC89CF88B8
       call      qword ptr [7FFC89696BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       r13,[rsp+28]
       jmp       near ptr M00_L07
M00_L23:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+30],rax
       mov       rcx,rax
       mov       rdx,r13
       mov       r8,7FFC89CF88D0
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
       call      qword ptr [7FFC89CF7810]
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
       mov       rdx,2307FC01F78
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
       vmovups   ymm0,[7FFC89DEB880]
       vbroadcastss ymm1,dword ptr [7FFC89DEB8A0]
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
       mov       rdx,2307FC01F88
       cmp       rcx,[rdx]
       je        near ptr M01_L28
M01_L13:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rsi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D30CB0
       call      qword ptr [7FFC89695920]; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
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
       call      qword ptr [7FFC89A1C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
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
       mov       r8,7FFC89CF88B8
       call      qword ptr [7FFC89696BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       jmp       near ptr M01_L14
M01_L29:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89CF88D0
       call      qword ptr [7FFC89696BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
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
       mov       r11,7FFC895E0A00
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
       call      qword ptr [7FFC89CF7048]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L04
M01_L38:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895E0A08
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L04
M01_L39:
       mov       rax,271149C7140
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
       jmp       qword ptr [7FFC89CFC408]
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
       mov       r9,2307FC00A10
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
       call      qword ptr [7FFC89D77FD8]
       lea       rax,[M03_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D7C000]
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
       call      qword ptr [7FFC89D77CA8]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark.OrderByWithoutComparer()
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
       mov       rcx,25EFB001F98
       mov       rsi,[rcx]
       test      rsi,rsi
       je        near ptr M00_L27
M00_L00:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rax,25EFB000068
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
       mov       rcx,25EFB001FA0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        near ptr M00_L28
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
       je        near ptr M00_L07
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M00_L39
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89CF7810]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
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
       mov       rcx,25EFB000A08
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
       call      qword ptr [7FFC89D29AB8]; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       r13,rax
M00_L04:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M00_L37
       mov       r12,[r13+8]
       mov       rdx,25EFB001F78
       cmp       r12,[rdx]
       je        near ptr M00_L26
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+40],rax
       xor       r10d,r10d
       test      r12,r12
       je        near ptr M00_L13
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M00_L13
M00_L05:
       mov       edx,r10d
       imul      rdx,50
       lea       r12,[rbx+rdx+10]
       mov       r8,[r12+18]
       vmovdqu   ymm0,ymmword ptr [r12]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [r12+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [r12+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       test      r8,r8
       je        near ptr M00_L33
M00_L06:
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
M00_L07:
       mov       rsi,rbx
       test      rsi,rsi
       je        short M00_L08
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M00_L40
M00_L08:
       test      rsi,rsi
       je        near ptr M00_L48
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L41
       mov       ebx,[rsi+8]
M00_L09:
       test      ebx,ebx
       je        near ptr M00_L47
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M00_L46
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M00_L45
       cmp       edi,[rsi+8]
       ja        near ptr M00_L45
       cmp       edi,[rbx+8]
       ja        near ptr M00_L45
       mov       r8d,edi
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M00_L44
       cmp       r8,4000
       ja        near ptr M00_L43
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M00_L42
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
       jae       near ptr M00_L49
       mov       [rsp+0B0],r10d
       mov       edx,r10d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+18]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M00_L34
       test      r8,r8
       je        near ptr M00_L35
M00_L14:
       mov       edx,[rsp+0B0]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       jg        near ptr M00_L12
M00_L15:
       lea       rcx,[r13+20]
       mov       rdx,[rsp+40]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[r13+18]
       test      rcx,rcx
       je        short M00_L16
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M00_L36
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFC89D2A7C8]; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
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
       vmovups   ymm0,[7FFC89DECB40]
       vbroadcastss ymm1,dword ptr [7FFC89DECB60]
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
       jb        near ptr M00_L24
M00_L19:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M00_L38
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
M00_L20:
       xor       esi,esi
       test      r15d,r15d
       jle       short M00_L22
       cmp       edi,r15d
       jl        short M00_L25
       xor       esi,esi
M00_L21:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M00_L49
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
       jmp       near ptr M00_L11
M00_L24:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M00_L24
       jmp       near ptr M00_L19
M00_L25:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M00_L49
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M00_L49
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
       jmp       short M00_L22
M00_L26:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896958D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       int       3
M00_L27:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,25EFB001F90
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC89696BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,25EFB001F98
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L28:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rdx,25EFB001F90
       mov       rdx,[rdx]
       mov       rcx,rbx
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC89696BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,25EFB001FA0
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L01
M00_L29:
       mov       ecx,11
       call      qword ptr [7FFC898B7E58]
       int       3
M00_L30:
       mov       rax,rbx
       jmp       near ptr M00_L23
M00_L31:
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
M00_L32:
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M00_L04
M00_L33:
       mov       r8,29F90120008
       jmp       near ptr M00_L06
M00_L34:
       mov       [rsp+78],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r8,rax
       mov       rax,[rsp+40]
       jmp       near ptr M00_L14
M00_L35:
       mov       r8,29F90120008
       jmp       near ptr M00_L14
M00_L36:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L16
M00_L37:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M00_L16
M00_L38:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M00_L20
M00_L39:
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
M00_L40:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M00_L08
M00_L41:
       mov       rcx,rsi
       mov       r11,7FFC895E09C8
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M00_L09
M00_L42:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M00_L10
M00_L43:
       mov       rcx,rax
       call      qword ptr [7FFC89C5ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L10
M00_L44:
       mov       rcx,rax
       call      qword ptr [7FFC89695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M00_L10
M00_L45:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89CF7030]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M00_L10
M00_L46:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895E09D0
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M00_L10
M00_L47:
       mov       rax,29F90127140
       jmp       near ptr M00_L11
M00_L48:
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
M00_L49:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 2197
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
       mov       r9,25EFB000A10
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
       jne       near ptr M03_L36
M03_L02:
       test      rsi,rsi
       je        near ptr M03_L44
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M03_L37
       mov       ebx,[rsi+8]
M03_L03:
       test      ebx,ebx
       je        near ptr M03_L43
       movsxd    rdx,ebx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rcx
       jne       near ptr M03_L42
       mov       edi,[rsi+8]
       mov       rcx,[rsi]
       cmp       dword ptr [rcx+4],18
       jne       near ptr M03_L41
       cmp       edi,[rsi+8]
       ja        near ptr M03_L41
       cmp       edi,[rbx+8]
       ja        near ptr M03_L41
       mov       r8d,edi
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rsi+10]
       lea       rax,[rbx+10]
       test      dword ptr [rcx],1000000
       je        near ptr M03_L40
       cmp       r8,4000
       ja        near ptr M03_L39
       mov       rcx,rax
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M03_L38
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
       jne       near ptr M03_L35
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89CF7810]
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M03_L26
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rsi+78]
       mov       rcx,25EFB000A08
       cmp       r13,[rcx]
       je        near ptr M03_L27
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
       jne       near ptr M03_L28
       mov       rdx,r12
       call      qword ptr [7FFC89D29AB8]; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       r13,rax
M03_L08:
       mov       esi,edi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rdx
       jne       near ptr M03_L33
       mov       rdx,r13
       mov       r12,[rdx+8]
       mov       rdx,25EFB001F78
       cmp       r12,[rdx]
       je        near ptr M03_L25
       mov       edx,esi
       mov       rcx,offset MT_System.String[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rsp+40],rax
       xor       r10d,r10d
       test      r12,r12
       je        near ptr M03_L12
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M03_L12
M03_L09:
       mov       edx,r10d
       imul      rdx,50
       lea       r12,[rbx+rdx+10]
       mov       r8,[r12+18]
       vmovdqu   ymm0,ymmword ptr [r12]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [r12+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [r12+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       test      r8,r8
       je        near ptr M03_L29
M03_L10:
       mov       [rsp+0B0],r10d
       movsxd    rdx,r10d
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       r12d,[rsp+0B0]
       inc       r12d
       cmp       edi,r12d
       mov       r10d,r12d
       jle       near ptr M03_L14
       mov       rax,[rsp+40]
       jmp       short M03_L09
M03_L11:
       mov       rax,[rsp+40]
M03_L12:
       cmp       r10d,edi
       jae       near ptr M03_L45
       mov       [rsp+0B0],r10d
       mov       edx,r10d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+18]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+60],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+80],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+0A0],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [r12+18],rdx
       jne       near ptr M03_L30
       test      r8,r8
       je        near ptr M03_L31
M03_L13:
       mov       edx,[rsp+0B0]
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       ecx,[rsp+0B0]
       inc       ecx
       cmp       edi,ecx
       mov       r10d,ecx
       jg        near ptr M03_L11
M03_L14:
       lea       rcx,[r13+20]
       mov       rdx,[rsp+40]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[r13+18]
       test      rcx,rcx
       je        short M03_L15
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M03_L32
       mov       rdx,rbx
       mov       r8d,esi
       call      qword ptr [7FFC89D2A7C8]; System.Linq.Enumerable+EnumerableSorter`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].ComputeKeys(DotNetTips.Spargine.Tester.Models.ValueTypes.Person[], Int32)
M03_L15:
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       lea       rcx,[r12+10]
       xor       eax,eax
       mov       edx,esi
       lea       rdx,[rcx+rdx*4]
       cmp       esi,8
       jl        short M03_L17
       vmovups   ymm0,[7FFC89DEB7C0]
       vbroadcastss ymm1,dword ptr [7FFC89DEB7E0]
       lea       rax,[rdx-20]
M03_L16:
       vmovups   [rcx],ymm0
       vpaddd    ymm0,ymm0,ymm1
       add       rcx,20
       cmp       rcx,rax
       jbe       short M03_L16
       vmovd     eax,xmm0
M03_L17:
       cmp       rcx,rdx
       jb        near ptr M03_L23
M03_L18:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [r13],rcx
       jne       near ptr M03_L34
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
M03_L19:
       xor       esi,esi
       test      r15d,r15d
       jle       short M03_L21
       cmp       edi,r15d
       jl        short M03_L24
       xor       esi,esi
M03_L20:
       imul      rcx,rsi,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r13d,[r12+rsi+10]
       cmp       r13d,edi
       jae       near ptr M03_L45
       mov       edx,r13d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       rsi,4
       dec       r15d
       jne       short M03_L20
M03_L21:
       mov       rax,rbp
M03_L22:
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
M03_L23:
       lea       r8d,[rax+1]
       mov       [rcx],eax
       add       rcx,4
       cmp       rcx,rdx
       mov       eax,r8d
       jb        short M03_L23
       jmp       near ptr M03_L18
M03_L24:
       mov       ecx,esi
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       esi,edi
       jae       near ptr M03_L45
       mov       edx,esi
       mov       r13d,[r12+rdx*4+10]
       cmp       r13d,edi
       jae       near ptr M03_L45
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
       jmp       short M03_L21
M03_L25:
       mov       rdx,rbx
       mov       rcx,offset MT_System.String[]
       call      qword ptr [7FFC896958D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       int       3
M03_L26:
       mov       rax,rbx
       jmp       near ptr M03_L22
M03_L27:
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
M03_L28:
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M03_L08
M03_L29:
       mov       r8,29F90120008
       jmp       near ptr M03_L10
M03_L30:
       mov       [rsp+78],r8
       lea       rdx,[rsp+60]
       mov       rcx,[r12+8]
       call      qword ptr [r12+18]
       mov       r8,rax
       mov       rax,[rsp+40]
       jmp       near ptr M03_L13
M03_L31:
       mov       r8,29F90120008
       jmp       near ptr M03_L13
M03_L32:
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M03_L15
M03_L33:
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M03_L15
M03_L34:
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       jmp       near ptr M03_L19
M03_L35:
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
M03_L36:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M03_L02
M03_L37:
       mov       rcx,rsi
       mov       r11,7FFC895E09B8
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M03_L03
M03_L38:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M03_L04
M03_L39:
       mov       rcx,rax
       call      qword ptr [7FFC89C5ECA0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M03_L04
M03_L40:
       mov       rcx,rax
       call      qword ptr [7FFC89695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M03_L04
M03_L41:
       mov       [rsp+20],edi
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,rsi
       mov       r8,rbx
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFC89CF7030]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M03_L04
M03_L42:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895E09C0
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M03_L04
M03_L43:
       mov       rax,29F90127140
       jmp       near ptr M03_L05
M03_L44:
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
M03_L45:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1867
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
       mov       rcx,25EFB000A08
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
       mov       rcx,25EFB000A08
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
       mov       rdx,7FFC89D34008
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
       mov       rdx,7FFC89D34020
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
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+18]
       mov       rcx,29F90120008
       test      rax,rax
       cmove     rax,rcx
       ret
; Total bytes of code 22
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
       call      qword ptr [7FFC89D759B0]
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
       mov       rcx,25EFB001F78
       cmp       rbp,[rcx]
       je        near ptr M07_L10
       mov       rcx,[rsi]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx+8]
       mov       rax,[rdx+18]
       test      rax,rax
       je        near ptr M07_L07
       mov       rcx,rax
M07_L01:
       movsxd    rdx,edi
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       xor       r15d,r15d
       mov       r13d,[r14+8]
       test      r13d,r13d
       jle       near ptr M07_L04
       test      rbx,rbx
       je        near ptr M07_L08
       test      rbp,rbp
       je        near ptr M07_L08
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [rbp+18],rdx
       jne       near ptr M07_L08
       cmp       [rbx+8],r13d
       jl        near ptr M07_L08
M07_L02:
       mov       edx,r15d
       imul      rdx,50
       lea       rbp,[rbx+rdx+10]
       mov       r8,[rbp+18]
       vmovdqu   ymm0,ymmword ptr [rbp]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       vmovdqu   ymm0,ymmword ptr [rbp+20]
       vmovdqu   ymmword ptr [rsp+48],ymm0
       vmovdqu   xmm0,xmmword ptr [rbp+40]
       vmovdqu   xmmword ptr [rsp+68],xmm0
       test      r8,r8
       je        near ptr M07_L13
M07_L03:
       movsxd    rdx,r15d
       mov       rcx,r14
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       inc       r15d
       cmp       r13d,r15d
       jg        short M07_L02
M07_L04:
       lea       rcx,[rsi+20]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
M07_L05:
       mov       rcx,[rsi+18]
       test      rcx,rcx
       je        short M07_L06
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M07_L18
       mov       rdx,rbx
       mov       r8d,edi
       call      qword ptr [7FFC89D2A7C8]
M07_L06:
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
M07_L07:
       mov       rdx,7FFC89D34158
       call      qword ptr [7FFC8969C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       near ptr M07_L01
M07_L08:
       cmp       r15d,[rbx+8]
       jae       near ptr M07_L19
       mov       edx,r15d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       mov       r8,[rdx+18]
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rsp+28],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rsp+48],ymm0
       vmovdqu   xmm0,xmmword ptr [rdx+40]
       vmovdqu   xmmword ptr [rsp+68],xmm0
       mov       rdx,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       cmp       [rbp+18],rdx
       jne       short M07_L14
       test      r8,r8
       je        short M07_L15
M07_L09:
       mov       edx,r15d
       mov       rcx,r14
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       inc       r15d
       cmp       r13d,r15d
       jg        short M07_L08
       jmp       near ptr M07_L04
M07_L10:
       mov       rcx,[rsi]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx+8]
       mov       rax,[rdx+18]
       test      rax,rax
       je        short M07_L16
       mov       rcx,rax
M07_L11:
       mov       rdx,rbx
       test      rdx,rdx
       je        short M07_L12
       cmp       [rdx],rcx
       jne       short M07_L17
M07_L12:
       lea       rcx,[rsi+20]
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M07_L05
M07_L13:
       mov       r8,29F90120008
       jmp       near ptr M07_L03
M07_L14:
       mov       [rsp+40],r8
       lea       rdx,[rsp+28]
       mov       rcx,[rbp+8]
       call      qword ptr [rbp+18]
       mov       r8,rax
       jmp       short M07_L09
M07_L15:
       mov       r8,29F90120008
       jmp       short M07_L09
M07_L16:
       mov       rdx,7FFC89D34158
       call      qword ptr [7FFC8969C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rcx,rax
       jmp       short M07_L11
M07_L17:
       mov       rdx,rbx
       call      qword ptr [7FFC896958D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       rdx,rax
       jmp       short M07_L12
M07_L18:
       mov       rdx,rbx
       mov       r8d,edi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       near ptr M07_L06
M07_L19:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 623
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
       call      qword ptr [7FFC89D77FD8]
       lea       rax,[M08_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D7C000]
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
       mov       rax,25EFB000038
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
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+28]
       mov       rcx,29F90120008
       test      rax,rax
       cmove     rax,rcx
       ret
; Total bytes of code 22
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
       call      qword ptr [7FFC89D77CA8]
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
       mov       rcx,25EFB000110
       mov       rbx,[rcx]
       test      rbx,rbx
       jne       short M13_L05
       mov       rcx,25EFB0000F0
       mov       rbx,[rcx]
       test      rbx,rbx
       je        short M13_L04
       mov       rcx,7FFC89DB4178
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M13_L01
M13_L03:
       mov       ecx,2
       call      qword ptr [7FFC89D772E8]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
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
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark.OrderWithComparer()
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
       mov       rax,1BCC6401F78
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
       mov       rcx,1BCC6401F88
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
       mov       rcx,1BCC6401F78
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
       vmovups   ymm0,[7FFC89DF8A20]
       vbroadcastss ymm1,dword ptr [7FFC89DF8A40]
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
       mov       rax,1BCC6401F88
       cmp       rcx,[rax]
       je        near ptr M00_L22
M00_L07:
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
M00_L08:
       lea       rcx,[r12+10]
       mov       [rsp+58],rcx
       mov       [rsp+60],edi
       lea       rcx,[rsp+58]
       mov       rdx,r13
       call      qword ptr [7FFC89A3C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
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
       call      qword ptr [7FFC898D7E58]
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
       mov       r8,7FFC89D18858
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       r13,[rsp+28]
       jmp       near ptr M00_L08
M00_L23:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rsp+30],rax
       mov       rcx,rax
       mov       rdx,r13
       mov       r8,7FFC89D18870
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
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
       mov       rdx,1BCC6401F78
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
       vmovups   ymm0,[7FFC89DF73E0]
       vbroadcastss ymm1,dword ptr [7FFC89DF7400]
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
       mov       rdx,1BCC6401F88
       cmp       rcx,[rdx]
       je        near ptr M01_L28
M01_L14:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rsi
       mov       rdx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89D50030
       call      qword ptr [7FFC896B5920]; System.Runtime.CompilerServices.VirtualDispatchHelpers.VirtualFunctionPointer(System.Object, IntPtr, IntPtr)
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
       call      qword ptr [7FFC89A3C7F8]; System.Collections.Generic.ArraySortHelper`1[[System.Int32, System.Private.CoreLib]].Sort(System.Span`1<Int32>, System.Comparison`1<Int32>)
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
       mov       r8,7FFC89D18858
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       jmp       near ptr M01_L15
M01_L29:
       mov       rcx,offset MT_System.Comparison<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rsi
       mov       r8,7FFC89D18870
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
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
       mov       r11,7FFC89600958
       call      qword ptr [r11]
       mov       ebx,eax
       jmp       near ptr M01_L03
M01_L34:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L04
M01_L35:
       mov       rcx,rax
       call      qword ptr [7FFC89C7F138]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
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
       call      qword ptr [7FFC89D17018]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L04
M01_L38:
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC89600960
       xor       r8d,r8d
       call      qword ptr [r11]
       jmp       near ptr M01_L04
M01_L39:
       mov       rax,1FD5B597140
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
       mov       r9,1BCC6400A10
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
       call      qword ptr [7FFC89D979C0]
       lea       rax,[M03_L00]
       add       rsp,28
       ret
       sub       rsp,28
       mov       rdx,rcx
       mov       ecx,40
       call      qword ptr [7FFC89D979D8]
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
       jmp       qword ptr [7FFC89C7F138]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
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
       call      qword ptr [7FFC89D97690]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark.OrderByWithoutComparer()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,38
       mov       rbx,[rcx+1B8]
       mov       rcx,24F63C01F70
       mov       rsi,[rcx]
       test      rsi,rsi
       je        near ptr M00_L17
M00_L00:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rax,24F63C00068
       mov       rbp,[rax]
       mov       r14,rbp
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
       mov       rdx,r14
       lea       rcx,[rdi+78]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rdi+90],0
       mov       rcx,24F63C01F78
       mov       rbx,[rcx]
       test      rbx,rbx
       je        near ptr M00_L18
M00_L01:
       mov       rcx,rdi
       mov       rdx,offset MT_System.Linq.IOrderedEnumerable<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       mov       r8,7FFC89CD3930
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
       jne       near ptr M00_L06
       mov       rsi,rbx
       test      rsi,rsi
       je        short M00_L03
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M00_L24
M00_L03:
       test      rsi,rsi
       je        near ptr M00_L25
       mov       rcx,rsi
       mov       r11,7FFC895D08F0
       call      qword ptr [r11]
       test      eax,eax
       jne       short M00_L04
       mov       rax,28FF8B97140
       jmp       short M00_L05
       nop       dword ptr [rax+rax]
M00_L04:
       movsxd    rdx,eax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rdi,rax
       mov       rcx,rsi
       mov       rdx,rdi
       mov       r11,7FFC895D08F8
       xor       r8d,r8d
       call      qword ptr [r11]
       mov       rax,rdi
M00_L05:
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
M00_L06:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M00_L23
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89C4FBA0]; System.Linq.Enumerable.ToArray[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester]](System.Collections.Generic.IEnumerable`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M00_L20
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rsi+78]
       mov       rcx,24F63C00A08
       cmp       r13,[rcx]
       je        near ptr M00_L21
M00_L07:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rdx,[rsi+70]
       movzx     eax,byte ptr [rsi+90]
       mov       [rsp+34],eax
       lea       rcx,[r12+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r12+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13d,[rsp+34]
       mov       [r12+28],r13b
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       r13,r12
       cmp       qword ptr [rsi+68],0
       je        short M00_L08
       mov       rcx,[rsi+68]
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M00_L22
       mov       rdx,r12
       call      qword ptr [7FFC89CD3460]; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       r13,rax
M00_L08:
       mov       esi,edi
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       r12,[rax+40]
       call      qword ptr [r12+20]
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+28],rax
       lea       r9,[rax+10]
       xor       ecx,ecx
       mov       edx,esi
       lea       rdx,[r9+rdx*4]
       cmp       esi,8
       jl        short M00_L10
       vmovups   ymm0,[7FFC8972A600]
       vbroadcastss ymm1,dword ptr [7FFC8972A620]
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
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,rax
       xor       r8d,r8d
       call      qword ptr [r12+30]
       mov       rsi,[rsp+28]
       xor       r13d,r13d
       test      r15d,r15d
       jle       short M00_L14
       cmp       edi,r15d
       jl        short M00_L16
       xor       r13d,r13d
M00_L13:
       imul      rcx,r13,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r12d,[rsi+r13+10]
       cmp       r12d,edi
       jae       near ptr M00_L26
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
       jmp       near ptr M00_L05
M00_L16:
       mov       ecx,r13d
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       r13d,edi
       jae       near ptr M00_L26
       mov       edx,r13d
       mov       r12d,[rsi+rdx*4+10]
       cmp       r12d,edi
       jae       near ptr M00_L26
       mov       edx,r12d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       vzeroupper
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       r13d
       cmp       r13d,r15d
       jl        short M00_L16
       jmp       short M00_L14
M00_L17:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,24F63C01F68
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC89686BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,24F63C01F70
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L18:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rdx,24F63C01F68
       mov       rdx,[rdx]
       mov       rcx,rbx
       mov       r8,offset DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       call      qword ptr [7FFC89686BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,24F63C01F78
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L01
M00_L19:
       mov       ecx,11
       call      qword ptr [7FFC898A7E58]
       int       3
M00_L20:
       mov       rax,rbx
       jmp       near ptr M00_L15
M00_L21:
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
       jmp       near ptr M00_L07
M00_L22:
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M00_L08
M00_L23:
       mov       rcx,rsi
       mov       rax,[rsi]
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
M00_L24:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M00_L03
M00_L25:
       mov       rcx,rbx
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
       jmp       qword ptr [7FFC89CC4798]
M00_L26:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1270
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
       mov       r9,24F63C00A10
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
       sub       rsp,48
       vzeroupper
       xor       eax,eax
       mov       [rsp+30],rax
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
       jne       near ptr M03_L05
       mov       rsi,rbx
       test      rsi,rsi
       je        short M03_L02
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       cmp       [rsi],rdx
       jne       near ptr M03_L16
M03_L02:
       test      rsi,rsi
       je        near ptr M03_L17
       mov       rcx,rsi
       mov       r11,7FFC895D08D0
       call      qword ptr [r11]
       test      eax,eax
       je        short M03_L04
       movsxd    rdx,eax
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbx,rax
       mov       rcx,rsi
       mov       rdx,rbx
       mov       r11,7FFC895D08D8
       xor       r8d,r8d
       call      qword ptr [r11]
       mov       rax,rbx
M03_L03:
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L04:
       mov       rax,28FF8B97140
       jmp       short M03_L03
M03_L05:
       mov       rcx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rsi],rcx
       jne       near ptr M03_L15
       mov       rcx,[rsi+60]
       call      qword ptr [7FFC89C4FBA0]
       mov       rbx,rax
       mov       edi,[rbx+8]
       cmp       edi,1
       jle       near ptr M03_L10
       mov       edx,edi
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.ValueTypes.Person[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       lea       r14,[rbp+10]
       mov       r15d,[rbp+8]
       mov       r13,[rsi+78]
       mov       rcx,24F63C00A08
       cmp       r13,[rcx]
       je        near ptr M03_L13
M03_L06:
       mov       rcx,offset MT_System.Linq.Enumerable+EnumerableSorter<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       mov       rdx,[rsi+70]
       movzx     eax,byte ptr [rsi+90]
       mov       [rsp+44],eax
       lea       rcx,[r12+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r12+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       r13d,[rsp+44]
       mov       [r12+28],r13b
       xor       ecx,ecx
       mov       [r12+18],rcx
       mov       r13,r12
       cmp       qword ptr [rsi+68],0
       je        short M03_L07
       mov       rcx,[rsi+68]
       mov       rdx,offset MT_System.Linq.Enumerable+OrderedIterator<DotNetTips.Spargine.Tester.Models.ValueTypes.Person, System.String>
       cmp       [rcx],rdx
       jne       near ptr M03_L14
       mov       rdx,r12
       call      qword ptr [7FFC89CD3460]; System.Linq.Enumerable+OrderedIterator`2[[DotNetTips.Spargine.Tester.Models.ValueTypes.Person, DotNetTips.Spargine.10.Tester],[System.__Canon, System.Private.CoreLib]].GetEnumerableSorter(EnumerableSorter`1<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>)
       mov       r13,rax
M03_L07:
       mov       esi,edi
       mov       rcx,r13
       mov       rdx,rbx
       mov       r8d,esi
       mov       rax,[r13]
       mov       r12,[rax+40]
       call      qword ptr [r12+20]
       mov       edx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rsp+28],rax
       lea       rcx,[rax+10]
       mov       [rsp+30],rcx
       mov       [rsp+38],esi
       lea       rcx,[rsp+30]
       xor       edx,edx
       call      qword ptr [7FFC89A0C468]; System.Linq.Enumerable.FillIncrementing[[System.Int32, System.Private.CoreLib]](System.Span`1<Int32>, Int32)
       lea       r9d,[rsi-1]
       mov       rcx,r13
       mov       rdx,[rsp+28]
       xor       r8d,r8d
       call      qword ptr [r12+30]
       mov       rsi,[rsp+28]
       xor       r13d,r13d
       test      r15d,r15d
       jle       short M03_L09
       cmp       edi,r15d
       jl        short M03_L12
       xor       r13d,r13d
M03_L08:
       imul      rcx,r13,14
       add       rcx,r14
       cmp       [rcx],cl
       mov       r12d,[rsi+r13+10]
       cmp       r12d,edi
       jae       near ptr M03_L18
       mov       edx,r12d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       add       r13,4
       dec       r15d
       jne       short M03_L08
M03_L09:
       mov       rax,rbp
       jmp       short M03_L11
M03_L10:
       mov       rax,rbx
M03_L11:
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M03_L12:
       mov       ecx,r13d
       imul      rcx,50
       add       rcx,r14
       cmp       [rcx],cl
       cmp       r13d,edi
       jae       near ptr M03_L18
       mov       edx,r13d
       mov       r12d,[rsi+rdx*4+10]
       cmp       r12d,edi
       jae       near ptr M03_L18
       mov       edx,r12d
       imul      rdx,50
       lea       rdx,[rbx+rdx+10]
       cmp       [rdx],dl
       mov       r8d,50
       call      System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       inc       r13d
       cmp       r13d,r15d
       jl        short M03_L12
       jmp       short M03_L09
M03_L13:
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
       jmp       near ptr M03_L06
M03_L14:
       mov       rdx,r12
       mov       rax,[rcx]
       mov       rax,[rax+50]
       call      qword ptr [rax+38]
       mov       r13,rax
       jmp       near ptr M03_L07
M03_L15:
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+48]
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax+30]
M03_L16:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person>
       call      qword ptr [7FFC897FF618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M03_L02
M03_L17:
       mov       rcx,rbx
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC89CC4798]
M03_L18:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 860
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
       mov       rcx,24F63C00A08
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
       mov       rcx,24F63C00A08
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
       call      qword ptr [7FFC89CD3460]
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
       mov       rdx,7FFC89CA7570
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
       mov       rdx,7FFC89CA7588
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
; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       sub       rsp,28
       cmp       r8,4000
       ja        short M05_L02
       call      00007FFCE92B06F0
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M05_L01
M05_L00:
       add       rsp,28
       ret
M05_L01:
       call      CORINFO_HELP_POLL_GC
       jmp       short M05_L00
M05_L02:
       add       rsp,28
       jmp       qword ptr [7FFC89CC49F0]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 49
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_0(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+28]
       mov       rcx,28FF8B90008
       test      rax,rax
       cmove     rax,rcx
       ret
; Total bytes of code 22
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
       call      qword ptr [7FFC89D45248]
       int       3
; Total bytes of code 44
```
```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.Comparers.PersonValComparerByLastNameThenFirstNameBenchmark+<>c.<OrderByWithoutComparer>b__3_1(DotNetTips.Spargine.Tester.Models.ValueTypes.Person)
       mov       rax,[rdx+18]
       mov       rcx,28FF8B90008
       test      rax,rax
       cmove     rax,rcx
       ret
; Total bytes of code 22
```
```assembly
; System.Globalization.CultureInfo.get_CurrentCulture()
       sub       rsp,28
       call      qword ptr [7FFC82D8AEB0]
       mov       rax,[rax+10]
       test      rax,rax
       je        short M09_L01
M09_L00:
       add       rsp,28
       ret
M09_L01:
       call      qword ptr [7FFC82D897E8]
       mov       rcx,[rax+20]
       test      rcx,rcx
       jne       short M09_L02
       mov       rcx,[rax]
       test      rcx,rcx
       mov       rax,rcx
       jne       short M09_L00
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,28
       jmp       qword ptr [rax]
M09_L02:
       mov       rax,rcx
       jmp       short M09_L00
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
```assembly
; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       test      rdx,rdx
       je        short M11_L06
       mov       rax,[rdx]
       movzx     r8d,word ptr [rax+0E]
       test      r8,r8
       je        short M11_L03
       mov       r10,[rax+38]
       cmp       r8,4
       jl        short M11_L01
       cmp       [r10],rcx
       je        short M11_L06
M11_L00:
       cmp       [r10+8],rcx
       je        short M11_L06
       cmp       [r10+10],rcx
       je        short M11_L06
       cmp       [r10+18],rcx
       je        short M11_L06
       add       r10,20
       add       r8,0FFFFFFFFFFFFFFFC
       cmp       r8,4
       jge       short M11_L04
       test      r8,r8
       je        short M11_L03
M11_L01:
       cmp       [r10],rcx
       je        short M11_L06
M11_L02:
       add       r10,8
       dec       r8
       test      r8,r8
       jle       short M11_L03
       cmp       [r10],rcx
       je        short M11_L06
       jmp       short M11_L02
M11_L03:
       test      dword ptr [rax],500C0000
       je        short M11_L05
       jmp       qword ptr [7FFC89A0DAA0]; System.Runtime.CompilerServices.CastHelpers.IsInstance_Helper(Void*, System.Object)
M11_L04:
       cmp       [r10],rcx
       je        short M11_L06
       jmp       short M11_L00
M11_L05:
       xor       edx,edx
M11_L06:
       mov       rax,rdx
       ret
; Total bytes of code 121
```

