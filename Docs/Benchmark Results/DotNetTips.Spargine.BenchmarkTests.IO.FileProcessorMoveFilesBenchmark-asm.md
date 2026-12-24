## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.BenchmarkTests.IO.FileProcessorMoveFilesBenchmark.MoveFiles()
       push      rbp
       sub       rsp,60
       lea       rbp,[rsp+60]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-30],ymm4
       vmovdqa   xmmword ptr [rbp-10],xmm4
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rax,[rax+1B0]
       mov       [rbp-20],rax
       mov       rax,[rbp+10]
       mov       rax,[rax+1B8]
       mov       [rbp-28],rax
       mov       rax,[rbp+10]
       mov       rax,[rax+1A8]
       mov       [rbp-30],rax
       mov       dword ptr [rbp-10],1
       xor       eax,eax
       mov       [rbp-18],rax
       mov       rax,[rbp-18]
       mov       [rsp+20],rax
       lea       r9,[rbp-10]
       mov       rcx,[rbp-20]
       mov       rdx,[rbp-28]
       mov       r8,[rbp-30]
       cmp       [rcx],ecx
       call      qword ptr [7FFC0FCBF8D0]; DotNetTips.Spargine.IO.FileProcessor.MoveFiles(System.Collections.Generic.IEnumerable`1<System.IO.FileInfo>, System.IO.DirectoryInfo, Boolean ByRef, System.Threading.CancellationToken)
       mov       [rbp-4],eax
       mov       rcx,[rbp+10]
       mov       edx,[rbp-4]
       call      qword ptr [7FFC0FCBF8B8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.Int32, System.Private.CoreLib]](Int32)
       nop
       add       rsp,60
       pop       rbp
       ret
; Total bytes of code 142
```
```assembly
; DotNetTips.Spargine.IO.FileProcessor.MoveFiles(System.Collections.Generic.IEnumerable`1<System.IO.FileInfo>, System.IO.DirectoryInfo, Boolean ByRef, System.Threading.CancellationToken)
; 		destination = destination.ArgumentNotNull();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		var list = PrepareList(files);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		if (list is null)
; 		^^^^^^^^^^^^^^^^^
; 			return 0;
; 			^^^^^^^^^
; 		_ = destination.CheckExists(createDirectory: true);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		var destinationPath = PathHelper.EnsureTrailingSlash(destination.FullName);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		var successCount = 0;
; 		^^^^^^^^^^^^^^^^^^^^^
; 		var listCount = list.Count;
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		var canBeCanceled = cancellationToken.CanBeCanceled;
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		var psw = this.CreateStopwatch(nameof(this.MoveFiles));
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		for (var fileIndex = 0; fileIndex < listCount; fileIndex++)
; 		     ^^^^^^^^^^^^^^^^^
; 			if (canBeCanceled)
; 			^^^^^^^^^^^^^^^^^^
; 				cancellationToken.ThrowIfCancellationRequested();
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			successCount += this.MoveFileItem(list[fileIndex], destinationPath, overwrite, psw);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		return successCount;
; 		^^^^^^^^^^^^^^^^^^^^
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
       vmovdqu   xmmword ptr [rbp-64],xmm4
       xor       eax,eax
       mov       [rbp-54],rax
       mov       [rbp-4C],eax
       mov       rbx,rcx
       mov       r14,rdx
       mov       rdi,r8
       mov       rsi,r9
       test      rdi,rdi
       je        near ptr M01_L86
       test      r14,r14
       je        near ptr M01_L91
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<RemoveNulls>d__33<System.IO.FileInfo>
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       dword ptr [r15+28],0FFFFFFFE
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       mov       [r15+2C],eax
       lea       rcx,[r15+18]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,offset MT_System.Collections.Generic.HashSet<System.IO.FileInfo>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,2D51E4022A0
       mov       rdx,[rcx]
       lea       rcx,[r14+18]
       call      CORINFO_HELP_ASSIGN_REF
       cmp       dword ptr [r15+28],0FFFFFFFE
       jne       near ptr M01_L87
       mov       r13d,[r15+2C]
       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
       cmp       r13d,eax
       jne       near ptr M01_L87
       xor       ecx,ecx
       mov       [r15+28],ecx
       mov       r13,r15
M01_L00:
       mov       rdx,[r15+18]
       lea       rcx,[r13+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbp-80],r13
M01_L01:
       mov       rcx,[rbp-80]
       mov       [rbp-88],rcx
       mov       edx,[rcx+28]
       test      edx,edx
       je        near ptr M01_L06
       cmp       edx,1
       jne       near ptr M01_L11
M01_L02:
       mov       dword ptr [rcx+28],0FFFFFFFD
M01_L03:
       mov       rdx,[rbp-88]
       mov       rax,[rdx+20]
       mov       rdx,offset MT_System.Collections.Generic.List<System.IO.FileInfo>+Enumerator
       cmp       [rax],rdx
       jne       near ptr M01_L16
       lea       r15,[rax+8]
       mov       rdx,[r15]
       mov       rax,rdx
       mov       r8d,[r15+10]
       cmp       r8d,[rdx+14]
       jne       near ptr M01_L17
       mov       edx,[r15+14]
       cmp       edx,[rax+10]
       jae       near ptr M01_L08
       mov       rax,[rax+8]
       cmp       edx,[rax+8]
       jae       near ptr M01_L18
       mov       edx,edx
       mov       rdx,[rax+rdx*8+10]
       lea       rcx,[r15+8]
       call      CORINFO_HELP_ASSIGN_REF
       inc       dword ptr [r15+14]
M01_L04:
       mov       rcx,[rbp-88]
       mov       rcx,[rcx+20]
       mov       r11,offset MT_System.Collections.Generic.List<System.IO.FileInfo>+Enumerator
       cmp       [rcx],r11
       jne       near ptr M01_L15
       mov       rdx,[rcx+10]
M01_L05:
       test      rdx,rdx
       je        near ptr M01_L03
       mov       rax,[rbp-88]
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rbp-88]
       mov       dword ptr [rcx+28],1
       mov       r15d,1
       jmp       near ptr M01_L20
M01_L06:
       mov       dword ptr [rcx+28],0FFFFFFFF
       mov       r15,[rcx+10]
       mov       rdx,r15
       test      rdx,rdx
       je        near ptr M01_L12
       lea       rcx,[rcx+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,offset MT_System.Collections.Generic.List<System.IO.FileInfo>
       cmp       [r15],rcx
       jne       near ptr M01_L14
       cmp       dword ptr [r15+10],0
       je        near ptr M01_L13
       mov       rcx,offset MT_System.Collections.Generic.List<System.IO.FileInfo>+Enumerator
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       r12d,[r15+14]
       lea       rcx,[r13+8]
       mov       rdx,r15
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [r13+10],rcx
       mov       [r13+18],r12d
       mov       [r13+1C],ecx
M01_L07:
       mov       rcx,[rbp-80]
       lea       rcx,[rcx+20]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rbp-80]
       jmp       near ptr M01_L02
M01_L08:
       xor       edx,edx
       mov       [r15+8],rdx
       mov       dword ptr [r15+14],0FFFFFFFF
M01_L09:
       mov       r11,[rbp-88]
       mov       dword ptr [r11+28],0FFFFFFFF
       mov       r11,[rbp-88]
       mov       r11,[r11+20]
       test      r11,r11
       je        short M01_L10
       mov       rax,offset MT_System.Collections.Generic.List<System.IO.FileInfo>+Enumerator
       cmp       [r11],rax
       jne       near ptr M01_L19
M01_L10:
       mov       rax,[rbp-88]
       xor       edx,edx
       mov       [rax+20],rdx
       mov       rcx,[rbp-80]
M01_L11:
       xor       r15d,r15d
       jmp       near ptr M01_L20
M01_L12:
       call      qword ptr [7FFC0FC1F3D8]
       mov       ecx,71
       mov       rdx,7FFC0FA459C0
       call      qword ptr [7FFC0F877798]
       mov       r13,rax
       mov       ecx,1AD3
       mov       rdx,7FFC0F924F20
       call      qword ptr [7FFC0F877798]
       mov       rdx,rax
       mov       rcx,r13
       call      qword ptr [7FFC0F657858]; System.String.Concat(System.String, System.String)
       mov       rdi,rax
       mov       ecx,1
       mov       rdx,7FFC0FA459C0
       call      qword ptr [7FFC0F877798]
       mov       rdx,rax
       mov       rcx,rdi
       call      qword ptr [7FFC0F657858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFC0FD4ED30]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFC0FD4D650]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M01_L13:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.IO.FileInfo>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,2D51E402460
       mov       r13,[rcx]
       jmp       near ptr M01_L07
       nop       dword ptr [rax]
M01_L14:
       mov       rcx,r15
       mov       r11,7FFC0F5A0EC0
       call      qword ptr [r11]
       mov       r13,rax
       jmp       near ptr M01_L07
M01_L15:
       mov       r11,7FFC0F5A0ED0
       call      qword ptr [r11]
       mov       rdx,rax
       jmp       near ptr M01_L05
M01_L16:
       mov       rcx,rax
       mov       r11,7FFC0F5A0EC8
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L04
       jmp       near ptr M01_L09
M01_L17:
       call      qword ptr [7FFC0F87C138]
       int       3
M01_L18:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L19:
       mov       rcx,r11
       mov       r11,7FFC0F5A0ED8
       call      qword ptr [r11]
       jmp       near ptr M01_L10
M01_L20:
       test      r15d,r15d
       je        near ptr M01_L73
       mov       rcx,[rbp-80]
       mov       r15,[rcx+8]
       cmp       qword ptr [r14+8],0
       je        near ptr M01_L32
M01_L21:
       mov       r13,[r14+10]
       mov       r12,[r14+18]
       xor       eax,eax
       mov       [rbp-3C],eax
       test      r15,r15
       je        near ptr M01_L52
       mov       rdx,offset MT_System.Collections.Generic.ObjectEqualityComparer<System.IO.FileInfo>
       cmp       [r12],rdx
       jne       near ptr M01_L55
       mov       [rbp-50],r15
       xor       edx,edx
       mov       [rbp-58],rdx
       lea       rdx,[rbp-50]
       cmp       qword ptr [rbp-58],0
       jne       short M01_L22
       mov       rdx,[rbp-50]
       mov       [rbp-58],rdx
       lea       rdx,[rbp-58]
       cmp       qword ptr [rbp-58],0
       je        near ptr M01_L53
M01_L22:
       mov       rdx,[rdx]
       mov       [rbp-0B0],rdx
       mov       r8,offset MT_System.IO.FileInfo
       cmp       [rdx],r8
       jne       near ptr M01_L54
       mov       rcx,rdx
       call      00007FFC6F250F30
       test      eax,eax
       je        near ptr M01_L35
M01_L23:
       mov       r8d,eax
M01_L24:
       xor       ecx,ecx
       mov       [rbp-58],rcx
M01_L25:
       mov       eax,r8d
M01_L26:
       mov       [rbp-40],eax
       mov       rdx,[r14+8]
       mov       r8d,eax
       imul      r8,[r14+20]
       shr       r8,20
       inc       r8
       mov       r11d,[rdx+8]
       mov       r10d,r11d
       imul      r8,r10
       shr       r8,20
       cmp       r8d,r11d
       jae       near ptr M01_L72
       mov       r8d,r8d
       lea       r10,[rdx+r8*4+10]
       mov       [rbp-98],r10
       mov       r9d,[r10]
       dec       r9d
       js        short M01_L29
M01_L27:
       cmp       r9d,[r13+8]
       jae       near ptr M01_L72
       mov       edx,r9d
       shl       rdx,4
       lea       r9,[r13+rdx+10]
       mov       [rbp-0A0],r9
       cmp       [r9+8],eax
       je        near ptr M01_L56
M01_L28:
       mov       r9d,[r9+0C]
       mov       edx,[rbp-3C]
       inc       edx
       mov       [rbp-3C],edx
       cmp       [r13+8],edx
       jb        near ptr M01_L71
       test      r9d,r9d
       mov       eax,[rbp-40]
       jge       short M01_L27
M01_L29:
       cmp       dword ptr [r14+30],0
       jg        near ptr M01_L57
       mov       r8d,[r14+28]
       mov       [rbp-44],r8d
       cmp       [r13+8],r8d
       je        near ptr M01_L36
M01_L30:
       mov       r8d,[rbp-44]
       mov       r13d,r8d
       lea       r8d,[r13+1]
       mov       [r14+28],r8d
       mov       r8,[r14+10]
M01_L31:
       cmp       r13d,[r8+8]
       jae       near ptr M01_L72
       mov       r9d,r13d
       shl       r9,4
       mov       [rbp-90],r8
       lea       r9,[r8+r9+10]
       mov       [r9+8],eax
       mov       r10,[rbp-98]
       mov       eax,[r10]
       dec       eax
       mov       [r9+0C],eax
       mov       rcx,r9
       mov       rdx,r15
       call      CORINFO_HELP_ASSIGN_REF
       inc       r13d
       mov       rdx,[rbp-98]
       mov       [rdx],r13d
       inc       dword ptr [r14+34]
       cmp       dword ptr [rbp-3C],64
       jbe       near ptr M01_L01
       jmp       near ptr M01_L70
M01_L32:
       mov       rax,7FFC6E441690
       xor       edx,edx
       mov       r8d,48
M01_L33:
       mov       r13d,[rax+rdx]
       test      r13d,r13d
       jge       short M01_L34
       add       rdx,4
       dec       r8d
       jne       short M01_L33
       jmp       near ptr M01_L46
M01_L34:
       movsxd    rdx,r13d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r12,rax
       movsxd    rdx,r13d
       mov       rcx,offset MT_System.Collections.Generic.HashSet<System.IO.FileInfo>+Entry[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rbp-0A8],rax
       mov       dword ptr [r14+2C],0FFFFFFFF
       lea       rcx,[r14+8]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r14+10]
       mov       rdx,[rbp-0A8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,0FFFFFFFFFFFFFFFF
       mov       ecx,r13d
       xor       edx,edx
       div       rcx
       inc       rax
       mov       [r14+20],rax
       jmp       near ptr M01_L21
M01_L35:
       mov       rcx,[rbp-0B0]
       call      qword ptr [7FFC0F65E988]; System.Runtime.CompilerServices.RuntimeHelpers.<GetHashCode>g__GetHashCodeWorker|15_0(System.Object)
       jmp       near ptr M01_L23
M01_L36:
       mov       r10d,[r14+28]
       lea       r9d,[r10+r10]
       cmp       r9d,7FFFFFC3
       ja        near ptr M01_L58
M01_L37:
       mov       ecx,r9d
       call      qword ptr [7FFC0F655A88]; System.Collections.HashHelpers.GetPrime(Int32)
       mov       r13d,eax
M01_L38:
       movsxd    rdx,r13d
       mov       rcx,offset MT_System.Collections.Generic.HashSet<System.IO.FileInfo>+Entry[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       [rbp-0B8],rax
       mov       r10d,[r14+28]
       mov       [rbp-5C],r10d
       mov       rcx,[r14+10]
       mov       rdx,rcx
       mov       [rbp-0C0],rdx
       test      rdx,rdx
       je        near ptr M01_L67
       mov       rcx,[rdx]
       cmp       rcx,[rax]
       jne       near ptr M01_L64
       cmp       dword ptr [rcx+4],18
       jne       near ptr M01_L63
       cmp       r10d,[rdx+8]
       ja        near ptr M01_L62
       cmp       r10d,[rax+8]
       ja        near ptr M01_L61
       mov       r8d,r10d
       movzx     r9d,word ptr [rcx]
       imul      r8,r9
       add       rdx,10
       lea       r9,[rax+10]
       test      dword ptr [rcx],1000000
       je        near ptr M01_L66
       mov       rax,[rbp-0B8]
       cmp       r8,4000
       ja        near ptr M01_L65
       mov       rcx,r9
       call      00007FFC6F2506F0
       cmp       dword ptr [7FFC6F593B10],0
       jne       near ptr M01_L60
M01_L39:
       movsxd    rdx,r13d
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       lea       rcx,[r14+8]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,0FFFFFFFFFFFFFFFF
       mov       ecx,r13d
       xor       edx,edx
       div       rcx
       inc       rax
       mov       [r14+20],rax
       xor       ecx,ecx
       mov       r13d,[rbp-5C]
       test      r13d,r13d
       jle       near ptr M01_L45
       mov       r8,[rbp-0B8]
       cmp       [r8+8],r13d
       jl        near ptr M01_L43
M01_L40:
       mov       edx,ecx
       shl       rdx,4
       lea       rdx,[r8+rdx+10]
       cmp       dword ptr [rdx+0C],0FFFFFFFF
       jl        short M01_L41
       mov       eax,[rdx+8]
       mov       r10,[r14+8]
       mov       r9d,eax
       imul      r9,[r14+20]
       shr       r9,20
       inc       r9
       mov       eax,[r10+8]
       mov       r11d,eax
       imul      r9,r11
       shr       r9,20
       cmp       r9d,eax
       jae       near ptr M01_L72
       mov       r9d,r9d
       lea       rax,[r10+r9*4+10]
       mov       r10d,[rax]
       dec       r10d
       mov       [rdx+0C],r10d
       lea       edx,[rcx+1]
       mov       [rax],edx
M01_L41:
       inc       ecx
       cmp       ecx,r13d
       jl        short M01_L40
M01_L42:
       lea       rcx,[r14+10]
       mov       rdx,r8
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[r14+8]
       mov       r13d,[rbp-40]
       mov       edx,r13d
       imul      rdx,[r14+20]
       shr       rdx,20
       inc       rdx
       mov       eax,[rcx+8]
       imul      rdx,rax
       shr       rdx,20
       cmp       edx,[rcx+8]
       jae       near ptr M01_L72
       mov       edx,edx
       lea       r10,[rcx+rdx*4+10]
       mov       rax,r10
       mov       [rbp-98],rax
       mov       eax,r13d
       jmp       near ptr M01_L30
M01_L43:
       cmp       ecx,[r8+8]
       jae       near ptr M01_L72
       mov       eax,ecx
       shl       rax,4
       lea       rdx,[r8+rax+10]
       cmp       dword ptr [rdx+0C],0FFFFFFFF
       jl        short M01_L44
       mov       eax,[rdx+8]
       mov       r10,[r14+8]
       mov       r9d,eax
       imul      r9,[r14+20]
       shr       r9,20
       inc       r9
       mov       eax,[r10+8]
       imul      r9,rax
       shr       r9,20
       cmp       r9d,[r10+8]
       jae       near ptr M01_L72
       mov       eax,r9d
       lea       rax,[r10+rax*4+10]
       mov       r10d,[rax]
       dec       r10d
       mov       [rdx+0C],r10d
       lea       edx,[rcx+1]
       mov       [rax],edx
M01_L44:
       inc       ecx
       cmp       ecx,r13d
       jl        short M01_L43
       jmp       near ptr M01_L42
M01_L45:
       mov       r8,[rbp-0B8]
       jmp       near ptr M01_L42
M01_L46:
       mov       r13d,1
       jmp       short M01_L49
M01_L47:
       mov       ecx,r13d
       call      qword ptr [7FFC0FD4C1B0]
       test      eax,eax
       je        short M01_L48
       lea       ecx,[r13-1]
       mov       edx,288DF0CB
       mov       eax,edx
       imul      ecx
       mov       eax,edx
       shr       eax,1F
       sar       edx,4
       add       edx,eax
       imul      edx,65
       sub       ecx,edx
       jne       short M01_L50
M01_L48:
       add       r13d,2
M01_L49:
       cmp       r13d,7FFFFFFF
       jl        short M01_L47
       jmp       short M01_L51
M01_L50:
       jmp       near ptr M01_L34
M01_L51:
       xor       r13d,r13d
       jmp       near ptr M01_L34
M01_L52:
       xor       edx,edx
       xor       r10d,r10d
       mov       eax,r10d
       jmp       near ptr M01_L26
M01_L53:
       xor       r8d,r8d
       jmp       near ptr M01_L24
M01_L54:
       mov       rcx,rdx
       mov       rdx,[rdx]
       mov       rdx,[rdx+40]
       call      qword ptr [rdx+18]
       mov       r8d,eax
       jmp       near ptr M01_L24
M01_L55:
       mov       rcx,r12
       mov       rdx,r15
       mov       r11,7FFC0F5A0EB0
       call      qword ptr [r11]
       mov       r8d,eax
       jmp       near ptr M01_L25
M01_L56:
       mov       rdx,[r9]
       mov       rcx,r12
       mov       r8,r15
       mov       r11,7FFC0F5A0EB8
       call      qword ptr [r11]
       test      eax,eax
       mov       r9,[rbp-0A0]
       jne       near ptr M01_L01
       jmp       near ptr M01_L28
M01_L57:
       mov       r8d,[r14+2C]
       dec       dword ptr [r14+30]
       mov       r9d,[r14+2C]
       cmp       r9d,[r13+8]
       jae       near ptr M01_L72
       shl       r9,4
       mov       r9d,[r13+r9+1C]
       neg       r9d
       add       r9d,0FFFFFFFD
       mov       [r14+2C],r9d
       mov       ecx,r8d
       mov       r8,r13
       mov       r13d,ecx
       jmp       near ptr M01_L31
M01_L58:
       cmp       r10d,7FFFFFC3
       jge       short M01_L59
       mov       r13d,7FFFFFC3
       jmp       near ptr M01_L38
M01_L59:
       jmp       near ptr M01_L37
M01_L60:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L39
M01_L61:
       jmp       short M01_L68
M01_L62:
       jmp       short M01_L68
M01_L63:
       jmp       short M01_L68
M01_L64:
       jmp       short M01_L68
M01_L65:
       mov       rcx,r9
       call      qword ptr [7FFC0FC1EDF0]
       jmp       near ptr M01_L39
M01_L66:
       mov       rcx,r9
       call      qword ptr [7FFC0F655818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L39
M01_L67:
       xor       ecx,ecx
       mov       [rbp-60],ecx
       jmp       short M01_L69
M01_L68:
       mov       rcx,rdx
       xor       edx,edx
       call      qword ptr [7FFC0FCB70A8]; System.Array.GetLowerBound(Int32)
       mov       [rbp-60],eax
       mov       rax,[rbp-0B8]
M01_L69:
       mov       rcx,rax
       xor       edx,edx
       call      qword ptr [7FFC0FCB70A8]; System.Array.GetLowerBound(Int32)
       mov       r9d,eax
       mov       eax,[rbp-5C]
       mov       [rsp+20],eax
       xor       ecx,ecx
       mov       [rsp+28],ecx
       mov       rcx,[rbp-0C0]
       mov       edx,[rbp-60]
       mov       r8,[rbp-0B8]
       call      qword ptr [7FFC0FCB70C0]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L39
M01_L70:
       mov       r13,[rbp-90]
       mov       rdx,r12
       mov       rcx,offset MT_System.Collections.Generic.NonRandomizedStringEqualityComparer
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        near ptr M01_L01
       mov       edx,[r13+8]
       mov       rcx,r14
       mov       r8d,1
       call      qword ptr [7FFC0F9D7F48]; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]].Resize(Int32, Boolean)
       mov       rcx,r14
       mov       rdx,r15
       call      qword ptr [7FFC0F65E9A0]; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]].FindItemIndex(System.__Canon)
       jmp       near ptr M01_L01
M01_L71:
       call      qword ptr [7FFC0F877A08]
       int       3
M01_L72:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L73:
       mov       rcx,[rbp-80]
       mov       r15d,[rcx+28]
       cmp       r15d,0FFFFFFFD
       je        near ptr M01_L88
       cmp       r15d,1
       je        near ptr M01_L88
M01_L74:
       xor       eax,eax
       mov       [rcx+20],rax
       mov       dword ptr [rcx+28],0FFFFFFFE
       mov       ecx,[r14+28]
       test      ecx,ecx
       jle       short M01_L75
       mov       rax,[r14+10]
       mov       eax,[rax+8]
       cdq
       idiv      ecx
       cmp       eax,3
       jg        near ptr M01_L89
M01_L75:
       mov       rcx,offset MT_System.Collections.Generic.List<System.IO.FileInfo>
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       rcx,r14
       mov       r11,7FFC0F5A0F00
       call      qword ptr [r11]
       mov       r15d,eax
       test      r15d,r15d
       je        near ptr M01_L90
       movsxd    rdx,r15d
       mov       rcx,offset MT_System.IO.FileInfo[]
       call      CORINFO_HELP_NEWARR_1_PTR
       lea       rcx,[r13+8]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,[r13+8]
       mov       rcx,r14
       mov       r11,7FFC0F5A0F08
       xor       r8d,r8d
       call      qword ptr [r11]
       mov       [r13+10],r15d
M01_L76:
       cmp       dword ptr [r13+10],0
       je        near ptr M01_L91
M01_L77:
       test      r13,r13
       je        near ptr M01_L92
       mov       rcx,[rdi+8]
       call      qword ptr [7FFC0FCBFC30]; System.IO.Directory.Exists(System.String)
       test      eax,eax
       je        near ptr M01_L93
M01_L78:
       mov       rdi,[rdi+8]
       test      rdi,rdi
       je        near ptr M01_L94
       mov       ecx,[rdi+8]
       cmp       dword ptr [rdi+8],0
       je        near ptr M01_L94
       movzx     ecx,word ptr [rdi+0C]
       cmp       ecx,100
       jge       near ptr M01_L96
       cmp       ecx,100
       jae       near ptr M01_L104
       mov       rax,7FFC6E436C20
       test      byte ptr [rax+rcx],80
       jne       near ptr M01_L98
M01_L79:
       mov       ecx,[rdi+8]
       dec       ecx
       cmp       ecx,[rdi+8]
       jae       near ptr M01_L104
       movzx     ecx,word ptr [rdi+rcx*2+0C]
       cmp       ecx,100
       jge       near ptr M01_L97
       cmp       ecx,100
       jae       near ptr M01_L104
       mov       rax,7FFC6E436C20
       test      byte ptr [rax+rcx],80
       jne       near ptr M01_L98
M01_L80:
       mov       r14,rdi
       mov       r15d,[r14+8]
       lea       edx,[r15-1]
       cmp       edx,r15d
       jae       near ptr M01_L104
       cmp       word ptr [r14+rdx*2+0C],5C
       je        short M01_L81
       add       rdi,0C
       mov       dword ptr [rbp-64],5C
       mov       edx,r15d
       add       edx,1
       jo        near ptr M01_L105
       test      edx,edx
       je        near ptr M01_L99
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFC6F2D4D30
       mov       r14,rax
       lea       r12,[r14+0C]
       mov       eax,[r14+8]
       mov       [rbp-68],eax
       cmp       r15d,eax
       ja        near ptr M01_L100
       mov       r8d,r15d
       add       r8,r8
       mov       rcx,r12
       mov       rdx,rdi
       call      qword ptr [7FFC0F655818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       eax,r15d
       lea       rax,[r12+rax*2]
       mov       edi,[rbp-68]
       sub       edi,r15d
       je        near ptr M01_L100
       lea       rcx,[rbp-64]
       movzx     edx,word ptr [rcx]
       mov       [rax],dx
M01_L81:
       xor       edi,edi
       mov       r15d,[r13+10]
       cmp       qword ptr [rbp+30],0
       setne     r12b
       movzx     r12d,r12b
       cmp       qword ptr [rbx+8],0
       jne       near ptr M01_L101
       xor       eax,eax
M01_L82:
       mov       [rbp-78],rax
       xor       edx,edx
       mov       [rbp-70],rdx
       test      r15d,r15d
       jle       short M01_L85
M01_L83:
       test      r12d,r12d
       jne       near ptr M01_L102
M01_L84:
       mov       rdx,[rbp-70]
       cmp       edx,[r13+10]
       jae       near ptr M01_L103
       mov       r9,[r13+8]
       cmp       edx,[r9+8]
       jae       near ptr M01_L104
       mov       [rbp-70],rdx
       mov       r9,[r9+rdx*8+10]
       mov       rax,[rbp-78]
       mov       [rsp+20],rax
       mov       rdx,r9
       movzx     r9d,byte ptr [rsi]
       mov       rcx,rbx
       mov       r8,r14
       call      qword ptr [7FFC0FCBF9D8]; DotNetTips.Spargine.IO.FileProcessor.MoveFileItem(System.IO.FileInfo, System.String, Boolean, DotNetTips.Spargine.Core.Diagnostics.PerformanceStopwatch)
       add       edi,eax
       jo        near ptr M01_L105
       mov       rdx,[rbp-70]
       add       edx,1
       jo        near ptr M01_L105
       cmp       edx,r15d
       mov       [rbp-70],rdx
       jl        short M01_L83
M01_L85:
       mov       eax,edi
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
M01_L86:
       call      qword ptr [7FFC0FC1F3D8]
       mov       ecx,7CD
       mov       rdx,7FFC0FA44A78
       call      qword ptr [7FFC0F877798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFC0F924F20
       call      qword ptr [7FFC0F877798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC0F657858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,1
       mov       rdx,7FFC0FA44A78
       call      qword ptr [7FFC0F877798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC0F657858]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFC0FD4ED30]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFC0FD4D650]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M01_L87:
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<RemoveNulls>d__33<System.IO.FileInfo>
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       rcx,r13
       xor       edx,edx
       call      qword ptr [7FFC0FCBFAE0]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<RemoveNulls>d__33`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
       jmp       near ptr M01_L00
M01_L88:
       call      qword ptr [7FFC0FCBFB70]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<RemoveNulls>d__33`1[[System.__Canon, System.Private.CoreLib]].<>m__Finally1()
       mov       rcx,[rbp-80]
       jmp       near ptr M01_L74
M01_L89:
       mov       edx,ecx
       sub       edx,[r14+30]
       mov       rcx,r14
       call      qword ptr [7FFC0FD4FC48]
       jmp       near ptr M01_L75
M01_L90:
       mov       rcx,2D51E402298
       mov       rdx,[rcx]
       lea       rcx,[r13+8]
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M01_L76
       int       3
M01_L91:
       xor       r13d,r13d
       jmp       near ptr M01_L77
M01_L92:
       xor       eax,eax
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
M01_L93:
       mov       rcx,rdi
       call      qword ptr [7FFC0FCBFC60]
       mov       rcx,[rdi+8]
       call      qword ptr [7FFC0FCBFC30]; System.IO.Directory.Exists(System.String)
       jmp       near ptr M01_L78
M01_L94:
       call      qword ptr [7FFC0FA84C90]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M01_L95
       call      qword ptr [7FFC0FD4ED30]
       mov       rbx,rax
M01_L95:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,315B34D7DF8
       call      qword ptr [7FFC0FD4D650]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M01_L96:
       call      qword ptr [7FFC0FD47EA0]
       test      eax,eax
       jne       short M01_L98
       jmp       near ptr M01_L79
M01_L97:
       call      qword ptr [7FFC0FD47EA0]
       test      eax,eax
       je        near ptr M01_L80
M01_L98:
       mov       rcx,rdi
       mov       edx,3
       call      qword ptr [7FFC0FD47EB8]
       mov       rdi,rax
       jmp       near ptr M01_L80
M01_L99:
       mov       r14,315B34D0008
       jmp       near ptr M01_L81
M01_L100:
       call      qword ptr [7FFC0FA8D470]
       int       3
M01_L101:
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Diagnostics.PerformanceStopwatch
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-0C8],rax
       mov       rcx,rax
       mov       rdx,315B34E1A38
       call      qword ptr [7FFC0FCBFC78]
       mov       rax,[rbp-0C8]
       jmp       near ptr M01_L82
M01_L102:
       lea       rcx,[rbp+30]
       call      qword ptr [7FFC0FEA4270]
       test      eax,eax
       je        near ptr M01_L84
       lea       rcx,[rbp+30]
       call      qword ptr [7FFC0FEA4288]
       int       3
M01_L103:
       call      qword ptr [7FFC0FD45860]
       int       3
M01_L104:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L105:
       call      CORINFO_HELP_OVERFLOW
       int       3
       sub       rsp,38
       mov       rcx,[rbp-88]
       call      qword ptr [7FFC0FD30108]; Precode of DotNetTips.Spargine.Extensions.EnumerableExtensions+<RemoveNulls>d__33`1[[System.__Canon, System.Private.CoreLib]].System.IDisposable.Dispose()
       nop
       add       rsp,38
       ret
       sub       rsp,38
       mov       rcx,[rbp-80]
       mov       r15d,[rcx+28]
       cmp       r15d,0FFFFFFFD
       je        short M01_L106
       cmp       r15d,1
       jne       short M01_L107
M01_L106:
       call      qword ptr [7FFC0FCBFB70]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<RemoveNulls>d__33`1[[System.__Canon, System.Private.CoreLib]].<>m__Finally1()
       mov       rcx,[rbp-80]
M01_L107:
       xor       eax,eax
       mov       [rcx+20],rax
       mov       dword ptr [rcx+28],0FFFFFFFE
       add       rsp,38
       ret
       sub       rsp,38
       int       3
; Total bytes of code 3935
```
```assembly
; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.Int32, System.Private.CoreLib]](Int32)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       [rbp+18],edx
       mov       rcx,[rbp+10]
       call      qword ptr [7FFC0FD450F8]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-8],rax
       mov       rcx,[rbp-8]
       lea       rdx,[rbp+18]
       cmp       [rcx],ecx
       call      qword ptr [7FFC0FD450C8]; BenchmarkDotNet.Engines.Consumer.Consume[[System.Int32, System.Private.CoreLib]](Int32 ByRef)
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 60
```

