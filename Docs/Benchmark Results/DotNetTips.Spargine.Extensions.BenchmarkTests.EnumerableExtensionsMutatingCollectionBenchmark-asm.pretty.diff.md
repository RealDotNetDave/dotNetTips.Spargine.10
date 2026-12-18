## DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark-20261218-025402
**Diff for ModifyCollection_FastProcessor_Array method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.ModifyCollection_FastProcessor_Array()
        push      rbp
        sub       rsp,50
        lea       rbp,[rsp+50]
-       xor       eax,eax
-       mov       [rbp-28],rax
        vxorps    xmm4,xmm4,xmm4
-       vmovdqu   ymmword ptr [rbp-20],ymm4
+       vmovdqu   ymmword ptr [rbp-30],ymm4
+       vmovdqa   xmmword ptr [rbp-10],xmm4
        mov       [rbp+10],rcx
        mov       rax,[rbp+10]
        mov       rax,[rax+2E8]
        mov       [rbp-8],rax
-       mov       rax,1FF62800AD0
+       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c
+       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
+       mov       rax,25BF3400BC8
        mov       rax,[rax]
        mov       [rbp-10],rax
        mov       rax,[rbp-8]
        mov       [rbp-18],rax
        mov       rax,[rbp-10]
        mov       [rbp-20],rax
        cmp       qword ptr [rbp-10],0
        jne       short M00_L00
-       mov       rcx,7FFAB5AFE820
-       call      CORINFO_HELP_COUNTPROFILE32
        mov       rcx,offset MT_System.Action<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
        mov       [rbp-28],rax
-       mov       rax,1FF62800AC8
-       mov       rdx,[rax]
+       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c
+       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
+       mov       rax,25BF3400BC0
+       mov       rax,[rax]
+       mov       [rbp-30],rax
+       mov       rdx,[rbp-30]
        mov       rcx,[rbp-28]
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<ModifyCollection_FastProcessor_Array>b__8_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
-       call      qword ptr [7FFAB51E6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       call      qword ptr [7FFAB51F6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c
+       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
        mov       rdx,[rbp-28]
-       mov       rcx,1FF62800AD0
+       mov       rcx,25BF3400BC8
        call      CORINFO_HELP_ASSIGN_REF
        mov       rax,[rbp-28]
        mov       [rbp-20],rax
 M00_L00:
-       mov       rcx,7FFAB5AFE824
-       call      CORINFO_HELP_COUNTPROFILE32
        mov       r8,[rbp-20]
        mov       rdx,[rbp-18]
-       mov       rcx,7FFAB59FAFD8
-       call      qword ptr [7FFAB59C68C8]; DotNetTips.Spargine.Extensions.ArrayExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.__Canon[], System.Action`1<System.__Canon>)
+       mov       rcx,7FFAB5B43E10
+       call      qword ptr [7FFAB5A0FCF0]; DotNetTips.Spargine.Extensions.ArrayExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.__Canon[], System.Action`1<System.__Canon>)
        mov       rcx,[rbp+10]
        mov       r8,[rbp-8]
-       mov       rdx,7FFAB59FB0F0
-       call      qword ptr [7FFAB59C68F8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
+       mov       rdx,7FFAB5B43F28
+       call      qword ptr [7FFAB5A0FD20]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
        nop
        add       rsp,50
        pop       rbp
        ret
-; Total bytes of code 248
+; Total bytes of code 270
+; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
+       mov       rax,[rcx+20]
+       mov       rax,[rax-18]
+       mov       rdx,rax
+       test      dl,1
+       jne       short M01_L00
+       ret
+M01_L00:
+       jmp       qword ptr [7FFAB51F5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
+; Total bytes of code 23
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<ModifyCollection_FastProcessor_Array>b__8_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
        push      rbp
        push      r15
        push      r14
        push      r13
        push      rdi
        push      rsi
        push      rbx
        sub       rsp,70
        lea       rbp,[rsp+0A0]
        xor       eax,eax
        mov       [rbp-68],rax
        vxorps    xmm4,xmm4,xmm4
        vmovdqa   xmmword ptr [rbp-60],xmm4
        mov       [rbp-50],rax
        mov       rbx,rdx
        mov       rcx,[rbx+38]
        test      rcx,rcx
-       je        near ptr M01_L09
-       mov       rsi,23FE16E21D0
+       je        near ptr M02_L09
+       mov       rsi,29C72282358
        cmp       rcx,rsi
-       je        near ptr M01_L08
+       je        near ptr M02_L08
        lea       rdx,[rcx+0C]
        mov       ecx,[rcx+8]
        lea       rdi,[rsi+0C]
        mov       r8,rdi
        mov       [rbp-58],rdx
        mov       [rbp-50],ecx
        mov       [rbp-68],r8
        mov       dword ptr [rbp-60],0A
        lea       rcx,[rbp-58]
        lea       rdx,[rbp-68]
        mov       r8d,4
-       call      qword ptr [7FFAB5544EE8]; System.MemoryExtensions.Equals(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.StringComparison)
+       call      qword ptr [7FFAB5554EE8]; System.MemoryExtensions.Equals(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.StringComparison)
        test      eax,eax
-       jne       near ptr M01_L08
+       jne       near ptr M02_L08
        xor       ecx,ecx
        mov       [rbp-38],rcx
        mov       [rbp-38],rcx
        mov       [rbp-38],rcx
-       mov       rcx,1FF4C801E68
+       mov       rcx,25BDD401E68
        mov       r14,[rcx]
        mov       r15d,0A
        xor       ecx,ecx
        test      byte ptr [r14+40],40
        cmove     r15d,ecx
        mov       [rbp-70],r14
        lea       rcx,[r14+30]
        xor       eax,eax
        mov       r13,rax
        xchg      r13,[rcx]
        test      r13,r13
-       je        near ptr M01_L10
-M01_L00:
+       je        near ptr M02_L10
+M02_L00:
        mov       [rbp-78],r13
        mov       rdx,[r14+48]
        mov       rcx,r13
        cmp       [rcx],ecx
-       call      qword ptr [7FFAB5825CB0]; System.Text.RegularExpressions.RegexRunner.InitializeTimeout(System.TimeSpan)
+       call      qword ptr [7FFAB57AE3B8]; System.Text.RegularExpressions.RegexRunner.InitializeTimeout(System.TimeSpan)
        mov       [rbp-58],rdi
        mov       dword ptr [rbp-50],0A
        xor       r8d,r8d
        mov       [rsp+20],r8d
        lea       r8,[rbp-58]
        mov       rdx,r14
        mov       rcx,r13
        mov       r9d,r15d
-       call      qword ptr [7FFAB5825CC8]; System.Text.RegularExpressions.RegexRunner.InitializeForScan(System.Text.RegularExpressions.Regex, System.ReadOnlySpan`1<Char>, Int32, System.Text.RegularExpressions.RegexRunnerMode)
+       call      qword ptr [7FFAB57AE3D0]; System.Text.RegularExpressions.RegexRunner.InitializeForScan(System.Text.RegularExpressions.Regex, System.ReadOnlySpan`1<Char>, Int32, System.Text.RegularExpressions.RegexRunnerMode)
        mov       rdx,offset MT_System.Text.RegularExpressions.Generated.<RegexGenerator_g>FEB80AEB865F150F0544926597FCC5C24108E1E43797BEF443822401E2DE0F9D6__PhoneNumberFormatRegex_15+RunnerFactory+Runner
        cmp       [r13],rdx
-       jne       short M01_L04
+       jne       short M02_L04
        mov       edx,[r13+4C]
        cmp       edx,0A
-       jae       short M01_L02
+       jae       short M02_L02
        test      edx,edx
-       jne       short M01_L02
+       jne       short M02_L02
        mov       [rbp-58],rdi
        mov       dword ptr [rbp-50],0A
        lea       rdx,[rbp-58]
        mov       rcx,r13
-       call      qword ptr [7FFAB5825D88]; System.Text.RegularExpressions.Generated.<RegexGenerator_g>FEB80AEB865F150F0544926597FCC5C24108E1E43797BEF443822401E2DE0F9D6__PhoneNumberFormatRegex_15+RunnerFactory+Runner.TryMatchAtCurrentPosition(System.ReadOnlySpan`1<Char>)
+       call      qword ptr [7FFAB57AE490]; System.Text.RegularExpressions.Generated.<RegexGenerator_g>FEB80AEB865F150F0544926597FCC5C24108E1E43797BEF443822401E2DE0F9D6__PhoneNumberFormatRegex_15+RunnerFactory+Runner.TryMatchAtCurrentPosition(System.ReadOnlySpan`1<Char>)
        test      eax,eax
-       je        short M01_L03
-M01_L01:
+       je        short M02_L03
+M02_L01:
        mov       rcx,[r13+28]
        mov       rcx,[rcx+50]
        cmp       dword ptr [rcx+8],0
-       jbe       short M01_L05
+       jbe       short M02_L05
        cmp       dword ptr [rcx+10],0
-       jle       short M01_L06
+       jle       short M02_L06
        mov       edi,1
-       jmp       short M01_L07
-M01_L02:
+       jmp       short M02_L07
+M02_L02:
        mov       dword ptr [r13+4C],0A
-       jmp       short M01_L01
-M01_L03:
+       jmp       short M02_L01
+M02_L03:
        mov       dword ptr [r13+4C],0A
-       jmp       short M01_L01
-M01_L04:
+       jmp       short M02_L01
+M02_L04:
        mov       [rbp-58],rdi
        mov       dword ptr [rbp-50],0A
        lea       rdx,[rbp-58]
        mov       rcx,r13
        mov       rax,[r13]
        mov       rax,[rax+40]
        call      qword ptr [rax+20]
-       jmp       short M01_L01
-M01_L05:
+       jmp       short M02_L01
+M02_L05:
        call      CORINFO_HELP_RNGCHKFAIL
        int       3
-M01_L06:
+M02_L06:
        vxorps    xmm0,xmm0,xmm0
        vmovups   [rbp-48],xmm0
        mov       dword ptr [rsp+20],0FFFFFFFF
        lea       rcx,[rbp-48]
        xor       edx,edx
        mov       r8d,0FFFFFFFF
        mov       r9d,0FFFFFFFF
-       call      qword ptr [7FFAB5825F08]; System.ValueTuple`4[[System.Boolean, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]]..ctor(Boolean, Int32, Int32, Int32)
+       call      qword ptr [7FFAB57AE610]; System.ValueTuple`4[[System.Boolean, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]]..ctor(Boolean, Int32, Int32, Int32)
        movzx     edi,byte ptr [rbp-3C]
-M01_L07:
+M02_L07:
        lea       rcx,[r14+30]
        mov       rdx,r13
        call      CORINFO_HELP_ASSIGN_REF
        test      edi,edi
-       je        near ptr M01_L11
+       je        near ptr M02_L11
        mov       [rbx+38],rsi
-M01_L08:
+M02_L08:
        add       rsp,70
        pop       rbx
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        pop       rbp
        ret
-M01_L09:
-       call      qword ptr [7FFAB540DF38]
+M02_L09:
+       call      qword ptr [7FFAB541DF38]
        mov       ecx,1B1
-       mov       rdx,7FFAB5612C60
-       call      qword ptr [7FFAB5407798]
+       mov       rdx,7FFAB5622C60
+       call      qword ptr [7FFAB5417798]
        mov       rbx,rax
        mov       ecx,1AD3
-       mov       rdx,7FFAB54C4F28
-       call      qword ptr [7FFAB5407798]
+       mov       rdx,7FFAB54D4F28
+       call      qword ptr [7FFAB5417798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFAB51E7840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFAB51F7840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
-       mov       rdx,7FFAB5612C60
-       call      qword ptr [7FFAB5407798]
+       mov       rdx,7FFAB5622C60
+       call      qword ptr [7FFAB5417798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFAB51E7840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFAB51F7840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
-       call      qword ptr [7FFAB5A76B08]
+       call      qword ptr [7FFAB58DF7C8]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFAB59CF978]
+       call      qword ptr [7FFAB58DF7E0]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
-M01_L10:
+M02_L10:
        mov       rcx,[r14+10]
        mov       rax,[rcx]
        mov       rax,[rax+40]
        call      qword ptr [rax+20]
        mov       r13,rax
-       jmp       near ptr M01_L00
-M01_L11:
-       call      qword ptr [7FFAB58259E0]
+       jmp       near ptr M02_L00
+M02_L11:
+       call      qword ptr [7FFAB57AE0E8]
        mov       rbx,rax
        test      rbx,rbx
-       jne       short M01_L12
-       call      qword ptr [7FFAB5B45E60]
+       jne       short M02_L12
+       call      qword ptr [7FFAB58DFA98]
        mov       rbx,rax
-M01_L12:
+M02_L12:
        mov       rcx,offset MT_System.ArgumentException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
        mov       ecx,1347
-       mov       rdx,7FFAB54C4458
-       call      qword ptr [7FFAB5407798]
+       mov       rdx,7FFAB54D4458
+       call      qword ptr [7FFAB5417798]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFAB5547F60]
+       call      qword ptr [7FFAB5557F60]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
        sub       rsp,28
        mov       rax,[rbp-70]
        lea       rcx,[rax+30]
        mov       rdx,[rbp-78]
        call      CORINFO_HELP_ASSIGN_REF
        nop
        add       rsp,28
        ret
 ; Total bytes of code 773
 ; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
        push      rsi
        push      rbx
        sub       rsp,28
        mov       rbx,rcx
        mov       rsi,r8
        test      rdx,rdx
-       je        short M02_L00
+       je        short M03_L00
        lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
        mov       [rbx+18],rsi
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
-M02_L00:
-       call      qword ptr [7FFAB59CEB20]
+M03_L00:
+       call      qword ptr [7FFAB58DFB70]
        int       3
 ; Total bytes of code 44
 ; DotNetTips.Spargine.Extensions.ArrayExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.__Canon[], System.Action`1<System.__Canon>)
-; 			array = array.ArgumentNotNull();
-; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
-; 			action = action.ArgumentNotNull();
-; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
-; 			ref var arrayStart = ref MemoryMarshal.GetArrayDataReference(array);
-; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
-; 			var arrayLength = array.Length;
-; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
-; 			for (var index = 0; index < arrayLength; index++)
-; 			     ^^^^^^^^^^^^^
-; 				action(Unsafe.Add(ref arrayStart, index));
-; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
        push      rbp
        sub       rsp,0C0
        lea       rbp,[rsp+0C0]
        vxorps    xmm4,xmm4,xmm4
        vmovdqu   ymmword ptr [rbp-80],ymm4
        vmovdqu   ymmword ptr [rbp-60],ymm4
        mov       [rbp-40],rcx
        mov       [rbp+10],rcx
        mov       [rbp+18],rdx
        mov       [rbp+20],r8
        mov       dword ptr [rbp-78],3E8
+; 			array = array.ArgumentNotNull();
+; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       rax,[rax+10]
        mov       [rbp-88],rax
        cmp       qword ptr [rbp-88],0
-       je        short M03_L00
+       je        short M04_L00
        mov       rax,[rbp-88]
        mov       [rbp-58],rax
-       jmp       short M03_L01
-M03_L00:
+       jmp       short M04_L01
+M04_L00:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59E8440
-       call      qword ptr [7FFAB5407B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5B33F30
+       call      qword ptr [7FFAB5417B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-58],rax
-M03_L01:
-       mov       rax,23FE16D6FB8
+M04_L01:
+       mov       rax,29C72276FB8
        mov       [rsp+20],rax
        mov       rcx,[rbp-58]
        mov       rdx,[rbp+18]
        xor       r8d,r8d
-       mov       r9,23FE16D0008
-       call      qword ptr [7FFAB540DF08]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
+       mov       r9,29C72270008
+       call      qword ptr [7FFAB541DF08]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
        mov       [rbp+18],rax
+; 			action = action.ArgumentNotNull();
+; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       rax,[rax+18]
        mov       [rbp-90],rax
        cmp       qword ptr [rbp-90],0
-       je        short M03_L02
+       je        short M04_L02
        mov       rax,[rbp-90]
        mov       [rbp-60],rax
-       jmp       short M03_L03
-M03_L02:
+       jmp       short M04_L03
+M04_L02:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59E8570
-       call      qword ptr [7FFAB5407B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5B34060
+       call      qword ptr [7FFAB5417B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-60],rax
-M03_L03:
-       mov       rax,23FE16E21A8
+M04_L03:
+       mov       rax,29C72282330
        mov       [rsp+20],rax
        mov       rcx,[rbp-60]
        mov       rdx,[rbp+20]
        xor       r8d,r8d
-       mov       r9,23FE16D0008
-       call      qword ptr [7FFAB540DF08]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
+       mov       r9,29C72270008
+       call      qword ptr [7FFAB541DF08]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
        mov       [rbp+20],rax
+; 			ref var arrayStart = ref MemoryMarshal.GetArrayDataReference(array);
+; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       rax,[rax+20]
        mov       [rbp-98],rax
        cmp       qword ptr [rbp-98],0
-       je        short M03_L04
+       je        short M04_L04
        mov       rax,[rbp-98]
        mov       [rbp-68],rax
-       jmp       short M03_L05
-M03_L04:
+       jmp       short M04_L05
+M04_L04:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59E8628
-       call      qword ptr [7FFAB5407B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5B340A0
+       call      qword ptr [7FFAB5417B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-68],rax
-M03_L05:
+M04_L05:
        mov       rcx,[rbp-68]
        mov       rdx,[rbp+18]
-       call      qword ptr [7FFAB59C6A30]; System.Runtime.InteropServices.MemoryMarshal.GetArrayDataReference[[System.__Canon, System.Private.CoreLib]](System.__Canon[])
+       call      qword ptr [7FFAB58D4CF0]; System.Runtime.InteropServices.MemoryMarshal.GetArrayDataReference[[System.__Canon, System.Private.CoreLib]](System.__Canon[])
        mov       [rbp-48],rax
+; 			var arrayLength = array.Length;
+; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
        mov       rax,[rbp+18]
        mov       eax,[rax+8]
        mov       [rbp-4C],eax
+; 			for (var index = 0; index < arrayLength; index++)
+; 			     ^^^^^^^^^^^^^
        xor       eax,eax
        mov       [rbp-50],eax
-       jmp       short M03_L07
-M03_L06:
-       mov       rcx,7FFAB59FBA78
+       jmp       short M04_L07
+M04_L06:
+       mov       rcx,7FFAB5B44708
        call      CORINFO_HELP_COUNTPROFILE32
+; 				action(Unsafe.Add(ref arrayStart, index));
+; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
        mov       rax,[rbp+20]
        mov       [rbp-70],rax
        mov       rcx,[rbp-70]
-       mov       rdx,7FFAB59FBA80
+       mov       rdx,7FFAB5B44710
        call      CORINFO_HELP_DELEGATEPROFILE32
        mov       rax,[rbp-70]
        mov       [rbp-80],rax
        mov       rax,[rbp-80]
        mov       rcx,[rbp-48]
        movsxd    rdx,dword ptr [rbp-50]
        mov       rdx,[rcx+rdx*8]
        mov       rcx,[rax+8]
        mov       rax,[rbp-80]
        call      qword ptr [rax+18]
        mov       eax,[rbp-50]
        add       eax,1
-       jo        short M03_L09
+       jo        short M04_L09
        mov       [rbp-50],eax
-M03_L07:
+M04_L07:
        mov       eax,[rbp-78]
        dec       eax
        mov       [rbp-78],eax
        cmp       dword ptr [rbp-78],0
-       jg        short M03_L08
+       jg        short M04_L08
        lea       rcx,[rbp-78]
        mov       edx,4B
        call      CORINFO_HELP_PATCHPOINT
-M03_L08:
+M04_L08:
        mov       eax,[rbp-50]
        cmp       eax,[rbp-4C]
-       jl        short M03_L06
-       mov       rcx,7FFAB59FBB88
+       jl        short M04_L06
+       mov       rcx,7FFAB5B44818
        call      CORINFO_HELP_COUNTPROFILE32
        nop
        add       rsp,0C0
        pop       rbp
        ret
-M03_L09:
+M04_L09:
        call      CORINFO_HELP_OVERFLOW
        int       3
 ; Total bytes of code 533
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
-       je        short M04_L00
+       je        short M05_L00
        mov       rax,[rbp-20]
        mov       [rbp-10],rax
-       jmp       short M04_L01
-M04_L00:
+       jmp       short M05_L01
+M05_L00:
        mov       rcx,[rbp+18]
-       mov       rdx,7FFAB59E88E0
-       call      qword ptr [7FFAB5407B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5B34390
+       call      qword ptr [7FFAB5417B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-10],rax
-M04_L01:
+M05_L01:
        mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB59C6B50]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
+       call      qword ptr [7FFAB5A0FF48]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
        mov       [rbp-18],rax
        mov       rcx,[rbp-18]
        lea       r8,[rbp+20]
        mov       rdx,[rbp-10]
        cmp       [rcx],ecx
-       call      qword ptr [7FFAB59C6B08]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
+       call      qword ptr [7FFAB5A0FF00]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
        nop
        add       rsp,40
        pop       rbp
        ret
 ; Total bytes of code 130
```
**Diff for TransformCollection_FastProcessor_Array method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.TransformCollection_FastProcessor_Array()
        push      rbp
        sub       rsp,50
        lea       rbp,[rsp+50]
        vxorps    xmm4,xmm4,xmm4
        vmovdqu   ymmword ptr [rbp-30],ymm4
        vmovdqa   xmmword ptr [rbp-10],xmm4
        mov       [rbp+10],rcx
        mov       rax,[rbp+10]
        mov       rax,[rax+2E8]
        mov       [rbp-18],rax
-       mov       rax,1FB75802AE0
+       mov       rax,20821400BE0
        mov       rax,[rax]
        mov       [rbp-10],rax
        mov       rax,[rbp-18]
        mov       [rbp-20],rax
        mov       rax,[rbp-10]
        mov       [rbp-28],rax
        cmp       qword ptr [rbp-10],0
        jne       short M00_L00
-       mov       rcx,7FFAB5AF16C8
+       mov       rcx,7FFAB5BF2398
        call      CORINFO_HELP_COUNTPROFILE32
        mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
        mov       [rbp-30],rax
-       mov       rax,1FB75802AC0
+       mov       rax,20821400BC0
        mov       rdx,[rax]
        mov       rcx,[rbp-30]
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<TransformCollection_FastProcessor_Array>b__14_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
-       call      qword ptr [7FFAB51E6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       call      qword ptr [7FFAB5206BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
        mov       rdx,[rbp-30]
-       mov       rcx,1FB75802AE0
+       mov       rcx,20821400BE0
        call      CORINFO_HELP_ASSIGN_REF
        mov       rax,[rbp-30]
        mov       [rbp-28],rax
 M00_L00:
-       mov       rcx,7FFAB5AF16CC
+       mov       rcx,7FFAB5BF239C
        call      CORINFO_HELP_COUNTPROFILE32
        mov       r8,[rbp-28]
        mov       rdx,[rbp-20]
-       mov       rcx,7FFAB59A77B0
-       call      qword ptr [7FFAB58BF048]; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
+       mov       rcx,7FFAB5ABDA08
+       call      qword ptr [7FFAB5A1F7C8]; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
        mov       [rbp-8],rax
        mov       rcx,[rbp+10]
        mov       r8,[rbp-8]
-       mov       rdx,7FFAB59A78C8
-       call      qword ptr [7FFAB58BF078]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
+       mov       rdx,7FFAB5ABDB20
+       call      qword ptr [7FFAB5A1F7F8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
        nop
        add       rsp,50
        pop       rbp
        ret
 ; Total bytes of code 251
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<TransformCollection_FastProcessor_Array>b__14_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
        push      rbp
        push      r15
        push      r14
        push      r13
        push      rdi
        push      rsi
        push      rbx
        sub       rsp,70
        lea       rbp,[rsp+0A0]
        xor       eax,eax
        mov       [rbp-68],rax
        vxorps    xmm4,xmm4,xmm4
        vmovdqa   xmmword ptr [rbp-60],xmm4
        mov       [rbp-50],rax
        mov       rbx,rdx
        mov       rcx,[rbx+38]
        test      rcx,rcx
        je        near ptr M01_L09
-       mov       rsi,23C0A9421D0
+       mov       rsi,248A0292358
        cmp       rcx,rsi
        je        near ptr M01_L08
        lea       rdx,[rcx+0C]
        mov       ecx,[rcx+8]
        lea       rdi,[rsi+0C]
        mov       r8,rdi
        mov       [rbp-58],rdx
        mov       [rbp-50],ecx
        mov       [rbp-68],r8
        mov       dword ptr [rbp-60],0A
        lea       rcx,[rbp-58]
        lea       rdx,[rbp-68]
        mov       r8d,4
-       call      qword ptr [7FFAB5544EE8]; System.MemoryExtensions.Equals(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.StringComparison)
+       call      qword ptr [7FFAB5564EE8]; System.MemoryExtensions.Equals(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.StringComparison)
        test      eax,eax
        jne       near ptr M01_L08
        xor       ecx,ecx
        mov       [rbp-38],rcx
        mov       [rbp-38],rcx
        mov       [rbp-38],rcx
-       mov       rcx,1FB75801E70
+       mov       rcx,2080B401E70
        mov       r14,[rcx]
        mov       r15d,0A
        xor       ecx,ecx
        test      byte ptr [r14+40],40
        cmove     r15d,ecx
        mov       [rbp-70],r14
        lea       rcx,[r14+30]
        xor       eax,eax
        mov       r13,rax
        xchg      r13,[rcx]
        test      r13,r13
        je        near ptr M01_L10
 M01_L00:
        mov       [rbp-78],r13
        mov       rdx,[r14+48]
        mov       rcx,r13
        cmp       [rcx],ecx
-       call      qword ptr [7FFAB579E7A8]; System.Text.RegularExpressions.RegexRunner.InitializeTimeout(System.TimeSpan)
+       call      qword ptr [7FFAB57BE7A8]; System.Text.RegularExpressions.RegexRunner.InitializeTimeout(System.TimeSpan)
        mov       [rbp-58],rdi
        mov       dword ptr [rbp-50],0A
        xor       r8d,r8d
        mov       [rsp+20],r8d
        lea       r8,[rbp-58]
        mov       rdx,r14
        mov       rcx,r13
        mov       r9d,r15d
-       call      qword ptr [7FFAB579E7C0]; System.Text.RegularExpressions.RegexRunner.InitializeForScan(System.Text.RegularExpressions.Regex, System.ReadOnlySpan`1<Char>, Int32, System.Text.RegularExpressions.RegexRunnerMode)
+       call      qword ptr [7FFAB57BE7C0]; System.Text.RegularExpressions.RegexRunner.InitializeForScan(System.Text.RegularExpressions.Regex, System.ReadOnlySpan`1<Char>, Int32, System.Text.RegularExpressions.RegexRunnerMode)
        mov       rdx,offset MT_System.Text.RegularExpressions.Generated.<RegexGenerator_g>FEB80AEB865F150F0544926597FCC5C24108E1E43797BEF443822401E2DE0F9D6__PhoneNumberFormatRegex_15+RunnerFactory+Runner
        cmp       [r13],rdx
        jne       short M01_L04
        mov       edx,[r13+4C]
        cmp       edx,0A
        jae       short M01_L02
        test      edx,edx
        jne       short M01_L02
        mov       [rbp-58],rdi
        mov       dword ptr [rbp-50],0A
        lea       rdx,[rbp-58]
        mov       rcx,r13
-       call      qword ptr [7FFAB579E880]; System.Text.RegularExpressions.Generated.<RegexGenerator_g>FEB80AEB865F150F0544926597FCC5C24108E1E43797BEF443822401E2DE0F9D6__PhoneNumberFormatRegex_15+RunnerFactory+Runner.TryMatchAtCurrentPosition(System.ReadOnlySpan`1<Char>)
+       call      qword ptr [7FFAB57BE880]; System.Text.RegularExpressions.Generated.<RegexGenerator_g>FEB80AEB865F150F0544926597FCC5C24108E1E43797BEF443822401E2DE0F9D6__PhoneNumberFormatRegex_15+RunnerFactory+Runner.TryMatchAtCurrentPosition(System.ReadOnlySpan`1<Char>)
        test      eax,eax
        je        short M01_L03
 M01_L01:
        call      CORINFO_HELP_RNGCHKFAIL
        int       3
 M01_L06:
        vxorps    xmm0,xmm0,xmm0
        vmovups   [rbp-48],xmm0
        mov       dword ptr [rsp+20],0FFFFFFFF
        lea       rcx,[rbp-48]
        xor       edx,edx
        mov       r8d,0FFFFFFFF
        mov       r9d,0FFFFFFFF
-       call      qword ptr [7FFAB579EA00]; System.ValueTuple`4[[System.Boolean, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]]..ctor(Boolean, Int32, Int32, Int32)
+       call      qword ptr [7FFAB57BEA00]; System.ValueTuple`4[[System.Boolean, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]]..ctor(Boolean, Int32, Int32, Int32)
        movzx     edi,byte ptr [rbp-3C]
 M01_L07:
        lea       rcx,[r14+30]
        mov       rax,rbx
        add       rsp,70
        pop       rbx
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        pop       rbp
        ret
 M01_L09:
-       call      qword ptr [7FFAB540DF38]
+       call      qword ptr [7FFAB542DF38]
        mov       ecx,1B1
-       mov       rdx,7FFAB5612C60
-       call      qword ptr [7FFAB5407798]
+       mov       rdx,7FFAB5632C60
+       call      qword ptr [7FFAB5427798]
        mov       rbx,rax
        mov       ecx,1AD3
-       mov       rdx,7FFAB54C4F28
-       call      qword ptr [7FFAB5407798]
+       mov       rdx,7FFAB54E4F28
+       call      qword ptr [7FFAB5427798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFAB51E7840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFAB5207840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
-       mov       rdx,7FFAB5612C60
-       call      qword ptr [7FFAB5407798]
+       mov       rdx,7FFAB5632C60
+       call      qword ptr [7FFAB5427798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFAB51E7840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFAB5207840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
-       call      qword ptr [7FFAB5A76EC8]
+       call      qword ptr [7FFAB58EF690]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFAB59CE0D0]
+       call      qword ptr [7FFAB58EF6A8]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
        mov       rcx,[r14+10]
        mov       rax,[rcx]
        mov       rax,[rax+40]
        call      qword ptr [rax+20]
        mov       r13,rax
        jmp       near ptr M01_L00
 M01_L11:
-       call      qword ptr [7FFAB579E4D8]
+       call      qword ptr [7FFAB57BE4D8]
        mov       rbx,rax
        test      rbx,rbx
        jne       short M01_L12
-       call      qword ptr [7FFAB5BC4CD8]
+       call      qword ptr [7FFAB58EF960]
        mov       rbx,rax
 M01_L12:
        mov       rcx,offset MT_System.ArgumentException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
        mov       ecx,1347
-       mov       rdx,7FFAB54C4458
-       call      qword ptr [7FFAB5407798]
+       mov       rdx,7FFAB54E4458
+       call      qword ptr [7FFAB5427798]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFAB5547F60]
+       call      qword ptr [7FFAB5567F60]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
        sub       rsp,28
        mov       rax,[rbp-70]
        lea       rcx,[rax+30]
        mov       rdx,[rbp-78]
        call      CORINFO_HELP_ASSIGN_REF
        nop
        add       rsp,28
        ret
 ; Total bytes of code 776
 ; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
        push      rsi
        push      rbx
        sub       rsp,28
        mov       rbx,rcx
        mov       rsi,r8
        test      rdx,rdx
        je        short M02_L00
        lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
        mov       [rbx+18],rsi
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M02_L00:
-       call      qword ptr [7FFAB59CEE20]
+       call      qword ptr [7FFAB58EFA80]
        int       3
 ; Total bytes of code 44
 ; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
 ; 			collection = collection.ArgumentNotNull();
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 			action = action.ArgumentNotNull();
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 			var span = collection is List<T> list
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 				? CollectionsMarshal.AsSpan(list)
 ; 				                                 
 ; 				: collection.ToArray();
 ; 				                       
 ; 			var itemCount = span.Length;
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 			var resultArray = new T[itemCount];
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 			for (var index = 0; index < itemCount; index++)
 ; 			     ^^^^^^^^^^^^^
 ; 				resultArray[index] = action(span[index]);
 ; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 			return Array.AsReadOnly(resultArray);
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
        push      rbp
        sub       rsp,170
        lea       rbp,[rsp+170]
        xor       eax,eax
        mov       [rbp-0E8],rax
        vxorps    xmm4,xmm4,xmm4
        vmovdqu   ymmword ptr [rbp-0E0],ymm4
        vmovdqu   ymmword ptr [rbp-0C0],ymm4
        vmovdqu   ymmword ptr [rbp-0A0],ymm4
        vmovdqu   ymmword ptr [rbp-80],ymm4
        vmovdqu   ymmword ptr [rbp-60],ymm4
        mov       [rbp-40],rcx
        mov       [rbp+10],rcx
        mov       [rbp+18],rdx
        mov       [rbp+20],r8
        mov       dword ptr [rbp-0D0],3E8
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       rax,[rax+10]
        mov       [rbp-0F0],rax
        cmp       qword ptr [rbp-0F0],0
        je        short M03_L00
        mov       rax,[rbp-0F0]
        mov       [rbp-78],rax
        jmp       short M03_L01
 M03_L00:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5999098
-       call      qword ptr [7FFAB5407B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5AAC728
+       call      qword ptr [7FFAB5427B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-78],rax
 M03_L01:
-       mov       rax,23C0A93FE48
+       mov       rax,248A028FE48
        mov       [rsp+20],rax
        mov       rcx,[rbp-78]
        mov       rdx,[rbp+18]
        xor       r8d,r8d
-       mov       r9,23C0A930008
-       call      qword ptr [7FFAB540DF08]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
+       mov       r9,248A0280008
+       call      qword ptr [7FFAB542DF08]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
        mov       [rbp+18],rax
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       rax,[rax+18]
        mov       [rbp-0F8],rax
        cmp       qword ptr [rbp-0F8],0
        je        short M03_L02
        mov       rax,[rbp-0F8]
        mov       [rbp-80],rax
        jmp       short M03_L03
 M03_L02:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59991D0
-       call      qword ptr [7FFAB5407B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5AAC860
+       call      qword ptr [7FFAB5427B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-80],rax
 M03_L03:
-       mov       rax,23C0A9421A8
+       mov       rax,248A0292330
        mov       [rsp+20],rax
        mov       rcx,[rbp-80]
        mov       rdx,[rbp+20]
        xor       r8d,r8d
-       mov       r9,23C0A930008
-       call      qword ptr [7FFAB540DF08]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
+       mov       r9,248A0280008
+       call      qword ptr [7FFAB542DF08]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
        mov       [rbp+20],rax
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       rax,[rax+20]
        mov       [rbp-100],rax
        cmp       qword ptr [rbp-100],0
        je        short M03_L04
        mov       rax,[rbp-100]
        mov       [rbp-88],rax
        jmp       short M03_L05
 M03_L04:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59991F8
-       call      qword ptr [7FFAB5407B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5AAC888
+       call      qword ptr [7FFAB5427B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-88],rax
 M03_L05:
        mov       rcx,[rbp-88]
        mov       rcx,[rbp-88]
        mov       rdx,[rbp+18]
        call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
        mov       [rbp-58],rax
        cmp       qword ptr [rbp-58],0
        jne       near ptr M03_L10
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       [rbp-108],rax
        mov       rax,[rbp-108]
        cmp       qword ptr [rax+8],40
        jle       short M03_L06
        mov       rax,[rbp-108]
        mov       rax,[rax+40]
        mov       [rbp-110],rax
        cmp       qword ptr [rbp-110],0
        je        short M03_L06
        mov       rax,[rbp-110]
        mov       [rbp-0B8],rax
        jmp       short M03_L07
 M03_L06:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5999658
-       call      qword ptr [7FFAB5407B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5AACD70
+       call      qword ptr [7FFAB5427B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-0B8],rax
 M03_L07:
        mov       rax,[rbp+10]
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       [rbp-118],rax
        mov       rax,[rbp-118]
        cmp       qword ptr [rax+8],48
        jle       short M03_L08
        mov       rax,[rbp-118]
        mov       rax,[rax+48]
        mov       [rbp-120],rax
        cmp       qword ptr [rbp-120],0
        je        short M03_L08
        mov       rax,[rbp-120]
        mov       [rbp-0C0],rax
        jmp       short M03_L09
 M03_L08:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5999678
-       call      qword ptr [7FFAB5407B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5AACD90
+       call      qword ptr [7FFAB5427B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-0C0],rax
 M03_L09:
        mov       rcx,[rbp-0B8]
        mov       rdx,[rbp+18]
-       call      qword ptr [7FFAB554C7B0]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
+       call      qword ptr [7FFAB556C7B0]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
        mov       [rbp-0D8],rax
        mov       r8,[rbp-0D8]
        lea       rcx,[rbp-0A0]
        mov       rdx,[rbp-0C0]
-       call      qword ptr [7FFAB554DC38]; System.Span`1[[System.__Canon, System.Private.CoreLib]].op_Implicit(System.__Canon[])
+       call      qword ptr [7FFAB556DC38]; System.Span`1[[System.__Canon, System.Private.CoreLib]].op_Implicit(System.__Canon[])
        jmp       short M03_L13
 M03_L10:
-       mov       rcx,7FFAB59A9540
+       mov       rcx,7FFAB5ABF7A8
        call      CORINFO_HELP_COUNTPROFILE32
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       rax,[rax+28]
        mov       [rbp-128],rax
        cmp       qword ptr [rbp-128],0
        je        short M03_L11
        mov       rax,[rbp-128]
        mov       [rbp-90],rax
        jmp       short M03_L12
 M03_L11:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59994D0
-       call      qword ptr [7FFAB5407B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5AACBE8
+       call      qword ptr [7FFAB5427B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-90],rax
 M03_L12:
        lea       rcx,[rbp-0A0]
        mov       rdx,[rbp-90]
        mov       r8,[rbp-58]
-       call      qword ptr [7FFAB579C600]; System.Runtime.InteropServices.CollectionsMarshal.AsSpan[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.List`1<System.__Canon>)
+       call      qword ptr [7FFAB57BC600]; System.Runtime.InteropServices.CollectionsMarshal.AsSpan[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.List`1<System.__Canon>)
 M03_L13:
        vmovdqu   xmm0,xmmword ptr [rbp-0A0]
        vmovdqu   xmmword ptr [rbp-50],xmm0
        vmovdqu   xmm0,xmmword ptr [rbp-0A0]
        vmovdqu   xmmword ptr [rbp-50],xmm0
        mov       eax,[rbp-48]
        mov       [rbp-5C],eax
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       [rbp-130],rax
        mov       rax,[rbp-130]
        cmp       qword ptr [rax+8],30
        jle       short M03_L14
        mov       rax,[rbp-130]
        mov       rax,[rax+30]
        mov       [rbp-138],rax
        cmp       qword ptr [rbp-138],0
        je        short M03_L14
        mov       rax,[rbp-138]
        mov       [rbp-0A8],rax
        jmp       short M03_L15
 M03_L14:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59995E8
-       call      qword ptr [7FFAB5407B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5AACD00
+       call      qword ptr [7FFAB5427B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-0A8],rax
 M03_L15:
        movsxd    rdx,dword ptr [rbp-5C]
        movsxd    rdx,dword ptr [rbp-5C]
        mov       rcx,[rbp-0A8]
        call      CORINFO_HELP_NEWARR_1_PTR
        mov       [rbp-68],rax
        xor       eax,eax
        mov       [rbp-6C],eax
        jmp       near ptr M03_L17
 M03_L16:
-       mov       rcx,7FFAB59A9544
+       mov       rcx,7FFAB5ABF7AC
        call      CORINFO_HELP_COUNTPROFILE32
        mov       rax,[rbp+20]
        mov       [rbp-0C8],rax
        mov       rcx,[rbp-0C8]
-       mov       rdx,7FFAB59A9548
+       mov       rdx,7FFAB5ABF7B0
        call      CORINFO_HELP_DELEGATEPROFILE32
        mov       rax,[rbp-0C8]
        mov       [rbp-0E0],rax
        mov       rax,[rbp-0E0]
        mov       ecx,[rbp-48]
        cmp       [rbp-6C],ecx
        jae       near ptr M03_L21
        mov       rcx,[rbp-50]
        mov       edx,[rbp-6C]
        mov       rdx,[rcx+rdx*8]
        mov       rcx,[rax+8]
        mov       rax,[rbp-0E0]
        call      qword ptr [rax+18]
        mov       [rbp-0E8],rax
        mov       r8,[rbp-0E8]
        movsxd    rdx,dword ptr [rbp-6C]
        mov       rcx,[rbp-68]
        call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
        mov       eax,[rbp-6C]
        add       eax,1
        jo        near ptr M03_L22
        mov       [rbp-6C],eax
        mov       eax,[rbp-0D0]
        dec       eax
        mov       [rbp-0D0],eax
        cmp       dword ptr [rbp-0D0],0
        jg        short M03_L18
        lea       rcx,[rbp-0D0]
        mov       edx,7A
        call      CORINFO_HELP_PATCHPOINT
 M03_L18:
        mov       eax,[rbp-6C]
        cmp       eax,[rbp-5C]
        jl        near ptr M03_L16
-       mov       rcx,7FFAB59A9650
+       mov       rcx,7FFAB5ABF8B8
        call      CORINFO_HELP_COUNTPROFILE32
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       [rbp-140],rax
        mov       rax,[rbp-140]
        cmp       qword ptr [rax+8],38
        jle       short M03_L19
        mov       rax,[rbp-140]
        mov       rax,[rax+38]
        mov       [rbp-148],rax
        cmp       qword ptr [rbp-148],0
        je        short M03_L19
        mov       rax,[rbp-148]
        mov       [rbp-0B0],rax
        jmp       short M03_L20
 M03_L19:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5999620
-       call      qword ptr [7FFAB5407B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5AACD38
+       call      qword ptr [7FFAB5427B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-0B0],rax
 M03_L20:
        mov       rcx,[rbp-0B0]
        mov       rdx,[rbp-68]
-       call      qword ptr [7FFAB571D980]; System.Array.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.__Canon[])
+       call      qword ptr [7FFAB573D980]; System.Array.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.__Canon[])
        nop
        add       rsp,170
        pop       rbp
        ret
        call      CORINFO_HELP_OVERFLOW
        int       3
 ; Total bytes of code 1283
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
        je        short M04_L00
        mov       rax,[rbp-20]
        mov       [rbp-10],rax
        jmp       short M04_L01
 M04_L00:
        mov       rcx,[rbp+18]
-       mov       rdx,7FFAB59998C8
-       call      qword ptr [7FFAB5407B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5AACFF0
+       call      qword ptr [7FFAB5427B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-10],rax
 M04_L01:
        mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB58BF288]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
+       call      qword ptr [7FFAB5A1FA20]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
        mov       [rbp-18],rax
        mov       rcx,[rbp-18]
        lea       r8,[rbp+20]
        mov       rdx,[rbp-10]
        cmp       [rcx],ecx
-       call      qword ptr [7FFAB58BF240]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
+       call      qword ptr [7FFAB5A1F9D8]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
        nop
        add       rsp,40
        pop       rbp
        ret
 ; Total bytes of code 130
```
**Diff for TransformCollection_FastProcessor_Enumerable method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.TransformCollection_FastProcessor_Enumerable()
        push      rbp
        sub       rsp,50
        lea       rbp,[rsp+50]
        vxorps    xmm4,xmm4,xmm4
        vmovdqu   ymmword ptr [rbp-30],ymm4
        vmovdqa   xmmword ptr [rbp-10],xmm4
        mov       [rbp+10],rcx
        mov       rax,[rbp+10]
        mov       rax,[rax+2F0]
        mov       [rbp-18],rax
-       mov       rax,154E8802AE8
+       mov       rax,20D83402C08
        mov       rax,[rax]
        mov       [rbp-10],rax
        mov       rax,[rbp-18]
        mov       [rbp-20],rax
        mov       rax,[rbp-10]
        mov       [rbp-28],rax
        cmp       qword ptr [rbp-10],0
        jne       short M00_L00
-       mov       rcx,7FFAB5AFDEC0
+       mov       rcx,7FFAB5BDEC08
        call      CORINFO_HELP_COUNTPROFILE32
        mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
        mov       [rbp-30],rax
-       mov       rax,154E8802AC0
+       mov       rax,20D83402BE0
        mov       rdx,[rax]
        mov       rcx,[rbp-30]
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<TransformCollection_FastProcessor_Enumerable>b__15_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
-       call      qword ptr [7FFAB51E6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       call      qword ptr [7FFAB51F6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
        mov       rdx,[rbp-30]
-       mov       rcx,154E8802AE8
+       mov       rcx,20D83402C08
        call      CORINFO_HELP_ASSIGN_REF
        mov       rax,[rbp-30]
        mov       [rbp-28],rax
 M00_L00:
-       mov       rcx,7FFAB5AFDEC4
+       mov       rcx,7FFAB5BDEC0C
        call      CORINFO_HELP_COUNTPROFILE32
        mov       r8,[rbp-28]
        mov       rdx,[rbp-20]
-       mov       rcx,7FFAB59E7E50
-       call      qword ptr [7FFAB59B64C0]; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
+       mov       rcx,7FFAB5B34F28
+       call      qword ptr [7FFAB5A1FFC0]; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
        mov       [rbp-8],rax
        mov       rcx,[rbp+10]
        mov       r8,[rbp-8]
-       mov       rdx,7FFAB59E7F68
-       call      qword ptr [7FFAB59B64F0]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
+       mov       rdx,7FFAB5B35040
+       call      qword ptr [7FFAB5B44000]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
        nop
        add       rsp,50
        pop       rbp
        ret
 ; Total bytes of code 251
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<TransformCollection_FastProcessor_Enumerable>b__15_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
        push      rbp
        push      r15
        push      r14
        push      r13
        push      rdi
        push      rsi
        push      rbx
        sub       rsp,70
        lea       rbp,[rsp+0A0]
        xor       eax,eax
        mov       [rbp-68],rax
        vxorps    xmm4,xmm4,xmm4
        vmovdqa   xmmword ptr [rbp-60],xmm4
        mov       [rbp-50],rax
        mov       rbx,rdx
        mov       rcx,[rbx+38]
        test      rcx,rcx
        je        near ptr M01_L09
-       mov       rsi,1957D9721D0
+       mov       rsi,24E18332358
        cmp       rcx,rsi
        je        near ptr M01_L08
        lea       rdx,[rcx+0C]
        mov       ecx,[rcx+8]
        lea       rdi,[rsi+0C]
        mov       r8,rdi
        mov       [rbp-58],rdx
        mov       [rbp-50],ecx
        mov       [rbp-68],r8
        mov       dword ptr [rbp-60],0A
        lea       rcx,[rbp-58]
        lea       rdx,[rbp-68]
        mov       r8d,4
-       call      qword ptr [7FFAB5544EE8]; System.MemoryExtensions.Equals(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.StringComparison)
+       call      qword ptr [7FFAB5554EE8]; System.MemoryExtensions.Equals(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.StringComparison)
        test      eax,eax
        jne       near ptr M01_L08
        xor       ecx,ecx
        mov       [rbp-38],rcx
        mov       [rbp-38],rcx
        mov       [rbp-38],rcx
-       mov       rcx,154E8801E70
+       mov       rcx,20D83401E98
        mov       r14,[rcx]
        mov       r15d,0A
        xor       ecx,ecx
        test      byte ptr [r14+40],40
        cmove     r15d,ecx
        mov       [rbp-70],r14
        lea       rcx,[r14+30]
        xor       eax,eax
        mov       r13,rax
        xchg      r13,[rcx]
        test      r13,r13
        je        near ptr M01_L10
 M01_L00:
        mov       [rbp-78],r13
        mov       rdx,[r14+48]
        mov       rcx,r13
        cmp       [rcx],ecx
-       call      qword ptr [7FFAB5805BF0]; System.Text.RegularExpressions.RegexRunner.InitializeTimeout(System.TimeSpan)
+       call      qword ptr [7FFAB5835FF8]; System.Text.RegularExpressions.RegexRunner.InitializeTimeout(System.TimeSpan)
        mov       [rbp-58],rdi
        mov       dword ptr [rbp-50],0A
        xor       r8d,r8d
        mov       [rsp+20],r8d
        lea       r8,[rbp-58]
        mov       rdx,r14
        mov       rcx,r13
        mov       r9d,r15d
-       call      qword ptr [7FFAB5805C08]; System.Text.RegularExpressions.RegexRunner.InitializeForScan(System.Text.RegularExpressions.Regex, System.ReadOnlySpan`1<Char>, Int32, System.Text.RegularExpressions.RegexRunnerMode)
+       call      qword ptr [7FFAB5836010]; System.Text.RegularExpressions.RegexRunner.InitializeForScan(System.Text.RegularExpressions.Regex, System.ReadOnlySpan`1<Char>, Int32, System.Text.RegularExpressions.RegexRunnerMode)
        mov       rdx,offset MT_System.Text.RegularExpressions.Generated.<RegexGenerator_g>FEB80AEB865F150F0544926597FCC5C24108E1E43797BEF443822401E2DE0F9D6__PhoneNumberFormatRegex_15+RunnerFactory+Runner
        cmp       [r13],rdx
        jne       short M01_L04
        mov       edx,[r13+4C]
        cmp       edx,0A
        jae       short M01_L02
        test      edx,edx
        jne       short M01_L02
        mov       [rbp-58],rdi
        mov       dword ptr [rbp-50],0A
        lea       rdx,[rbp-58]
        mov       rcx,r13
-       call      qword ptr [7FFAB5805CC8]; System.Text.RegularExpressions.Generated.<RegexGenerator_g>FEB80AEB865F150F0544926597FCC5C24108E1E43797BEF443822401E2DE0F9D6__PhoneNumberFormatRegex_15+RunnerFactory+Runner.TryMatchAtCurrentPosition(System.ReadOnlySpan`1<Char>)
+       call      qword ptr [7FFAB58360D0]; System.Text.RegularExpressions.Generated.<RegexGenerator_g>FEB80AEB865F150F0544926597FCC5C24108E1E43797BEF443822401E2DE0F9D6__PhoneNumberFormatRegex_15+RunnerFactory+Runner.TryMatchAtCurrentPosition(System.ReadOnlySpan`1<Char>)
        test      eax,eax
        je        short M01_L03
 M01_L01:
        call      CORINFO_HELP_RNGCHKFAIL
        int       3
 M01_L06:
        vxorps    xmm0,xmm0,xmm0
        vmovups   [rbp-48],xmm0
        mov       dword ptr [rsp+20],0FFFFFFFF
        lea       rcx,[rbp-48]
        xor       edx,edx
        mov       r8d,0FFFFFFFF
        mov       r9d,0FFFFFFFF
-       call      qword ptr [7FFAB5805E48]; System.ValueTuple`4[[System.Boolean, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]]..ctor(Boolean, Int32, Int32, Int32)
+       call      qword ptr [7FFAB5836250]; System.ValueTuple`4[[System.Boolean, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]]..ctor(Boolean, Int32, Int32, Int32)
        movzx     edi,byte ptr [rbp-3C]
 M01_L07:
        lea       rcx,[r14+30]
        mov       rax,rbx
        add       rsp,70
        pop       rbx
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        pop       rbp
        ret
 M01_L09:
-       call      qword ptr [7FFAB540DF38]
+       call      qword ptr [7FFAB541DF38]
        mov       ecx,1B1
-       mov       rdx,7FFAB5612C60
-       call      qword ptr [7FFAB5407798]
+       mov       rdx,7FFAB5622C60
+       call      qword ptr [7FFAB5417798]
        mov       rbx,rax
        mov       ecx,1AD3
-       mov       rdx,7FFAB54C4F28
-       call      qword ptr [7FFAB5407798]
+       mov       rdx,7FFAB54D4F28
+       call      qword ptr [7FFAB5417798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFAB51E7840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFAB51F7840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
-       mov       rdx,7FFAB5612C60
-       call      qword ptr [7FFAB5407798]
+       mov       rdx,7FFAB5622C60
+       call      qword ptr [7FFAB5417798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFAB51E7840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFAB51F7840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
-       call      qword ptr [7FFAB5A875A0]
+       call      qword ptr [7FFAB58E5F38]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFAB59BF8D0]
+       call      qword ptr [7FFAB58E5F50]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
        mov       rcx,[r14+10]
        mov       rax,[rcx]
        mov       rax,[rax+40]
        call      qword ptr [rax+20]
        mov       r13,rax
        jmp       near ptr M01_L00
 M01_L11:
-       call      qword ptr [7FFAB5805920]
+       call      qword ptr [7FFAB5835D28]
        mov       rbx,rax
        test      rbx,rbx
        jne       short M01_L12
-       call      qword ptr [7FFAB5A875D0]
+       call      qword ptr [7FFAB5A145A0]
        mov       rbx,rax
 M01_L12:
        mov       rcx,offset MT_System.ArgumentException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
        mov       ecx,1347
-       mov       rdx,7FFAB54C4458
-       call      qword ptr [7FFAB5407798]
+       mov       rdx,7FFAB54D4458
+       call      qword ptr [7FFAB5417798]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFAB5547F60]
+       call      qword ptr [7FFAB5557F60]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
        sub       rsp,28
        mov       rax,[rbp-70]
        lea       rcx,[rax+30]
        mov       rdx,[rbp-78]
        call      CORINFO_HELP_ASSIGN_REF
        nop
        add       rsp,28
        ret
 ; Total bytes of code 776
 ; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
        push      rsi
        push      rbx
        sub       rsp,28
        mov       rbx,rcx
        mov       rsi,r8
        test      rdx,rdx
        je        short M02_L00
        lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
        mov       [rbx+18],rsi
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M02_L00:
-       call      qword ptr [7FFAB59BEA78]
+       call      qword ptr [7FFAB58E6C70]
        int       3
 ; Total bytes of code 44
 ; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
 ; 			collection = collection.ArgumentNotNull();
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 			action = action.ArgumentNotNull();
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 			var span = collection is List<T> list
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 				? CollectionsMarshal.AsSpan(list)
 ; 				                                 
 ; 				: collection.ToArray();
 ; 				                       
 ; 			var itemCount = span.Length;
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 			var resultArray = new T[itemCount];
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 			for (var index = 0; index < itemCount; index++)
 ; 			     ^^^^^^^^^^^^^
 ; 				resultArray[index] = action(span[index]);
 ; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 			return Array.AsReadOnly(resultArray);
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
        push      rbp
        sub       rsp,170
        lea       rbp,[rsp+170]
        xor       eax,eax
        mov       [rbp-0E8],rax
        vxorps    xmm4,xmm4,xmm4
        vmovdqu   ymmword ptr [rbp-0E0],ymm4
        vmovdqu   ymmword ptr [rbp-0C0],ymm4
        vmovdqu   ymmword ptr [rbp-0A0],ymm4
        vmovdqu   ymmword ptr [rbp-80],ymm4
        vmovdqu   ymmword ptr [rbp-60],ymm4
        mov       [rbp-40],rcx
        mov       [rbp+10],rcx
        mov       [rbp+18],rdx
        mov       [rbp+20],r8
        mov       dword ptr [rbp-0D0],3E8
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       rax,[rax+10]
        mov       [rbp-0F0],rax
        cmp       qword ptr [rbp-0F0],0
        je        short M03_L00
        mov       rax,[rbp-0F0]
        mov       [rbp-78],rax
        jmp       short M03_L01
 M03_L00:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59D9218
-       call      qword ptr [7FFAB5407B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5A8F360
+       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-78],rax
 M03_L01:
-       mov       rax,1957D96FE48
+       mov       rax,24E1832FE48
        mov       [rsp+20],rax
        mov       rcx,[rbp-78]
        mov       rdx,[rbp+18]
        xor       r8d,r8d
-       mov       r9,1957D960008
-       call      qword ptr [7FFAB540DF08]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
+       mov       r9,24E18320008
+       call      qword ptr [7FFAB541DF08]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
        mov       [rbp+18],rax
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       rax,[rax+18]
        mov       [rbp-0F8],rax
        cmp       qword ptr [rbp-0F8],0
        je        short M03_L02
        mov       rax,[rbp-0F8]
        mov       [rbp-80],rax
        jmp       short M03_L03
 M03_L02:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59D9350
-       call      qword ptr [7FFAB5407B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5A8F498
+       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-80],rax
 M03_L03:
-       mov       rax,1957D9721A8
+       mov       rax,24E18332330
        mov       [rsp+20],rax
        mov       rcx,[rbp-80]
        mov       rdx,[rbp+20]
        xor       r8d,r8d
-       mov       r9,1957D960008
-       call      qword ptr [7FFAB540DF08]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
+       mov       r9,24E18320008
+       call      qword ptr [7FFAB541DF08]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
        mov       [rbp+20],rax
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       rax,[rax+20]
        mov       [rbp-100],rax
        cmp       qword ptr [rbp-100],0
        je        short M03_L04
        mov       rax,[rbp-100]
        mov       [rbp-88],rax
        jmp       short M03_L05
 M03_L04:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59D9378
-       call      qword ptr [7FFAB5407B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5A8F4C0
+       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-88],rax
 M03_L05:
        mov       rcx,[rbp-88]
        mov       rcx,[rbp-88]
        mov       rdx,[rbp+18]
        call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
        mov       [rbp-58],rax
        cmp       qword ptr [rbp-58],0
        jne       near ptr M03_L10
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       [rbp-108],rax
        mov       rax,[rbp-108]
        cmp       qword ptr [rax+8],40
        jle       short M03_L06
        mov       rax,[rbp-108]
        mov       rax,[rax+40]
        mov       [rbp-110],rax
        cmp       qword ptr [rbp-110],0
        je        short M03_L06
        mov       rax,[rbp-110]
        mov       [rbp-0B8],rax
        jmp       short M03_L07
 M03_L06:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59D97D8
-       call      qword ptr [7FFAB5407B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5A8F920
+       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-0B8],rax
 M03_L07:
        mov       rax,[rbp+10]
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       [rbp-118],rax
        mov       rax,[rbp-118]
        cmp       qword ptr [rax+8],48
        jle       short M03_L08
        mov       rax,[rbp-118]
        mov       rax,[rax+48]
        mov       [rbp-120],rax
        cmp       qword ptr [rbp-120],0
        je        short M03_L08
        mov       rax,[rbp-120]
        mov       [rbp-0C0],rax
        jmp       short M03_L09
 M03_L08:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59D97F8
-       call      qword ptr [7FFAB5407B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5A8F940
+       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-0C0],rax
 M03_L09:
        mov       rcx,[rbp-0B8]
        mov       rdx,[rbp+18]
-       call      qword ptr [7FFAB554C7B0]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
+       call      qword ptr [7FFAB555C7B0]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
        mov       [rbp-0D8],rax
        mov       r8,[rbp-0D8]
        lea       rcx,[rbp-0A0]
        mov       rdx,[rbp-0C0]
-       call      qword ptr [7FFAB554DC38]; System.Span`1[[System.__Canon, System.Private.CoreLib]].op_Implicit(System.__Canon[])
+       call      qword ptr [7FFAB555DC38]; System.Span`1[[System.__Canon, System.Private.CoreLib]].op_Implicit(System.__Canon[])
        jmp       short M03_L13
 M03_L10:
-       mov       rcx,7FFAB59E9BE0
+       mov       rcx,7FFAB5B36CB8
        call      CORINFO_HELP_COUNTPROFILE32
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       rax,[rax+28]
        mov       [rbp-128],rax
        cmp       qword ptr [rbp-128],0
        je        short M03_L11
        mov       rax,[rbp-128]
        mov       [rbp-90],rax
        jmp       short M03_L12
 M03_L11:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59D9650
-       call      qword ptr [7FFAB5407B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5A8F798
+       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-90],rax
 M03_L12:
        lea       rcx,[rbp-0A0]
        mov       rdx,[rbp-90]
        mov       r8,[rbp-58]
-       call      qword ptr [7FFAB579FA50]; System.Runtime.InteropServices.CollectionsMarshal.AsSpan[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.List`1<System.__Canon>)
+       call      qword ptr [7FFAB57AFE88]; System.Runtime.InteropServices.CollectionsMarshal.AsSpan[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.List`1<System.__Canon>)
 M03_L13:
        vmovdqu   xmm0,xmmword ptr [rbp-0A0]
        vmovdqu   xmmword ptr [rbp-50],xmm0
        vmovdqu   xmm0,xmmword ptr [rbp-0A0]
        vmovdqu   xmmword ptr [rbp-50],xmm0
        mov       eax,[rbp-48]
        mov       [rbp-5C],eax
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       [rbp-130],rax
        mov       rax,[rbp-130]
        cmp       qword ptr [rax+8],30
        jle       short M03_L14
        mov       rax,[rbp-130]
        mov       rax,[rax+30]
        mov       [rbp-138],rax
        cmp       qword ptr [rbp-138],0
        je        short M03_L14
        mov       rax,[rbp-138]
        mov       [rbp-0A8],rax
        jmp       short M03_L15
 M03_L14:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59D9768
-       call      qword ptr [7FFAB5407B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5A8F8B0
+       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-0A8],rax
 M03_L15:
        movsxd    rdx,dword ptr [rbp-5C]
        movsxd    rdx,dword ptr [rbp-5C]
        mov       rcx,[rbp-0A8]
        call      CORINFO_HELP_NEWARR_1_PTR
        mov       [rbp-68],rax
        xor       eax,eax
        mov       [rbp-6C],eax
        jmp       near ptr M03_L17
 M03_L16:
-       mov       rcx,7FFAB59E9BE4
+       mov       rcx,7FFAB5B36CBC
        call      CORINFO_HELP_COUNTPROFILE32
        mov       rax,[rbp+20]
        mov       [rbp-0C8],rax
        mov       rcx,[rbp-0C8]
-       mov       rdx,7FFAB59E9BE8
+       mov       rdx,7FFAB5B36CC0
        call      CORINFO_HELP_DELEGATEPROFILE32
        mov       rax,[rbp-0C8]
        mov       [rbp-0E0],rax
        mov       rax,[rbp-0E0]
        mov       ecx,[rbp-48]
        cmp       [rbp-6C],ecx
        jae       near ptr M03_L21
        mov       rcx,[rbp-50]
        mov       edx,[rbp-6C]
        mov       rdx,[rcx+rdx*8]
        mov       rcx,[rax+8]
        mov       rax,[rbp-0E0]
        call      qword ptr [rax+18]
        mov       [rbp-0E8],rax
        mov       r8,[rbp-0E8]
        movsxd    rdx,dword ptr [rbp-6C]
        mov       rcx,[rbp-68]
        call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
        mov       eax,[rbp-6C]
        add       eax,1
        jo        near ptr M03_L22
        mov       [rbp-6C],eax
        mov       eax,[rbp-0D0]
        dec       eax
        mov       [rbp-0D0],eax
        cmp       dword ptr [rbp-0D0],0
        jg        short M03_L18
        lea       rcx,[rbp-0D0]
        mov       edx,7A
        call      CORINFO_HELP_PATCHPOINT
 M03_L18:
        mov       eax,[rbp-6C]
        cmp       eax,[rbp-5C]
        jl        near ptr M03_L16
-       mov       rcx,7FFAB59E9CF0
+       mov       rcx,7FFAB5B36DC8
        call      CORINFO_HELP_COUNTPROFILE32
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       [rbp-140],rax
        mov       rax,[rbp-140]
        cmp       qword ptr [rax+8],38
        jle       short M03_L19
        mov       rax,[rbp-140]
        mov       rax,[rax+38]
        mov       [rbp-148],rax
        cmp       qword ptr [rbp-148],0
        je        short M03_L19
        mov       rax,[rbp-148]
        mov       [rbp-0B0],rax
        jmp       short M03_L20
 M03_L19:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59D97A0
-       call      qword ptr [7FFAB5407B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5A8F8E8
+       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-0B0],rax
 M03_L20:
        mov       rcx,[rbp-0B0]
        mov       rdx,[rbp-68]
-       call      qword ptr [7FFAB571D980]; System.Array.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.__Canon[])
+       call      qword ptr [7FFAB572D980]; System.Array.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.__Canon[])
        nop
        add       rsp,170
        pop       rbp
        ret
        call      CORINFO_HELP_RNGCHKFAIL
        int       3
 M03_L22:
        call      CORINFO_HELP_OVERFLOW
        int       3
-; Total bytes of code 1283
+; Total bytes of code 1275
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
        je        short M04_L00
        mov       rax,[rbp-20]
        mov       [rbp-10],rax
        jmp       short M04_L01
 M04_L00:
        mov       rcx,[rbp+18]
-       mov       rdx,7FFAB59D9A48
-       call      qword ptr [7FFAB5407B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5A8FBA0
+       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-10],rax
 M04_L01:
        mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB59B6700]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
+       call      qword ptr [7FFAB5B44210]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
        mov       [rbp-18],rax
        mov       rcx,[rbp-18]
        lea       r8,[rbp+20]
        mov       rdx,[rbp-10]
        cmp       [rcx],ecx
-       call      qword ptr [7FFAB59B66B8]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
+       call      qword ptr [7FFAB5B441C8]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
        nop
        add       rsp,40
        pop       rbp
        ret
-; Total bytes of code 130
+; Total bytes of code 129
```
**Diff for TransformCollection_FastProcessor_List method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.TransformCollection_FastProcessor_List()
        push      rbp
        sub       rsp,50
        lea       rbp,[rsp+50]
        vxorps    xmm4,xmm4,xmm4
        vmovdqu   ymmword ptr [rbp-30],ymm4
        vmovdqa   xmmword ptr [rbp-10],xmm4
        mov       [rbp+10],rcx
        mov       rax,[rbp+10]
        mov       rax,[rax+300]
        mov       [rbp-18],rax
-       mov       rax,1FB96002AF0
+       mov       rax,25027002BA0
        mov       rax,[rax]
        mov       [rbp-10],rax
        mov       rax,[rbp-18]
        mov       [rbp-20],rax
        mov       rax,[rbp-10]
        mov       [rbp-28],rax
        cmp       qword ptr [rbp-10],0
        jne       short M00_L00
-       mov       rcx,7FFAB5B3DDD8
+       mov       rcx,7FFAB5BFDCA0
        call      CORINFO_HELP_COUNTPROFILE32
        mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
        mov       [rbp-30],rax
-       mov       rax,1FB96002AC0
+       mov       rax,25027002B70
        mov       rdx,[rax]
        mov       rcx,[rbp-30]
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<TransformCollection_FastProcessor_List>b__16_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
-       call      qword ptr [7FFAB5226BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       call      qword ptr [7FFAB5216BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
        mov       rdx,[rbp-30]
-       mov       rcx,1FB96002AF0
+       mov       rcx,25027002BA0
        call      CORINFO_HELP_ASSIGN_REF
        mov       rax,[rbp-30]
        mov       [rbp-28],rax
 M00_L00:
-       mov       rcx,7FFAB5B3DDDC
+       mov       rcx,7FFAB5BFDCA4
        call      CORINFO_HELP_COUNTPROFILE32
        mov       r8,[rbp-28]
        mov       rdx,[rbp-20]
-       mov       rcx,7FFAB5A27E40
-       call      qword ptr [7FFAB59F6490]; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
+       mov       rcx,7FFAB5A98A40
+       call      qword ptr [7FFAB5A3F030]; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
        mov       [rbp-8],rax
        mov       rcx,[rbp+10]
        mov       r8,[rbp-8]
-       mov       rdx,7FFAB5A27F58
-       call      qword ptr [7FFAB59F64C0]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
+       mov       rdx,7FFAB5A98B58
+       call      qword ptr [7FFAB5A3F060]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
        nop
        add       rsp,50
        pop       rbp
        ret
 ; Total bytes of code 251
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<TransformCollection_FastProcessor_List>b__16_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
        push      rbp
        push      r15
        push      r14
        push      r13
        push      rdi
        push      rsi
        push      rbx
        sub       rsp,70
        lea       rbp,[rsp+0A0]
        xor       eax,eax
        mov       [rbp-68],rax
        vxorps    xmm4,xmm4,xmm4
        vmovdqa   xmmword ptr [rbp-60],xmm4
        mov       [rbp-50],rax
        mov       rbx,rdx
        mov       rcx,[rbx+38]
        test      rcx,rcx
        je        near ptr M01_L09
-       mov       rsi,23C2B0221D0
+       mov       rsi,290BC082268
        cmp       rcx,rsi
        je        near ptr M01_L08
        lea       rdx,[rcx+0C]
        mov       ecx,[rcx+8]
        lea       rdi,[rsi+0C]
        mov       r8,rdi
        mov       [rbp-58],rdx
        mov       [rbp-50],ecx
        mov       [rbp-68],r8
        mov       dword ptr [rbp-60],0A
        lea       rcx,[rbp-58]
        lea       rdx,[rbp-68]
        mov       r8d,4
-       call      qword ptr [7FFAB5584EE8]; System.MemoryExtensions.Equals(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.StringComparison)
+       call      qword ptr [7FFAB5574EE8]; System.MemoryExtensions.Equals(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.StringComparison)
        test      eax,eax
        jne       near ptr M01_L08
        xor       ecx,ecx
        mov       [rbp-38],rcx
        mov       [rbp-38],rcx
        mov       [rbp-38],rcx
-       mov       rcx,1FB96001E70
+       mov       rcx,25027001E70
        mov       r14,[rcx]
        mov       r15d,0A
        xor       ecx,ecx
        test      byte ptr [r14+40],40
        cmove     r15d,ecx
        mov       [rbp-70],r14
        lea       rcx,[r14+30]
        xor       eax,eax
        mov       r13,rax
        xchg      r13,[rcx]
        test      r13,r13
        je        near ptr M01_L10
 M01_L00:
        mov       [rbp-78],r13
        mov       rdx,[r14+48]
        mov       rcx,r13
        cmp       [rcx],ecx
-       call      qword ptr [7FFAB5845BD8]; System.Text.RegularExpressions.RegexRunner.InitializeTimeout(System.TimeSpan)
+       call      qword ptr [7FFAB5835B78]; System.Text.RegularExpressions.RegexRunner.InitializeTimeout(System.TimeSpan)
        mov       [rbp-58],rdi
        mov       dword ptr [rbp-50],0A
        xor       r8d,r8d
        mov       [rsp+20],r8d
        lea       r8,[rbp-58]
        mov       rdx,r14
        mov       rcx,r13
        mov       r9d,r15d
-       call      qword ptr [7FFAB5845BF0]; System.Text.RegularExpressions.RegexRunner.InitializeForScan(System.Text.RegularExpressions.Regex, System.ReadOnlySpan`1<Char>, Int32, System.Text.RegularExpressions.RegexRunnerMode)
+       call      qword ptr [7FFAB5835B90]; System.Text.RegularExpressions.RegexRunner.InitializeForScan(System.Text.RegularExpressions.Regex, System.ReadOnlySpan`1<Char>, Int32, System.Text.RegularExpressions.RegexRunnerMode)
        mov       rdx,offset MT_System.Text.RegularExpressions.Generated.<RegexGenerator_g>FEB80AEB865F150F0544926597FCC5C24108E1E43797BEF443822401E2DE0F9D6__PhoneNumberFormatRegex_15+RunnerFactory+Runner
        cmp       [r13],rdx
        jne       short M01_L04
        mov       edx,[r13+4C]
        cmp       edx,0A
        jae       short M01_L02
        test      edx,edx
        jne       short M01_L02
        mov       [rbp-58],rdi
        mov       dword ptr [rbp-50],0A
        lea       rdx,[rbp-58]
        mov       rcx,r13
-       call      qword ptr [7FFAB5845CB0]; System.Text.RegularExpressions.Generated.<RegexGenerator_g>FEB80AEB865F150F0544926597FCC5C24108E1E43797BEF443822401E2DE0F9D6__PhoneNumberFormatRegex_15+RunnerFactory+Runner.TryMatchAtCurrentPosition(System.ReadOnlySpan`1<Char>)
+       call      qword ptr [7FFAB5835C50]; System.Text.RegularExpressions.Generated.<RegexGenerator_g>FEB80AEB865F150F0544926597FCC5C24108E1E43797BEF443822401E2DE0F9D6__PhoneNumberFormatRegex_15+RunnerFactory+Runner.TryMatchAtCurrentPosition(System.ReadOnlySpan`1<Char>)
        test      eax,eax
        je        short M01_L03
 M01_L01:
        call      CORINFO_HELP_RNGCHKFAIL
        int       3
 M01_L06:
        vxorps    xmm0,xmm0,xmm0
        vmovups   [rbp-48],xmm0
        mov       dword ptr [rsp+20],0FFFFFFFF
        lea       rcx,[rbp-48]
        xor       edx,edx
        mov       r8d,0FFFFFFFF
        mov       r9d,0FFFFFFFF
-       call      qword ptr [7FFAB5845E30]; System.ValueTuple`4[[System.Boolean, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]]..ctor(Boolean, Int32, Int32, Int32)
+       call      qword ptr [7FFAB5835DD0]; System.ValueTuple`4[[System.Boolean, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]]..ctor(Boolean, Int32, Int32, Int32)
        movzx     edi,byte ptr [rbp-3C]
 M01_L07:
        lea       rcx,[r14+30]
        mov       rax,rbx
        add       rsp,70
        pop       rbx
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        pop       rbp
        ret
 M01_L09:
-       call      qword ptr [7FFAB544DF38]
+       call      qword ptr [7FFAB543DF38]
        mov       ecx,1B1
-       mov       rdx,7FFAB5652C60
-       call      qword ptr [7FFAB5447798]
+       mov       rdx,7FFAB5642C60
+       call      qword ptr [7FFAB5437798]
        mov       rbx,rax
        mov       ecx,1AD3
-       mov       rdx,7FFAB5504F28
-       call      qword ptr [7FFAB5447798]
+       mov       rdx,7FFAB54F4F28
+       call      qword ptr [7FFAB5437798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFAB5227840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFAB5217840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
-       mov       rdx,7FFAB5652C60
-       call      qword ptr [7FFAB5447798]
+       mov       rdx,7FFAB5642C60
+       call      qword ptr [7FFAB5437798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFAB5227840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFAB5217840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
-       call      qword ptr [7FFAB5AB6B08]
+       call      qword ptr [7FFAB5A35080]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFAB59FF8A0]
+       call      qword ptr [7FFAB5A35098]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
        mov       rcx,[r14+10]
        mov       rax,[rcx]
        mov       rax,[rax+40]
        call      qword ptr [rax+20]
        mov       r13,rax
        jmp       near ptr M01_L00
 M01_L11:
-       call      qword ptr [7FFAB5845908]
+       call      qword ptr [7FFAB58358A8]
        mov       rbx,rax
        test      rbx,rbx
        jne       short M01_L12
-       call      qword ptr [7FFAB5B96040]
+       call      qword ptr [7FFAB5AA50E0]
        mov       rbx,rax
 M01_L12:
        mov       rcx,offset MT_System.ArgumentException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
        mov       ecx,1347
-       mov       rdx,7FFAB5504458
-       call      qword ptr [7FFAB5447798]
+       mov       rdx,7FFAB54F4458
+       call      qword ptr [7FFAB5437798]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFAB5587F60]
+       call      qword ptr [7FFAB5577F60]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
        sub       rsp,28
        mov       rax,[rbp-70]
        lea       rcx,[rax+30]
        mov       rdx,[rbp-78]
        call      CORINFO_HELP_ASSIGN_REF
        nop
        add       rsp,28
        ret
 ; Total bytes of code 776
 ; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
        push      rsi
        push      rbx
        sub       rsp,28
        mov       rbx,rcx
        mov       rsi,r8
        test      rdx,rdx
        je        short M02_L00
        lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
        mov       [rbx+18],rsi
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M02_L00:
-       call      qword ptr [7FFAB59FE970]
+       call      qword ptr [7FFAB590F060]
        int       3
 ; Total bytes of code 44
 ; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
 ; 			collection = collection.ArgumentNotNull();
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 			action = action.ArgumentNotNull();
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 			var span = collection is List<T> list
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 				? CollectionsMarshal.AsSpan(list)
 ; 				                                 
 ; 				: collection.ToArray();
 ; 				                       
 ; 			var itemCount = span.Length;
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 			var resultArray = new T[itemCount];
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 			for (var index = 0; index < itemCount; index++)
 ; 			     ^^^^^^^^^^^^^
 ; 				resultArray[index] = action(span[index]);
 ; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 			return Array.AsReadOnly(resultArray);
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
        push      rbp
        sub       rsp,170
        lea       rbp,[rsp+170]
        xor       eax,eax
        mov       [rbp-0E8],rax
        vxorps    xmm4,xmm4,xmm4
        vmovdqu   ymmword ptr [rbp-0E0],ymm4
        vmovdqu   ymmword ptr [rbp-0C0],ymm4
        vmovdqu   ymmword ptr [rbp-0A0],ymm4
        vmovdqu   ymmword ptr [rbp-80],ymm4
        vmovdqu   ymmword ptr [rbp-60],ymm4
        mov       [rbp-40],rcx
        mov       [rbp+10],rcx
        mov       [rbp+18],rdx
        mov       [rbp+20],r8
        mov       dword ptr [rbp-0D0],3E8
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       rax,[rax+10]
        mov       [rbp-0F0],rax
        cmp       qword ptr [rbp-0F0],0
        je        short M03_L00
        mov       rax,[rbp-0F0]
        mov       [rbp-78],rax
        jmp       short M03_L01
 M03_L00:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5A19138
-       call      qword ptr [7FFAB5447B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5A788F8
+       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-78],rax
 M03_L01:
-       mov       rax,23C2B01FE48
+       mov       rax,290BC07FE48
        mov       [rsp+20],rax
        mov       rcx,[rbp-78]
        mov       rdx,[rbp+18]
        xor       r8d,r8d
-       mov       r9,23C2B010008
-       call      qword ptr [7FFAB544DF08]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
+       mov       r9,290BC070008
+       call      qword ptr [7FFAB543DF08]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
        mov       [rbp+18],rax
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       rax,[rax+18]
        mov       [rbp-0F8],rax
        cmp       qword ptr [rbp-0F8],0
        je        short M03_L02
        mov       rax,[rbp-0F8]
        mov       [rbp-80],rax
        jmp       short M03_L03
 M03_L02:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5A19270
-       call      qword ptr [7FFAB5447B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5A78A30
+       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-80],rax
 M03_L03:
-       mov       rax,23C2B0221A8
+       mov       rax,290BC082240
        mov       [rsp+20],rax
        mov       rcx,[rbp-80]
        mov       rdx,[rbp+20]
        xor       r8d,r8d
-       mov       r9,23C2B010008
-       call      qword ptr [7FFAB544DF08]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
+       mov       r9,290BC070008
+       call      qword ptr [7FFAB543DF08]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
        mov       [rbp+20],rax
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       rax,[rax+20]
        mov       [rbp-100],rax
        cmp       qword ptr [rbp-100],0
        je        short M03_L04
        mov       rax,[rbp-100]
        mov       [rbp-88],rax
        jmp       short M03_L05
 M03_L04:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5A19298
-       call      qword ptr [7FFAB5447B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5A78A58
+       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-88],rax
 M03_L05:
        mov       rcx,[rbp-88]
        mov       rcx,[rbp-88]
        mov       rdx,[rbp+18]
        call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
        mov       [rbp-58],rax
        cmp       qword ptr [rbp-58],0
        jne       near ptr M03_L10
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       [rbp-108],rax
        mov       rax,[rbp-108]
        cmp       qword ptr [rax+8],40
        jle       short M03_L06
        mov       rax,[rbp-108]
        mov       rax,[rax+40]
        mov       [rbp-110],rax
        cmp       qword ptr [rbp-110],0
        je        short M03_L06
        mov       rax,[rbp-110]
        mov       [rbp-0B8],rax
        jmp       short M03_L07
 M03_L06:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5A196F8
-       call      qword ptr [7FFAB5447B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5A79128
+       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-0B8],rax
 M03_L07:
        mov       rax,[rbp+10]
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       [rbp-118],rax
        mov       rax,[rbp-118]
        cmp       qword ptr [rax+8],48
        jle       short M03_L08
        mov       rax,[rbp-118]
        mov       rax,[rax+48]
        mov       [rbp-120],rax
        cmp       qword ptr [rbp-120],0
        je        short M03_L08
        mov       rax,[rbp-120]
        mov       [rbp-0C0],rax
        jmp       short M03_L09
 M03_L08:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5A19718
-       call      qword ptr [7FFAB5447B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5A79148
+       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-0C0],rax
 M03_L09:
        mov       rcx,[rbp-0B8]
        mov       rdx,[rbp+18]
-       call      qword ptr [7FFAB558C7B0]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
+       call      qword ptr [7FFAB557C7B0]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
        mov       [rbp-0D8],rax
        mov       r8,[rbp-0D8]
        lea       rcx,[rbp-0A0]
        mov       rdx,[rbp-0C0]
-       call      qword ptr [7FFAB558DC38]; System.Span`1[[System.__Canon, System.Private.CoreLib]].op_Implicit(System.__Canon[])
+       call      qword ptr [7FFAB557DC38]; System.Span`1[[System.__Canon, System.Private.CoreLib]].op_Implicit(System.__Canon[])
        jmp       short M03_L13
 M03_L10:
-       mov       rcx,7FFAB5A29BD0
+       mov       rcx,7FFAB5A9A7D0
        call      CORINFO_HELP_COUNTPROFILE32
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       rax,[rax+28]
        mov       [rbp-128],rax
        cmp       qword ptr [rbp-128],0
        je        short M03_L11
        mov       rax,[rbp-128]
        mov       [rbp-90],rax
        jmp       short M03_L12
 M03_L11:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5A19570
-       call      qword ptr [7FFAB5447B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5A78FA0
+       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-90],rax
 M03_L12:
        lea       rcx,[rbp-0A0]
        mov       rdx,[rbp-90]
        mov       r8,[rbp-58]
-       call      qword ptr [7FFAB57DFA38]; System.Runtime.InteropServices.CollectionsMarshal.AsSpan[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.List`1<System.__Canon>)
+       call      qword ptr [7FFAB57CFA38]; System.Runtime.InteropServices.CollectionsMarshal.AsSpan[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.List`1<System.__Canon>)
 M03_L13:
        vmovdqu   xmm0,xmmword ptr [rbp-0A0]
        vmovdqu   xmmword ptr [rbp-50],xmm0
        vmovdqu   xmm0,xmmword ptr [rbp-0A0]
        vmovdqu   xmmword ptr [rbp-50],xmm0
        mov       eax,[rbp-48]
        mov       [rbp-5C],eax
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       [rbp-130],rax
        mov       rax,[rbp-130]
        cmp       qword ptr [rax+8],30
        jle       short M03_L14
        mov       rax,[rbp-130]
        mov       rax,[rax+30]
        mov       [rbp-138],rax
        cmp       qword ptr [rbp-138],0
        je        short M03_L14
        mov       rax,[rbp-138]
        mov       [rbp-0A8],rax
        jmp       short M03_L15
 M03_L14:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5A19688
-       call      qword ptr [7FFAB5447B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5A790B8
+       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-0A8],rax
 M03_L15:
        movsxd    rdx,dword ptr [rbp-5C]
        movsxd    rdx,dword ptr [rbp-5C]
        mov       rcx,[rbp-0A8]
        call      CORINFO_HELP_NEWARR_1_PTR
        mov       [rbp-68],rax
        xor       eax,eax
        mov       [rbp-6C],eax
        jmp       near ptr M03_L17
 M03_L16:
-       mov       rcx,7FFAB5A29BD4
+       mov       rcx,7FFAB5A9A7D4
        call      CORINFO_HELP_COUNTPROFILE32
        mov       rax,[rbp+20]
        mov       [rbp-0C8],rax
        mov       rcx,[rbp-0C8]
-       mov       rdx,7FFAB5A29BD8
+       mov       rdx,7FFAB5A9A7D8
        call      CORINFO_HELP_DELEGATEPROFILE32
        mov       rax,[rbp-0C8]
        mov       [rbp-0E0],rax
        mov       rax,[rbp-0E0]
        mov       ecx,[rbp-48]
        cmp       [rbp-6C],ecx
        jae       near ptr M03_L21
        mov       rcx,[rbp-50]
        mov       edx,[rbp-6C]
        mov       rdx,[rcx+rdx*8]
        mov       rcx,[rax+8]
        mov       rax,[rbp-0E0]
        call      qword ptr [rax+18]
        mov       [rbp-0E8],rax
        mov       r8,[rbp-0E8]
        movsxd    rdx,dword ptr [rbp-6C]
        mov       rcx,[rbp-68]
        call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
        mov       eax,[rbp-6C]
        add       eax,1
        jo        near ptr M03_L22
        mov       [rbp-6C],eax
        mov       eax,[rbp-0D0]
        dec       eax
        mov       [rbp-0D0],eax
        cmp       dword ptr [rbp-0D0],0
        jg        short M03_L18
        lea       rcx,[rbp-0D0]
        mov       edx,7A
        call      CORINFO_HELP_PATCHPOINT
 M03_L18:
        mov       eax,[rbp-6C]
        cmp       eax,[rbp-5C]
        jl        near ptr M03_L16
-       mov       rcx,7FFAB5A29CE0
+       mov       rcx,7FFAB5A9A8E0
        call      CORINFO_HELP_COUNTPROFILE32
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       [rbp-140],rax
        mov       rax,[rbp-140]
        cmp       qword ptr [rax+8],38
        jle       short M03_L19
        mov       rax,[rbp-140]
        mov       rax,[rax+38]
        mov       [rbp-148],rax
        cmp       qword ptr [rbp-148],0
        je        short M03_L19
        mov       rax,[rbp-148]
        mov       [rbp-0B0],rax
        jmp       short M03_L20
 M03_L19:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5A196C0
-       call      qword ptr [7FFAB5447B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5A790F0
+       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-0B0],rax
 M03_L20:
        mov       rcx,[rbp-0B0]
        mov       rdx,[rbp-68]
-       call      qword ptr [7FFAB575D980]; System.Array.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.__Canon[])
+       call      qword ptr [7FFAB574D980]; System.Array.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.__Canon[])
        nop
        add       rsp,170
        pop       rbp
        ret
        call      CORINFO_HELP_RNGCHKFAIL
        int       3
 M03_L22:
        call      CORINFO_HELP_OVERFLOW
        int       3
-; Total bytes of code 1283
+; Total bytes of code 1275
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
        je        short M04_L00
        mov       rax,[rbp-20]
        mov       [rbp-10],rax
        jmp       short M04_L01
 M04_L00:
        mov       rcx,[rbp+18]
-       mov       rdx,7FFAB5A19968
-       call      qword ptr [7FFAB5447B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5A793A8
+       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-10],rax
 M04_L01:
        mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB59F66D0]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
+       call      qword ptr [7FFAB5A3F270]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
        mov       [rbp-18],rax
        mov       rcx,[rbp-18]
        lea       r8,[rbp+20]
        mov       rdx,[rbp-10]
        cmp       [rcx],ecx
-       call      qword ptr [7FFAB59F6688]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
+       call      qword ptr [7FFAB5A3F228]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
        nop
        add       rsp,40
        pop       rbp
        ret
-; Total bytes of code 130
+; Total bytes of code 129
```
**Diff for TransformCollection_FastProcessor_List method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.TransformCollection_FastProcessor_List()
        push      rbp
        sub       rsp,50
        lea       rbp,[rsp+50]
        vxorps    xmm4,xmm4,xmm4
        vmovdqu   ymmword ptr [rbp-30],ymm4
        vmovdqa   xmmword ptr [rbp-10],xmm4
        mov       [rbp+10],rcx
        mov       rax,[rbp+10]
        mov       rax,[rax+300]
        mov       [rbp-18],rax
-       mov       rax,1FB96002AF0
+       mov       rax,1E5C1802C18
        mov       rax,[rax]
        mov       [rbp-10],rax
        mov       rax,[rbp-18]
        mov       [rbp-20],rax
        mov       rax,[rbp-10]
        mov       [rbp-28],rax
        cmp       qword ptr [rbp-10],0
        jne       short M00_L00
-       mov       rcx,7FFAB5B3DDD8
+       mov       rcx,7FFAB5BE7568
        call      CORINFO_HELP_COUNTPROFILE32
        mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
        mov       [rbp-30],rax
-       mov       rax,1FB96002AC0
+       mov       rax,1E5C1802BE8
        mov       rdx,[rax]
        mov       rcx,[rbp-30]
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<TransformCollection_FastProcessor_List>b__16_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
-       call      qword ptr [7FFAB5226BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       call      qword ptr [7FFAB51F6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
        mov       rdx,[rbp-30]
-       mov       rcx,1FB96002AF0
+       mov       rcx,1E5C1802C18
        call      CORINFO_HELP_ASSIGN_REF
        mov       rax,[rbp-30]
        mov       [rbp-28],rax
 M00_L00:
-       mov       rcx,7FFAB5B3DDDC
+       mov       rcx,7FFAB5BE756C
        call      CORINFO_HELP_COUNTPROFILE32
        mov       r8,[rbp-28]
        mov       rdx,[rbp-20]
-       mov       rcx,7FFAB5A27E40
-       call      qword ptr [7FFAB59F6490]; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
+       mov       rcx,7FFAB5B4A408
+       call      qword ptr [7FFAB5B544F8]; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
        mov       [rbp-8],rax
        mov       rcx,[rbp+10]
        mov       r8,[rbp-8]
-       mov       rdx,7FFAB5A27F58
-       call      qword ptr [7FFAB59F64C0]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
+       mov       rdx,7FFAB5B4A520
+       call      qword ptr [7FFAB5B54528]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
        nop
        add       rsp,50
        pop       rbp
        ret
 ; Total bytes of code 251
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<TransformCollection_FastProcessor_List>b__16_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
        push      rbp
        push      r15
        push      r14
        push      r13
        push      rdi
        push      rsi
        push      rbx
        sub       rsp,70
        lea       rbp,[rsp+0A0]
        xor       eax,eax
        mov       [rbp-68],rax
        vxorps    xmm4,xmm4,xmm4
        vmovdqa   xmmword ptr [rbp-60],xmm4
        mov       [rbp-50],rax
        mov       rbx,rdx
        mov       rcx,[rbx+38]
        test      rcx,rcx
        je        near ptr M01_L09
-       mov       rsi,23C2B0221D0
+       mov       rsi,22656772358
        cmp       rcx,rsi
        je        near ptr M01_L08
        lea       rdx,[rcx+0C]
        mov       ecx,[rcx+8]
        lea       rdi,[rsi+0C]
        mov       r8,rdi
        mov       [rbp-58],rdx
        mov       [rbp-50],ecx
        mov       [rbp-68],r8
        mov       dword ptr [rbp-60],0A
        lea       rcx,[rbp-58]
        lea       rdx,[rbp-68]
        mov       r8d,4
-       call      qword ptr [7FFAB5584EE8]; System.MemoryExtensions.Equals(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.StringComparison)
+       call      qword ptr [7FFAB5554EE8]; System.MemoryExtensions.Equals(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.StringComparison)
        test      eax,eax
        jne       near ptr M01_L08
        xor       ecx,ecx
        mov       [rbp-38],rcx
        mov       [rbp-38],rcx
        mov       [rbp-38],rcx
-       mov       rcx,1FB96001E70
+       mov       rcx,1E5C1801E90
        mov       r14,[rcx]
        mov       r15d,0A
        xor       ecx,ecx
        test      byte ptr [r14+40],40
        cmove     r15d,ecx
        mov       [rbp-70],r14
        lea       rcx,[r14+30]
        xor       eax,eax
        mov       r13,rax
        xchg      r13,[rcx]
        test      r13,r13
        je        near ptr M01_L10
 M01_L00:
        mov       [rbp-78],r13
        mov       rdx,[r14+48]
        mov       rcx,r13
        cmp       [rcx],ecx
-       call      qword ptr [7FFAB5845BD8]; System.Text.RegularExpressions.RegexRunner.InitializeTimeout(System.TimeSpan)
+       call      qword ptr [7FFAB58360A0]; System.Text.RegularExpressions.RegexRunner.InitializeTimeout(System.TimeSpan)
        mov       [rbp-58],rdi
        mov       dword ptr [rbp-50],0A
        xor       r8d,r8d
        mov       [rsp+20],r8d
        lea       r8,[rbp-58]
        mov       rdx,r14
        mov       rcx,r13
        mov       r9d,r15d
-       call      qword ptr [7FFAB5845BF0]; System.Text.RegularExpressions.RegexRunner.InitializeForScan(System.Text.RegularExpressions.Regex, System.ReadOnlySpan`1<Char>, Int32, System.Text.RegularExpressions.RegexRunnerMode)
+       call      qword ptr [7FFAB58360B8]; System.Text.RegularExpressions.RegexRunner.InitializeForScan(System.Text.RegularExpressions.Regex, System.ReadOnlySpan`1<Char>, Int32, System.Text.RegularExpressions.RegexRunnerMode)
        mov       rdx,offset MT_System.Text.RegularExpressions.Generated.<RegexGenerator_g>FEB80AEB865F150F0544926597FCC5C24108E1E43797BEF443822401E2DE0F9D6__PhoneNumberFormatRegex_15+RunnerFactory+Runner
        cmp       [r13],rdx
        jne       short M01_L04
        mov       edx,[r13+4C]
        cmp       edx,0A
        jae       short M01_L02
        test      edx,edx
        jne       short M01_L02
        mov       [rbp-58],rdi
        mov       dword ptr [rbp-50],0A
        lea       rdx,[rbp-58]
        mov       rcx,r13
-       call      qword ptr [7FFAB5845CB0]; System.Text.RegularExpressions.Generated.<RegexGenerator_g>FEB80AEB865F150F0544926597FCC5C24108E1E43797BEF443822401E2DE0F9D6__PhoneNumberFormatRegex_15+RunnerFactory+Runner.TryMatchAtCurrentPosition(System.ReadOnlySpan`1<Char>)
+       call      qword ptr [7FFAB5836178]; System.Text.RegularExpressions.Generated.<RegexGenerator_g>FEB80AEB865F150F0544926597FCC5C24108E1E43797BEF443822401E2DE0F9D6__PhoneNumberFormatRegex_15+RunnerFactory+Runner.TryMatchAtCurrentPosition(System.ReadOnlySpan`1<Char>)
        test      eax,eax
        je        short M01_L03
 M01_L01:
        call      CORINFO_HELP_RNGCHKFAIL
        int       3
 M01_L06:
        vxorps    xmm0,xmm0,xmm0
        vmovups   [rbp-48],xmm0
        mov       dword ptr [rsp+20],0FFFFFFFF
        lea       rcx,[rbp-48]
        xor       edx,edx
        mov       r8d,0FFFFFFFF
        mov       r9d,0FFFFFFFF
-       call      qword ptr [7FFAB5845E30]; System.ValueTuple`4[[System.Boolean, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]]..ctor(Boolean, Int32, Int32, Int32)
+       call      qword ptr [7FFAB58362F8]; System.ValueTuple`4[[System.Boolean, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]]..ctor(Boolean, Int32, Int32, Int32)
        movzx     edi,byte ptr [rbp-3C]
 M01_L07:
        lea       rcx,[r14+30]
        mov       rax,rbx
        add       rsp,70
        pop       rbx
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        pop       rbp
        ret
 M01_L09:
-       call      qword ptr [7FFAB544DF38]
+       call      qword ptr [7FFAB541DF38]
        mov       ecx,1B1
-       mov       rdx,7FFAB5652C60
-       call      qword ptr [7FFAB5447798]
+       mov       rdx,7FFAB5622C60
+       call      qword ptr [7FFAB5417798]
        mov       rbx,rax
        mov       ecx,1AD3
-       mov       rdx,7FFAB5504F28
-       call      qword ptr [7FFAB5447798]
+       mov       rdx,7FFAB54D4F28
+       call      qword ptr [7FFAB5417798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFAB5227840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFAB51F7840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
-       mov       rdx,7FFAB5652C60
-       call      qword ptr [7FFAB5447798]
+       mov       rdx,7FFAB5622C60
+       call      qword ptr [7FFAB5417798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFAB5227840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFAB51F7840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
-       call      qword ptr [7FFAB5AB6B08]
+       call      qword ptr [7FFAB5906280]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFAB59FF8A0]
+       call      qword ptr [7FFAB5906298]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
        mov       rcx,[r14+10]
        mov       rax,[rcx]
        mov       rax,[rax+40]
        call      qword ptr [rax+20]
        mov       r13,rax
        jmp       near ptr M01_L00
 M01_L11:
-       call      qword ptr [7FFAB5845908]
+       call      qword ptr [7FFAB5835DD0]
        mov       rbx,rax
        test      rbx,rbx
        jne       short M01_L12
-       call      qword ptr [7FFAB5B96040]
+       call      qword ptr [7FFAB5A245B8]
        mov       rbx,rax
 M01_L12:
        mov       rcx,offset MT_System.ArgumentException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
        mov       ecx,1347
-       mov       rdx,7FFAB5504458
-       call      qword ptr [7FFAB5447798]
+       mov       rdx,7FFAB54D4458
+       call      qword ptr [7FFAB5417798]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFAB5587F60]
+       call      qword ptr [7FFAB5557F60]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
        sub       rsp,28
        mov       rax,[rbp-70]
        lea       rcx,[rax+30]
        mov       rdx,[rbp-78]
        call      CORINFO_HELP_ASSIGN_REF
        nop
        add       rsp,28
        ret
 ; Total bytes of code 776
 ; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
        push      rsi
        push      rbx
        sub       rsp,28
        mov       rbx,rcx
        mov       rsi,r8
        test      rdx,rdx
        je        short M02_L00
        lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
        mov       [rbx+18],rsi
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M02_L00:
-       call      qword ptr [7FFAB59FE970]
+       call      qword ptr [7FFAB5906C88]
        int       3
 ; Total bytes of code 44
 ; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
 ; 			collection = collection.ArgumentNotNull();
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 			action = action.ArgumentNotNull();
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 			var span = collection is List<T> list
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 				? CollectionsMarshal.AsSpan(list)
 ; 				                                 
 ; 				: collection.ToArray();
 ; 				                       
 ; 			var itemCount = span.Length;
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 			var resultArray = new T[itemCount];
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 			for (var index = 0; index < itemCount; index++)
 ; 			     ^^^^^^^^^^^^^
 ; 				resultArray[index] = action(span[index]);
 ; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 			return Array.AsReadOnly(resultArray);
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
        push      rbp
        sub       rsp,170
        lea       rbp,[rsp+170]
        xor       eax,eax
        mov       [rbp-0E8],rax
        vxorps    xmm4,xmm4,xmm4
        vmovdqu   ymmword ptr [rbp-0E0],ymm4
        vmovdqu   ymmword ptr [rbp-0C0],ymm4
        vmovdqu   ymmword ptr [rbp-0A0],ymm4
        vmovdqu   ymmword ptr [rbp-80],ymm4
        vmovdqu   ymmword ptr [rbp-60],ymm4
        mov       [rbp-40],rcx
        mov       [rbp+10],rcx
        mov       [rbp+18],rdx
        mov       [rbp+20],r8
        mov       dword ptr [rbp-0D0],3E8
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       rax,[rax+10]
        mov       [rbp-0F0],rax
        cmp       qword ptr [rbp-0F0],0
        je        short M03_L00
        mov       rax,[rbp-0F0]
        mov       [rbp-78],rax
        jmp       short M03_L01
 M03_L00:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5A19138
-       call      qword ptr [7FFAB5447B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5B65290
+       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-78],rax
 M03_L01:
-       mov       rax,23C2B01FE48
+       mov       rax,2265676FE48
        mov       [rsp+20],rax
        mov       rcx,[rbp-78]
        mov       rdx,[rbp+18]
        xor       r8d,r8d
-       mov       r9,23C2B010008
-       call      qword ptr [7FFAB544DF08]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
+       mov       r9,22656760008
+       call      qword ptr [7FFAB541DF08]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
        mov       [rbp+18],rax
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       rax,[rax+18]
        mov       [rbp-0F8],rax
        cmp       qword ptr [rbp-0F8],0
        je        short M03_L02
        mov       rax,[rbp-0F8]
        mov       [rbp-80],rax
        jmp       short M03_L03
 M03_L02:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5A19270
-       call      qword ptr [7FFAB5447B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5B653C8
+       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-80],rax
 M03_L03:
-       mov       rax,23C2B0221A8
+       mov       rax,22656772330
        mov       [rsp+20],rax
        mov       rcx,[rbp-80]
        mov       rdx,[rbp+20]
        xor       r8d,r8d
-       mov       r9,23C2B010008
-       call      qword ptr [7FFAB544DF08]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
+       mov       r9,22656760008
+       call      qword ptr [7FFAB541DF08]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
        mov       [rbp+20],rax
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       rax,[rax+20]
        mov       [rbp-100],rax
        cmp       qword ptr [rbp-100],0
        je        short M03_L04
        mov       rax,[rbp-100]
        mov       [rbp-88],rax
        jmp       short M03_L05
 M03_L04:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5A19298
-       call      qword ptr [7FFAB5447B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5B653F0
+       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-88],rax
 M03_L05:
        mov       rcx,[rbp-88]
        mov       rcx,[rbp-88]
        mov       rdx,[rbp+18]
        call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
        mov       [rbp-58],rax
        cmp       qword ptr [rbp-58],0
        jne       near ptr M03_L10
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       [rbp-108],rax
        mov       rax,[rbp-108]
        cmp       qword ptr [rax+8],40
        jle       short M03_L06
        mov       rax,[rbp-108]
        mov       rax,[rax+40]
        mov       [rbp-110],rax
        cmp       qword ptr [rbp-110],0
        je        short M03_L06
        mov       rax,[rbp-110]
        mov       [rbp-0B8],rax
        jmp       short M03_L07
 M03_L06:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5A196F8
-       call      qword ptr [7FFAB5447B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5B658C8
+       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-0B8],rax
 M03_L07:
        mov       rax,[rbp+10]
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       [rbp-118],rax
        mov       rax,[rbp-118]
        cmp       qword ptr [rax+8],48
        jle       short M03_L08
        mov       rax,[rbp-118]
        mov       rax,[rax+48]
        mov       [rbp-120],rax
        cmp       qword ptr [rbp-120],0
        je        short M03_L08
        mov       rax,[rbp-120]
        mov       [rbp-0C0],rax
        jmp       short M03_L09
 M03_L08:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5A19718
-       call      qword ptr [7FFAB5447B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5B658E8
+       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-0C0],rax
 M03_L09:
        mov       rcx,[rbp-0B8]
        mov       rdx,[rbp+18]
-       call      qword ptr [7FFAB558C7B0]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
+       call      qword ptr [7FFAB555C7B0]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
        mov       [rbp-0D8],rax
        mov       r8,[rbp-0D8]
        lea       rcx,[rbp-0A0]
        mov       rdx,[rbp-0C0]
-       call      qword ptr [7FFAB558DC38]; System.Span`1[[System.__Canon, System.Private.CoreLib]].op_Implicit(System.__Canon[])
+       call      qword ptr [7FFAB555DC38]; System.Span`1[[System.__Canon, System.Private.CoreLib]].op_Implicit(System.__Canon[])
        jmp       short M03_L13
 M03_L10:
-       mov       rcx,7FFAB5A29BD0
+       mov       rcx,7FFAB5B4C198
        call      CORINFO_HELP_COUNTPROFILE32
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       rax,[rax+28]
        mov       [rbp-128],rax
        cmp       qword ptr [rbp-128],0
        je        short M03_L11
        mov       rax,[rbp-128]
        mov       [rbp-90],rax
        jmp       short M03_L12
 M03_L11:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5A19570
-       call      qword ptr [7FFAB5447B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5B65740
+       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-90],rax
 M03_L12:
        lea       rcx,[rbp-0A0]
        mov       rdx,[rbp-90]
        mov       r8,[rbp-58]
-       call      qword ptr [7FFAB57DFA38]; System.Runtime.InteropServices.CollectionsMarshal.AsSpan[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.List`1<System.__Canon>)
+       call      qword ptr [7FFAB5834348]; System.Runtime.InteropServices.CollectionsMarshal.AsSpan[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.List`1<System.__Canon>)
 M03_L13:
        vmovdqu   xmm0,xmmword ptr [rbp-0A0]
        vmovdqu   xmmword ptr [rbp-50],xmm0
        vmovdqu   xmm0,xmmword ptr [rbp-0A0]
        vmovdqu   xmmword ptr [rbp-50],xmm0
        mov       eax,[rbp-48]
        mov       [rbp-5C],eax
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       [rbp-130],rax
        mov       rax,[rbp-130]
        cmp       qword ptr [rax+8],30
        jle       short M03_L14
        mov       rax,[rbp-130]
        mov       rax,[rax+30]
        mov       [rbp-138],rax
        cmp       qword ptr [rbp-138],0
        je        short M03_L14
        mov       rax,[rbp-138]
        mov       [rbp-0A8],rax
        jmp       short M03_L15
 M03_L14:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5A19688
-       call      qword ptr [7FFAB5447B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5B65858
+       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-0A8],rax
 M03_L15:
        movsxd    rdx,dword ptr [rbp-5C]
        movsxd    rdx,dword ptr [rbp-5C]
        mov       rcx,[rbp-0A8]
        call      CORINFO_HELP_NEWARR_1_PTR
        mov       [rbp-68],rax
        xor       eax,eax
        mov       [rbp-6C],eax
        jmp       near ptr M03_L17
 M03_L16:
-       mov       rcx,7FFAB5A29BD4
+       mov       rcx,7FFAB5B4C19C
        call      CORINFO_HELP_COUNTPROFILE32
        mov       rax,[rbp+20]
        mov       [rbp-0C8],rax
        mov       rcx,[rbp-0C8]
-       mov       rdx,7FFAB5A29BD8
+       mov       rdx,7FFAB5B4C1A0
        call      CORINFO_HELP_DELEGATEPROFILE32
        mov       rax,[rbp-0C8]
        mov       [rbp-0E0],rax
        mov       rax,[rbp-0E0]
        mov       ecx,[rbp-48]
        cmp       [rbp-6C],ecx
        jae       near ptr M03_L21
        mov       rcx,[rbp-50]
        mov       edx,[rbp-6C]
        mov       rdx,[rcx+rdx*8]
        mov       rcx,[rax+8]
        mov       rax,[rbp-0E0]
        call      qword ptr [rax+18]
        mov       [rbp-0E8],rax
        mov       r8,[rbp-0E8]
        movsxd    rdx,dword ptr [rbp-6C]
        mov       rcx,[rbp-68]
        call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
        mov       eax,[rbp-6C]
        add       eax,1
        jo        near ptr M03_L22
        mov       [rbp-6C],eax
        mov       eax,[rbp-0D0]
        dec       eax
        mov       [rbp-0D0],eax
        cmp       dword ptr [rbp-0D0],0
        jg        short M03_L18
        lea       rcx,[rbp-0D0]
        mov       edx,7A
        call      CORINFO_HELP_PATCHPOINT
 M03_L18:
        mov       eax,[rbp-6C]
        cmp       eax,[rbp-5C]
        jl        near ptr M03_L16
-       mov       rcx,7FFAB5A29CE0
+       mov       rcx,7FFAB5B4C2A8
        call      CORINFO_HELP_COUNTPROFILE32
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       [rbp-140],rax
        mov       rax,[rbp-140]
        cmp       qword ptr [rax+8],38
        jle       short M03_L19
        mov       rax,[rbp-140]
        mov       rax,[rax+38]
        mov       [rbp-148],rax
        cmp       qword ptr [rbp-148],0
        je        short M03_L19
        mov       rax,[rbp-148]
        mov       [rbp-0B0],rax
        jmp       short M03_L20
 M03_L19:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5A196C0
-       call      qword ptr [7FFAB5447B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5B65890
+       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-0B0],rax
 M03_L20:
        mov       rcx,[rbp-0B0]
        mov       rdx,[rbp-68]
-       call      qword ptr [7FFAB575D980]; System.Array.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.__Canon[])
+       call      qword ptr [7FFAB572D980]; System.Array.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.__Canon[])
        nop
        add       rsp,170
        pop       rbp
        ret
        call      CORINFO_HELP_RNGCHKFAIL
        int       3
 M03_L22:
        call      CORINFO_HELP_OVERFLOW
        int       3
-; Total bytes of code 1283
+; Total bytes of code 1275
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
        je        short M04_L00
        mov       rax,[rbp-20]
        mov       [rbp-10],rax
        jmp       short M04_L01
 M04_L00:
        mov       rcx,[rbp+18]
-       mov       rdx,7FFAB5A19968
-       call      qword ptr [7FFAB5447B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5B65B48
+       call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-10],rax
 M04_L01:
        mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB59F66D0]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
+       call      qword ptr [7FFAB5B54738]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
        mov       [rbp-18],rax
        mov       rcx,[rbp-18]
        lea       r8,[rbp+20]
        mov       rdx,[rbp-10]
        cmp       [rcx],ecx
-       call      qword ptr [7FFAB59F6688]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
+       call      qword ptr [7FFAB5B546F0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
        nop
        add       rsp,40
        pop       rbp
        ret
-; Total bytes of code 130
+; Total bytes of code 129
```
**Diff for TransformCollection_FastProcessor_List method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.TransformCollection_FastProcessor_List()
        push      rbp
        sub       rsp,50
        lea       rbp,[rsp+50]
        vxorps    xmm4,xmm4,xmm4
        vmovdqu   ymmword ptr [rbp-30],ymm4
        vmovdqa   xmmword ptr [rbp-10],xmm4
        mov       [rbp+10],rcx
        mov       rax,[rbp+10]
        mov       rax,[rax+300]
        mov       [rbp-18],rax
-       mov       rax,25027002BA0
+       mov       rax,1E5C1802C18
        mov       rax,[rax]
        mov       [rbp-10],rax
        mov       rax,[rbp-18]
        mov       [rbp-20],rax
        mov       rax,[rbp-10]
        mov       [rbp-28],rax
        cmp       qword ptr [rbp-10],0
        jne       short M00_L00
-       mov       rcx,7FFAB5BFDCA0
+       mov       rcx,7FFAB5BE7568
        call      CORINFO_HELP_COUNTPROFILE32
        mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Models.RefTypes.Person, DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
        mov       [rbp-30],rax
-       mov       rax,25027002B70
+       mov       rax,1E5C1802BE8
        mov       rdx,[rax]
        mov       rcx,[rbp-30]
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<TransformCollection_FastProcessor_List>b__16_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
-       call      qword ptr [7FFAB5216BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       call      qword ptr [7FFAB51F6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
        mov       rdx,[rbp-30]
-       mov       rcx,25027002BA0
+       mov       rcx,1E5C1802C18
        call      CORINFO_HELP_ASSIGN_REF
        mov       rax,[rbp-30]
        mov       [rbp-28],rax
 M00_L00:
-       mov       rcx,7FFAB5BFDCA4
+       mov       rcx,7FFAB5BE756C
        call      CORINFO_HELP_COUNTPROFILE32
        mov       r8,[rbp-28]
        mov       rdx,[rbp-20]
-       mov       rcx,7FFAB5A98A40
-       call      qword ptr [7FFAB5A3F030]; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
+       mov       rcx,7FFAB5B4A408
+       call      qword ptr [7FFAB5B544F8]; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
        mov       [rbp-8],rax
        mov       rcx,[rbp+10]
        mov       r8,[rbp-8]
-       mov       rdx,7FFAB5A98B58
-       call      qword ptr [7FFAB5A3F060]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
+       mov       rdx,7FFAB5B4A520
+       call      qword ptr [7FFAB5B54528]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
        nop
        add       rsp,50
        pop       rbp
        ret
 ; Total bytes of code 251
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark+<>c.<TransformCollection_FastProcessor_List>b__16_0(DotNetTips.Spargine.Tester.Models.RefTypes.Person)
        push      rbp
        push      r15
        push      r14
        push      r13
        push      rdi
        push      rsi
        push      rbx
        sub       rsp,70
        lea       rbp,[rsp+0A0]
        xor       eax,eax
        mov       [rbp-68],rax
        vxorps    xmm4,xmm4,xmm4
        vmovdqa   xmmword ptr [rbp-60],xmm4
        mov       [rbp-50],rax
        mov       rbx,rdx
        mov       rcx,[rbx+38]
        test      rcx,rcx
        je        near ptr M01_L09
-       mov       rsi,290BC082268
+       mov       rsi,22656772358
        cmp       rcx,rsi
        je        near ptr M01_L08
        lea       rdx,[rcx+0C]
        mov       ecx,[rcx+8]
        lea       rdi,[rsi+0C]
        mov       r8,rdi
        mov       [rbp-58],rdx
        mov       [rbp-50],ecx
        mov       [rbp-68],r8
        mov       dword ptr [rbp-60],0A
        lea       rcx,[rbp-58]
        lea       rdx,[rbp-68]
        mov       r8d,4
-       call      qword ptr [7FFAB5574EE8]; System.MemoryExtensions.Equals(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.StringComparison)
+       call      qword ptr [7FFAB5554EE8]; System.MemoryExtensions.Equals(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.StringComparison)
        test      eax,eax
        jne       near ptr M01_L08
        xor       ecx,ecx
        mov       [rbp-38],rcx
        mov       [rbp-38],rcx
        mov       [rbp-38],rcx
-       mov       rcx,25027001E70
+       mov       rcx,1E5C1801E90
        mov       r14,[rcx]
        mov       r15d,0A
        xor       ecx,ecx
        test      byte ptr [r14+40],40
        cmove     r15d,ecx
        mov       [rbp-70],r14
        lea       rcx,[r14+30]
        xor       eax,eax
        mov       r13,rax
        xchg      r13,[rcx]
        test      r13,r13
        je        near ptr M01_L10
 M01_L00:
        mov       [rbp-78],r13
        mov       rdx,[r14+48]
        mov       rcx,r13
        cmp       [rcx],ecx
-       call      qword ptr [7FFAB5835B78]; System.Text.RegularExpressions.RegexRunner.InitializeTimeout(System.TimeSpan)
+       call      qword ptr [7FFAB58360A0]; System.Text.RegularExpressions.RegexRunner.InitializeTimeout(System.TimeSpan)
        mov       [rbp-58],rdi
        mov       dword ptr [rbp-50],0A
        xor       r8d,r8d
        mov       [rsp+20],r8d
        lea       r8,[rbp-58]
        mov       rdx,r14
        mov       rcx,r13
        mov       r9d,r15d
-       call      qword ptr [7FFAB5835B90]; System.Text.RegularExpressions.RegexRunner.InitializeForScan(System.Text.RegularExpressions.Regex, System.ReadOnlySpan`1<Char>, Int32, System.Text.RegularExpressions.RegexRunnerMode)
+       call      qword ptr [7FFAB58360B8]; System.Text.RegularExpressions.RegexRunner.InitializeForScan(System.Text.RegularExpressions.Regex, System.ReadOnlySpan`1<Char>, Int32, System.Text.RegularExpressions.RegexRunnerMode)
        mov       rdx,offset MT_System.Text.RegularExpressions.Generated.<RegexGenerator_g>FEB80AEB865F150F0544926597FCC5C24108E1E43797BEF443822401E2DE0F9D6__PhoneNumberFormatRegex_15+RunnerFactory+Runner
        cmp       [r13],rdx
        jne       short M01_L04
        mov       edx,[r13+4C]
        cmp       edx,0A
        jae       short M01_L02
        test      edx,edx
        jne       short M01_L02
        mov       [rbp-58],rdi
        mov       dword ptr [rbp-50],0A
        lea       rdx,[rbp-58]
        mov       rcx,r13
-       call      qword ptr [7FFAB5835C50]; System.Text.RegularExpressions.Generated.<RegexGenerator_g>FEB80AEB865F150F0544926597FCC5C24108E1E43797BEF443822401E2DE0F9D6__PhoneNumberFormatRegex_15+RunnerFactory+Runner.TryMatchAtCurrentPosition(System.ReadOnlySpan`1<Char>)
+       call      qword ptr [7FFAB5836178]; System.Text.RegularExpressions.Generated.<RegexGenerator_g>FEB80AEB865F150F0544926597FCC5C24108E1E43797BEF443822401E2DE0F9D6__PhoneNumberFormatRegex_15+RunnerFactory+Runner.TryMatchAtCurrentPosition(System.ReadOnlySpan`1<Char>)
        test      eax,eax
        je        short M01_L03
 M01_L01:
        call      CORINFO_HELP_RNGCHKFAIL
        int       3
 M01_L06:
        vxorps    xmm0,xmm0,xmm0
        vmovups   [rbp-48],xmm0
        mov       dword ptr [rsp+20],0FFFFFFFF
        lea       rcx,[rbp-48]
        xor       edx,edx
        mov       r8d,0FFFFFFFF
        mov       r9d,0FFFFFFFF
-       call      qword ptr [7FFAB5835DD0]; System.ValueTuple`4[[System.Boolean, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]]..ctor(Boolean, Int32, Int32, Int32)
+       call      qword ptr [7FFAB58362F8]; System.ValueTuple`4[[System.Boolean, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]]..ctor(Boolean, Int32, Int32, Int32)
        movzx     edi,byte ptr [rbp-3C]
 M01_L07:
        lea       rcx,[r14+30]
        mov       rax,rbx
        add       rsp,70
        pop       rbx
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        pop       rbp
        ret
 M01_L09:
-       call      qword ptr [7FFAB543DF38]
+       call      qword ptr [7FFAB541DF38]
        mov       ecx,1B1
-       mov       rdx,7FFAB5642C60
-       call      qword ptr [7FFAB5437798]
+       mov       rdx,7FFAB5622C60
+       call      qword ptr [7FFAB5417798]
        mov       rbx,rax
        mov       ecx,1AD3
-       mov       rdx,7FFAB54F4F28
-       call      qword ptr [7FFAB5437798]
+       mov       rdx,7FFAB54D4F28
+       call      qword ptr [7FFAB5417798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFAB5217840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFAB51F7840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
-       mov       rdx,7FFAB5642C60
-       call      qword ptr [7FFAB5437798]
+       mov       rdx,7FFAB5622C60
+       call      qword ptr [7FFAB5417798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFAB5217840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFAB51F7840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
-       call      qword ptr [7FFAB5A35080]
+       call      qword ptr [7FFAB5906280]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFAB5A35098]
+       call      qword ptr [7FFAB5906298]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
        mov       rcx,[r14+10]
        mov       rax,[rcx]
        mov       rax,[rax+40]
        call      qword ptr [rax+20]
        mov       r13,rax
        jmp       near ptr M01_L00
 M01_L11:
-       call      qword ptr [7FFAB58358A8]
+       call      qword ptr [7FFAB5835DD0]
        mov       rbx,rax
        test      rbx,rbx
        jne       short M01_L12
-       call      qword ptr [7FFAB5AA50E0]
+       call      qword ptr [7FFAB5A245B8]
        mov       rbx,rax
 M01_L12:
        mov       rcx,offset MT_System.ArgumentException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
        mov       ecx,1347
-       mov       rdx,7FFAB54F4458
-       call      qword ptr [7FFAB5437798]
+       mov       rdx,7FFAB54D4458
+       call      qword ptr [7FFAB5417798]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFAB5577F60]
+       call      qword ptr [7FFAB5557F60]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
        sub       rsp,28
        mov       rax,[rbp-70]
        lea       rcx,[rax+30]
        mov       rdx,[rbp-78]
        call      CORINFO_HELP_ASSIGN_REF
        nop
        add       rsp,28
        ret
 ; Total bytes of code 776
 ; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
        push      rsi
        push      rbx
        sub       rsp,28
        mov       rbx,rcx
        mov       rsi,r8
        test      rdx,rdx
        je        short M02_L00
        lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
        mov       [rbx+18],rsi
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M02_L00:
-       call      qword ptr [7FFAB590F060]
+       call      qword ptr [7FFAB5906C88]
        int       3
 ; Total bytes of code 44
 ; DotNetTips.Spargine.Extensions.EnumerableExtensions.FastProcessor[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)
 ; 			collection = collection.ArgumentNotNull();
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 			action = action.ArgumentNotNull();
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 			var span = collection is List<T> list
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 				? CollectionsMarshal.AsSpan(list)
 ; 				                                 
 ; 				: collection.ToArray();
 ; 				                       
 ; 			var itemCount = span.Length;
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 			var resultArray = new T[itemCount];
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 			for (var index = 0; index < itemCount; index++)
 ; 			     ^^^^^^^^^^^^^
 ; 				resultArray[index] = action(span[index]);
 ; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 			return Array.AsReadOnly(resultArray);
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
        push      rbp
        sub       rsp,170
        lea       rbp,[rsp+170]
        xor       eax,eax
        mov       [rbp-0E8],rax
        vxorps    xmm4,xmm4,xmm4
        vmovdqu   ymmword ptr [rbp-0E0],ymm4
        vmovdqu   ymmword ptr [rbp-0C0],ymm4
        vmovdqu   ymmword ptr [rbp-0A0],ymm4
        vmovdqu   ymmword ptr [rbp-80],ymm4
        vmovdqu   ymmword ptr [rbp-60],ymm4
        mov       [rbp-40],rcx
        mov       [rbp+10],rcx
        mov       [rbp+18],rdx
        mov       [rbp+20],r8
        mov       dword ptr [rbp-0D0],3E8
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       rax,[rax+10]
        mov       [rbp-0F0],rax
        cmp       qword ptr [rbp-0F0],0
        je        short M03_L00
        mov       rax,[rbp-0F0]
        mov       [rbp-78],rax
        jmp       short M03_L01
 M03_L00:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5A788F8
+       mov       rdx,7FFAB5B65290
        call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-78],rax
 M03_L01:
-       mov       rax,290BC07FE48
+       mov       rax,2265676FE48
        mov       [rsp+20],rax
        mov       rcx,[rbp-78]
        mov       rdx,[rbp+18]
        xor       r8d,r8d
-       mov       r9,290BC070008
-       call      qword ptr [7FFAB543DF08]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
+       mov       r9,22656760008
+       call      qword ptr [7FFAB541DF08]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
        mov       [rbp+18],rax
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       rax,[rax+18]
        mov       [rbp-0F8],rax
        cmp       qword ptr [rbp-0F8],0
        je        short M03_L02
        mov       rax,[rbp-0F8]
        mov       [rbp-80],rax
        jmp       short M03_L03
 M03_L02:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5A78A30
+       mov       rdx,7FFAB5B653C8
        call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-80],rax
 M03_L03:
-       mov       rax,290BC082240
+       mov       rax,22656772330
        mov       [rsp+20],rax
        mov       rcx,[rbp-80]
        mov       rdx,[rbp+20]
        xor       r8d,r8d
-       mov       r9,290BC070008
-       call      qword ptr [7FFAB543DF08]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
+       mov       r9,22656760008
+       call      qword ptr [7FFAB541DF08]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
        mov       [rbp+20],rax
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       rax,[rax+20]
        mov       [rbp-100],rax
        cmp       qword ptr [rbp-100],0
        je        short M03_L04
        mov       rax,[rbp-100]
        mov       [rbp-88],rax
        jmp       short M03_L05
 M03_L04:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5A78A58
+       mov       rdx,7FFAB5B653F0
        call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-88],rax
 M03_L05:
        mov       rcx,[rbp-88]
        mov       rdx,[rbp+18]
        call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
        mov       [rbp-58],rax
        cmp       qword ptr [rbp-58],0
        jne       near ptr M03_L10
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       [rbp-108],rax
        mov       rax,[rbp-108]
        cmp       qword ptr [rax+8],40
        jle       short M03_L06
        mov       rax,[rbp-108]
        mov       rax,[rax+40]
        mov       [rbp-110],rax
        cmp       qword ptr [rbp-110],0
        je        short M03_L06
        mov       rax,[rbp-110]
        mov       [rbp-0B8],rax
        jmp       short M03_L07
 M03_L06:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5A79128
+       mov       rdx,7FFAB5B658C8
        call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-0B8],rax
 M03_L07:
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       [rbp-118],rax
        mov       rax,[rbp-118]
        cmp       qword ptr [rax+8],48
        jle       short M03_L08
        mov       rax,[rbp-118]
        mov       rax,[rax+48]
        mov       [rbp-120],rax
        cmp       qword ptr [rbp-120],0
        je        short M03_L08
        mov       rax,[rbp-120]
        mov       [rbp-0C0],rax
        jmp       short M03_L09
 M03_L08:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5A79148
+       mov       rdx,7FFAB5B658E8
        call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-0C0],rax
 M03_L09:
        mov       rcx,[rbp-0B8]
        mov       rdx,[rbp+18]
-       call      qword ptr [7FFAB557C7B0]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
+       call      qword ptr [7FFAB555C7B0]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
        mov       [rbp-0D8],rax
        mov       r8,[rbp-0D8]
        lea       rcx,[rbp-0A0]
        mov       rdx,[rbp-0C0]
-       call      qword ptr [7FFAB557DC38]; System.Span`1[[System.__Canon, System.Private.CoreLib]].op_Implicit(System.__Canon[])
+       call      qword ptr [7FFAB555DC38]; System.Span`1[[System.__Canon, System.Private.CoreLib]].op_Implicit(System.__Canon[])
        jmp       short M03_L13
 M03_L10:
-       mov       rcx,7FFAB5A9A7D0
+       mov       rcx,7FFAB5B4C198
        call      CORINFO_HELP_COUNTPROFILE32
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       rax,[rax+28]
        mov       [rbp-128],rax
        cmp       qword ptr [rbp-128],0
        je        short M03_L11
        mov       rax,[rbp-128]
        mov       [rbp-90],rax
        jmp       short M03_L12
 M03_L11:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5A78FA0
+       mov       rdx,7FFAB5B65740
        call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-90],rax
 M03_L12:
        lea       rcx,[rbp-0A0]
        mov       rdx,[rbp-90]
        mov       r8,[rbp-58]
-       call      qword ptr [7FFAB57CFA38]; System.Runtime.InteropServices.CollectionsMarshal.AsSpan[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.List`1<System.__Canon>)
+       call      qword ptr [7FFAB5834348]; System.Runtime.InteropServices.CollectionsMarshal.AsSpan[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.List`1<System.__Canon>)
 M03_L13:
        vmovdqu   xmm0,xmmword ptr [rbp-0A0]
        vmovdqu   xmmword ptr [rbp-50],xmm0
        vmovdqu   xmm0,xmmword ptr [rbp-0A0]
        vmovdqu   xmmword ptr [rbp-50],xmm0
        mov       eax,[rbp-48]
        mov       [rbp-5C],eax
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       [rbp-130],rax
        mov       rax,[rbp-130]
        cmp       qword ptr [rax+8],30
        jle       short M03_L14
        mov       rax,[rbp-130]
        mov       rax,[rax+30]
        mov       [rbp-138],rax
        cmp       qword ptr [rbp-138],0
        je        short M03_L14
        mov       rax,[rbp-138]
        mov       [rbp-0A8],rax
        jmp       short M03_L15
 M03_L14:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5A790B8
+       mov       rdx,7FFAB5B65858
        call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-0A8],rax
 M03_L15:
        movsxd    rdx,dword ptr [rbp-5C]
        mov       rcx,[rbp-0A8]
        call      CORINFO_HELP_NEWARR_1_PTR
        mov       [rbp-68],rax
        xor       eax,eax
        mov       [rbp-6C],eax
        jmp       near ptr M03_L17
 M03_L16:
-       mov       rcx,7FFAB5A9A7D4
+       mov       rcx,7FFAB5B4C19C
        call      CORINFO_HELP_COUNTPROFILE32
        mov       rax,[rbp+20]
        mov       [rbp-0C8],rax
        mov       rcx,[rbp-0C8]
-       mov       rdx,7FFAB5A9A7D8
+       mov       rdx,7FFAB5B4C1A0
        call      CORINFO_HELP_DELEGATEPROFILE32
        mov       rax,[rbp-0C8]
        mov       [rbp-0E0],rax
        mov       rax,[rbp-0E0]
        mov       ecx,[rbp-48]
        cmp       [rbp-6C],ecx
        jae       near ptr M03_L21
        mov       rcx,[rbp-50]
        mov       edx,[rbp-6C]
        mov       rdx,[rcx+rdx*8]
        mov       rcx,[rax+8]
        mov       rax,[rbp-0E0]
        call      qword ptr [rax+18]
        mov       [rbp-0E8],rax
        mov       r8,[rbp-0E8]
        movsxd    rdx,dword ptr [rbp-6C]
        mov       rcx,[rbp-68]
        call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
        mov       eax,[rbp-6C]
        add       eax,1
        jo        near ptr M03_L22
        mov       [rbp-6C],eax
        mov       eax,[rbp-0D0]
        dec       eax
        mov       [rbp-0D0],eax
        cmp       dword ptr [rbp-0D0],0
        jg        short M03_L18
        lea       rcx,[rbp-0D0]
        mov       edx,7A
        call      CORINFO_HELP_PATCHPOINT
 M03_L18:
        mov       eax,[rbp-6C]
        cmp       eax,[rbp-5C]
        jl        near ptr M03_L16
-       mov       rcx,7FFAB5A9A8E0
+       mov       rcx,7FFAB5B4C2A8
        call      CORINFO_HELP_COUNTPROFILE32
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       [rbp-140],rax
        mov       rax,[rbp-140]
        cmp       qword ptr [rax+8],38
        jle       short M03_L19
        mov       rax,[rbp-140]
        mov       rax,[rax+38]
        mov       [rbp-148],rax
        cmp       qword ptr [rbp-148],0
        je        short M03_L19
        mov       rax,[rbp-148]
        mov       [rbp-0B0],rax
        jmp       short M03_L20
 M03_L19:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5A790F0
+       mov       rdx,7FFAB5B65890
        call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-0B0],rax
 M03_L20:
        mov       rcx,[rbp-0B0]
        mov       rdx,[rbp-68]
-       call      qword ptr [7FFAB574D980]; System.Array.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.__Canon[])
+       call      qword ptr [7FFAB572D980]; System.Array.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.__Canon[])
        nop
        add       rsp,170
        pop       rbp
        ret
        call      CORINFO_HELP_OVERFLOW
        int       3
 ; Total bytes of code 1275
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
        je        short M04_L00
        mov       rax,[rbp-20]
        mov       [rbp-10],rax
        jmp       short M04_L01
 M04_L00:
        mov       rcx,[rbp+18]
-       mov       rdx,7FFAB5A793A8
+       mov       rdx,7FFAB5B65B48
        call      System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-10],rax
 M04_L01:
        mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB5A3F270]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
+       call      qword ptr [7FFAB5B54738]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
        mov       [rbp-18],rax
        mov       rcx,[rbp-18]
        lea       r8,[rbp+20]
        mov       rdx,[rbp-10]
        cmp       [rcx],ecx
-       call      qword ptr [7FFAB5A3F228]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
+       call      qword ptr [7FFAB5B546F0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
        nop
        add       rsp,40
        pop       rbp
        ret
 ; Total bytes of code 129
```
**Diff for ModifyCollection_Loop_ForComparison method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.ModifyCollection_Loop_ForComparison()
        push      rbp
        sub       rsp,0D0
        lea       rbp,[rsp+0D0]
        xor       eax,eax
        mov       [rbp-0A8],rax
        vxorps    xmm4,xmm4,xmm4
        vmovdqu   ymmword ptr [rbp-0A0],ymm4
        vmovdqu   ymmword ptr [rbp-80],ymm4
        vmovdqu   ymmword ptr [rbp-60],ymm4
        mov       [rbp-40],rax
        mov       [rbp+10],rcx
        mov       dword ptr [rbp-88],3E8
        mov       rcx,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
        mov       [rbp-58],rax
        mov       rax,[rbp+10]
        mov       rax,[rax+2F0]
        mov       [rbp-60],rax
        mov       rcx,[rbp-58]
        call      qword ptr [7FFAB542DBA8]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]]..ctor()
        mov       rax,[rbp-58]
        mov       [rbp-40],rax
        mov       rax,[rbp-60]
        mov       [rbp-68],rax
        mov       rcx,[rbp-68]
-       mov       rdx,7FFAB5A09F08
+       mov       rdx,7FFAB5B55618
        call      CORINFO_HELP_CLASSPROFILE32
        mov       rax,[rbp-68]
        mov       [rbp-90],rax
        mov       rcx,[rbp-90]
-       mov       r11,7FFAB5150FF0
+       mov       r11,7FFAB5151630
        call      qword ptr [r11]
        mov       [rbp-48],rax
        jmp       short M00_L01
 M00_L00:
-       mov       rcx,7FFAB5A0A010
+       mov       rcx,7FFAB5B55720
        call      CORINFO_HELP_COUNTPROFILE32
        mov       rax,[rbp-48]
        mov       [rbp-70],rax
        mov       rcx,[rbp-70]
-       mov       rdx,7FFAB5A0A018
+       mov       rdx,7FFAB5B55728
        call      CORINFO_HELP_CLASSPROFILE32
        mov       rax,[rbp-70]
        mov       [rbp-98],rax
        mov       rcx,[rbp-98]
-       mov       r11,7FFAB5151000
+       mov       r11,7FFAB5151640
        call      qword ptr [r11]
        mov       [rbp-50],rax
        mov       rcx,[rbp-50]
-       mov       rdx,21CE7CA21A8
+       mov       rdx,22E1FC22330
        cmp       [rcx],ecx
-       call      qword ptr [7FFAB5836238]; DotNetTips.Spargine.Tester.Models.RefTypes.Person.set_Phone(System.String)
+       call      qword ptr [7FFAB5846928]; DotNetTips.Spargine.Tester.Models.RefTypes.Person.set_Phone(System.String)
        mov       rcx,[rbp-40]
        mov       rdx,[rbp-50]
        cmp       [rcx],ecx
        call      qword ptr [7FFAB52F3598]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].Add(System.__Canon)
        mov       eax,[rbp-88]
        dec       eax
        mov       [rbp-88],eax
        cmp       dword ptr [rbp-88],0
        jg        short M00_L02
        lea       rcx,[rbp-88]
        mov       edx,2D
        call      CORINFO_HELP_PATCHPOINT
 M00_L02:
        mov       rax,[rbp-48]
        mov       [rbp-78],rax
        mov       rcx,[rbp-78]
-       mov       rdx,7FFAB5A0A120
+       mov       rdx,7FFAB5B55830
        call      CORINFO_HELP_CLASSPROFILE32
        mov       rax,[rbp-78]
        mov       [rbp-0A0],rax
        mov       rcx,[rbp-0A0]
-       mov       r11,7FFAB5150FF8
+       mov       r11,7FFAB5151638
        call      qword ptr [r11]
        test      eax,eax
        jne       near ptr M00_L00
        call      M00_L03
        nop
-       mov       rcx,7FFAB5A0A33C
+       mov       rcx,7FFAB5B55A4C
        call      CORINFO_HELP_COUNTPROFILE32
        mov       rcx,[rbp+10]
        mov       r8,[rbp-40]
-       mov       rdx,7FFAB5A09E58
-       call      qword ptr [7FFAB59D6550]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
+       mov       rdx,7FFAB5B55568
+       call      qword ptr [7FFAB5B64090]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
        nop
        add       rsp,0D0
        pop       rbp
        ret
 M00_L03:
        sub       rsp,28
        cmp       qword ptr [rbp-48],0
        je        short M00_L04
-       mov       rcx,7FFAB5A0A228
+       mov       rcx,7FFAB5B55938
        call      CORINFO_HELP_COUNTPROFILE32
        mov       rax,[rbp-48]
        mov       [rbp-80],rax
        mov       rcx,[rbp-80]
-       mov       rdx,7FFAB5A0A230
+       mov       rdx,7FFAB5B55940
        call      CORINFO_HELP_CLASSPROFILE32
        mov       rax,[rbp-80]
        mov       [rbp-0A8],rax
        mov       rcx,[rbp-0A8]
-       mov       r11,7FFAB5151008
+       mov       r11,7FFAB5151648
        call      qword ptr [r11]
 M00_L04:
-       mov       rcx,7FFAB5A0A338
+       mov       rcx,7FFAB5B55A48
        call      CORINFO_HELP_COUNTPROFILE32
        nop
        add       rsp,28
        ret
 ; Total bytes of code 562
 ; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]]..ctor()
        push      rbx
        sub       rsp,30
        mov       [rsp+28],rcx
        mov       rbx,rcx
        mov       rcx,[rbx]
        mov       rdx,[rcx+30]
        mov       rdx,[rdx]
-       mov       rdx,[rdx+90]
+       mov       rdx,[rdx+58]
        test      rdx,rdx
        je        short M01_L01
 M01_L00:
        mov       rcx,rdx
        call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
        mov       rdx,[rax]
        lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
        nop
        add       rsp,30
        pop       rbx
        ret
 M01_L01:
-       mov       rdx,7FFAB5A78BB8
+       mov       rdx,7FFAB59465C8
        call      qword ptr [7FFAB520C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
        mov       rdx,rax
        jmp       short M01_L00
-; Total bytes of code 83
+; Total bytes of code 80
 ; DotNetTips.Spargine.Tester.Models.RefTypes.Person.set_Phone(System.String)
 ; 			var safeValue = value ?? string.Empty;
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 			if (this._phone.FastEquals(safeValue))
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 			if (safeValue.HasValue(0, 50) is false)
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 				ExceptionThrower.ThrowArgumentOutOfRangeException(Resources.ErrorMessagePhoneNumberIsLimitedToCharacters, nameof(this.Phone));
 ; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 			if (safeValue.Length > 0 && !RegexProcessor.HasPhoneNumberFormat(safeValue))
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 				ExceptionThrower.ThrowArgumentException(Resources.ErrorPhoneNumberInvalid, nameof(this.Phone));
 ; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 ; 			this._phone = safeValue;
 ; 			^^^^^^^^^^^^^^^^^^^^^^^^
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
        vxorps    xmm4,xmm4,xmm4
        vmovdqu   ymmword ptr [rbp-80],ymm4
        vmovdqu   ymmword ptr [rbp-60],ymm4
        xor       eax,eax
        mov       [rbp-40],rax
        mov       rbx,rcx
-       mov       rcx,21CE7C90008
+       mov       rcx,22E1FC10008
        test      rdx,rdx
        cmove     rdx,rcx
        mov       rsi,rdx
        mov       rcx,[rbx+38]
        test      rcx,rcx
        je        near ptr M02_L20
        cmp       rcx,rsi
        je        near ptr M02_L19
        lea       rdx,[rcx+0C]
        mov       ecx,[rcx+8]
        lea       r8,[rsi+0C]
        mov       edi,[rsi+8]
        mov       eax,edi
        mov       [rbp-70],rdx
        mov       [rbp-68],ecx
        mov       [rbp-80],r8
        mov       [rbp-78],eax
        lea       rcx,[rbp-70]
        lea       rdx,[rbp-80]
        mov       r8d,4
        call      qword ptr [7FFAB5564EE8]; System.MemoryExtensions.Equals(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.StringComparison)
        test      eax,eax
        jne       near ptr M02_L19
        xor       ecx,ecx
        mov       [rbp-40],rcx
        mov       [rbp-40],rcx
        mov       ecx,edi
        cmp       ecx,32
        jg        near ptr M02_L21
        test      edi,edi
        jle       near ptr M02_L18
-       mov       rcx,1DC52C01E80
+       mov       rcx,1ED8AC01E98
        mov       r14,[rcx]
        lea       r15,[rsi+0C]
        movzx     ecx,word ptr [r15]
        cmp       ecx,100
        jge       near ptr M02_L23
        mov       rax,7FFAEC776C20
        test      byte ptr [rax+rcx],80
        jne       near ptr M02_L25
        xor       ecx,ecx
        test      byte ptr [r14+40],40
        mov       r13d,ecx
        cmovne    r13d,edi
        mov       [rbp-88],r14
        lea       rcx,[r14+30]
        xor       eax,eax
        mov       r12,rax
        xchg      r12,[rcx]
        test      r12,r12
        je        near ptr M02_L26
 M02_L02:
        mov       [rbp-90],r12
        mov       rdx,[r14+48]
        mov       rcx,r12
        cmp       [rcx],ecx
-       call      qword ptr [7FFAB5835DB8]; System.Text.RegularExpressions.RegexRunner.InitializeTimeout(System.TimeSpan)
+       call      qword ptr [7FFAB58464A8]; System.Text.RegularExpressions.RegexRunner.InitializeTimeout(System.TimeSpan)
        xor       ecx,ecx
        mov       [r12+60],ecx
        lea       rcx,[r12+30]
        mov       rdx,r14
        call      CORINFO_HELP_ASSIGN_REF
        mov       [r12+48],r13d
        xor       ecx,ecx
        mov       [r12+40],ecx
        mov       [r12+44],edi
        mov       [r12+4C],r13d
        mov       r14,[r12+28]
        test      r14,r14
        je        near ptr M02_L08
        mov       rdx,[r12+8]
        lea       rcx,[r14+8]
        call      CORINFO_HELP_ASSIGN_REF
        xor       ecx,ecx
        mov       [r14+34],ecx
        mov       [r14+5C],edi
        mov       rcx,[r14+50]
        xor       eax,eax
        cmp       dword ptr [rcx+8],0
        jle       short M02_L04
        mov       r14,[rbp-90]
        mov       rcx,[r14+20]
        test      rcx,rcx
        je        near ptr M02_L11
        mov       rax,[r14+10]
        mov       eax,[rax+8]
        mov       [r14+50],eax
        mov       rax,[r14+18]
        mov       eax,[rax+8]
        mov       [r14+54],eax
        mov       ecx,[rcx+8]
        mov       [r14+58],ecx
 M02_L06:
        mov       rdx,offset MT_System.Text.RegularExpressions.Generated.<RegexGenerator_g>FEB80AEB865F150F0544926597FCC5C24108E1E43797BEF443822401E2DE0F9D6__PhoneNumberFormatRegex_15+RunnerFactory+Runner
        cmp       [r14],rdx
        jne       near ptr M02_L14
        mov       edx,[r14+4C]
        cmp       edx,edi
        jae       near ptr M02_L12
        test      edx,edx
        jne       near ptr M02_L12
        mov       [rbp-70],r15
        mov       [rbp-68],edi
        lea       rdx,[rbp-70]
        mov       rcx,r14
-       call      qword ptr [7FFAB5835E90]; System.Text.RegularExpressions.Generated.<RegexGenerator_g>FEB80AEB865F150F0544926597FCC5C24108E1E43797BEF443822401E2DE0F9D6__PhoneNumberFormatRegex_15+RunnerFactory+Runner.TryMatchAtCurrentPosition(System.ReadOnlySpan`1<Char>)
+       call      qword ptr [7FFAB5846580]; System.Text.RegularExpressions.Generated.<RegexGenerator_g>FEB80AEB865F150F0544926597FCC5C24108E1E43797BEF443822401E2DE0F9D6__PhoneNumberFormatRegex_15+RunnerFactory+Runner.TryMatchAtCurrentPosition(System.ReadOnlySpan`1<Char>)
        test      eax,eax
        je        near ptr M02_L13
 M02_L07:
        mov       rcx,[r14+28]
        mov       rcx,[rcx+50]
        cmp       dword ptr [rcx+8],0
        jbe       near ptr M02_L15
        cmp       dword ptr [rcx+10],0
        jle       near ptr M02_L16
        mov       edi,1
        jmp       near ptr M02_L17
 M02_L08:
        mov       rcx,[r12+30]
        mov       r14,[rcx+18]
        test      r14,r14
        je        short M02_L09
        mov       rcx,offset MT_System.Text.RegularExpressions.MatchSparse
        call      CORINFO_HELP_NEWSFAST
        mov       r13,rax
        mov       rdx,[r12+30]
        mov       [rsp+20],edi
        mov       r8,[r12+30]
        mov       r8d,[r8+44]
        mov       r9,[r12+8]
        mov       rcx,r13
-       call      qword ptr [7FFAB5835E30]; System.Text.RegularExpressions.Match..ctor(System.Text.RegularExpressions.Regex, Int32, System.String, Int32)
+       call      qword ptr [7FFAB5846520]; System.Text.RegularExpressions.Match..ctor(System.Text.RegularExpressions.Regex, Int32, System.String, Int32)
        lea       rcx,[r13+68]
        mov       rdx,r14
        call      CORINFO_HELP_ASSIGN_REF
        jmp       short M02_L10
 M02_L09:
        mov       rcx,offset MT_System.Text.RegularExpressions.Match
        call      CORINFO_HELP_NEWSFAST
        mov       r13,rax
        mov       [rsp+20],edi
        mov       r8,[r12+30]
        mov       r8d,[r8+44]
        mov       rdx,[r12+30]
        mov       r9,[r12+8]
        mov       rcx,r13
-       call      qword ptr [7FFAB5835E30]; System.Text.RegularExpressions.Match..ctor(System.Text.RegularExpressions.Regex, Int32, System.String, Int32)
+       call      qword ptr [7FFAB5846520]; System.Text.RegularExpressions.Match..ctor(System.Text.RegularExpressions.Regex, Int32, System.String, Int32)
 M02_L10:
        lea       rcx,[r12+28]
        mov       rdx,r13
        call      CORINFO_HELP_RNGCHKFAIL
        int       3
 M02_L16:
        vxorps    xmm0,xmm0,xmm0
        vmovups   [rbp-60],xmm0
        mov       dword ptr [rsp+20],0FFFFFFFF
        lea       rcx,[rbp-60]
        xor       edx,edx
        mov       r8d,0FFFFFFFF
        mov       r9d,0FFFFFFFF
-       call      qword ptr [7FFAB5836010]; System.ValueTuple`4[[System.Boolean, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]]..ctor(Boolean, Int32, Int32, Int32)
+       call      qword ptr [7FFAB5846700]; System.ValueTuple`4[[System.Boolean, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]]..ctor(Boolean, Int32, Int32, Int32)
        movzx     edi,byte ptr [rbp-54]
 M02_L17:
        mov       rax,[rbp-88]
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
 M02_L20:
        call      qword ptr [7FFAB542DF38]
        mov       ecx,1B1
        mov       rdx,7FFAB5632C60
        call      qword ptr [7FFAB5427798]
        mov       rbx,rax
        mov       ecx,1AD3
        mov       rdx,7FFAB54E4F28
        call      qword ptr [7FFAB5427798]
        mov       rdx,rax
        mov       rcx,rbx
        call      qword ptr [7FFAB5207840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
        mov       rdx,7FFAB5632C60
        call      qword ptr [7FFAB5427798]
        mov       rdx,rax
        mov       rcx,rbx
        call      qword ptr [7FFAB5207840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
-       call      qword ptr [7FFAB5AA6CD0]
+       call      qword ptr [7FFAB5915F50]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFAB59DF708]
+       call      qword ptr [7FFAB5915F68]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
 M02_L21:
-       call      qword ptr [7FFAB5835AB8]
+       call      qword ptr [7FFAB58461A8]
        mov       r14,rax
        test      r14,r14
        jne       short M02_L22
-       call      qword ptr [7FFAB5AA6CE8]
+       call      qword ptr [7FFAB5915F80]
        mov       r14,rax
 M02_L22:
        mov       rcx,offset MT_System.ArgumentOutOfRangeException
        call      CORINFO_HELP_NEWSFAST
        mov       rbx,rax
        mov       rcx,rbx
        mov       r8,r14
-       mov       rdx,21CE7CA0030
+       mov       rdx,22E1FC20030
        call      qword ptr [7FFAB542DCB0]
        mov       rcx,rbx
        call      CORINFO_HELP_THROW
        int       3
 M02_L23:
-       call      qword ptr [7FFAB5AA4018]
+       call      qword ptr [7FFAB5917810]
        test      eax,eax
        jne       short M02_L25
        jmp       near ptr M02_L00
 M02_L24:
-       call      qword ptr [7FFAB5AA4018]
+       call      qword ptr [7FFAB5917810]
        test      eax,eax
        je        near ptr M02_L01
 M02_L25:
        mov       rcx,[r14+10]
        mov       rax,[rcx]
        mov       rax,[rax+40]
        call      qword ptr [rax+20]
        mov       r12,rax
        jmp       near ptr M02_L02
 M02_L27:
-       call      qword ptr [7FFAB5835AE8]
+       call      qword ptr [7FFAB58461D8]
        mov       rbx,rax
        test      rbx,rbx
        jne       short M02_L28
-       call      qword ptr [7FFAB5B75C50]
+       call      qword ptr [7FFAB5A34600]
        mov       rbx,rax
 M02_L28:
        mov       rcx,offset MT_System.ArgumentException
        mov       rdx,r8
        add       rsp,28
        jmp       qword ptr [7FFAB537E3D0]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].AddWithResize(System.__Canon)
 ; Total bytes of code 59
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
        je        short M04_L00
        mov       rax,[rbp-20]
        mov       [rbp-10],rax
        jmp       short M04_L01
 M04_L00:
        mov       rcx,[rbp+18]
-       mov       rdx,7FFAB59F92D0
+       mov       rdx,7FFAB5B71420
        call      qword ptr [7FFAB5427B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-10],rax
 M04_L01:
        mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB59D65E0]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
+       call      qword ptr [7FFAB5B64120]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
        mov       [rbp-18],rax
        mov       rcx,[rbp-18]
        lea       r8,[rbp+20]
        mov       rdx,[rbp-10]
        cmp       [rcx],ecx
-       call      qword ptr [7FFAB59D6598]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
+       call      qword ptr [7FFAB5B640D8]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
        nop
        add       rsp,40
        pop       rbp
        ret
 ; Total bytes of code 130
```
**Diff for AddDistinct method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddDistinct()
        push      rbp
-       sub       rsp,30
-       lea       rbp,[rsp+30]
+       push      r15
+       push      r14
+       push      r13
+       push      r12
+       push      rdi
+       push      rsi
+       push      rbx
+       sub       rsp,78
+       lea       rbp,[rsp+0B0]
        xor       eax,eax
-       mov       [rbp-8],rax
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rdx,[rax+2F0]
-       mov       rax,[rbp+10]
-       mov       r8,[rax+2F8]
-       mov       rcx,7FFAB5A13658
-       call      qword ptr [7FFAB59C7E10]; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddDistinct[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Collections.Generic.IEnumerable`1<System.__Canon>)
-       mov       [rbp-8],rax
-       mov       rcx,[rbp+10]
-       mov       r8,[rbp-8]
-       mov       rdx,7FFAB5A13770
-       call      qword ptr [7FFAB59C7E40]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       nop
-       add       rsp,30
-       pop       rbp
-       ret
-; Total bytes of code 93
-; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddDistinct[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Collections.Generic.IEnumerable`1<System.__Canon>)
-; 			if (collection is null)
-; 			^^^^^^^^^^^^^^^^^^^^^^^
-; 				return [];
-; 				^^^^^^^^^^
-; 			if (items is null)
-; 			^^^^^^^^^^^^^^^^^^
-; 				return collection;
-; 				^^^^^^^^^^^^^^^^^^
-; 			var itemsList = items as ICollection<T> ?? [.. items];
-; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
-; 			if (itemsList.Count == 0)
-; 			^^^^^^^^^^^^^^^^^^^^^^^^^
-; 				return collection;
-; 				^^^^^^^^^^^^^^^^^^
-; 			var hashSet = new HashSet<T>(collection);
-; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
-; 			_ = hashSet.AddRange(itemsList);
-; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
-       push      rbp
-       sub       rsp,0E0
-       lea       rbp,[rsp+0E0]
-       vxorps    xmm4,xmm4,xmm4
-       vmovdqu   ymmword ptr [rbp-70],ymm4
-       vmovdqu   ymmword ptr [rbp-50],ymm4
-       vmovdqu   ymmword ptr [rbp-30],ymm4
+       mov       [rbp-50],rax
+       mov       rbx,rcx
+       mov       rsi,[rbx+2F0]
+       mov       rdi,[rbx+2F8]
+       test      rsi,rsi
+       je        near ptr M00_L60
+       test      rdi,rdi
+       je        near ptr M00_L61
+       mov       rdx,rdi
+       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
+       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
+       mov       r14,rax
+       test      r14,r14
+       je        near ptr M00_L62
+M00_L00:
+       mov       rcx,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
+       cmp       [r14],rcx
+       jne       near ptr M00_L63
+       mov       edi,[r14+10]
+M00_L01:
+       test      edi,edi
+       je        near ptr M00_L61
+       mov       rcx,offset MT_System.Collections.Generic.HashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
+       call      CORINFO_HELP_NEWSFAST
+       mov       rdi,rax
+       mov       rcx,2691EC02AD0
+       mov       rdx,[rcx]
+       lea       rcx,[rdi+18]
+       call      CORINFO_HELP_ASSIGN_REF
+       mov       rdx,rsi
+       mov       rcx,offset MT_System.Collections.Generic.HashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
+       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
+       mov       r15,rax
+       test      r15,r15
+       jne       near ptr M00_L64
+M00_L02:
+       mov       rdx,rsi
+       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
+       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
+       test      rax,rax
+       je        near ptr M00_L04
+       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
+       cmp       [rax],rcx
+       jne       near ptr M00_L65
+       mov       ecx,[rax+8]
+M00_L03:
+       test      ecx,ecx
+       jle       short M00_L04
+       call      qword ptr [7FFAB51E5A88]; System.Collections.HashHelpers.GetPrime(Int32)
+       mov       r15d,eax
+       movsxd    rdx,r15d
+       mov       rcx,offset MT_System.Int32[]
+       call      CORINFO_HELP_NEWARR_1_VC
+       mov       r13,rax
+       movsxd    rdx,r15d
+       mov       rcx,offset MT_System.Collections.Generic.HashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Entry[]
+       call      CORINFO_HELP_NEWARR_1_VC
+       mov       r12,rax
+       mov       dword ptr [rdi+2C],0FFFFFFFF
+       lea       rcx,[rdi+8]
+       mov       rdx,r13
+       call      CORINFO_HELP_ASSIGN_REF
+       lea       rcx,[rdi+10]
+       mov       rdx,r12
+       call      CORINFO_HELP_ASSIGN_REF
+       mov       rax,0FFFFFFFFFFFFFFFF
+       mov       ecx,r15d
+       xor       edx,edx
+       div       rcx
+       inc       rax
+       mov       [rdi+20],rax
+M00_L04:
+       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
+       cmp       [rsi],rcx
+       jne       near ptr M00_L67
+       mov       r15d,[rsi+8]
+       test      r15d,r15d
+       jne       near ptr M00_L59
+       test      byte ptr [7FFAB59AC2B0],1
+       je        near ptr M00_L66
+M00_L05:
+       mov       rcx,2691EC02C00
+       mov       r13,[rcx]
+M00_L06:
+       mov       [rbp-58],r13
+M00_L07:
+       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
+       mov       r13,[rbp-58]
+       cmp       [r13],rcx
+       jne       near ptr M00_L27
+       mov       ecx,[r13+8]
+       inc       ecx
+       cmp       ecx,[r13+0C]
+       jae       near ptr M00_L18
+       mov       [r13+8],ecx
+       mov       ecx,[r13+8]
+       cmp       ecx,[r13+0C]
+       jae       near ptr M00_L28
+       mov       r11,[r13+10]
+       cmp       ecx,[r11+8]
+       jae       near ptr M00_L30
+       mov       rsi,[r11+rcx*8+10]
+M00_L08:
+       cmp       qword ptr [rdi+8],0
+       je        near ptr M00_L20
+M00_L09:
+       mov       r15,[rdi+10]
+       mov       r12,[rdi+18]
        xor       eax,eax
-       mov       [rbp-10],rax
-       mov       [rbp-8],rcx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       cmp       qword ptr [rbp+18],0
-       jne       short M01_L02
-       mov       rcx,7FFAB5B4E380
-       call      CORINFO_HELP_COUNTPROFILE32
-       mov       rax,[rbp+10]
-       mov       rax,[rax+18]
-       mov       [rbp-78],rax
+       mov       [rbp-3C],eax
+       test      rsi,rsi
+       je        near ptr M00_L21
+       mov       rcx,offset MT_System.Collections.Generic.GenericEqualityComparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
+       cmp       [r12],rcx
+       jne       near ptr M00_L22
+       mov       rdx,[rsi+28]
+       test      rdx,rdx
+       je        short M00_L10
+       mov       rcx,2691EC00068
+       mov       rcx,[rcx]
+       mov       r8,[rcx]
+       mov       r8,[r8+48]
+       call      qword ptr [r8+18]
+       mov       ecx,eax
+       jmp       short M00_L11
+M00_L10:
+       xor       ecx,ecx
+M00_L11:
+       mov       r10d,ecx
+M00_L12:
+       mov       [rbp-40],r10d
+       mov       rdx,[rdi+8]
+       mov       ecx,r10d
+       imul      rcx,[rdi+20]
+       shr       rcx,20
+       inc       rcx
+       mov       r8d,[rdx+8]
+       mov       r11d,r8d
+       imul      rcx,r11
+       shr       rcx,20
+       cmp       ecx,r8d
+       jae       near ptr M00_L30
+       mov       ecx,ecx
+       lea       r9,[rdx+rcx*4+10]
+       mov       [rbp-68],r9
+       mov       r11d,[r9]
+       dec       r11d
+       jns       near ptr M00_L16
+M00_L13:
+       cmp       dword ptr [rdi+30],0
+       jg        near ptr M00_L24
+       mov       edx,[rdi+28]
+       mov       [rbp-44],edx
+       cmp       [r15+8],edx
+       je        near ptr M00_L25
+M00_L14:
+       mov       edx,[rbp-44]
+       mov       r15d,edx
+       lea       ecx,[r15+1]
+       mov       [rdi+28],ecx
+       mov       rcx,[rdi+10]
+       mov       r8,rcx
+M00_L15:
+       cmp       r15d,[r8+8]
+       jae       near ptr M00_L30
+       mov       ecx,r15d
+       shl       rcx,4
+       mov       [rbp-60],r8
+       lea       rcx,[r8+rcx+10]
+       mov       [rcx+8],r10d
+       mov       r9,[rbp-68]
+       mov       edx,[r9]
+       dec       edx
+       mov       [rcx+0C],edx
+       mov       rdx,rsi
+       call      CORINFO_HELP_ASSIGN_REF
+       inc       r15d
+       mov       rdx,[rbp-68]
+       mov       [rdx],r15d
+       inc       dword ptr [rdi+34]
+       cmp       dword ptr [rbp-3C],64
+       jbe       near ptr M00_L07
+       jmp       near ptr M00_L26
+M00_L16:
+       cmp       r11d,[r15+8]
+       jae       near ptr M00_L30
+       mov       edx,r11d
+       shl       rdx,4
+       lea       r11,[r15+rdx+10]
+       mov       [rbp-70],r11
+       cmp       [r11+8],r10d
+       je        short M00_L23
+M00_L17:
+       mov       r11d,[r11+0C]
+       mov       eax,[rbp-3C]
+       inc       eax
+       mov       [rbp-3C],eax
+       cmp       [r15+8],eax
+       jb        near ptr M00_L29
+       test      r11d,r11d
+       mov       r10d,[rbp-40]
+       jge       short M00_L16
+       jmp       near ptr M00_L13
+M00_L18:
+       mov       eax,[r13+0C]
+       mov       [r13+8],eax
+       jmp       near ptr M00_L31
+M00_L19:
+       mov       rcx,r13
+       mov       r11,7FFAB5131518
+       call      qword ptr [r11]
+       mov       rsi,rax
+       jmp       near ptr M00_L08
+M00_L20:
+       mov       rcx,rdi
+       xor       edx,edx
+       call      qword ptr [7FFAB51EE8C8]; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]].Initialize(Int32)
+       jmp       near ptr M00_L09
+M00_L21:
+       xor       r10d,r10d
+       jmp       near ptr M00_L12
+M00_L22:
+       mov       rcx,r12
+       mov       rdx,rsi
+       mov       r11,7FFAB5131528
+       call      qword ptr [r11]
+       mov       ecx,eax
+       jmp       near ptr M00_L11
+M00_L23:
+       mov       rdx,[r11]
+       mov       rcx,r12
+       mov       r8,rsi
+       mov       r11,7FFAB5131530
+       call      qword ptr [r11]
+       test      eax,eax
+       mov       r11,[rbp-70]
+       jne       near ptr M00_L07
+       jmp       near ptr M00_L17
+M00_L24:
+       mov       ecx,[rdi+2C]
+       mov       r8d,ecx
+       dec       dword ptr [rdi+30]
+       mov       ecx,[rdi+2C]
+       cmp       ecx,[r15+8]
+       jae       near ptr M00_L30
+       shl       rcx,4
+       mov       ecx,[r15+rcx+1C]
+       neg       ecx
+       add       ecx,0FFFFFFFD
+       mov       [rdi+2C],ecx
+       mov       eax,r8d
+       mov       r8,r15
+       mov       r15d,eax
+       jmp       near ptr M00_L15
+M00_L25:
+       mov       ecx,[rdi+28]
+       call      qword ptr [7FFAB5355020]; System.Collections.HashHelpers.ExpandPrime(Int32)
+       mov       edx,eax
+       mov       rcx,rdi
+       xor       r8d,r8d
+       call      qword ptr [7FFAB554DB78]; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]].Resize(Int32, Boolean)
+       mov       rcx,[rdi+8]
+       mov       r15d,[rbp-40]
+       mov       edx,r15d
+       imul      rdx,[rdi+20]
+       shr       rdx,20
+       inc       rdx
+       mov       eax,[rcx+8]
+       imul      rdx,rax
+       shr       rdx,20
+       cmp       edx,[rcx+8]
+       jae       near ptr M00_L30
+       mov       edx,edx
+       lea       r9,[rcx+rdx*4+10]
+       mov       rax,r9
+       mov       [rbp-68],rax
+       mov       r10d,r15d
+       jmp       near ptr M00_L14
+M00_L26:
+       mov       r15,[rbp-60]
+       mov       rdx,r12
+       mov       rcx,offset MT_System.Collections.Generic.NonRandomizedStringEqualityComparer
+       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
+       test      rax,rax
+       je        near ptr M00_L07
+       mov       edx,[r15+8]
+       mov       rcx,rdi
+       mov       r8d,1
+       call      qword ptr [7FFAB554DB78]; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]].Resize(Int32, Boolean)
+       mov       rcx,rdi
+       mov       rdx,rsi
+       call      qword ptr [7FFAB51EE988]; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]].FindItemIndex(System.__Canon)
+       jmp       near ptr M00_L07
+M00_L27:
+       mov       rcx,r13
+       mov       r11,7FFAB5131510
+       call      qword ptr [r11]
+       test      eax,eax
+       jne       near ptr M00_L19
+       jmp       near ptr M00_L68
+M00_L28:
+       call      qword ptr [7FFAB59CC558]
+       int       3
+M00_L29:
+       call      qword ptr [7FFAB5407A08]
+       int       3
+M00_L30:
+       call      CORINFO_HELP_RNGCHKFAIL
+       int       3
+M00_L31:
+       mov       ecx,[rdi+28]
+       test      ecx,ecx
+       jle       short M00_L32
+       mov       rax,[rdi+10]
+       mov       eax,[rax+8]
+       xor       edx,edx
+       div       ecx
+       cmp       eax,3
+       jg        near ptr M00_L69
+M00_L32:
+       mov       rcx,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
+       cmp       [r14],rcx
+       jne       near ptr M00_L71
+       cmp       dword ptr [r14+10],0
+       je        near ptr M00_L70
+       mov       rcx,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
+       call      CORINFO_HELP_NEWSFAST
+       mov       r13,rax
+       mov       esi,[r14+14]
+       lea       rcx,[r13+8]
+       mov       rdx,r14
+       call      CORINFO_HELP_ASSIGN_REF
+       xor       ecx,ecx
+       mov       [r13+10],rcx
+       mov       [r13+18],esi
+       mov       [r13+1C],ecx
+M00_L33:
+       mov       [rbp-78],r13
+M00_L34:
+       mov       rdx,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
+       mov       rcx,[rbp-78]
+       cmp       [rcx],rdx
+       jne       near ptr M00_L54
+       mov       rdx,[rcx]
+       add       rcx,8
+       call      qword ptr [7FFAB54044E0]; System.Collections.Generic.List`1+Enumerator[[System.__Canon, System.Private.CoreLib]].MoveNext()
+M00_L35:
+       test      eax,eax
+       je        near ptr M00_L57
+       mov       rcx,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
        mov       rax,[rbp-78]
-       cmp       qword ptr [rax+8],38
-       jle       short M01_L00
+       cmp       [rax],rcx
+       jne       near ptr M00_L46
+       mov       rsi,[rax+10]
+M00_L36:
+       cmp       qword ptr [rdi+8],0
+       je        near ptr M00_L47
+M00_L37:
+       mov       r14,[rdi+10]
+       mov       r15,[rdi+18]
+       xor       r13d,r13d
+       test      rsi,rsi
+       je        near ptr M00_L48
+       mov       rcx,offset MT_System.Collections.Generic.GenericEqualityComparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
+       cmp       [r15],rcx
+       jne       near ptr M00_L49
+       mov       rdx,[rsi+28]
+       test      rdx,rdx
+       je        short M00_L38
+       mov       rcx,2691EC00068
+       mov       rcx,[rcx]
+       mov       r8,[rcx]
+       mov       r8,[r8+48]
+       call      qword ptr [r8+18]
+       mov       ecx,eax
        mov       rax,[rbp-78]
-       mov       rax,[rax+38]
-       mov       [rbp-80],rax
-       cmp       qword ptr [rbp-80],0
-       je        short M01_L00
-       mov       rax,[rbp-80]
-       mov       [rbp-60],rax
-       jmp       short M01_L01
-M01_L00:
-       mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59F7930
-       call      qword ptr [7FFAB540C3F0]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-60],rax
-M01_L01:
-       mov       rcx,[rbp-60]
-       call      qword ptr [7FFAB557D350]; System.Array.Empty[[System.__Canon, System.Private.CoreLib]]()
+       jmp       short M00_L39
+M00_L38:
+       xor       ecx,ecx
+M00_L39:
+       mov       r12d,ecx
+M00_L40:
+       mov       rdx,[rdi+8]
+       mov       ecx,r12d
+       imul      rcx,[rdi+20]
+       shr       rcx,20
+       inc       rcx
+       mov       r8d,[rdx+8]
+       imul      rcx,r8
+       shr       rcx,20
+       cmp       ecx,[rdx+8]
+       jae       near ptr M00_L56
+       mov       ecx,ecx
+       lea       r10,[rdx+rcx*4+10]
+       mov       [rbp-88],r10
+       mov       r9d,[r10]
+       dec       r9d
+       jns       near ptr M00_L44
+M00_L41:
+       cmp       dword ptr [rdi+30],0
+       jg        near ptr M00_L51
+       mov       edx,[rdi+28]
+       mov       [rbp-48],edx
+       cmp       [r14+8],edx
+       je        near ptr M00_L52
+M00_L42:
+       mov       edx,[rbp-48]
+       mov       r14d,edx
+       lea       ecx,[r14+1]
+       mov       [rdi+28],ecx
+       mov       rcx,[rdi+10]
+       mov       r8,rcx
+M00_L43:
+       cmp       r14d,[r8+8]
+       jae       near ptr M00_L56
+       mov       ecx,r14d
+       shl       rcx,4
+       mov       [rbp-80],r8
+       lea       rcx,[r8+rcx+10]
+       mov       [rcx+8],r12d
+       mov       r10,[rbp-88]
+       mov       edx,[r10]
+       dec       edx
+       mov       [rcx+0C],edx
+       mov       rdx,rsi
+       call      CORINFO_HELP_ASSIGN_REF
+       inc       r14d
+       mov       r12,[rbp-88]
+       mov       [r12],r14d
+       inc       dword ptr [rdi+34]
+       cmp       r13d,64
+       jbe       near ptr M00_L34
+       jmp       near ptr M00_L53
+M00_L44:
+       cmp       r9d,[r14+8]
+       jae       near ptr M00_L56
+       mov       edx,r9d
+       shl       rdx,4
+       lea       r9,[r14+rdx+10]
+       mov       [rbp-90],r9
+       cmp       [r9+8],r12d
+       je        short M00_L50
+M00_L45:
+       mov       rax,[rbp-78]
+       mov       r9d,[r9+0C]
+       inc       r13d
+       cmp       [r14+8],r13d
+       jb        near ptr M00_L55
+       test      r9d,r9d
+       jge       short M00_L44
+       jmp       near ptr M00_L41
+M00_L46:
+       mov       rcx,rax
+       mov       r11,7FFAB5131570
+       call      qword ptr [r11]
+       mov       rsi,rax
+       mov       rax,[rbp-78]
+       jmp       near ptr M00_L36
+M00_L47:
+       mov       rcx,rdi
+       xor       edx,edx
+       call      qword ptr [7FFAB51EE8C8]; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]].Initialize(Int32)
+       mov       rax,[rbp-78]
+       jmp       near ptr M00_L37
+M00_L48:
+       xor       r12d,r12d
+       jmp       near ptr M00_L40
+M00_L49:
+       mov       rcx,r15
+       mov       rdx,rsi
+       mov       r11,7FFAB5131580
+       call      qword ptr [r11]
+       mov       ecx,eax
+       mov       rax,[rbp-78]
+       jmp       near ptr M00_L39
+M00_L50:
+       mov       rdx,[r9]
+       mov       rcx,r15
+       mov       r8,rsi
+       mov       r11,7FFAB5131588
+       call      qword ptr [r11]
+       test      eax,eax
+       mov       r9,[rbp-90]
+       je        near ptr M00_L45
+       jmp       near ptr M00_L34
+M00_L51:
+       mov       ecx,[rdi+2C]
+       mov       r8d,ecx
+       dec       dword ptr [rdi+30]
+       mov       ecx,[rdi+2C]
+       cmp       ecx,[r14+8]
+       jae       near ptr M00_L56
+       shl       rcx,4
+       mov       ecx,[r14+rcx+1C]
+       neg       ecx
+       add       ecx,0FFFFFFFD
+       mov       [rdi+2C],ecx
+       mov       ecx,r8d
+       mov       r8,r14
+       mov       r14d,ecx
+       jmp       near ptr M00_L43
+M00_L52:
+       mov       rcx,rdi
+       call      qword ptr [7FFAB5A744B0]; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]].Resize()
+       mov       rcx,[rdi+8]
+       mov       edx,r12d
+       imul      rdx,[rdi+20]
+       shr       rdx,20
+       inc       rdx
+       mov       eax,[rcx+8]
+       imul      rdx,rax
+       shr       rdx,20
+       cmp       edx,[rcx+8]
+       jae       short M00_L56
+       mov       edx,edx
+       lea       r10,[rcx+rdx*4+10]
+       mov       r14,r10
+       mov       [rbp-88],r14
+       mov       rax,[rbp-78]
+       jmp       near ptr M00_L42
+M00_L53:
+       mov       r14,[rbp-80]
+       mov       rdx,r15
+       mov       rcx,offset MT_System.Collections.Generic.NonRandomizedStringEqualityComparer
+       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
+       test      rax,rax
+       je        near ptr M00_L34
+       mov       edx,[r14+8]
+       mov       rcx,rdi
+       mov       r8d,1
+       call      qword ptr [7FFAB554DB78]; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]].Resize(Int32, Boolean)
+       mov       rcx,rdi
+       mov       rdx,rsi
+       call      qword ptr [7FFAB51EE988]; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]].FindItemIndex(System.__Canon)
+       jmp       near ptr M00_L34
+M00_L54:
+       mov       r11,7FFAB5131568
+       call      qword ptr [r11]
+       jmp       near ptr M00_L35
+M00_L55:
+       call      qword ptr [7FFAB5407A08]
+       int       3
+M00_L56:
+       call      CORINFO_HELP_RNGCHKFAIL
+       int       3
+M00_L57:
+       mov       rcx,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
+       mov       rax,[rbp-78]
+       cmp       [rax],rcx
+       jne       near ptr M00_L72
+M00_L58:
+       mov       [rbp-50],rdi
+       mov       rcx,[rbx+90]
+       lea       r8,[rbp-50]
+       mov       rdx,7FFAB59AFD80
+       cmp       [rcx],ecx
+       call      qword ptr [7FFAB59C7D98]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
        nop
-       add       rsp,0E0
+       add       rsp,78
+       pop       rbx
+       pop       rsi
+       pop       rdi
+       pop       r12
+       pop       r13
+       pop       r14
+       pop       r15
        pop       rbp
        ret
-M01_L02:
-       cmp       qword ptr [rbp+20],0
-       jne       short M01_L03
-       mov       rcx,7FFAB5B4E384
-       call      CORINFO_HELP_COUNTPROFILE32
-       mov       rax,[rbp+18]
-       add       rsp,0E0
-       pop       rbp
+M00_L59:
+       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
+       call      CORINFO_HELP_NEWSFAST
+       mov       r13,rax
+       mov       dword ptr [r13+8],0FFFFFFFF
+       mov       [r13+0C],r15d
+       lea       rcx,[r13+10]
+       mov       rdx,rsi
+       call      CORINFO_HELP_ASSIGN_REF
+       jmp       near ptr M00_L06
+M00_L60:
+       mov       rcx,offset MT_System.Array+EmptyArray<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
+       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
+       mov       rcx,2691EC02CA8
+       mov       rdi,[rcx]
+       jmp       short M00_L58
+M00_L61:
+       mov       rdi,rsi
+       jmp       near ptr M00_L58
+M00_L62:
+       mov       rcx,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
+       call      CORINFO_HELP_NEWSFAST
+       mov       r14,rax
+       mov       rcx,r14
+       call      qword ptr [7FFAB540DBA8]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]]..ctor()
+       mov       rcx,r14
+       mov       rdx,rdi
+       call      qword ptr [7FFAB5604480]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].AddRange(System.Collections.Generic.IEnumerable`1<System.__Canon>)
+       jmp       near ptr M00_L00
+M00_L63:
+       mov       rcx,r14
+       mov       r11,7FFAB51314F8
+       call      qword ptr [r11]
+       mov       edi,eax
+       jmp       near ptr M00_L01
+M00_L64:
+       mov       r8,r15
+       mov       rdx,rdi
+       mov       rcx,offset MT_System.Collections.Generic.HashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
+       call      qword ptr [7FFAB5A77D38]
+       test      eax,eax
+       je        near ptr M00_L02
+       mov       rcx,rdi
+       mov       rdx,r15
+       call      qword ptr [7FFAB5A77690]
+       jmp       near ptr M00_L32
+M00_L65:
+       mov       rcx,rax
+       mov       r11,7FFAB5131500
+       call      qword ptr [r11]
+       mov       ecx,eax
+       jmp       near ptr M00_L03
+M00_L66:
+       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
+       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
+       jmp       near ptr M00_L05
+M00_L67:
+       mov       rcx,rsi
+       mov       r11,7FFAB5131508
+       call      qword ptr [r11]
+       mov       r13,rax
+       jmp       near ptr M00_L06
+M00_L68:
+       mov       rcx,r13
+       mov       r11,7FFAB5131520
+       call      qword ptr [r11]
+       jmp       near ptr M00_L31
+M00_L69:
+       mov       edx,ecx
+       sub       edx,[rdi+30]
+       mov       rcx,rdi
+       call      qword ptr [7FFAB5A776A8]
+       jmp       near ptr M00_L32
+M00_L70:
+       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
+       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
+       mov       rcx,2691EC02C00
+       mov       r13,[rcx]
+       jmp       near ptr M00_L33
+M00_L71:
+       mov       rcx,r14
+       mov       r11,7FFAB5131560
+       call      qword ptr [r11]
+       mov       r13,rax
+       jmp       near ptr M00_L33
+M00_L72:
+       mov       rcx,rax
+       mov       r11,7FFAB5131578
+       call      qword ptr [r11]
+       jmp       near ptr M00_L58
+       sub       rsp,28
+       cmp       qword ptr [rbp-58],0
+       je        short M00_L73
+       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
+       mov       r13,[rbp-58]
+       cmp       [r13],rcx
+       je        short M00_L73
+       mov       rcx,r13
+       mov       r11,7FFAB5131520
+       call      qword ptr [r11]
+M00_L73:
+       nop
+       add       rsp,28
        ret
-M01_L03:
-       mov       rax,[rbp+10]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-88],rax
-       cmp       qword ptr [rbp-88],0
+       sub       rsp,28
+       cmp       qword ptr [rbp-78],0
+       je        short M00_L74
+       mov       rcx,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
+       mov       rax,[rbp-78]
+       cmp       [rax],rcx
+       je        short M00_L74
+       mov       rcx,rax
+       mov       r11,7FFAB5131578
+       call      qword ptr [r11]
+M00_L74:
+       nop
+       add       rsp,28
+       ret
+; Total bytes of code 2686
+; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
+       test      rdx,rdx
+       je        short M01_L03
+       mov       rax,[rdx]
+       movzx     r8d,word ptr [rax+0E]
+       test      r8,r8
+       je        short M01_L04
+       mov       r10,[rax+38]
+       cmp       r8,4
+       jl        short M01_L01
+       cmp       [r10],rcx
+       je        short M01_L03
+M01_L00:
+       cmp       [r10+8],rcx
+       je        short M01_L03
+       cmp       [r10+10],rcx
+       je        short M01_L03
+       cmp       [r10+18],rcx
+       je        short M01_L03
+       add       r10,20
+       add       r8,0FFFFFFFFFFFFFFFC
+       cmp       r8,4
+       jge       short M01_L05
+       test      r8,r8
        je        short M01_L04
-       mov       rax,[rbp-88]
-       mov       [rbp-18],rax
-       jmp       short M01_L05
+M01_L01:
+       cmp       [r10],rcx
+       je        short M01_L03
+M01_L02:
+       add       r10,8
+       dec       r8
+       test      r8,r8
+       jle       short M01_L04
+       cmp       [r10],rcx
+       jne       short M01_L02
+M01_L03:
+       mov       rax,rdx
+       ret
 M01_L04:
-       mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59F6FE8
-       call      qword ptr [7FFAB540C3F0]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-18],rax
-M01_L05:
-       mov       rcx,[rbp-18]
-       mov       rdx,[rbp+20]
-       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
-       mov       [rbp-20],rax
-       mov       rax,[rbp-20]
-       mov       [rbp-28],rax
-       cmp       qword ptr [rbp-20],0
-       jne       near ptr M01_L08
-       mov       rcx,7FFAB5B4E388
-       call      CORINFO_HELP_COUNTPROFILE32
-       mov       rax,[rbp+10]
-       mov       rax,[rax+18]
-       mov       [rbp-90],rax
-       mov       rax,[rbp-90]
-       cmp       qword ptr [rax+8],30
-       jle       short M01_L06
-       mov       rax,[rbp-90]
-       mov       rax,[rax+30]
-       mov       [rbp-98],rax
-       cmp       qword ptr [rbp-98],0
+       test      dword ptr [rax],500C0000
        je        short M01_L06
-       mov       rax,[rbp-98]
-       mov       [rbp-58],rax
-       jmp       short M01_L07
+       jmp       qword ptr [7FFAB554F5D0]; System.Runtime.CompilerServices.CastHelpers.IsInstance_Helper(Void*, System.Object)
+M01_L05:
+       cmp       [r10],rcx
+       je        short M01_L03
+       jmp       short M01_L00
 M01_L06:
-       mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59F78F0
-       call      qword ptr [7FFAB540C3F0]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-58],rax
-M01_L07:
-       mov       rcx,[rbp-58]
+       xor       edx,edx
+       jmp       short M01_L03
+; Total bytes of code 121
+; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
+       test      rdx,rdx
+       je        short M02_L02
+       mov       rax,[rdx]
+       cmp       rax,rcx
+       je        short M02_L02
+       mov       rax,[rax+10]
+       cmp       rax,rcx
+       je        short M02_L02
+M02_L00:
+       test      rax,rax
+       je        short M02_L01
+       mov       rax,[rax+10]
+       cmp       rax,rcx
+       je        short M02_L02
+       test      rax,rax
+       je        short M02_L01
+       mov       rax,[rax+10]
+       cmp       rax,rcx
+       je        short M02_L02
+       test      rax,rax
+       jne       short M02_L03
+M02_L01:
+       xor       edx,edx
+M02_L02:
+       mov       rax,rdx
+       ret
+M02_L03:
+       mov       rax,[rax+10]
+       cmp       rax,rcx
+       je        short M02_L02
+       test      rax,rax
+       je        short M02_L01
+       mov       rax,[rax+10]
+       cmp       rax,rcx
+       je        short M02_L02
+       jmp       short M02_L00
+; Total bytes of code 86
+; System.Collections.HashHelpers.GetPrime(Int32)
+       push      rsi
+       push      rbx
+       sub       rsp,28
+       mov       ebx,ecx
+       test      ebx,ebx
+       jl        short M03_L02
+       mov       rcx,7FFAEC781690
+       xor       eax,eax
+       mov       edx,48
+       nop       dword ptr [rax]
+M03_L00:
+       mov       r8d,[rcx+rax]
+       cmp       r8d,ebx
+       jge       short M03_L01
+       add       rax,4
+       dec       edx
+       jne       short M03_L00
+       jmp       short M03_L03
+M03_L01:
+       mov       eax,r8d
+       add       rsp,28
+       pop       rbx
+       pop       rsi
+       ret
+M03_L02:
+       mov       rcx,offset MT_System.ArgumentException
        call      CORINFO_HELP_NEWSFAST
-       mov       [rbp-50],rax
-       mov       rcx,[rbp-50]
-       call      qword ptr [7FFAB540EA30]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]]..ctor()
-       mov       rcx,[rbp-50]
-       mov       rdx,[rbp+20]
-       cmp       [rcx],ecx
-       call      qword ptr [7FFAB5625308]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].AddRange(System.Collections.Generic.IEnumerable`1<System.__Canon>)
-       mov       rax,[rbp-50]
-       mov       [rbp-28],rax
-M01_L08:
-       mov       rax,[rbp-28]
-       mov       [rbp-10],rax
-       mov       rax,[rbp+10]
-       mov       rax,[rax+18]
-       mov       rax,[rax+18]
-       mov       [rbp-0A0],rax
-       cmp       qword ptr [rbp-0A0],0
-       je        short M01_L09
-       mov       rax,[rbp-0A0]
-       mov       [rbp-30],rax
-       jmp       short M01_L10
-M01_L09:
-       mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59F7068
-       call      qword ptr [7FFAB540C3F0]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-30],rax
-M01_L10:
-       mov       rax,[rbp-10]
-       mov       [rbp-68],rax
-       mov       rcx,[rbp-68]
-       mov       rdx,7FFAB5B4E390
-       call      CORINFO_HELP_CLASSPROFILE32
-       mov       rax,[rbp-68]
-       mov       [rbp-70],rax
-       mov       rcx,[rbp-70]
-       mov       r11,[rbp-30]
-       mov       rax,[rbp-30]
-       call      qword ptr [rax]
+       mov       rbx,rax
+       call      qword ptr [7FFAB5A76EF8]
+       mov       rdx,rax
+       mov       rcx,rbx
+       call      qword ptr [7FFAB5546070]
+       mov       rcx,rbx
+       call      CORINFO_HELP_THROW
+       int       3
+M03_L03:
+       mov       esi,ebx
+       or        esi,1
+       jmp       short M03_L06
+M03_L04:
+       mov       ecx,esi
+       call      qword ptr [7FFAB5A76F10]
        test      eax,eax
-       jne       short M01_L11
-       mov       rcx,7FFAB5B4E498
+       je        short M03_L05
+       lea       ecx,[rsi-1]
+       mov       edx,288DF0CB
+       mov       eax,edx
+       imul      ecx
+       mov       eax,edx
+       shr       eax,1F
+       sar       edx,4
+       add       eax,edx
+       imul      eax,65
+       sub       ecx,eax
+       jne       short M03_L07
+M03_L05:
+       add       esi,2
+M03_L06:
+       cmp       esi,7FFFFFFF
+       jl        short M03_L04
+       jmp       short M03_L08
+M03_L07:
+       mov       eax,esi
+       add       rsp,28
+       pop       rbx
+       pop       rsi
+       ret
+M03_L08:
+       mov       eax,ebx
+       add       rsp,28
+       pop       rbx
+       pop       rsi
+       ret
+; Total bytes of code 185
+; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]].Initialize(Int32)
+       push      rdi
+       push      rsi
+       push      rbp
+       push      rbx
+       sub       rsp,28
+       mov       [rsp+20],rcx
+       mov       rbx,rcx
+       mov       ecx,edx
+       call      qword ptr [7FFAB51E5A88]; System.Collections.HashHelpers.GetPrime(Int32)
+       mov       esi,eax
+       movsxd    rdx,esi
+       mov       rcx,offset MT_System.Int32[]
+       call      CORINFO_HELP_NEWARR_1_VC
+       mov       rdi,rax
+       mov       rcx,[rbx]
+       mov       rdx,[rcx+30]
+       mov       rdx,[rdx]
+       mov       rax,[rdx+88]
+       test      rax,rax
+       je        short M04_L01
+       mov       rcx,rax
+M04_L00:
+       movsxd    rdx,esi
+       call      CORINFO_HELP_NEWARR_1_VC
+       mov       rbp,rax
+       mov       dword ptr [rbx+2C],0FFFFFFFF
+       lea       rcx,[rbx+8]
+       mov       rdx,rdi
+       call      CORINFO_HELP_ASSIGN_REF
+       lea       rcx,[rbx+10]
+       mov       rdx,rbp
+       call      CORINFO_HELP_ASSIGN_REF
+       mov       rax,0FFFFFFFFFFFFFFFF
+       mov       ecx,esi
+       xor       edx,edx
+       div       rcx
+       inc       rax
+       mov       [rbx+20],rax
+       mov       eax,esi
+       add       rsp,28
+       pop       rbx
+       pop       rbp
+       pop       rsi
+       pop       rdi
+       ret
+M04_L01:
+       mov       rdx,7FFAB5A114D0
+       call      qword ptr [7FFAB51EC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
+       mov       rcx,rax
+       jmp       short M04_L00
+; Total bytes of code 170
+; System.Collections.HashHelpers.ExpandPrime(Int32)
+       push      rbx
+       sub       rsp,20
+       lea       ebx,[rcx+rcx]
+       cmp       ebx,7FFFFFC3
+       ja        short M05_L01
+M05_L00:
+       mov       rcx,7FFAB5B75ED0
+       call      CORINFO_HELP_COUNTPROFILE32
+       mov       ecx,ebx
+       add       rsp,20
+       pop       rbx
+       jmp       qword ptr [7FFAB51E5A88]; System.Collections.HashHelpers.GetPrime(Int32)
+M05_L01:
+       cmp       ecx,7FFFFFC3
+       jge       short M05_L02
+       mov       rcx,7FFAB5B75EC8
+       call      CORINFO_HELP_COUNTPROFILE32
+       mov       eax,7FFFFFC3
+       add       rsp,20
+       pop       rbx
+       ret
+M05_L02:
+       mov       rcx,7FFAB5B75ECC
+       call      CORINFO_HELP_COUNTPROFILE32
+       jmp       short M05_L00
+; Total bytes of code 95
+; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]].Resize(Int32, Boolean)
+       push      r15
+       push      r14
+       push      r13
+       push      r12
+       push      rdi
+       push      rsi
+       push      rbp
+       push      rbx
+       sub       rsp,28
+       mov       [rsp+20],rcx
+       mov       rbx,rcx
+       mov       esi,edx
+       mov       edi,r8d
+       mov       rcx,[rbx]
+       mov       rdx,[rcx+30]
+       mov       rdx,[rdx]
+       mov       rax,[rdx+88]
+       test      rax,rax
+       je        near ptr M06_L05
+       mov       rcx,rax
+M06_L00:
+       movsxd    rdx,esi
+       call      CORINFO_HELP_NEWARR_1_VC
+       mov       rbp,rax
+       mov       r14d,[rbx+28]
+       mov       rcx,[rbx+10]
+       mov       rdx,rbp
+       mov       r8d,r14d
+       call      qword ptr [7FFAB5355050]; System.Array.Copy(System.Array, System.Array, Int32)
+       movzx     ecx,dil
+       test      cl,1
+       jne       near ptr M06_L08
+M06_L01:
+       movsxd    rdx,esi
+       mov       rcx,offset MT_System.Int32[]
+       call      CORINFO_HELP_NEWARR_1_VC
+       lea       rcx,[rbx+8]
+       mov       rdx,rax
+       call      CORINFO_HELP_ASSIGN_REF
+       mov       rax,0FFFFFFFFFFFFFFFF
+       mov       ecx,esi
+       xor       edx,edx
+       div       rcx
+       inc       rax
+       mov       [rbx+20],rax
+       xor       esi,esi
+       test      r14d,r14d
+       jle       near ptr M06_L04
+       cmp       [rbp+8],r14d
+       jl        near ptr M06_L06
+M06_L02:
+       mov       ecx,esi
+       shl       rcx,4
+       lea       rdi,[rbp+rcx+10]
+       cmp       dword ptr [rdi+0C],0FFFFFFFF
+       jl        short M06_L03
+       mov       rcx,7FFAB5B76164
+       call      CORINFO_HELP_COUNTPROFILE32
+       mov       r15d,[rdi+8]
+       mov       r13,[rbx+8]
+       mov       eax,r15d
+       imul      rax,[rbx+20]
+       shr       rax,20
+       inc       rax
+       mov       ecx,[r13+8]
+       mov       edx,ecx
+       imul      rax,rdx
+       shr       rax,20
+       cmp       eax,ecx
+       jae       near ptr M06_L18
+       mov       ecx,eax
+       lea       r12,[r13+rcx*4+10]
+       mov       ecx,[r12]
+       dec       ecx
+       mov       [rdi+0C],ecx
+       lea       ecx,[rsi+1]
+       mov       [r12],ecx
+M06_L03:
+       mov       rcx,7FFAB5B76168
+       call      CORINFO_HELP_COUNTPROFILE32
+       inc       esi
+       cmp       esi,r14d
+       jl        short M06_L02
+M06_L04:
+       mov       rcx,7FFAB5B7616C
        call      CORINFO_HELP_COUNTPROFILE32
-       mov       rax,[rbp+18]
-       add       rsp,0E0
+       lea       rcx,[rbx+10]
+       mov       rdx,rbp
+       call      CORINFO_HELP_ASSIGN_REF
+       nop
+       add       rsp,28
+       pop       rbx
        pop       rbp
+       pop       rsi
+       pop       rdi
+       pop       r12
+       pop       r13
+       pop       r14
+       pop       r15
        ret
-M01_L11:
-       mov       rcx,7FFAB5B4E49C
+M06_L05:
+       mov       rdx,7FFAB5A114D0
+       call      qword ptr [7FFAB51EC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
+       mov       rcx,rax
+       jmp       near ptr M06_L00
+M06_L06:
+       cmp       esi,[rbp+8]
+       jae       near ptr M06_L18
+       mov       ecx,esi
+       shl       rcx,4
+       lea       rdi,[rbp+rcx+10]
+       cmp       dword ptr [rdi+0C],0FFFFFFFF
+       jl        short M06_L07
+       mov       rcx,7FFAB5B76164
        call      CORINFO_HELP_COUNTPROFILE32
-       mov       rax,[rbp+10]
-       mov       rax,[rax+18]
-       mov       rax,[rax+20]
-       mov       [rbp-0A8],rax
-       cmp       qword ptr [rbp-0A8],0
-       je        short M01_L12
-       mov       rax,[rbp-0A8]
-       mov       [rbp-40],rax
-       jmp       short M01_L13
-M01_L12:
-       mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59F7320
-       call      qword ptr [7FFAB540C3F0]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-40],rax
-M01_L13:
-       mov       rcx,[rbp-40]
-       call      CORINFO_HELP_NEWSFAST
-       mov       [rbp-38],rax
-       mov       rcx,[rbp-38]
-       mov       rdx,[rbp+18]
-       call      qword ptr [7FFAB59C7EE8]; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]]..ctor(System.Collections.Generic.IEnumerable`1<System.__Canon>)
-       mov       rax,[rbp+10]
-       mov       rax,[rax+18]
-       mov       rax,[rax+28]
-       mov       [rbp-0B0],rax
-       cmp       qword ptr [rbp-0B0],0
-       je        short M01_L14
-       mov       rax,[rbp-0B0]
-       mov       [rbp-48],rax
-       jmp       short M01_L15
-M01_L14:
-       mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59F76C0
-       call      qword ptr [7FFAB540C3F0]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-48],rax
-M01_L15:
+       mov       r15d,[rdi+8]
+       mov       r13,[rbx+8]
+       mov       eax,r15d
+       imul      rax,[rbx+20]
+       shr       rax,20
+       inc       rax
+       mov       ecx,[r13+8]
+       imul      rax,rcx
+       shr       rax,20
+       cmp       eax,[r13+8]
+       jae       near ptr M06_L18
+       mov       ecx,eax
+       lea       r12,[r13+rcx*4+10]
+       mov       ecx,[r12]
+       dec       ecx
+       mov       [rdi+0C],ecx
+       lea       ecx,[rsi+1]
+       mov       [r12],ecx
+M06_L07:
+       mov       rcx,7FFAB5B76168
+       call      CORINFO_HELP_COUNTPROFILE32
+       inc       esi
+       cmp       esi,r14d
+       jl        near ptr M06_L06
+       jmp       near ptr M06_L04
+M06_L08:
+       mov       rcx,[rbx]
+       mov       rdx,[rcx+30]
+       mov       rdx,[rdx]
+       mov       rdi,[rdx+0A8]
+       test      rdi,rdi
+       je        short M06_L09
+       jmp       short M06_L10
+M06_L09:
+       mov       rdx,7FFAB5B81310
+       call      qword ptr [7FFAB51EC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
+       mov       rdi,rax
+M06_L10:
+       mov       rdx,[rbx+18]
+       mov       rcx,offset MT_System.Collections.Generic.NonRandomizedStringEqualityComparer
+       call      System.Runtime.CompilerServices.CastHelpers.ChkCastClass(Void*, System.Object)
+       mov       r15,rax
+       mov       rcx,r15
+       mov       rdx,7FFAB5B75F40
+       call      CORINFO_HELP_CLASSPROFILE32
+       mov       rcx,r15
+       mov       rax,[rcx]
+       mov       rax,[rax+40]
+       call      qword ptr [rax+30]
+       mov       rdx,rax
+       mov       rcx,rdi
+       call      System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
+       mov       rdi,rax
+       lea       rcx,[rbx+18]
+       mov       rdx,rdi
+       call      CORINFO_HELP_ASSIGN_REF
+       xor       r15d,r15d
+       cmp       r15d,r14d
+       jge       near ptr M06_L17
+M06_L11:
+       cmp       r15d,[rbp+8]
+       jae       near ptr M06_L18
+       mov       rcx,r15
+       shl       rcx,4
+       lea       r13,[rbp+rcx+10]
+       cmp       dword ptr [r13+0C],0FFFFFFFF
+       jl        short M06_L16
+       cmp       qword ptr [r13],0
+       jne       short M06_L12
+       xor       r12d,r12d
+       jmp       short M06_L15
+M06_L12:
+       mov       rcx,7FFAB5B76048
+       call      CORINFO_HELP_COUNTPROFILE32
+       mov       rcx,[rbx]
+       mov       rdx,[rcx+30]
+       mov       rdx,[rdx]
+       mov       r12,[rdx+78]
+       test      r12,r12
+       je        short M06_L13
+       jmp       short M06_L14
+M06_L13:
+       mov       rdx,7FFAB599CFF0
+       call      qword ptr [7FFAB51EC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
+       mov       r12,rax
+M06_L14:
+       mov       rcx,rdi
+       mov       rdx,7FFAB5B76050
+       call      CORINFO_HELP_CLASSPROFILE32
+       mov       rcx,rdi
+       mov       rdx,[r13]
+       mov       r11,r12
+       call      qword ptr [r12]
+       mov       r12d,eax
+M06_L15:
+       mov       rcx,7FFAB5B76158
+       call      CORINFO_HELP_COUNTPROFILE32
+       mov       [r13+8],r12d
+M06_L16:
+       mov       rcx,7FFAB5B7615C
+       call      CORINFO_HELP_COUNTPROFILE32
+       inc       r15d
+       cmp       r15d,r14d
+       jl        near ptr M06_L11
+M06_L17:
+       mov       rcx,7FFAB5B76160
+       call      CORINFO_HELP_COUNTPROFILE32
+       jmp       near ptr M06_L01
+M06_L18:
+       call      CORINFO_HELP_RNGCHKFAIL
+       int       3
+; Total bytes of code 845
+; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]].FindItemIndex(System.__Canon)
+       push      r15
+       push      r14
+       push      r13
+       push      r12
+       push      rdi
+       push      rsi
+       push      rbp
+       push      rbx
+       sub       rsp,48
        xor       eax,eax
-       mov       [rsp+20],rax
-       mov       rcx,[rbp-48]
-       mov       rdx,[rbp-38]
-       mov       r8,[rbp-10]
-       mov       r9d,1
-       call      qword ptr [7FFAB59C7E70]; DotNetTips.Spargine.Extensions.CollectionExtensions.AddRange[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.ICollection`1<System.__Canon>, System.Collections.Generic.IEnumerable`1<System.__Canon>, Boolean, System.Collections.Generic.IEqualityComparer`1<System.__Canon>)
-       mov       rax,[rbp-38]
-       add       rsp,0E0
+       mov       [rsp+38],rax
+       mov       [rsp+30],rax
+       mov       [rsp+40],rcx
+       mov       rbx,rcx
+       mov       rsi,rdx
+       cmp       qword ptr [rbx+8],0
+       je        near ptr M07_L06
+       mov       rdi,[rbx+10]
+       xor       ebp,ebp
+       mov       r14,[rbx+18]
+       test      rsi,rsi
+       je        near ptr M07_L11
+       mov       rcx,[rbx]
+       mov       rdx,[rcx+30]
+       mov       rdx,[rdx]
+       mov       r11,[rdx+78]
+       test      r11,r11
+       je        near ptr M07_L07
+M07_L00:
+       mov       rcx,offset MT_System.Collections.Generic.ObjectEqualityComparer<System.RuntimeType>
+       cmp       [r14],rcx
+       jne       near ptr M07_L13
+       mov       [rsp+38],rsi
+       xor       ecx,ecx
+       mov       [rsp+30],rcx
+       lea       rcx,[rsp+38]
+       cmp       qword ptr [rsp+30],0
+       jne       short M07_L01
+       mov       rcx,[rsp+38]
+       mov       [rsp+30],rcx
+       lea       rcx,[rsp+30]
+       cmp       qword ptr [rsp+30],0
+       je        near ptr M07_L12
+M07_L01:
+       mov       r15,[rcx]
+       mov       rcx,offset MT_System.RuntimeType
+       cmp       [r15],rcx
+       je        near ptr M07_L08
+       mov       rcx,r15
+       mov       rax,[r15]
+       mov       rax,[rax+40]
+       call      qword ptr [rax+18]
+       mov       r15d,eax
+M07_L02:
+       xor       ecx,ecx
+       mov       [rsp+30],rcx
+M07_L03:
+       mov       rcx,[rbx+8]
+       mov       edx,r15d
+       imul      rdx,[rbx+20]
+       shr       rdx,20
+       inc       rdx
+       mov       eax,[rcx+8]
+       mov       r8d,eax
+       imul      rdx,r8
+       shr       rdx,20
+       cmp       edx,eax
+       jae       near ptr M07_L18
+       mov       edx,edx
+       lea       rcx,[rcx+rdx*4+10]
+       mov       r13d,[rcx]
+       dec       r13d
+       js        short M07_L06
+M07_L04:
+       mov       r12d,[rdi+8]
+       cmp       r13d,r12d
+       jae       near ptr M07_L18
+       mov       ecx,r13d
+       shl       rcx,4
+       lea       rax,[rdi+rcx+10]
+       mov       [rsp+28],rax
+       cmp       [rax+8],r15d
+       je        near ptr M07_L14
+M07_L05:
+       mov       rax,[rsp+28]
+       mov       r13d,[rax+0C]
+       inc       ebp
+       cmp       r12d,ebp
+       jb        near ptr M07_L17
+       test      r13d,r13d
+       jge       short M07_L04
+M07_L06:
+       mov       eax,0FFFFFFFF
+       add       rsp,48
+       pop       rbx
+       pop       rbp
+       pop       rsi
+       pop       rdi
+       pop       r12
+       pop       r13
+       pop       r14
+       pop       r15
+       ret
+M07_L07:
+       mov       rdx,7FFAB599CFF0
+       call      qword ptr [7FFAB51EC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
+       mov       r11,rax
+       jmp       near ptr M07_L00
+M07_L08:
+       mov       rcx,r15
+       call      00007FFB14E10F30
+       test      eax,eax
+       je        short M07_L10
+       mov       r15d,eax
+M07_L09:
+       jmp       near ptr M07_L02
+M07_L10:
+       mov       rcx,r15
+       call      qword ptr [7FFAB51EE970]; System.Runtime.CompilerServices.RuntimeHelpers.<GetHashCode>g__GetHashCodeWorker|15_0(System.Object)
+       mov       r15d,eax
+       jmp       short M07_L09
+M07_L11:
+       xor       r15d,r15d
+       jmp       near ptr M07_L03
+M07_L12:
+       xor       r15d,r15d
+       jmp       near ptr M07_L02
+M07_L13:
+       mov       rcx,r14
+       mov       rdx,rsi
+       call      qword ptr [r11]
+       mov       r15d,eax
+       jmp       near ptr M07_L03
+M07_L14:
+       mov       rcx,[rbx]
+       mov       rdx,[rcx+30]
+       mov       rdx,[rdx]
+       mov       r11,[rdx+80]
+       test      r11,r11
+       je        short M07_L15
+       jmp       short M07_L16
+M07_L15:
+       mov       rdx,7FFAB599D008
+       call      qword ptr [7FFAB51EC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
+       mov       r11,rax
+M07_L16:
+       mov       rax,[rsp+28]
+       mov       rdx,[rax]
+       mov       rcx,r14
+       mov       r8,rsi
+       call      qword ptr [r11]
+       test      eax,eax
+       je        near ptr M07_L05
+       mov       eax,r13d
+       add       rsp,48
+       pop       rbx
+       pop       rbp
+       pop       rsi
+       pop       rdi
+       pop       r12
+       pop       r13
+       pop       r14
+       pop       r15
+       ret
+M07_L17:
+       call      qword ptr [7FFAB5407A08]
+       int       3
+M07_L18:
+       call      CORINFO_HELP_RNGCHKFAIL
+       int       3
+; Total bytes of code 543
+; System.Collections.Generic.List`1+Enumerator[[System.__Canon, System.Private.CoreLib]].MoveNext()
+       push      rbx
+       sub       rsp,20
+       mov       rbx,rcx
+       mov       rcx,[rbx]
+       mov       rdx,rcx
+       mov       eax,[rbx+10]
+       cmp       eax,[rcx+14]
+       jne       short M08_L01
+       mov       ecx,[rbx+14]
+       cmp       ecx,[rdx+10]
+       jae       short M08_L00
+       mov       rdx,[rdx+8]
+       cmp       ecx,[rdx+8]
+       jae       short M08_L02
+       mov       ecx,ecx
+       mov       rdx,[rdx+rcx*8+10]
+       lea       rcx,[rbx+8]
+       call      CORINFO_HELP_CHECKED_ASSIGN_REF
+       inc       dword ptr [rbx+14]
+       mov       eax,1
+       add       rsp,20
+       pop       rbx
+       ret
+M08_L00:
+       xor       eax,eax
+       mov       [rbx+8],rax
+       mov       dword ptr [rbx+14],0FFFFFFFF
+       add       rsp,20
+       pop       rbx
+       ret
+M08_L01:
+       call      qword ptr [7FFAB540C138]
+       int       3
+M08_L02:
+       call      CORINFO_HELP_RNGCHKFAIL
+       int       3
+; Total bytes of code 101
+; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]].Resize()
+       push      r15
+       push      r14
+       push      rdi
+       push      rsi
+       push      rbp
+       push      rbx
+       sub       rsp,38
+       mov       [rsp+30],rcx
+       mov       rbx,rcx
+       mov       ecx,[rbx+28]
+       lea       eax,[rcx+rcx]
+       cmp       eax,7FFFFFC3
+       ja        near ptr M09_L11
+M09_L00:
+       mov       ecx,eax
+       call      qword ptr [7FFAB51E5A88]; System.Collections.HashHelpers.GetPrime(Int32)
+       mov       esi,eax
+M09_L01:
+       mov       rcx,[rbx]
+       mov       rdx,[rcx+30]
+       mov       rdx,[rdx]
+       mov       rax,[rdx+88]
+       test      rax,rax
+       je        near ptr M09_L08
+       mov       rcx,rax
+M09_L02:
+       movsxd    rdx,esi
+       call      CORINFO_HELP_NEWARR_1_VC
+       mov       rdi,rax
+       mov       ebp,[rbx+28]
+       mov       r14,[rbx+10]
+       test      r14,r14
+       je        near ptr M09_L15
+       mov       rcx,[r14]
+       cmp       rcx,[rdi]
+       jne       near ptr M09_L16
+       cmp       dword ptr [rcx+4],18
+       jne       near ptr M09_L16
+       cmp       ebp,[r14+8]
+       ja        near ptr M09_L16
+       cmp       ebp,[rdi+8]
+       ja        near ptr M09_L16
+       mov       r8d,ebp
+       movzx     edx,word ptr [rcx]
+       imul      r8,rdx
+       lea       rdx,[r14+10]
+       lea       rax,[rdi+10]
+       test      dword ptr [rcx],1000000
+       je        near ptr M09_L14
+       cmp       r8,4000
+       ja        near ptr M09_L13
+       mov       rcx,rax
+       call      00007FFB14E106F0
+       cmp       dword ptr [7FFB15153B10],0
+       jne       near ptr M09_L12
+M09_L03:
+       movsxd    rdx,esi
+       mov       rcx,offset MT_System.Int32[]
+       call      CORINFO_HELP_NEWARR_1_VC
+       lea       rcx,[rbx+8]
+       mov       rdx,rax
+       call      CORINFO_HELP_ASSIGN_REF
+       mov       rax,0FFFFFFFFFFFFFFFF
+       mov       ecx,esi
+       xor       edx,edx
+       div       rcx
+       inc       rax
+       mov       [rbx+20],rax
+       xor       ecx,ecx
+       test      ebp,ebp
+       jle       short M09_L07
+       mov       edx,[rdi+8]
+       cmp       edx,ebp
+       jl        near ptr M09_L10
+       jmp       short M09_L06
+M09_L04:
+       mov       eax,[rdx+8]
+       mov       r8,[rbx+8]
+       mov       r10d,eax
+       imul      r10,[rbx+20]
+       shr       r10,20
+       inc       r10
+       mov       eax,[r8+8]
+       mov       r9d,eax
+       imul      r10,r9
+       shr       r10,20
+       cmp       r10d,eax
+       jae       near ptr M09_L18
+       mov       r10d,r10d
+       lea       rax,[r8+r10*4+10]
+       mov       r8d,[rax]
+       dec       r8d
+       mov       [rdx+0C],r8d
+       lea       edx,[rcx+1]
+       mov       [rax],edx
+M09_L05:
+       inc       ecx
+       cmp       ecx,ebp
+       jge       short M09_L07
+M09_L06:
+       mov       edx,ecx
+       shl       rdx,4
+       lea       rdx,[rdi+rdx+10]
+       cmp       dword ptr [rdx+0C],0FFFFFFFF
+       jl        short M09_L05
+       jmp       short M09_L04
+M09_L07:
+       lea       rcx,[rbx+10]
+       mov       rdx,rdi
+       call      CORINFO_HELP_ASSIGN_REF
+       nop
+       add       rsp,38
+       pop       rbx
        pop       rbp
+       pop       rsi
+       pop       rdi
+       pop       r14
+       pop       r15
+       ret
+M09_L08:
+       mov       rdx,7FFAB5A114D0
+       call      qword ptr [7FFAB51EC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
+       mov       rcx,rax
+       jmp       near ptr M09_L02
+M09_L09:
+       inc       ecx
+       cmp       ecx,ebp
+       jge       short M09_L07
+M09_L10:
+       cmp       ecx,edx
+       jae       near ptr M09_L18
+       mov       eax,ecx
+       shl       rax,4
+       lea       rax,[rdi+rax+10]
+       cmp       dword ptr [rax+0C],0FFFFFFFF
+       jl        short M09_L09
+       mov       r8d,[rax+8]
+       mov       r10,[rbx+8]
+       imul      r8,[rbx+20]
+       shr       r8,20
+       inc       r8
+       mov       r9d,[r10+8]
+       mov       r11d,r9d
+       imul      r8,r11
+       shr       r8,20
+       cmp       r8d,r9d
+       jae       near ptr M09_L18
+       mov       r8d,r8d
+       lea       r8,[r10+r8*4+10]
+       mov       r10d,[r8]
+       dec       r10d
+       mov       [rax+0C],r10d
+       lea       eax,[rcx+1]
+       mov       [r8],eax
+       jmp       short M09_L09
+M09_L11:
+       cmp       ecx,7FFFFFC3
+       jge       near ptr M09_L00
+       mov       esi,7FFFFFC3
+       jmp       near ptr M09_L01
+M09_L12:
+       call      CORINFO_HELP_POLL_GC
+       jmp       near ptr M09_L03
+M09_L13:
+       mov       rcx,rax
+       call      qword ptr [7FFAB58B5410]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
+       jmp       near ptr M09_L03
+M09_L14:
+       mov       rcx,rax
+       call      qword ptr [7FFAB51E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       jmp       near ptr M09_L03
+M09_L15:
+       xor       r15d,r15d
+       jmp       short M09_L17
+M09_L16:
+       mov       rcx,r14
+       xor       edx,edx
+       call      qword ptr [7FFAB579F6A8]; System.Array.GetLowerBound(Int32)
+       mov       r15d,eax
+M09_L17:
+       mov       rcx,rdi
+       xor       edx,edx
+       call      qword ptr [7FFAB579F6A8]; System.Array.GetLowerBound(Int32)
+       mov       r9d,eax
+       mov       [rsp+20],ebp
+       xor       ecx,ecx
+       mov       [rsp+28],ecx
+       mov       rcx,r14
+       mov       edx,r15d
+       mov       r8,rdi
+       call      qword ptr [7FFAB579F6C0]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
+       jmp       near ptr M09_L03
+M09_L18:
+       call      CORINFO_HELP_RNGCHKFAIL
+       int       3
+; Total bytes of code 655
+; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
+       push      rbx
+       mov       rbx,rcx
+       mov       rdx,[r8]
+       lea       rcx,[rbx+8]
+       call      CORINFO_HELP_ASSIGN_REF
+       xor       eax,eax
+       mov       [rbx+8],rax
+       pop       rbx
+       ret
+; Total bytes of code 24
+; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
+       mov       rax,[rcx+20]
+       mov       rax,[rax-18]
+       mov       rdx,rax
+       test      dl,1
+       jne       short M11_L00
+       ret
+M11_L00:
+       jmp       qword ptr [7FFAB51E5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
+; Total bytes of code 23
+; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]]..ctor()
+       push      rbx
+       sub       rsp,30
+       mov       [rsp+28],rcx
+       mov       rbx,rcx
+       mov       rcx,[rbx]
+       mov       rdx,[rcx+30]
+       mov       rdx,[rdx]
+       mov       rdx,[rdx+90]
+       test      rdx,rdx
+       je        short M12_L01
+M12_L00:
+       mov       rcx,rdx
+       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
+       mov       rdx,[rax]
+       lea       rcx,[rbx+8]
+       call      CORINFO_HELP_ASSIGN_REF
+       nop
+       add       rsp,30
+       pop       rbx
        ret
-; Total bytes of code 841
-; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
+M12_L01:
+       mov       rdx,7FFAB5A93190
+       call      qword ptr [7FFAB51EC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
+       mov       rdx,rax
+       jmp       short M12_L00
+; Total bytes of code 83
+; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].AddRange(System.Collections.Generic.IEnumerable`1<System.__Canon>)
        push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
+       push      r15
+       push      r14
+       push      r13
+       push      r12
+       push      rdi
+       push      rsi
+       push      rbx
+       sub       rsp,48
+       lea       rbp,[rsp+80]
        xor       eax,eax
-       mov       [rbp-18],rax
-       mov       [rbp-8],rdx
+       mov       [rbp-50],rax
+       mov       [rbp-40],rcx
        mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+18]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M02_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-10],rax
-       jmp       short M02_L01
-M02_L00:
-       mov       rcx,[rbp+18]
-       mov       rdx,7FFAB59F8D20
-       call      qword ptr [7FFAB540C3F0]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-10],rax
-M02_L01:
+       mov       rbx,rdx
+       test      rbx,rbx
+       je        near ptr M13_L24
+       mov       rsi,[rcx]
+       mov       rdx,rsi
+       mov       rax,[rdx+30]
+       mov       rax,[rax]
+       mov       rax,[rax+0A8]
+       test      rax,rax
+       je        near ptr M13_L13
+M13_L00:
+       mov       rcx,rax
+       mov       rdx,rbx
+       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
+       mov       rdi,rax
+       test      rdi,rdi
+       je        near ptr M13_L46
+       mov       rcx,[rsi+30]
+       mov       rcx,[rcx]
+       mov       r11,[rcx+0C0]
+       test      r11,r11
+       je        near ptr M13_L14
+M13_L01:
+       mov       rcx,offset MT_System.Linq.Enumerable+IListSkipTakeIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
+       cmp       [rdi],rcx
+       jne       near ptr M13_L27
+       mov       ebx,[rdi+20]
+       mov       r14d,[rdi+24]
+       mov       rcx,[rdi+18]
+       mov       r11,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
+       cmp       [rcx],r11
+       jne       near ptr M13_L25
+       mov       r15d,[rcx+8]
+M13_L02:
+       cmp       r15d,ebx
+       jle       near ptr M13_L26
+       dec       r15d
+       cmp       r15d,r14d
+       cmovg     r15d,r14d
+       sub       r15d,ebx
+       inc       r15d
+M13_L03:
+       test      r15d,r15d
+       jle       near ptr M13_L22
        mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB59CC2A0]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
-       mov       [rbp-18],rax
-       mov       rcx,[rbp-18]
-       lea       r8,[rbp+20]
-       mov       rdx,[rbp-10]
-       cmp       [rcx],ecx
-       call      qword ptr [7FFAB59CC258]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
-       nop
-       add       rsp,40
+       mov       rbx,[rcx+8]
+       mov       edx,[rbx+8]
+       mov       r14d,[rcx+10]
+       sub       edx,r14d
+       cmp       edx,r15d
+       jge       near ptr M13_L07
+       mov       edx,r14d
+       add       edx,r15d
+       jo        near ptr M13_L54
+       cmp       dword ptr [rbx+8],0
+       jne       near ptr M13_L15
+       mov       r13d,4
+M13_L04:
+       mov       eax,7FFFFFC7
+       cmp       r13d,7FFFFFC7
+       cmova     r13d,eax
+       cmp       r13d,edx
+       cmovl     r13d,edx
+       cmp       r13d,r14d
+       jl        near ptr M13_L28
+       cmp       [rbx+8],r13d
+       je        near ptr M13_L07
+       test      r13d,r13d
+       jle       near ptr M13_L35
+       mov       rdx,[rsi+30]
+       mov       rdx,[rdx]
+       mov       rax,[rdx+88]
+       test      rax,rax
+       je        near ptr M13_L16
+M13_L05:
+       mov       rcx,rax
+       mov       edx,r13d
+       call      CORINFO_HELP_NEWARR_1_PTR
+       mov       r13,rax
+       test      r14d,r14d
+       jle       short M13_L06
+       test      rbx,rbx
+       je        near ptr M13_L32
+       mov       rcx,[rbx]
+       cmp       rcx,[r13]
+       jne       near ptr M13_L33
+       cmp       dword ptr [rcx+4],18
+       jne       near ptr M13_L33
+       cmp       r14d,[rbx+8]
+       ja        near ptr M13_L33
+       cmp       r14d,[r13+8]
+       ja        near ptr M13_L33
+       mov       r8d,r14d
+       movzx     edx,word ptr [rcx]
+       imul      r8,rdx
+       lea       rdx,[rbx+10]
+       lea       rax,[r13+10]
+       test      dword ptr [rcx],1000000
+       je        near ptr M13_L31
+       cmp       r8,4000
+       ja        near ptr M13_L30
+       mov       rcx,rax
+       call      00007FFB14E106F0
+       cmp       dword ptr [7FFB15153B10],0
+       jne       near ptr M13_L29
+M13_L06:
+       mov       rcx,[rbp+10]
+       lea       rcx,[rcx+8]
+       mov       rdx,r13
+       call      CORINFO_HELP_ASSIGN_REF
+M13_L07:
+       mov       rdx,[rsi+30]
+       mov       rdx,[rdx]
+       mov       r11,[rdx+0C8]
+       test      r11,r11
+       je        near ptr M13_L17
+M13_L08:
+       mov       rcx,[rbp+10]
+       mov       rsi,[rcx+8]
+       mov       ebx,[rcx+10]
+       mov       rax,offset MT_System.Linq.Enumerable+IListSkipTakeIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
+       cmp       [rdi],rax
+       jne       near ptr M13_L45
+       mov       r11,[rdi+18]
+       mov       r14,r11
+       mov       r13d,[rdi+20]
+       mov       r12d,[rdi+24]
+       mov       rax,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
+       cmp       [r11],rax
+       jne       near ptr M13_L38
+       mov       eax,[r11+8]
+M13_L09:
+       cmp       eax,r13d
+       jle       near ptr M13_L39
+       dec       eax
+       cmp       eax,r12d
+       cmovg     eax,r12d
+       sub       eax,r13d
+       inc       eax
+M13_L10:
+       test      rsi,rsi
+       je        near ptr M13_L40
+       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
+       cmp       [rsi],rdx
+       jne       near ptr M13_L41
+       mov       edx,ebx
+       mov       r8d,eax
+       add       rdx,r8
+       mov       r8d,[rsi+8]
+       cmp       rdx,r8
+       ja        near ptr M13_L23
+       mov       edx,ebx
+       lea       rdx,[rsi+rdx*8+10]
+M13_L11:
+       mov       rsi,rdx
+       mov       ebx,eax
+       mov       edi,[rdi+20]
+       mov       r11,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
+       cmp       [r14],r11
+       je        near ptr M13_L19
+       mov       r11,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
+       cmp       [r14],r11
+       je        near ptr M13_L18
+       test      ebx,ebx
+       jle       near ptr M13_L21
+       xor       r13d,r13d
+M13_L12:
+       lea       rcx,[rsi+r13]
+       mov       [rbp-50],rcx
+       mov       rcx,r14
+       mov       edx,edi
+       mov       r11,7FFAB51314F0
+       call      qword ptr [r11]
+       mov       rcx,[rbp-50]
+       mov       rdx,rax
+       call      CORINFO_HELP_CHECKED_ASSIGN_REF
+       inc       edi
+       add       r13,8
+       dec       ebx
+       jne       short M13_L12
+       jmp       near ptr M13_L21
+M13_L13:
+       mov       rcx,rdx
+       mov       rdx,7FFAB5AEA048
+       call      qword ptr [7FFAB51EC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
+       jmp       near ptr M13_L00
+M13_L14:
+       mov       rcx,rsi
+       mov       rdx,7FFAB5AEA088
+       call      qword ptr [7FFAB51EC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
+       mov       r11,rax
+       jmp       near ptr M13_L01
+M13_L15:
+       mov       r13d,[rbx+8]
+       add       r13d,r13d
+       jmp       near ptr M13_L04
+M13_L16:
+       mov       rcx,rsi
+       mov       rdx,7FFAB5A91500
+       call      qword ptr [7FFAB51EC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
+       jmp       near ptr M13_L05
+M13_L17:
+       mov       rcx,rsi
+       mov       rdx,7FFAB5AEA0A0
+       call      qword ptr [7FFAB51EC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
+       mov       r11,rax
+       jmp       near ptr M13_L08
+M13_L18:
+       mov       r8d,[r14+10]
+       mov       r10,[r14+8]
+       cmp       [r10+8],r8d
+       jb        near ptr M13_L42
+       add       r10,10
+       jmp       short M13_L20
+M13_L19:
+       lea       r10,[r14+10]
+       mov       r8d,[r14+8]
+M13_L20:
+       mov       r9d,edi
+       mov       r11d,eax
+       add       r9,r11
+       mov       r8d,r8d
+       cmp       r9,r8
+       ja        short M13_L23
+       mov       r8d,edi
+       lea       r10,[r10+r8*8]
+       mov       r8d,eax
+       shl       r8,3
+       cmp       r8,4000
+       ja        near ptr M13_L44
+       mov       rcx,rdx
+       mov       rdx,r10
+       call      00007FFB14E106F0
+       cmp       dword ptr [7FFB15153B10],0
+       jne       near ptr M13_L43
+M13_L21:
+       mov       rcx,[rbp+10]
+       add       [rcx+10],r15d
+       inc       dword ptr [rcx+14]
+M13_L22:
+       add       rsp,48
+       pop       rbx
+       pop       rsi
+       pop       rdi
+       pop       r12
+       pop       r13
+       pop       r14
+       pop       r15
        pop       rbp
        ret
-; Total bytes of code 130
+M13_L23:
+       call      qword ptr [7FFAB5357198]
+       int       3
+M13_L24:
+       mov       ecx,17
+       call      qword ptr [7FFAB540C228]
+       int       3
+M13_L25:
+       mov       r11,7FFAB51314E0
+       call      qword ptr [r11]
+       mov       r15d,eax
+       jmp       near ptr M13_L02
+M13_L26:
+       xor       r15d,r15d
+       jmp       near ptr M13_L03
+M13_L27:
+       mov       rcx,rdi
+       call      qword ptr [r11]
+       mov       r15d,eax
+       jmp       near ptr M13_L03
+M13_L28:
+       mov       ecx,7
+       mov       edx,0F
+       call      qword ptr [7FFAB5796D00]
+       int       3
+M13_L29:
+       call      CORINFO_HELP_POLL_GC
+       jmp       near ptr M13_L06
+M13_L30:
+       mov       rcx,rax
+       call      qword ptr [7FFAB58B5410]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
+       jmp       near ptr M13_L06
+M13_L31:
+       mov       rcx,rax
+       call      qword ptr [7FFAB51E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       jmp       near ptr M13_L06
+M13_L32:
+       xor       r12d,r12d
+       jmp       short M13_L34
+M13_L33:
+       mov       rcx,rbx
+       xor       edx,edx
+       call      qword ptr [7FFAB579F6A8]; System.Array.GetLowerBound(Int32)
+       mov       r12d,eax
+M13_L34:
+       mov       rcx,r13
+       xor       edx,edx
+       call      qword ptr [7FFAB579F6A8]; System.Array.GetLowerBound(Int32)
+       mov       r9d,eax
+       mov       [rsp+20],r14d
+       xor       ecx,ecx
+       mov       [rsp+28],ecx
+       mov       rcx,rbx
+       mov       edx,r12d
+       mov       r8,r13
+       call      qword ptr [7FFAB579F6C0]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
+       jmp       near ptr M13_L06
+M13_L35:
+       mov       rdx,[rsi+30]
+       mov       rdx,[rdx]
+       mov       rdx,[rdx+90]
+       test      rdx,rdx
+       je        short M13_L36
+       jmp       short M13_L37
+M13_L36:
+       mov       rcx,rsi
+       mov       rdx,7FFAB5A93190
+       call      qword ptr [7FFAB51EC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
+       mov       rdx,rax
+M13_L37:
+       mov       rcx,rdx
+       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
+       mov       rdx,[rax]
+       mov       rcx,[rbp+10]
+       lea       rcx,[rcx+8]
+       call      CORINFO_HELP_ASSIGN_REF
+       jmp       near ptr M13_L07
+M13_L38:
+       mov       rcx,r11
+       mov       r11,7FFAB51314E8
+       call      qword ptr [r11]
+       jmp       near ptr M13_L09
+M13_L39:
+       xor       eax,eax
+       jmp       near ptr M13_L10
+M13_L40:
+       or        ebx,eax
+       jne       near ptr M13_L23
+       xor       edx,edx
+       xor       eax,eax
+       jmp       near ptr M13_L11
+M13_L41:
+       call      qword ptr [7FFAB5A77D20]
+       int       3
+M13_L42:
+       call      qword ptr [7FFAB5407A08]
+       int       3
+M13_L43:
+       call      CORINFO_HELP_POLL_GC
+       jmp       near ptr M13_L21
+M13_L44:
+       mov       rcx,rdx
+       mov       rdx,r10
+       call      qword ptr [7FFAB58B5410]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
+       jmp       near ptr M13_L21
+M13_L45:
+       mov       rcx,rdi
+       mov       rdx,rsi
+       mov       r8d,ebx
+       call      qword ptr [r11]
+       jmp       near ptr M13_L21
+M13_L46:
+       mov       rdx,[rsi+30]
+       mov       rdx,[rdx]
+       mov       r11,[rdx+0B0]
+       test      r11,r11
+       je        short M13_L47
+       jmp       short M13_L48
+M13_L47:
+       mov       rcx,rsi
+       mov       rdx,7FFAB5AEA058
+       call      qword ptr [7FFAB51EC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
+       mov       r11,rax
+M13_L48:
+       mov       rcx,rbx
+       call      qword ptr [r11]
+       mov       [rbp-48],rax
+M13_L49:
+       mov       rcx,[rbp-48]
+       mov       r11,7FFAB51314D0
+       call      qword ptr [r11]
+       test      eax,eax
+       je        short M13_L53
+       mov       rcx,[rsi+30]
+       mov       rcx,[rcx]
+       mov       r11,[rcx+0B8]
+       test      r11,r11
+       je        short M13_L50
+       jmp       short M13_L51
+M13_L50:
+       mov       rcx,rsi
+       mov       rdx,7FFAB5AEA070
+       call      qword ptr [7FFAB51EC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
+       mov       r11,rax
+M13_L51:
+       mov       rcx,[rbp-48]
+       call      qword ptr [r11]
+       mov       rcx,[rbp+10]
+       inc       dword ptr [rcx+14]
+       mov       r8,[rcx+8]
+       mov       ebx,[rcx+10]
+       cmp       [r8+8],ebx
+       jbe       short M13_L52
+       lea       edx,[rbx+1]
+       mov       [rcx+10],edx
+       mov       edx,ebx
+       mov       rcx,r8
+       mov       r8,rax
+       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
+       jmp       short M13_L49
+M13_L52:
+       mov       rdx,rax
+       call      qword ptr [7FFAB535E3D0]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].AddWithResize(System.__Canon)
+       jmp       short M13_L49
+M13_L53:
+       mov       rcx,[rbp-48]
+       mov       r11,7FFAB51314D8
+       call      qword ptr [r11]
+       jmp       near ptr M13_L22
+M13_L54:
+       call      CORINFO_HELP_OVERFLOW
+       int       3
+       sub       rsp,38
+       cmp       qword ptr [rbp-48],0
+       je        short M13_L55
+       mov       rcx,[rbp-48]
+       mov       r11,7FFAB51314D8
+       call      qword ptr [r11]
+M13_L55:
+       nop
+       add       rsp,38
+       ret
+; Total bytes of code 1608
```
**Diff for AddDistinct method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddDistinct()
        push      rbp
        sub       rsp,30
        lea       rbp,[rsp+30]
        xor       eax,eax
        mov       [rbp-8],rax
        mov       [rbp+10],rcx
        mov       rax,[rbp+10]
        mov       rdx,[rax+2F0]
        mov       rax,[rbp+10]
        mov       r8,[rax+2F8]
-       mov       rcx,7FFAB5A13658
-       call      qword ptr [7FFAB59C7E10]; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddDistinct[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Collections.Generic.IEnumerable`1<System.__Canon>)
+       mov       rcx,7FFAB5B30548
+       call      qword ptr [7FFAB5A0FA38]; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddDistinct[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Collections.Generic.IEnumerable`1<System.__Canon>)
        mov       [rbp-8],rax
        mov       rcx,[rbp+10]
        mov       r8,[rbp-8]
-       mov       rdx,7FFAB5A13770
-       call      qword ptr [7FFAB59C7E40]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
+       mov       rdx,7FFAB5B30660
+       call      qword ptr [7FFAB5A0FA68]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
        nop
        add       rsp,30
        pop       rbp
        ret
 ; Total bytes of code 93
 ; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddDistinct[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Collections.Generic.IEnumerable`1<System.__Canon>)
-; 			if (collection is null)
-; 			^^^^^^^^^^^^^^^^^^^^^^^
-; 				return [];
-; 				^^^^^^^^^^
-; 			if (items is null)
-; 			^^^^^^^^^^^^^^^^^^
-; 				return collection;
-; 				^^^^^^^^^^^^^^^^^^
-; 			var itemsList = items as ICollection<T> ?? [.. items];
-; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
-; 			if (itemsList.Count == 0)
-; 			^^^^^^^^^^^^^^^^^^^^^^^^^
-; 				return collection;
-; 				^^^^^^^^^^^^^^^^^^
-; 			var hashSet = new HashSet<T>(collection);
-; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
-; 			_ = hashSet.AddRange(itemsList);
-; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
        push      rbp
-       sub       rsp,0E0
-       lea       rbp,[rsp+0E0]
+       sub       rsp,0D0
+       lea       rbp,[rsp+0D0]
        vxorps    xmm4,xmm4,xmm4
-       vmovdqu   ymmword ptr [rbp-70],ymm4
        vmovdqu   ymmword ptr [rbp-50],ymm4
        vmovdqu   ymmword ptr [rbp-30],ymm4
        xor       eax,eax
        mov       [rbp-10],rax
        mov       [rbp-8],rcx
        mov       [rbp+10],rcx
        mov       [rbp+18],rdx
        mov       [rbp+20],r8
+; 			if (collection is null)
+; 			^^^^^^^^^^^^^^^^^^^^^^^
        cmp       qword ptr [rbp+18],0
        jne       short M01_L02
-       mov       rcx,7FFAB5B4E380
-       call      CORINFO_HELP_COUNTPROFILE32
+; 				return [];
+; 				^^^^^^^^^^
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
-       mov       [rbp-78],rax
-       mov       rax,[rbp-78]
+       mov       [rbp-68],rax
+       mov       rax,[rbp-68]
        cmp       qword ptr [rax+8],38
        jle       short M01_L00
-       mov       rax,[rbp-78]
+       mov       rax,[rbp-68]
        mov       rax,[rax+38]
-       mov       [rbp-80],rax
-       cmp       qword ptr [rbp-80],0
+       mov       [rbp-70],rax
+       cmp       qword ptr [rbp-70],0
        je        short M01_L00
-       mov       rax,[rbp-80]
+       mov       rax,[rbp-70]
        mov       [rbp-60],rax
        jmp       short M01_L01
 M01_L00:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59F7930
-       call      qword ptr [7FFAB540C3F0]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5B40AD8
+       call      qword ptr [7FFAB5417B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-60],rax
 M01_L01:
        mov       rcx,[rbp-60]
-       call      qword ptr [7FFAB557D350]; System.Array.Empty[[System.__Canon, System.Private.CoreLib]]()
+       call      qword ptr [7FFAB555C4C8]; System.Array.Empty[[System.__Canon, System.Private.CoreLib]]()
        nop
-       add       rsp,0E0
+       add       rsp,0D0
        pop       rbp
        ret
+; 			if (items is null)
+; 			^^^^^^^^^^^^^^^^^^
 M01_L02:
        cmp       qword ptr [rbp+20],0
        jne       short M01_L03
-       mov       rcx,7FFAB5B4E384
-       call      CORINFO_HELP_COUNTPROFILE32
+; 				return collection;
+; 				^^^^^^^^^^^^^^^^^^
        mov       rax,[rbp+18]
-       add       rsp,0E0
+       add       rsp,0D0
        pop       rbp
        ret
+; 			var itemsList = items as ICollection<T> ?? [.. items];
+; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 M01_L03:
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       rax,[rax+10]
-       mov       [rbp-88],rax
-       cmp       qword ptr [rbp-88],0
+       mov       [rbp-78],rax
+       cmp       qword ptr [rbp-78],0
        je        short M01_L04
-       mov       rax,[rbp-88]
+       mov       rax,[rbp-78]
        mov       [rbp-18],rax
        jmp       short M01_L05
 M01_L04:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59F6FE8
-       call      qword ptr [7FFAB540C3F0]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5B400B0
+       call      qword ptr [7FFAB5417B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-18],rax
 M01_L05:
        mov       rcx,[rbp-18]
        mov       rdx,[rbp+20]
-       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
+       call      qword ptr [7FFAB536F618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
        mov       [rbp-20],rax
        mov       rax,[rbp-20]
        mov       [rbp-28],rax
        cmp       qword ptr [rbp-20],0
        jne       near ptr M01_L08
-       mov       rcx,7FFAB5B4E388
-       call      CORINFO_HELP_COUNTPROFILE32
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
-       mov       [rbp-90],rax
-       mov       rax,[rbp-90]
+       mov       [rbp-80],rax
+       mov       rax,[rbp-80]
        cmp       qword ptr [rax+8],30
        jle       short M01_L06
-       mov       rax,[rbp-90]
+       mov       rax,[rbp-80]
        mov       rax,[rax+30]
-       mov       [rbp-98],rax
-       cmp       qword ptr [rbp-98],0
+       mov       [rbp-88],rax
+       cmp       qword ptr [rbp-88],0
        je        short M01_L06
-       mov       rax,[rbp-98]
+       mov       rax,[rbp-88]
        mov       [rbp-58],rax
        jmp       short M01_L07
 M01_L06:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59F78F0
-       call      qword ptr [7FFAB540C3F0]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5B40AB0
+       call      qword ptr [7FFAB5417B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-58],rax
 M01_L07:
        mov       rcx,[rbp-58]
        call      CORINFO_HELP_NEWSFAST
        mov       [rbp-50],rax
        mov       rcx,[rbp-50]
-       call      qword ptr [7FFAB540EA30]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]]..ctor()
+       call      qword ptr [7FFAB541DBA8]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]]..ctor()
        mov       rcx,[rbp-50]
        mov       rdx,[rbp+20]
        cmp       [rcx],ecx
-       call      qword ptr [7FFAB5625308]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].AddRange(System.Collections.Generic.IEnumerable`1<System.__Canon>)
+       call      qword ptr [7FFAB5614480]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].AddRange(System.Collections.Generic.IEnumerable`1<System.__Canon>)
        mov       rax,[rbp-50]
        mov       [rbp-28],rax
 M01_L08:
        mov       rax,[rbp-28]
        mov       [rbp-10],rax
+; 			if (itemsList.Count == 0)
+; 			^^^^^^^^^^^^^^^^^^^^^^^^^
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       rax,[rax+18]
-       mov       [rbp-0A0],rax
-       cmp       qword ptr [rbp-0A0],0
+       mov       [rbp-90],rax
+       cmp       qword ptr [rbp-90],0
        je        short M01_L09
-       mov       rax,[rbp-0A0]
+       mov       rax,[rbp-90]
        mov       [rbp-30],rax
        jmp       short M01_L10
 M01_L09:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59F7068
-       call      qword ptr [7FFAB540C3F0]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5B40228
+       call      qword ptr [7FFAB5417B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-30],rax
 M01_L10:
-       mov       rax,[rbp-10]
-       mov       [rbp-68],rax
-       mov       rcx,[rbp-68]
-       mov       rdx,7FFAB5B4E390
-       call      CORINFO_HELP_CLASSPROFILE32
-       mov       rax,[rbp-68]
-       mov       [rbp-70],rax
-       mov       rcx,[rbp-70]
+       mov       rcx,[rbp-10]
        mov       r11,[rbp-30]
        mov       rax,[rbp-30]
        call      qword ptr [rax]
        test      eax,eax
        jne       short M01_L11
-       mov       rcx,7FFAB5B4E498
-       call      CORINFO_HELP_COUNTPROFILE32
+; 				return collection;
+; 				^^^^^^^^^^^^^^^^^^
        mov       rax,[rbp+18]
-       add       rsp,0E0
+       add       rsp,0D0
        pop       rbp
        ret
+; 			var hashSet = new HashSet<T>(collection);
+; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
 M01_L11:
-       mov       rcx,7FFAB5B4E49C
-       call      CORINFO_HELP_COUNTPROFILE32
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       rax,[rax+20]
-       mov       [rbp-0A8],rax
-       cmp       qword ptr [rbp-0A8],0
+       mov       [rbp-98],rax
+       cmp       qword ptr [rbp-98],0
        je        short M01_L12
-       mov       rax,[rbp-0A8]
+       mov       rax,[rbp-98]
        mov       [rbp-40],rax
        jmp       short M01_L13
 M01_L12:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59F7320
-       call      qword ptr [7FFAB540C3F0]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5B404E0
+       call      qword ptr [7FFAB5417B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-40],rax
 M01_L13:
        mov       rcx,[rbp-40]
        call      CORINFO_HELP_NEWSFAST
        mov       [rbp-38],rax
        mov       rcx,[rbp-38]
        mov       rdx,[rbp+18]
-       call      qword ptr [7FFAB59C7EE8]; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]]..ctor(System.Collections.Generic.IEnumerable`1<System.__Canon>)
+       call      qword ptr [7FFAB5A0FB10]; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]]..ctor(System.Collections.Generic.IEnumerable`1<System.__Canon>)
+; 			_ = hashSet.AddRange(itemsList);
+; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
        mov       rax,[rbp+10]
        mov       rax,[rax+18]
        mov       rax,[rax+28]
-       mov       [rbp-0B0],rax
-       cmp       qword ptr [rbp-0B0],0
+       mov       [rbp-0A0],rax
+       cmp       qword ptr [rbp-0A0],0
        je        short M01_L14
-       mov       rax,[rbp-0B0]
+       mov       rax,[rbp-0A0]
        mov       [rbp-48],rax
        jmp       short M01_L15
 M01_L14:
        mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59F76C0
-       call      qword ptr [7FFAB540C3F0]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5B40880
+       call      qword ptr [7FFAB5417B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-48],rax
 M01_L15:
        xor       eax,eax
        mov       [rsp+20],rax
        mov       rcx,[rbp-48]
        mov       rdx,[rbp-38]
        mov       r8,[rbp-10]
        mov       r9d,1
-       call      qword ptr [7FFAB59C7E70]; DotNetTips.Spargine.Extensions.CollectionExtensions.AddRange[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.ICollection`1<System.__Canon>, System.Collections.Generic.IEnumerable`1<System.__Canon>, Boolean, System.Collections.Generic.IEqualityComparer`1<System.__Canon>)
+       call      qword ptr [7FFAB5A0FAB0]; DotNetTips.Spargine.Extensions.CollectionExtensions.AddRange[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.ICollection`1<System.__Canon>, System.Collections.Generic.IEnumerable`1<System.__Canon>, Boolean, System.Collections.Generic.IEqualityComparer`1<System.__Canon>)
        mov       rax,[rbp-38]
-       add       rsp,0E0
+       add       rsp,0D0
        pop       rbp
        ret
-; Total bytes of code 841
+; Total bytes of code 709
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
-       mov       rdx,7FFAB59F8D20
-       call      qword ptr [7FFAB540C3F0]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       rdx,7FFAB5B421A8
+       call      qword ptr [7FFAB5417B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
        mov       [rbp-10],rax
 M02_L01:
        mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB59CC2A0]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
+       call      qword ptr [7FFAB5A0FF18]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
        mov       [rbp-18],rax
        mov       rcx,[rbp-18]
        lea       r8,[rbp+20]
        mov       rdx,[rbp-10]
        cmp       [rcx],ecx
-       call      qword ptr [7FFAB59CC258]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
+       call      qword ptr [7FFAB5A0FED0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
        nop
        add       rsp,40
        pop       rbp
        ret
 ; Total bytes of code 130
```
**Diff for AddDistinct method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddDistinct()
        push      rbp
-       push      r15
-       push      r14
-       push      r13
-       push      r12
-       push      rdi
-       push      rsi
-       push      rbx
-       sub       rsp,78
-       lea       rbp,[rsp+0B0]
+       sub       rsp,30
+       lea       rbp,[rsp+30]
        xor       eax,eax
-       mov       [rbp-50],rax
-       mov       rbx,rcx
-       mov       rsi,[rbx+2F0]
-       mov       rdi,[rbx+2F8]
-       test      rsi,rsi
-       je        near ptr M00_L60
-       test      rdi,rdi
-       je        near ptr M00_L61
-       mov       rdx,rdi
-       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
-       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
-       mov       r14,rax
-       test      r14,r14
-       je        near ptr M00_L62
-M00_L00:
-       mov       rcx,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
-       cmp       [r14],rcx
-       jne       near ptr M00_L63
-       mov       edi,[r14+10]
-M00_L01:
-       test      edi,edi
-       je        near ptr M00_L61
-       mov       rcx,offset MT_System.Collections.Generic.HashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
-       call      CORINFO_HELP_NEWSFAST
-       mov       rdi,rax
-       mov       rcx,2691EC02AD0
-       mov       rdx,[rcx]
-       lea       rcx,[rdi+18]
-       call      CORINFO_HELP_ASSIGN_REF
-       mov       rdx,rsi
-       mov       rcx,offset MT_System.Collections.Generic.HashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
-       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
-       mov       r15,rax
-       test      r15,r15
-       jne       near ptr M00_L64
-M00_L02:
-       mov       rdx,rsi
-       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
-       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
-       test      rax,rax
-       je        near ptr M00_L04
-       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
-       cmp       [rax],rcx
-       jne       near ptr M00_L65
-       mov       ecx,[rax+8]
-M00_L03:
-       test      ecx,ecx
-       jle       short M00_L04
-       call      qword ptr [7FFAB51E5A88]; System.Collections.HashHelpers.GetPrime(Int32)
-       mov       r15d,eax
-       movsxd    rdx,r15d
-       mov       rcx,offset MT_System.Int32[]
-       call      CORINFO_HELP_NEWARR_1_VC
-       mov       r13,rax
-       movsxd    rdx,r15d
-       mov       rcx,offset MT_System.Collections.Generic.HashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Entry[]
-       call      CORINFO_HELP_NEWARR_1_VC
-       mov       r12,rax
-       mov       dword ptr [rdi+2C],0FFFFFFFF
-       lea       rcx,[rdi+8]
-       mov       rdx,r13
-       call      CORINFO_HELP_ASSIGN_REF
-       lea       rcx,[rdi+10]
-       mov       rdx,r12
-       call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,0FFFFFFFFFFFFFFFF
-       mov       ecx,r15d
-       xor       edx,edx
-       div       rcx
-       inc       rax
-       mov       [rdi+20],rax
-M00_L04:
-       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
-       cmp       [rsi],rcx
-       jne       near ptr M00_L67
-       mov       r15d,[rsi+8]
-       test      r15d,r15d
-       jne       near ptr M00_L59
-       test      byte ptr [7FFAB59AC2B0],1
-       je        near ptr M00_L66
-M00_L05:
-       mov       rcx,2691EC02C00
-       mov       r13,[rcx]
-M00_L06:
-       mov       [rbp-58],r13
-M00_L07:
-       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
-       mov       r13,[rbp-58]
-       cmp       [r13],rcx
-       jne       near ptr M00_L27
-       mov       ecx,[r13+8]
-       inc       ecx
-       cmp       ecx,[r13+0C]
-       jae       near ptr M00_L18
-       mov       [r13+8],ecx
-       mov       ecx,[r13+8]
-       cmp       ecx,[r13+0C]
-       jae       near ptr M00_L28
-       mov       r11,[r13+10]
-       cmp       ecx,[r11+8]
-       jae       near ptr M00_L30
-       mov       rsi,[r11+rcx*8+10]
-M00_L08:
-       cmp       qword ptr [rdi+8],0
-       je        near ptr M00_L20
-M00_L09:
-       mov       r15,[rdi+10]
-       mov       r12,[rdi+18]
+       mov       [rbp-8],rax
+       mov       [rbp+10],rcx
+       mov       rax,[rbp+10]
+       mov       rdx,[rax+2F0]
+       mov       rax,[rbp+10]
+       mov       r8,[rax+2F8]
+       mov       rcx,7FFAB5B30548
+       call      qword ptr [7FFAB5A0FA38]; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddDistinct[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Collections.Generic.IEnumerable`1<System.__Canon>)
+       mov       [rbp-8],rax
+       mov       rcx,[rbp+10]
+       mov       r8,[rbp-8]
+       mov       rdx,7FFAB5B30660
+       call      qword ptr [7FFAB5A0FA68]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
+       nop
+       add       rsp,30
+       pop       rbp
+       ret
+; Total bytes of code 93
+; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddDistinct[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Collections.Generic.IEnumerable`1<System.__Canon>)
+       push      rbp
+       sub       rsp,0D0
+       lea       rbp,[rsp+0D0]
+       vxorps    xmm4,xmm4,xmm4
+       vmovdqu   ymmword ptr [rbp-50],ymm4
+       vmovdqu   ymmword ptr [rbp-30],ymm4
        xor       eax,eax
-       mov       [rbp-3C],eax
-       test      rsi,rsi
-       je        near ptr M00_L21
-       mov       rcx,offset MT_System.Collections.Generic.GenericEqualityComparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
-       cmp       [r12],rcx
-       jne       near ptr M00_L22
-       mov       rdx,[rsi+28]
-       test      rdx,rdx
-       je        short M00_L10
-       mov       rcx,2691EC00068
-       mov       rcx,[rcx]
-       mov       r8,[rcx]
-       mov       r8,[r8+48]
-       call      qword ptr [r8+18]
-       mov       ecx,eax
-       jmp       short M00_L11
-M00_L10:
-       xor       ecx,ecx
-M00_L11:
-       mov       r10d,ecx
-M00_L12:
-       mov       [rbp-40],r10d
-       mov       rdx,[rdi+8]
-       mov       ecx,r10d
-       imul      rcx,[rdi+20]
-       shr       rcx,20
-       inc       rcx
-       mov       r8d,[rdx+8]
-       mov       r11d,r8d
-       imul      rcx,r11
-       shr       rcx,20
-       cmp       ecx,r8d
-       jae       near ptr M00_L30
-       mov       ecx,ecx
-       lea       r9,[rdx+rcx*4+10]
-       mov       [rbp-68],r9
-       mov       r11d,[r9]
-       dec       r11d
-       jns       near ptr M00_L16
-M00_L13:
-       cmp       dword ptr [rdi+30],0
-       jg        near ptr M00_L24
-       mov       edx,[rdi+28]
-       mov       [rbp-44],edx
-       cmp       [r15+8],edx
-       je        near ptr M00_L25
-M00_L14:
-       mov       edx,[rbp-44]
-       mov       r15d,edx
-       lea       ecx,[r15+1]
-       mov       [rdi+28],ecx
-       mov       rcx,[rdi+10]
-       mov       r8,rcx
-M00_L15:
-       cmp       r15d,[r8+8]
-       jae       near ptr M00_L30
-       mov       ecx,r15d
-       shl       rcx,4
-       mov       [rbp-60],r8
-       lea       rcx,[r8+rcx+10]
-       mov       [rcx+8],r10d
-       mov       r9,[rbp-68]
-       mov       edx,[r9]
-       dec       edx
-       mov       [rcx+0C],edx
-       mov       rdx,rsi
-       call      CORINFO_HELP_ASSIGN_REF
-       inc       r15d
-       mov       rdx,[rbp-68]
-       mov       [rdx],r15d
-       inc       dword ptr [rdi+34]
-       cmp       dword ptr [rbp-3C],64
-       jbe       near ptr M00_L07
-       jmp       near ptr M00_L26
-M00_L16:
-       cmp       r11d,[r15+8]
-       jae       near ptr M00_L30
-       mov       edx,r11d
-       shl       rdx,4
-       lea       r11,[r15+rdx+10]
-       mov       [rbp-70],r11
-       cmp       [r11+8],r10d
-       je        short M00_L23
-M00_L17:
-       mov       r11d,[r11+0C]
-       mov       eax,[rbp-3C]
-       inc       eax
-       mov       [rbp-3C],eax
-       cmp       [r15+8],eax
-       jb        near ptr M00_L29
-       test      r11d,r11d
-       mov       r10d,[rbp-40]
-       jge       short M00_L16
-       jmp       near ptr M00_L13
-M00_L18:
-       mov       eax,[r13+0C]
-       mov       [r13+8],eax
-       jmp       near ptr M00_L31
-M00_L19:
-       mov       rcx,r13
-       mov       r11,7FFAB5131518
-       call      qword ptr [r11]
-       mov       rsi,rax
-       jmp       near ptr M00_L08
-M00_L20:
-       mov       rcx,rdi
-       xor       edx,edx
-       call      qword ptr [7FFAB51EE8C8]; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]].Initialize(Int32)
-       jmp       near ptr M00_L09
-M00_L21:
-       xor       r10d,r10d
-       jmp       near ptr M00_L12
-M00_L22:
-       mov       rcx,r12
-       mov       rdx,rsi
-       mov       r11,7FFAB5131528
-       call      qword ptr [r11]
-       mov       ecx,eax
-       jmp       near ptr M00_L11
-M00_L23:
-       mov       rdx,[r11]
-       mov       rcx,r12
-       mov       r8,rsi
-       mov       r11,7FFAB5131530
-       call      qword ptr [r11]
-       test      eax,eax
-       mov       r11,[rbp-70]
-       jne       near ptr M00_L07
-       jmp       near ptr M00_L17
-M00_L24:
-       mov       ecx,[rdi+2C]
-       mov       r8d,ecx
-       dec       dword ptr [rdi+30]
-       mov       ecx,[rdi+2C]
-       cmp       ecx,[r15+8]
-       jae       near ptr M00_L30
-       shl       rcx,4
-       mov       ecx,[r15+rcx+1C]
-       neg       ecx
-       add       ecx,0FFFFFFFD
-       mov       [rdi+2C],ecx
-       mov       eax,r8d
-       mov       r8,r15
-       mov       r15d,eax
-       jmp       near ptr M00_L15
-M00_L25:
-       mov       ecx,[rdi+28]
-       call      qword ptr [7FFAB5355020]; System.Collections.HashHelpers.ExpandPrime(Int32)
-       mov       edx,eax
-       mov       rcx,rdi
-       xor       r8d,r8d
-       call      qword ptr [7FFAB554DB78]; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]].Resize(Int32, Boolean)
-       mov       rcx,[rdi+8]
-       mov       r15d,[rbp-40]
-       mov       edx,r15d
-       imul      rdx,[rdi+20]
-       shr       rdx,20
-       inc       rdx
-       mov       eax,[rcx+8]
-       imul      rdx,rax
-       shr       rdx,20
-       cmp       edx,[rcx+8]
-       jae       near ptr M00_L30
-       mov       edx,edx
-       lea       r9,[rcx+rdx*4+10]
-       mov       rax,r9
+       mov       [rbp-10],rax
+       mov       [rbp-8],rcx
+       mov       [rbp+10],rcx
+       mov       [rbp+18],rdx
+       mov       [rbp+20],r8
+; 			if (collection is null)
+; 			^^^^^^^^^^^^^^^^^^^^^^^
+       cmp       qword ptr [rbp+18],0
+       jne       short M01_L02
+; 				return [];
+; 				^^^^^^^^^^
+       mov       rax,[rbp+10]
+       mov       rax,[rax+18]
        mov       [rbp-68],rax
-       mov       r10d,r15d
-       jmp       near ptr M00_L14
-M00_L26:
-       mov       r15,[rbp-60]
-       mov       rdx,r12
-       mov       rcx,offset MT_System.Collections.Generic.NonRandomizedStringEqualityComparer
-       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
-       test      rax,rax
-       je        near ptr M00_L07
-       mov       edx,[r15+8]
-       mov       rcx,rdi
-       mov       r8d,1
-       call      qword ptr [7FFAB554DB78]; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]].Resize(Int32, Boolean)
-       mov       rcx,rdi
-       mov       rdx,rsi
-       call      qword ptr [7FFAB51EE988]; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]].FindItemIndex(System.__Canon)
-       jmp       near ptr M00_L07
-M00_L27:
-       mov       rcx,r13
-       mov       r11,7FFAB5131510
-       call      qword ptr [r11]
-       test      eax,eax
-       jne       near ptr M00_L19
-       jmp       near ptr M00_L68
-M00_L28:
-       call      qword ptr [7FFAB59CC558]
-       int       3
-M00_L29:
-       call      qword ptr [7FFAB5407A08]
-       int       3
-M00_L30:
-       call      CORINFO_HELP_RNGCHKFAIL
-       int       3
-M00_L31:
-       mov       ecx,[rdi+28]
-       test      ecx,ecx
-       jle       short M00_L32
-       mov       rax,[rdi+10]
-       mov       eax,[rax+8]
-       xor       edx,edx
-       div       ecx
-       cmp       eax,3
-       jg        near ptr M00_L69
-M00_L32:
-       mov       rcx,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
-       cmp       [r14],rcx
-       jne       near ptr M00_L71
-       cmp       dword ptr [r14+10],0
-       je        near ptr M00_L70
-       mov       rcx,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
-       call      CORINFO_HELP_NEWSFAST
-       mov       r13,rax
-       mov       esi,[r14+14]
-       lea       rcx,[r13+8]
-       mov       rdx,r14
-       call      CORINFO_HELP_ASSIGN_REF
-       xor       ecx,ecx
-       mov       [r13+10],rcx
-       mov       [r13+18],esi
-       mov       [r13+1C],ecx
-M00_L33:
-       mov       [rbp-78],r13
-M00_L34:
-       mov       rdx,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
-       mov       rcx,[rbp-78]
-       cmp       [rcx],rdx
-       jne       near ptr M00_L54
-       mov       rdx,[rcx]
-       add       rcx,8
-       call      qword ptr [7FFAB54044E0]; System.Collections.Generic.List`1+Enumerator[[System.__Canon, System.Private.CoreLib]].MoveNext()
-M00_L35:
-       test      eax,eax
-       je        near ptr M00_L57
-       mov       rcx,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
-       mov       rax,[rbp-78]
-       cmp       [rax],rcx
-       jne       near ptr M00_L46
-       mov       rsi,[rax+10]
-M00_L36:
-       cmp       qword ptr [rdi+8],0
-       je        near ptr M00_L47
-M00_L37:
-       mov       r14,[rdi+10]
-       mov       r15,[rdi+18]
-       xor       r13d,r13d
-       test      rsi,rsi
-       je        near ptr M00_L48
-       mov       rcx,offset MT_System.Collections.Generic.GenericEqualityComparer<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
-       cmp       [r15],rcx
-       jne       near ptr M00_L49
-       mov       rdx,[rsi+28]
-       test      rdx,rdx
-       je        short M00_L38
-       mov       rcx,2691EC00068
-       mov       rcx,[rcx]
-       mov       r8,[rcx]
-       mov       r8,[r8+48]
-       call      qword ptr [r8+18]
-       mov       ecx,eax
-       mov       rax,[rbp-78]
-       jmp       short M00_L39
-M00_L38:
-       xor       ecx,ecx
-M00_L39:
-       mov       r12d,ecx
-M00_L40:
-       mov       rdx,[rdi+8]
-       mov       ecx,r12d
-       imul      rcx,[rdi+20]
-       shr       rcx,20
-       inc       rcx
-       mov       r8d,[rdx+8]
-       imul      rcx,r8
-       shr       rcx,20
-       cmp       ecx,[rdx+8]
-       jae       near ptr M00_L56
-       mov       ecx,ecx
-       lea       r10,[rdx+rcx*4+10]
-       mov       [rbp-88],r10
-       mov       r9d,[r10]
-       dec       r9d
-       jns       near ptr M00_L44
-M00_L41:
-       cmp       dword ptr [rdi+30],0
-       jg        near ptr M00_L51
-       mov       edx,[rdi+28]
-       mov       [rbp-48],edx
-       cmp       [r14+8],edx
-       je        near ptr M00_L52
-M00_L42:
-       mov       edx,[rbp-48]
-       mov       r14d,edx
-       lea       ecx,[r14+1]
-       mov       [rdi+28],ecx
-       mov       rcx,[rdi+10]
-       mov       r8,rcx
-M00_L43:
-       cmp       r14d,[r8+8]
-       jae       near ptr M00_L56
-       mov       ecx,r14d
-       shl       rcx,4
-       mov       [rbp-80],r8
-       lea       rcx,[r8+rcx+10]
-       mov       [rcx+8],r12d
-       mov       r10,[rbp-88]
-       mov       edx,[r10]
-       dec       edx
-       mov       [rcx+0C],edx
-       mov       rdx,rsi
-       call      CORINFO_HELP_ASSIGN_REF
-       inc       r14d
-       mov       r12,[rbp-88]
-       mov       [r12],r14d
-       inc       dword ptr [rdi+34]
-       cmp       r13d,64
-       jbe       near ptr M00_L34
-       jmp       near ptr M00_L53
-M00_L44:
-       cmp       r9d,[r14+8]
-       jae       near ptr M00_L56
-       mov       edx,r9d
-       shl       rdx,4
-       lea       r9,[r14+rdx+10]
-       mov       [rbp-90],r9
-       cmp       [r9+8],r12d
-       je        short M00_L50
-M00_L45:
-       mov       rax,[rbp-78]
-       mov       r9d,[r9+0C]
-       inc       r13d
-       cmp       [r14+8],r13d
-       jb        near ptr M00_L55
-       test      r9d,r9d
-       jge       short M00_L44
-       jmp       near ptr M00_L41
-M00_L46:
-       mov       rcx,rax
-       mov       r11,7FFAB5131570
-       call      qword ptr [r11]
-       mov       rsi,rax
-       mov       rax,[rbp-78]
-       jmp       near ptr M00_L36
-M00_L47:
-       mov       rcx,rdi
-       xor       edx,edx
-       call      qword ptr [7FFAB51EE8C8]; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]].Initialize(Int32)
-       mov       rax,[rbp-78]
-       jmp       near ptr M00_L37
-M00_L48:
-       xor       r12d,r12d
-       jmp       near ptr M00_L40
-M00_L49:
-       mov       rcx,r15
-       mov       rdx,rsi
-       mov       r11,7FFAB5131580
-       call      qword ptr [r11]
-       mov       ecx,eax
-       mov       rax,[rbp-78]
-       jmp       near ptr M00_L39
-M00_L50:
-       mov       rdx,[r9]
-       mov       rcx,r15
-       mov       r8,rsi
-       mov       r11,7FFAB5131588
-       call      qword ptr [r11]
-       test      eax,eax
-       mov       r9,[rbp-90]
-       je        near ptr M00_L45
-       jmp       near ptr M00_L34
-M00_L51:
-       mov       ecx,[rdi+2C]
-       mov       r8d,ecx
-       dec       dword ptr [rdi+30]
-       mov       ecx,[rdi+2C]
-       cmp       ecx,[r14+8]
-       jae       near ptr M00_L56
-       shl       rcx,4
-       mov       ecx,[r14+rcx+1C]
-       neg       ecx
-       add       ecx,0FFFFFFFD
-       mov       [rdi+2C],ecx
-       mov       ecx,r8d
-       mov       r8,r14
-       mov       r14d,ecx
-       jmp       near ptr M00_L43
-M00_L52:
-       mov       rcx,rdi
-       call      qword ptr [7FFAB5A744B0]; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]].Resize()
-       mov       rcx,[rdi+8]
-       mov       edx,r12d
-       imul      rdx,[rdi+20]
-       shr       rdx,20
-       inc       rdx
-       mov       eax,[rcx+8]
-       imul      rdx,rax
-       shr       rdx,20
-       cmp       edx,[rcx+8]
-       jae       short M00_L56
-       mov       edx,edx
-       lea       r10,[rcx+rdx*4+10]
-       mov       r14,r10
-       mov       [rbp-88],r14
-       mov       rax,[rbp-78]
-       jmp       near ptr M00_L42
-M00_L53:
-       mov       r14,[rbp-80]
-       mov       rdx,r15
-       mov       rcx,offset MT_System.Collections.Generic.NonRandomizedStringEqualityComparer
-       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
-       test      rax,rax
-       je        near ptr M00_L34
-       mov       edx,[r14+8]
-       mov       rcx,rdi
-       mov       r8d,1
-       call      qword ptr [7FFAB554DB78]; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]].Resize(Int32, Boolean)
-       mov       rcx,rdi
-       mov       rdx,rsi
-       call      qword ptr [7FFAB51EE988]; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]].FindItemIndex(System.__Canon)
-       jmp       near ptr M00_L34
-M00_L54:
-       mov       r11,7FFAB5131568
-       call      qword ptr [r11]
-       jmp       near ptr M00_L35
-M00_L55:
-       call      qword ptr [7FFAB5407A08]
-       int       3
-M00_L56:
-       call      CORINFO_HELP_RNGCHKFAIL
-       int       3
-M00_L57:
-       mov       rcx,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
-       mov       rax,[rbp-78]
-       cmp       [rax],rcx
-       jne       near ptr M00_L72
-M00_L58:
-       mov       [rbp-50],rdi
-       mov       rcx,[rbx+90]
-       lea       r8,[rbp-50]
-       mov       rdx,7FFAB59AFD80
-       cmp       [rcx],ecx
-       call      qword ptr [7FFAB59C7D98]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
+       mov       rax,[rbp-68]
+       cmp       qword ptr [rax+8],38
+       jle       short M01_L00
+       mov       rax,[rbp-68]
+       mov       rax,[rax+38]
+       mov       [rbp-70],rax
+       cmp       qword ptr [rbp-70],0
+       je        short M01_L00
+       mov       rax,[rbp-70]
+       mov       [rbp-60],rax
+       jmp       short M01_L01
+M01_L00:
+       mov       rcx,[rbp+10]
+       mov       rdx,7FFAB5B40AD8
+       call      qword ptr [7FFAB5417B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       [rbp-60],rax
+M01_L01:
+       mov       rcx,[rbp-60]
+       call      qword ptr [7FFAB555C4C8]; System.Array.Empty[[System.__Canon, System.Private.CoreLib]]()
        nop
-       add       rsp,78
-       pop       rbx
-       pop       rsi
-       pop       rdi
-       pop       r12
-       pop       r13
-       pop       r14
-       pop       r15
+       add       rsp,0D0
        pop       rbp
        ret
-M00_L59:
-       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
-       call      CORINFO_HELP_NEWSFAST
-       mov       r13,rax
-       mov       dword ptr [r13+8],0FFFFFFFF
-       mov       [r13+0C],r15d
-       lea       rcx,[r13+10]
-       mov       rdx,rsi
-       call      CORINFO_HELP_ASSIGN_REF
-       jmp       near ptr M00_L06
-M00_L60:
-       mov       rcx,offset MT_System.Array+EmptyArray<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
-       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
-       mov       rcx,2691EC02CA8
-       mov       rdi,[rcx]
-       jmp       short M00_L58
-M00_L61:
-       mov       rdi,rsi
-       jmp       near ptr M00_L58
-M00_L62:
-       mov       rcx,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
-       call      CORINFO_HELP_NEWSFAST
-       mov       r14,rax
-       mov       rcx,r14
-       call      qword ptr [7FFAB540DBA8]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]]..ctor()
-       mov       rcx,r14
-       mov       rdx,rdi
-       call      qword ptr [7FFAB5604480]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].AddRange(System.Collections.Generic.IEnumerable`1<System.__Canon>)
-       jmp       near ptr M00_L00
-M00_L63:
-       mov       rcx,r14
-       mov       r11,7FFAB51314F8
-       call      qword ptr [r11]
-       mov       edi,eax
-       jmp       near ptr M00_L01
-M00_L64:
-       mov       r8,r15
-       mov       rdx,rdi
-       mov       rcx,offset MT_System.Collections.Generic.HashSet<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
-       call      qword ptr [7FFAB5A77D38]
-       test      eax,eax
-       je        near ptr M00_L02
-       mov       rcx,rdi
-       mov       rdx,r15
-       call      qword ptr [7FFAB5A77690]
-       jmp       near ptr M00_L32
-M00_L65:
-       mov       rcx,rax
-       mov       r11,7FFAB5131500
-       call      qword ptr [r11]
-       mov       ecx,eax
-       jmp       near ptr M00_L03
-M00_L66:
-       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
-       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
-       jmp       near ptr M00_L05
-M00_L67:
-       mov       rcx,rsi
-       mov       r11,7FFAB5131508
-       call      qword ptr [r11]
-       mov       r13,rax
-       jmp       near ptr M00_L06
-M00_L68:
-       mov       rcx,r13
-       mov       r11,7FFAB5131520
-       call      qword ptr [r11]
-       jmp       near ptr M00_L31
-M00_L69:
-       mov       edx,ecx
-       sub       edx,[rdi+30]
-       mov       rcx,rdi
-       call      qword ptr [7FFAB5A776A8]
-       jmp       near ptr M00_L32
-M00_L70:
-       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
-       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
-       mov       rcx,2691EC02C00
-       mov       r13,[rcx]
-       jmp       near ptr M00_L33
-M00_L71:
-       mov       rcx,r14
-       mov       r11,7FFAB5131560
-       call      qword ptr [r11]
-       mov       r13,rax
-       jmp       near ptr M00_L33
-M00_L72:
-       mov       rcx,rax
-       mov       r11,7FFAB5131578
-       call      qword ptr [r11]
-       jmp       near ptr M00_L58
-       sub       rsp,28
-       cmp       qword ptr [rbp-58],0
-       je        short M00_L73
-       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
-       mov       r13,[rbp-58]
-       cmp       [r13],rcx
-       je        short M00_L73
-       mov       rcx,r13
-       mov       r11,7FFAB5131520
-       call      qword ptr [r11]
-M00_L73:
-       nop
-       add       rsp,28
+; 			if (items is null)
+; 			^^^^^^^^^^^^^^^^^^
+M01_L02:
+       cmp       qword ptr [rbp+20],0
+       jne       short M01_L03
+; 				return collection;
+; 				^^^^^^^^^^^^^^^^^^
+       mov       rax,[rbp+18]
+       add       rsp,0D0
+       pop       rbp
        ret
-       sub       rsp,28
+; 			var itemsList = items as ICollection<T> ?? [.. items];
+; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
+M01_L03:
+       mov       rax,[rbp+10]
+       mov       rax,[rax+18]
+       mov       rax,[rax+10]
+       mov       [rbp-78],rax
        cmp       qword ptr [rbp-78],0
-       je        short M00_L74
-       mov       rcx,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>+Enumerator
-       mov       rax,[rbp-78]
-       cmp       [rax],rcx
-       je        short M00_L74
-       mov       rcx,rax
-       mov       r11,7FFAB5131578
-       call      qword ptr [r11]
-M00_L74:
-       nop
-       add       rsp,28
-       ret
-; Total bytes of code 2686
-; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
-       test      rdx,rdx
-       je        short M01_L03
-       mov       rax,[rdx]
-       movzx     r8d,word ptr [rax+0E]
-       test      r8,r8
-       je        short M01_L04
-       mov       r10,[rax+38]
-       cmp       r8,4
-       jl        short M01_L01
-       cmp       [r10],rcx
-       je        short M01_L03
-M01_L00:
-       cmp       [r10+8],rcx
-       je        short M01_L03
-       cmp       [r10+10],rcx
-       je        short M01_L03
-       cmp       [r10+18],rcx
-       je        short M01_L03
-       add       r10,20
-       add       r8,0FFFFFFFFFFFFFFFC
-       cmp       r8,4
-       jge       short M01_L05
-       test      r8,r8
        je        short M01_L04
-M01_L01:
-       cmp       [r10],rcx
-       je        short M01_L03
-M01_L02:
-       add       r10,8
-       dec       r8
-       test      r8,r8
-       jle       short M01_L04
-       cmp       [r10],rcx
-       jne       short M01_L02
-M01_L03:
-       mov       rax,rdx
-       ret
+       mov       rax,[rbp-78]
+       mov       [rbp-18],rax
+       jmp       short M01_L05
 M01_L04:
-       test      dword ptr [rax],500C0000
-       je        short M01_L06
-       jmp       qword ptr [7FFAB554F5D0]; System.Runtime.CompilerServices.CastHelpers.IsInstance_Helper(Void*, System.Object)
+       mov       rcx,[rbp+10]
+       mov       rdx,7FFAB5B400B0
+       call      qword ptr [7FFAB5417B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       [rbp-18],rax
 M01_L05:
-       cmp       [r10],rcx
-       je        short M01_L03
-       jmp       short M01_L00
+       mov       rcx,[rbp-18]
+       mov       rdx,[rbp+20]
+       call      qword ptr [7FFAB536F618]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
+       mov       [rbp-20],rax
+       mov       rax,[rbp-20]
+       mov       [rbp-28],rax
+       cmp       qword ptr [rbp-20],0
+       jne       near ptr M01_L08
+       mov       rax,[rbp+10]
+       mov       rax,[rax+18]
+       mov       [rbp-80],rax
+       mov       rax,[rbp-80]
+       cmp       qword ptr [rax+8],30
+       jle       short M01_L06
+       mov       rax,[rbp-80]
+       mov       rax,[rax+30]
+       mov       [rbp-88],rax
+       cmp       qword ptr [rbp-88],0
+       je        short M01_L06
+       mov       rax,[rbp-88]
+       mov       [rbp-58],rax
+       jmp       short M01_L07
 M01_L06:
-       xor       edx,edx
-       jmp       short M01_L03
-; Total bytes of code 121
-; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
-       test      rdx,rdx
-       je        short M02_L02
-       mov       rax,[rdx]
-       cmp       rax,rcx
-       je        short M02_L02
-       mov       rax,[rax+10]
-       cmp       rax,rcx
-       je        short M02_L02
-M02_L00:
-       test      rax,rax
-       je        short M02_L01
-       mov       rax,[rax+10]
-       cmp       rax,rcx
-       je        short M02_L02
-       test      rax,rax
-       je        short M02_L01
-       mov       rax,[rax+10]
-       cmp       rax,rcx
-       je        short M02_L02
-       test      rax,rax
-       jne       short M02_L03
-M02_L01:
-       xor       edx,edx
-M02_L02:
-       mov       rax,rdx
-       ret
-M02_L03:
-       mov       rax,[rax+10]
-       cmp       rax,rcx
-       je        short M02_L02
-       test      rax,rax
-       je        short M02_L01
-       mov       rax,[rax+10]
-       cmp       rax,rcx
-       je        short M02_L02
-       jmp       short M02_L00
-; Total bytes of code 86
-; System.Collections.HashHelpers.GetPrime(Int32)
-       push      rsi
-       push      rbx
-       sub       rsp,28
-       mov       ebx,ecx
-       test      ebx,ebx
-       jl        short M03_L02
-       mov       rcx,7FFAEC781690
-       xor       eax,eax
-       mov       edx,48
-       nop       dword ptr [rax]
-M03_L00:
-       mov       r8d,[rcx+rax]
-       cmp       r8d,ebx
-       jge       short M03_L01
-       add       rax,4
-       dec       edx
-       jne       short M03_L00
-       jmp       short M03_L03
-M03_L01:
-       mov       eax,r8d
-       add       rsp,28
-       pop       rbx
-       pop       rsi
-       ret
-M03_L02:
-       mov       rcx,offset MT_System.ArgumentException
+       mov       rcx,[rbp+10]
+       mov       rdx,7FFAB5B40AB0
+       call      qword ptr [7FFAB5417B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       [rbp-58],rax
+M01_L07:
+       mov       rcx,[rbp-58]
        call      CORINFO_HELP_NEWSFAST
-       mov       rbx,rax
-       call      qword ptr [7FFAB5A76EF8]
-       mov       rdx,rax
-       mov       rcx,rbx
-       call      qword ptr [7FFAB5546070]
-       mov       rcx,rbx
-       call      CORINFO_HELP_THROW
-       int       3
-M03_L03:
-       mov       esi,ebx
-       or        esi,1
-       jmp       short M03_L06
-M03_L04:
-       mov       ecx,esi
-       call      qword ptr [7FFAB5A76F10]
-       test      eax,eax
-       je        short M03_L05
-       lea       ecx,[rsi-1]
-       mov       edx,288DF0CB
-       mov       eax,edx
-       imul      ecx
-       mov       eax,edx
-       shr       eax,1F
-       sar       edx,4
-       add       eax,edx
-       imul      eax,65
-       sub       ecx,eax
-       jne       short M03_L07
-M03_L05:
-       add       esi,2
-M03_L06:
-       cmp       esi,7FFFFFFF
-       jl        short M03_L04
-       jmp       short M03_L08
-M03_L07:
-       mov       eax,esi
-       add       rsp,28
-       pop       rbx
-       pop       rsi
-       ret
-M03_L08:
-       mov       eax,ebx
-       add       rsp,28
-       pop       rbx
-       pop       rsi
-       ret
-; Total bytes of code 185
-; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]].Initialize(Int32)
-       push      rdi
-       push      rsi
-       push      rbp
-       push      rbx
-       sub       rsp,28
-       mov       [rsp+20],rcx
-       mov       rbx,rcx
-       mov       ecx,edx
-       call      qword ptr [7FFAB51E5A88]; System.Collections.HashHelpers.GetPrime(Int32)
-       mov       esi,eax
-       movsxd    rdx,esi
-       mov       rcx,offset MT_System.Int32[]
-       call      CORINFO_HELP_NEWARR_1_VC
-       mov       rdi,rax
-       mov       rcx,[rbx]
-       mov       rdx,[rcx+30]
-       mov       rdx,[rdx]
-       mov       rax,[rdx+88]
-       test      rax,rax
-       je        short M04_L01
-       mov       rcx,rax
-M04_L00:
-       movsxd    rdx,esi
-       call      CORINFO_HELP_NEWARR_1_VC
-       mov       rbp,rax
-       mov       dword ptr [rbx+2C],0FFFFFFFF
-       lea       rcx,[rbx+8]
-       mov       rdx,rdi
-       call      CORINFO_HELP_ASSIGN_REF
-       lea       rcx,[rbx+10]
-       mov       rdx,rbp
-       call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,0FFFFFFFFFFFFFFFF
-       mov       ecx,esi
-       xor       edx,edx
-       div       rcx
-       inc       rax
-       mov       [rbx+20],rax
-       mov       eax,esi
-       add       rsp,28
-       pop       rbx
-       pop       rbp
-       pop       rsi
-       pop       rdi
-       ret
-M04_L01:
-       mov       rdx,7FFAB5A114D0
-       call      qword ptr [7FFAB51EC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
-       mov       rcx,rax
-       jmp       short M04_L00
-; Total bytes of code 170
-; System.Collections.HashHelpers.ExpandPrime(Int32)
-       push      rbx
-       sub       rsp,20
-       lea       ebx,[rcx+rcx]
-       cmp       ebx,7FFFFFC3
-       ja        short M05_L01
-M05_L00:
-       mov       rcx,7FFAB5B75ED0
-       call      CORINFO_HELP_COUNTPROFILE32
-       mov       ecx,ebx
-       add       rsp,20
-       pop       rbx
-       jmp       qword ptr [7FFAB51E5A88]; System.Collections.HashHelpers.GetPrime(Int32)
-M05_L01:
-       cmp       ecx,7FFFFFC3
-       jge       short M05_L02
-       mov       rcx,7FFAB5B75EC8
-       call      CORINFO_HELP_COUNTPROFILE32
-       mov       eax,7FFFFFC3
-       add       rsp,20
-       pop       rbx
-       ret
-M05_L02:
-       mov       rcx,7FFAB5B75ECC
-       call      CORINFO_HELP_COUNTPROFILE32
-       jmp       short M05_L00
-; Total bytes of code 95
-; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]].Resize(Int32, Boolean)
-       push      r15
-       push      r14
-       push      r13
-       push      r12
-       push      rdi
-       push      rsi
-       push      rbp
-       push      rbx
-       sub       rsp,28
-       mov       [rsp+20],rcx
-       mov       rbx,rcx
-       mov       esi,edx
-       mov       edi,r8d
-       mov       rcx,[rbx]
-       mov       rdx,[rcx+30]
-       mov       rdx,[rdx]
-       mov       rax,[rdx+88]
-       test      rax,rax
-       je        near ptr M06_L05
-       mov       rcx,rax
-M06_L00:
-       movsxd    rdx,esi
-       call      CORINFO_HELP_NEWARR_1_VC
-       mov       rbp,rax
-       mov       r14d,[rbx+28]
-       mov       rcx,[rbx+10]
-       mov       rdx,rbp
-       mov       r8d,r14d
-       call      qword ptr [7FFAB5355050]; System.Array.Copy(System.Array, System.Array, Int32)
-       movzx     ecx,dil
-       test      cl,1
-       jne       near ptr M06_L08
-M06_L01:
-       movsxd    rdx,esi
-       mov       rcx,offset MT_System.Int32[]
-       call      CORINFO_HELP_NEWARR_1_VC
-       lea       rcx,[rbx+8]
-       mov       rdx,rax
-       call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,0FFFFFFFFFFFFFFFF
-       mov       ecx,esi
-       xor       edx,edx
-       div       rcx
-       inc       rax
-       mov       [rbx+20],rax
-       xor       esi,esi
-       test      r14d,r14d
-       jle       near ptr M06_L04
-       cmp       [rbp+8],r14d
-       jl        near ptr M06_L06
-M06_L02:
-       mov       ecx,esi
-       shl       rcx,4
-       lea       rdi,[rbp+rcx+10]
-       cmp       dword ptr [rdi+0C],0FFFFFFFF
-       jl        short M06_L03
-       mov       rcx,7FFAB5B76164
-       call      CORINFO_HELP_COUNTPROFILE32
-       mov       r15d,[rdi+8]
-       mov       r13,[rbx+8]
-       mov       eax,r15d
-       imul      rax,[rbx+20]
-       shr       rax,20
-       inc       rax
-       mov       ecx,[r13+8]
-       mov       edx,ecx
-       imul      rax,rdx
-       shr       rax,20
-       cmp       eax,ecx
-       jae       near ptr M06_L18
-       mov       ecx,eax
-       lea       r12,[r13+rcx*4+10]
-       mov       ecx,[r12]
-       dec       ecx
-       mov       [rdi+0C],ecx
-       lea       ecx,[rsi+1]
-       mov       [r12],ecx
-M06_L03:
-       mov       rcx,7FFAB5B76168
-       call      CORINFO_HELP_COUNTPROFILE32
-       inc       esi
-       cmp       esi,r14d
-       jl        short M06_L02
-M06_L04:
-       mov       rcx,7FFAB5B7616C
-       call      CORINFO_HELP_COUNTPROFILE32
-       lea       rcx,[rbx+10]
-       mov       rdx,rbp
-       call      CORINFO_HELP_ASSIGN_REF
-       nop
-       add       rsp,28
-       pop       rbx
-       pop       rbp
-       pop       rsi
-       pop       rdi
-       pop       r12
-       pop       r13
-       pop       r14
-       pop       r15
-       ret
-M06_L05:
-       mov       rdx,7FFAB5A114D0
-       call      qword ptr [7FFAB51EC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
-       mov       rcx,rax
-       jmp       near ptr M06_L00
-M06_L06:
-       cmp       esi,[rbp+8]
-       jae       near ptr M06_L18
-       mov       ecx,esi
-       shl       rcx,4
-       lea       rdi,[rbp+rcx+10]
-       cmp       dword ptr [rdi+0C],0FFFFFFFF
-       jl        short M06_L07
-       mov       rcx,7FFAB5B76164
-       call      CORINFO_HELP_COUNTPROFILE32
-       mov       r15d,[rdi+8]
-       mov       r13,[rbx+8]
-       mov       eax,r15d
-       imul      rax,[rbx+20]
-       shr       rax,20
-       inc       rax
-       mov       ecx,[r13+8]
-       imul      rax,rcx
-       shr       rax,20
-       cmp       eax,[r13+8]
-       jae       near ptr M06_L18
-       mov       ecx,eax
-       lea       r12,[r13+rcx*4+10]
-       mov       ecx,[r12]
-       dec       ecx
-       mov       [rdi+0C],ecx
-       lea       ecx,[rsi+1]
-       mov       [r12],ecx
-M06_L07:
-       mov       rcx,7FFAB5B76168
-       call      CORINFO_HELP_COUNTPROFILE32
-       inc       esi
-       cmp       esi,r14d
-       jl        near ptr M06_L06
-       jmp       near ptr M06_L04
-M06_L08:
-       mov       rcx,[rbx]
-       mov       rdx,[rcx+30]
-       mov       rdx,[rdx]
-       mov       rdi,[rdx+0A8]
-       test      rdi,rdi
-       je        short M06_L09
-       jmp       short M06_L10
-M06_L09:
-       mov       rdx,7FFAB5B81310
-       call      qword ptr [7FFAB51EC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
-       mov       rdi,rax
-M06_L10:
-       mov       rdx,[rbx+18]
-       mov       rcx,offset MT_System.Collections.Generic.NonRandomizedStringEqualityComparer
-       call      System.Runtime.CompilerServices.CastHelpers.ChkCastClass(Void*, System.Object)
-       mov       r15,rax
-       mov       rcx,r15
-       mov       rdx,7FFAB5B75F40
-       call      CORINFO_HELP_CLASSPROFILE32
-       mov       rcx,r15
-       mov       rax,[rcx]
-       mov       rax,[rax+40]
-       call      qword ptr [rax+30]
-       mov       rdx,rax
-       mov       rcx,rdi
-       call      System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
-       mov       rdi,rax
-       lea       rcx,[rbx+18]
-       mov       rdx,rdi
-       call      CORINFO_HELP_ASSIGN_REF
-       xor       r15d,r15d
-       cmp       r15d,r14d
-       jge       near ptr M06_L17
-M06_L11:
-       cmp       r15d,[rbp+8]
-       jae       near ptr M06_L18
-       mov       rcx,r15
-       shl       rcx,4
-       lea       r13,[rbp+rcx+10]
-       cmp       dword ptr [r13+0C],0FFFFFFFF
-       jl        short M06_L16
-       cmp       qword ptr [r13],0
-       jne       short M06_L12
-       xor       r12d,r12d
-       jmp       short M06_L15
-M06_L12:
-       mov       rcx,7FFAB5B76048
-       call      CORINFO_HELP_COUNTPROFILE32
-       mov       rcx,[rbx]
-       mov       rdx,[rcx+30]
-       mov       rdx,[rdx]
-       mov       r12,[rdx+78]
-       test      r12,r12
-       je        short M06_L13
-       jmp       short M06_L14
-M06_L13:
-       mov       rdx,7FFAB599CFF0
-       call      qword ptr [7FFAB51EC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
-       mov       r12,rax
-M06_L14:
-       mov       rcx,rdi
-       mov       rdx,7FFAB5B76050
-       call      CORINFO_HELP_CLASSPROFILE32
-       mov       rcx,rdi
-       mov       rdx,[r13]
-       mov       r11,r12
-       call      qword ptr [r12]
-       mov       r12d,eax
-M06_L15:
-       mov       rcx,7FFAB5B76158
-       call      CORINFO_HELP_COUNTPROFILE32
-       mov       [r13+8],r12d
-M06_L16:
-       mov       rcx,7FFAB5B7615C
-       call      CORINFO_HELP_COUNTPROFILE32
-       inc       r15d
-       cmp       r15d,r14d
-       jl        near ptr M06_L11
-M06_L17:
-       mov       rcx,7FFAB5B76160
-       call      CORINFO_HELP_COUNTPROFILE32
-       jmp       near ptr M06_L01
-M06_L18:
-       call      CORINFO_HELP_RNGCHKFAIL
-       int       3
-; Total bytes of code 845
-; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]].FindItemIndex(System.__Canon)
-       push      r15
-       push      r14
-       push      r13
-       push      r12
-       push      rdi
-       push      rsi
-       push      rbp
-       push      rbx
-       sub       rsp,48
-       xor       eax,eax
-       mov       [rsp+38],rax
-       mov       [rsp+30],rax
-       mov       [rsp+40],rcx
-       mov       rbx,rcx
-       mov       rsi,rdx
-       cmp       qword ptr [rbx+8],0
-       je        near ptr M07_L06
-       mov       rdi,[rbx+10]
-       xor       ebp,ebp
-       mov       r14,[rbx+18]
-       test      rsi,rsi
-       je        near ptr M07_L11
-       mov       rcx,[rbx]
-       mov       rdx,[rcx+30]
-       mov       rdx,[rdx]
-       mov       r11,[rdx+78]
-       test      r11,r11
-       je        near ptr M07_L07
-M07_L00:
-       mov       rcx,offset MT_System.Collections.Generic.ObjectEqualityComparer<System.RuntimeType>
-       cmp       [r14],rcx
-       jne       near ptr M07_L13
-       mov       [rsp+38],rsi
-       xor       ecx,ecx
-       mov       [rsp+30],rcx
-       lea       rcx,[rsp+38]
-       cmp       qword ptr [rsp+30],0
-       jne       short M07_L01
-       mov       rcx,[rsp+38]
-       mov       [rsp+30],rcx
-       lea       rcx,[rsp+30]
-       cmp       qword ptr [rsp+30],0
-       je        near ptr M07_L12
-M07_L01:
-       mov       r15,[rcx]
-       mov       rcx,offset MT_System.RuntimeType
-       cmp       [r15],rcx
-       je        near ptr M07_L08
-       mov       rcx,r15
-       mov       rax,[r15]
-       mov       rax,[rax+40]
-       call      qword ptr [rax+18]
-       mov       r15d,eax
-M07_L02:
-       xor       ecx,ecx
-       mov       [rsp+30],rcx
-M07_L03:
-       mov       rcx,[rbx+8]
-       mov       edx,r15d
-       imul      rdx,[rbx+20]
-       shr       rdx,20
-       inc       rdx
-       mov       eax,[rcx+8]
-       mov       r8d,eax
-       imul      rdx,r8
-       shr       rdx,20
-       cmp       edx,eax
-       jae       near ptr M07_L18
-       mov       edx,edx
-       lea       rcx,[rcx+rdx*4+10]
-       mov       r13d,[rcx]
-       dec       r13d
-       js        short M07_L06
-M07_L04:
-       mov       r12d,[rdi+8]
-       cmp       r13d,r12d
-       jae       near ptr M07_L18
-       mov       ecx,r13d
-       shl       rcx,4
-       lea       rax,[rdi+rcx+10]
-       mov       [rsp+28],rax
-       cmp       [rax+8],r15d
-       je        near ptr M07_L14
-M07_L05:
-       mov       rax,[rsp+28]
-       mov       r13d,[rax+0C]
-       inc       ebp
-       cmp       r12d,ebp
-       jb        near ptr M07_L17
-       test      r13d,r13d
-       jge       short M07_L04
-M07_L06:
-       mov       eax,0FFFFFFFF
-       add       rsp,48
-       pop       rbx
-       pop       rbp
-       pop       rsi
-       pop       rdi
-       pop       r12
-       pop       r13
-       pop       r14
-       pop       r15
-       ret
-M07_L07:
-       mov       rdx,7FFAB599CFF0
-       call      qword ptr [7FFAB51EC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
-       mov       r11,rax
-       jmp       near ptr M07_L00
-M07_L08:
-       mov       rcx,r15
-       call      00007FFB14E10F30
-       test      eax,eax
-       je        short M07_L10
-       mov       r15d,eax
-M07_L09:
-       jmp       near ptr M07_L02
-M07_L10:
-       mov       rcx,r15
-       call      qword ptr [7FFAB51EE970]; System.Runtime.CompilerServices.RuntimeHelpers.<GetHashCode>g__GetHashCodeWorker|15_0(System.Object)
-       mov       r15d,eax
-       jmp       short M07_L09
-M07_L11:
-       xor       r15d,r15d
-       jmp       near ptr M07_L03
-M07_L12:
-       xor       r15d,r15d
-       jmp       near ptr M07_L02
-M07_L13:
-       mov       rcx,r14
-       mov       rdx,rsi
-       call      qword ptr [r11]
-       mov       r15d,eax
-       jmp       near ptr M07_L03
-M07_L14:
-       mov       rcx,[rbx]
-       mov       rdx,[rcx+30]
-       mov       rdx,[rdx]
-       mov       r11,[rdx+80]
-       test      r11,r11
-       je        short M07_L15
-       jmp       short M07_L16
-M07_L15:
-       mov       rdx,7FFAB599D008
-       call      qword ptr [7FFAB51EC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
-       mov       r11,rax
-M07_L16:
-       mov       rax,[rsp+28]
-       mov       rdx,[rax]
-       mov       rcx,r14
-       mov       r8,rsi
-       call      qword ptr [r11]
+       mov       [rbp-50],rax
+       mov       rcx,[rbp-50]
+       call      qword ptr [7FFAB541DBA8]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]]..ctor()
+       mov       rcx,[rbp-50]
+       mov       rdx,[rbp+20]
+       cmp       [rcx],ecx
+       call      qword ptr [7FFAB5614480]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].AddRange(System.Collections.Generic.IEnumerable`1<System.__Canon>)
+       mov       rax,[rbp-50]
+       mov       [rbp-28],rax
+M01_L08:
+       mov       rax,[rbp-28]
+       mov       [rbp-10],rax
+; 			if (itemsList.Count == 0)
+; 			^^^^^^^^^^^^^^^^^^^^^^^^^
+       mov       rax,[rbp+10]
+       mov       rax,[rax+18]
+       mov       rax,[rax+18]
+       mov       [rbp-90],rax
+       cmp       qword ptr [rbp-90],0
+       je        short M01_L09
+       mov       rax,[rbp-90]
+       mov       [rbp-30],rax
+       jmp       short M01_L10
+M01_L09:
+       mov       rcx,[rbp+10]
+       mov       rdx,7FFAB5B40228
+       call      qword ptr [7FFAB5417B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       [rbp-30],rax
+M01_L10:
+       mov       rcx,[rbp-10]
+       mov       r11,[rbp-30]
+       mov       rax,[rbp-30]
+       call      qword ptr [rax]
        test      eax,eax
-       je        near ptr M07_L05
-       mov       eax,r13d
-       add       rsp,48
-       pop       rbx
+       jne       short M01_L11
+; 				return collection;
+; 				^^^^^^^^^^^^^^^^^^
+       mov       rax,[rbp+18]
+       add       rsp,0D0
        pop       rbp
-       pop       rsi
-       pop       rdi
-       pop       r12
-       pop       r13
-       pop       r14
-       pop       r15
        ret
-M07_L17:
-       call      qword ptr [7FFAB5407A08]
-       int       3
-M07_L18:
-       call      CORINFO_HELP_RNGCHKFAIL
-       int       3
-; Total bytes of code 543
-; System.Collections.Generic.List`1+Enumerator[[System.__Canon, System.Private.CoreLib]].MoveNext()
-       push      rbx
-       sub       rsp,20
-       mov       rbx,rcx
-       mov       rcx,[rbx]
-       mov       rdx,rcx
-       mov       eax,[rbx+10]
-       cmp       eax,[rcx+14]
-       jne       short M08_L01
-       mov       ecx,[rbx+14]
-       cmp       ecx,[rdx+10]
-       jae       short M08_L00
-       mov       rdx,[rdx+8]
-       cmp       ecx,[rdx+8]
-       jae       short M08_L02
-       mov       ecx,ecx
-       mov       rdx,[rdx+rcx*8+10]
-       lea       rcx,[rbx+8]
-       call      CORINFO_HELP_CHECKED_ASSIGN_REF
-       inc       dword ptr [rbx+14]
-       mov       eax,1
-       add       rsp,20
-       pop       rbx
-       ret
-M08_L00:
+; 			var hashSet = new HashSet<T>(collection);
+; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
+M01_L11:
+       mov       rax,[rbp+10]
+       mov       rax,[rax+18]
+       mov       rax,[rax+20]
+       mov       [rbp-98],rax
+       cmp       qword ptr [rbp-98],0
+       je        short M01_L12
+       mov       rax,[rbp-98]
+       mov       [rbp-40],rax
+       jmp       short M01_L13
+M01_L12:
+       mov       rcx,[rbp+10]
+       mov       rdx,7FFAB5B404E0
+       call      qword ptr [7FFAB5417B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       [rbp-40],rax
+M01_L13:
+       mov       rcx,[rbp-40]
+       call      CORINFO_HELP_NEWSFAST
+       mov       [rbp-38],rax
+       mov       rcx,[rbp-38]
+       mov       rdx,[rbp+18]
+       call      qword ptr [7FFAB5A0FB10]; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]]..ctor(System.Collections.Generic.IEnumerable`1<System.__Canon>)
+; 			_ = hashSet.AddRange(itemsList);
+; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
+       mov       rax,[rbp+10]
+       mov       rax,[rax+18]
+       mov       rax,[rax+28]
+       mov       [rbp-0A0],rax
+       cmp       qword ptr [rbp-0A0],0
+       je        short M01_L14
+       mov       rax,[rbp-0A0]
+       mov       [rbp-48],rax
+       jmp       short M01_L15
+M01_L14:
+       mov       rcx,[rbp+10]
+       mov       rdx,7FFAB5B40880
+       call      qword ptr [7FFAB5417B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       [rbp-48],rax
+M01_L15:
        xor       eax,eax
-       mov       [rbx+8],rax
-       mov       dword ptr [rbx+14],0FFFFFFFF
-       add       rsp,20
-       pop       rbx
-       ret
-M08_L01:
-       call      qword ptr [7FFAB540C138]
-       int       3
-M08_L02:
-       call      CORINFO_HELP_RNGCHKFAIL
-       int       3
-; Total bytes of code 101
-; System.Collections.Generic.HashSet`1[[System.__Canon, System.Private.CoreLib]].Resize()
-       push      r15
-       push      r14
-       push      rdi
-       push      rsi
-       push      rbp
-       push      rbx
-       sub       rsp,38
-       mov       [rsp+30],rcx
-       mov       rbx,rcx
-       mov       ecx,[rbx+28]
-       lea       eax,[rcx+rcx]
-       cmp       eax,7FFFFFC3
-       ja        near ptr M09_L11
-M09_L00:
-       mov       ecx,eax
-       call      qword ptr [7FFAB51E5A88]; System.Collections.HashHelpers.GetPrime(Int32)
-       mov       esi,eax
-M09_L01:
-       mov       rcx,[rbx]
-       mov       rdx,[rcx+30]
-       mov       rdx,[rdx]
-       mov       rax,[rdx+88]
-       test      rax,rax
-       je        near ptr M09_L08
-       mov       rcx,rax
-M09_L02:
-       movsxd    rdx,esi
-       call      CORINFO_HELP_NEWARR_1_VC
-       mov       rdi,rax
-       mov       ebp,[rbx+28]
-       mov       r14,[rbx+10]
-       test      r14,r14
-       je        near ptr M09_L15
-       mov       rcx,[r14]
-       cmp       rcx,[rdi]
-       jne       near ptr M09_L16
-       cmp       dword ptr [rcx+4],18
-       jne       near ptr M09_L16
-       cmp       ebp,[r14+8]
-       ja        near ptr M09_L16
-       cmp       ebp,[rdi+8]
-       ja        near ptr M09_L16
-       mov       r8d,ebp
-       movzx     edx,word ptr [rcx]
-       imul      r8,rdx
-       lea       rdx,[r14+10]
-       lea       rax,[rdi+10]
-       test      dword ptr [rcx],1000000
-       je        near ptr M09_L14
-       cmp       r8,4000
-       ja        near ptr M09_L13
-       mov       rcx,rax
-       call      00007FFB14E106F0
-       cmp       dword ptr [7FFB15153B10],0
-       jne       near ptr M09_L12
-M09_L03:
-       movsxd    rdx,esi
-       mov       rcx,offset MT_System.Int32[]
-       call      CORINFO_HELP_NEWARR_1_VC
-       lea       rcx,[rbx+8]
-       mov       rdx,rax
-       call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,0FFFFFFFFFFFFFFFF
-       mov       ecx,esi
-       xor       edx,edx
-       div       rcx
-       inc       rax
-       mov       [rbx+20],rax
-       xor       ecx,ecx
-       test      ebp,ebp
-       jle       short M09_L07
-       mov       edx,[rdi+8]
-       cmp       edx,ebp
-       jl        near ptr M09_L10
-       jmp       short M09_L06
-M09_L04:
-       mov       eax,[rdx+8]
-       mov       r8,[rbx+8]
-       mov       r10d,eax
-       imul      r10,[rbx+20]
-       shr       r10,20
-       inc       r10
-       mov       eax,[r8+8]
-       mov       r9d,eax
-       imul      r10,r9
-       shr       r10,20
-       cmp       r10d,eax
-       jae       near ptr M09_L18
-       mov       r10d,r10d
-       lea       rax,[r8+r10*4+10]
-       mov       r8d,[rax]
-       dec       r8d
-       mov       [rdx+0C],r8d
-       lea       edx,[rcx+1]
-       mov       [rax],edx
-M09_L05:
-       inc       ecx
-       cmp       ecx,ebp
-       jge       short M09_L07
-M09_L06:
-       mov       edx,ecx
-       shl       rdx,4
-       lea       rdx,[rdi+rdx+10]
-       cmp       dword ptr [rdx+0C],0FFFFFFFF
-       jl        short M09_L05
-       jmp       short M09_L04
-M09_L07:
-       lea       rcx,[rbx+10]
-       mov       rdx,rdi
-       call      CORINFO_HELP_ASSIGN_REF
-       nop
-       add       rsp,38
-       pop       rbx
+       mov       [rsp+20],rax
+       mov       rcx,[rbp-48]
+       mov       rdx,[rbp-38]
+       mov       r8,[rbp-10]
+       mov       r9d,1
+       call      qword ptr [7FFAB5A0FAB0]; DotNetTips.Spargine.Extensions.CollectionExtensions.AddRange[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.ICollection`1<System.__Canon>, System.Collections.Generic.IEnumerable`1<System.__Canon>, Boolean, System.Collections.Generic.IEqualityComparer`1<System.__Canon>)
+       mov       rax,[rbp-38]
+       add       rsp,0D0
        pop       rbp
-       pop       rsi
-       pop       rdi
-       pop       r14
-       pop       r15
-       ret
-M09_L08:
-       mov       rdx,7FFAB5A114D0
-       call      qword ptr [7FFAB51EC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
-       mov       rcx,rax
-       jmp       near ptr M09_L02
-M09_L09:
-       inc       ecx
-       cmp       ecx,ebp
-       jge       short M09_L07
-M09_L10:
-       cmp       ecx,edx
-       jae       near ptr M09_L18
-       mov       eax,ecx
-       shl       rax,4
-       lea       rax,[rdi+rax+10]
-       cmp       dword ptr [rax+0C],0FFFFFFFF
-       jl        short M09_L09
-       mov       r8d,[rax+8]
-       mov       r10,[rbx+8]
-       imul      r8,[rbx+20]
-       shr       r8,20
-       inc       r8
-       mov       r9d,[r10+8]
-       mov       r11d,r9d
-       imul      r8,r11
-       shr       r8,20
-       cmp       r8d,r9d
-       jae       near ptr M09_L18
-       mov       r8d,r8d
-       lea       r8,[r10+r8*4+10]
-       mov       r10d,[r8]
-       dec       r10d
-       mov       [rax+0C],r10d
-       lea       eax,[rcx+1]
-       mov       [r8],eax
-       jmp       short M09_L09
-M09_L11:
-       cmp       ecx,7FFFFFC3
-       jge       near ptr M09_L00
-       mov       esi,7FFFFFC3
-       jmp       near ptr M09_L01
-M09_L12:
-       call      CORINFO_HELP_POLL_GC
-       jmp       near ptr M09_L03
-M09_L13:
-       mov       rcx,rax
-       call      qword ptr [7FFAB58B5410]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
-       jmp       near ptr M09_L03
-M09_L14:
-       mov       rcx,rax
-       call      qword ptr [7FFAB51E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
-       jmp       near ptr M09_L03
-M09_L15:
-       xor       r15d,r15d
-       jmp       short M09_L17
-M09_L16:
-       mov       rcx,r14
-       xor       edx,edx
-       call      qword ptr [7FFAB579F6A8]; System.Array.GetLowerBound(Int32)
-       mov       r15d,eax
-M09_L17:
-       mov       rcx,rdi
-       xor       edx,edx
-       call      qword ptr [7FFAB579F6A8]; System.Array.GetLowerBound(Int32)
-       mov       r9d,eax
-       mov       [rsp+20],ebp
-       xor       ecx,ecx
-       mov       [rsp+28],ecx
-       mov       rcx,r14
-       mov       edx,r15d
-       mov       r8,rdi
-       call      qword ptr [7FFAB579F6C0]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
-       jmp       near ptr M09_L03
-M09_L18:
-       call      CORINFO_HELP_RNGCHKFAIL
-       int       3
-; Total bytes of code 655
-; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
-       push      rbx
-       mov       rbx,rcx
-       mov       rdx,[r8]
-       lea       rcx,[rbx+8]
-       call      CORINFO_HELP_ASSIGN_REF
-       xor       eax,eax
-       mov       [rbx+8],rax
-       pop       rbx
-       ret
-; Total bytes of code 24
-; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
-       mov       rax,[rcx+20]
-       mov       rax,[rax-18]
-       mov       rdx,rax
-       test      dl,1
-       jne       short M11_L00
-       ret
-M11_L00:
-       jmp       qword ptr [7FFAB51E5C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
-; Total bytes of code 23
-; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]]..ctor()
-       push      rbx
-       sub       rsp,30
-       mov       [rsp+28],rcx
-       mov       rbx,rcx
-       mov       rcx,[rbx]
-       mov       rdx,[rcx+30]
-       mov       rdx,[rdx]
-       mov       rdx,[rdx+90]
-       test      rdx,rdx
-       je        short M12_L01
-M12_L00:
-       mov       rcx,rdx
-       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
-       mov       rdx,[rax]
-       lea       rcx,[rbx+8]
-       call      CORINFO_HELP_ASSIGN_REF
-       nop
-       add       rsp,30
-       pop       rbx
        ret
-M12_L01:
-       mov       rdx,7FFAB5A93190
-       call      qword ptr [7FFAB51EC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
-       mov       rdx,rax
-       jmp       short M12_L00
-; Total bytes of code 83
-; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].AddRange(System.Collections.Generic.IEnumerable`1<System.__Canon>)
+; Total bytes of code 709
+; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
        push      rbp
-       push      r15
-       push      r14
-       push      r13
-       push      r12
-       push      rdi
-       push      rsi
-       push      rbx
-       sub       rsp,48
-       lea       rbp,[rsp+80]
+       sub       rsp,40
+       lea       rbp,[rsp+40]
        xor       eax,eax
-       mov       [rbp-50],rax
-       mov       [rbp-40],rcx
+       mov       [rbp-18],rax
+       mov       [rbp-8],rdx
        mov       [rbp+10],rcx
-       mov       rbx,rdx
-       test      rbx,rbx
-       je        near ptr M13_L24
-       mov       rsi,[rcx]
-       mov       rdx,rsi
-       mov       rax,[rdx+30]
-       mov       rax,[rax]
-       mov       rax,[rax+0A8]
-       test      rax,rax
-       je        near ptr M13_L13
-M13_L00:
-       mov       rcx,rax
-       mov       rdx,rbx
-       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
-       mov       rdi,rax
-       test      rdi,rdi
-       je        near ptr M13_L46
-       mov       rcx,[rsi+30]
-       mov       rcx,[rcx]
-       mov       r11,[rcx+0C0]
-       test      r11,r11
-       je        near ptr M13_L14
-M13_L01:
-       mov       rcx,offset MT_System.Linq.Enumerable+IListSkipTakeIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
-       cmp       [rdi],rcx
-       jne       near ptr M13_L27
-       mov       ebx,[rdi+20]
-       mov       r14d,[rdi+24]
-       mov       rcx,[rdi+18]
-       mov       r11,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
-       cmp       [rcx],r11
-       jne       near ptr M13_L25
-       mov       r15d,[rcx+8]
-M13_L02:
-       cmp       r15d,ebx
-       jle       near ptr M13_L26
-       dec       r15d
-       cmp       r15d,r14d
-       cmovg     r15d,r14d
-       sub       r15d,ebx
-       inc       r15d
-M13_L03:
-       test      r15d,r15d
-       jle       near ptr M13_L22
-       mov       rcx,[rbp+10]
-       mov       rbx,[rcx+8]
-       mov       edx,[rbx+8]
-       mov       r14d,[rcx+10]
-       sub       edx,r14d
-       cmp       edx,r15d
-       jge       near ptr M13_L07
-       mov       edx,r14d
-       add       edx,r15d
-       jo        near ptr M13_L54
-       cmp       dword ptr [rbx+8],0
-       jne       near ptr M13_L15
-       mov       r13d,4
-M13_L04:
-       mov       eax,7FFFFFC7
-       cmp       r13d,7FFFFFC7
-       cmova     r13d,eax
-       cmp       r13d,edx
-       cmovl     r13d,edx
-       cmp       r13d,r14d
-       jl        near ptr M13_L28
-       cmp       [rbx+8],r13d
-       je        near ptr M13_L07
-       test      r13d,r13d
-       jle       near ptr M13_L35
-       mov       rdx,[rsi+30]
-       mov       rdx,[rdx]
-       mov       rax,[rdx+88]
-       test      rax,rax
-       je        near ptr M13_L16
-M13_L05:
-       mov       rcx,rax
-       mov       edx,r13d
-       call      CORINFO_HELP_NEWARR_1_PTR
-       mov       r13,rax
-       test      r14d,r14d
-       jle       short M13_L06
-       test      rbx,rbx
-       je        near ptr M13_L32
-       mov       rcx,[rbx]
-       cmp       rcx,[r13]
-       jne       near ptr M13_L33
-       cmp       dword ptr [rcx+4],18
-       jne       near ptr M13_L33
-       cmp       r14d,[rbx+8]
-       ja        near ptr M13_L33
-       cmp       r14d,[r13+8]
-       ja        near ptr M13_L33
-       mov       r8d,r14d
-       movzx     edx,word ptr [rcx]
-       imul      r8,rdx
-       lea       rdx,[rbx+10]
-       lea       rax,[r13+10]
-       test      dword ptr [rcx],1000000
-       je        near ptr M13_L31
-       cmp       r8,4000
-       ja        near ptr M13_L30
-       mov       rcx,rax
-       call      00007FFB14E106F0
-       cmp       dword ptr [7FFB15153B10],0
-       jne       near ptr M13_L29
-M13_L06:
-       mov       rcx,[rbp+10]
-       lea       rcx,[rcx+8]
-       mov       rdx,r13
-       call      CORINFO_HELP_ASSIGN_REF
-M13_L07:
-       mov       rdx,[rsi+30]
-       mov       rdx,[rdx]
-       mov       r11,[rdx+0C8]
-       test      r11,r11
-       je        near ptr M13_L17
-M13_L08:
-       mov       rcx,[rbp+10]
-       mov       rsi,[rcx+8]
-       mov       ebx,[rcx+10]
-       mov       rax,offset MT_System.Linq.Enumerable+IListSkipTakeIterator<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
-       cmp       [rdi],rax
-       jne       near ptr M13_L45
-       mov       r11,[rdi+18]
-       mov       r14,r11
-       mov       r13d,[rdi+20]
-       mov       r12d,[rdi+24]
-       mov       rax,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
-       cmp       [r11],rax
-       jne       near ptr M13_L38
-       mov       eax,[r11+8]
-M13_L09:
-       cmp       eax,r13d
-       jle       near ptr M13_L39
-       dec       eax
-       cmp       eax,r12d
-       cmovg     eax,r12d
-       sub       eax,r13d
-       inc       eax
-M13_L10:
-       test      rsi,rsi
-       je        near ptr M13_L40
-       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
-       cmp       [rsi],rdx
-       jne       near ptr M13_L41
-       mov       edx,ebx
-       mov       r8d,eax
-       add       rdx,r8
-       mov       r8d,[rsi+8]
-       cmp       rdx,r8
-       ja        near ptr M13_L23
-       mov       edx,ebx
-       lea       rdx,[rsi+rdx*8+10]
-M13_L11:
-       mov       rsi,rdx
-       mov       ebx,eax
-       mov       edi,[rdi+20]
-       mov       r11,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person[]
-       cmp       [r14],r11
-       je        near ptr M13_L19
-       mov       r11,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
-       cmp       [r14],r11
-       je        near ptr M13_L18
-       test      ebx,ebx
-       jle       near ptr M13_L21
-       xor       r13d,r13d
-M13_L12:
-       lea       rcx,[rsi+r13]
-       mov       [rbp-50],rcx
-       mov       rcx,r14
-       mov       edx,edi
-       mov       r11,7FFAB51314F0
-       call      qword ptr [r11]
-       mov       rcx,[rbp-50]
-       mov       rdx,rax
-       call      CORINFO_HELP_CHECKED_ASSIGN_REF
-       inc       edi
-       add       r13,8
-       dec       ebx
-       jne       short M13_L12
-       jmp       near ptr M13_L21
-M13_L13:
-       mov       rcx,rdx
-       mov       rdx,7FFAB5AEA048
-       call      qword ptr [7FFAB51EC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
-       jmp       near ptr M13_L00
-M13_L14:
-       mov       rcx,rsi
-       mov       rdx,7FFAB5AEA088
-       call      qword ptr [7FFAB51EC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
-       mov       r11,rax
-       jmp       near ptr M13_L01
-M13_L15:
-       mov       r13d,[rbx+8]
-       add       r13d,r13d
-       jmp       near ptr M13_L04
-M13_L16:
-       mov       rcx,rsi
-       mov       rdx,7FFAB5A91500
-       call      qword ptr [7FFAB51EC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
-       jmp       near ptr M13_L05
-M13_L17:
-       mov       rcx,rsi
-       mov       rdx,7FFAB5AEA0A0
-       call      qword ptr [7FFAB51EC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
-       mov       r11,rax
-       jmp       near ptr M13_L08
-M13_L18:
-       mov       r8d,[r14+10]
-       mov       r10,[r14+8]
-       cmp       [r10+8],r8d
-       jb        near ptr M13_L42
-       add       r10,10
-       jmp       short M13_L20
-M13_L19:
-       lea       r10,[r14+10]
-       mov       r8d,[r14+8]
-M13_L20:
-       mov       r9d,edi
-       mov       r11d,eax
-       add       r9,r11
-       mov       r8d,r8d
-       cmp       r9,r8
-       ja        short M13_L23
-       mov       r8d,edi
-       lea       r10,[r10+r8*8]
-       mov       r8d,eax
-       shl       r8,3
-       cmp       r8,4000
-       ja        near ptr M13_L44
-       mov       rcx,rdx
-       mov       rdx,r10
-       call      00007FFB14E106F0
-       cmp       dword ptr [7FFB15153B10],0
-       jne       near ptr M13_L43
-M13_L21:
-       mov       rcx,[rbp+10]
-       add       [rcx+10],r15d
-       inc       dword ptr [rcx+14]
-M13_L22:
-       add       rsp,48
-       pop       rbx
-       pop       rsi
-       pop       rdi
-       pop       r12
-       pop       r13
-       pop       r14
-       pop       r15
-       pop       rbp
-       ret
-M13_L23:
-       call      qword ptr [7FFAB5357198]
-       int       3
-M13_L24:
-       mov       ecx,17
-       call      qword ptr [7FFAB540C228]
-       int       3
-M13_L25:
-       mov       r11,7FFAB51314E0
-       call      qword ptr [r11]
-       mov       r15d,eax
-       jmp       near ptr M13_L02
-M13_L26:
-       xor       r15d,r15d
-       jmp       near ptr M13_L03
-M13_L27:
-       mov       rcx,rdi
-       call      qword ptr [r11]
-       mov       r15d,eax
-       jmp       near ptr M13_L03
-M13_L28:
-       mov       ecx,7
-       mov       edx,0F
-       call      qword ptr [7FFAB5796D00]
-       int       3
-M13_L29:
-       call      CORINFO_HELP_POLL_GC
-       jmp       near ptr M13_L06
-M13_L30:
-       mov       rcx,rax
-       call      qword ptr [7FFAB58B5410]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
-       jmp       near ptr M13_L06
-M13_L31:
-       mov       rcx,rax
-       call      qword ptr [7FFAB51E5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
-       jmp       near ptr M13_L06
-M13_L32:
-       xor       r12d,r12d
-       jmp       short M13_L34
-M13_L33:
-       mov       rcx,rbx
-       xor       edx,edx
-       call      qword ptr [7FFAB579F6A8]; System.Array.GetLowerBound(Int32)
-       mov       r12d,eax
-M13_L34:
-       mov       rcx,r13
-       xor       edx,edx
-       call      qword ptr [7FFAB579F6A8]; System.Array.GetLowerBound(Int32)
-       mov       r9d,eax
-       mov       [rsp+20],r14d
-       xor       ecx,ecx
-       mov       [rsp+28],ecx
-       mov       rcx,rbx
-       mov       edx,r12d
-       mov       r8,r13
-       call      qword ptr [7FFAB579F6C0]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
-       jmp       near ptr M13_L06
-M13_L35:
-       mov       rdx,[rsi+30]
-       mov       rdx,[rdx]
-       mov       rdx,[rdx+90]
-       test      rdx,rdx
-       je        short M13_L36
-       jmp       short M13_L37
-M13_L36:
-       mov       rcx,rsi
-       mov       rdx,7FFAB5A93190
-       call      qword ptr [7FFAB51EC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
-       mov       rdx,rax
-M13_L37:
-       mov       rcx,rdx
-       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
-       mov       rdx,[rax]
-       mov       rcx,[rbp+10]
-       lea       rcx,[rcx+8]
-       call      CORINFO_HELP_ASSIGN_REF
-       jmp       near ptr M13_L07
-M13_L38:
-       mov       rcx,r11
-       mov       r11,7FFAB51314E8
-       call      qword ptr [r11]
-       jmp       near ptr M13_L09
-M13_L39:
-       xor       eax,eax
-       jmp       near ptr M13_L10
-M13_L40:
-       or        ebx,eax
-       jne       near ptr M13_L23
-       xor       edx,edx
-       xor       eax,eax
-       jmp       near ptr M13_L11
-M13_L41:
-       call      qword ptr [7FFAB5A77D20]
-       int       3
-M13_L42:
-       call      qword ptr [7FFAB5407A08]
-       int       3
-M13_L43:
-       call      CORINFO_HELP_POLL_GC
-       jmp       near ptr M13_L21
-M13_L44:
-       mov       rcx,rdx
-       mov       rdx,r10
-       call      qword ptr [7FFAB58B5410]; System.Buffer.BulkMoveWithWriteBarrierBatch(Byte ByRef, Byte ByRef, UIntPtr)
-       jmp       near ptr M13_L21
-M13_L45:
-       mov       rcx,rdi
-       mov       rdx,rsi
-       mov       r8d,ebx
-       call      qword ptr [r11]
-       jmp       near ptr M13_L21
-M13_L46:
-       mov       rdx,[rsi+30]
-       mov       rdx,[rdx]
-       mov       r11,[rdx+0B0]
-       test      r11,r11
-       je        short M13_L47
-       jmp       short M13_L48
-M13_L47:
-       mov       rcx,rsi
-       mov       rdx,7FFAB5AEA058
-       call      qword ptr [7FFAB51EC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
-       mov       r11,rax
-M13_L48:
-       mov       rcx,rbx
-       call      qword ptr [r11]
-       mov       [rbp-48],rax
-M13_L49:
-       mov       rcx,[rbp-48]
-       mov       r11,7FFAB51314D0
-       call      qword ptr [r11]
-       test      eax,eax
-       je        short M13_L53
-       mov       rcx,[rsi+30]
-       mov       rcx,[rcx]
-       mov       r11,[rcx+0B8]
-       test      r11,r11
-       je        short M13_L50
-       jmp       short M13_L51
-M13_L50:
-       mov       rcx,rsi
-       mov       rdx,7FFAB5AEA070
-       call      qword ptr [7FFAB51EC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
-       mov       r11,rax
-M13_L51:
-       mov       rcx,[rbp-48]
-       call      qword ptr [r11]
+       mov       [rbp+18],rdx
+       mov       [rbp+20],r8
+       mov       rax,[rbp+18]
+       mov       rax,[rax+18]
+       mov       rax,[rax+10]
+       mov       [rbp-20],rax
+       cmp       qword ptr [rbp-20],0
+       je        short M02_L00
+       mov       rax,[rbp-20]
+       mov       [rbp-10],rax
+       jmp       short M02_L01
+M02_L00:
+       mov       rcx,[rbp+18]
+       mov       rdx,7FFAB5B421A8
+       call      qword ptr [7FFAB5417B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
+       mov       [rbp-10],rax
+M02_L01:
        mov       rcx,[rbp+10]
-       inc       dword ptr [rcx+14]
-       mov       r8,[rcx+8]
-       mov       ebx,[rcx+10]
-       cmp       [r8+8],ebx
-       jbe       short M13_L52
-       lea       edx,[rbx+1]
-       mov       [rcx+10],edx
-       mov       edx,ebx
-       mov       rcx,r8
-       mov       r8,rax
-       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
-       jmp       short M13_L49
-M13_L52:
-       mov       rdx,rax
-       call      qword ptr [7FFAB535E3D0]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].AddWithResize(System.__Canon)
-       jmp       short M13_L49
-M13_L53:
-       mov       rcx,[rbp-48]
-       mov       r11,7FFAB51314D8
-       call      qword ptr [r11]
-       jmp       near ptr M13_L22
-M13_L54:
-       call      CORINFO_HELP_OVERFLOW
-       int       3
-       sub       rsp,38
-       cmp       qword ptr [rbp-48],0
-       je        short M13_L55
-       mov       rcx,[rbp-48]
-       mov       r11,7FFAB51314D8
-       call      qword ptr [r11]
-M13_L55:
+       call      qword ptr [7FFAB5A0FF18]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
+       mov       [rbp-18],rax
+       mov       rcx,[rbp-18]
+       lea       r8,[rbp+20]
+       mov       rdx,[rbp-10]
+       cmp       [rcx],ecx
+       call      qword ptr [7FFAB5A0FED0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
        nop
-       add       rsp,38
+       add       rsp,40
+       pop       rbp
        ret
-; Total bytes of code 1608
+; Total bytes of code 130
```
**Diff for AddFirst method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddFirst()
+       push      rdi
+       push      rsi
        push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       vxorps    xmm4,xmm4,xmm4
-       vmovdqu   xmmword ptr [rbp-18],xmm4
+       push      rbx
+       sub       rsp,28
        xor       eax,eax
-       mov       [rbp-8],rax
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+2F0]
-       mov       [rbp-10],rax
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB5A16C70]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       mov       [rbp-18],rax
-       mov       r8,[rbp-18]
-       mov       rdx,[rbp-10]
-       mov       rcx,7FFAB5A4B278
-       call      qword ptr [7FFAB5A16C10]; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddFirst[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
-       mov       [rbp-8],rax
-       mov       rcx,[rbp+10]
-       mov       r8,[rbp-8]
-       mov       rdx,7FFAB5A4B390
-       call      qword ptr [7FFAB5A16C40]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       nop
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 117
-; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       push      rbp
-       mov       rbp,rsp
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+50]
-       pop       rbp
-       ret
-; Total bytes of code 18
-; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddFirst[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       xor       eax,eax
-       mov       [rbp-10],rax
-       mov       [rbp-8],rcx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+10]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M02_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-18],rax
-       jmp       short M02_L01
-M02_L00:
-       mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5A38468
-       call      qword ptr [7FFAB5447B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-18],rax
-M02_L01:
-       mov       rcx,[rbp-18]
+       mov       [rsp+20],rax
+       mov       rbx,rcx
+       mov       rsi,[rbx+2F0]
+       mov       rdi,[rbx+50]
+       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddFirst>d__52<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
-       mov       [rbp-10],rax
-       mov       rcx,[rbp-10]
-       mov       edx,0FFFFFFFE
-       call      qword ptr [7FFAB5A16C88]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddFirst>d__52`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+18]
-       mov       rdx,[rbp+18]
+       mov       rbp,rax
+       mov       dword ptr [rbp+38],0FFFFFFFE
+       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
+       mov       [rbp+3C],eax
+       lea       rcx,[rbp+18]
+       mov       rdx,rsi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+28]
-       mov       rdx,[rbp+20]
+       lea       rcx,[rbp+28]
+       mov       rdx,rdi
+       call      CORINFO_HELP_ASSIGN_REF
+       mov       [rsp+20],rbp
+       mov       rbx,[rbx+90]
+       mov       rdx,[rsp+20]
+       lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 161
-; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
        xor       eax,eax
-       mov       [rbp-18],rax
-       mov       [rbp-8],rdx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+18]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M03_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-10],rax
-       jmp       short M03_L01
-M03_L00:
-       mov       rcx,[rbp+18]
-       mov       rdx,7FFAB5A385F0
-       call      qword ptr [7FFAB5447B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-10],rax
-M03_L01:
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB5A16CE8]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
-       mov       [rbp-18],rax
-       mov       rcx,[rbp-18]
-       lea       r8,[rbp+20]
-       mov       rdx,[rbp-10]
-       cmp       [rcx],ecx
-       call      qword ptr [7FFAB5A16CA0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
-       nop
-       add       rsp,40
+       mov       [rbx+8],rax
+       add       rsp,28
+       pop       rbx
        pop       rbp
+       pop       rsi
+       pop       rdi
        ret
-; Total bytes of code 130
+; Total bytes of code 127
```
**Diff for AddFirst method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddFirst()
+       push      rdi
+       push      rsi
        push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       vxorps    xmm4,xmm4,xmm4
-       vmovdqu   xmmword ptr [rbp-18],xmm4
+       push      rbx
+       sub       rsp,28
        xor       eax,eax
-       mov       [rbp-8],rax
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+2F0]
-       mov       [rbp-10],rax
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB5A16C70]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       mov       [rbp-18],rax
-       mov       r8,[rbp-18]
-       mov       rdx,[rbp-10]
-       mov       rcx,7FFAB5A4B278
-       call      qword ptr [7FFAB5A16C10]; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddFirst[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
-       mov       [rbp-8],rax
-       mov       rcx,[rbp+10]
-       mov       r8,[rbp-8]
-       mov       rdx,7FFAB5A4B390
-       call      qword ptr [7FFAB5A16C40]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       nop
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 117
-; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       push      rbp
-       mov       rbp,rsp
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+50]
-       pop       rbp
-       ret
-; Total bytes of code 18
-; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddFirst[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       xor       eax,eax
-       mov       [rbp-10],rax
-       mov       [rbp-8],rcx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+10]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M02_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-18],rax
-       jmp       short M02_L01
-M02_L00:
-       mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5A38468
-       call      qword ptr [7FFAB5447B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-18],rax
-M02_L01:
-       mov       rcx,[rbp-18]
+       mov       [rsp+20],rax
+       mov       rbx,rcx
+       mov       rsi,[rbx+2F0]
+       mov       rdi,[rbx+50]
+       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddFirst>d__52<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
-       mov       [rbp-10],rax
-       mov       rcx,[rbp-10]
-       mov       edx,0FFFFFFFE
-       call      qword ptr [7FFAB5A16C88]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddFirst>d__52`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+18]
-       mov       rdx,[rbp+18]
+       mov       rbp,rax
+       mov       dword ptr [rbp+38],0FFFFFFFE
+       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
+       mov       [rbp+3C],eax
+       lea       rcx,[rbp+18]
+       mov       rdx,rsi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+28]
-       mov       rdx,[rbp+20]
+       lea       rcx,[rbp+28]
+       mov       rdx,rdi
+       call      CORINFO_HELP_ASSIGN_REF
+       mov       [rsp+20],rbp
+       mov       rbx,[rbx+90]
+       mov       rdx,[rsp+20]
+       lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 161
-; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
        xor       eax,eax
-       mov       [rbp-18],rax
-       mov       [rbp-8],rdx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+18]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M03_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-10],rax
-       jmp       short M03_L01
-M03_L00:
-       mov       rcx,[rbp+18]
-       mov       rdx,7FFAB5A385F0
-       call      qword ptr [7FFAB5447B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-10],rax
-M03_L01:
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB5A16CE8]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
-       mov       [rbp-18],rax
-       mov       rcx,[rbp-18]
-       lea       r8,[rbp+20]
-       mov       rdx,[rbp-10]
-       cmp       [rcx],ecx
-       call      qword ptr [7FFAB5A16CA0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
-       nop
-       add       rsp,40
+       mov       [rbx+8],rax
+       add       rsp,28
+       pop       rbx
        pop       rbp
+       pop       rsi
+       pop       rdi
        ret
-; Total bytes of code 130
+; Total bytes of code 127
```
**Diff for AddFirst method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddFirst()
+       push      rdi
+       push      rsi
        push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       vxorps    xmm4,xmm4,xmm4
-       vmovdqu   xmmword ptr [rbp-18],xmm4
+       push      rbx
+       sub       rsp,28
        xor       eax,eax
-       mov       [rbp-8],rax
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+2F0]
-       mov       [rbp-10],rax
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB5A16C70]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       mov       [rbp-18],rax
-       mov       r8,[rbp-18]
-       mov       rdx,[rbp-10]
-       mov       rcx,7FFAB5A4B278
-       call      qword ptr [7FFAB5A16C10]; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddFirst[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
-       mov       [rbp-8],rax
-       mov       rcx,[rbp+10]
-       mov       r8,[rbp-8]
-       mov       rdx,7FFAB5A4B390
-       call      qword ptr [7FFAB5A16C40]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       nop
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 117
-; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       push      rbp
-       mov       rbp,rsp
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+50]
-       pop       rbp
-       ret
-; Total bytes of code 18
-; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddFirst[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       xor       eax,eax
-       mov       [rbp-10],rax
-       mov       [rbp-8],rcx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+10]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M02_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-18],rax
-       jmp       short M02_L01
-M02_L00:
-       mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5A38468
-       call      qword ptr [7FFAB5447B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-18],rax
-M02_L01:
-       mov       rcx,[rbp-18]
+       mov       [rsp+20],rax
+       mov       rbx,rcx
+       mov       rsi,[rbx+2F0]
+       mov       rdi,[rbx+50]
+       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddFirst>d__52<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
-       mov       [rbp-10],rax
-       mov       rcx,[rbp-10]
-       mov       edx,0FFFFFFFE
-       call      qword ptr [7FFAB5A16C88]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddFirst>d__52`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+18]
-       mov       rdx,[rbp+18]
+       mov       rbp,rax
+       mov       dword ptr [rbp+38],0FFFFFFFE
+       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
+       mov       [rbp+3C],eax
+       lea       rcx,[rbp+18]
+       mov       rdx,rsi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+28]
-       mov       rdx,[rbp+20]
+       lea       rcx,[rbp+28]
+       mov       rdx,rdi
+       call      CORINFO_HELP_ASSIGN_REF
+       mov       [rsp+20],rbp
+       mov       rbx,[rbx+90]
+       mov       rdx,[rsp+20]
+       lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 161
-; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
        xor       eax,eax
-       mov       [rbp-18],rax
-       mov       [rbp-8],rdx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+18]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M03_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-10],rax
-       jmp       short M03_L01
-M03_L00:
-       mov       rcx,[rbp+18]
-       mov       rdx,7FFAB5A385F0
-       call      qword ptr [7FFAB5447B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-10],rax
-M03_L01:
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB5A16CE8]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
-       mov       [rbp-18],rax
-       mov       rcx,[rbp-18]
-       lea       r8,[rbp+20]
-       mov       rdx,[rbp-10]
-       cmp       [rcx],ecx
-       call      qword ptr [7FFAB5A16CA0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
-       nop
-       add       rsp,40
+       mov       [rbx+8],rax
+       add       rsp,28
+       pop       rbx
        pop       rbp
+       pop       rsi
+       pop       rdi
        ret
-; Total bytes of code 130
+; Total bytes of code 127
```
**Diff for AddFirst method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddFirst()
+       push      rdi
+       push      rsi
        push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       vxorps    xmm4,xmm4,xmm4
-       vmovdqu   xmmword ptr [rbp-18],xmm4
+       push      rbx
+       sub       rsp,28
        xor       eax,eax
-       mov       [rbp-8],rax
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+2F0]
-       mov       [rbp-10],rax
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB5A16C70]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       mov       [rbp-18],rax
-       mov       r8,[rbp-18]
-       mov       rdx,[rbp-10]
-       mov       rcx,7FFAB5A4B278
-       call      qword ptr [7FFAB5A16C10]; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddFirst[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
-       mov       [rbp-8],rax
-       mov       rcx,[rbp+10]
-       mov       r8,[rbp-8]
-       mov       rdx,7FFAB5A4B390
-       call      qword ptr [7FFAB5A16C40]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       nop
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 117
-; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       push      rbp
-       mov       rbp,rsp
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+50]
-       pop       rbp
-       ret
-; Total bytes of code 18
-; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddFirst[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       xor       eax,eax
-       mov       [rbp-10],rax
-       mov       [rbp-8],rcx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+10]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M02_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-18],rax
-       jmp       short M02_L01
-M02_L00:
-       mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5A38468
-       call      qword ptr [7FFAB5447B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-18],rax
-M02_L01:
-       mov       rcx,[rbp-18]
+       mov       [rsp+20],rax
+       mov       rbx,rcx
+       mov       rsi,[rbx+2F0]
+       mov       rdi,[rbx+50]
+       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddFirst>d__52<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
-       mov       [rbp-10],rax
-       mov       rcx,[rbp-10]
-       mov       edx,0FFFFFFFE
-       call      qword ptr [7FFAB5A16C88]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddFirst>d__52`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+18]
-       mov       rdx,[rbp+18]
+       mov       rbp,rax
+       mov       dword ptr [rbp+38],0FFFFFFFE
+       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
+       mov       [rbp+3C],eax
+       lea       rcx,[rbp+18]
+       mov       rdx,rsi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+28]
-       mov       rdx,[rbp+20]
+       lea       rcx,[rbp+28]
+       mov       rdx,rdi
+       call      CORINFO_HELP_ASSIGN_REF
+       mov       [rsp+20],rbp
+       mov       rbx,[rbx+90]
+       mov       rdx,[rsp+20]
+       lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 161
-; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
        xor       eax,eax
-       mov       [rbp-18],rax
-       mov       [rbp-8],rdx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+18]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M03_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-10],rax
-       jmp       short M03_L01
-M03_L00:
-       mov       rcx,[rbp+18]
-       mov       rdx,7FFAB5A385F0
-       call      qword ptr [7FFAB5447B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-10],rax
-M03_L01:
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB5A16CE8]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
-       mov       [rbp-18],rax
-       mov       rcx,[rbp-18]
-       lea       r8,[rbp+20]
-       mov       rdx,[rbp-10]
-       cmp       [rcx],ecx
-       call      qword ptr [7FFAB5A16CA0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
-       nop
-       add       rsp,40
+       mov       [rbx+8],rax
+       add       rsp,28
+       pop       rbx
        pop       rbp
+       pop       rsi
+       pop       rdi
        ret
-; Total bytes of code 130
+; Total bytes of code 127
```
**Diff for AddFirst method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddFirst()
+       push      rdi
+       push      rsi
        push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       vxorps    xmm4,xmm4,xmm4
-       vmovdqu   xmmword ptr [rbp-18],xmm4
+       push      rbx
+       sub       rsp,28
        xor       eax,eax
-       mov       [rbp-8],rax
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+2F0]
-       mov       [rbp-10],rax
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB5A16C70]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       mov       [rbp-18],rax
-       mov       r8,[rbp-18]
-       mov       rdx,[rbp-10]
-       mov       rcx,7FFAB5A4B278
-       call      qword ptr [7FFAB5A16C10]; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddFirst[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
-       mov       [rbp-8],rax
-       mov       rcx,[rbp+10]
-       mov       r8,[rbp-8]
-       mov       rdx,7FFAB5A4B390
-       call      qword ptr [7FFAB5A16C40]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       nop
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 117
-; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       push      rbp
-       mov       rbp,rsp
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+50]
-       pop       rbp
-       ret
-; Total bytes of code 18
-; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddFirst[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       xor       eax,eax
-       mov       [rbp-10],rax
-       mov       [rbp-8],rcx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+10]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M02_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-18],rax
-       jmp       short M02_L01
-M02_L00:
-       mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5A38468
-       call      qword ptr [7FFAB5447B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-18],rax
-M02_L01:
-       mov       rcx,[rbp-18]
+       mov       [rsp+20],rax
+       mov       rbx,rcx
+       mov       rsi,[rbx+2F0]
+       mov       rdi,[rbx+50]
+       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddFirst>d__52<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
-       mov       [rbp-10],rax
-       mov       rcx,[rbp-10]
-       mov       edx,0FFFFFFFE
-       call      qword ptr [7FFAB5A16C88]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddFirst>d__52`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+18]
-       mov       rdx,[rbp+18]
+       mov       rbp,rax
+       mov       dword ptr [rbp+38],0FFFFFFFE
+       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
+       mov       [rbp+3C],eax
+       lea       rcx,[rbp+18]
+       mov       rdx,rsi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+28]
-       mov       rdx,[rbp+20]
+       lea       rcx,[rbp+28]
+       mov       rdx,rdi
+       call      CORINFO_HELP_ASSIGN_REF
+       mov       [rsp+20],rbp
+       mov       rbx,[rbx+90]
+       mov       rdx,[rsp+20]
+       lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 161
-; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
        xor       eax,eax
-       mov       [rbp-18],rax
-       mov       [rbp-8],rdx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+18]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M03_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-10],rax
-       jmp       short M03_L01
-M03_L00:
-       mov       rcx,[rbp+18]
-       mov       rdx,7FFAB5A385F0
-       call      qword ptr [7FFAB5447B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-10],rax
-M03_L01:
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB5A16CE8]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
-       mov       [rbp-18],rax
-       mov       rcx,[rbp-18]
-       lea       r8,[rbp+20]
-       mov       rdx,[rbp-10]
-       cmp       [rcx],ecx
-       call      qword ptr [7FFAB5A16CA0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
-       nop
-       add       rsp,40
+       mov       [rbx+8],rax
+       add       rsp,28
+       pop       rbx
        pop       rbp
+       pop       rsi
+       pop       rdi
        ret
-; Total bytes of code 130
+; Total bytes of code 127
```
**Diff for AddFirst method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddFirst()
+       push      rdi
+       push      rsi
        push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       vxorps    xmm4,xmm4,xmm4
-       vmovdqu   xmmword ptr [rbp-18],xmm4
+       push      rbx
+       sub       rsp,28
        xor       eax,eax
-       mov       [rbp-8],rax
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+2F0]
-       mov       [rbp-10],rax
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB5A16C70]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       mov       [rbp-18],rax
-       mov       r8,[rbp-18]
-       mov       rdx,[rbp-10]
-       mov       rcx,7FFAB5A4B278
-       call      qword ptr [7FFAB5A16C10]; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddFirst[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
-       mov       [rbp-8],rax
-       mov       rcx,[rbp+10]
-       mov       r8,[rbp-8]
-       mov       rdx,7FFAB5A4B390
-       call      qword ptr [7FFAB5A16C40]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       nop
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 117
-; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       push      rbp
-       mov       rbp,rsp
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+50]
-       pop       rbp
-       ret
-; Total bytes of code 18
-; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddFirst[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       xor       eax,eax
-       mov       [rbp-10],rax
-       mov       [rbp-8],rcx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+10]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M02_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-18],rax
-       jmp       short M02_L01
-M02_L00:
-       mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5A38468
-       call      qword ptr [7FFAB5447B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-18],rax
-M02_L01:
-       mov       rcx,[rbp-18]
+       mov       [rsp+20],rax
+       mov       rbx,rcx
+       mov       rsi,[rbx+2F0]
+       mov       rdi,[rbx+50]
+       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddFirst>d__52<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
-       mov       [rbp-10],rax
-       mov       rcx,[rbp-10]
-       mov       edx,0FFFFFFFE
-       call      qword ptr [7FFAB5A16C88]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddFirst>d__52`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+18]
-       mov       rdx,[rbp+18]
+       mov       rbp,rax
+       mov       dword ptr [rbp+38],0FFFFFFFE
+       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
+       mov       [rbp+3C],eax
+       lea       rcx,[rbp+18]
+       mov       rdx,rsi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+28]
-       mov       rdx,[rbp+20]
+       lea       rcx,[rbp+28]
+       mov       rdx,rdi
+       call      CORINFO_HELP_ASSIGN_REF
+       mov       [rsp+20],rbp
+       mov       rbx,[rbx+90]
+       mov       rdx,[rsp+20]
+       lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 161
-; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
        xor       eax,eax
-       mov       [rbp-18],rax
-       mov       [rbp-8],rdx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+18]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M03_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-10],rax
-       jmp       short M03_L01
-M03_L00:
-       mov       rcx,[rbp+18]
-       mov       rdx,7FFAB5A385F0
-       call      qword ptr [7FFAB5447B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-10],rax
-M03_L01:
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB5A16CE8]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
-       mov       [rbp-18],rax
-       mov       rcx,[rbp-18]
-       lea       r8,[rbp+20]
-       mov       rdx,[rbp-10]
-       cmp       [rcx],ecx
-       call      qword ptr [7FFAB5A16CA0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
-       nop
-       add       rsp,40
+       mov       [rbx+8],rax
+       add       rsp,28
+       pop       rbx
        pop       rbp
+       pop       rsi
+       pop       rdi
        ret
-; Total bytes of code 130
+; Total bytes of code 127
```
**Diff for AddFirst method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddFirst()
+       push      rdi
+       push      rsi
        push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       vxorps    xmm4,xmm4,xmm4
-       vmovdqu   xmmword ptr [rbp-18],xmm4
+       push      rbx
+       sub       rsp,28
        xor       eax,eax
-       mov       [rbp-8],rax
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+2F0]
-       mov       [rbp-10],rax
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB5A16C70]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       mov       [rbp-18],rax
-       mov       r8,[rbp-18]
-       mov       rdx,[rbp-10]
-       mov       rcx,7FFAB5A4B278
-       call      qword ptr [7FFAB5A16C10]; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddFirst[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
-       mov       [rbp-8],rax
-       mov       rcx,[rbp+10]
-       mov       r8,[rbp-8]
-       mov       rdx,7FFAB5A4B390
-       call      qword ptr [7FFAB5A16C40]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       nop
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 117
-; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       push      rbp
-       mov       rbp,rsp
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+50]
-       pop       rbp
-       ret
-; Total bytes of code 18
-; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddFirst[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       xor       eax,eax
-       mov       [rbp-10],rax
-       mov       [rbp-8],rcx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+10]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M02_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-18],rax
-       jmp       short M02_L01
-M02_L00:
-       mov       rcx,[rbp+10]
-       mov       rdx,7FFAB5A38468
-       call      qword ptr [7FFAB5447B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-18],rax
-M02_L01:
-       mov       rcx,[rbp-18]
+       mov       [rsp+20],rax
+       mov       rbx,rcx
+       mov       rsi,[rbx+2F0]
+       mov       rdi,[rbx+50]
+       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddFirst>d__52<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
-       mov       [rbp-10],rax
-       mov       rcx,[rbp-10]
-       mov       edx,0FFFFFFFE
-       call      qword ptr [7FFAB5A16C88]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddFirst>d__52`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+18]
-       mov       rdx,[rbp+18]
+       mov       rbp,rax
+       mov       dword ptr [rbp+38],0FFFFFFFE
+       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
+       mov       [rbp+3C],eax
+       lea       rcx,[rbp+18]
+       mov       rdx,rsi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+28]
-       mov       rdx,[rbp+20]
+       lea       rcx,[rbp+28]
+       mov       rdx,rdi
+       call      CORINFO_HELP_ASSIGN_REF
+       mov       [rsp+20],rbp
+       mov       rbx,[rbx+90]
+       mov       rdx,[rsp+20]
+       lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 161
-; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
        xor       eax,eax
-       mov       [rbp-18],rax
-       mov       [rbp-8],rdx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+18]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M03_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-10],rax
-       jmp       short M03_L01
-M03_L00:
-       mov       rcx,[rbp+18]
-       mov       rdx,7FFAB5A385F0
-       call      qword ptr [7FFAB5447B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-10],rax
-M03_L01:
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB5A16CE8]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
-       mov       [rbp-18],rax
-       mov       rcx,[rbp-18]
-       lea       r8,[rbp+20]
-       mov       rdx,[rbp-10]
-       cmp       [rcx],ecx
-       call      qword ptr [7FFAB5A16CA0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
-       nop
-       add       rsp,40
+       mov       [rbx+8],rax
+       add       rsp,28
+       pop       rbx
        pop       rbp
+       pop       rsi
+       pop       rdi
        ret
-; Total bytes of code 130
+; Total bytes of code 127
```
**Diff for AddFirst method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddFirst method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddFirst method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddFirst method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddFirst method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddFirst method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddFirst method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddFirst method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddFirst method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddFirst method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddFirst method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddFirst method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddFirst method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddFirst method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddFirst method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddFirst method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddFirst method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddFirst method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddFirst method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddFirst method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddFirst method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddIf method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddIf()
+       push      rdi
+       push      rsi
        push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       vxorps    xmm4,xmm4,xmm4
-       vmovdqu   xmmword ptr [rbp-18],xmm4
+       push      rbx
+       sub       rsp,28
        xor       eax,eax
-       mov       [rbp-8],rax
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+2F0]
-       mov       [rbp-10],rax
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB58CF0C0]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       mov       [rbp-18],rax
-       mov       r8,[rbp-18]
-       mov       rdx,[rbp-10]
-       mov       rcx,7FFAB59B74C0
-       mov       r9d,1
-       call      qword ptr [7FFAB58CF060]; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddIf[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, Boolean)
-       mov       [rbp-8],rax
-       mov       rcx,[rbp+10]
-       mov       r8,[rbp-8]
-       mov       rdx,7FFAB59B75D8
-       call      qword ptr [7FFAB58CF090]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       nop
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 123
-; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       push      rbp
-       mov       rbp,rsp
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+50]
-       pop       rbp
-       ret
-; Total bytes of code 18
-; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddIf[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, Boolean)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       xor       eax,eax
-       mov       [rbp-10],rax
-       mov       [rbp-8],rcx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       [rbp+28],r9d
-       mov       rax,[rbp+10]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M02_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-18],rax
-       jmp       short M02_L01
-M02_L00:
-       mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59A93A0
-       call      qword ptr [7FFAB5417B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-18],rax
-M02_L01:
-       mov       rcx,[rbp-18]
+       mov       [rsp+20],rax
+       mov       rbx,rcx
+       mov       rsi,[rbx+2F0]
+       mov       rdi,[rbx+50]
+       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddIf>d__57<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
-       mov       [rbp-10],rax
-       mov       rcx,[rbp-10]
-       mov       edx,0FFFFFFFE
-       call      qword ptr [7FFAB58CF0D8]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddIf>d__57`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+18]
-       mov       rdx,[rbp+18]
+       mov       rbp,rax
+       mov       dword ptr [rbp+38],0FFFFFFFE
+       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
+       mov       [rbp+3C],eax
+       lea       rcx,[rbp+18]
+       mov       rdx,rsi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+28]
-       mov       rdx,[rbp+20]
+       lea       rcx,[rbp+28]
+       mov       rdx,rdi
+       call      CORINFO_HELP_ASSIGN_REF
+       mov       byte ptr [rbp+41],1
+       mov       [rsp+20],rbp
+       mov       rbx,[rbx+90]
+       mov       rdx,[rsp+20]
+       lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       mov       ecx,[rbp+28]
-       mov       [rax+41],cl
-       mov       rax,[rbp-10]
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 175
-; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
        xor       eax,eax
-       mov       [rbp-18],rax
-       mov       [rbp-8],rdx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+18]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M03_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-10],rax
-       jmp       short M03_L01
-M03_L00:
-       mov       rcx,[rbp+18]
-       mov       rdx,7FFAB59A9530
-       call      qword ptr [7FFAB5417B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-10],rax
-M03_L01:
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB58CF138]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
-       mov       [rbp-18],rax
-       mov       rcx,[rbp-18]
-       lea       r8,[rbp+20]
-       mov       rdx,[rbp-10]
-       cmp       [rcx],ecx
-       call      qword ptr [7FFAB58CF0F0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
-       nop
-       add       rsp,40
+       mov       [rbx+8],rax
+       add       rsp,28
+       pop       rbx
        pop       rbp
+       pop       rsi
+       pop       rdi
        ret
-; Total bytes of code 130
+; Total bytes of code 131
```
**Diff for AddIf method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddIf()
+       push      rdi
+       push      rsi
        push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       vxorps    xmm4,xmm4,xmm4
-       vmovdqu   xmmword ptr [rbp-18],xmm4
+       push      rbx
+       sub       rsp,28
        xor       eax,eax
-       mov       [rbp-8],rax
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+2F0]
-       mov       [rbp-10],rax
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB58CF0C0]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       mov       [rbp-18],rax
-       mov       r8,[rbp-18]
-       mov       rdx,[rbp-10]
-       mov       rcx,7FFAB59B74C0
-       mov       r9d,1
-       call      qword ptr [7FFAB58CF060]; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddIf[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, Boolean)
-       mov       [rbp-8],rax
-       mov       rcx,[rbp+10]
-       mov       r8,[rbp-8]
-       mov       rdx,7FFAB59B75D8
-       call      qword ptr [7FFAB58CF090]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       nop
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 123
-; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       push      rbp
-       mov       rbp,rsp
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+50]
-       pop       rbp
-       ret
-; Total bytes of code 18
-; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddIf[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, Boolean)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       xor       eax,eax
-       mov       [rbp-10],rax
-       mov       [rbp-8],rcx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       [rbp+28],r9d
-       mov       rax,[rbp+10]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M02_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-18],rax
-       jmp       short M02_L01
-M02_L00:
-       mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59A93A0
-       call      qword ptr [7FFAB5417B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-18],rax
-M02_L01:
-       mov       rcx,[rbp-18]
+       mov       [rsp+20],rax
+       mov       rbx,rcx
+       mov       rsi,[rbx+2F0]
+       mov       rdi,[rbx+50]
+       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddIf>d__57<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
-       mov       [rbp-10],rax
-       mov       rcx,[rbp-10]
-       mov       edx,0FFFFFFFE
-       call      qword ptr [7FFAB58CF0D8]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddIf>d__57`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+18]
-       mov       rdx,[rbp+18]
+       mov       rbp,rax
+       mov       dword ptr [rbp+38],0FFFFFFFE
+       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
+       mov       [rbp+3C],eax
+       lea       rcx,[rbp+18]
+       mov       rdx,rsi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+28]
-       mov       rdx,[rbp+20]
+       lea       rcx,[rbp+28]
+       mov       rdx,rdi
+       call      CORINFO_HELP_ASSIGN_REF
+       mov       byte ptr [rbp+41],1
+       mov       [rsp+20],rbp
+       mov       rbx,[rbx+90]
+       mov       rdx,[rsp+20]
+       lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       mov       ecx,[rbp+28]
-       mov       [rax+41],cl
-       mov       rax,[rbp-10]
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 175
-; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
        xor       eax,eax
-       mov       [rbp-18],rax
-       mov       [rbp-8],rdx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+18]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M03_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-10],rax
-       jmp       short M03_L01
-M03_L00:
-       mov       rcx,[rbp+18]
-       mov       rdx,7FFAB59A9530
-       call      qword ptr [7FFAB5417B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-10],rax
-M03_L01:
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB58CF138]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
-       mov       [rbp-18],rax
-       mov       rcx,[rbp-18]
-       lea       r8,[rbp+20]
-       mov       rdx,[rbp-10]
-       cmp       [rcx],ecx
-       call      qword ptr [7FFAB58CF0F0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
-       nop
-       add       rsp,40
+       mov       [rbx+8],rax
+       add       rsp,28
+       pop       rbx
        pop       rbp
+       pop       rsi
+       pop       rdi
        ret
-; Total bytes of code 130
+; Total bytes of code 131
```
**Diff for AddIf method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddIf()
+       push      rdi
+       push      rsi
        push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       vxorps    xmm4,xmm4,xmm4
-       vmovdqu   xmmword ptr [rbp-18],xmm4
+       push      rbx
+       sub       rsp,28
        xor       eax,eax
-       mov       [rbp-8],rax
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+2F0]
-       mov       [rbp-10],rax
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB58CF0C0]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       mov       [rbp-18],rax
-       mov       r8,[rbp-18]
-       mov       rdx,[rbp-10]
-       mov       rcx,7FFAB59B74C0
-       mov       r9d,1
-       call      qword ptr [7FFAB58CF060]; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddIf[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, Boolean)
-       mov       [rbp-8],rax
-       mov       rcx,[rbp+10]
-       mov       r8,[rbp-8]
-       mov       rdx,7FFAB59B75D8
-       call      qword ptr [7FFAB58CF090]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       nop
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 123
-; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       push      rbp
-       mov       rbp,rsp
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+50]
-       pop       rbp
-       ret
-; Total bytes of code 18
-; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddIf[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, Boolean)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       xor       eax,eax
-       mov       [rbp-10],rax
-       mov       [rbp-8],rcx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       [rbp+28],r9d
-       mov       rax,[rbp+10]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M02_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-18],rax
-       jmp       short M02_L01
-M02_L00:
-       mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59A93A0
-       call      qword ptr [7FFAB5417B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-18],rax
-M02_L01:
-       mov       rcx,[rbp-18]
+       mov       [rsp+20],rax
+       mov       rbx,rcx
+       mov       rsi,[rbx+2F0]
+       mov       rdi,[rbx+50]
+       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddIf>d__57<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
-       mov       [rbp-10],rax
-       mov       rcx,[rbp-10]
-       mov       edx,0FFFFFFFE
-       call      qword ptr [7FFAB58CF0D8]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddIf>d__57`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+18]
-       mov       rdx,[rbp+18]
+       mov       rbp,rax
+       mov       dword ptr [rbp+38],0FFFFFFFE
+       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
+       mov       [rbp+3C],eax
+       lea       rcx,[rbp+18]
+       mov       rdx,rsi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+28]
-       mov       rdx,[rbp+20]
+       lea       rcx,[rbp+28]
+       mov       rdx,rdi
+       call      CORINFO_HELP_ASSIGN_REF
+       mov       byte ptr [rbp+41],1
+       mov       [rsp+20],rbp
+       mov       rbx,[rbx+90]
+       mov       rdx,[rsp+20]
+       lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       mov       ecx,[rbp+28]
-       mov       [rax+41],cl
-       mov       rax,[rbp-10]
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 175
-; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
        xor       eax,eax
-       mov       [rbp-18],rax
-       mov       [rbp-8],rdx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+18]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M03_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-10],rax
-       jmp       short M03_L01
-M03_L00:
-       mov       rcx,[rbp+18]
-       mov       rdx,7FFAB59A9530
-       call      qword ptr [7FFAB5417B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-10],rax
-M03_L01:
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB58CF138]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
-       mov       [rbp-18],rax
-       mov       rcx,[rbp-18]
-       lea       r8,[rbp+20]
-       mov       rdx,[rbp-10]
-       cmp       [rcx],ecx
-       call      qword ptr [7FFAB58CF0F0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
-       nop
-       add       rsp,40
+       mov       [rbx+8],rax
+       add       rsp,28
+       pop       rbx
        pop       rbp
+       pop       rsi
+       pop       rdi
        ret
-; Total bytes of code 130
+; Total bytes of code 131
```
**Diff for AddIf method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddIf()
+       push      rdi
+       push      rsi
        push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       vxorps    xmm4,xmm4,xmm4
-       vmovdqu   xmmword ptr [rbp-18],xmm4
+       push      rbx
+       sub       rsp,28
        xor       eax,eax
-       mov       [rbp-8],rax
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+2F0]
-       mov       [rbp-10],rax
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB58CF0C0]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       mov       [rbp-18],rax
-       mov       r8,[rbp-18]
-       mov       rdx,[rbp-10]
-       mov       rcx,7FFAB59B74C0
-       mov       r9d,1
-       call      qword ptr [7FFAB58CF060]; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddIf[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, Boolean)
-       mov       [rbp-8],rax
-       mov       rcx,[rbp+10]
-       mov       r8,[rbp-8]
-       mov       rdx,7FFAB59B75D8
-       call      qword ptr [7FFAB58CF090]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       nop
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 123
-; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       push      rbp
-       mov       rbp,rsp
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+50]
-       pop       rbp
-       ret
-; Total bytes of code 18
-; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddIf[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, Boolean)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       xor       eax,eax
-       mov       [rbp-10],rax
-       mov       [rbp-8],rcx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       [rbp+28],r9d
-       mov       rax,[rbp+10]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M02_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-18],rax
-       jmp       short M02_L01
-M02_L00:
-       mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59A93A0
-       call      qword ptr [7FFAB5417B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-18],rax
-M02_L01:
-       mov       rcx,[rbp-18]
+       mov       [rsp+20],rax
+       mov       rbx,rcx
+       mov       rsi,[rbx+2F0]
+       mov       rdi,[rbx+50]
+       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddIf>d__57<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
-       mov       [rbp-10],rax
-       mov       rcx,[rbp-10]
-       mov       edx,0FFFFFFFE
-       call      qword ptr [7FFAB58CF0D8]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddIf>d__57`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+18]
-       mov       rdx,[rbp+18]
+       mov       rbp,rax
+       mov       dword ptr [rbp+38],0FFFFFFFE
+       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
+       mov       [rbp+3C],eax
+       lea       rcx,[rbp+18]
+       mov       rdx,rsi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+28]
-       mov       rdx,[rbp+20]
+       lea       rcx,[rbp+28]
+       mov       rdx,rdi
+       call      CORINFO_HELP_ASSIGN_REF
+       mov       byte ptr [rbp+41],1
+       mov       [rsp+20],rbp
+       mov       rbx,[rbx+90]
+       mov       rdx,[rsp+20]
+       lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       mov       ecx,[rbp+28]
-       mov       [rax+41],cl
-       mov       rax,[rbp-10]
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 175
-; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
        xor       eax,eax
-       mov       [rbp-18],rax
-       mov       [rbp-8],rdx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+18]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M03_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-10],rax
-       jmp       short M03_L01
-M03_L00:
-       mov       rcx,[rbp+18]
-       mov       rdx,7FFAB59A9530
-       call      qword ptr [7FFAB5417B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-10],rax
-M03_L01:
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB58CF138]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
-       mov       [rbp-18],rax
-       mov       rcx,[rbp-18]
-       lea       r8,[rbp+20]
-       mov       rdx,[rbp-10]
-       cmp       [rcx],ecx
-       call      qword ptr [7FFAB58CF0F0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
-       nop
-       add       rsp,40
+       mov       [rbx+8],rax
+       add       rsp,28
+       pop       rbx
        pop       rbp
+       pop       rsi
+       pop       rdi
        ret
-; Total bytes of code 130
+; Total bytes of code 131
```
**Diff for AddIf method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddIf()
+       push      rdi
+       push      rsi
        push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       vxorps    xmm4,xmm4,xmm4
-       vmovdqu   xmmword ptr [rbp-18],xmm4
+       push      rbx
+       sub       rsp,28
        xor       eax,eax
-       mov       [rbp-8],rax
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+2F0]
-       mov       [rbp-10],rax
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB58CF0C0]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       mov       [rbp-18],rax
-       mov       r8,[rbp-18]
-       mov       rdx,[rbp-10]
-       mov       rcx,7FFAB59B74C0
-       mov       r9d,1
-       call      qword ptr [7FFAB58CF060]; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddIf[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, Boolean)
-       mov       [rbp-8],rax
-       mov       rcx,[rbp+10]
-       mov       r8,[rbp-8]
-       mov       rdx,7FFAB59B75D8
-       call      qword ptr [7FFAB58CF090]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       nop
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 123
-; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       push      rbp
-       mov       rbp,rsp
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+50]
-       pop       rbp
-       ret
-; Total bytes of code 18
-; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddIf[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, Boolean)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       xor       eax,eax
-       mov       [rbp-10],rax
-       mov       [rbp-8],rcx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       [rbp+28],r9d
-       mov       rax,[rbp+10]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M02_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-18],rax
-       jmp       short M02_L01
-M02_L00:
-       mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59A93A0
-       call      qword ptr [7FFAB5417B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-18],rax
-M02_L01:
-       mov       rcx,[rbp-18]
+       mov       [rsp+20],rax
+       mov       rbx,rcx
+       mov       rsi,[rbx+2F0]
+       mov       rdi,[rbx+50]
+       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddIf>d__57<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
-       mov       [rbp-10],rax
-       mov       rcx,[rbp-10]
-       mov       edx,0FFFFFFFE
-       call      qword ptr [7FFAB58CF0D8]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddIf>d__57`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+18]
-       mov       rdx,[rbp+18]
+       mov       rbp,rax
+       mov       dword ptr [rbp+38],0FFFFFFFE
+       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
+       mov       [rbp+3C],eax
+       lea       rcx,[rbp+18]
+       mov       rdx,rsi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+28]
-       mov       rdx,[rbp+20]
+       lea       rcx,[rbp+28]
+       mov       rdx,rdi
+       call      CORINFO_HELP_ASSIGN_REF
+       mov       byte ptr [rbp+41],1
+       mov       [rsp+20],rbp
+       mov       rbx,[rbx+90]
+       mov       rdx,[rsp+20]
+       lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       mov       ecx,[rbp+28]
-       mov       [rax+41],cl
-       mov       rax,[rbp-10]
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 175
-; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
        xor       eax,eax
-       mov       [rbp-18],rax
-       mov       [rbp-8],rdx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+18]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M03_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-10],rax
-       jmp       short M03_L01
-M03_L00:
-       mov       rcx,[rbp+18]
-       mov       rdx,7FFAB59A9530
-       call      qword ptr [7FFAB5417B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-10],rax
-M03_L01:
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB58CF138]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
-       mov       [rbp-18],rax
-       mov       rcx,[rbp-18]
-       lea       r8,[rbp+20]
-       mov       rdx,[rbp-10]
-       cmp       [rcx],ecx
-       call      qword ptr [7FFAB58CF0F0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
-       nop
-       add       rsp,40
+       mov       [rbx+8],rax
+       add       rsp,28
+       pop       rbx
        pop       rbp
+       pop       rsi
+       pop       rdi
        ret
-; Total bytes of code 130
+; Total bytes of code 131
```
**Diff for AddIf method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddIf()
+       push      rdi
+       push      rsi
        push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       vxorps    xmm4,xmm4,xmm4
-       vmovdqu   xmmword ptr [rbp-18],xmm4
+       push      rbx
+       sub       rsp,28
        xor       eax,eax
-       mov       [rbp-8],rax
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+2F0]
-       mov       [rbp-10],rax
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB58CF0C0]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       mov       [rbp-18],rax
-       mov       r8,[rbp-18]
-       mov       rdx,[rbp-10]
-       mov       rcx,7FFAB59B74C0
-       mov       r9d,1
-       call      qword ptr [7FFAB58CF060]; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddIf[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, Boolean)
-       mov       [rbp-8],rax
-       mov       rcx,[rbp+10]
-       mov       r8,[rbp-8]
-       mov       rdx,7FFAB59B75D8
-       call      qword ptr [7FFAB58CF090]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       nop
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 123
-; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       push      rbp
-       mov       rbp,rsp
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+50]
-       pop       rbp
-       ret
-; Total bytes of code 18
-; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddIf[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, Boolean)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       xor       eax,eax
-       mov       [rbp-10],rax
-       mov       [rbp-8],rcx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       [rbp+28],r9d
-       mov       rax,[rbp+10]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M02_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-18],rax
-       jmp       short M02_L01
-M02_L00:
-       mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59A93A0
-       call      qword ptr [7FFAB5417B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-18],rax
-M02_L01:
-       mov       rcx,[rbp-18]
+       mov       [rsp+20],rax
+       mov       rbx,rcx
+       mov       rsi,[rbx+2F0]
+       mov       rdi,[rbx+50]
+       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddIf>d__57<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
-       mov       [rbp-10],rax
-       mov       rcx,[rbp-10]
-       mov       edx,0FFFFFFFE
-       call      qword ptr [7FFAB58CF0D8]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddIf>d__57`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+18]
-       mov       rdx,[rbp+18]
+       mov       rbp,rax
+       mov       dword ptr [rbp+38],0FFFFFFFE
+       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
+       mov       [rbp+3C],eax
+       lea       rcx,[rbp+18]
+       mov       rdx,rsi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+28]
-       mov       rdx,[rbp+20]
+       lea       rcx,[rbp+28]
+       mov       rdx,rdi
+       call      CORINFO_HELP_ASSIGN_REF
+       mov       byte ptr [rbp+41],1
+       mov       [rsp+20],rbp
+       mov       rbx,[rbx+90]
+       mov       rdx,[rsp+20]
+       lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       mov       ecx,[rbp+28]
-       mov       [rax+41],cl
-       mov       rax,[rbp-10]
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 175
-; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
        xor       eax,eax
-       mov       [rbp-18],rax
-       mov       [rbp-8],rdx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+18]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M03_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-10],rax
-       jmp       short M03_L01
-M03_L00:
-       mov       rcx,[rbp+18]
-       mov       rdx,7FFAB59A9530
-       call      qword ptr [7FFAB5417B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-10],rax
-M03_L01:
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB58CF138]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
-       mov       [rbp-18],rax
-       mov       rcx,[rbp-18]
-       lea       r8,[rbp+20]
-       mov       rdx,[rbp-10]
-       cmp       [rcx],ecx
-       call      qword ptr [7FFAB58CF0F0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
-       nop
-       add       rsp,40
+       mov       [rbx+8],rax
+       add       rsp,28
+       pop       rbx
        pop       rbp
+       pop       rsi
+       pop       rdi
        ret
-; Total bytes of code 130
+; Total bytes of code 131
```
**Diff for AddIf method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddIf()
+       push      rdi
+       push      rsi
        push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       vxorps    xmm4,xmm4,xmm4
-       vmovdqu   xmmword ptr [rbp-18],xmm4
+       push      rbx
+       sub       rsp,28
        xor       eax,eax
-       mov       [rbp-8],rax
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+2F0]
-       mov       [rbp-10],rax
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB58CF0C0]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       mov       [rbp-18],rax
-       mov       r8,[rbp-18]
-       mov       rdx,[rbp-10]
-       mov       rcx,7FFAB59B74C0
-       mov       r9d,1
-       call      qword ptr [7FFAB58CF060]; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddIf[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, Boolean)
-       mov       [rbp-8],rax
-       mov       rcx,[rbp+10]
-       mov       r8,[rbp-8]
-       mov       rdx,7FFAB59B75D8
-       call      qword ptr [7FFAB58CF090]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       nop
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 123
-; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       push      rbp
-       mov       rbp,rsp
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+50]
-       pop       rbp
-       ret
-; Total bytes of code 18
-; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddIf[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, Boolean)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       xor       eax,eax
-       mov       [rbp-10],rax
-       mov       [rbp-8],rcx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       [rbp+28],r9d
-       mov       rax,[rbp+10]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M02_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-18],rax
-       jmp       short M02_L01
-M02_L00:
-       mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59A93A0
-       call      qword ptr [7FFAB5417B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-18],rax
-M02_L01:
-       mov       rcx,[rbp-18]
+       mov       [rsp+20],rax
+       mov       rbx,rcx
+       mov       rsi,[rbx+2F0]
+       mov       rdi,[rbx+50]
+       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddIf>d__57<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
-       mov       [rbp-10],rax
-       mov       rcx,[rbp-10]
-       mov       edx,0FFFFFFFE
-       call      qword ptr [7FFAB58CF0D8]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddIf>d__57`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+18]
-       mov       rdx,[rbp+18]
+       mov       rbp,rax
+       mov       dword ptr [rbp+38],0FFFFFFFE
+       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
+       mov       [rbp+3C],eax
+       lea       rcx,[rbp+18]
+       mov       rdx,rsi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+28]
-       mov       rdx,[rbp+20]
+       lea       rcx,[rbp+28]
+       mov       rdx,rdi
+       call      CORINFO_HELP_ASSIGN_REF
+       mov       byte ptr [rbp+41],1
+       mov       [rsp+20],rbp
+       mov       rbx,[rbx+90]
+       mov       rdx,[rsp+20]
+       lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       mov       ecx,[rbp+28]
-       mov       [rax+41],cl
-       mov       rax,[rbp-10]
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 175
-; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
        xor       eax,eax
-       mov       [rbp-18],rax
-       mov       [rbp-8],rdx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+18]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M03_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-10],rax
-       jmp       short M03_L01
-M03_L00:
-       mov       rcx,[rbp+18]
-       mov       rdx,7FFAB59A9530
-       call      qword ptr [7FFAB5417B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-10],rax
-M03_L01:
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB58CF138]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
-       mov       [rbp-18],rax
-       mov       rcx,[rbp-18]
-       lea       r8,[rbp+20]
-       mov       rdx,[rbp-10]
-       cmp       [rcx],ecx
-       call      qword ptr [7FFAB58CF0F0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
-       nop
-       add       rsp,40
+       mov       [rbx+8],rax
+       add       rsp,28
+       pop       rbx
        pop       rbp
+       pop       rsi
+       pop       rdi
        ret
-; Total bytes of code 130
+; Total bytes of code 131
```
**Diff for AddIf method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddIf method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddIf method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddIf method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddIf method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddIf method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddIf method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddIf method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddIf method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddIf method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddIf method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddIf method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddIf method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddIf method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddIf method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddIf method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddIf method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddIf method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddIf method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddIf method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddIf method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddLast method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddLast()
+       push      rdi
+       push      rsi
        push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       vxorps    xmm4,xmm4,xmm4
-       vmovdqu   xmmword ptr [rbp-18],xmm4
+       push      rbx
+       sub       rsp,28
        xor       eax,eax
-       mov       [rbp-8],rax
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+2F0]
-       mov       [rbp-10],rax
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB59D6508]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       mov       [rbp-18],rax
-       mov       r8,[rbp-18]
-       mov       rdx,[rbp-10]
-       mov       rcx,7FFAB5A07B60
-       call      qword ptr [7FFAB59D64A8]; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddLast[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
-       mov       [rbp-8],rax
-       mov       rcx,[rbp+10]
-       mov       r8,[rbp-8]
-       mov       rdx,7FFAB5A07C78
-       call      qword ptr [7FFAB59D64D8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       nop
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 117
-; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       push      rbp
-       mov       rbp,rsp
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+50]
-       pop       rbp
-       ret
-; Total bytes of code 18
-; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddLast[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       xor       eax,eax
-       mov       [rbp-10],rax
-       mov       [rbp-8],rcx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+10]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M02_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-18],rax
-       jmp       short M02_L01
-M02_L00:
-       mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59F9520
-       call      qword ptr [7FFAB5427B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-18],rax
-M02_L01:
-       mov       rcx,[rbp-18]
+       mov       [rsp+20],rax
+       mov       rbx,rcx
+       mov       rsi,[rbx+2F0]
+       mov       rdi,[rbx+50]
+       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddLast>d__50<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
-       mov       [rbp-10],rax
-       mov       rcx,[rbp-10]
-       mov       edx,0FFFFFFFE
-       call      qword ptr [7FFAB59D6520]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddLast>d__50`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+18]
-       mov       rdx,[rbp+18]
+       mov       rbp,rax
+       mov       dword ptr [rbp+38],0FFFFFFFE
+       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
+       mov       [rbp+3C],eax
+       lea       rcx,[rbp+18]
+       mov       rdx,rsi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+28]
-       mov       rdx,[rbp+20]
+       lea       rcx,[rbp+28]
+       mov       rdx,rdi
+       call      CORINFO_HELP_ASSIGN_REF
+       mov       [rsp+20],rbp
+       mov       rbx,[rbx+90]
+       mov       rdx,[rsp+20]
+       lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 161
-; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
        xor       eax,eax
-       mov       [rbp-18],rax
-       mov       [rbp-8],rdx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+18]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M03_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-10],rax
-       jmp       short M03_L01
-M03_L00:
-       mov       rcx,[rbp+18]
-       mov       rdx,7FFAB59F96A8
-       call      qword ptr [7FFAB5427B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-10],rax
-M03_L01:
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB59D6580]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
-       mov       [rbp-18],rax
-       mov       rcx,[rbp-18]
-       lea       r8,[rbp+20]
-       mov       rdx,[rbp-10]
-       cmp       [rcx],ecx
-       call      qword ptr [7FFAB59D6538]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
-       nop
-       add       rsp,40
+       mov       [rbx+8],rax
+       add       rsp,28
+       pop       rbx
        pop       rbp
+       pop       rsi
+       pop       rdi
        ret
-; Total bytes of code 130
+; Total bytes of code 127
```
**Diff for AddLast method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddLast()
+       push      rdi
+       push      rsi
        push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       vxorps    xmm4,xmm4,xmm4
-       vmovdqu   xmmword ptr [rbp-18],xmm4
+       push      rbx
+       sub       rsp,28
        xor       eax,eax
-       mov       [rbp-8],rax
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+2F0]
-       mov       [rbp-10],rax
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB59D6508]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       mov       [rbp-18],rax
-       mov       r8,[rbp-18]
-       mov       rdx,[rbp-10]
-       mov       rcx,7FFAB5A07B60
-       call      qword ptr [7FFAB59D64A8]; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddLast[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
-       mov       [rbp-8],rax
-       mov       rcx,[rbp+10]
-       mov       r8,[rbp-8]
-       mov       rdx,7FFAB5A07C78
-       call      qword ptr [7FFAB59D64D8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       nop
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 117
-; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       push      rbp
-       mov       rbp,rsp
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+50]
-       pop       rbp
-       ret
-; Total bytes of code 18
-; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddLast[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       xor       eax,eax
-       mov       [rbp-10],rax
-       mov       [rbp-8],rcx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+10]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M02_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-18],rax
-       jmp       short M02_L01
-M02_L00:
-       mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59F9520
-       call      qword ptr [7FFAB5427B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-18],rax
-M02_L01:
-       mov       rcx,[rbp-18]
+       mov       [rsp+20],rax
+       mov       rbx,rcx
+       mov       rsi,[rbx+2F0]
+       mov       rdi,[rbx+50]
+       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddLast>d__50<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
-       mov       [rbp-10],rax
-       mov       rcx,[rbp-10]
-       mov       edx,0FFFFFFFE
-       call      qword ptr [7FFAB59D6520]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddLast>d__50`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+18]
-       mov       rdx,[rbp+18]
+       mov       rbp,rax
+       mov       dword ptr [rbp+38],0FFFFFFFE
+       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
+       mov       [rbp+3C],eax
+       lea       rcx,[rbp+18]
+       mov       rdx,rsi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+28]
-       mov       rdx,[rbp+20]
+       lea       rcx,[rbp+28]
+       mov       rdx,rdi
+       call      CORINFO_HELP_ASSIGN_REF
+       mov       [rsp+20],rbp
+       mov       rbx,[rbx+90]
+       mov       rdx,[rsp+20]
+       lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 161
-; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
        xor       eax,eax
-       mov       [rbp-18],rax
-       mov       [rbp-8],rdx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+18]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M03_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-10],rax
-       jmp       short M03_L01
-M03_L00:
-       mov       rcx,[rbp+18]
-       mov       rdx,7FFAB59F96A8
-       call      qword ptr [7FFAB5427B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-10],rax
-M03_L01:
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB59D6580]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
-       mov       [rbp-18],rax
-       mov       rcx,[rbp-18]
-       lea       r8,[rbp+20]
-       mov       rdx,[rbp-10]
-       cmp       [rcx],ecx
-       call      qword ptr [7FFAB59D6538]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
-       nop
-       add       rsp,40
+       mov       [rbx+8],rax
+       add       rsp,28
+       pop       rbx
        pop       rbp
+       pop       rsi
+       pop       rdi
        ret
-; Total bytes of code 130
+; Total bytes of code 127
```
**Diff for AddLast method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddLast()
+       push      rdi
+       push      rsi
        push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       vxorps    xmm4,xmm4,xmm4
-       vmovdqu   xmmword ptr [rbp-18],xmm4
+       push      rbx
+       sub       rsp,28
        xor       eax,eax
-       mov       [rbp-8],rax
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+2F0]
-       mov       [rbp-10],rax
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB59D6508]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       mov       [rbp-18],rax
-       mov       r8,[rbp-18]
-       mov       rdx,[rbp-10]
-       mov       rcx,7FFAB5A07B60
-       call      qword ptr [7FFAB59D64A8]; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddLast[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
-       mov       [rbp-8],rax
-       mov       rcx,[rbp+10]
-       mov       r8,[rbp-8]
-       mov       rdx,7FFAB5A07C78
-       call      qword ptr [7FFAB59D64D8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       nop
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 117
-; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       push      rbp
-       mov       rbp,rsp
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+50]
-       pop       rbp
-       ret
-; Total bytes of code 18
-; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddLast[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       xor       eax,eax
-       mov       [rbp-10],rax
-       mov       [rbp-8],rcx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+10]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M02_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-18],rax
-       jmp       short M02_L01
-M02_L00:
-       mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59F9520
-       call      qword ptr [7FFAB5427B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-18],rax
-M02_L01:
-       mov       rcx,[rbp-18]
+       mov       [rsp+20],rax
+       mov       rbx,rcx
+       mov       rsi,[rbx+2F0]
+       mov       rdi,[rbx+50]
+       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddLast>d__50<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
-       mov       [rbp-10],rax
-       mov       rcx,[rbp-10]
-       mov       edx,0FFFFFFFE
-       call      qword ptr [7FFAB59D6520]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddLast>d__50`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+18]
-       mov       rdx,[rbp+18]
+       mov       rbp,rax
+       mov       dword ptr [rbp+38],0FFFFFFFE
+       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
+       mov       [rbp+3C],eax
+       lea       rcx,[rbp+18]
+       mov       rdx,rsi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+28]
-       mov       rdx,[rbp+20]
+       lea       rcx,[rbp+28]
+       mov       rdx,rdi
+       call      CORINFO_HELP_ASSIGN_REF
+       mov       [rsp+20],rbp
+       mov       rbx,[rbx+90]
+       mov       rdx,[rsp+20]
+       lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 161
-; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
        xor       eax,eax
-       mov       [rbp-18],rax
-       mov       [rbp-8],rdx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+18]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M03_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-10],rax
-       jmp       short M03_L01
-M03_L00:
-       mov       rcx,[rbp+18]
-       mov       rdx,7FFAB59F96A8
-       call      qword ptr [7FFAB5427B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-10],rax
-M03_L01:
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB59D6580]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
-       mov       [rbp-18],rax
-       mov       rcx,[rbp-18]
-       lea       r8,[rbp+20]
-       mov       rdx,[rbp-10]
-       cmp       [rcx],ecx
-       call      qword ptr [7FFAB59D6538]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
-       nop
-       add       rsp,40
+       mov       [rbx+8],rax
+       add       rsp,28
+       pop       rbx
        pop       rbp
+       pop       rsi
+       pop       rdi
        ret
-; Total bytes of code 130
+; Total bytes of code 127
```
**Diff for AddLast method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddLast()
+       push      rdi
+       push      rsi
        push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       vxorps    xmm4,xmm4,xmm4
-       vmovdqu   xmmword ptr [rbp-18],xmm4
+       push      rbx
+       sub       rsp,28
        xor       eax,eax
-       mov       [rbp-8],rax
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+2F0]
-       mov       [rbp-10],rax
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB59D6508]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       mov       [rbp-18],rax
-       mov       r8,[rbp-18]
-       mov       rdx,[rbp-10]
-       mov       rcx,7FFAB5A07B60
-       call      qword ptr [7FFAB59D64A8]; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddLast[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
-       mov       [rbp-8],rax
-       mov       rcx,[rbp+10]
-       mov       r8,[rbp-8]
-       mov       rdx,7FFAB5A07C78
-       call      qword ptr [7FFAB59D64D8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       nop
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 117
-; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       push      rbp
-       mov       rbp,rsp
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+50]
-       pop       rbp
-       ret
-; Total bytes of code 18
-; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddLast[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       xor       eax,eax
-       mov       [rbp-10],rax
-       mov       [rbp-8],rcx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+10]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M02_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-18],rax
-       jmp       short M02_L01
-M02_L00:
-       mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59F9520
-       call      qword ptr [7FFAB5427B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-18],rax
-M02_L01:
-       mov       rcx,[rbp-18]
+       mov       [rsp+20],rax
+       mov       rbx,rcx
+       mov       rsi,[rbx+2F0]
+       mov       rdi,[rbx+50]
+       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddLast>d__50<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
-       mov       [rbp-10],rax
-       mov       rcx,[rbp-10]
-       mov       edx,0FFFFFFFE
-       call      qword ptr [7FFAB59D6520]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddLast>d__50`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+18]
-       mov       rdx,[rbp+18]
+       mov       rbp,rax
+       mov       dword ptr [rbp+38],0FFFFFFFE
+       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
+       mov       [rbp+3C],eax
+       lea       rcx,[rbp+18]
+       mov       rdx,rsi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+28]
-       mov       rdx,[rbp+20]
+       lea       rcx,[rbp+28]
+       mov       rdx,rdi
+       call      CORINFO_HELP_ASSIGN_REF
+       mov       [rsp+20],rbp
+       mov       rbx,[rbx+90]
+       mov       rdx,[rsp+20]
+       lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 161
-; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
        xor       eax,eax
-       mov       [rbp-18],rax
-       mov       [rbp-8],rdx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+18]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M03_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-10],rax
-       jmp       short M03_L01
-M03_L00:
-       mov       rcx,[rbp+18]
-       mov       rdx,7FFAB59F96A8
-       call      qword ptr [7FFAB5427B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-10],rax
-M03_L01:
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB59D6580]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
-       mov       [rbp-18],rax
-       mov       rcx,[rbp-18]
-       lea       r8,[rbp+20]
-       mov       rdx,[rbp-10]
-       cmp       [rcx],ecx
-       call      qword ptr [7FFAB59D6538]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
-       nop
-       add       rsp,40
+       mov       [rbx+8],rax
+       add       rsp,28
+       pop       rbx
        pop       rbp
+       pop       rsi
+       pop       rdi
        ret
-; Total bytes of code 130
+; Total bytes of code 127
```
**Diff for AddLast method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddLast()
+       push      rdi
+       push      rsi
        push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       vxorps    xmm4,xmm4,xmm4
-       vmovdqu   xmmword ptr [rbp-18],xmm4
+       push      rbx
+       sub       rsp,28
        xor       eax,eax
-       mov       [rbp-8],rax
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+2F0]
-       mov       [rbp-10],rax
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB59D6508]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       mov       [rbp-18],rax
-       mov       r8,[rbp-18]
-       mov       rdx,[rbp-10]
-       mov       rcx,7FFAB5A07B60
-       call      qword ptr [7FFAB59D64A8]; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddLast[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
-       mov       [rbp-8],rax
-       mov       rcx,[rbp+10]
-       mov       r8,[rbp-8]
-       mov       rdx,7FFAB5A07C78
-       call      qword ptr [7FFAB59D64D8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       nop
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 117
-; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       push      rbp
-       mov       rbp,rsp
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+50]
-       pop       rbp
-       ret
-; Total bytes of code 18
-; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddLast[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       xor       eax,eax
-       mov       [rbp-10],rax
-       mov       [rbp-8],rcx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+10]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M02_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-18],rax
-       jmp       short M02_L01
-M02_L00:
-       mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59F9520
-       call      qword ptr [7FFAB5427B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-18],rax
-M02_L01:
-       mov       rcx,[rbp-18]
+       mov       [rsp+20],rax
+       mov       rbx,rcx
+       mov       rsi,[rbx+2F0]
+       mov       rdi,[rbx+50]
+       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddLast>d__50<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
-       mov       [rbp-10],rax
-       mov       rcx,[rbp-10]
-       mov       edx,0FFFFFFFE
-       call      qword ptr [7FFAB59D6520]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddLast>d__50`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+18]
-       mov       rdx,[rbp+18]
+       mov       rbp,rax
+       mov       dword ptr [rbp+38],0FFFFFFFE
+       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
+       mov       [rbp+3C],eax
+       lea       rcx,[rbp+18]
+       mov       rdx,rsi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+28]
-       mov       rdx,[rbp+20]
+       lea       rcx,[rbp+28]
+       mov       rdx,rdi
+       call      CORINFO_HELP_ASSIGN_REF
+       mov       [rsp+20],rbp
+       mov       rbx,[rbx+90]
+       mov       rdx,[rsp+20]
+       lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 161
-; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
        xor       eax,eax
-       mov       [rbp-18],rax
-       mov       [rbp-8],rdx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+18]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M03_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-10],rax
-       jmp       short M03_L01
-M03_L00:
-       mov       rcx,[rbp+18]
-       mov       rdx,7FFAB59F96A8
-       call      qword ptr [7FFAB5427B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-10],rax
-M03_L01:
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB59D6580]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
-       mov       [rbp-18],rax
-       mov       rcx,[rbp-18]
-       lea       r8,[rbp+20]
-       mov       rdx,[rbp-10]
-       cmp       [rcx],ecx
-       call      qword ptr [7FFAB59D6538]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
-       nop
-       add       rsp,40
+       mov       [rbx+8],rax
+       add       rsp,28
+       pop       rbx
        pop       rbp
+       pop       rsi
+       pop       rdi
        ret
-; Total bytes of code 130
+; Total bytes of code 127
```
**Diff for AddLast method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddLast()
+       push      rdi
+       push      rsi
        push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       vxorps    xmm4,xmm4,xmm4
-       vmovdqu   xmmword ptr [rbp-18],xmm4
+       push      rbx
+       sub       rsp,28
        xor       eax,eax
-       mov       [rbp-8],rax
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+2F0]
-       mov       [rbp-10],rax
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB59D6508]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       mov       [rbp-18],rax
-       mov       r8,[rbp-18]
-       mov       rdx,[rbp-10]
-       mov       rcx,7FFAB5A07B60
-       call      qword ptr [7FFAB59D64A8]; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddLast[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
-       mov       [rbp-8],rax
-       mov       rcx,[rbp+10]
-       mov       r8,[rbp-8]
-       mov       rdx,7FFAB5A07C78
-       call      qword ptr [7FFAB59D64D8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       nop
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 117
-; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       push      rbp
-       mov       rbp,rsp
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+50]
-       pop       rbp
-       ret
-; Total bytes of code 18
-; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddLast[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       xor       eax,eax
-       mov       [rbp-10],rax
-       mov       [rbp-8],rcx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+10]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M02_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-18],rax
-       jmp       short M02_L01
-M02_L00:
-       mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59F9520
-       call      qword ptr [7FFAB5427B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-18],rax
-M02_L01:
-       mov       rcx,[rbp-18]
+       mov       [rsp+20],rax
+       mov       rbx,rcx
+       mov       rsi,[rbx+2F0]
+       mov       rdi,[rbx+50]
+       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddLast>d__50<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
-       mov       [rbp-10],rax
-       mov       rcx,[rbp-10]
-       mov       edx,0FFFFFFFE
-       call      qword ptr [7FFAB59D6520]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddLast>d__50`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+18]
-       mov       rdx,[rbp+18]
+       mov       rbp,rax
+       mov       dword ptr [rbp+38],0FFFFFFFE
+       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
+       mov       [rbp+3C],eax
+       lea       rcx,[rbp+18]
+       mov       rdx,rsi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+28]
-       mov       rdx,[rbp+20]
+       lea       rcx,[rbp+28]
+       mov       rdx,rdi
+       call      CORINFO_HELP_ASSIGN_REF
+       mov       [rsp+20],rbp
+       mov       rbx,[rbx+90]
+       mov       rdx,[rsp+20]
+       lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 161
-; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
        xor       eax,eax
-       mov       [rbp-18],rax
-       mov       [rbp-8],rdx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+18]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M03_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-10],rax
-       jmp       short M03_L01
-M03_L00:
-       mov       rcx,[rbp+18]
-       mov       rdx,7FFAB59F96A8
-       call      qword ptr [7FFAB5427B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-10],rax
-M03_L01:
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB59D6580]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
-       mov       [rbp-18],rax
-       mov       rcx,[rbp-18]
-       lea       r8,[rbp+20]
-       mov       rdx,[rbp-10]
-       cmp       [rcx],ecx
-       call      qword ptr [7FFAB59D6538]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
-       nop
-       add       rsp,40
+       mov       [rbx+8],rax
+       add       rsp,28
+       pop       rbx
        pop       rbp
+       pop       rsi
+       pop       rdi
        ret
-; Total bytes of code 130
+; Total bytes of code 127
```
**Diff for AddLast method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.AddLast()
+       push      rdi
+       push      rsi
        push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       vxorps    xmm4,xmm4,xmm4
-       vmovdqu   xmmword ptr [rbp-18],xmm4
+       push      rbx
+       sub       rsp,28
        xor       eax,eax
-       mov       [rbp-8],rax
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+2F0]
-       mov       [rbp-10],rax
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB59D6508]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       mov       [rbp-18],rax
-       mov       r8,[rbp-18]
-       mov       rdx,[rbp-10]
-       mov       rcx,7FFAB5A07B60
-       call      qword ptr [7FFAB59D64A8]; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddLast[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
-       mov       [rbp-8],rax
-       mov       rcx,[rbp+10]
-       mov       r8,[rbp-8]
-       mov       rdx,7FFAB5A07C78
-       call      qword ptr [7FFAB59D64D8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       nop
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 117
-; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       push      rbp
-       mov       rbp,rsp
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+50]
-       pop       rbp
-       ret
-; Total bytes of code 18
-; DotNetTips.Spargine.Extensions.EnumerableExtensions.AddLast[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       xor       eax,eax
-       mov       [rbp-10],rax
-       mov       [rbp-8],rcx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+10]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M02_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-18],rax
-       jmp       short M02_L01
-M02_L00:
-       mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59F9520
-       call      qword ptr [7FFAB5427B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-18],rax
-M02_L01:
-       mov       rcx,[rbp-18]
+       mov       [rsp+20],rax
+       mov       rbx,rcx
+       mov       rsi,[rbx+2F0]
+       mov       rdi,[rbx+50]
+       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddLast>d__50<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
-       mov       [rbp-10],rax
-       mov       rcx,[rbp-10]
-       mov       edx,0FFFFFFFE
-       call      qword ptr [7FFAB59D6520]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<AddLast>d__50`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+18]
-       mov       rdx,[rbp+18]
+       mov       rbp,rax
+       mov       dword ptr [rbp+38],0FFFFFFFE
+       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
+       mov       [rbp+3C],eax
+       lea       rcx,[rbp+18]
+       mov       rdx,rsi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+28]
-       mov       rdx,[rbp+20]
+       lea       rcx,[rbp+28]
+       mov       rdx,rdi
+       call      CORINFO_HELP_ASSIGN_REF
+       mov       [rsp+20],rbp
+       mov       rbx,[rbx+90]
+       mov       rdx,[rsp+20]
+       lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 161
-; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
        xor       eax,eax
-       mov       [rbp-18],rax
-       mov       [rbp-8],rdx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+18]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M03_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-10],rax
-       jmp       short M03_L01
-M03_L00:
-       mov       rcx,[rbp+18]
-       mov       rdx,7FFAB59F96A8
-       call      qword ptr [7FFAB5427B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-10],rax
-M03_L01:
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB59D6580]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
-       mov       [rbp-18],rax
-       mov       rcx,[rbp-18]
-       lea       r8,[rbp+20]
-       mov       rdx,[rbp-10]
-       cmp       [rcx],ecx
-       call      qword ptr [7FFAB59D6538]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
-       nop
-       add       rsp,40
+       mov       [rbx+8],rax
+       add       rsp,28
+       pop       rbx
        pop       rbp
+       pop       rsi
+       pop       rdi
        ret
-; Total bytes of code 130
+; Total bytes of code 127
```
**Diff for AddLast method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddLast method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddLast method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddLast method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddLast method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddLast method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddLast method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddLast method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddLast method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddLast method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddLast method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddLast method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddLast method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddLast method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddLast method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddLast method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddLast method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddLast method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddLast method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddLast method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for AddLast method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for Upsert method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.Upsert()
+       push      rdi
+       push      rsi
        push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       vxorps    xmm4,xmm4,xmm4
-       vmovdqu   xmmword ptr [rbp-18],xmm4
+       push      rbx
+       sub       rsp,28
        xor       eax,eax
-       mov       [rbp-8],rax
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+2F0]
-       mov       [rbp-10],rax
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB58EF018]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       mov       [rbp-18],rax
-       mov       r8,[rbp-18]
-       mov       rdx,[rbp-10]
-       mov       rcx,7FFAB59D74C0
-       xor       r9d,r9d
-       call      qword ptr [7FFAB58EEFB8]; DotNetTips.Spargine.Extensions.EnumerableExtensions.Upsert[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, System.Collections.Generic.IEqualityComparer`1<System.__Canon>)
-       mov       [rbp-8],rax
-       mov       rcx,[rbp+10]
-       mov       r8,[rbp-8]
-       mov       rdx,7FFAB59D75D8
-       call      qword ptr [7FFAB58EEFE8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       nop
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 120
-; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       push      rbp
-       mov       rbp,rsp
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+50]
-       pop       rbp
-       ret
-; Total bytes of code 18
-; DotNetTips.Spargine.Extensions.EnumerableExtensions.Upsert[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, System.Collections.Generic.IEqualityComparer`1<System.__Canon>)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       xor       eax,eax
-       mov       [rbp-10],rax
-       mov       [rbp-8],rcx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       [rbp+28],r9
-       mov       rax,[rbp+10]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M02_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-18],rax
-       jmp       short M02_L01
-M02_L00:
-       mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59C9300
-       call      qword ptr [7FFAB5437B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-18],rax
-M02_L01:
-       mov       rcx,[rbp-18]
+       mov       [rsp+20],rax
+       mov       rbx,rcx
+       mov       rsi,[rbx+2F0]
+       mov       rdi,[rbx+50]
+       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<Upsert>d__51<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
-       mov       [rbp-10],rax
-       mov       rcx,[rbp-10]
-       mov       edx,0FFFFFFFE
-       call      qword ptr [7FFAB58EF030]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<Upsert>d__51`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+18]
-       mov       rdx,[rbp+18]
+       mov       rbp,rax
+       mov       dword ptr [rbp+50],0FFFFFFFE
+       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
+       mov       [rbp+54],eax
+       lea       rcx,[rbp+18]
+       mov       rdx,rsi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+28]
-       mov       rdx,[rbp+20]
+       lea       rcx,[rbp+28]
+       mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+38]
-       mov       rdx,[rbp+28]
+       xor       ecx,ecx
+       mov       [rbp+38],rcx
+       mov       [rsp+20],rbp
+       mov       rbx,[rbx+90]
+       mov       rdx,[rsp+20]
+       lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 182
-; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
        xor       eax,eax
-       mov       [rbp-18],rax
-       mov       [rbp-8],rdx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+18]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M03_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-10],rax
-       jmp       short M03_L01
-M03_L00:
-       mov       rcx,[rbp+18]
-       mov       rdx,7FFAB59C9490
-       call      qword ptr [7FFAB5437B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-10],rax
-M03_L01:
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB58EF090]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
-       mov       [rbp-18],rax
-       mov       rcx,[rbp-18]
-       lea       r8,[rbp+20]
-       mov       rdx,[rbp-10]
-       cmp       [rcx],ecx
-       call      qword ptr [7FFAB58EF048]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
-       nop
-       add       rsp,40
+       mov       [rbx+8],rax
+       add       rsp,28
+       pop       rbx
        pop       rbp
+       pop       rsi
+       pop       rdi
        ret
-; Total bytes of code 130
+; Total bytes of code 133
```
**Diff for Upsert method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.Upsert()
+       push      rdi
+       push      rsi
        push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       vxorps    xmm4,xmm4,xmm4
-       vmovdqu   xmmword ptr [rbp-18],xmm4
+       push      rbx
+       sub       rsp,28
        xor       eax,eax
-       mov       [rbp-8],rax
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+2F0]
-       mov       [rbp-10],rax
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB58EF018]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       mov       [rbp-18],rax
-       mov       r8,[rbp-18]
-       mov       rdx,[rbp-10]
-       mov       rcx,7FFAB59D74C0
-       xor       r9d,r9d
-       call      qword ptr [7FFAB58EEFB8]; DotNetTips.Spargine.Extensions.EnumerableExtensions.Upsert[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, System.Collections.Generic.IEqualityComparer`1<System.__Canon>)
-       mov       [rbp-8],rax
-       mov       rcx,[rbp+10]
-       mov       r8,[rbp-8]
-       mov       rdx,7FFAB59D75D8
-       call      qword ptr [7FFAB58EEFE8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       nop
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 120
-; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       push      rbp
-       mov       rbp,rsp
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+50]
-       pop       rbp
-       ret
-; Total bytes of code 18
-; DotNetTips.Spargine.Extensions.EnumerableExtensions.Upsert[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, System.Collections.Generic.IEqualityComparer`1<System.__Canon>)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       xor       eax,eax
-       mov       [rbp-10],rax
-       mov       [rbp-8],rcx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       [rbp+28],r9
-       mov       rax,[rbp+10]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M02_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-18],rax
-       jmp       short M02_L01
-M02_L00:
-       mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59C9300
-       call      qword ptr [7FFAB5437B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-18],rax
-M02_L01:
-       mov       rcx,[rbp-18]
+       mov       [rsp+20],rax
+       mov       rbx,rcx
+       mov       rsi,[rbx+2F0]
+       mov       rdi,[rbx+50]
+       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<Upsert>d__51<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
-       mov       [rbp-10],rax
-       mov       rcx,[rbp-10]
-       mov       edx,0FFFFFFFE
-       call      qword ptr [7FFAB58EF030]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<Upsert>d__51`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+18]
-       mov       rdx,[rbp+18]
+       mov       rbp,rax
+       mov       dword ptr [rbp+50],0FFFFFFFE
+       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
+       mov       [rbp+54],eax
+       lea       rcx,[rbp+18]
+       mov       rdx,rsi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+28]
-       mov       rdx,[rbp+20]
+       lea       rcx,[rbp+28]
+       mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+38]
-       mov       rdx,[rbp+28]
+       xor       ecx,ecx
+       mov       [rbp+38],rcx
+       mov       [rsp+20],rbp
+       mov       rbx,[rbx+90]
+       mov       rdx,[rsp+20]
+       lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 182
-; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
        xor       eax,eax
-       mov       [rbp-18],rax
-       mov       [rbp-8],rdx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+18]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M03_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-10],rax
-       jmp       short M03_L01
-M03_L00:
-       mov       rcx,[rbp+18]
-       mov       rdx,7FFAB59C9490
-       call      qword ptr [7FFAB5437B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-10],rax
-M03_L01:
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB58EF090]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
-       mov       [rbp-18],rax
-       mov       rcx,[rbp-18]
-       lea       r8,[rbp+20]
-       mov       rdx,[rbp-10]
-       cmp       [rcx],ecx
-       call      qword ptr [7FFAB58EF048]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
-       nop
-       add       rsp,40
+       mov       [rbx+8],rax
+       add       rsp,28
+       pop       rbx
        pop       rbp
+       pop       rsi
+       pop       rdi
        ret
-; Total bytes of code 130
+; Total bytes of code 133
```
**Diff for Upsert method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.Upsert()
+       push      rdi
+       push      rsi
        push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       vxorps    xmm4,xmm4,xmm4
-       vmovdqu   xmmword ptr [rbp-18],xmm4
+       push      rbx
+       sub       rsp,28
        xor       eax,eax
-       mov       [rbp-8],rax
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+2F0]
-       mov       [rbp-10],rax
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB58EF018]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       mov       [rbp-18],rax
-       mov       r8,[rbp-18]
-       mov       rdx,[rbp-10]
-       mov       rcx,7FFAB59D74C0
-       xor       r9d,r9d
-       call      qword ptr [7FFAB58EEFB8]; DotNetTips.Spargine.Extensions.EnumerableExtensions.Upsert[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, System.Collections.Generic.IEqualityComparer`1<System.__Canon>)
-       mov       [rbp-8],rax
-       mov       rcx,[rbp+10]
-       mov       r8,[rbp-8]
-       mov       rdx,7FFAB59D75D8
-       call      qword ptr [7FFAB58EEFE8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       nop
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 120
-; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       push      rbp
-       mov       rbp,rsp
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+50]
-       pop       rbp
-       ret
-; Total bytes of code 18
-; DotNetTips.Spargine.Extensions.EnumerableExtensions.Upsert[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, System.Collections.Generic.IEqualityComparer`1<System.__Canon>)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       xor       eax,eax
-       mov       [rbp-10],rax
-       mov       [rbp-8],rcx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       [rbp+28],r9
-       mov       rax,[rbp+10]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M02_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-18],rax
-       jmp       short M02_L01
-M02_L00:
-       mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59C9300
-       call      qword ptr [7FFAB5437B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-18],rax
-M02_L01:
-       mov       rcx,[rbp-18]
+       mov       [rsp+20],rax
+       mov       rbx,rcx
+       mov       rsi,[rbx+2F0]
+       mov       rdi,[rbx+50]
+       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<Upsert>d__51<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
-       mov       [rbp-10],rax
-       mov       rcx,[rbp-10]
-       mov       edx,0FFFFFFFE
-       call      qword ptr [7FFAB58EF030]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<Upsert>d__51`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+18]
-       mov       rdx,[rbp+18]
+       mov       rbp,rax
+       mov       dword ptr [rbp+50],0FFFFFFFE
+       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
+       mov       [rbp+54],eax
+       lea       rcx,[rbp+18]
+       mov       rdx,rsi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+28]
-       mov       rdx,[rbp+20]
+       lea       rcx,[rbp+28]
+       mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+38]
-       mov       rdx,[rbp+28]
+       xor       ecx,ecx
+       mov       [rbp+38],rcx
+       mov       [rsp+20],rbp
+       mov       rbx,[rbx+90]
+       mov       rdx,[rsp+20]
+       lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 182
-; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
        xor       eax,eax
-       mov       [rbp-18],rax
-       mov       [rbp-8],rdx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+18]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M03_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-10],rax
-       jmp       short M03_L01
-M03_L00:
-       mov       rcx,[rbp+18]
-       mov       rdx,7FFAB59C9490
-       call      qword ptr [7FFAB5437B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-10],rax
-M03_L01:
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB58EF090]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
-       mov       [rbp-18],rax
-       mov       rcx,[rbp-18]
-       lea       r8,[rbp+20]
-       mov       rdx,[rbp-10]
-       cmp       [rcx],ecx
-       call      qword ptr [7FFAB58EF048]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
-       nop
-       add       rsp,40
+       mov       [rbx+8],rax
+       add       rsp,28
+       pop       rbx
        pop       rbp
+       pop       rsi
+       pop       rdi
        ret
-; Total bytes of code 130
+; Total bytes of code 133
```
**Diff for Upsert method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.Upsert()
+       push      rdi
+       push      rsi
        push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       vxorps    xmm4,xmm4,xmm4
-       vmovdqu   xmmword ptr [rbp-18],xmm4
+       push      rbx
+       sub       rsp,28
        xor       eax,eax
-       mov       [rbp-8],rax
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+2F0]
-       mov       [rbp-10],rax
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB58EF018]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       mov       [rbp-18],rax
-       mov       r8,[rbp-18]
-       mov       rdx,[rbp-10]
-       mov       rcx,7FFAB59D74C0
-       xor       r9d,r9d
-       call      qword ptr [7FFAB58EEFB8]; DotNetTips.Spargine.Extensions.EnumerableExtensions.Upsert[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, System.Collections.Generic.IEqualityComparer`1<System.__Canon>)
-       mov       [rbp-8],rax
-       mov       rcx,[rbp+10]
-       mov       r8,[rbp-8]
-       mov       rdx,7FFAB59D75D8
-       call      qword ptr [7FFAB58EEFE8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       nop
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 120
-; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       push      rbp
-       mov       rbp,rsp
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+50]
-       pop       rbp
-       ret
-; Total bytes of code 18
-; DotNetTips.Spargine.Extensions.EnumerableExtensions.Upsert[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, System.Collections.Generic.IEqualityComparer`1<System.__Canon>)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       xor       eax,eax
-       mov       [rbp-10],rax
-       mov       [rbp-8],rcx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       [rbp+28],r9
-       mov       rax,[rbp+10]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M02_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-18],rax
-       jmp       short M02_L01
-M02_L00:
-       mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59C9300
-       call      qword ptr [7FFAB5437B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-18],rax
-M02_L01:
-       mov       rcx,[rbp-18]
+       mov       [rsp+20],rax
+       mov       rbx,rcx
+       mov       rsi,[rbx+2F0]
+       mov       rdi,[rbx+50]
+       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<Upsert>d__51<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
-       mov       [rbp-10],rax
-       mov       rcx,[rbp-10]
-       mov       edx,0FFFFFFFE
-       call      qword ptr [7FFAB58EF030]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<Upsert>d__51`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+18]
-       mov       rdx,[rbp+18]
+       mov       rbp,rax
+       mov       dword ptr [rbp+50],0FFFFFFFE
+       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
+       mov       [rbp+54],eax
+       lea       rcx,[rbp+18]
+       mov       rdx,rsi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+28]
-       mov       rdx,[rbp+20]
+       lea       rcx,[rbp+28]
+       mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+38]
-       mov       rdx,[rbp+28]
+       xor       ecx,ecx
+       mov       [rbp+38],rcx
+       mov       [rsp+20],rbp
+       mov       rbx,[rbx+90]
+       mov       rdx,[rsp+20]
+       lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 182
-; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
        xor       eax,eax
-       mov       [rbp-18],rax
-       mov       [rbp-8],rdx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+18]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M03_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-10],rax
-       jmp       short M03_L01
-M03_L00:
-       mov       rcx,[rbp+18]
-       mov       rdx,7FFAB59C9490
-       call      qword ptr [7FFAB5437B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-10],rax
-M03_L01:
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB58EF090]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
-       mov       [rbp-18],rax
-       mov       rcx,[rbp-18]
-       lea       r8,[rbp+20]
-       mov       rdx,[rbp-10]
-       cmp       [rcx],ecx
-       call      qword ptr [7FFAB58EF048]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
-       nop
-       add       rsp,40
+       mov       [rbx+8],rax
+       add       rsp,28
+       pop       rbx
        pop       rbp
+       pop       rsi
+       pop       rdi
        ret
-; Total bytes of code 130
+; Total bytes of code 133
```
**Diff for Upsert method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.Upsert()
+       push      rdi
+       push      rsi
        push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       vxorps    xmm4,xmm4,xmm4
-       vmovdqu   xmmword ptr [rbp-18],xmm4
+       push      rbx
+       sub       rsp,28
        xor       eax,eax
-       mov       [rbp-8],rax
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+2F0]
-       mov       [rbp-10],rax
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB58EF018]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       mov       [rbp-18],rax
-       mov       r8,[rbp-18]
-       mov       rdx,[rbp-10]
-       mov       rcx,7FFAB59D74C0
-       xor       r9d,r9d
-       call      qword ptr [7FFAB58EEFB8]; DotNetTips.Spargine.Extensions.EnumerableExtensions.Upsert[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, System.Collections.Generic.IEqualityComparer`1<System.__Canon>)
-       mov       [rbp-8],rax
-       mov       rcx,[rbp+10]
-       mov       r8,[rbp-8]
-       mov       rdx,7FFAB59D75D8
-       call      qword ptr [7FFAB58EEFE8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       nop
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 120
-; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       push      rbp
-       mov       rbp,rsp
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+50]
-       pop       rbp
-       ret
-; Total bytes of code 18
-; DotNetTips.Spargine.Extensions.EnumerableExtensions.Upsert[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, System.Collections.Generic.IEqualityComparer`1<System.__Canon>)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       xor       eax,eax
-       mov       [rbp-10],rax
-       mov       [rbp-8],rcx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       [rbp+28],r9
-       mov       rax,[rbp+10]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M02_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-18],rax
-       jmp       short M02_L01
-M02_L00:
-       mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59C9300
-       call      qword ptr [7FFAB5437B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-18],rax
-M02_L01:
-       mov       rcx,[rbp-18]
+       mov       [rsp+20],rax
+       mov       rbx,rcx
+       mov       rsi,[rbx+2F0]
+       mov       rdi,[rbx+50]
+       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<Upsert>d__51<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
-       mov       [rbp-10],rax
-       mov       rcx,[rbp-10]
-       mov       edx,0FFFFFFFE
-       call      qword ptr [7FFAB58EF030]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<Upsert>d__51`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+18]
-       mov       rdx,[rbp+18]
+       mov       rbp,rax
+       mov       dword ptr [rbp+50],0FFFFFFFE
+       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
+       mov       [rbp+54],eax
+       lea       rcx,[rbp+18]
+       mov       rdx,rsi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+28]
-       mov       rdx,[rbp+20]
+       lea       rcx,[rbp+28]
+       mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+38]
-       mov       rdx,[rbp+28]
+       xor       ecx,ecx
+       mov       [rbp+38],rcx
+       mov       [rsp+20],rbp
+       mov       rbx,[rbx+90]
+       mov       rdx,[rsp+20]
+       lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 182
-; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
        xor       eax,eax
-       mov       [rbp-18],rax
-       mov       [rbp-8],rdx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+18]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M03_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-10],rax
-       jmp       short M03_L01
-M03_L00:
-       mov       rcx,[rbp+18]
-       mov       rdx,7FFAB59C9490
-       call      qword ptr [7FFAB5437B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-10],rax
-M03_L01:
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB58EF090]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
-       mov       [rbp-18],rax
-       mov       rcx,[rbp-18]
-       lea       r8,[rbp+20]
-       mov       rdx,[rbp-10]
-       cmp       [rcx],ecx
-       call      qword ptr [7FFAB58EF048]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
-       nop
-       add       rsp,40
+       mov       [rbx+8],rax
+       add       rsp,28
+       pop       rbx
        pop       rbp
+       pop       rsi
+       pop       rdi
        ret
-; Total bytes of code 130
+; Total bytes of code 133
```
**Diff for Upsert method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.Upsert()
+       push      rdi
+       push      rsi
        push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       vxorps    xmm4,xmm4,xmm4
-       vmovdqu   xmmword ptr [rbp-18],xmm4
+       push      rbx
+       sub       rsp,28
        xor       eax,eax
-       mov       [rbp-8],rax
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+2F0]
-       mov       [rbp-10],rax
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB58EF018]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       mov       [rbp-18],rax
-       mov       r8,[rbp-18]
-       mov       rdx,[rbp-10]
-       mov       rcx,7FFAB59D74C0
-       xor       r9d,r9d
-       call      qword ptr [7FFAB58EEFB8]; DotNetTips.Spargine.Extensions.EnumerableExtensions.Upsert[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, System.Collections.Generic.IEqualityComparer`1<System.__Canon>)
-       mov       [rbp-8],rax
-       mov       rcx,[rbp+10]
-       mov       r8,[rbp-8]
-       mov       rdx,7FFAB59D75D8
-       call      qword ptr [7FFAB58EEFE8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       nop
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 120
-; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       push      rbp
-       mov       rbp,rsp
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+50]
-       pop       rbp
-       ret
-; Total bytes of code 18
-; DotNetTips.Spargine.Extensions.EnumerableExtensions.Upsert[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, System.Collections.Generic.IEqualityComparer`1<System.__Canon>)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       xor       eax,eax
-       mov       [rbp-10],rax
-       mov       [rbp-8],rcx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       [rbp+28],r9
-       mov       rax,[rbp+10]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M02_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-18],rax
-       jmp       short M02_L01
-M02_L00:
-       mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59C9300
-       call      qword ptr [7FFAB5437B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-18],rax
-M02_L01:
-       mov       rcx,[rbp-18]
+       mov       [rsp+20],rax
+       mov       rbx,rcx
+       mov       rsi,[rbx+2F0]
+       mov       rdi,[rbx+50]
+       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<Upsert>d__51<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
-       mov       [rbp-10],rax
-       mov       rcx,[rbp-10]
-       mov       edx,0FFFFFFFE
-       call      qword ptr [7FFAB58EF030]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<Upsert>d__51`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+18]
-       mov       rdx,[rbp+18]
+       mov       rbp,rax
+       mov       dword ptr [rbp+50],0FFFFFFFE
+       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
+       mov       [rbp+54],eax
+       lea       rcx,[rbp+18]
+       mov       rdx,rsi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+28]
-       mov       rdx,[rbp+20]
+       lea       rcx,[rbp+28]
+       mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+38]
-       mov       rdx,[rbp+28]
+       xor       ecx,ecx
+       mov       [rbp+38],rcx
+       mov       [rsp+20],rbp
+       mov       rbx,[rbx+90]
+       mov       rdx,[rsp+20]
+       lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 182
-; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
        xor       eax,eax
-       mov       [rbp-18],rax
-       mov       [rbp-8],rdx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+18]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M03_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-10],rax
-       jmp       short M03_L01
-M03_L00:
-       mov       rcx,[rbp+18]
-       mov       rdx,7FFAB59C9490
-       call      qword ptr [7FFAB5437B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-10],rax
-M03_L01:
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB58EF090]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
-       mov       [rbp-18],rax
-       mov       rcx,[rbp-18]
-       lea       r8,[rbp+20]
-       mov       rdx,[rbp-10]
-       cmp       [rcx],ecx
-       call      qword ptr [7FFAB58EF048]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
-       nop
-       add       rsp,40
+       mov       [rbx+8],rax
+       add       rsp,28
+       pop       rbx
        pop       rbp
+       pop       rsi
+       pop       rdi
        ret
-; Total bytes of code 130
+; Total bytes of code 133
```
**Diff for Upsert method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.EnumerableExtensionsMutatingCollectionBenchmark.Upsert()
+       push      rdi
+       push      rsi
        push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       vxorps    xmm4,xmm4,xmm4
-       vmovdqu   xmmword ptr [rbp-18],xmm4
+       push      rbx
+       sub       rsp,28
        xor       eax,eax
-       mov       [rbp-8],rax
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+2F0]
-       mov       [rbp-10],rax
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB58EF018]; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       mov       [rbp-18],rax
-       mov       r8,[rbp-18]
-       mov       rdx,[rbp-10]
-       mov       rcx,7FFAB59D74C0
-       xor       r9d,r9d
-       call      qword ptr [7FFAB58EEFB8]; DotNetTips.Spargine.Extensions.EnumerableExtensions.Upsert[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, System.Collections.Generic.IEqualityComparer`1<System.__Canon>)
-       mov       [rbp-8],rax
-       mov       rcx,[rbp+10]
-       mov       r8,[rbp-8]
-       mov       rdx,7FFAB59D75D8
-       call      qword ptr [7FFAB58EEFE8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       nop
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 120
-; DotNetTips.Spargine.Benchmarking.Benchmark.get_PersonRef01()
-       push      rbp
-       mov       rbp,rsp
-       mov       [rbp+10],rcx
-       mov       rax,[rbp+10]
-       mov       rax,[rax+50]
-       pop       rbp
-       ret
-; Total bytes of code 18
-; DotNetTips.Spargine.Extensions.EnumerableExtensions.Upsert[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.__Canon, System.Collections.Generic.IEqualityComparer`1<System.__Canon>)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
-       xor       eax,eax
-       mov       [rbp-10],rax
-       mov       [rbp-8],rcx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       [rbp+28],r9
-       mov       rax,[rbp+10]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M02_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-18],rax
-       jmp       short M02_L01
-M02_L00:
-       mov       rcx,[rbp+10]
-       mov       rdx,7FFAB59C9300
-       call      qword ptr [7FFAB5437B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-18],rax
-M02_L01:
-       mov       rcx,[rbp-18]
+       mov       [rsp+20],rax
+       mov       rbx,rcx
+       mov       rsi,[rbx+2F0]
+       mov       rdi,[rbx+50]
+       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.EnumerableExtensions+<Upsert>d__51<DotNetTips.Spargine.Tester.Models.RefTypes.Person>
        call      CORINFO_HELP_NEWSFAST
-       mov       [rbp-10],rax
-       mov       rcx,[rbp-10]
-       mov       edx,0FFFFFFFE
-       call      qword ptr [7FFAB58EF030]; DotNetTips.Spargine.Extensions.EnumerableExtensions+<Upsert>d__51`1[[System.__Canon, System.Private.CoreLib]]..ctor(Int32)
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+18]
-       mov       rdx,[rbp+18]
+       mov       rbp,rax
+       mov       dword ptr [rbp+50],0FFFFFFFE
+       call      CORINFO_HELP_GETCURRENTMANAGEDTHREADID
+       mov       [rbp+54],eax
+       lea       rcx,[rbp+18]
+       mov       rdx,rsi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+28]
-       mov       rdx,[rbp+20]
+       lea       rcx,[rbp+28]
+       mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       lea       rcx,[rax+38]
-       mov       rdx,[rbp+28]
+       xor       ecx,ecx
+       mov       [rbp+38],rcx
+       mov       [rsp+20],rbp
+       mov       rbx,[rbx+90]
+       mov       rdx,[rsp+20]
+       lea       rcx,[rbx+8]
        call      CORINFO_HELP_ASSIGN_REF
-       mov       rax,[rbp-10]
-       add       rsp,40
-       pop       rbp
-       ret
-; Total bytes of code 182
-; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
-       push      rbp
-       sub       rsp,40
-       lea       rbp,[rsp+40]
        xor       eax,eax
-       mov       [rbp-18],rax
-       mov       [rbp-8],rdx
-       mov       [rbp+10],rcx
-       mov       [rbp+18],rdx
-       mov       [rbp+20],r8
-       mov       rax,[rbp+18]
-       mov       rax,[rax+18]
-       mov       rax,[rax+10]
-       mov       [rbp-20],rax
-       cmp       qword ptr [rbp-20],0
-       je        short M03_L00
-       mov       rax,[rbp-20]
-       mov       [rbp-10],rax
-       jmp       short M03_L01
-M03_L00:
-       mov       rcx,[rbp+18]
-       mov       rdx,7FFAB59C9490
-       call      qword ptr [7FFAB5437B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
-       mov       [rbp-10],rax
-M03_L01:
-       mov       rcx,[rbp+10]
-       call      qword ptr [7FFAB58EF090]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
-       mov       [rbp-18],rax
-       mov       rcx,[rbp-18]
-       lea       r8,[rbp+20]
-       mov       rdx,[rbp-10]
-       cmp       [rcx],ecx
-       call      qword ptr [7FFAB58EF048]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
-       nop
-       add       rsp,40
+       mov       [rbx+8],rax
+       add       rsp,28
+       pop       rbx
        pop       rbp
+       pop       rsi
+       pop       rdi
        ret
-; Total bytes of code 130
+; Total bytes of code 133
```
**Diff for Upsert method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for Upsert method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for Upsert method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for Upsert method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for Upsert method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for Upsert method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for Upsert method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for Upsert method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for Upsert method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for Upsert method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for Upsert method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for Upsert method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for Upsert method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for Upsert method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for Upsert method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for Upsert method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for Upsert method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for Upsert method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for Upsert method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for Upsert method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
**Diff for Upsert method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))
```diff

```
