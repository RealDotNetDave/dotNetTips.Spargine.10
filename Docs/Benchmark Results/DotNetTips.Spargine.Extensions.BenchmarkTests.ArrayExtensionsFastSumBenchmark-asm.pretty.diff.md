## DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark-20261215-204919
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
mov       rax,[rcx+90]
        mov       [rax+18],r10
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M00_L05:
-       call      qword ptr [7FFB964DECE8]
+       call      qword ptr [7FFB964BF150]
        mov       ecx,3
-       mov       rdx,7FFB96320D98
-       call      qword ptr [7FFB96147798]
+       mov       rdx,7FFB96300D98
+       call      qword ptr [7FFB96127798]
        mov       rbx,rax
        mov       ecx,1AD3
-       mov       rdx,7FFB96204F28
-       call      qword ptr [7FFB96147798]
+       mov       rdx,7FFB961E4F28
+       call      qword ptr [7FFB96127798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F27840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F07840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
-       mov       rdx,7FFB96320D98
-       call      qword ptr [7FFB96147798]
+       mov       rdx,7FFB96300D98
+       call      qword ptr [7FFB96127798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F27840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F07840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
-       call      qword ptr [7FFB965F7060]
+       call      qword ptr [7FFB965D70C0]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFB965F61C0]
+       call      qword ptr [7FFB965D6340]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
        call      CORINFO_HELP_RNGCHKFAIL
        int       3
 M00_L14:
        call      CORINFO_HELP_OVERFLOW
        int       3
 ; Total bytes of code 682
 ; System.String.Concat(System.String, System.String)
        push      r15
        push      r14
        push      r13
        push      rdi
        push      rsi
        push      rbp
        push      rbx
        sub       rsp,20
        mov       rbx,rcx
        mov       rsi,rdx
        test      rbx,rbx
        je        near ptr M01_L01
        mov       edi,[rbx+8]
        test      edi,edi
        je        near ptr M01_L01
        test      rsi,rsi
        je        short M01_L00
        mov       ebp,[rsi+8]
        test      ebp,ebp
        je        short M01_L00
        mov       r14d,edi
        lea       edx,[r14+rbp]
        test      edx,edx
        jl        near ptr M01_L04
        movsxd    rdx,edx
        mov       rcx,offset MT_System.String
        call      00007FFBF5BB4D30
        mov       r15,rax
        cmp       [r15],r15b
        lea       r13,[r15+0C]
        mov       rcx,r13
        mov       r8d,edi
        add       r8,r8
        lea       rdx,[rbx+0C]
-       call      qword ptr [7FFB95F25818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F05818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       ecx,r14d
        lea       rcx,[r13+rcx*2]
        mov       r8d,ebp
        add       r8,r8
        lea       rdx,[rsi+0C]
-       call      qword ptr [7FFB95F25818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F05818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       rax,r15
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        test      rsi,rsi
        je        short M01_L02
        mov       ebp,[rsi+8]
        test      ebp,ebp
        sete      al
        movzx     eax,al
        test      eax,eax
        je        short M01_L03
 M01_L02:
-       mov       rax,20BE01F0008
+       mov       rax,223E42D0008
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        mov       rax,rsi
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
 M01_L04:
-       call      qword ptr [7FFB965F6130]
+       call      qword ptr [7FFB965D6178]
        int       3
 ; Total bytes of code 244
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum()
        push      rsi
        push      rbx
        sub       rsp,28
        mov       rax,[rcx+1A8]
        test      rax,rax
-       je        near ptr M00_L05
+       je        near ptr M00_L06
        mov       edx,[rax+8]
        xor       r8d,r8d
        xor       r10d,r10d
        cmp       edx,20
-       jl        near ptr M00_L09
+       jl        near ptr M00_L08
        vxorps    ymm0,ymm0,ymm0
        vxorps    ymm1,ymm1,ymm1
        lea       r10,[rax+10]
        cmp       edx,100
-       jge       near ptr M00_L06
-M00_L00:
+       jl        near ptr M00_L02
+       vxorps    ymm2,ymm2,ymm2
+       vxorps    ymm3,ymm3,ymm3
+       vxorps    ymm4,ymm4,ymm4
        mov       r9d,edx
-       sub       r9d,20
-       jo        near ptr M00_L14
-       cmp       r8d,r9d
-       jg        short M00_L02
-M00_L01:
+       sub       r9d,80
+       jo        near ptr M00_L13
+       test      r9d,r9d
+       jl        near ptr M00_L01
+M00_L00:
        test      r8d,r8d
-       jl        near ptr M00_L14
+       jl        near ptr M00_L13
        mov       r11d,r8d
-       vmovups   ymm2,[r10+r11]
-       vpsadbw   ymm2,ymm2,ymm1
-       vpaddq    ymm0,ymm2,ymm0
-       add       r8d,20
-       jo        near ptr M00_L14
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm0,ymm5,ymm0
+       mov       r11d,r8d
+       add       r11d,20
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm2,ymm5,ymm2
+       mov       r11d,r8d
+       add       r11d,40
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm3,ymm5,ymm3
+       mov       r11d,r8d
+       add       r11d,60
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm4,ymm5,ymm4
+       add       r8d,80
+       jo        near ptr M00_L13
        cmp       r8d,r9d
-       jle       short M00_L01
+       jle       near ptr M00_L00
+M00_L01:
+       vpaddq    ymm0,ymm0,ymm2
+       vpaddq    ymm2,ymm3,ymm4
+       vpaddq    ymm0,ymm2,ymm0
 M00_L02:
+       mov       r9d,edx
+       sub       r9d,20
+       jo        near ptr M00_L13
+M00_L03:
+       cmp       r8d,r9d
+       jle       near ptr M00_L07
        vmovaps   ymm1,ymm0
        vextracti128 xmm0,ymm0,1
        vpaddq    xmm0,xmm0,xmm1
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     r10,xmm0
        test      r10,r10
-       jl        near ptr M00_L14
-M00_L03:
-       cmp       r8d,edx
-       jl        near ptr M00_L12
+       jl        near ptr M00_L13
 M00_L04:
+       cmp       r8d,edx
+       jl        near ptr M00_L11
+M00_L05:
        mov       rax,[rcx+90]
        mov       [rax+18],r10
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
-M00_L05:
-       call      qword ptr [7FFB964DECE8]
+M00_L06:
+       call      qword ptr [7FFB964CE898]
        mov       ecx,3
-       mov       rdx,7FFB96320D98
-       call      qword ptr [7FFB96147798]
+       mov       rdx,7FFB96310D98
+       call      qword ptr [7FFB96137798]
        mov       rbx,rax
        mov       ecx,1AD3
-       mov       rdx,7FFB96204F28
-       call      qword ptr [7FFB96147798]
+       mov       rdx,7FFB961F4F28
+       call      qword ptr [7FFB96137798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F27840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
-       mov       rdx,7FFB96320D98
-       call      qword ptr [7FFB96147798]
+       mov       rdx,7FFB96310D98
+       call      qword ptr [7FFB96137798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F27840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
-       call      qword ptr [7FFB965F7060]
+       call      qword ptr [7FFB965E6A48]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFB965F61C0]
+       call      qword ptr [7FFB965E5BC0]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
-M00_L06:
-       vxorps    ymm2,ymm2,ymm2
-       vxorps    ymm3,ymm3,ymm3
-       vxorps    ymm4,ymm4,ymm4
-       jmp       near ptr M00_L08
 M00_L07:
        test      r8d,r8d
-       jl        near ptr M00_L14
-       mov       r9d,r8d
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm0,ymm5,ymm0
-       mov       r9d,r8d
-       add       r9d,20
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm2,ymm5,ymm2
-       mov       r9d,r8d
-       add       r9d,40
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm3,ymm5,ymm3
-       mov       r9d,r8d
-       add       r9d,60
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm4,ymm5,ymm4
-       add       r8d,80
-       jo        near ptr M00_L14
-M00_L08:
-       mov       r9d,edx
-       sub       r9d,80
-       jo        near ptr M00_L14
-       cmp       r8d,r9d
-       jle       near ptr M00_L07
-       vpaddq    ymm0,ymm0,ymm2
-       vpaddq    ymm2,ymm3,ymm4
+       jl        near ptr M00_L13
+       mov       r11d,r8d
+       vmovups   ymm2,[r10+r11]
+       vpsadbw   ymm2,ymm2,ymm1
        vpaddq    ymm0,ymm2,ymm0
-       jmp       near ptr M00_L00
-M00_L09:
+       add       r8d,20
+       jo        near ptr M00_L13
+       jmp       near ptr M00_L03
+M00_L08:
        cmp       edx,10
-       jl        near ptr M00_L03
+       jl        near ptr M00_L04
        vxorps    xmm0,xmm0,xmm0
        lea       r10,[rax+10]
-       jmp       short M00_L11
-M00_L10:
+       jmp       short M00_L10
+M00_L09:
        test      r8d,r8d
-       jl        short M00_L14
+       jl        short M00_L13
        mov       r9d,r8d
        vmovups   xmm1,[r10+r9]
        vxorps    xmm2,xmm2,xmm2
        vpsadbw   xmm1,xmm1,xmm2
        vpaddq    xmm0,xmm1,xmm0
        add       r8d,10
-       jo        short M00_L14
-M00_L11:
+       jo        short M00_L13
+M00_L10:
        mov       r9d,edx
        sub       r9d,10
-       jo        short M00_L14
+       jo        short M00_L13
        cmp       r8d,r9d
-       jle       short M00_L10
+       jle       short M00_L09
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     r10,xmm0
        test      r10,r10
-       jl        short M00_L14
+       jl        short M00_L13
        cmp       r8d,edx
-       jge       near ptr M00_L04
-M00_L12:
+       jge       near ptr M00_L05
+M00_L11:
        cmp       r8d,[rax+8]
-       jae       short M00_L13
+       jae       short M00_L12
        mov       r9d,r8d
        movzx     r9d,byte ptr [rax+r9+10]
        add       r10,r9
-       jo        short M00_L14
+       jo        short M00_L13
        add       r8d,1
-       jo        short M00_L14
-       jmp       near ptr M00_L03
-M00_L13:
+       jo        short M00_L13
+       jmp       near ptr M00_L04
+M00_L12:
        call      CORINFO_HELP_RNGCHKFAIL
        int       3
-M00_L14:
+M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
-; Total bytes of code 682
+; Total bytes of code 685
 ; System.String.Concat(System.String, System.String)
        push      r15
        push      r14
        push      r13
        push      rdi
        push      rsi
        push      rbp
        push      rbx
        sub       rsp,20
        mov       rbx,rcx
        mov       rsi,rdx
        test      rbx,rbx
        je        near ptr M01_L01
        mov       edi,[rbx+8]
        test      edi,edi
        je        near ptr M01_L01
        test      rsi,rsi
        je        short M01_L00
        mov       ebp,[rsi+8]
        test      ebp,ebp
        je        short M01_L00
        mov       r14d,edi
        lea       edx,[r14+rbp]
        test      edx,edx
        jl        near ptr M01_L04
        movsxd    rdx,edx
        mov       rcx,offset MT_System.String
        call      00007FFBF5BB4D30
        mov       r15,rax
        cmp       [r15],r15b
        lea       r13,[r15+0C]
        mov       rcx,r13
        mov       r8d,edi
        add       r8,r8
        lea       rdx,[rbx+0C]
-       call      qword ptr [7FFB95F25818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       ecx,r14d
        lea       rcx,[r13+rcx*2]
        mov       r8d,ebp
        add       r8,r8
        lea       rdx,[rsi+0C]
-       call      qword ptr [7FFB95F25818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       rax,r15
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        test      rsi,rsi
        je        short M01_L02
        mov       ebp,[rsi+8]
        test      ebp,ebp
        sete      al
        movzx     eax,al
        test      eax,eax
        je        short M01_L03
 M01_L02:
-       mov       rax,20BE01F0008
+       mov       rax,224588C0008
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        mov       rax,rsi
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
 M01_L04:
-       call      qword ptr [7FFB965F6130]
+       call      qword ptr [7FFB965E5B18]
        int       3
 ; Total bytes of code 244
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum()
        push      rsi
        push      rbx
        sub       rsp,28
        mov       rax,[rcx+1A8]
        test      rax,rax
-       je        near ptr M00_L05
+       je        near ptr M00_L06
        mov       edx,[rax+8]
        xor       r8d,r8d
        xor       r10d,r10d
        cmp       edx,20
-       jl        near ptr M00_L09
+       jl        near ptr M00_L08
        vxorps    ymm0,ymm0,ymm0
        vxorps    ymm1,ymm1,ymm1
        lea       r10,[rax+10]
        cmp       edx,100
-       jge       near ptr M00_L06
-M00_L00:
+       jl        near ptr M00_L02
+       vxorps    ymm2,ymm2,ymm2
+       vxorps    ymm3,ymm3,ymm3
+       vxorps    ymm4,ymm4,ymm4
        mov       r9d,edx
-       sub       r9d,20
-       jo        near ptr M00_L14
-       cmp       r8d,r9d
-       jg        short M00_L02
-M00_L01:
+       sub       r9d,80
+       jo        near ptr M00_L13
+       test      r9d,r9d
+       jl        near ptr M00_L01
+M00_L00:
        test      r8d,r8d
-       jl        near ptr M00_L14
+       jl        near ptr M00_L13
        mov       r11d,r8d
-       vmovups   ymm2,[r10+r11]
-       vpsadbw   ymm2,ymm2,ymm1
-       vpaddq    ymm0,ymm2,ymm0
-       add       r8d,20
-       jo        near ptr M00_L14
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm0,ymm5,ymm0
+       mov       r11d,r8d
+       add       r11d,20
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm2,ymm5,ymm2
+       mov       r11d,r8d
+       add       r11d,40
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm3,ymm5,ymm3
+       mov       r11d,r8d
+       add       r11d,60
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm4,ymm5,ymm4
+       add       r8d,80
+       jo        near ptr M00_L13
        cmp       r8d,r9d
-       jle       short M00_L01
+       jle       near ptr M00_L00
+M00_L01:
+       vpaddq    ymm0,ymm0,ymm2
+       vpaddq    ymm2,ymm3,ymm4
+       vpaddq    ymm0,ymm2,ymm0
 M00_L02:
+       mov       r9d,edx
+       sub       r9d,20
+       jo        near ptr M00_L13
+M00_L03:
+       cmp       r8d,r9d
+       jle       near ptr M00_L07
        vmovaps   ymm1,ymm0
        vextracti128 xmm0,ymm0,1
        vpaddq    xmm0,xmm0,xmm1
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     r10,xmm0
        test      r10,r10
-       jl        near ptr M00_L14
-M00_L03:
-       cmp       r8d,edx
-       jl        near ptr M00_L12
+       jl        near ptr M00_L13
 M00_L04:
+       cmp       r8d,edx
+       jl        near ptr M00_L11
+M00_L05:
        mov       rax,[rcx+90]
        mov       [rax+18],r10
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
-M00_L05:
-       call      qword ptr [7FFB964DECE8]
+M00_L06:
+       call      qword ptr [7FFB964FF150]
        mov       ecx,3
-       mov       rdx,7FFB96320D98
-       call      qword ptr [7FFB96147798]
+       mov       rdx,7FFB96340D98
+       call      qword ptr [7FFB96167798]
        mov       rbx,rax
        mov       ecx,1AD3
-       mov       rdx,7FFB96204F28
-       call      qword ptr [7FFB96147798]
+       mov       rdx,7FFB96224F28
+       call      qword ptr [7FFB96167798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F27840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F47840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
-       mov       rdx,7FFB96320D98
-       call      qword ptr [7FFB96147798]
+       mov       rdx,7FFB96340D98
+       call      qword ptr [7FFB96167798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F27840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F47840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
-       call      qword ptr [7FFB965F7060]
+       call      qword ptr [7FFB96617090]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFB965F61C0]
+       call      qword ptr [7FFB966161F0]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
-M00_L06:
-       vxorps    ymm2,ymm2,ymm2
-       vxorps    ymm3,ymm3,ymm3
-       vxorps    ymm4,ymm4,ymm4
-       jmp       near ptr M00_L08
 M00_L07:
        test      r8d,r8d
-       jl        near ptr M00_L14
-       mov       r9d,r8d
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm0,ymm5,ymm0
-       mov       r9d,r8d
-       add       r9d,20
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm2,ymm5,ymm2
-       mov       r9d,r8d
-       add       r9d,40
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm3,ymm5,ymm3
-       mov       r9d,r8d
-       add       r9d,60
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm4,ymm5,ymm4
-       add       r8d,80
-       jo        near ptr M00_L14
-M00_L08:
-       mov       r9d,edx
-       sub       r9d,80
-       jo        near ptr M00_L14
-       cmp       r8d,r9d
-       jle       near ptr M00_L07
-       vpaddq    ymm0,ymm0,ymm2
-       vpaddq    ymm2,ymm3,ymm4
+       jl        near ptr M00_L13
+       mov       r11d,r8d
+       vmovups   ymm2,[r10+r11]
+       vpsadbw   ymm2,ymm2,ymm1
        vpaddq    ymm0,ymm2,ymm0
-       jmp       near ptr M00_L00
-M00_L09:
+       add       r8d,20
+       jo        near ptr M00_L13
+       jmp       near ptr M00_L03
+M00_L08:
        cmp       edx,10
-       jl        near ptr M00_L03
+       jl        near ptr M00_L04
        vxorps    xmm0,xmm0,xmm0
        lea       r10,[rax+10]
-       jmp       short M00_L11
-M00_L10:
+       jmp       short M00_L10
+M00_L09:
        test      r8d,r8d
-       jl        short M00_L14
+       jl        short M00_L13
        mov       r9d,r8d
        vmovups   xmm1,[r10+r9]
        vxorps    xmm2,xmm2,xmm2
        vpsadbw   xmm1,xmm1,xmm2
        vpaddq    xmm0,xmm1,xmm0
        add       r8d,10
-       jo        short M00_L14
-M00_L11:
+       jo        short M00_L13
+M00_L10:
        mov       r9d,edx
        sub       r9d,10
-       jo        short M00_L14
+       jo        short M00_L13
        cmp       r8d,r9d
-       jle       short M00_L10
+       jle       short M00_L09
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     r10,xmm0
        test      r10,r10
-       jl        short M00_L14
+       jl        short M00_L13
        cmp       r8d,edx
-       jge       near ptr M00_L04
-M00_L12:
+       jge       near ptr M00_L05
+M00_L11:
        cmp       r8d,[rax+8]
-       jae       short M00_L13
+       jae       short M00_L12
        mov       r9d,r8d
        movzx     r9d,byte ptr [rax+r9+10]
        add       r10,r9
-       jo        short M00_L14
+       jo        short M00_L13
        add       r8d,1
-       jo        short M00_L14
-       jmp       near ptr M00_L03
-M00_L13:
+       jo        short M00_L13
+       jmp       near ptr M00_L04
+M00_L12:
        call      CORINFO_HELP_RNGCHKFAIL
        int       3
-M00_L14:
+M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
-; Total bytes of code 682
+; Total bytes of code 685
 ; System.String.Concat(System.String, System.String)
        push      r15
        push      r14
        push      r13
        push      rdi
        push      rsi
        push      rbp
        push      rbx
        sub       rsp,20
        mov       rbx,rcx
        mov       rsi,rdx
        test      rbx,rbx
        je        near ptr M01_L01
        mov       edi,[rbx+8]
        test      edi,edi
        je        near ptr M01_L01
        test      rsi,rsi
        je        short M01_L00
        mov       ebp,[rsi+8]
        test      ebp,ebp
        je        short M01_L00
        mov       r14d,edi
        lea       edx,[r14+rbp]
        test      edx,edx
        jl        near ptr M01_L04
        movsxd    rdx,edx
        mov       rcx,offset MT_System.String
        call      00007FFBF5BB4D30
        mov       r15,rax
        cmp       [r15],r15b
        lea       r13,[r15+0C]
        mov       rcx,r13
        mov       r8d,edi
        add       r8,r8
        lea       rdx,[rbx+0C]
-       call      qword ptr [7FFB95F25818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F45818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       ecx,r14d
        lea       rcx,[r13+rcx*2]
        mov       r8d,ebp
        add       r8,r8
        lea       rdx,[rsi+0C]
-       call      qword ptr [7FFB95F25818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F45818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       rax,r15
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        test      rsi,rsi
        je        short M01_L02
        mov       ebp,[rsi+8]
        test      ebp,ebp
        sete      al
        movzx     eax,al
        test      eax,eax
        je        short M01_L03
 M01_L02:
-       mov       rax,20BE01F0008
+       mov       rax,209C24E0008
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        mov       rax,rsi
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
 M01_L04:
-       call      qword ptr [7FFB965F6130]
+       call      qword ptr [7FFB96616148]
        int       3
 ; Total bytes of code 244
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum()
        push      rsi
        push      rbx
        sub       rsp,28
        mov       rax,[rcx+1A8]
        test      rax,rax
-       je        near ptr M00_L05
+       je        near ptr M00_L06
        mov       edx,[rax+8]
        xor       r8d,r8d
        xor       r10d,r10d
        cmp       edx,20
-       jl        near ptr M00_L09
+       jl        near ptr M00_L08
        vxorps    ymm0,ymm0,ymm0
        vxorps    ymm1,ymm1,ymm1
        lea       r10,[rax+10]
        cmp       edx,100
-       jge       near ptr M00_L06
-M00_L00:
+       jl        near ptr M00_L02
+       vxorps    ymm2,ymm2,ymm2
+       vxorps    ymm3,ymm3,ymm3
+       vxorps    ymm4,ymm4,ymm4
        mov       r9d,edx
-       sub       r9d,20
-       jo        near ptr M00_L14
-       cmp       r8d,r9d
-       jg        short M00_L02
-M00_L01:
+       sub       r9d,80
+       jo        near ptr M00_L13
+       test      r9d,r9d
+       jl        near ptr M00_L01
+M00_L00:
        test      r8d,r8d
-       jl        near ptr M00_L14
+       jl        near ptr M00_L13
        mov       r11d,r8d
-       vmovups   ymm2,[r10+r11]
-       vpsadbw   ymm2,ymm2,ymm1
-       vpaddq    ymm0,ymm2,ymm0
-       add       r8d,20
-       jo        near ptr M00_L14
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm0,ymm5,ymm0
+       mov       r11d,r8d
+       add       r11d,20
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm2,ymm5,ymm2
+       mov       r11d,r8d
+       add       r11d,40
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm3,ymm5,ymm3
+       mov       r11d,r8d
+       add       r11d,60
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm4,ymm5,ymm4
+       add       r8d,80
+       jo        near ptr M00_L13
        cmp       r8d,r9d
-       jle       short M00_L01
+       jle       near ptr M00_L00
+M00_L01:
+       vpaddq    ymm0,ymm0,ymm2
+       vpaddq    ymm2,ymm3,ymm4
+       vpaddq    ymm0,ymm2,ymm0
 M00_L02:
+       mov       r9d,edx
+       sub       r9d,20
+       jo        near ptr M00_L13
+M00_L03:
+       cmp       r8d,r9d
+       jle       near ptr M00_L07
        vmovaps   ymm1,ymm0
        vextracti128 xmm0,ymm0,1
        vpaddq    xmm0,xmm0,xmm1
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     r10,xmm0
        test      r10,r10
-       jl        near ptr M00_L14
-M00_L03:
-       cmp       r8d,edx
-       jl        near ptr M00_L12
+       jl        near ptr M00_L13
 M00_L04:
+       cmp       r8d,edx
+       jl        near ptr M00_L11
+M00_L05:
        mov       rax,[rcx+90]
        mov       [rax+18],r10
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
-M00_L05:
-       call      qword ptr [7FFB964DECE8]
+M00_L06:
+       call      qword ptr [7FFB964CECE8]
        mov       ecx,3
-       mov       rdx,7FFB96320D98
-       call      qword ptr [7FFB96147798]
+       mov       rdx,7FFB96310D98
+       call      qword ptr [7FFB96137798]
        mov       rbx,rax
        mov       ecx,1AD3
-       mov       rdx,7FFB96204F28
-       call      qword ptr [7FFB96147798]
+       mov       rdx,7FFB961F4F28
+       call      qword ptr [7FFB96137798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F27840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
-       mov       rdx,7FFB96320D98
-       call      qword ptr [7FFB96147798]
+       mov       rdx,7FFB96310D98
+       call      qword ptr [7FFB96137798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F27840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
-       call      qword ptr [7FFB965F7060]
+       call      qword ptr [7FFB965E6F28]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFB965F61C0]
+       call      qword ptr [7FFB965E61C0]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
-M00_L06:
-       vxorps    ymm2,ymm2,ymm2
-       vxorps    ymm3,ymm3,ymm3
-       vxorps    ymm4,ymm4,ymm4
-       jmp       near ptr M00_L08
 M00_L07:
        test      r8d,r8d
-       jl        near ptr M00_L14
-       mov       r9d,r8d
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm0,ymm5,ymm0
-       mov       r9d,r8d
-       add       r9d,20
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm2,ymm5,ymm2
-       mov       r9d,r8d
-       add       r9d,40
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm3,ymm5,ymm3
-       mov       r9d,r8d
-       add       r9d,60
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm4,ymm5,ymm4
-       add       r8d,80
-       jo        near ptr M00_L14
-M00_L08:
-       mov       r9d,edx
-       sub       r9d,80
-       jo        near ptr M00_L14
-       cmp       r8d,r9d
-       jle       near ptr M00_L07
-       vpaddq    ymm0,ymm0,ymm2
-       vpaddq    ymm2,ymm3,ymm4
+       jl        near ptr M00_L13
+       mov       r11d,r8d
+       vmovups   ymm2,[r10+r11]
+       vpsadbw   ymm2,ymm2,ymm1
        vpaddq    ymm0,ymm2,ymm0
-       jmp       near ptr M00_L00
-M00_L09:
+       add       r8d,20
+       jo        near ptr M00_L13
+       jmp       near ptr M00_L03
+M00_L08:
        cmp       edx,10
-       jl        near ptr M00_L03
+       jl        near ptr M00_L04
        vxorps    xmm0,xmm0,xmm0
        lea       r10,[rax+10]
-       jmp       short M00_L11
-M00_L10:
+       jmp       short M00_L10
+M00_L09:
        test      r8d,r8d
-       jl        short M00_L14
+       jl        short M00_L13
        mov       r9d,r8d
        vmovups   xmm1,[r10+r9]
        vxorps    xmm2,xmm2,xmm2
        vpsadbw   xmm1,xmm1,xmm2
        vpaddq    xmm0,xmm1,xmm0
        add       r8d,10
-       jo        short M00_L14
-M00_L11:
+       jo        short M00_L13
+M00_L10:
        mov       r9d,edx
        sub       r9d,10
-       jo        short M00_L14
+       jo        short M00_L13
        cmp       r8d,r9d
-       jle       short M00_L10
+       jle       short M00_L09
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     r10,xmm0
        test      r10,r10
-       jl        short M00_L14
+       jl        short M00_L13
        cmp       r8d,edx
-       jge       near ptr M00_L04
-M00_L12:
+       jge       near ptr M00_L05
+M00_L11:
        cmp       r8d,[rax+8]
-       jae       short M00_L13
+       jae       short M00_L12
        mov       r9d,r8d
        movzx     r9d,byte ptr [rax+r9+10]
        add       r10,r9
-       jo        short M00_L14
+       jo        short M00_L13
        add       r8d,1
-       jo        short M00_L14
-       jmp       near ptr M00_L03
-M00_L13:
+       jo        short M00_L13
+       jmp       near ptr M00_L04
+M00_L12:
        call      CORINFO_HELP_RNGCHKFAIL
        int       3
-M00_L14:
+M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
-; Total bytes of code 682
+; Total bytes of code 685
 ; System.String.Concat(System.String, System.String)
        push      r15
        push      r14
        push      r13
        push      rdi
        push      rsi
        push      rbp
        push      rbx
        sub       rsp,20
        mov       rbx,rcx
        mov       rsi,rdx
        test      rbx,rbx
        je        near ptr M01_L01
        mov       edi,[rbx+8]
        test      edi,edi
        je        near ptr M01_L01
        test      rsi,rsi
        je        short M01_L00
        mov       ebp,[rsi+8]
        test      ebp,ebp
        je        short M01_L00
        mov       r14d,edi
        lea       edx,[r14+rbp]
        test      edx,edx
        jl        near ptr M01_L04
        movsxd    rdx,edx
        mov       rcx,offset MT_System.String
        call      00007FFBF5BB4D30
        mov       r15,rax
        cmp       [r15],r15b
        lea       r13,[r15+0C]
        mov       rcx,r13
        mov       r8d,edi
        add       r8,r8
        lea       rdx,[rbx+0C]
-       call      qword ptr [7FFB95F25818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       ecx,r14d
        lea       rcx,[r13+rcx*2]
        mov       r8d,ebp
        add       r8,r8
        lea       rdx,[rsi+0C]
-       call      qword ptr [7FFB95F25818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       rax,r15
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        test      rsi,rsi
        je        short M01_L02
        mov       ebp,[rsi+8]
        test      ebp,ebp
        sete      al
        movzx     eax,al
        test      eax,eax
        je        short M01_L03
 M01_L02:
-       mov       rax,20BE01F0008
+       mov       rax,26FEBA40008
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        mov       rax,rsi
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
 M01_L04:
-       call      qword ptr [7FFB965F6130]
+       call      qword ptr [7FFB965E6130]
        int       3
 ; Total bytes of code 244
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum()
        push      rsi
        push      rbx
        sub       rsp,28
        mov       rax,[rcx+1A8]
        test      rax,rax
-       je        near ptr M00_L05
+       je        near ptr M00_L06
        mov       edx,[rax+8]
        xor       r8d,r8d
        xor       r10d,r10d
        cmp       edx,20
-       jl        near ptr M00_L09
+       jl        near ptr M00_L08
        vxorps    ymm0,ymm0,ymm0
        vxorps    ymm1,ymm1,ymm1
        lea       r10,[rax+10]
        cmp       edx,100
-       jge       near ptr M00_L06
-M00_L00:
+       jl        near ptr M00_L02
+       vxorps    ymm2,ymm2,ymm2
+       vxorps    ymm3,ymm3,ymm3
+       vxorps    ymm4,ymm4,ymm4
        mov       r9d,edx
-       sub       r9d,20
-       jo        near ptr M00_L14
-       cmp       r8d,r9d
-       jg        short M00_L02
-M00_L01:
+       sub       r9d,80
+       jo        near ptr M00_L13
+       test      r9d,r9d
+       jl        near ptr M00_L01
+M00_L00:
        test      r8d,r8d
-       jl        near ptr M00_L14
+       jl        near ptr M00_L13
        mov       r11d,r8d
-       vmovups   ymm2,[r10+r11]
-       vpsadbw   ymm2,ymm2,ymm1
-       vpaddq    ymm0,ymm2,ymm0
-       add       r8d,20
-       jo        near ptr M00_L14
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm0,ymm5,ymm0
+       mov       r11d,r8d
+       add       r11d,20
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm2,ymm5,ymm2
+       mov       r11d,r8d
+       add       r11d,40
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm3,ymm5,ymm3
+       mov       r11d,r8d
+       add       r11d,60
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm4,ymm5,ymm4
+       add       r8d,80
+       jo        near ptr M00_L13
        cmp       r8d,r9d
-       jle       short M00_L01
+       jle       near ptr M00_L00
+M00_L01:
+       vpaddq    ymm0,ymm0,ymm2
+       vpaddq    ymm2,ymm3,ymm4
+       vpaddq    ymm0,ymm2,ymm0
 M00_L02:
+       mov       r9d,edx
+       sub       r9d,20
+       jo        near ptr M00_L13
+M00_L03:
+       cmp       r8d,r9d
+       jle       near ptr M00_L07
        vmovaps   ymm1,ymm0
        vextracti128 xmm0,ymm0,1
        vpaddq    xmm0,xmm0,xmm1
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     r10,xmm0
        test      r10,r10
-       jl        near ptr M00_L14
-M00_L03:
-       cmp       r8d,edx
-       jl        near ptr M00_L12
+       jl        near ptr M00_L13
 M00_L04:
+       cmp       r8d,edx
+       jl        near ptr M00_L11
+M00_L05:
        mov       rax,[rcx+90]
        mov       [rax+18],r10
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
-M00_L05:
-       call      qword ptr [7FFB964DECE8]
+M00_L06:
+       call      qword ptr [7FFB964FF150]
        mov       ecx,3
-       mov       rdx,7FFB96320D98
-       call      qword ptr [7FFB96147798]
+       mov       rdx,7FFB96340D98
+       call      qword ptr [7FFB96167798]
        mov       rbx,rax
        mov       ecx,1AD3
-       mov       rdx,7FFB96204F28
-       call      qword ptr [7FFB96147798]
+       mov       rdx,7FFB96224F28
+       call      qword ptr [7FFB96167798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F27840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F47840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
-       mov       rdx,7FFB96320D98
-       call      qword ptr [7FFB96147798]
+       mov       rdx,7FFB96340D98
+       call      qword ptr [7FFB96167798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F27840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F47840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
-       call      qword ptr [7FFB965F7060]
+       call      qword ptr [7FFB96617090]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFB965F61C0]
+       call      qword ptr [7FFB96616310]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
-M00_L06:
-       vxorps    ymm2,ymm2,ymm2
-       vxorps    ymm3,ymm3,ymm3
-       vxorps    ymm4,ymm4,ymm4
-       jmp       near ptr M00_L08
 M00_L07:
        test      r8d,r8d
-       jl        near ptr M00_L14
-       mov       r9d,r8d
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm0,ymm5,ymm0
-       mov       r9d,r8d
-       add       r9d,20
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm2,ymm5,ymm2
-       mov       r9d,r8d
-       add       r9d,40
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm3,ymm5,ymm3
-       mov       r9d,r8d
-       add       r9d,60
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm4,ymm5,ymm4
-       add       r8d,80
-       jo        near ptr M00_L14
-M00_L08:
-       mov       r9d,edx
-       sub       r9d,80
-       jo        near ptr M00_L14
-       cmp       r8d,r9d
-       jle       near ptr M00_L07
-       vpaddq    ymm0,ymm0,ymm2
-       vpaddq    ymm2,ymm3,ymm4
+       jl        near ptr M00_L13
+       mov       r11d,r8d
+       vmovups   ymm2,[r10+r11]
+       vpsadbw   ymm2,ymm2,ymm1
        vpaddq    ymm0,ymm2,ymm0
-       jmp       near ptr M00_L00
-M00_L09:
+       add       r8d,20
+       jo        near ptr M00_L13
+       jmp       near ptr M00_L03
+M00_L08:
        cmp       edx,10
-       jl        near ptr M00_L03
+       jl        near ptr M00_L04
        vxorps    xmm0,xmm0,xmm0
        lea       r10,[rax+10]
-       jmp       short M00_L11
-M00_L10:
+       jmp       short M00_L10
+M00_L09:
        test      r8d,r8d
-       jl        short M00_L14
+       jl        short M00_L13
        mov       r9d,r8d
        vmovups   xmm1,[r10+r9]
        vxorps    xmm2,xmm2,xmm2
        vpsadbw   xmm1,xmm1,xmm2
        vpaddq    xmm0,xmm1,xmm0
        add       r8d,10
-       jo        short M00_L14
-M00_L11:
+       jo        short M00_L13
+M00_L10:
        mov       r9d,edx
        sub       r9d,10
-       jo        short M00_L14
+       jo        short M00_L13
        cmp       r8d,r9d
-       jle       short M00_L10
+       jle       short M00_L09
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     r10,xmm0
        test      r10,r10
-       jl        short M00_L14
+       jl        short M00_L13
        cmp       r8d,edx
-       jge       near ptr M00_L04
-M00_L12:
+       jge       near ptr M00_L05
+M00_L11:
        cmp       r8d,[rax+8]
-       jae       short M00_L13
+       jae       short M00_L12
        mov       r9d,r8d
        movzx     r9d,byte ptr [rax+r9+10]
        add       r10,r9
-       jo        short M00_L14
+       jo        short M00_L13
        add       r8d,1
-       jo        short M00_L14
-       jmp       near ptr M00_L03
-M00_L13:
+       jo        short M00_L13
+       jmp       near ptr M00_L04
+M00_L12:
        call      CORINFO_HELP_RNGCHKFAIL
        int       3
-M00_L14:
+M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
-; Total bytes of code 682
+; Total bytes of code 685
 ; System.String.Concat(System.String, System.String)
        push      r15
        push      r14
        push      r13
        push      rdi
        push      rsi
        push      rbp
        push      rbx
        sub       rsp,20
        mov       rbx,rcx
        mov       rsi,rdx
        test      rbx,rbx
        je        near ptr M01_L01
        mov       edi,[rbx+8]
        test      edi,edi
        je        near ptr M01_L01
        test      rsi,rsi
        je        short M01_L00
        mov       ebp,[rsi+8]
        test      ebp,ebp
        je        short M01_L00
        mov       r14d,edi
        lea       edx,[r14+rbp]
        test      edx,edx
        jl        near ptr M01_L04
        movsxd    rdx,edx
        mov       rcx,offset MT_System.String
        call      00007FFBF5BB4D30
        mov       r15,rax
        cmp       [r15],r15b
        lea       r13,[r15+0C]
        mov       rcx,r13
        mov       r8d,edi
        add       r8,r8
        lea       rdx,[rbx+0C]
-       call      qword ptr [7FFB95F25818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F45818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       ecx,r14d
        lea       rcx,[r13+rcx*2]
        mov       r8d,ebp
        add       r8,r8
        lea       rdx,[rsi+0C]
-       call      qword ptr [7FFB95F25818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F45818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       rax,r15
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        test      rsi,rsi
        je        short M01_L02
        mov       ebp,[rsi+8]
        test      ebp,ebp
        sete      al
        movzx     eax,al
        test      eax,eax
        je        short M01_L03
 M01_L02:
-       mov       rax,20BE01F0008
+       mov       rax,23527A80008
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        mov       rax,rsi
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
 M01_L04:
-       call      qword ptr [7FFB965F6130]
+       call      qword ptr [7FFB96616160]
        int       3
 ; Total bytes of code 244
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum()
        push      rsi
        push      rbx
        sub       rsp,28
        mov       rax,[rcx+1A8]
        test      rax,rax
-       je        near ptr M00_L05
+       je        near ptr M00_L06
        mov       edx,[rax+8]
        xor       r8d,r8d
        xor       r10d,r10d
        cmp       edx,20
-       jl        near ptr M00_L09
+       jl        near ptr M00_L08
        vxorps    ymm0,ymm0,ymm0
        vxorps    ymm1,ymm1,ymm1
        lea       r10,[rax+10]
        cmp       edx,100
-       jge       near ptr M00_L06
-M00_L00:
+       jl        near ptr M00_L02
+       vxorps    ymm2,ymm2,ymm2
+       vxorps    ymm3,ymm3,ymm3
+       vxorps    ymm4,ymm4,ymm4
        mov       r9d,edx
-       sub       r9d,20
-       jo        near ptr M00_L14
-       cmp       r8d,r9d
-       jg        short M00_L02
-M00_L01:
+       sub       r9d,80
+       jo        near ptr M00_L13
+       test      r9d,r9d
+       jl        near ptr M00_L01
+M00_L00:
        test      r8d,r8d
-       jl        near ptr M00_L14
+       jl        near ptr M00_L13
        mov       r11d,r8d
-       vmovups   ymm2,[r10+r11]
-       vpsadbw   ymm2,ymm2,ymm1
-       vpaddq    ymm0,ymm2,ymm0
-       add       r8d,20
-       jo        near ptr M00_L14
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm0,ymm5,ymm0
+       mov       r11d,r8d
+       add       r11d,20
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm2,ymm5,ymm2
+       mov       r11d,r8d
+       add       r11d,40
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm3,ymm5,ymm3
+       mov       r11d,r8d
+       add       r11d,60
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm4,ymm5,ymm4
+       add       r8d,80
+       jo        near ptr M00_L13
        cmp       r8d,r9d
-       jle       short M00_L01
+       jle       near ptr M00_L00
+M00_L01:
+       vpaddq    ymm0,ymm0,ymm2
+       vpaddq    ymm2,ymm3,ymm4
+       vpaddq    ymm0,ymm2,ymm0
 M00_L02:
+       mov       r9d,edx
+       sub       r9d,20
+       jo        near ptr M00_L13
+M00_L03:
+       cmp       r8d,r9d
+       jle       near ptr M00_L07
        vmovaps   ymm1,ymm0
        vextracti128 xmm0,ymm0,1
        vpaddq    xmm0,xmm0,xmm1
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     r10,xmm0
        test      r10,r10
-       jl        near ptr M00_L14
-M00_L03:
-       cmp       r8d,edx
-       jl        near ptr M00_L12
+       jl        near ptr M00_L13
 M00_L04:
+       cmp       r8d,edx
+       jl        near ptr M00_L11
+M00_L05:
        mov       rax,[rcx+90]
        mov       [rax+18],r10
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
-M00_L05:
-       call      qword ptr [7FFB964DECE8]
+M00_L06:
+       call      qword ptr [7FFB964DF150]
        mov       ecx,3
        mov       rdx,7FFB96320D98
        call      qword ptr [7FFB96147798]
        mov       rbx,rax
        mov       ecx,1AD3
        mov       rdx,7FFB96204F28
        call      qword ptr [7FFB96147798]
        mov       rdx,rax
        mov       rcx,rbx
        call      qword ptr [7FFB95F27840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
        mov       rdx,7FFB96320D98
        call      qword ptr [7FFB96147798]
        mov       rdx,rax
        mov       rcx,rbx
        call      qword ptr [7FFB95F27840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
-       call      qword ptr [7FFB965F7060]
+       call      qword ptr [7FFB965F6F40]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFB965F61C0]
+       call      qword ptr [7FFB965F6250]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
-M00_L06:
-       vxorps    ymm2,ymm2,ymm2
-       vxorps    ymm3,ymm3,ymm3
-       vxorps    ymm4,ymm4,ymm4
-       jmp       near ptr M00_L08
 M00_L07:
        test      r8d,r8d
-       jl        near ptr M00_L14
-       mov       r9d,r8d
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm0,ymm5,ymm0
-       mov       r9d,r8d
-       add       r9d,20
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm2,ymm5,ymm2
-       mov       r9d,r8d
-       add       r9d,40
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm3,ymm5,ymm3
-       mov       r9d,r8d
-       add       r9d,60
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm4,ymm5,ymm4
-       add       r8d,80
-       jo        near ptr M00_L14
-M00_L08:
-       mov       r9d,edx
-       sub       r9d,80
-       jo        near ptr M00_L14
-       cmp       r8d,r9d
-       jle       near ptr M00_L07
-       vpaddq    ymm0,ymm0,ymm2
-       vpaddq    ymm2,ymm3,ymm4
+       jl        near ptr M00_L13
+       mov       r11d,r8d
+       vmovups   ymm2,[r10+r11]
+       vpsadbw   ymm2,ymm2,ymm1
        vpaddq    ymm0,ymm2,ymm0
-       jmp       near ptr M00_L00
-M00_L09:
+       add       r8d,20
+       jo        near ptr M00_L13
+       jmp       near ptr M00_L03
+M00_L08:
        cmp       edx,10
-       jl        near ptr M00_L03
+       jl        near ptr M00_L04
        vxorps    xmm0,xmm0,xmm0
        lea       r10,[rax+10]
-       jmp       short M00_L11
-M00_L10:
+       jmp       short M00_L10
+M00_L09:
        test      r8d,r8d
-       jl        short M00_L14
+       jl        short M00_L13
        mov       r9d,r8d
        vmovups   xmm1,[r10+r9]
        vxorps    xmm2,xmm2,xmm2
        vpsadbw   xmm1,xmm1,xmm2
        vpaddq    xmm0,xmm1,xmm0
        add       r8d,10
-       jo        short M00_L14
-M00_L11:
+       jo        short M00_L13
+M00_L10:
        mov       r9d,edx
        sub       r9d,10
-       jo        short M00_L14
+       jo        short M00_L13
        cmp       r8d,r9d
-       jle       short M00_L10
+       jle       short M00_L09
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     r10,xmm0
        test      r10,r10
-       jl        short M00_L14
+       jl        short M00_L13
        cmp       r8d,edx
-       jge       near ptr M00_L04
-M00_L12:
+       jge       near ptr M00_L05
+M00_L11:
        cmp       r8d,[rax+8]
-       jae       short M00_L13
+       jae       short M00_L12
        mov       r9d,r8d
        movzx     r9d,byte ptr [rax+r9+10]
        add       r10,r9
-       jo        short M00_L14
+       jo        short M00_L13
        add       r8d,1
-       jo        short M00_L14
-       jmp       near ptr M00_L03
-M00_L13:
+       jo        short M00_L13
+       jmp       near ptr M00_L04
+M00_L12:
        call      CORINFO_HELP_RNGCHKFAIL
        int       3
-M00_L14:
+M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
-; Total bytes of code 682
+; Total bytes of code 685
 ; System.String.Concat(System.String, System.String)
        push      r15
        push      r14
        push      r13
        push      rdi
        push      rsi
        push      rbp
        push      rbx
        sub       rsp,20
        mov       rbx,rcx
        mov       rsi,rdx
        test      rbx,rbx
        je        near ptr M01_L01
        mov       edi,[rbx+8]
        test      edi,edi
        je        near ptr M01_L01
        test      rsi,rsi
        je        short M01_L00
        mov       ebp,[rsi+8]
        test      ebp,ebp
        je        short M01_L00
        mov       r14d,edi
        lea       edx,[r14+rbp]
        test      edx,edx
        jl        near ptr M01_L04
        movsxd    rdx,edx
        mov       rcx,offset MT_System.String
        call      00007FFBF5BB4D30
        mov       r15,rax
        cmp       [r15],r15b
        lea       r13,[r15+0C]
        mov       rcx,r13
        mov       r8d,edi
        add       r8,r8
        lea       rdx,[rbx+0C]
        call      qword ptr [7FFB95F25818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       ecx,r14d
        lea       rcx,[r13+rcx*2]
        mov       r8d,ebp
        add       r8,r8
        lea       rdx,[rsi+0C]
        call      qword ptr [7FFB95F25818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       rax,r15
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        test      rsi,rsi
        je        short M01_L02
        mov       ebp,[rsi+8]
        test      ebp,ebp
        sete      al
        movzx     eax,al
        test      eax,eax
        je        short M01_L03
 M01_L02:
-       mov       rax,20BE01F0008
+       mov       rax,3010E110008
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        mov       rax,rsi
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
 M01_L04:
-       call      qword ptr [7FFB965F6130]
+       call      qword ptr [7FFB965F6148]
        int       3
 ; Total bytes of code 244
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum()
        push      rsi
        push      rbx
        sub       rsp,28
        mov       rax,[rcx+1A8]
        test      rax,rax
-       je        near ptr M00_L05
+       je        near ptr M00_L06
        mov       edx,[rax+8]
        xor       r8d,r8d
        xor       r10d,r10d
        cmp       edx,20
-       jl        near ptr M00_L09
+       jl        near ptr M00_L08
        vxorps    ymm0,ymm0,ymm0
        vxorps    ymm1,ymm1,ymm1
        lea       r10,[rax+10]
        cmp       edx,100
-       jge       near ptr M00_L06
-M00_L00:
+       jl        near ptr M00_L02
+       vxorps    ymm2,ymm2,ymm2
+       vxorps    ymm3,ymm3,ymm3
+       vxorps    ymm4,ymm4,ymm4
        mov       r9d,edx
-       sub       r9d,20
-       jo        near ptr M00_L14
-       cmp       r8d,r9d
-       jg        short M00_L02
-M00_L01:
+       sub       r9d,80
+       jo        near ptr M00_L13
+       test      r9d,r9d
+       jl        near ptr M00_L01
+M00_L00:
        test      r8d,r8d
-       jl        near ptr M00_L14
+       jl        near ptr M00_L13
        mov       r11d,r8d
-       vmovups   ymm2,[r10+r11]
-       vpsadbw   ymm2,ymm2,ymm1
-       vpaddq    ymm0,ymm2,ymm0
-       add       r8d,20
-       jo        near ptr M00_L14
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm0,ymm5,ymm0
+       mov       r11d,r8d
+       add       r11d,20
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm2,ymm5,ymm2
+       mov       r11d,r8d
+       add       r11d,40
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm3,ymm5,ymm3
+       mov       r11d,r8d
+       add       r11d,60
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm4,ymm5,ymm4
+       add       r8d,80
+       jo        near ptr M00_L13
        cmp       r8d,r9d
-       jle       short M00_L01
+       jle       near ptr M00_L00
+M00_L01:
+       vpaddq    ymm0,ymm0,ymm2
+       vpaddq    ymm2,ymm3,ymm4
+       vpaddq    ymm0,ymm2,ymm0
 M00_L02:
+       mov       r9d,edx
+       sub       r9d,20
+       jo        near ptr M00_L13
+M00_L03:
+       cmp       r8d,r9d
+       jle       near ptr M00_L07
        vmovaps   ymm1,ymm0
        vextracti128 xmm0,ymm0,1
        vpaddq    xmm0,xmm0,xmm1
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     r10,xmm0
        test      r10,r10
-       jl        near ptr M00_L14
-M00_L03:
-       cmp       r8d,edx
-       jl        near ptr M00_L12
+       jl        near ptr M00_L13
 M00_L04:
+       cmp       r8d,edx
+       jl        near ptr M00_L11
+M00_L05:
        mov       rax,[rcx+90]
        mov       [rax+18],r10
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
-M00_L05:
-       call      qword ptr [7FFB964DECE8]
+M00_L06:
+       call      qword ptr [7FFB964CECE8]
        mov       ecx,3
-       mov       rdx,7FFB96320D98
-       call      qword ptr [7FFB96147798]
+       mov       rdx,7FFB96310D98
+       call      qword ptr [7FFB96137798]
        mov       rbx,rax
        mov       ecx,1AD3
-       mov       rdx,7FFB96204F28
-       call      qword ptr [7FFB96147798]
+       mov       rdx,7FFB961F4F28
+       call      qword ptr [7FFB96137798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F27840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
-       mov       rdx,7FFB96320D98
-       call      qword ptr [7FFB96147798]
+       mov       rdx,7FFB96310D98
+       call      qword ptr [7FFB96137798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F27840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
-       call      qword ptr [7FFB965F7060]
+       call      qword ptr [7FFB965E7090]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFB965F61C0]
+       call      qword ptr [7FFB965E6310]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
-M00_L06:
-       vxorps    ymm2,ymm2,ymm2
-       vxorps    ymm3,ymm3,ymm3
-       vxorps    ymm4,ymm4,ymm4
-       jmp       near ptr M00_L08
 M00_L07:
        test      r8d,r8d
-       jl        near ptr M00_L14
-       mov       r9d,r8d
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm0,ymm5,ymm0
-       mov       r9d,r8d
-       add       r9d,20
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm2,ymm5,ymm2
-       mov       r9d,r8d
-       add       r9d,40
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm3,ymm5,ymm3
-       mov       r9d,r8d
-       add       r9d,60
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm4,ymm5,ymm4
-       add       r8d,80
-       jo        near ptr M00_L14
-M00_L08:
-       mov       r9d,edx
-       sub       r9d,80
-       jo        near ptr M00_L14
-       cmp       r8d,r9d
-       jle       near ptr M00_L07
-       vpaddq    ymm0,ymm0,ymm2
-       vpaddq    ymm2,ymm3,ymm4
+       jl        near ptr M00_L13
+       mov       r11d,r8d
+       vmovups   ymm2,[r10+r11]
+       vpsadbw   ymm2,ymm2,ymm1
        vpaddq    ymm0,ymm2,ymm0
-       jmp       near ptr M00_L00
-M00_L09:
+       add       r8d,20
+       jo        near ptr M00_L13
+       jmp       near ptr M00_L03
+M00_L08:
        cmp       edx,10
-       jl        near ptr M00_L03
+       jl        near ptr M00_L04
        vxorps    xmm0,xmm0,xmm0
        lea       r10,[rax+10]
-       jmp       short M00_L11
-M00_L10:
+       jmp       short M00_L10
+M00_L09:
        test      r8d,r8d
-       jl        short M00_L14
+       jl        short M00_L13
        mov       r9d,r8d
        vmovups   xmm1,[r10+r9]
        vxorps    xmm2,xmm2,xmm2
        vpsadbw   xmm1,xmm1,xmm2
        vpaddq    xmm0,xmm1,xmm0
        add       r8d,10
-       jo        short M00_L14
-M00_L11:
+       jo        short M00_L13
+M00_L10:
        mov       r9d,edx
        sub       r9d,10
-       jo        short M00_L14
+       jo        short M00_L13
        cmp       r8d,r9d
-       jle       short M00_L10
+       jle       short M00_L09
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     r10,xmm0
        test      r10,r10
-       jl        short M00_L14
+       jl        short M00_L13
        cmp       r8d,edx
-       jge       near ptr M00_L04
-M00_L12:
+       jge       near ptr M00_L05
+M00_L11:
        cmp       r8d,[rax+8]
-       jae       short M00_L13
+       jae       short M00_L12
        mov       r9d,r8d
        movzx     r9d,byte ptr [rax+r9+10]
        add       r10,r9
-       jo        short M00_L14
+       jo        short M00_L13
        add       r8d,1
-       jo        short M00_L14
-       jmp       near ptr M00_L03
-M00_L13:
+       jo        short M00_L13
+       jmp       near ptr M00_L04
+M00_L12:
        call      CORINFO_HELP_RNGCHKFAIL
        int       3
-M00_L14:
+M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
-; Total bytes of code 682
+; Total bytes of code 685
 ; System.String.Concat(System.String, System.String)
        push      r15
        push      r14
        push      r13
        push      rdi
        push      rsi
        push      rbp
        push      rbx
        sub       rsp,20
        mov       rbx,rcx
        mov       rsi,rdx
        test      rbx,rbx
        je        near ptr M01_L01
        mov       edi,[rbx+8]
        test      edi,edi
        je        near ptr M01_L01
        test      rsi,rsi
        je        short M01_L00
        mov       ebp,[rsi+8]
        test      ebp,ebp
        je        short M01_L00
        mov       r14d,edi
        lea       edx,[r14+rbp]
        test      edx,edx
        jl        near ptr M01_L04
        movsxd    rdx,edx
        mov       rcx,offset MT_System.String
        call      00007FFBF5BB4D30
        mov       r15,rax
        cmp       [r15],r15b
        lea       r13,[r15+0C]
        mov       rcx,r13
        mov       r8d,edi
        add       r8,r8
        lea       rdx,[rbx+0C]
-       call      qword ptr [7FFB95F25818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       ecx,r14d
        lea       rcx,[r13+rcx*2]
        mov       r8d,ebp
        add       r8,r8
        lea       rdx,[rsi+0C]
-       call      qword ptr [7FFB95F25818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       rax,r15
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        test      rsi,rsi
        je        short M01_L02
        mov       ebp,[rsi+8]
        test      ebp,ebp
        sete      al
        movzx     eax,al
        test      eax,eax
        je        short M01_L03
 M01_L02:
-       mov       rax,20BE01F0008
+       mov       rax,2B128E40008
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        mov       rax,rsi
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
 M01_L04:
-       call      qword ptr [7FFB965F6130]
+       call      qword ptr [7FFB965E6148]
        int       3
 ; Total bytes of code 244
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum()
        push      rsi
        push      rbx
        sub       rsp,28
        mov       rax,[rcx+1A8]
        test      rax,rax
-       je        near ptr M00_L05
+       je        near ptr M00_L06
        mov       edx,[rax+8]
        xor       r8d,r8d
        xor       r10d,r10d
        cmp       edx,20
-       jl        near ptr M00_L09
+       jl        near ptr M00_L08
        vxorps    ymm0,ymm0,ymm0
        vxorps    ymm1,ymm1,ymm1
        lea       r10,[rax+10]
        cmp       edx,100
-       jge       near ptr M00_L06
-M00_L00:
+       jl        near ptr M00_L02
+       vxorps    ymm2,ymm2,ymm2
+       vxorps    ymm3,ymm3,ymm3
+       vxorps    ymm4,ymm4,ymm4
        mov       r9d,edx
-       sub       r9d,20
-       jo        near ptr M00_L14
-       cmp       r8d,r9d
-       jg        short M00_L02
-M00_L01:
+       sub       r9d,80
+       jo        near ptr M00_L13
+       test      r9d,r9d
+       jl        near ptr M00_L01
+M00_L00:
        test      r8d,r8d
-       jl        near ptr M00_L14
+       jl        near ptr M00_L13
        mov       r11d,r8d
-       vmovups   ymm2,[r10+r11]
-       vpsadbw   ymm2,ymm2,ymm1
-       vpaddq    ymm0,ymm2,ymm0
-       add       r8d,20
-       jo        near ptr M00_L14
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm0,ymm5,ymm0
+       mov       r11d,r8d
+       add       r11d,20
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm2,ymm5,ymm2
+       mov       r11d,r8d
+       add       r11d,40
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm3,ymm5,ymm3
+       mov       r11d,r8d
+       add       r11d,60
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm4,ymm5,ymm4
+       add       r8d,80
+       jo        near ptr M00_L13
        cmp       r8d,r9d
-       jle       short M00_L01
+       jle       near ptr M00_L00
+M00_L01:
+       vpaddq    ymm0,ymm0,ymm2
+       vpaddq    ymm2,ymm3,ymm4
+       vpaddq    ymm0,ymm2,ymm0
 M00_L02:
+       mov       r9d,edx
+       sub       r9d,20
+       jo        near ptr M00_L13
+M00_L03:
+       cmp       r8d,r9d
+       jle       near ptr M00_L07
        vmovaps   ymm1,ymm0
        vextracti128 xmm0,ymm0,1
        vpaddq    xmm0,xmm0,xmm1
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     r10,xmm0
        test      r10,r10
-       jl        near ptr M00_L14
-M00_L03:
-       cmp       r8d,edx
-       jl        near ptr M00_L12
+       jl        near ptr M00_L13
 M00_L04:
+       cmp       r8d,edx
+       jl        near ptr M00_L11
+M00_L05:
        mov       rax,[rcx+90]
        mov       [rax+18],r10
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
-M00_L05:
-       call      qword ptr [7FFB964BF150]
+M00_L06:
+       call      qword ptr [7FFB964CE898]
        mov       ecx,3
-       mov       rdx,7FFB96300D98
-       call      qword ptr [7FFB96127798]
+       mov       rdx,7FFB96310D98
+       call      qword ptr [7FFB96137798]
        mov       rbx,rax
        mov       ecx,1AD3
-       mov       rdx,7FFB961E4F28
-       call      qword ptr [7FFB96127798]
+       mov       rdx,7FFB961F4F28
+       call      qword ptr [7FFB96137798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F07840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
-       mov       rdx,7FFB96300D98
-       call      qword ptr [7FFB96127798]
+       mov       rdx,7FFB96310D98
+       call      qword ptr [7FFB96137798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F07840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
-       call      qword ptr [7FFB965D70C0]
+       call      qword ptr [7FFB965E6A48]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFB965D6340]
+       call      qword ptr [7FFB965E5BC0]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
-M00_L06:
-       vxorps    ymm2,ymm2,ymm2
-       vxorps    ymm3,ymm3,ymm3
-       vxorps    ymm4,ymm4,ymm4
-       jmp       near ptr M00_L08
 M00_L07:
        test      r8d,r8d
-       jl        near ptr M00_L14
-       mov       r9d,r8d
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm0,ymm5,ymm0
-       mov       r9d,r8d
-       add       r9d,20
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm2,ymm5,ymm2
-       mov       r9d,r8d
-       add       r9d,40
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm3,ymm5,ymm3
-       mov       r9d,r8d
-       add       r9d,60
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm4,ymm5,ymm4
-       add       r8d,80
-       jo        near ptr M00_L14
-M00_L08:
-       mov       r9d,edx
-       sub       r9d,80
-       jo        near ptr M00_L14
-       cmp       r8d,r9d
-       jle       near ptr M00_L07
-       vpaddq    ymm0,ymm0,ymm2
-       vpaddq    ymm2,ymm3,ymm4
+       jl        near ptr M00_L13
+       mov       r11d,r8d
+       vmovups   ymm2,[r10+r11]
+       vpsadbw   ymm2,ymm2,ymm1
        vpaddq    ymm0,ymm2,ymm0
-       jmp       near ptr M00_L00
-M00_L09:
+       add       r8d,20
+       jo        near ptr M00_L13
+       jmp       near ptr M00_L03
+M00_L08:
        cmp       edx,10
-       jl        near ptr M00_L03
+       jl        near ptr M00_L04
        vxorps    xmm0,xmm0,xmm0
        lea       r10,[rax+10]
-       jmp       short M00_L11
-M00_L10:
+       jmp       short M00_L10
+M00_L09:
        test      r8d,r8d
-       jl        short M00_L14
+       jl        short M00_L13
        mov       r9d,r8d
        vmovups   xmm1,[r10+r9]
        vxorps    xmm2,xmm2,xmm2
        vpsadbw   xmm1,xmm1,xmm2
        vpaddq    xmm0,xmm1,xmm0
        add       r8d,10
-       jo        short M00_L14
-M00_L11:
+       jo        short M00_L13
+M00_L10:
        mov       r9d,edx
        sub       r9d,10
-       jo        short M00_L14
+       jo        short M00_L13
        cmp       r8d,r9d
-       jle       short M00_L10
+       jle       short M00_L09
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     r10,xmm0
        test      r10,r10
-       jl        short M00_L14
+       jl        short M00_L13
        cmp       r8d,edx
-       jge       near ptr M00_L04
-M00_L12:
+       jge       near ptr M00_L05
+M00_L11:
        cmp       r8d,[rax+8]
-       jae       short M00_L13
+       jae       short M00_L12
        mov       r9d,r8d
        movzx     r9d,byte ptr [rax+r9+10]
        add       r10,r9
-       jo        short M00_L14
+       jo        short M00_L13
        add       r8d,1
-       jo        short M00_L14
-       jmp       near ptr M00_L03
-M00_L13:
+       jo        short M00_L13
+       jmp       near ptr M00_L04
+M00_L12:
        call      CORINFO_HELP_RNGCHKFAIL
        int       3
-M00_L14:
+M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
-; Total bytes of code 682
+; Total bytes of code 685
 ; System.String.Concat(System.String, System.String)
        push      r15
        push      r14
        push      r13
        push      rdi
        push      rsi
        push      rbp
        push      rbx
        sub       rsp,20
        mov       rbx,rcx
        mov       rsi,rdx
        test      rbx,rbx
        je        near ptr M01_L01
        mov       edi,[rbx+8]
        test      edi,edi
        je        near ptr M01_L01
        test      rsi,rsi
        je        short M01_L00
        mov       ebp,[rsi+8]
        test      ebp,ebp
        je        short M01_L00
        mov       r14d,edi
        lea       edx,[r14+rbp]
        test      edx,edx
        jl        near ptr M01_L04
        movsxd    rdx,edx
        mov       rcx,offset MT_System.String
        call      00007FFBF5BB4D30
        mov       r15,rax
        cmp       [r15],r15b
        lea       r13,[r15+0C]
        mov       rcx,r13
        mov       r8d,edi
        add       r8,r8
        lea       rdx,[rbx+0C]
-       call      qword ptr [7FFB95F05818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       ecx,r14d
        lea       rcx,[r13+rcx*2]
        mov       r8d,ebp
        add       r8,r8
        lea       rdx,[rsi+0C]
-       call      qword ptr [7FFB95F05818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       rax,r15
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        test      rsi,rsi
        je        short M01_L02
        mov       ebp,[rsi+8]
        test      ebp,ebp
        sete      al
        movzx     eax,al
        test      eax,eax
        je        short M01_L03
 M01_L02:
-       mov       rax,223E42D0008
+       mov       rax,224588C0008
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        mov       rax,rsi
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
 M01_L04:
-       call      qword ptr [7FFB965D6178]
+       call      qword ptr [7FFB965E5B18]
        int       3
 ; Total bytes of code 244
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum()
        push      rsi
        push      rbx
        sub       rsp,28
        mov       rax,[rcx+1A8]
        test      rax,rax
-       je        near ptr M00_L05
+       je        near ptr M00_L06
        mov       edx,[rax+8]
        xor       r8d,r8d
        xor       r10d,r10d
        cmp       edx,20
-       jl        near ptr M00_L09
+       jl        near ptr M00_L08
        vxorps    ymm0,ymm0,ymm0
        vxorps    ymm1,ymm1,ymm1
        lea       r10,[rax+10]
        cmp       edx,100
-       jge       near ptr M00_L06
-M00_L00:
+       jl        near ptr M00_L02
+       vxorps    ymm2,ymm2,ymm2
+       vxorps    ymm3,ymm3,ymm3
+       vxorps    ymm4,ymm4,ymm4
        mov       r9d,edx
-       sub       r9d,20
-       jo        near ptr M00_L14
-       cmp       r8d,r9d
-       jg        short M00_L02
-M00_L01:
+       sub       r9d,80
+       jo        near ptr M00_L13
+       test      r9d,r9d
+       jl        near ptr M00_L01
+M00_L00:
        test      r8d,r8d
-       jl        near ptr M00_L14
+       jl        near ptr M00_L13
        mov       r11d,r8d
-       vmovups   ymm2,[r10+r11]
-       vpsadbw   ymm2,ymm2,ymm1
-       vpaddq    ymm0,ymm2,ymm0
-       add       r8d,20
-       jo        near ptr M00_L14
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm0,ymm5,ymm0
+       mov       r11d,r8d
+       add       r11d,20
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm2,ymm5,ymm2
+       mov       r11d,r8d
+       add       r11d,40
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm3,ymm5,ymm3
+       mov       r11d,r8d
+       add       r11d,60
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm4,ymm5,ymm4
+       add       r8d,80
+       jo        near ptr M00_L13
        cmp       r8d,r9d
-       jle       short M00_L01
+       jle       near ptr M00_L00
+M00_L01:
+       vpaddq    ymm0,ymm0,ymm2
+       vpaddq    ymm2,ymm3,ymm4
+       vpaddq    ymm0,ymm2,ymm0
 M00_L02:
+       mov       r9d,edx
+       sub       r9d,20
+       jo        near ptr M00_L13
+M00_L03:
+       cmp       r8d,r9d
+       jle       near ptr M00_L07
        vmovaps   ymm1,ymm0
        vextracti128 xmm0,ymm0,1
        vpaddq    xmm0,xmm0,xmm1
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     r10,xmm0
        test      r10,r10
-       jl        near ptr M00_L14
-M00_L03:
-       cmp       r8d,edx
-       jl        near ptr M00_L12
+       jl        near ptr M00_L13
 M00_L04:
+       cmp       r8d,edx
+       jl        near ptr M00_L11
+M00_L05:
        mov       rax,[rcx+90]
        mov       [rax+18],r10
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
-M00_L05:
-       call      qword ptr [7FFB964BF150]
+M00_L06:
+       call      qword ptr [7FFB964FF150]
        mov       ecx,3
-       mov       rdx,7FFB96300D98
-       call      qword ptr [7FFB96127798]
+       mov       rdx,7FFB96340D98
+       call      qword ptr [7FFB96167798]
        mov       rbx,rax
        mov       ecx,1AD3
-       mov       rdx,7FFB961E4F28
-       call      qword ptr [7FFB96127798]
+       mov       rdx,7FFB96224F28
+       call      qword ptr [7FFB96167798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F07840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F47840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
-       mov       rdx,7FFB96300D98
-       call      qword ptr [7FFB96127798]
+       mov       rdx,7FFB96340D98
+       call      qword ptr [7FFB96167798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F07840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F47840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
-       call      qword ptr [7FFB965D70C0]
+       call      qword ptr [7FFB96617090]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFB965D6340]
+       call      qword ptr [7FFB966161F0]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
-M00_L06:
-       vxorps    ymm2,ymm2,ymm2
-       vxorps    ymm3,ymm3,ymm3
-       vxorps    ymm4,ymm4,ymm4
-       jmp       near ptr M00_L08
 M00_L07:
        test      r8d,r8d
-       jl        near ptr M00_L14
-       mov       r9d,r8d
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm0,ymm5,ymm0
-       mov       r9d,r8d
-       add       r9d,20
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm2,ymm5,ymm2
-       mov       r9d,r8d
-       add       r9d,40
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm3,ymm5,ymm3
-       mov       r9d,r8d
-       add       r9d,60
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm4,ymm5,ymm4
-       add       r8d,80
-       jo        near ptr M00_L14
-M00_L08:
-       mov       r9d,edx
-       sub       r9d,80
-       jo        near ptr M00_L14
-       cmp       r8d,r9d
-       jle       near ptr M00_L07
-       vpaddq    ymm0,ymm0,ymm2
-       vpaddq    ymm2,ymm3,ymm4
+       jl        near ptr M00_L13
+       mov       r11d,r8d
+       vmovups   ymm2,[r10+r11]
+       vpsadbw   ymm2,ymm2,ymm1
        vpaddq    ymm0,ymm2,ymm0
-       jmp       near ptr M00_L00
-M00_L09:
+       add       r8d,20
+       jo        near ptr M00_L13
+       jmp       near ptr M00_L03
+M00_L08:
        cmp       edx,10
-       jl        near ptr M00_L03
+       jl        near ptr M00_L04
        vxorps    xmm0,xmm0,xmm0
        lea       r10,[rax+10]
-       jmp       short M00_L11
-M00_L10:
+       jmp       short M00_L10
+M00_L09:
        test      r8d,r8d
-       jl        short M00_L14
+       jl        short M00_L13
        mov       r9d,r8d
        vmovups   xmm1,[r10+r9]
        vxorps    xmm2,xmm2,xmm2
        vpsadbw   xmm1,xmm1,xmm2
        vpaddq    xmm0,xmm1,xmm0
        add       r8d,10
-       jo        short M00_L14
-M00_L11:
+       jo        short M00_L13
+M00_L10:
        mov       r9d,edx
        sub       r9d,10
-       jo        short M00_L14
+       jo        short M00_L13
        cmp       r8d,r9d
-       jle       short M00_L10
+       jle       short M00_L09
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     r10,xmm0
        test      r10,r10
-       jl        short M00_L14
+       jl        short M00_L13
        cmp       r8d,edx
-       jge       near ptr M00_L04
-M00_L12:
+       jge       near ptr M00_L05
+M00_L11:
        cmp       r8d,[rax+8]
-       jae       short M00_L13
+       jae       short M00_L12
        mov       r9d,r8d
        movzx     r9d,byte ptr [rax+r9+10]
        add       r10,r9
-       jo        short M00_L14
+       jo        short M00_L13
        add       r8d,1
-       jo        short M00_L14
-       jmp       near ptr M00_L03
-M00_L13:
+       jo        short M00_L13
+       jmp       near ptr M00_L04
+M00_L12:
        call      CORINFO_HELP_RNGCHKFAIL
        int       3
-M00_L14:
+M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
-; Total bytes of code 682
+; Total bytes of code 685
 ; System.String.Concat(System.String, System.String)
        push      r15
        push      r14
        push      r13
        push      rdi
        push      rsi
        push      rbp
        push      rbx
        sub       rsp,20
        mov       rbx,rcx
        mov       rsi,rdx
        test      rbx,rbx
        je        near ptr M01_L01
        mov       edi,[rbx+8]
        test      edi,edi
        je        near ptr M01_L01
        test      rsi,rsi
        je        short M01_L00
        mov       ebp,[rsi+8]
        test      ebp,ebp
        je        short M01_L00
        mov       r14d,edi
        lea       edx,[r14+rbp]
        test      edx,edx
        jl        near ptr M01_L04
        movsxd    rdx,edx
        mov       rcx,offset MT_System.String
        call      00007FFBF5BB4D30
        mov       r15,rax
        cmp       [r15],r15b
        lea       r13,[r15+0C]
        mov       rcx,r13
        mov       r8d,edi
        add       r8,r8
        lea       rdx,[rbx+0C]
-       call      qword ptr [7FFB95F05818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F45818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       ecx,r14d
        lea       rcx,[r13+rcx*2]
        mov       r8d,ebp
        add       r8,r8
        lea       rdx,[rsi+0C]
-       call      qword ptr [7FFB95F05818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F45818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       rax,r15
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        test      rsi,rsi
        je        short M01_L02
        mov       ebp,[rsi+8]
        test      ebp,ebp
        sete      al
        movzx     eax,al
        test      eax,eax
        je        short M01_L03
 M01_L02:
-       mov       rax,223E42D0008
+       mov       rax,209C24E0008
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        mov       rax,rsi
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
 M01_L04:
-       call      qword ptr [7FFB965D6178]
+       call      qword ptr [7FFB96616148]
        int       3
 ; Total bytes of code 244
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum()
        push      rsi
        push      rbx
        sub       rsp,28
        mov       rax,[rcx+1A8]
        test      rax,rax
-       je        near ptr M00_L05
+       je        near ptr M00_L06
        mov       edx,[rax+8]
        xor       r8d,r8d
        xor       r10d,r10d
        cmp       edx,20
-       jl        near ptr M00_L09
+       jl        near ptr M00_L08
        vxorps    ymm0,ymm0,ymm0
        vxorps    ymm1,ymm1,ymm1
        lea       r10,[rax+10]
        cmp       edx,100
-       jge       near ptr M00_L06
-M00_L00:
+       jl        near ptr M00_L02
+       vxorps    ymm2,ymm2,ymm2
+       vxorps    ymm3,ymm3,ymm3
+       vxorps    ymm4,ymm4,ymm4
        mov       r9d,edx
-       sub       r9d,20
-       jo        near ptr M00_L14
-       cmp       r8d,r9d
-       jg        short M00_L02
-M00_L01:
+       sub       r9d,80
+       jo        near ptr M00_L13
+       test      r9d,r9d
+       jl        near ptr M00_L01
+M00_L00:
        test      r8d,r8d
-       jl        near ptr M00_L14
+       jl        near ptr M00_L13
        mov       r11d,r8d
-       vmovups   ymm2,[r10+r11]
-       vpsadbw   ymm2,ymm2,ymm1
-       vpaddq    ymm0,ymm2,ymm0
-       add       r8d,20
-       jo        near ptr M00_L14
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm0,ymm5,ymm0
+       mov       r11d,r8d
+       add       r11d,20
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm2,ymm5,ymm2
+       mov       r11d,r8d
+       add       r11d,40
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm3,ymm5,ymm3
+       mov       r11d,r8d
+       add       r11d,60
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm4,ymm5,ymm4
+       add       r8d,80
+       jo        near ptr M00_L13
        cmp       r8d,r9d
-       jle       short M00_L01
+       jle       near ptr M00_L00
+M00_L01:
+       vpaddq    ymm0,ymm0,ymm2
+       vpaddq    ymm2,ymm3,ymm4
+       vpaddq    ymm0,ymm2,ymm0
 M00_L02:
+       mov       r9d,edx
+       sub       r9d,20
+       jo        near ptr M00_L13
+M00_L03:
+       cmp       r8d,r9d
+       jle       near ptr M00_L07
        vmovaps   ymm1,ymm0
        vextracti128 xmm0,ymm0,1
        vpaddq    xmm0,xmm0,xmm1
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     r10,xmm0
        test      r10,r10
-       jl        near ptr M00_L14
-M00_L03:
-       cmp       r8d,edx
-       jl        near ptr M00_L12
+       jl        near ptr M00_L13
 M00_L04:
+       cmp       r8d,edx
+       jl        near ptr M00_L11
+M00_L05:
        mov       rax,[rcx+90]
        mov       [rax+18],r10
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
-M00_L05:
-       call      qword ptr [7FFB964BF150]
+M00_L06:
+       call      qword ptr [7FFB964CECE8]
        mov       ecx,3
-       mov       rdx,7FFB96300D98
-       call      qword ptr [7FFB96127798]
+       mov       rdx,7FFB96310D98
+       call      qword ptr [7FFB96137798]
        mov       rbx,rax
        mov       ecx,1AD3
-       mov       rdx,7FFB961E4F28
-       call      qword ptr [7FFB96127798]
+       mov       rdx,7FFB961F4F28
+       call      qword ptr [7FFB96137798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F07840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
-       mov       rdx,7FFB96300D98
-       call      qword ptr [7FFB96127798]
+       mov       rdx,7FFB96310D98
+       call      qword ptr [7FFB96137798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F07840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
-       call      qword ptr [7FFB965D70C0]
+       call      qword ptr [7FFB965E6F28]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFB965D6340]
+       call      qword ptr [7FFB965E61C0]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
-M00_L06:
-       vxorps    ymm2,ymm2,ymm2
-       vxorps    ymm3,ymm3,ymm3
-       vxorps    ymm4,ymm4,ymm4
-       jmp       near ptr M00_L08
 M00_L07:
        test      r8d,r8d
-       jl        near ptr M00_L14
-       mov       r9d,r8d
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm0,ymm5,ymm0
-       mov       r9d,r8d
-       add       r9d,20
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm2,ymm5,ymm2
-       mov       r9d,r8d
-       add       r9d,40
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm3,ymm5,ymm3
-       mov       r9d,r8d
-       add       r9d,60
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm4,ymm5,ymm4
-       add       r8d,80
-       jo        near ptr M00_L14
-M00_L08:
-       mov       r9d,edx
-       sub       r9d,80
-       jo        near ptr M00_L14
-       cmp       r8d,r9d
-       jle       near ptr M00_L07
-       vpaddq    ymm0,ymm0,ymm2
-       vpaddq    ymm2,ymm3,ymm4
+       jl        near ptr M00_L13
+       mov       r11d,r8d
+       vmovups   ymm2,[r10+r11]
+       vpsadbw   ymm2,ymm2,ymm1
        vpaddq    ymm0,ymm2,ymm0
-       jmp       near ptr M00_L00
-M00_L09:
+       add       r8d,20
+       jo        near ptr M00_L13
+       jmp       near ptr M00_L03
+M00_L08:
        cmp       edx,10
-       jl        near ptr M00_L03
+       jl        near ptr M00_L04
        vxorps    xmm0,xmm0,xmm0
        lea       r10,[rax+10]
-       jmp       short M00_L11
-M00_L10:
+       jmp       short M00_L10
+M00_L09:
        test      r8d,r8d
-       jl        short M00_L14
+       jl        short M00_L13
        mov       r9d,r8d
        vmovups   xmm1,[r10+r9]
        vxorps    xmm2,xmm2,xmm2
        vpsadbw   xmm1,xmm1,xmm2
        vpaddq    xmm0,xmm1,xmm0
        add       r8d,10
-       jo        short M00_L14
-M00_L11:
+       jo        short M00_L13
+M00_L10:
        mov       r9d,edx
        sub       r9d,10
-       jo        short M00_L14
+       jo        short M00_L13
        cmp       r8d,r9d
-       jle       short M00_L10
+       jle       short M00_L09
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     r10,xmm0
        test      r10,r10
-       jl        short M00_L14
+       jl        short M00_L13
        cmp       r8d,edx
-       jge       near ptr M00_L04
-M00_L12:
+       jge       near ptr M00_L05
+M00_L11:
        cmp       r8d,[rax+8]
-       jae       short M00_L13
+       jae       short M00_L12
        mov       r9d,r8d
        movzx     r9d,byte ptr [rax+r9+10]
        add       r10,r9
-       jo        short M00_L14
+       jo        short M00_L13
        add       r8d,1
-       jo        short M00_L14
-       jmp       near ptr M00_L03
-M00_L13:
+       jo        short M00_L13
+       jmp       near ptr M00_L04
+M00_L12:
        call      CORINFO_HELP_RNGCHKFAIL
        int       3
-M00_L14:
+M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
-; Total bytes of code 682
+; Total bytes of code 685
 ; System.String.Concat(System.String, System.String)
        push      r15
        push      r14
        push      r13
        push      rdi
        push      rsi
        push      rbp
        push      rbx
        sub       rsp,20
        mov       rbx,rcx
        mov       rsi,rdx
        test      rbx,rbx
        je        near ptr M01_L01
        mov       edi,[rbx+8]
        test      edi,edi
        je        near ptr M01_L01
        test      rsi,rsi
        je        short M01_L00
        mov       ebp,[rsi+8]
        test      ebp,ebp
        je        short M01_L00
        mov       r14d,edi
        lea       edx,[r14+rbp]
        test      edx,edx
        jl        near ptr M01_L04
        movsxd    rdx,edx
        mov       rcx,offset MT_System.String
        call      00007FFBF5BB4D30
        mov       r15,rax
        cmp       [r15],r15b
        lea       r13,[r15+0C]
        mov       rcx,r13
        mov       r8d,edi
        add       r8,r8
        lea       rdx,[rbx+0C]
-       call      qword ptr [7FFB95F05818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       ecx,r14d
        lea       rcx,[r13+rcx*2]
        mov       r8d,ebp
        add       r8,r8
        lea       rdx,[rsi+0C]
-       call      qword ptr [7FFB95F05818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       rax,r15
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        test      rsi,rsi
        je        short M01_L02
        mov       ebp,[rsi+8]
        test      ebp,ebp
        sete      al
        movzx     eax,al
        test      eax,eax
        je        short M01_L03
 M01_L02:
-       mov       rax,223E42D0008
+       mov       rax,26FEBA40008
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        mov       rax,rsi
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
 M01_L04:
-       call      qword ptr [7FFB965D6178]
+       call      qword ptr [7FFB965E6130]
        int       3
 ; Total bytes of code 244
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum()
        push      rsi
        push      rbx
        sub       rsp,28
        mov       rax,[rcx+1A8]
        test      rax,rax
-       je        near ptr M00_L05
+       je        near ptr M00_L06
        mov       edx,[rax+8]
        xor       r8d,r8d
        xor       r10d,r10d
        cmp       edx,20
-       jl        near ptr M00_L09
+       jl        near ptr M00_L08
        vxorps    ymm0,ymm0,ymm0
        vxorps    ymm1,ymm1,ymm1
        lea       r10,[rax+10]
        cmp       edx,100
-       jge       near ptr M00_L06
-M00_L00:
+       jl        near ptr M00_L02
+       vxorps    ymm2,ymm2,ymm2
+       vxorps    ymm3,ymm3,ymm3
+       vxorps    ymm4,ymm4,ymm4
        mov       r9d,edx
-       sub       r9d,20
-       jo        near ptr M00_L14
-       cmp       r8d,r9d
-       jg        short M00_L02
-M00_L01:
+       sub       r9d,80
+       jo        near ptr M00_L13
+       test      r9d,r9d
+       jl        near ptr M00_L01
+M00_L00:
        test      r8d,r8d
-       jl        near ptr M00_L14
+       jl        near ptr M00_L13
        mov       r11d,r8d
-       vmovups   ymm2,[r10+r11]
-       vpsadbw   ymm2,ymm2,ymm1
-       vpaddq    ymm0,ymm2,ymm0
-       add       r8d,20
-       jo        near ptr M00_L14
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm0,ymm5,ymm0
+       mov       r11d,r8d
+       add       r11d,20
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm2,ymm5,ymm2
+       mov       r11d,r8d
+       add       r11d,40
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm3,ymm5,ymm3
+       mov       r11d,r8d
+       add       r11d,60
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm4,ymm5,ymm4
+       add       r8d,80
+       jo        near ptr M00_L13
        cmp       r8d,r9d
-       jle       short M00_L01
+       jle       near ptr M00_L00
+M00_L01:
+       vpaddq    ymm0,ymm0,ymm2
+       vpaddq    ymm2,ymm3,ymm4
+       vpaddq    ymm0,ymm2,ymm0
 M00_L02:
+       mov       r9d,edx
+       sub       r9d,20
+       jo        near ptr M00_L13
+M00_L03:
+       cmp       r8d,r9d
+       jle       near ptr M00_L07
        vmovaps   ymm1,ymm0
        vextracti128 xmm0,ymm0,1
        vpaddq    xmm0,xmm0,xmm1
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     r10,xmm0
        test      r10,r10
-       jl        near ptr M00_L14
-M00_L03:
-       cmp       r8d,edx
-       jl        near ptr M00_L12
+       jl        near ptr M00_L13
 M00_L04:
+       cmp       r8d,edx
+       jl        near ptr M00_L11
+M00_L05:
        mov       rax,[rcx+90]
        mov       [rax+18],r10
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
-M00_L05:
-       call      qword ptr [7FFB964BF150]
+M00_L06:
+       call      qword ptr [7FFB964FF150]
        mov       ecx,3
-       mov       rdx,7FFB96300D98
-       call      qword ptr [7FFB96127798]
+       mov       rdx,7FFB96340D98
+       call      qword ptr [7FFB96167798]
        mov       rbx,rax
        mov       ecx,1AD3
-       mov       rdx,7FFB961E4F28
-       call      qword ptr [7FFB96127798]
+       mov       rdx,7FFB96224F28
+       call      qword ptr [7FFB96167798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F07840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F47840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
-       mov       rdx,7FFB96300D98
-       call      qword ptr [7FFB96127798]
+       mov       rdx,7FFB96340D98
+       call      qword ptr [7FFB96167798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F07840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F47840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
-       call      qword ptr [7FFB965D70C0]
+       call      qword ptr [7FFB96617090]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFB965D6340]
+       call      qword ptr [7FFB96616310]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
-M00_L06:
-       vxorps    ymm2,ymm2,ymm2
-       vxorps    ymm3,ymm3,ymm3
-       vxorps    ymm4,ymm4,ymm4
-       jmp       near ptr M00_L08
 M00_L07:
        test      r8d,r8d
-       jl        near ptr M00_L14
-       mov       r9d,r8d
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm0,ymm5,ymm0
-       mov       r9d,r8d
-       add       r9d,20
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm2,ymm5,ymm2
-       mov       r9d,r8d
-       add       r9d,40
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm3,ymm5,ymm3
-       mov       r9d,r8d
-       add       r9d,60
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm4,ymm5,ymm4
-       add       r8d,80
-       jo        near ptr M00_L14
-M00_L08:
-       mov       r9d,edx
-       sub       r9d,80
-       jo        near ptr M00_L14
-       cmp       r8d,r9d
-       jle       near ptr M00_L07
-       vpaddq    ymm0,ymm0,ymm2
-       vpaddq    ymm2,ymm3,ymm4
+       jl        near ptr M00_L13
+       mov       r11d,r8d
+       vmovups   ymm2,[r10+r11]
+       vpsadbw   ymm2,ymm2,ymm1
        vpaddq    ymm0,ymm2,ymm0
-       jmp       near ptr M00_L00
-M00_L09:
+       add       r8d,20
+       jo        near ptr M00_L13
+       jmp       near ptr M00_L03
+M00_L08:
        cmp       edx,10
-       jl        near ptr M00_L03
+       jl        near ptr M00_L04
        vxorps    xmm0,xmm0,xmm0
        lea       r10,[rax+10]
-       jmp       short M00_L11
-M00_L10:
+       jmp       short M00_L10
+M00_L09:
        test      r8d,r8d
-       jl        short M00_L14
+       jl        short M00_L13
        mov       r9d,r8d
        vmovups   xmm1,[r10+r9]
        vxorps    xmm2,xmm2,xmm2
        vpsadbw   xmm1,xmm1,xmm2
        vpaddq    xmm0,xmm1,xmm0
        add       r8d,10
-       jo        short M00_L14
-M00_L11:
+       jo        short M00_L13
+M00_L10:
        mov       r9d,edx
        sub       r9d,10
-       jo        short M00_L14
+       jo        short M00_L13
        cmp       r8d,r9d
-       jle       short M00_L10
+       jle       short M00_L09
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     r10,xmm0
        test      r10,r10
-       jl        short M00_L14
+       jl        short M00_L13
        cmp       r8d,edx
-       jge       near ptr M00_L04
-M00_L12:
+       jge       near ptr M00_L05
+M00_L11:
        cmp       r8d,[rax+8]
-       jae       short M00_L13
+       jae       short M00_L12
        mov       r9d,r8d
        movzx     r9d,byte ptr [rax+r9+10]
        add       r10,r9
-       jo        short M00_L14
+       jo        short M00_L13
        add       r8d,1
-       jo        short M00_L14
-       jmp       near ptr M00_L03
-M00_L13:
+       jo        short M00_L13
+       jmp       near ptr M00_L04
+M00_L12:
        call      CORINFO_HELP_RNGCHKFAIL
        int       3
-M00_L14:
+M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
-; Total bytes of code 682
+; Total bytes of code 685
 ; System.String.Concat(System.String, System.String)
        push      r15
        push      r14
        push      r13
        push      rdi
        push      rsi
        push      rbp
        push      rbx
        sub       rsp,20
        mov       rbx,rcx
        mov       rsi,rdx
        test      rbx,rbx
        je        near ptr M01_L01
        mov       edi,[rbx+8]
        test      edi,edi
        je        near ptr M01_L01
        test      rsi,rsi
        je        short M01_L00
        mov       ebp,[rsi+8]
        test      ebp,ebp
        je        short M01_L00
        mov       r14d,edi
        lea       edx,[r14+rbp]
        test      edx,edx
        jl        near ptr M01_L04
        movsxd    rdx,edx
        mov       rcx,offset MT_System.String
        call      00007FFBF5BB4D30
        mov       r15,rax
        cmp       [r15],r15b
        lea       r13,[r15+0C]
        mov       rcx,r13
        mov       r8d,edi
        add       r8,r8
        lea       rdx,[rbx+0C]
-       call      qword ptr [7FFB95F05818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F45818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       ecx,r14d
        lea       rcx,[r13+rcx*2]
        mov       r8d,ebp
        add       r8,r8
        lea       rdx,[rsi+0C]
-       call      qword ptr [7FFB95F05818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F45818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       rax,r15
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        test      rsi,rsi
        je        short M01_L02
        mov       ebp,[rsi+8]
        test      ebp,ebp
        sete      al
        movzx     eax,al
        test      eax,eax
        je        short M01_L03
 M01_L02:
-       mov       rax,223E42D0008
+       mov       rax,23527A80008
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        mov       rax,rsi
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
 M01_L04:
-       call      qword ptr [7FFB965D6178]
+       call      qword ptr [7FFB96616160]
        int       3
 ; Total bytes of code 244
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum()
        push      rsi
        push      rbx
        sub       rsp,28
        mov       rax,[rcx+1A8]
        test      rax,rax
-       je        near ptr M00_L05
+       je        near ptr M00_L06
        mov       edx,[rax+8]
        xor       r8d,r8d
        xor       r10d,r10d
        cmp       edx,20
-       jl        near ptr M00_L09
+       jl        near ptr M00_L08
        vxorps    ymm0,ymm0,ymm0
        vxorps    ymm1,ymm1,ymm1
        lea       r10,[rax+10]
        cmp       edx,100
-       jge       near ptr M00_L06
-M00_L00:
+       jl        near ptr M00_L02
+       vxorps    ymm2,ymm2,ymm2
+       vxorps    ymm3,ymm3,ymm3
+       vxorps    ymm4,ymm4,ymm4
        mov       r9d,edx
-       sub       r9d,20
-       jo        near ptr M00_L14
-       cmp       r8d,r9d
-       jg        short M00_L02
-M00_L01:
+       sub       r9d,80
+       jo        near ptr M00_L13
+       test      r9d,r9d
+       jl        near ptr M00_L01
+M00_L00:
        test      r8d,r8d
-       jl        near ptr M00_L14
+       jl        near ptr M00_L13
        mov       r11d,r8d
-       vmovups   ymm2,[r10+r11]
-       vpsadbw   ymm2,ymm2,ymm1
-       vpaddq    ymm0,ymm2,ymm0
-       add       r8d,20
-       jo        near ptr M00_L14
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm0,ymm5,ymm0
+       mov       r11d,r8d
+       add       r11d,20
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm2,ymm5,ymm2
+       mov       r11d,r8d
+       add       r11d,40
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm3,ymm5,ymm3
+       mov       r11d,r8d
+       add       r11d,60
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm4,ymm5,ymm4
+       add       r8d,80
+       jo        near ptr M00_L13
        cmp       r8d,r9d
-       jle       short M00_L01
+       jle       near ptr M00_L00
+M00_L01:
+       vpaddq    ymm0,ymm0,ymm2
+       vpaddq    ymm2,ymm3,ymm4
+       vpaddq    ymm0,ymm2,ymm0
 M00_L02:
+       mov       r9d,edx
+       sub       r9d,20
+       jo        near ptr M00_L13
+M00_L03:
+       cmp       r8d,r9d
+       jle       near ptr M00_L07
        vmovaps   ymm1,ymm0
        vextracti128 xmm0,ymm0,1
        vpaddq    xmm0,xmm0,xmm1
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     r10,xmm0
        test      r10,r10
-       jl        near ptr M00_L14
-M00_L03:
-       cmp       r8d,edx
-       jl        near ptr M00_L12
+       jl        near ptr M00_L13
 M00_L04:
+       cmp       r8d,edx
+       jl        near ptr M00_L11
+M00_L05:
        mov       rax,[rcx+90]
        mov       [rax+18],r10
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
-M00_L05:
-       call      qword ptr [7FFB964BF150]
+M00_L06:
+       call      qword ptr [7FFB964DF150]
        mov       ecx,3
-       mov       rdx,7FFB96300D98
-       call      qword ptr [7FFB96127798]
+       mov       rdx,7FFB96320D98
+       call      qword ptr [7FFB96147798]
        mov       rbx,rax
        mov       ecx,1AD3
-       mov       rdx,7FFB961E4F28
-       call      qword ptr [7FFB96127798]
+       mov       rdx,7FFB96204F28
+       call      qword ptr [7FFB96147798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F07840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F27840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
-       mov       rdx,7FFB96300D98
-       call      qword ptr [7FFB96127798]
+       mov       rdx,7FFB96320D98
+       call      qword ptr [7FFB96147798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F07840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F27840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
-       call      qword ptr [7FFB965D70C0]
+       call      qword ptr [7FFB965F6F40]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFB965D6340]
+       call      qword ptr [7FFB965F6250]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
-M00_L06:
-       vxorps    ymm2,ymm2,ymm2
-       vxorps    ymm3,ymm3,ymm3
-       vxorps    ymm4,ymm4,ymm4
-       jmp       near ptr M00_L08
 M00_L07:
        test      r8d,r8d
-       jl        near ptr M00_L14
-       mov       r9d,r8d
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm0,ymm5,ymm0
-       mov       r9d,r8d
-       add       r9d,20
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm2,ymm5,ymm2
-       mov       r9d,r8d
-       add       r9d,40
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm3,ymm5,ymm3
-       mov       r9d,r8d
-       add       r9d,60
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm4,ymm5,ymm4
-       add       r8d,80
-       jo        near ptr M00_L14
-M00_L08:
-       mov       r9d,edx
-       sub       r9d,80
-       jo        near ptr M00_L14
-       cmp       r8d,r9d
-       jle       near ptr M00_L07
-       vpaddq    ymm0,ymm0,ymm2
-       vpaddq    ymm2,ymm3,ymm4
+       jl        near ptr M00_L13
+       mov       r11d,r8d
+       vmovups   ymm2,[r10+r11]
+       vpsadbw   ymm2,ymm2,ymm1
        vpaddq    ymm0,ymm2,ymm0
-       jmp       near ptr M00_L00
-M00_L09:
+       add       r8d,20
+       jo        near ptr M00_L13
+       jmp       near ptr M00_L03
+M00_L08:
        cmp       edx,10
-       jl        near ptr M00_L03
+       jl        near ptr M00_L04
        vxorps    xmm0,xmm0,xmm0
        lea       r10,[rax+10]
-       jmp       short M00_L11
-M00_L10:
+       jmp       short M00_L10
+M00_L09:
        test      r8d,r8d
-       jl        short M00_L14
+       jl        short M00_L13
        mov       r9d,r8d
        vmovups   xmm1,[r10+r9]
        vxorps    xmm2,xmm2,xmm2
        vpsadbw   xmm1,xmm1,xmm2
        vpaddq    xmm0,xmm1,xmm0
        add       r8d,10
-       jo        short M00_L14
-M00_L11:
+       jo        short M00_L13
+M00_L10:
        mov       r9d,edx
        sub       r9d,10
-       jo        short M00_L14
+       jo        short M00_L13
        cmp       r8d,r9d
-       jle       short M00_L10
+       jle       short M00_L09
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     r10,xmm0
        test      r10,r10
-       jl        short M00_L14
+       jl        short M00_L13
        cmp       r8d,edx
-       jge       near ptr M00_L04
-M00_L12:
+       jge       near ptr M00_L05
+M00_L11:
        cmp       r8d,[rax+8]
-       jae       short M00_L13
+       jae       short M00_L12
        mov       r9d,r8d
        movzx     r9d,byte ptr [rax+r9+10]
        add       r10,r9
-       jo        short M00_L14
+       jo        short M00_L13
        add       r8d,1
-       jo        short M00_L14
-       jmp       near ptr M00_L03
-M00_L13:
+       jo        short M00_L13
+       jmp       near ptr M00_L04
+M00_L12:
        call      CORINFO_HELP_RNGCHKFAIL
        int       3
-M00_L14:
+M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
-; Total bytes of code 682
+; Total bytes of code 685
 ; System.String.Concat(System.String, System.String)
        push      r15
        push      r14
        push      r13
        push      rdi
        push      rsi
        push      rbp
        push      rbx
        sub       rsp,20
        mov       rbx,rcx
        mov       rsi,rdx
        test      rbx,rbx
        je        near ptr M01_L01
        mov       edi,[rbx+8]
        test      edi,edi
        je        near ptr M01_L01
        test      rsi,rsi
        je        short M01_L00
        mov       ebp,[rsi+8]
        test      ebp,ebp
        je        short M01_L00
        mov       r14d,edi
        lea       edx,[r14+rbp]
        test      edx,edx
        jl        near ptr M01_L04
        movsxd    rdx,edx
        mov       rcx,offset MT_System.String
        call      00007FFBF5BB4D30
        mov       r15,rax
        cmp       [r15],r15b
        lea       r13,[r15+0C]
        mov       rcx,r13
        mov       r8d,edi
        add       r8,r8
        lea       rdx,[rbx+0C]
-       call      qword ptr [7FFB95F05818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F25818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       ecx,r14d
        lea       rcx,[r13+rcx*2]
        mov       r8d,ebp
        add       r8,r8
        lea       rdx,[rsi+0C]
-       call      qword ptr [7FFB95F05818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F25818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       rax,r15
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        test      rsi,rsi
        je        short M01_L02
        mov       ebp,[rsi+8]
        test      ebp,ebp
        sete      al
        movzx     eax,al
        test      eax,eax
        je        short M01_L03
 M01_L02:
-       mov       rax,223E42D0008
+       mov       rax,3010E110008
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        mov       rax,rsi
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
 M01_L04:
-       call      qword ptr [7FFB965D6178]
+       call      qword ptr [7FFB965F6148]
        int       3
 ; Total bytes of code 244
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum()
        push      rsi
        push      rbx
        sub       rsp,28
        mov       rax,[rcx+1A8]
        test      rax,rax
-       je        near ptr M00_L05
+       je        near ptr M00_L06
        mov       edx,[rax+8]
        xor       r8d,r8d
        xor       r10d,r10d
        cmp       edx,20
-       jl        near ptr M00_L09
+       jl        near ptr M00_L08
        vxorps    ymm0,ymm0,ymm0
        vxorps    ymm1,ymm1,ymm1
        lea       r10,[rax+10]
        cmp       edx,100
-       jge       near ptr M00_L06
-M00_L00:
+       jl        near ptr M00_L02
+       vxorps    ymm2,ymm2,ymm2
+       vxorps    ymm3,ymm3,ymm3
+       vxorps    ymm4,ymm4,ymm4
        mov       r9d,edx
-       sub       r9d,20
-       jo        near ptr M00_L14
-       cmp       r8d,r9d
-       jg        short M00_L02
-M00_L01:
+       sub       r9d,80
+       jo        near ptr M00_L13
+       test      r9d,r9d
+       jl        near ptr M00_L01
+M00_L00:
        test      r8d,r8d
-       jl        near ptr M00_L14
+       jl        near ptr M00_L13
        mov       r11d,r8d
-       vmovups   ymm2,[r10+r11]
-       vpsadbw   ymm2,ymm2,ymm1
-       vpaddq    ymm0,ymm2,ymm0
-       add       r8d,20
-       jo        near ptr M00_L14
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm0,ymm5,ymm0
+       mov       r11d,r8d
+       add       r11d,20
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm2,ymm5,ymm2
+       mov       r11d,r8d
+       add       r11d,40
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm3,ymm5,ymm3
+       mov       r11d,r8d
+       add       r11d,60
+       jo        near ptr M00_L13
+       test      r11d,r11d
+       jl        near ptr M00_L13
+       vmovups   ymm5,[r10+r11]
+       vpsadbw   ymm5,ymm5,ymm1
+       vpaddq    ymm4,ymm5,ymm4
+       add       r8d,80
+       jo        near ptr M00_L13
        cmp       r8d,r9d
-       jle       short M00_L01
+       jle       near ptr M00_L00
+M00_L01:
+       vpaddq    ymm0,ymm0,ymm2
+       vpaddq    ymm2,ymm3,ymm4
+       vpaddq    ymm0,ymm2,ymm0
 M00_L02:
+       mov       r9d,edx
+       sub       r9d,20
+       jo        near ptr M00_L13
+M00_L03:
+       cmp       r8d,r9d
+       jle       near ptr M00_L07
        vmovaps   ymm1,ymm0
        vextracti128 xmm0,ymm0,1
        vpaddq    xmm0,xmm0,xmm1
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     r10,xmm0
        test      r10,r10
-       jl        near ptr M00_L14
-M00_L03:
-       cmp       r8d,edx
-       jl        near ptr M00_L12
+       jl        near ptr M00_L13
 M00_L04:
+       cmp       r8d,edx
+       jl        near ptr M00_L11
+M00_L05:
        mov       rax,[rcx+90]
        mov       [rax+18],r10
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
-M00_L05:
-       call      qword ptr [7FFB964BF150]
+M00_L06:
+       call      qword ptr [7FFB964CECE8]
        mov       ecx,3
-       mov       rdx,7FFB96300D98
-       call      qword ptr [7FFB96127798]
+       mov       rdx,7FFB96310D98
+       call      qword ptr [7FFB96137798]
        mov       rbx,rax
        mov       ecx,1AD3
-       mov       rdx,7FFB961E4F28
-       call      qword ptr [7FFB96127798]
+       mov       rdx,7FFB961F4F28
+       call      qword ptr [7FFB96137798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F07840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
-       mov       rdx,7FFB96300D98
-       call      qword ptr [7FFB96127798]
+       mov       rdx,7FFB96310D98
+       call      qword ptr [7FFB96137798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F07840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
-       call      qword ptr [7FFB965D70C0]
+       call      qword ptr [7FFB965E7090]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFB965D6340]
+       call      qword ptr [7FFB965E6310]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
-M00_L06:
-       vxorps    ymm2,ymm2,ymm2
-       vxorps    ymm3,ymm3,ymm3
-       vxorps    ymm4,ymm4,ymm4
-       jmp       near ptr M00_L08
 M00_L07:
        test      r8d,r8d
-       jl        near ptr M00_L14
-       mov       r9d,r8d
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm0,ymm5,ymm0
-       mov       r9d,r8d
-       add       r9d,20
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm2,ymm5,ymm2
-       mov       r9d,r8d
-       add       r9d,40
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm3,ymm5,ymm3
-       mov       r9d,r8d
-       add       r9d,60
-       jo        near ptr M00_L14
-       test      r9d,r9d
-       jl        near ptr M00_L14
-       vmovups   ymm5,[r10+r9]
-       vpsadbw   ymm5,ymm5,ymm1
-       vpaddq    ymm4,ymm5,ymm4
-       add       r8d,80
-       jo        near ptr M00_L14
-M00_L08:
-       mov       r9d,edx
-       sub       r9d,80
-       jo        near ptr M00_L14
-       cmp       r8d,r9d
-       jle       near ptr M00_L07
-       vpaddq    ymm0,ymm0,ymm2
-       vpaddq    ymm2,ymm3,ymm4
+       jl        near ptr M00_L13
+       mov       r11d,r8d
+       vmovups   ymm2,[r10+r11]
+       vpsadbw   ymm2,ymm2,ymm1
        vpaddq    ymm0,ymm2,ymm0
-       jmp       near ptr M00_L00
-M00_L09:
+       add       r8d,20
+       jo        near ptr M00_L13
+       jmp       near ptr M00_L03
+M00_L08:
        cmp       edx,10
-       jl        near ptr M00_L03
+       jl        near ptr M00_L04
        vxorps    xmm0,xmm0,xmm0
        lea       r10,[rax+10]
-       jmp       short M00_L11
-M00_L10:
+       jmp       short M00_L10
+M00_L09:
        test      r8d,r8d
-       jl        short M00_L14
+       jl        short M00_L13
        mov       r9d,r8d
        vmovups   xmm1,[r10+r9]
        vxorps    xmm2,xmm2,xmm2
        vpsadbw   xmm1,xmm1,xmm2
        vpaddq    xmm0,xmm1,xmm0
        add       r8d,10
-       jo        short M00_L14
-M00_L11:
+       jo        short M00_L13
+M00_L10:
        mov       r9d,edx
        sub       r9d,10
-       jo        short M00_L14
+       jo        short M00_L13
        cmp       r8d,r9d
-       jle       short M00_L10
+       jle       short M00_L09
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     r10,xmm0
        test      r10,r10
-       jl        short M00_L14
+       jl        short M00_L13
        cmp       r8d,edx
-       jge       near ptr M00_L04
-M00_L12:
+       jge       near ptr M00_L05
+M00_L11:
        cmp       r8d,[rax+8]
-       jae       short M00_L13
+       jae       short M00_L12
        mov       r9d,r8d
        movzx     r9d,byte ptr [rax+r9+10]
        add       r10,r9
-       jo        short M00_L14
+       jo        short M00_L13
        add       r8d,1
-       jo        short M00_L14
-       jmp       near ptr M00_L03
-M00_L13:
+       jo        short M00_L13
+       jmp       near ptr M00_L04
+M00_L12:
        call      CORINFO_HELP_RNGCHKFAIL
        int       3
-M00_L14:
+M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
-; Total bytes of code 682
+; Total bytes of code 685
 ; System.String.Concat(System.String, System.String)
        push      r15
        push      r14
        push      r13
        push      rdi
        push      rsi
        push      rbp
        push      rbx
        sub       rsp,20
        mov       rbx,rcx
        mov       rsi,rdx
        test      rbx,rbx
        je        near ptr M01_L01
        mov       edi,[rbx+8]
        test      edi,edi
        je        near ptr M01_L01
        test      rsi,rsi
        je        short M01_L00
        mov       ebp,[rsi+8]
        test      ebp,ebp
        je        short M01_L00
        mov       r14d,edi
        lea       edx,[r14+rbp]
        test      edx,edx
        jl        near ptr M01_L04
        movsxd    rdx,edx
        mov       rcx,offset MT_System.String
        call      00007FFBF5BB4D30
        mov       r15,rax
        cmp       [r15],r15b
        lea       r13,[r15+0C]
        mov       rcx,r13
        mov       r8d,edi
        add       r8,r8
        lea       rdx,[rbx+0C]
-       call      qword ptr [7FFB95F05818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       ecx,r14d
        lea       rcx,[r13+rcx*2]
        mov       r8d,ebp
        add       r8,r8
        lea       rdx,[rsi+0C]
-       call      qword ptr [7FFB95F05818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       rax,r15
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        test      rsi,rsi
        je        short M01_L02
        mov       ebp,[rsi+8]
        test      ebp,ebp
        sete      al
        movzx     eax,al
        test      eax,eax
        je        short M01_L03
 M01_L02:
-       mov       rax,223E42D0008
+       mov       rax,2B128E40008
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        mov       rax,rsi
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
 M01_L04:
-       call      qword ptr [7FFB965D6178]
+       call      qword ptr [7FFB965E6148]
        int       3
 ; Total bytes of code 244
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
mov       rax,[rcx+90]
        mov       [rax+18],r10
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M00_L06:
-       call      qword ptr [7FFB964CE898]
+       call      qword ptr [7FFB964FF150]
        mov       ecx,3
-       mov       rdx,7FFB96310D98
-       call      qword ptr [7FFB96137798]
+       mov       rdx,7FFB96340D98
+       call      qword ptr [7FFB96167798]
        mov       rbx,rax
        mov       ecx,1AD3
-       mov       rdx,7FFB961F4F28
-       call      qword ptr [7FFB96137798]
+       mov       rdx,7FFB96224F28
+       call      qword ptr [7FFB96167798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F47840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
-       mov       rdx,7FFB96310D98
-       call      qword ptr [7FFB96137798]
+       mov       rdx,7FFB96340D98
+       call      qword ptr [7FFB96167798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F47840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
-       call      qword ptr [7FFB965E6A48]
+       call      qword ptr [7FFB96617090]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFB965E5BC0]
+       call      qword ptr [7FFB966161F0]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
        call      CORINFO_HELP_RNGCHKFAIL
        int       3
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
 ; Total bytes of code 685
 ; System.String.Concat(System.String, System.String)
        push      r15
        push      r14
        push      r13
        push      rdi
        push      rsi
        push      rbp
        push      rbx
        sub       rsp,20
        mov       rbx,rcx
        mov       rsi,rdx
        test      rbx,rbx
        je        near ptr M01_L01
        mov       edi,[rbx+8]
        test      edi,edi
        je        near ptr M01_L01
        test      rsi,rsi
        je        short M01_L00
        mov       ebp,[rsi+8]
        test      ebp,ebp
        je        short M01_L00
        mov       r14d,edi
        lea       edx,[r14+rbp]
        test      edx,edx
        jl        near ptr M01_L04
        movsxd    rdx,edx
        mov       rcx,offset MT_System.String
        call      00007FFBF5BB4D30
        mov       r15,rax
        cmp       [r15],r15b
        lea       r13,[r15+0C]
        mov       rcx,r13
        mov       r8d,edi
        add       r8,r8
        lea       rdx,[rbx+0C]
-       call      qword ptr [7FFB95F15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F45818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       ecx,r14d
        lea       rcx,[r13+rcx*2]
        mov       r8d,ebp
        add       r8,r8
        lea       rdx,[rsi+0C]
-       call      qword ptr [7FFB95F15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F45818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       rax,r15
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        test      rsi,rsi
        je        short M01_L02
        mov       ebp,[rsi+8]
        test      ebp,ebp
        sete      al
        movzx     eax,al
        test      eax,eax
        je        short M01_L03
 M01_L02:
-       mov       rax,224588C0008
+       mov       rax,209C24E0008
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        mov       rax,rsi
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
 M01_L04:
-       call      qword ptr [7FFB965E5B18]
+       call      qword ptr [7FFB96616148]
        int       3
 ; Total bytes of code 244
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
mov       rax,[rcx+90]
        mov       [rax+18],r10
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M00_L06:
-       call      qword ptr [7FFB964CE898]
+       call      qword ptr [7FFB964CECE8]
        mov       ecx,3
        mov       rdx,7FFB96310D98
        call      qword ptr [7FFB96137798]
        mov       rbx,rax
        mov       ecx,1AD3
        mov       rdx,7FFB961F4F28
        call      qword ptr [7FFB96137798]
        mov       rdx,rax
        mov       rcx,rbx
        call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
        mov       rdx,7FFB96310D98
        call      qword ptr [7FFB96137798]
        mov       rdx,rax
        mov       rcx,rbx
        call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
-       call      qword ptr [7FFB965E6A48]
+       call      qword ptr [7FFB965E6F28]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFB965E5BC0]
+       call      qword ptr [7FFB965E61C0]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
        test      rsi,rsi
        je        short M01_L02
        mov       ebp,[rsi+8]
        test      ebp,ebp
        sete      al
        movzx     eax,al
        test      eax,eax
        je        short M01_L03
 M01_L02:
-       mov       rax,224588C0008
+       mov       rax,26FEBA40008
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        mov       rax,rsi
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
 M01_L04:
-       call      qword ptr [7FFB965E5B18]
+       call      qword ptr [7FFB965E6130]
        int       3
 ; Total bytes of code 244
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
mov       rax,[rcx+90]
        mov       [rax+18],r10
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M00_L06:
-       call      qword ptr [7FFB964CE898]
+       call      qword ptr [7FFB964FF150]
        mov       ecx,3
-       mov       rdx,7FFB96310D98
-       call      qword ptr [7FFB96137798]
+       mov       rdx,7FFB96340D98
+       call      qword ptr [7FFB96167798]
        mov       rbx,rax
        mov       ecx,1AD3
-       mov       rdx,7FFB961F4F28
-       call      qword ptr [7FFB96137798]
+       mov       rdx,7FFB96224F28
+       call      qword ptr [7FFB96167798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F47840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
-       mov       rdx,7FFB96310D98
-       call      qword ptr [7FFB96137798]
+       mov       rdx,7FFB96340D98
+       call      qword ptr [7FFB96167798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F47840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
-       call      qword ptr [7FFB965E6A48]
+       call      qword ptr [7FFB96617090]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFB965E5BC0]
+       call      qword ptr [7FFB96616310]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
        call      CORINFO_HELP_RNGCHKFAIL
        int       3
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
 ; Total bytes of code 685
 ; System.String.Concat(System.String, System.String)
        push      r15
        push      r14
        push      r13
        push      rdi
        push      rsi
        push      rbp
        push      rbx
        sub       rsp,20
        mov       rbx,rcx
        mov       rsi,rdx
        test      rbx,rbx
        je        near ptr M01_L01
        mov       edi,[rbx+8]
        test      edi,edi
        je        near ptr M01_L01
        test      rsi,rsi
        je        short M01_L00
        mov       ebp,[rsi+8]
        test      ebp,ebp
        je        short M01_L00
        mov       r14d,edi
        lea       edx,[r14+rbp]
        test      edx,edx
        jl        near ptr M01_L04
        movsxd    rdx,edx
        mov       rcx,offset MT_System.String
        call      00007FFBF5BB4D30
        mov       r15,rax
        cmp       [r15],r15b
        lea       r13,[r15+0C]
        mov       rcx,r13
        mov       r8d,edi
        add       r8,r8
        lea       rdx,[rbx+0C]
-       call      qword ptr [7FFB95F15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F45818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       ecx,r14d
        lea       rcx,[r13+rcx*2]
        mov       r8d,ebp
        add       r8,r8
        lea       rdx,[rsi+0C]
-       call      qword ptr [7FFB95F15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F45818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       rax,r15
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        test      rsi,rsi
        je        short M01_L02
        mov       ebp,[rsi+8]
        test      ebp,ebp
        sete      al
        movzx     eax,al
        test      eax,eax
        je        short M01_L03
 M01_L02:
-       mov       rax,224588C0008
+       mov       rax,23527A80008
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        mov       rax,rsi
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
 M01_L04:
-       call      qword ptr [7FFB965E5B18]
+       call      qword ptr [7FFB96616160]
        int       3
 ; Total bytes of code 244
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
mov       rax,[rcx+90]
        mov       [rax+18],r10
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M00_L06:
-       call      qword ptr [7FFB964CE898]
+       call      qword ptr [7FFB964DF150]
        mov       ecx,3
-       mov       rdx,7FFB96310D98
-       call      qword ptr [7FFB96137798]
+       mov       rdx,7FFB96320D98
+       call      qword ptr [7FFB96147798]
        mov       rbx,rax
        mov       ecx,1AD3
-       mov       rdx,7FFB961F4F28
-       call      qword ptr [7FFB96137798]
+       mov       rdx,7FFB96204F28
+       call      qword ptr [7FFB96147798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F27840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
-       mov       rdx,7FFB96310D98
-       call      qword ptr [7FFB96137798]
+       mov       rdx,7FFB96320D98
+       call      qword ptr [7FFB96147798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F27840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
-       call      qword ptr [7FFB965E6A48]
+       call      qword ptr [7FFB965F6F40]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFB965E5BC0]
+       call      qword ptr [7FFB965F6250]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
        call      CORINFO_HELP_RNGCHKFAIL
        int       3
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
 ; Total bytes of code 685
 ; System.String.Concat(System.String, System.String)
        push      r15
        push      r14
        push      r13
        push      rdi
        push      rsi
        push      rbp
        push      rbx
        sub       rsp,20
        mov       rbx,rcx
        mov       rsi,rdx
        test      rbx,rbx
        je        near ptr M01_L01
        mov       edi,[rbx+8]
        test      edi,edi
        je        near ptr M01_L01
        test      rsi,rsi
        je        short M01_L00
        mov       ebp,[rsi+8]
        test      ebp,ebp
        je        short M01_L00
        mov       r14d,edi
        lea       edx,[r14+rbp]
        test      edx,edx
        jl        near ptr M01_L04
        movsxd    rdx,edx
        mov       rcx,offset MT_System.String
        call      00007FFBF5BB4D30
        mov       r15,rax
        cmp       [r15],r15b
        lea       r13,[r15+0C]
        mov       rcx,r13
        mov       r8d,edi
        add       r8,r8
        lea       rdx,[rbx+0C]
-       call      qword ptr [7FFB95F15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F25818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       ecx,r14d
        lea       rcx,[r13+rcx*2]
        mov       r8d,ebp
        add       r8,r8
        lea       rdx,[rsi+0C]
-       call      qword ptr [7FFB95F15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F25818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       rax,r15
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        test      rsi,rsi
        je        short M01_L02
        mov       ebp,[rsi+8]
        test      ebp,ebp
        sete      al
        movzx     eax,al
        test      eax,eax
        je        short M01_L03
 M01_L02:
-       mov       rax,224588C0008
+       mov       rax,3010E110008
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        mov       rax,rsi
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
 M01_L04:
-       call      qword ptr [7FFB965E5B18]
+       call      qword ptr [7FFB965F6148]
        int       3
 ; Total bytes of code 244
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
mov       rax,[rcx+90]
        mov       [rax+18],r10
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M00_L06:
-       call      qword ptr [7FFB964CE898]
+       call      qword ptr [7FFB964CECE8]
        mov       ecx,3
        mov       rdx,7FFB96310D98
        call      qword ptr [7FFB96137798]
        mov       rbx,rax
        mov       ecx,1AD3
        mov       rdx,7FFB961F4F28
        call      qword ptr [7FFB96137798]
        mov       rdx,rax
        mov       rcx,rbx
        call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
        mov       rdx,7FFB96310D98
        call      qword ptr [7FFB96137798]
        mov       rdx,rax
        mov       rcx,rbx
        call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
-       call      qword ptr [7FFB965E6A48]
+       call      qword ptr [7FFB965E7090]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFB965E5BC0]
+       call      qword ptr [7FFB965E6310]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
        test      rsi,rsi
        je        short M01_L02
        mov       ebp,[rsi+8]
        test      ebp,ebp
        sete      al
        movzx     eax,al
        test      eax,eax
        je        short M01_L03
 M01_L02:
-       mov       rax,224588C0008
+       mov       rax,2B128E40008
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        mov       rax,rsi
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
 M01_L04:
-       call      qword ptr [7FFB965E5B18]
+       call      qword ptr [7FFB965E6148]
        int       3
 ; Total bytes of code 244
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
mov       rax,[rcx+90]
        mov       [rax+18],r10
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M00_L06:
-       call      qword ptr [7FFB964FF150]
+       call      qword ptr [7FFB964CECE8]
        mov       ecx,3
-       mov       rdx,7FFB96340D98
-       call      qword ptr [7FFB96167798]
+       mov       rdx,7FFB96310D98
+       call      qword ptr [7FFB96137798]
        mov       rbx,rax
        mov       ecx,1AD3
-       mov       rdx,7FFB96224F28
-       call      qword ptr [7FFB96167798]
+       mov       rdx,7FFB961F4F28
+       call      qword ptr [7FFB96137798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F47840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
-       mov       rdx,7FFB96340D98
-       call      qword ptr [7FFB96167798]
+       mov       rdx,7FFB96310D98
+       call      qword ptr [7FFB96137798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F47840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
-       call      qword ptr [7FFB96617090]
+       call      qword ptr [7FFB965E6F28]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFB966161F0]
+       call      qword ptr [7FFB965E61C0]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
        call      CORINFO_HELP_RNGCHKFAIL
        int       3
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
 ; Total bytes of code 685
 ; System.String.Concat(System.String, System.String)
        push      r15
        push      r14
        push      r13
        push      rdi
        push      rsi
        push      rbp
        push      rbx
        sub       rsp,20
        mov       rbx,rcx
        mov       rsi,rdx
        test      rbx,rbx
        je        near ptr M01_L01
        mov       edi,[rbx+8]
        test      edi,edi
        je        near ptr M01_L01
        test      rsi,rsi
        je        short M01_L00
        mov       ebp,[rsi+8]
        test      ebp,ebp
        je        short M01_L00
        mov       r14d,edi
        lea       edx,[r14+rbp]
        test      edx,edx
        jl        near ptr M01_L04
        movsxd    rdx,edx
        mov       rcx,offset MT_System.String
        call      00007FFBF5BB4D30
        mov       r15,rax
        cmp       [r15],r15b
        lea       r13,[r15+0C]
        mov       rcx,r13
        mov       r8d,edi
        add       r8,r8
        lea       rdx,[rbx+0C]
-       call      qword ptr [7FFB95F45818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       ecx,r14d
        lea       rcx,[r13+rcx*2]
        mov       r8d,ebp
        add       r8,r8
        lea       rdx,[rsi+0C]
-       call      qword ptr [7FFB95F45818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       rax,r15
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        test      rsi,rsi
        je        short M01_L02
        mov       ebp,[rsi+8]
        test      ebp,ebp
        sete      al
        movzx     eax,al
        test      eax,eax
        je        short M01_L03
 M01_L02:
-       mov       rax,209C24E0008
+       mov       rax,26FEBA40008
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        mov       rax,rsi
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
 M01_L04:
-       call      qword ptr [7FFB96616148]
+       call      qword ptr [7FFB965E6130]
        int       3
 ; Total bytes of code 244
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
mov       rax,[rcx+90]
        mov       [rax+18],r10
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M00_L06:
        call      qword ptr [7FFB964FF150]
        mov       ecx,3
        mov       rdx,7FFB96340D98
        call      qword ptr [7FFB96167798]
        mov       rbx,rax
        mov       ecx,1AD3
        mov       rdx,7FFB96224F28
        call      qword ptr [7FFB96167798]
        mov       rdx,rax
        mov       rcx,rbx
        call      qword ptr [7FFB95F47840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
        mov       rdx,7FFB96340D98
        call      qword ptr [7FFB96167798]
        mov       rdx,rax
        mov       rcx,rbx
        call      qword ptr [7FFB95F47840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
        call      qword ptr [7FFB96617090]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFB966161F0]
+       call      qword ptr [7FFB96616310]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
        test      rsi,rsi
        je        short M01_L02
        mov       ebp,[rsi+8]
        test      ebp,ebp
        sete      al
        movzx     eax,al
        test      eax,eax
        je        short M01_L03
 M01_L02:
-       mov       rax,209C24E0008
+       mov       rax,23527A80008
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        mov       rax,rsi
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
 M01_L04:
-       call      qword ptr [7FFB96616148]
+       call      qword ptr [7FFB96616160]
        int       3
 ; Total bytes of code 244
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
mov       rax,[rcx+90]
        mov       [rax+18],r10
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M00_L06:
-       call      qword ptr [7FFB964FF150]
+       call      qword ptr [7FFB964DF150]
        mov       ecx,3
-       mov       rdx,7FFB96340D98
-       call      qword ptr [7FFB96167798]
+       mov       rdx,7FFB96320D98
+       call      qword ptr [7FFB96147798]
        mov       rbx,rax
        mov       ecx,1AD3
-       mov       rdx,7FFB96224F28
-       call      qword ptr [7FFB96167798]
+       mov       rdx,7FFB96204F28
+       call      qword ptr [7FFB96147798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F47840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F27840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
-       mov       rdx,7FFB96340D98
-       call      qword ptr [7FFB96167798]
+       mov       rdx,7FFB96320D98
+       call      qword ptr [7FFB96147798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F47840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F27840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
-       call      qword ptr [7FFB96617090]
+       call      qword ptr [7FFB965F6F40]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFB966161F0]
+       call      qword ptr [7FFB965F6250]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
        call      CORINFO_HELP_RNGCHKFAIL
        int       3
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
 ; Total bytes of code 685
 ; System.String.Concat(System.String, System.String)
        push      r15
        push      r14
        push      r13
        push      rdi
        push      rsi
        push      rbp
        push      rbx
        sub       rsp,20
        mov       rbx,rcx
        mov       rsi,rdx
        test      rbx,rbx
        je        near ptr M01_L01
        mov       edi,[rbx+8]
        test      edi,edi
        je        near ptr M01_L01
        test      rsi,rsi
        je        short M01_L00
        mov       ebp,[rsi+8]
        test      ebp,ebp
        je        short M01_L00
        mov       r14d,edi
        lea       edx,[r14+rbp]
        test      edx,edx
        jl        near ptr M01_L04
        movsxd    rdx,edx
        mov       rcx,offset MT_System.String
        call      00007FFBF5BB4D30
        mov       r15,rax
        cmp       [r15],r15b
        lea       r13,[r15+0C]
        mov       rcx,r13
        mov       r8d,edi
        add       r8,r8
        lea       rdx,[rbx+0C]
-       call      qword ptr [7FFB95F45818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F25818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       ecx,r14d
        lea       rcx,[r13+rcx*2]
        mov       r8d,ebp
        add       r8,r8
        lea       rdx,[rsi+0C]
-       call      qword ptr [7FFB95F45818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F25818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       rax,r15
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        test      rsi,rsi
        je        short M01_L02
        mov       ebp,[rsi+8]
        test      ebp,ebp
        sete      al
        movzx     eax,al
        test      eax,eax
        je        short M01_L03
 M01_L02:
-       mov       rax,209C24E0008
+       mov       rax,3010E110008
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        mov       rax,rsi
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
 M01_L04:
-       call      qword ptr [7FFB96616148]
+       call      qword ptr [7FFB965F6148]
        int       3
 ; Total bytes of code 244
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
mov       rax,[rcx+90]
        mov       [rax+18],r10
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M00_L06:
-       call      qword ptr [7FFB964FF150]
+       call      qword ptr [7FFB964CECE8]
        mov       ecx,3
-       mov       rdx,7FFB96340D98
-       call      qword ptr [7FFB96167798]
+       mov       rdx,7FFB96310D98
+       call      qword ptr [7FFB96137798]
        mov       rbx,rax
        mov       ecx,1AD3
-       mov       rdx,7FFB96224F28
-       call      qword ptr [7FFB96167798]
+       mov       rdx,7FFB961F4F28
+       call      qword ptr [7FFB96137798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F47840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
-       mov       rdx,7FFB96340D98
-       call      qword ptr [7FFB96167798]
+       mov       rdx,7FFB96310D98
+       call      qword ptr [7FFB96137798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F47840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
-       call      qword ptr [7FFB96617090]
+       call      qword ptr [7FFB965E7090]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFB966161F0]
+       call      qword ptr [7FFB965E6310]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
        call      CORINFO_HELP_RNGCHKFAIL
        int       3
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
 ; Total bytes of code 685
 ; System.String.Concat(System.String, System.String)
        push      r15
        push      r14
        push      r13
        push      rdi
        push      rsi
        push      rbp
        push      rbx
        sub       rsp,20
        mov       rbx,rcx
        mov       rsi,rdx
        test      rbx,rbx
        je        near ptr M01_L01
        mov       edi,[rbx+8]
        test      edi,edi
        je        near ptr M01_L01
        test      rsi,rsi
        je        short M01_L00
        mov       ebp,[rsi+8]
        test      ebp,ebp
        je        short M01_L00
        mov       r14d,edi
        lea       edx,[r14+rbp]
        test      edx,edx
        jl        near ptr M01_L04
        movsxd    rdx,edx
        mov       rcx,offset MT_System.String
        call      00007FFBF5BB4D30
        mov       r15,rax
        cmp       [r15],r15b
        lea       r13,[r15+0C]
        mov       rcx,r13
        mov       r8d,edi
        add       r8,r8
        lea       rdx,[rbx+0C]
-       call      qword ptr [7FFB95F45818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       ecx,r14d
        lea       rcx,[r13+rcx*2]
        mov       r8d,ebp
        add       r8,r8
        lea       rdx,[rsi+0C]
-       call      qword ptr [7FFB95F45818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       rax,r15
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        test      rsi,rsi
        je        short M01_L02
        mov       ebp,[rsi+8]
        test      ebp,ebp
        sete      al
        movzx     eax,al
        test      eax,eax
        je        short M01_L03
 M01_L02:
-       mov       rax,209C24E0008
+       mov       rax,2B128E40008
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        mov       rax,rsi
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
 M01_L04:
-       call      qword ptr [7FFB96616148]
+       call      qword ptr [7FFB965E6148]
        int       3
 ; Total bytes of code 244
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
mov       rax,[rcx+90]
        mov       [rax+18],r10
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M00_L06:
-       call      qword ptr [7FFB964CECE8]
+       call      qword ptr [7FFB964FF150]
        mov       ecx,3
-       mov       rdx,7FFB96310D98
-       call      qword ptr [7FFB96137798]
+       mov       rdx,7FFB96340D98
+       call      qword ptr [7FFB96167798]
        mov       rbx,rax
        mov       ecx,1AD3
-       mov       rdx,7FFB961F4F28
-       call      qword ptr [7FFB96137798]
+       mov       rdx,7FFB96224F28
+       call      qword ptr [7FFB96167798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F47840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
-       mov       rdx,7FFB96310D98
-       call      qword ptr [7FFB96137798]
+       mov       rdx,7FFB96340D98
+       call      qword ptr [7FFB96167798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F47840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
-       call      qword ptr [7FFB965E6F28]
+       call      qword ptr [7FFB96617090]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFB965E61C0]
+       call      qword ptr [7FFB96616310]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
        call      CORINFO_HELP_RNGCHKFAIL
        int       3
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
 ; Total bytes of code 685
 ; System.String.Concat(System.String, System.String)
        push      r15
        push      r14
        push      r13
        push      rdi
        push      rsi
        push      rbp
        push      rbx
        sub       rsp,20
        mov       rbx,rcx
        mov       rsi,rdx
        test      rbx,rbx
        je        near ptr M01_L01
        mov       edi,[rbx+8]
        test      edi,edi
        je        near ptr M01_L01
        test      rsi,rsi
        je        short M01_L00
        mov       ebp,[rsi+8]
        test      ebp,ebp
        je        short M01_L00
        mov       r14d,edi
        lea       edx,[r14+rbp]
        test      edx,edx
        jl        near ptr M01_L04
        movsxd    rdx,edx
        mov       rcx,offset MT_System.String
        call      00007FFBF5BB4D30
        mov       r15,rax
        cmp       [r15],r15b
        lea       r13,[r15+0C]
        mov       rcx,r13
        mov       r8d,edi
        add       r8,r8
        lea       rdx,[rbx+0C]
-       call      qword ptr [7FFB95F15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F45818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       ecx,r14d
        lea       rcx,[r13+rcx*2]
        mov       r8d,ebp
        add       r8,r8
        lea       rdx,[rsi+0C]
-       call      qword ptr [7FFB95F15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F45818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       rax,r15
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        test      rsi,rsi
        je        short M01_L02
        mov       ebp,[rsi+8]
        test      ebp,ebp
        sete      al
        movzx     eax,al
        test      eax,eax
        je        short M01_L03
 M01_L02:
-       mov       rax,26FEBA40008
+       mov       rax,23527A80008
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        mov       rax,rsi
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
 M01_L04:
-       call      qword ptr [7FFB965E6130]
+       call      qword ptr [7FFB96616160]
        int       3
 ; Total bytes of code 244
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
mov       rax,[rcx+90]
        mov       [rax+18],r10
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M00_L06:
-       call      qword ptr [7FFB964CECE8]
+       call      qword ptr [7FFB964DF150]
        mov       ecx,3
-       mov       rdx,7FFB96310D98
-       call      qword ptr [7FFB96137798]
+       mov       rdx,7FFB96320D98
+       call      qword ptr [7FFB96147798]
        mov       rbx,rax
        mov       ecx,1AD3
-       mov       rdx,7FFB961F4F28
-       call      qword ptr [7FFB96137798]
+       mov       rdx,7FFB96204F28
+       call      qword ptr [7FFB96147798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F27840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
-       mov       rdx,7FFB96310D98
-       call      qword ptr [7FFB96137798]
+       mov       rdx,7FFB96320D98
+       call      qword ptr [7FFB96147798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F27840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
-       call      qword ptr [7FFB965E6F28]
+       call      qword ptr [7FFB965F6F40]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFB965E61C0]
+       call      qword ptr [7FFB965F6250]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
        call      CORINFO_HELP_RNGCHKFAIL
        int       3
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
 ; Total bytes of code 685
 ; System.String.Concat(System.String, System.String)
        push      r15
        push      r14
        push      r13
        push      rdi
        push      rsi
        push      rbp
        push      rbx
        sub       rsp,20
        mov       rbx,rcx
        mov       rsi,rdx
        test      rbx,rbx
        je        near ptr M01_L01
        mov       edi,[rbx+8]
        test      edi,edi
        je        near ptr M01_L01
        test      rsi,rsi
        je        short M01_L00
        mov       ebp,[rsi+8]
        test      ebp,ebp
        je        short M01_L00
        mov       r14d,edi
        lea       edx,[r14+rbp]
        test      edx,edx
        jl        near ptr M01_L04
        movsxd    rdx,edx
        mov       rcx,offset MT_System.String
        call      00007FFBF5BB4D30
        mov       r15,rax
        cmp       [r15],r15b
        lea       r13,[r15+0C]
        mov       rcx,r13
        mov       r8d,edi
        add       r8,r8
        lea       rdx,[rbx+0C]
-       call      qword ptr [7FFB95F15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F25818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       ecx,r14d
        lea       rcx,[r13+rcx*2]
        mov       r8d,ebp
        add       r8,r8
        lea       rdx,[rsi+0C]
-       call      qword ptr [7FFB95F15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F25818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       rax,r15
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        test      rsi,rsi
        je        short M01_L02
        mov       ebp,[rsi+8]
        test      ebp,ebp
        sete      al
        movzx     eax,al
        test      eax,eax
        je        short M01_L03
 M01_L02:
-       mov       rax,26FEBA40008
+       mov       rax,3010E110008
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        mov       rax,rsi
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
 M01_L04:
-       call      qword ptr [7FFB965E6130]
+       call      qword ptr [7FFB965F6148]
        int       3
 ; Total bytes of code 244
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
mov       rax,[rcx+90]
        mov       [rax+18],r10
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M00_L06:
        call      qword ptr [7FFB964CECE8]
        mov       ecx,3
        mov       rdx,7FFB96310D98
        call      qword ptr [7FFB96137798]
        mov       rbx,rax
        mov       ecx,1AD3
        mov       rdx,7FFB961F4F28
        call      qword ptr [7FFB96137798]
        mov       rdx,rax
        mov       rcx,rbx
        call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
        mov       rdx,7FFB96310D98
        call      qword ptr [7FFB96137798]
        mov       rdx,rax
        mov       rcx,rbx
        call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
-       call      qword ptr [7FFB965E6F28]
+       call      qword ptr [7FFB965E7090]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFB965E61C0]
+       call      qword ptr [7FFB965E6310]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
        test      rsi,rsi
        je        short M01_L02
        mov       ebp,[rsi+8]
        test      ebp,ebp
        sete      al
        movzx     eax,al
        test      eax,eax
        je        short M01_L03
 M01_L02:
-       mov       rax,26FEBA40008
+       mov       rax,2B128E40008
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        mov       rax,rsi
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
 M01_L04:
-       call      qword ptr [7FFB965E6130]
+       call      qword ptr [7FFB965E6148]
        int       3
 ; Total bytes of code 244
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
mov       rax,[rcx+90]
        mov       [rax+18],r10
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M00_L06:
-       call      qword ptr [7FFB964FF150]
+       call      qword ptr [7FFB964DF150]
        mov       ecx,3
-       mov       rdx,7FFB96340D98
-       call      qword ptr [7FFB96167798]
+       mov       rdx,7FFB96320D98
+       call      qword ptr [7FFB96147798]
        mov       rbx,rax
        mov       ecx,1AD3
-       mov       rdx,7FFB96224F28
-       call      qword ptr [7FFB96167798]
+       mov       rdx,7FFB96204F28
+       call      qword ptr [7FFB96147798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F47840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F27840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
-       mov       rdx,7FFB96340D98
-       call      qword ptr [7FFB96167798]
+       mov       rdx,7FFB96320D98
+       call      qword ptr [7FFB96147798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F47840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F27840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
-       call      qword ptr [7FFB96617090]
+       call      qword ptr [7FFB965F6F40]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFB96616310]
+       call      qword ptr [7FFB965F6250]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
        call      CORINFO_HELP_RNGCHKFAIL
        int       3
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
 ; Total bytes of code 685
 ; System.String.Concat(System.String, System.String)
        push      r15
        push      r14
        push      r13
        push      rdi
        push      rsi
        push      rbp
        push      rbx
        sub       rsp,20
        mov       rbx,rcx
        mov       rsi,rdx
        test      rbx,rbx
        je        near ptr M01_L01
        mov       edi,[rbx+8]
        test      edi,edi
        je        near ptr M01_L01
        test      rsi,rsi
        je        short M01_L00
        mov       ebp,[rsi+8]
        test      ebp,ebp
        je        short M01_L00
        mov       r14d,edi
        lea       edx,[r14+rbp]
        test      edx,edx
        jl        near ptr M01_L04
        movsxd    rdx,edx
        mov       rcx,offset MT_System.String
        call      00007FFBF5BB4D30
        mov       r15,rax
        cmp       [r15],r15b
        lea       r13,[r15+0C]
        mov       rcx,r13
        mov       r8d,edi
        add       r8,r8
        lea       rdx,[rbx+0C]
-       call      qword ptr [7FFB95F45818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F25818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       ecx,r14d
        lea       rcx,[r13+rcx*2]
        mov       r8d,ebp
        add       r8,r8
        lea       rdx,[rsi+0C]
-       call      qword ptr [7FFB95F45818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F25818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       rax,r15
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        test      rsi,rsi
        je        short M01_L02
        mov       ebp,[rsi+8]
        test      ebp,ebp
        sete      al
        movzx     eax,al
        test      eax,eax
        je        short M01_L03
 M01_L02:
-       mov       rax,23527A80008
+       mov       rax,3010E110008
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        mov       rax,rsi
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
 M01_L04:
-       call      qword ptr [7FFB96616160]
+       call      qword ptr [7FFB965F6148]
        int       3
 ; Total bytes of code 244
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
mov       rax,[rcx+90]
        mov       [rax+18],r10
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M00_L06:
-       call      qword ptr [7FFB964FF150]
+       call      qword ptr [7FFB964CECE8]
        mov       ecx,3
-       mov       rdx,7FFB96340D98
-       call      qword ptr [7FFB96167798]
+       mov       rdx,7FFB96310D98
+       call      qword ptr [7FFB96137798]
        mov       rbx,rax
        mov       ecx,1AD3
-       mov       rdx,7FFB96224F28
-       call      qword ptr [7FFB96167798]
+       mov       rdx,7FFB961F4F28
+       call      qword ptr [7FFB96137798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F47840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
-       mov       rdx,7FFB96340D98
-       call      qword ptr [7FFB96167798]
+       mov       rdx,7FFB96310D98
+       call      qword ptr [7FFB96137798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F47840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
-       call      qword ptr [7FFB96617090]
+       call      qword ptr [7FFB965E7090]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFB96616310]
+       call      qword ptr [7FFB965E6310]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
        call      CORINFO_HELP_RNGCHKFAIL
        int       3
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
 ; Total bytes of code 685
 ; System.String.Concat(System.String, System.String)
        push      r15
        push      r14
        push      r13
        push      rdi
        push      rsi
        push      rbp
        push      rbx
        sub       rsp,20
        mov       rbx,rcx
        mov       rsi,rdx
        test      rbx,rbx
        je        near ptr M01_L01
        mov       edi,[rbx+8]
        test      edi,edi
        je        near ptr M01_L01
        test      rsi,rsi
        je        short M01_L00
        mov       ebp,[rsi+8]
        test      ebp,ebp
        je        short M01_L00
        mov       r14d,edi
        lea       edx,[r14+rbp]
        test      edx,edx
        jl        near ptr M01_L04
        movsxd    rdx,edx
        mov       rcx,offset MT_System.String
        call      00007FFBF5BB4D30
        mov       r15,rax
        cmp       [r15],r15b
        lea       r13,[r15+0C]
        mov       rcx,r13
        mov       r8d,edi
        add       r8,r8
        lea       rdx,[rbx+0C]
-       call      qword ptr [7FFB95F45818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       ecx,r14d
        lea       rcx,[r13+rcx*2]
        mov       r8d,ebp
        add       r8,r8
        lea       rdx,[rsi+0C]
-       call      qword ptr [7FFB95F45818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       rax,r15
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        test      rsi,rsi
        je        short M01_L02
        mov       ebp,[rsi+8]
        test      ebp,ebp
        sete      al
        movzx     eax,al
        test      eax,eax
        je        short M01_L03
 M01_L02:
-       mov       rax,23527A80008
+       mov       rax,2B128E40008
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        mov       rax,rsi
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
 M01_L04:
-       call      qword ptr [7FFB96616160]
+       call      qword ptr [7FFB965E6148]
        int       3
 ; Total bytes of code 244
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
mov       rax,[rcx+90]
        mov       [rax+18],r10
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M00_L06:
-       call      qword ptr [7FFB964DF150]
+       call      qword ptr [7FFB964CECE8]
        mov       ecx,3
-       mov       rdx,7FFB96320D98
-       call      qword ptr [7FFB96147798]
+       mov       rdx,7FFB96310D98
+       call      qword ptr [7FFB96137798]
        mov       rbx,rax
        mov       ecx,1AD3
-       mov       rdx,7FFB96204F28
-       call      qword ptr [7FFB96147798]
+       mov       rdx,7FFB961F4F28
+       call      qword ptr [7FFB96137798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F27840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       ecx,1
-       mov       rdx,7FFB96320D98
-       call      qword ptr [7FFB96147798]
+       mov       rdx,7FFB96310D98
+       call      qword ptr [7FFB96137798]
        mov       rdx,rax
        mov       rcx,rbx
-       call      qword ptr [7FFB95F27840]; System.String.Concat(System.String, System.String)
+       call      qword ptr [7FFB95F17840]; System.String.Concat(System.String, System.String)
        mov       rbx,rax
        mov       rcx,offset MT_System.ArgumentNullException
        call      CORINFO_HELP_NEWSFAST
        mov       rsi,rax
-       call      qword ptr [7FFB965F6F40]
+       call      qword ptr [7FFB965E7090]
        mov       r8,rax
        mov       rdx,rbx
        mov       rcx,rsi
-       call      qword ptr [7FFB965F6250]
+       call      qword ptr [7FFB965E6310]
        mov       rcx,rsi
        call      CORINFO_HELP_THROW
        int       3
        call      CORINFO_HELP_RNGCHKFAIL
        int       3
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
 ; Total bytes of code 685
 ; System.String.Concat(System.String, System.String)
        push      r15
        push      r14
        push      r13
        push      rdi
        push      rsi
        push      rbp
        push      rbx
        sub       rsp,20
        mov       rbx,rcx
        mov       rsi,rdx
        test      rbx,rbx
        je        near ptr M01_L01
        mov       edi,[rbx+8]
        test      edi,edi
        je        near ptr M01_L01
        test      rsi,rsi
        je        short M01_L00
        mov       ebp,[rsi+8]
        test      ebp,ebp
        je        short M01_L00
        mov       r14d,edi
        lea       edx,[r14+rbp]
        test      edx,edx
        jl        near ptr M01_L04
        movsxd    rdx,edx
        mov       rcx,offset MT_System.String
        call      00007FFBF5BB4D30
        mov       r15,rax
        cmp       [r15],r15b
        lea       r13,[r15+0C]
        mov       rcx,r13
        mov       r8d,edi
        add       r8,r8
        lea       rdx,[rbx+0C]
-       call      qword ptr [7FFB95F25818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       ecx,r14d
        lea       rcx,[r13+rcx*2]
        mov       r8d,ebp
        add       r8,r8
        lea       rdx,[rsi+0C]
-       call      qword ptr [7FFB95F25818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
+       call      qword ptr [7FFB95F15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
        mov       rax,r15
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        test      rsi,rsi
        je        short M01_L02
        mov       ebp,[rsi+8]
        test      ebp,ebp
        sete      al
        movzx     eax,al
        test      eax,eax
        je        short M01_L03
 M01_L02:
-       mov       rax,3010E110008
+       mov       rax,2B128E40008
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
        mov       rax,rsi
        add       rsp,20
        pop       rbx
        pop       rbp
        pop       rsi
        pop       rdi
        pop       r13
        pop       r14
        pop       r15
        ret
 M01_L04:
-       call      qword ptr [7FFB965F6148]
+       call      qword ptr [7FFB965E6148]
        int       3
 ; Total bytes of code 244
```
**Diff for FastSum_Enumerable_Sum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum_Enumerable_Sum()
        push      rbp
        push      r15
        push      r14
        push      r13
        push      r12
        push      rdi
        push      rsi
        push      rbx
        sub       rsp,28
        lea       rbp,[rsp+60]
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
-       mov       rcx,21428001210
+       mov       rcx,20B18001210
        mov       rdi,[rcx]
        test      rdi,rdi
        je        near ptr M00_L05
 M00_L00:
        test      rsi,rsi
        je        near ptr M00_L06
        xor       r14d,r14d
        mov       rdx,offset MT_System.Byte[]
        cmp       [rsi],rdx
        jne       near ptr M00_L09
        mov       r15d,[rsi+8]
        xor       r13d,r13d
        test      r15d,r15d
        je        short M00_L02
+       mov       r12,[rdi+18]
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       cmp       [rdi+18],rdx
+       cmp       r12,rdx
        jne       short M00_L03
 M00_L01:
        cmp       r13d,r15d
        jae       near ptr M00_L08
        mov       edx,r13d
        movzx     edx,byte ptr [rsi+rdx+10]
-       mov       r12d,edx
-       add       r14,r12
+       add       r14,rdx
        jo        near ptr M00_L13
        inc       r13d
        cmp       r13d,r15d
        jb        short M00_L01
        mov       rcx,[rbx+90]
        mov       [rcx+18],r14
        add       rsp,28
        pop       rbx
        pop       rsi
        pop       rdi
        pop       r12
        pop       r13
        pop       r14
        pop       r15
        pop       rbp
        ret
 M00_L03:
        cmp       r13d,r15d
        jae       near ptr M00_L08
        mov       edx,r13d
        movzx     edx,byte ptr [rsi+rdx+10]
        mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       cmp       [rdi+18],rcx
+       cmp       r12,rcx
        jne       short M00_L07
-       mov       r12d,edx
 M00_L04:
-       add       r14,r12
+       add       r14,rdx
        jo        near ptr M00_L13
        inc       r13d
        cmp       r13d,r15d
        jae       short M00_L02
        jmp       short M00_L03
 M00_L05:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,21428001208
+       mov       rdx,20B18001208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       call      qword ptr [7FFB95F26BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,21428001210
+       call      qword ptr [7FFB95F06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,20B18001210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
 M00_L06:
        mov       ecx,11
-       call      qword ptr [7FFB9614C6F0]
+       call      qword ptr [7FFB96127E58]
        int       3
 M00_L07:
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
-       mov       r12,rax
+       mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFB9660D1E8]
+       call      qword ptr [7FFB965D6148]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFB95E70A68
+       mov       r11,7FFB95E509B8
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFB95E70A70
+       mov       r11,7FFB95E509C0
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E70A78
+       mov       r11,7FFB95E509C8
        call      qword ptr [r11]
        mov       edx,eax
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        add       rax,r14
        jo        short M00_L11
        mov       r14,rax
        jmp       short M00_L10
        call      CORINFO_HELP_OVERFLOW
        int       3
 M00_L12:
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E70A80
+       mov       r11,7FFB95E509D0
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E70A80
+       mov       r11,7FFB95E509D0
        call      qword ptr [r11]
 M00_L14:
        nop
        add       rsp,28
        ret
-; Total bytes of code 490
+; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        movzx     eax,dl
        ret
 ; Total bytes of code 4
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
-       call      qword ptr [7FFB964DF4C8]
+       call      qword ptr [7FFB965D5A40]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSum_Enumerable_Sum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum_Enumerable_Sum()
        push      rbp
        push      r15
        push      r14
        push      r13
        push      r12
        push      rdi
        push      rsi
        push      rbx
        sub       rsp,28
        lea       rbp,[rsp+60]
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
-       mov       rcx,21428001210
+       mov       rcx,23568001210
        mov       rdi,[rcx]
        test      rdi,rdi
        je        near ptr M00_L05
 M00_L00:
        test      rsi,rsi
        je        near ptr M00_L06
        xor       r14d,r14d
        mov       rdx,offset MT_System.Byte[]
        cmp       [rsi],rdx
        jne       near ptr M00_L09
        mov       r15d,[rsi+8]
        xor       r13d,r13d
        test      r15d,r15d
        je        short M00_L02
+       mov       r12,[rdi+18]
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       cmp       [rdi+18],rdx
+       cmp       r12,rdx
        jne       short M00_L03
 M00_L01:
        cmp       r13d,r15d
        jae       near ptr M00_L08
        mov       edx,r13d
        movzx     edx,byte ptr [rsi+rdx+10]
-       mov       r12d,edx
-       add       r14,r12
+       add       r14,rdx
        jo        near ptr M00_L13
        inc       r13d
        cmp       r13d,r15d
        jb        short M00_L01
        mov       rcx,[rbx+90]
        mov       [rcx+18],r14
        add       rsp,28
        pop       rbx
        pop       rsi
        pop       rdi
        pop       r12
        pop       r13
        pop       r14
        pop       r15
        pop       rbp
        ret
 M00_L03:
        cmp       r13d,r15d
        jae       near ptr M00_L08
        mov       edx,r13d
        movzx     edx,byte ptr [rsi+rdx+10]
        mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       cmp       [rdi+18],rcx
+       cmp       r12,rcx
        jne       short M00_L07
-       mov       r12d,edx
 M00_L04:
-       add       r14,r12
+       add       r14,rdx
        jo        near ptr M00_L13
        inc       r13d
        cmp       r13d,r15d
        jae       short M00_L02
        jmp       short M00_L03
 M00_L05:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,21428001208
+       mov       rdx,23568001208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       call      qword ptr [7FFB95F26BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,21428001210
+       call      qword ptr [7FFB95F06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,23568001210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
 M00_L06:
        mov       ecx,11
-       call      qword ptr [7FFB9614C6F0]
+       call      qword ptr [7FFB96127E58]
        int       3
 M00_L07:
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
-       mov       r12,rax
+       mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFB9660D1E8]
+       call      qword ptr [7FFB965D5B60]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFB95E70A68
+       mov       r11,7FFB95E509B0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFB95E70A70
+       mov       r11,7FFB95E509B8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E70A78
+       mov       r11,7FFB95E509C0
        call      qword ptr [r11]
        mov       edx,eax
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        add       rax,r14
        jo        short M00_L11
        mov       r14,rax
        jmp       short M00_L10
        call      CORINFO_HELP_OVERFLOW
        int       3
 M00_L12:
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E70A80
+       mov       r11,7FFB95E509C8
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E70A80
+       mov       r11,7FFB95E509C8
        call      qword ptr [r11]
 M00_L14:
        nop
        add       rsp,28
        ret
-; Total bytes of code 490
+; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        movzx     eax,dl
        ret
 ; Total bytes of code 4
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
-       call      qword ptr [7FFB964DF4C8]
+       call      qword ptr [7FFB965D5440]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSum_Enumerable_Sum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum_Enumerable_Sum()
        push      rbp
        push      r15
        push      r14
        push      r13
        push      r12
        push      rdi
        push      rsi
        push      rbx
        sub       rsp,28
        lea       rbp,[rsp+60]
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
-       mov       rcx,21428001210
+       mov       rcx,20016C01210
        mov       rdi,[rcx]
        test      rdi,rdi
        je        near ptr M00_L05
 M00_L00:
        test      rsi,rsi
        je        near ptr M00_L06
        xor       r14d,r14d
        mov       rdx,offset MT_System.Byte[]
        cmp       [rsi],rdx
        jne       near ptr M00_L09
        mov       r15d,[rsi+8]
        xor       r13d,r13d
        test      r15d,r15d
        je        short M00_L02
+       mov       r12,[rdi+18]
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       cmp       [rdi+18],rdx
+       cmp       r12,rdx
        jne       short M00_L03
 M00_L01:
        cmp       r13d,r15d
        jae       near ptr M00_L08
        mov       edx,r13d
        movzx     edx,byte ptr [rsi+rdx+10]
-       mov       r12d,edx
-       add       r14,r12
+       add       r14,rdx
        jo        near ptr M00_L13
        inc       r13d
        cmp       r13d,r15d
        jb        short M00_L01
        mov       rcx,[rbx+90]
        mov       [rcx+18],r14
        add       rsp,28
        pop       rbx
        pop       rsi
        pop       rdi
        pop       r12
        pop       r13
        pop       r14
        pop       r15
        pop       rbp
        ret
 M00_L03:
        cmp       r13d,r15d
        jae       near ptr M00_L08
        mov       edx,r13d
        movzx     edx,byte ptr [rsi+rdx+10]
        mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       cmp       [rdi+18],rcx
+       cmp       r12,rcx
        jne       short M00_L07
-       mov       r12d,edx
 M00_L04:
-       add       r14,r12
+       add       r14,rdx
        jo        near ptr M00_L13
        inc       r13d
        cmp       r13d,r15d
        jae       short M00_L02
        jmp       short M00_L03
 M00_L05:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,21428001208
+       mov       rdx,20016C01208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       call      qword ptr [7FFB95F26BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,21428001210
+       call      qword ptr [7FFB95F06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,20016C01210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
 M00_L06:
        mov       ecx,11
-       call      qword ptr [7FFB9614C6F0]
+       call      qword ptr [7FFB96127E58]
        int       3
 M00_L07:
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
-       mov       r12,rax
+       mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFB9660D1E8]
+       call      qword ptr [7FFB965D6148]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFB95E70A68
+       mov       r11,7FFB95E509B0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFB95E70A70
+       mov       r11,7FFB95E509B8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E70A78
+       mov       r11,7FFB95E509C0
        call      qword ptr [r11]
        mov       edx,eax
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        add       rax,r14
        jo        short M00_L11
        mov       r14,rax
        jmp       short M00_L10
        call      CORINFO_HELP_OVERFLOW
        int       3
 M00_L12:
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E70A80
+       mov       r11,7FFB95E509C8
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E70A80
+       mov       r11,7FFB95E509C8
        call      qword ptr [r11]
 M00_L14:
        nop
        add       rsp,28
        ret
-; Total bytes of code 490
+; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        movzx     eax,dl
        ret
 ; Total bytes of code 4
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
-       call      qword ptr [7FFB964DF4C8]
+       call      qword ptr [7FFB965D5A40]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSum_Enumerable_Sum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum_Enumerable_Sum()
        push      rbp
        push      r15
        push      r14
        push      r13
        push      r12
        push      rdi
        push      rsi
        push      rbx
        sub       rsp,28
        lea       rbp,[rsp+60]
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
-       mov       rcx,21428001210
+       mov       rcx,24C20001210
        mov       rdi,[rcx]
        test      rdi,rdi
-       je        near ptr M00_L05
+       je        near ptr M00_L06
 M00_L00:
        test      rsi,rsi
-       je        near ptr M00_L06
+       je        near ptr M00_L05
        xor       r14d,r14d
        mov       rdx,offset MT_System.Byte[]
        cmp       [rsi],rdx
        jne       near ptr M00_L09
        mov       r15d,[rsi+8]
        xor       r13d,r13d
        test      r15d,r15d
        je        short M00_L02
+       mov       r12,[rdi+18]
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       cmp       [rdi+18],rdx
+       cmp       r12,rdx
        jne       short M00_L03
 M00_L01:
        cmp       r13d,r15d
        jae       near ptr M00_L08
        mov       edx,r13d
        movzx     edx,byte ptr [rsi+rdx+10]
-       mov       r12d,edx
-       add       r14,r12
+       add       r14,rdx
        jo        near ptr M00_L13
        inc       r13d
        cmp       r13d,r15d
        jb        short M00_L01
        mov       rcx,[rbx+90]
        mov       [rcx+18],r14
        add       rsp,28
        pop       rbx
        pop       rsi
        pop       rdi
        pop       r12
        pop       r13
        pop       r14
        pop       r15
        pop       rbp
        ret
 M00_L03:
        cmp       r13d,r15d
        jae       near ptr M00_L08
        mov       edx,r13d
        movzx     edx,byte ptr [rsi+rdx+10]
        mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       cmp       [rdi+18],rcx
+       cmp       r12,rcx
        jne       short M00_L07
-       mov       r12d,edx
 M00_L04:
-       add       r14,r12
+       add       r14,rdx
        jo        near ptr M00_L13
        inc       r13d
        cmp       r13d,r15d
        jae       short M00_L02
        jmp       short M00_L03
 M00_L05:
+       mov       ecx,11
+       call      qword ptr [7FFB96137E58]
+       int       3
+M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,21428001208
+       mov       rdx,24C20001208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       call      qword ptr [7FFB95F26BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,21428001210
+       call      qword ptr [7FFB95F16BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,24C20001210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
-M00_L06:
-       mov       ecx,11
-       call      qword ptr [7FFB9614C6F0]
-       int       3
 M00_L07:
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
-       mov       r12,rax
+       mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFB9660D1E8]
+       call      qword ptr [7FFB9656F258]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFB95E70A68
+       mov       r11,7FFB95E609F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFB95E70A70
+       mov       r11,7FFB95E609F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E70A78
+       mov       r11,7FFB95E60A00
        call      qword ptr [r11]
        mov       edx,eax
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        add       rax,r14
        jo        short M00_L11
        mov       r14,rax
        jmp       short M00_L10
        call      CORINFO_HELP_OVERFLOW
        int       3
 M00_L12:
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E70A80
+       mov       r11,7FFB95E60A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E70A80
+       mov       r11,7FFB95E60A08
        call      qword ptr [r11]
 M00_L14:
        nop
        add       rsp,28
        ret
-; Total bytes of code 490
+; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        movzx     eax,dl
        ret
 ; Total bytes of code 4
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
-       call      qword ptr [7FFB964DF4C8]
+       call      qword ptr [7FFB965E5B18]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSum_Enumerable_Sum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum_Enumerable_Sum()
        push      rbp
        push      r15
        push      r14
        push      r13
        push      r12
        push      rdi
        push      rsi
        push      rbx
        sub       rsp,28
        lea       rbp,[rsp+60]
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
-       mov       rcx,21428001210
+       mov       rcx,242A1801210
        mov       rdi,[rcx]
        test      rdi,rdi
-       je        near ptr M00_L05
+       je        near ptr M00_L06
 M00_L00:
        test      rsi,rsi
-       je        near ptr M00_L06
+       je        near ptr M00_L05
        xor       r14d,r14d
        mov       rdx,offset MT_System.Byte[]
        cmp       [rsi],rdx
        jne       near ptr M00_L09
        mov       r15d,[rsi+8]
        xor       r13d,r13d
        test      r15d,r15d
        je        short M00_L02
+       mov       r12,[rdi+18]
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       cmp       [rdi+18],rdx
+       cmp       r12,rdx
        jne       short M00_L03
 M00_L01:
        cmp       r13d,r15d
        jae       near ptr M00_L08
        mov       edx,r13d
        movzx     edx,byte ptr [rsi+rdx+10]
-       mov       r12d,edx
-       add       r14,r12
+       add       r14,rdx
        jo        near ptr M00_L13
        inc       r13d
        cmp       r13d,r15d
        jb        short M00_L01
        mov       rcx,[rbx+90]
        mov       [rcx+18],r14
        add       rsp,28
        pop       rbx
        pop       rsi
        pop       rdi
        pop       r12
        pop       r13
        pop       r14
        pop       r15
        pop       rbp
        ret
 M00_L03:
        cmp       r13d,r15d
        jae       near ptr M00_L08
        mov       edx,r13d
        movzx     edx,byte ptr [rsi+rdx+10]
        mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       cmp       [rdi+18],rcx
+       cmp       r12,rcx
        jne       short M00_L07
-       mov       r12d,edx
 M00_L04:
-       add       r14,r12
+       add       r14,rdx
        jo        near ptr M00_L13
        inc       r13d
        cmp       r13d,r15d
        jae       short M00_L02
        jmp       short M00_L03
 M00_L05:
+       mov       ecx,11
+       call      qword ptr [7FFB96157E58]
+       int       3
+M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,21428001208
+       mov       rdx,242A1801208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       call      qword ptr [7FFB95F26BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,21428001210
+       call      qword ptr [7FFB95F36BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,242A1801210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
-M00_L06:
-       mov       ecx,11
-       call      qword ptr [7FFB9614C6F0]
-       int       3
 M00_L07:
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
-       mov       r12,rax
+       mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFB9660D1E8]
+       call      qword ptr [7FFB9657EE08]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFB95E70A68
+       mov       r11,7FFB95E809F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFB95E70A70
+       mov       r11,7FFB95E809F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E70A78
+       mov       r11,7FFB95E80A00
        call      qword ptr [r11]
        mov       edx,eax
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        add       rax,r14
        jo        short M00_L11
        mov       r14,rax
        jmp       short M00_L10
        call      CORINFO_HELP_OVERFLOW
        int       3
 M00_L12:
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E70A80
+       mov       r11,7FFB95E80A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E70A80
+       mov       r11,7FFB95E80A08
        call      qword ptr [r11]
 M00_L14:
        nop
        add       rsp,28
        ret
-; Total bytes of code 490
+; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        movzx     eax,dl
        ret
 ; Total bytes of code 4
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
-       call      qword ptr [7FFB964DF4C8]
+       call      qword ptr [7FFB96605B00]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSum_Enumerable_Sum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum_Enumerable_Sum()
        push      rbp
        push      r15
        push      r14
        push      r13
        push      r12
        push      rdi
        push      rsi
        push      rbx
        sub       rsp,28
        lea       rbp,[rsp+60]
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
-       mov       rcx,21428001210
+       mov       rcx,1E919401210
        mov       rdi,[rcx]
        test      rdi,rdi
-       je        near ptr M00_L05
+       je        near ptr M00_L06
 M00_L00:
        test      rsi,rsi
-       je        near ptr M00_L06
+       je        near ptr M00_L05
        xor       r14d,r14d
        mov       rdx,offset MT_System.Byte[]
        cmp       [rsi],rdx
        jne       near ptr M00_L09
        mov       r15d,[rsi+8]
        xor       r13d,r13d
        test      r15d,r15d
        je        short M00_L02
+       mov       r12,[rdi+18]
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       cmp       [rdi+18],rdx
+       cmp       r12,rdx
        jne       short M00_L03
 M00_L01:
        cmp       r13d,r15d
        jae       near ptr M00_L08
        mov       edx,r13d
        movzx     edx,byte ptr [rsi+rdx+10]
-       mov       r12d,edx
-       add       r14,r12
+       add       r14,rdx
        jo        near ptr M00_L13
        inc       r13d
        cmp       r13d,r15d
        jb        short M00_L01
        mov       rcx,[rbx+90]
        mov       [rcx+18],r14
        add       rsp,28
        pop       rbx
        pop       rsi
        pop       rdi
        pop       r12
        pop       r13
        pop       r14
        pop       r15
        pop       rbp
        ret
 M00_L03:
        cmp       r13d,r15d
        jae       near ptr M00_L08
        mov       edx,r13d
        movzx     edx,byte ptr [rsi+rdx+10]
        mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       cmp       [rdi+18],rcx
+       cmp       r12,rcx
        jne       short M00_L07
-       mov       r12d,edx
 M00_L04:
-       add       r14,r12
+       add       r14,rdx
        jo        near ptr M00_L13
        inc       r13d
        cmp       r13d,r15d
        jae       short M00_L02
        jmp       short M00_L03
 M00_L05:
+       mov       ecx,11
+       call      qword ptr [7FFB96147E58]
+       int       3
+M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,21428001208
+       mov       rdx,1E919401208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        call      qword ptr [7FFB95F26BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,21428001210
+       mov       rcx,1E919401210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
-M00_L06:
-       mov       ecx,11
-       call      qword ptr [7FFB9614C6F0]
-       int       3
 M00_L07:
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
-       mov       r12,rax
+       mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFB9660D1E8]
+       call      qword ptr [7FFB9657F210]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFB95E70A68
+       mov       r11,7FFB95E709F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFB95E70A70
+       mov       r11,7FFB95E709F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E70A78
+       mov       r11,7FFB95E70A00
        call      qword ptr [r11]
        mov       edx,eax
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        add       rax,r14
        jo        short M00_L11
        mov       r14,rax
        jmp       short M00_L10
        call      CORINFO_HELP_OVERFLOW
        int       3
 M00_L12:
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E70A80
+       mov       r11,7FFB95E70A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E70A80
+       mov       r11,7FFB95E70A08
        call      qword ptr [r11]
 M00_L14:
        nop
        add       rsp,28
        ret
-; Total bytes of code 490
+; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        movzx     eax,dl
        ret
 ; Total bytes of code 4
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
-       call      qword ptr [7FFB964DF4C8]
+       call      qword ptr [7FFB965F5AD0]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSum_Enumerable_Sum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum_Enumerable_Sum()
        push      rbp
        push      r15
        push      r14
        push      r13
        push      r12
        push      rdi
        push      rsi
        push      rbx
        sub       rsp,28
        lea       rbp,[rsp+60]
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
-       mov       rcx,21428001210
+       mov       rcx,215E2C01210
        mov       rdi,[rcx]
        test      rdi,rdi
-       je        near ptr M00_L05
+       je        near ptr M00_L06
 M00_L00:
        test      rsi,rsi
-       je        near ptr M00_L06
+       je        near ptr M00_L05
        xor       r14d,r14d
        mov       rdx,offset MT_System.Byte[]
        cmp       [rsi],rdx
        jne       near ptr M00_L09
        mov       r15d,[rsi+8]
        xor       r13d,r13d
        test      r15d,r15d
        je        short M00_L02
+       mov       r12,[rdi+18]
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       cmp       [rdi+18],rdx
+       cmp       r12,rdx
        jne       short M00_L03
 M00_L01:
        cmp       r13d,r15d
        jae       near ptr M00_L08
        mov       edx,r13d
        movzx     edx,byte ptr [rsi+rdx+10]
-       mov       r12d,edx
-       add       r14,r12
+       add       r14,rdx
        jo        near ptr M00_L13
        inc       r13d
        cmp       r13d,r15d
        jb        short M00_L01
        mov       rcx,[rbx+90]
        mov       [rcx+18],r14
        add       rsp,28
        pop       rbx
        pop       rsi
        pop       rdi
        pop       r12
        pop       r13
        pop       r14
        pop       r15
        pop       rbp
        ret
 M00_L03:
        cmp       r13d,r15d
        jae       near ptr M00_L08
        mov       edx,r13d
        movzx     edx,byte ptr [rsi+rdx+10]
        mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       cmp       [rdi+18],rcx
+       cmp       r12,rcx
        jne       short M00_L07
-       mov       r12d,edx
 M00_L04:
-       add       r14,r12
+       add       r14,rdx
        jo        near ptr M00_L13
        inc       r13d
        cmp       r13d,r15d
        jae       short M00_L02
        jmp       short M00_L03
 M00_L05:
+       mov       ecx,11
+       call      qword ptr [7FFB96157E58]
+       int       3
+M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,21428001208
+       mov       rdx,215E2C01208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       call      qword ptr [7FFB95F26BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,21428001210
+       call      qword ptr [7FFB95F36BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,215E2C01210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
-M00_L06:
-       mov       ecx,11
-       call      qword ptr [7FFB9614C6F0]
-       int       3
 M00_L07:
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
-       mov       r12,rax
+       mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFB9660D1E8]
+       call      qword ptr [7FFB9658F0A8]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFB95E70A68
+       mov       r11,7FFB95E809F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFB95E70A70
+       mov       r11,7FFB95E809F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E70A78
+       mov       r11,7FFB95E80A00
        call      qword ptr [r11]
        mov       edx,eax
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        add       rax,r14
        jo        short M00_L11
        mov       r14,rax
        jmp       short M00_L10
        call      CORINFO_HELP_OVERFLOW
        int       3
 M00_L12:
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E70A80
+       mov       r11,7FFB95E80A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E70A80
+       mov       r11,7FFB95E80A08
        call      qword ptr [r11]
 M00_L14:
        nop
        add       rsp,28
        ret
-; Total bytes of code 490
+; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        movzx     eax,dl
        ret
 ; Total bytes of code 4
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
-       call      qword ptr [7FFB964DF4C8]
+       call      qword ptr [7FFB96605B18]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSum_Enumerable_Sum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum_Enumerable_Sum()
        push      rbp
        push      r15
        push      r14
        push      r13
        push      r12
        push      rdi
        push      rsi
        push      rbx
        sub       rsp,28
        lea       rbp,[rsp+60]
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
-       mov       rcx,20B18001210
+       mov       rcx,23568001210
        mov       rdi,[rcx]
        test      rdi,rdi
        je        near ptr M00_L05
        add       r14,rdx
        jo        near ptr M00_L13
        inc       r13d
        cmp       r13d,r15d
        jae       short M00_L02
        jmp       short M00_L03
 M00_L05:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,20B18001208
+       mov       rdx,23568001208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        call      qword ptr [7FFB95F06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,20B18001210
+       mov       rcx,23568001210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFB965D6148]
+       call      qword ptr [7FFB965D5B60]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFB95E509B8
+       mov       r11,7FFB95E509B0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFB95E509C0
+       mov       r11,7FFB95E509B8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509C8
+       mov       r11,7FFB95E509C0
        call      qword ptr [r11]
        mov       edx,eax
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        add       rax,r14
        jo        short M00_L11
        mov       r14,rax
        jmp       short M00_L10
        call      CORINFO_HELP_OVERFLOW
        int       3
 M00_L12:
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509D0
+       mov       r11,7FFB95E509C8
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509D0
+       mov       r11,7FFB95E509C8
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        movzx     eax,dl
        ret
 ; Total bytes of code 4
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
-       call      qword ptr [7FFB965D5A40]
+       call      qword ptr [7FFB965D5440]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSum_Enumerable_Sum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum_Enumerable_Sum()
        push      rbp
        push      r15
        push      r14
        push      r13
        push      r12
        push      rdi
        push      rsi
        push      rbx
        sub       rsp,28
        lea       rbp,[rsp+60]
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
-       mov       rcx,20B18001210
+       mov       rcx,20016C01210
        mov       rdi,[rcx]
        test      rdi,rdi
        je        near ptr M00_L05
        add       r14,rdx
        jo        near ptr M00_L13
        inc       r13d
        cmp       r13d,r15d
        jae       short M00_L02
        jmp       short M00_L03
 M00_L05:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,20B18001208
+       mov       rdx,20016C01208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        call      qword ptr [7FFB95F06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,20B18001210
+       mov       rcx,20016C01210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
        mov       ecx,r13d
        call      qword ptr [7FFB965D6148]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFB95E509B8
+       mov       r11,7FFB95E509B0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFB95E509C0
+       mov       r11,7FFB95E509B8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509C8
+       mov       r11,7FFB95E509C0
        call      qword ptr [r11]
        mov       edx,eax
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        add       rax,r14
        jo        short M00_L11
        mov       r14,rax
        jmp       short M00_L10
        call      CORINFO_HELP_OVERFLOW
        int       3
 M00_L12:
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509D0
+       mov       r11,7FFB95E509C8
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509D0
+       mov       r11,7FFB95E509C8
        call      qword ptr [r11]
 M00_L14:
        nop
```
**Diff for FastSum_Enumerable_Sum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum_Enumerable_Sum()
        push      rbp
        push      r15
        push      r14
        push      r13
        push      r12
        push      rdi
        push      rsi
        push      rbx
        sub       rsp,28
        lea       rbp,[rsp+60]
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
-       mov       rcx,20B18001210
+       mov       rcx,24C20001210
        mov       rdi,[rcx]
        test      rdi,rdi
-       je        near ptr M00_L05
+       je        near ptr M00_L06
 M00_L00:
        test      rsi,rsi
-       je        near ptr M00_L06
+       je        near ptr M00_L05
        xor       r14d,r14d
        mov       rdx,offset MT_System.Byte[]
        cmp       [rsi],rdx
        jne       near ptr M00_L09
        mov       r15d,[rsi+8]
        xor       r13d,r13d
        test      r15d,r15d
        je        short M00_L02
        mov       r12,[rdi+18]
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        cmp       r12,rdx
        jne       short M00_L03
        add       r14,rdx
        jo        near ptr M00_L13
        inc       r13d
        cmp       r13d,r15d
        jae       short M00_L02
        jmp       short M00_L03
 M00_L05:
+       mov       ecx,11
+       call      qword ptr [7FFB96137E58]
+       int       3
+M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,20B18001208
+       mov       rdx,24C20001208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       call      qword ptr [7FFB95F06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,20B18001210
+       call      qword ptr [7FFB95F16BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,24C20001210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
-M00_L06:
-       mov       ecx,11
-       call      qword ptr [7FFB96127E58]
-       int       3
 M00_L07:
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFB965D6148]
+       call      qword ptr [7FFB9656F258]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFB95E509B8
+       mov       r11,7FFB95E609F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFB95E509C0
+       mov       r11,7FFB95E609F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509C8
+       mov       r11,7FFB95E60A00
        call      qword ptr [r11]
        mov       edx,eax
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        add       rax,r14
        jo        short M00_L11
        mov       r14,rax
        jmp       short M00_L10
        call      CORINFO_HELP_OVERFLOW
        int       3
 M00_L12:
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509D0
+       mov       r11,7FFB95E60A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509D0
+       mov       r11,7FFB95E60A08
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        movzx     eax,dl
        ret
 ; Total bytes of code 4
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
-       call      qword ptr [7FFB965D5A40]
+       call      qword ptr [7FFB965E5B18]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSum_Enumerable_Sum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum_Enumerable_Sum()
        push      rbp
        push      r15
        push      r14
        push      r13
        push      r12
        push      rdi
        push      rsi
        push      rbx
        sub       rsp,28
        lea       rbp,[rsp+60]
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
-       mov       rcx,20B18001210
+       mov       rcx,242A1801210
        mov       rdi,[rcx]
        test      rdi,rdi
-       je        near ptr M00_L05
+       je        near ptr M00_L06
 M00_L00:
        test      rsi,rsi
-       je        near ptr M00_L06
+       je        near ptr M00_L05
        xor       r14d,r14d
        mov       rdx,offset MT_System.Byte[]
        cmp       [rsi],rdx
        jne       near ptr M00_L09
        mov       r15d,[rsi+8]
        xor       r13d,r13d
        test      r15d,r15d
        je        short M00_L02
        mov       r12,[rdi+18]
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        cmp       r12,rdx
        jne       short M00_L03
        add       r14,rdx
        jo        near ptr M00_L13
        inc       r13d
        cmp       r13d,r15d
        jae       short M00_L02
        jmp       short M00_L03
 M00_L05:
+       mov       ecx,11
+       call      qword ptr [7FFB96157E58]
+       int       3
+M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,20B18001208
+       mov       rdx,242A1801208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       call      qword ptr [7FFB95F06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,20B18001210
+       call      qword ptr [7FFB95F36BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,242A1801210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
-M00_L06:
-       mov       ecx,11
-       call      qword ptr [7FFB96127E58]
-       int       3
 M00_L07:
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFB965D6148]
+       call      qword ptr [7FFB9657EE08]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFB95E509B8
+       mov       r11,7FFB95E809F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFB95E509C0
+       mov       r11,7FFB95E809F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509C8
+       mov       r11,7FFB95E80A00
        call      qword ptr [r11]
        mov       edx,eax
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        add       rax,r14
        jo        short M00_L11
        mov       r14,rax
        jmp       short M00_L10
        call      CORINFO_HELP_OVERFLOW
        int       3
 M00_L12:
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509D0
+       mov       r11,7FFB95E80A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509D0
+       mov       r11,7FFB95E80A08
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        movzx     eax,dl
        ret
 ; Total bytes of code 4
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
-       call      qword ptr [7FFB965D5A40]
+       call      qword ptr [7FFB96605B00]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSum_Enumerable_Sum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum_Enumerable_Sum()
        push      rbp
        push      r15
        push      r14
        push      r13
        push      r12
        push      rdi
        push      rsi
        push      rbx
        sub       rsp,28
        lea       rbp,[rsp+60]
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
-       mov       rcx,20B18001210
+       mov       rcx,1E919401210
        mov       rdi,[rcx]
        test      rdi,rdi
-       je        near ptr M00_L05
+       je        near ptr M00_L06
 M00_L00:
        test      rsi,rsi
-       je        near ptr M00_L06
+       je        near ptr M00_L05
        xor       r14d,r14d
        mov       rdx,offset MT_System.Byte[]
        cmp       [rsi],rdx
        jne       near ptr M00_L09
        mov       r15d,[rsi+8]
        xor       r13d,r13d
        test      r15d,r15d
        je        short M00_L02
        mov       r12,[rdi+18]
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        cmp       r12,rdx
        jne       short M00_L03
        add       r14,rdx
        jo        near ptr M00_L13
        inc       r13d
        cmp       r13d,r15d
        jae       short M00_L02
        jmp       short M00_L03
 M00_L05:
+       mov       ecx,11
+       call      qword ptr [7FFB96147E58]
+       int       3
+M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,20B18001208
+       mov       rdx,1E919401208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       call      qword ptr [7FFB95F06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,20B18001210
+       call      qword ptr [7FFB95F26BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,1E919401210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
-M00_L06:
-       mov       ecx,11
-       call      qword ptr [7FFB96127E58]
-       int       3
 M00_L07:
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFB965D6148]
+       call      qword ptr [7FFB9657F210]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFB95E509B8
+       mov       r11,7FFB95E709F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFB95E509C0
+       mov       r11,7FFB95E709F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509C8
+       mov       r11,7FFB95E70A00
        call      qword ptr [r11]
        mov       edx,eax
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        add       rax,r14
        jo        short M00_L11
        mov       r14,rax
        jmp       short M00_L10
        call      CORINFO_HELP_OVERFLOW
        int       3
 M00_L12:
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509D0
+       mov       r11,7FFB95E70A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509D0
+       mov       r11,7FFB95E70A08
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        movzx     eax,dl
        ret
 ; Total bytes of code 4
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
-       call      qword ptr [7FFB965D5A40]
+       call      qword ptr [7FFB965F5AD0]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSum_Enumerable_Sum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum_Enumerable_Sum()
        push      rbp
        push      r15
        push      r14
        push      r13
        push      r12
        push      rdi
        push      rsi
        push      rbx
        sub       rsp,28
        lea       rbp,[rsp+60]
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
-       mov       rcx,20B18001210
+       mov       rcx,215E2C01210
        mov       rdi,[rcx]
        test      rdi,rdi
-       je        near ptr M00_L05
+       je        near ptr M00_L06
 M00_L00:
        test      rsi,rsi
-       je        near ptr M00_L06
+       je        near ptr M00_L05
        xor       r14d,r14d
        mov       rdx,offset MT_System.Byte[]
        cmp       [rsi],rdx
        jne       near ptr M00_L09
        mov       r15d,[rsi+8]
        xor       r13d,r13d
        test      r15d,r15d
        je        short M00_L02
        mov       r12,[rdi+18]
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        cmp       r12,rdx
        jne       short M00_L03
        add       r14,rdx
        jo        near ptr M00_L13
        inc       r13d
        cmp       r13d,r15d
        jae       short M00_L02
        jmp       short M00_L03
 M00_L05:
+       mov       ecx,11
+       call      qword ptr [7FFB96157E58]
+       int       3
+M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,20B18001208
+       mov       rdx,215E2C01208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       call      qword ptr [7FFB95F06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,20B18001210
+       call      qword ptr [7FFB95F36BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,215E2C01210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
-M00_L06:
-       mov       ecx,11
-       call      qword ptr [7FFB96127E58]
-       int       3
 M00_L07:
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFB965D6148]
+       call      qword ptr [7FFB9658F0A8]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFB95E509B8
+       mov       r11,7FFB95E809F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFB95E509C0
+       mov       r11,7FFB95E809F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509C8
+       mov       r11,7FFB95E80A00
        call      qword ptr [r11]
        mov       edx,eax
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        add       rax,r14
        jo        short M00_L11
        mov       r14,rax
        jmp       short M00_L10
        call      CORINFO_HELP_OVERFLOW
        int       3
 M00_L12:
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509D0
+       mov       r11,7FFB95E80A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509D0
+       mov       r11,7FFB95E80A08
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        movzx     eax,dl
        ret
 ; Total bytes of code 4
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
-       call      qword ptr [7FFB965D5A40]
+       call      qword ptr [7FFB96605B18]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSum_Enumerable_Sum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum_Enumerable_Sum()
        push      rbp
        push      r15
        push      r14
        push      r13
        push      r12
        push      rdi
        push      rsi
        push      rbx
        sub       rsp,28
        lea       rbp,[rsp+60]
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
-       mov       rcx,23568001210
+       mov       rcx,20016C01210
        mov       rdi,[rcx]
        test      rdi,rdi
        je        near ptr M00_L05
        add       r14,rdx
        jo        near ptr M00_L13
        inc       r13d
        cmp       r13d,r15d
        jae       short M00_L02
        jmp       short M00_L03
 M00_L05:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,23568001208
+       mov       rdx,20016C01208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        call      qword ptr [7FFB95F06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,23568001210
+       mov       rcx,20016C01210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFB965D5B60]
+       call      qword ptr [7FFB965D6148]
        int       3
 M00_L09:
        mov       rcx,rsi
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        movzx     eax,dl
        ret
 ; Total bytes of code 4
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
-       call      qword ptr [7FFB965D5440]
+       call      qword ptr [7FFB965D5A40]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSum_Enumerable_Sum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum_Enumerable_Sum()
        push      rbp
        push      r15
        push      r14
        push      r13
        push      r12
        push      rdi
        push      rsi
        push      rbx
        sub       rsp,28
        lea       rbp,[rsp+60]
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
-       mov       rcx,23568001210
+       mov       rcx,24C20001210
        mov       rdi,[rcx]
        test      rdi,rdi
-       je        near ptr M00_L05
+       je        near ptr M00_L06
 M00_L00:
        test      rsi,rsi
-       je        near ptr M00_L06
+       je        near ptr M00_L05
        xor       r14d,r14d
        mov       rdx,offset MT_System.Byte[]
        cmp       [rsi],rdx
        jne       near ptr M00_L09
        mov       r15d,[rsi+8]
        xor       r13d,r13d
        test      r15d,r15d
        je        short M00_L02
        mov       r12,[rdi+18]
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        cmp       r12,rdx
        jne       short M00_L03
        add       r14,rdx
        jo        near ptr M00_L13
        inc       r13d
        cmp       r13d,r15d
        jae       short M00_L02
        jmp       short M00_L03
 M00_L05:
+       mov       ecx,11
+       call      qword ptr [7FFB96137E58]
+       int       3
+M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,23568001208
+       mov       rdx,24C20001208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       call      qword ptr [7FFB95F06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,23568001210
+       call      qword ptr [7FFB95F16BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,24C20001210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
-M00_L06:
-       mov       ecx,11
-       call      qword ptr [7FFB96127E58]
-       int       3
 M00_L07:
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFB965D5B60]
+       call      qword ptr [7FFB9656F258]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFB95E509B0
+       mov       r11,7FFB95E609F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFB95E509B8
+       mov       r11,7FFB95E609F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509C0
+       mov       r11,7FFB95E60A00
        call      qword ptr [r11]
        mov       edx,eax
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        add       rax,r14
        jo        short M00_L11
        mov       r14,rax
        jmp       short M00_L10
        call      CORINFO_HELP_OVERFLOW
        int       3
 M00_L12:
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509C8
+       mov       r11,7FFB95E60A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509C8
+       mov       r11,7FFB95E60A08
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        movzx     eax,dl
        ret
 ; Total bytes of code 4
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
-       call      qword ptr [7FFB965D5440]
+       call      qword ptr [7FFB965E5B18]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSum_Enumerable_Sum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum_Enumerable_Sum()
        push      rbp
        push      r15
        push      r14
        push      r13
        push      r12
        push      rdi
        push      rsi
        push      rbx
        sub       rsp,28
        lea       rbp,[rsp+60]
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
-       mov       rcx,23568001210
+       mov       rcx,242A1801210
        mov       rdi,[rcx]
        test      rdi,rdi
-       je        near ptr M00_L05
+       je        near ptr M00_L06
 M00_L00:
        test      rsi,rsi
-       je        near ptr M00_L06
+       je        near ptr M00_L05
        xor       r14d,r14d
        mov       rdx,offset MT_System.Byte[]
        cmp       [rsi],rdx
        jne       near ptr M00_L09
        mov       r15d,[rsi+8]
        xor       r13d,r13d
        test      r15d,r15d
        je        short M00_L02
        mov       r12,[rdi+18]
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        cmp       r12,rdx
        jne       short M00_L03
        add       r14,rdx
        jo        near ptr M00_L13
        inc       r13d
        cmp       r13d,r15d
        jae       short M00_L02
        jmp       short M00_L03
 M00_L05:
+       mov       ecx,11
+       call      qword ptr [7FFB96157E58]
+       int       3
+M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,23568001208
+       mov       rdx,242A1801208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       call      qword ptr [7FFB95F06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,23568001210
+       call      qword ptr [7FFB95F36BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,242A1801210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
-M00_L06:
-       mov       ecx,11
-       call      qword ptr [7FFB96127E58]
-       int       3
 M00_L07:
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFB965D5B60]
+       call      qword ptr [7FFB9657EE08]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFB95E509B0
+       mov       r11,7FFB95E809F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFB95E509B8
+       mov       r11,7FFB95E809F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509C0
+       mov       r11,7FFB95E80A00
        call      qword ptr [r11]
        mov       edx,eax
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        add       rax,r14
        jo        short M00_L11
        mov       r14,rax
        jmp       short M00_L10
        call      CORINFO_HELP_OVERFLOW
        int       3
 M00_L12:
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509C8
+       mov       r11,7FFB95E80A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509C8
+       mov       r11,7FFB95E80A08
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        movzx     eax,dl
        ret
 ; Total bytes of code 4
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
-       call      qword ptr [7FFB965D5440]
+       call      qword ptr [7FFB96605B00]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSum_Enumerable_Sum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum_Enumerable_Sum()
        push      rbp
        push      r15
        push      r14
        push      r13
        push      r12
        push      rdi
        push      rsi
        push      rbx
        sub       rsp,28
        lea       rbp,[rsp+60]
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
-       mov       rcx,23568001210
+       mov       rcx,1E919401210
        mov       rdi,[rcx]
        test      rdi,rdi
-       je        near ptr M00_L05
+       je        near ptr M00_L06
 M00_L00:
        test      rsi,rsi
-       je        near ptr M00_L06
+       je        near ptr M00_L05
        xor       r14d,r14d
        mov       rdx,offset MT_System.Byte[]
        cmp       [rsi],rdx
        jne       near ptr M00_L09
        mov       r15d,[rsi+8]
        xor       r13d,r13d
        test      r15d,r15d
        je        short M00_L02
        mov       r12,[rdi+18]
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        cmp       r12,rdx
        jne       short M00_L03
        add       r14,rdx
        jo        near ptr M00_L13
        inc       r13d
        cmp       r13d,r15d
        jae       short M00_L02
        jmp       short M00_L03
 M00_L05:
+       mov       ecx,11
+       call      qword ptr [7FFB96147E58]
+       int       3
+M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,23568001208
+       mov       rdx,1E919401208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       call      qword ptr [7FFB95F06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,23568001210
+       call      qword ptr [7FFB95F26BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,1E919401210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
-M00_L06:
-       mov       ecx,11
-       call      qword ptr [7FFB96127E58]
-       int       3
 M00_L07:
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFB965D5B60]
+       call      qword ptr [7FFB9657F210]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFB95E509B0
+       mov       r11,7FFB95E709F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFB95E509B8
+       mov       r11,7FFB95E709F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509C0
+       mov       r11,7FFB95E70A00
        call      qword ptr [r11]
        mov       edx,eax
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        add       rax,r14
        jo        short M00_L11
        mov       r14,rax
        jmp       short M00_L10
        call      CORINFO_HELP_OVERFLOW
        int       3
 M00_L12:
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509C8
+       mov       r11,7FFB95E70A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509C8
+       mov       r11,7FFB95E70A08
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        movzx     eax,dl
        ret
 ; Total bytes of code 4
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
-       call      qword ptr [7FFB965D5440]
+       call      qword ptr [7FFB965F5AD0]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSum_Enumerable_Sum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum_Enumerable_Sum()
        push      rbp
        push      r15
        push      r14
        push      r13
        push      r12
        push      rdi
        push      rsi
        push      rbx
        sub       rsp,28
        lea       rbp,[rsp+60]
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
-       mov       rcx,23568001210
+       mov       rcx,215E2C01210
        mov       rdi,[rcx]
        test      rdi,rdi
-       je        near ptr M00_L05
+       je        near ptr M00_L06
 M00_L00:
        test      rsi,rsi
-       je        near ptr M00_L06
+       je        near ptr M00_L05
        xor       r14d,r14d
        mov       rdx,offset MT_System.Byte[]
        cmp       [rsi],rdx
        jne       near ptr M00_L09
        mov       r15d,[rsi+8]
        xor       r13d,r13d
        test      r15d,r15d
        je        short M00_L02
        mov       r12,[rdi+18]
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        cmp       r12,rdx
        jne       short M00_L03
        add       r14,rdx
        jo        near ptr M00_L13
        inc       r13d
        cmp       r13d,r15d
        jae       short M00_L02
        jmp       short M00_L03
 M00_L05:
+       mov       ecx,11
+       call      qword ptr [7FFB96157E58]
+       int       3
+M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,23568001208
+       mov       rdx,215E2C01208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       call      qword ptr [7FFB95F06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,23568001210
+       call      qword ptr [7FFB95F36BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,215E2C01210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
-M00_L06:
-       mov       ecx,11
-       call      qword ptr [7FFB96127E58]
-       int       3
 M00_L07:
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFB965D5B60]
+       call      qword ptr [7FFB9658F0A8]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFB95E509B0
+       mov       r11,7FFB95E809F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFB95E509B8
+       mov       r11,7FFB95E809F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509C0
+       mov       r11,7FFB95E80A00
        call      qword ptr [r11]
        mov       edx,eax
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        add       rax,r14
        jo        short M00_L11
        mov       r14,rax
        jmp       short M00_L10
        call      CORINFO_HELP_OVERFLOW
        int       3
 M00_L12:
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509C8
+       mov       r11,7FFB95E80A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509C8
+       mov       r11,7FFB95E80A08
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        movzx     eax,dl
        ret
 ; Total bytes of code 4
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
-       call      qword ptr [7FFB965D5440]
+       call      qword ptr [7FFB96605B18]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSum_Enumerable_Sum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum_Enumerable_Sum()
        push      rbp
        push      r15
        push      r14
        push      r13
        push      r12
        push      rdi
        push      rsi
        push      rbx
        sub       rsp,28
        lea       rbp,[rsp+60]
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
-       mov       rcx,20016C01210
+       mov       rcx,24C20001210
        mov       rdi,[rcx]
        test      rdi,rdi
-       je        near ptr M00_L05
+       je        near ptr M00_L06
 M00_L00:
        test      rsi,rsi
-       je        near ptr M00_L06
+       je        near ptr M00_L05
        xor       r14d,r14d
        mov       rdx,offset MT_System.Byte[]
        cmp       [rsi],rdx
        jne       near ptr M00_L09
        mov       r15d,[rsi+8]
        xor       r13d,r13d
        test      r15d,r15d
        je        short M00_L02
        mov       r12,[rdi+18]
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        cmp       r12,rdx
        jne       short M00_L03
        add       r14,rdx
        jo        near ptr M00_L13
        inc       r13d
        cmp       r13d,r15d
        jae       short M00_L02
        jmp       short M00_L03
 M00_L05:
+       mov       ecx,11
+       call      qword ptr [7FFB96137E58]
+       int       3
+M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,20016C01208
+       mov       rdx,24C20001208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       call      qword ptr [7FFB95F06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,20016C01210
+       call      qword ptr [7FFB95F16BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,24C20001210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
-M00_L06:
-       mov       ecx,11
-       call      qword ptr [7FFB96127E58]
-       int       3
 M00_L07:
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFB965D6148]
+       call      qword ptr [7FFB9656F258]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFB95E509B0
+       mov       r11,7FFB95E609F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFB95E509B8
+       mov       r11,7FFB95E609F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509C0
+       mov       r11,7FFB95E60A00
        call      qword ptr [r11]
        mov       edx,eax
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        add       rax,r14
        jo        short M00_L11
        mov       r14,rax
        jmp       short M00_L10
        call      CORINFO_HELP_OVERFLOW
        int       3
 M00_L12:
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509C8
+       mov       r11,7FFB95E60A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509C8
+       mov       r11,7FFB95E60A08
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        movzx     eax,dl
        ret
 ; Total bytes of code 4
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
-       call      qword ptr [7FFB965D5A40]
+       call      qword ptr [7FFB965E5B18]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSum_Enumerable_Sum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum_Enumerable_Sum()
        push      rbp
        push      r15
        push      r14
        push      r13
        push      r12
        push      rdi
        push      rsi
        push      rbx
        sub       rsp,28
        lea       rbp,[rsp+60]
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
-       mov       rcx,20016C01210
+       mov       rcx,242A1801210
        mov       rdi,[rcx]
        test      rdi,rdi
-       je        near ptr M00_L05
+       je        near ptr M00_L06
 M00_L00:
        test      rsi,rsi
-       je        near ptr M00_L06
+       je        near ptr M00_L05
        xor       r14d,r14d
        mov       rdx,offset MT_System.Byte[]
        cmp       [rsi],rdx
        jne       near ptr M00_L09
        mov       r15d,[rsi+8]
        xor       r13d,r13d
        test      r15d,r15d
        je        short M00_L02
        mov       r12,[rdi+18]
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        cmp       r12,rdx
        jne       short M00_L03
        add       r14,rdx
        jo        near ptr M00_L13
        inc       r13d
        cmp       r13d,r15d
        jae       short M00_L02
        jmp       short M00_L03
 M00_L05:
+       mov       ecx,11
+       call      qword ptr [7FFB96157E58]
+       int       3
+M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,20016C01208
+       mov       rdx,242A1801208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       call      qword ptr [7FFB95F06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,20016C01210
+       call      qword ptr [7FFB95F36BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,242A1801210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
-M00_L06:
-       mov       ecx,11
-       call      qword ptr [7FFB96127E58]
-       int       3
 M00_L07:
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFB965D6148]
+       call      qword ptr [7FFB9657EE08]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFB95E509B0
+       mov       r11,7FFB95E809F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFB95E509B8
+       mov       r11,7FFB95E809F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509C0
+       mov       r11,7FFB95E80A00
        call      qword ptr [r11]
        mov       edx,eax
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        add       rax,r14
        jo        short M00_L11
        mov       r14,rax
        jmp       short M00_L10
        call      CORINFO_HELP_OVERFLOW
        int       3
 M00_L12:
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509C8
+       mov       r11,7FFB95E80A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509C8
+       mov       r11,7FFB95E80A08
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        movzx     eax,dl
        ret
 ; Total bytes of code 4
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
-       call      qword ptr [7FFB965D5A40]
+       call      qword ptr [7FFB96605B00]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSum_Enumerable_Sum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum_Enumerable_Sum()
        push      rbp
        push      r15
        push      r14
        push      r13
        push      r12
        push      rdi
        push      rsi
        push      rbx
        sub       rsp,28
        lea       rbp,[rsp+60]
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
-       mov       rcx,20016C01210
+       mov       rcx,1E919401210
        mov       rdi,[rcx]
        test      rdi,rdi
-       je        near ptr M00_L05
+       je        near ptr M00_L06
 M00_L00:
        test      rsi,rsi
-       je        near ptr M00_L06
+       je        near ptr M00_L05
        xor       r14d,r14d
        mov       rdx,offset MT_System.Byte[]
        cmp       [rsi],rdx
        jne       near ptr M00_L09
        mov       r15d,[rsi+8]
        xor       r13d,r13d
        test      r15d,r15d
        je        short M00_L02
        mov       r12,[rdi+18]
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        cmp       r12,rdx
        jne       short M00_L03
        add       r14,rdx
        jo        near ptr M00_L13
        inc       r13d
        cmp       r13d,r15d
        jae       short M00_L02
        jmp       short M00_L03
 M00_L05:
+       mov       ecx,11
+       call      qword ptr [7FFB96147E58]
+       int       3
+M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,20016C01208
+       mov       rdx,1E919401208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       call      qword ptr [7FFB95F06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,20016C01210
+       call      qword ptr [7FFB95F26BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,1E919401210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
-M00_L06:
-       mov       ecx,11
-       call      qword ptr [7FFB96127E58]
-       int       3
 M00_L07:
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFB965D6148]
+       call      qword ptr [7FFB9657F210]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFB95E509B0
+       mov       r11,7FFB95E709F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFB95E509B8
+       mov       r11,7FFB95E709F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509C0
+       mov       r11,7FFB95E70A00
        call      qword ptr [r11]
        mov       edx,eax
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        add       rax,r14
        jo        short M00_L11
        mov       r14,rax
        jmp       short M00_L10
        call      CORINFO_HELP_OVERFLOW
        int       3
 M00_L12:
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509C8
+       mov       r11,7FFB95E70A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509C8
+       mov       r11,7FFB95E70A08
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        movzx     eax,dl
        ret
 ; Total bytes of code 4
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
-       call      qword ptr [7FFB965D5A40]
+       call      qword ptr [7FFB965F5AD0]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSum_Enumerable_Sum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum_Enumerable_Sum()
        push      rbp
        push      r15
        push      r14
        push      r13
        push      r12
        push      rdi
        push      rsi
        push      rbx
        sub       rsp,28
        lea       rbp,[rsp+60]
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
-       mov       rcx,20016C01210
+       mov       rcx,215E2C01210
        mov       rdi,[rcx]
        test      rdi,rdi
-       je        near ptr M00_L05
+       je        near ptr M00_L06
 M00_L00:
        test      rsi,rsi
-       je        near ptr M00_L06
+       je        near ptr M00_L05
        xor       r14d,r14d
        mov       rdx,offset MT_System.Byte[]
        cmp       [rsi],rdx
        jne       near ptr M00_L09
        mov       r15d,[rsi+8]
        xor       r13d,r13d
        test      r15d,r15d
        je        short M00_L02
        mov       r12,[rdi+18]
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        cmp       r12,rdx
        jne       short M00_L03
        add       r14,rdx
        jo        near ptr M00_L13
        inc       r13d
        cmp       r13d,r15d
        jae       short M00_L02
        jmp       short M00_L03
 M00_L05:
+       mov       ecx,11
+       call      qword ptr [7FFB96157E58]
+       int       3
+M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,20016C01208
+       mov       rdx,215E2C01208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       call      qword ptr [7FFB95F06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,20016C01210
+       call      qword ptr [7FFB95F36BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,215E2C01210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
-M00_L06:
-       mov       ecx,11
-       call      qword ptr [7FFB96127E58]
-       int       3
 M00_L07:
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFB965D6148]
+       call      qword ptr [7FFB9658F0A8]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFB95E509B0
+       mov       r11,7FFB95E809F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFB95E509B8
+       mov       r11,7FFB95E809F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509C0
+       mov       r11,7FFB95E80A00
        call      qword ptr [r11]
        mov       edx,eax
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        add       rax,r14
        jo        short M00_L11
        mov       r14,rax
        jmp       short M00_L10
        call      CORINFO_HELP_OVERFLOW
        int       3
 M00_L12:
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509C8
+       mov       r11,7FFB95E80A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E509C8
+       mov       r11,7FFB95E80A08
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        movzx     eax,dl
        ret
 ; Total bytes of code 4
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
-       call      qword ptr [7FFB965D5A40]
+       call      qword ptr [7FFB96605B18]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSum_Enumerable_Sum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum_Enumerable_Sum()
        push      rbp
        push      r15
        push      r14
        push      r13
        push      r12
        push      rdi
        push      rsi
        push      rbx
        sub       rsp,28
        lea       rbp,[rsp+60]
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
-       mov       rcx,24C20001210
+       mov       rcx,242A1801210
        mov       rdi,[rcx]
        test      rdi,rdi
        je        near ptr M00_L06
        add       r14,rdx
        jo        near ptr M00_L13
        inc       r13d
        cmp       r13d,r15d
        jae       short M00_L02
        jmp       short M00_L03
 M00_L05:
        mov       ecx,11
-       call      qword ptr [7FFB96137E58]
+       call      qword ptr [7FFB96157E58]
        int       3
 M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,24C20001208
+       mov       rdx,242A1801208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       call      qword ptr [7FFB95F16BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,24C20001210
+       call      qword ptr [7FFB95F36BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,242A1801210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFB9656F258]
+       call      qword ptr [7FFB9657EE08]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFB95E609F0
+       mov       r11,7FFB95E809F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFB95E609F8
+       mov       r11,7FFB95E809F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E60A00
+       mov       r11,7FFB95E80A00
        call      qword ptr [r11]
        mov       edx,eax
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        add       rax,r14
        jo        short M00_L11
        mov       r14,rax
        jmp       short M00_L10
        call      CORINFO_HELP_OVERFLOW
        int       3
 M00_L12:
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E60A08
+       mov       r11,7FFB95E80A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E60A08
+       mov       r11,7FFB95E80A08
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        movzx     eax,dl
        ret
 ; Total bytes of code 4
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
-       call      qword ptr [7FFB965E5B18]
+       call      qword ptr [7FFB96605B00]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSum_Enumerable_Sum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum_Enumerable_Sum()
        push      rbp
        push      r15
        push      r14
        push      r13
        push      r12
        push      rdi
        push      rsi
        push      rbx
        sub       rsp,28
        lea       rbp,[rsp+60]
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
-       mov       rcx,24C20001210
+       mov       rcx,1E919401210
        mov       rdi,[rcx]
        test      rdi,rdi
        je        near ptr M00_L06
        add       r14,rdx
        jo        near ptr M00_L13
        inc       r13d
        cmp       r13d,r15d
        jae       short M00_L02
        jmp       short M00_L03
 M00_L05:
        mov       ecx,11
-       call      qword ptr [7FFB96137E58]
+       call      qword ptr [7FFB96147E58]
        int       3
 M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,24C20001208
+       mov       rdx,1E919401208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       call      qword ptr [7FFB95F16BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,24C20001210
+       call      qword ptr [7FFB95F26BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,1E919401210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFB9656F258]
+       call      qword ptr [7FFB9657F210]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFB95E609F0
+       mov       r11,7FFB95E709F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFB95E609F8
+       mov       r11,7FFB95E709F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E60A00
+       mov       r11,7FFB95E70A00
        call      qword ptr [r11]
        mov       edx,eax
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        add       rax,r14
        jo        short M00_L11
        mov       r14,rax
        jmp       short M00_L10
        call      CORINFO_HELP_OVERFLOW
        int       3
 M00_L12:
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E60A08
+       mov       r11,7FFB95E70A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E60A08
+       mov       r11,7FFB95E70A08
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        movzx     eax,dl
        ret
 ; Total bytes of code 4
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
-       call      qword ptr [7FFB965E5B18]
+       call      qword ptr [7FFB965F5AD0]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSum_Enumerable_Sum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum_Enumerable_Sum()
        push      rbp
        push      r15
        push      r14
        push      r13
        push      r12
        push      rdi
        push      rsi
        push      rbx
        sub       rsp,28
        lea       rbp,[rsp+60]
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
-       mov       rcx,24C20001210
+       mov       rcx,215E2C01210
        mov       rdi,[rcx]
        test      rdi,rdi
        je        near ptr M00_L06
        add       r14,rdx
        jo        near ptr M00_L13
        inc       r13d
        cmp       r13d,r15d
        jae       short M00_L02
        jmp       short M00_L03
 M00_L05:
        mov       ecx,11
-       call      qword ptr [7FFB96137E58]
+       call      qword ptr [7FFB96157E58]
        int       3
 M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,24C20001208
+       mov       rdx,215E2C01208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       call      qword ptr [7FFB95F16BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,24C20001210
+       call      qword ptr [7FFB95F36BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,215E2C01210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFB9656F258]
+       call      qword ptr [7FFB9658F0A8]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFB95E609F0
+       mov       r11,7FFB95E809F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFB95E609F8
+       mov       r11,7FFB95E809F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E60A00
+       mov       r11,7FFB95E80A00
        call      qword ptr [r11]
        mov       edx,eax
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        add       rax,r14
        jo        short M00_L11
        mov       r14,rax
        jmp       short M00_L10
        call      CORINFO_HELP_OVERFLOW
        int       3
 M00_L12:
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E60A08
+       mov       r11,7FFB95E80A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E60A08
+       mov       r11,7FFB95E80A08
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        movzx     eax,dl
        ret
 ; Total bytes of code 4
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
-       call      qword ptr [7FFB965E5B18]
+       call      qword ptr [7FFB96605B18]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSum_Enumerable_Sum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum_Enumerable_Sum()
        push      rbp
        push      r15
        push      r14
        push      r13
        push      r12
        push      rdi
        push      rsi
        push      rbx
        sub       rsp,28
        lea       rbp,[rsp+60]
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
-       mov       rcx,242A1801210
+       mov       rcx,1E919401210
        mov       rdi,[rcx]
        test      rdi,rdi
        je        near ptr M00_L06
        add       r14,rdx
        jo        near ptr M00_L13
        inc       r13d
        cmp       r13d,r15d
        jae       short M00_L02
        jmp       short M00_L03
 M00_L05:
        mov       ecx,11
-       call      qword ptr [7FFB96157E58]
+       call      qword ptr [7FFB96147E58]
        int       3
 M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,242A1801208
+       mov       rdx,1E919401208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       call      qword ptr [7FFB95F36BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,242A1801210
+       call      qword ptr [7FFB95F26BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,1E919401210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFB9657EE08]
+       call      qword ptr [7FFB9657F210]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFB95E809F0
+       mov       r11,7FFB95E709F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFB95E809F8
+       mov       r11,7FFB95E709F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E80A00
+       mov       r11,7FFB95E70A00
        call      qword ptr [r11]
        mov       edx,eax
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        add       rax,r14
        jo        short M00_L11
        mov       r14,rax
        jmp       short M00_L10
        call      CORINFO_HELP_OVERFLOW
        int       3
 M00_L12:
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E80A08
+       mov       r11,7FFB95E70A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E80A08
+       mov       r11,7FFB95E70A08
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        movzx     eax,dl
        ret
 ; Total bytes of code 4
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
-       call      qword ptr [7FFB96605B00]
+       call      qword ptr [7FFB965F5AD0]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSum_Enumerable_Sum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum_Enumerable_Sum()
        push      rbp
        push      r15
        push      r14
        push      r13
        push      r12
        push      rdi
        push      rsi
        push      rbx
        sub       rsp,28
        lea       rbp,[rsp+60]
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
-       mov       rcx,242A1801210
+       mov       rcx,215E2C01210
        mov       rdi,[rcx]
        test      rdi,rdi
        je        near ptr M00_L06
        mov       ecx,11
        call      qword ptr [7FFB96157E58]
        int       3
 M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,242A1801208
+       mov       rdx,215E2C01208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        call      qword ptr [7FFB95F36BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,242A1801210
+       mov       rcx,215E2C01210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFB9657EE08]
+       call      qword ptr [7FFB9658F0A8]
        int       3
 M00_L09:
        mov       rcx,rsi
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        movzx     eax,dl
        ret
 ; Total bytes of code 4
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
-       call      qword ptr [7FFB96605B00]
+       call      qword ptr [7FFB96605B18]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSum_Enumerable_Sum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum_Enumerable_Sum()
        push      rbp
        push      r15
        push      r14
        push      r13
        push      r12
        push      rdi
        push      rsi
        push      rbx
        sub       rsp,28
        lea       rbp,[rsp+60]
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
-       mov       rcx,1E919401210
+       mov       rcx,215E2C01210
        mov       rdi,[rcx]
        test      rdi,rdi
        je        near ptr M00_L06
        add       r14,rdx
        jo        near ptr M00_L13
        inc       r13d
        cmp       r13d,r15d
        jae       short M00_L02
        jmp       short M00_L03
 M00_L05:
        mov       ecx,11
-       call      qword ptr [7FFB96147E58]
+       call      qword ptr [7FFB96157E58]
        int       3
 M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,1E919401208
+       mov       rdx,215E2C01208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
-       call      qword ptr [7FFB95F26BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,1E919401210
+       call      qword ptr [7FFB95F36BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,215E2C01210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFB9657F210]
+       call      qword ptr [7FFB9658F0A8]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFB95E709F0
+       mov       r11,7FFB95E809F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFB95E709F8
+       mov       r11,7FFB95E809F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E70A00
+       mov       r11,7FFB95E80A00
        call      qword ptr [r11]
        mov       edx,eax
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        add       rax,r14
        jo        short M00_L11
        mov       r14,rax
        jmp       short M00_L10
        call      CORINFO_HELP_OVERFLOW
        int       3
 M00_L12:
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E70A08
+       mov       r11,7FFB95E80A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFB95E70A08
+       mov       r11,7FFB95E80A08
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSum_Enumerable_Sum>b__7_0(Byte)
        movzx     eax,dl
        ret
 ; Total bytes of code 4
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
-       call      qword ptr [7FFB965F5AD0]
+       call      qword ptr [7FFB96605B18]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSum_ForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_ForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_ForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_ForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_ForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_ForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_ForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_ForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_ForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_ForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_ForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_ForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_ForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_ForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_ForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_ForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_ForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_ForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_ForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_ForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_ForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_ForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_ForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_ForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_ForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_ForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_ForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_ForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for Fast_SumForEach_ForComparison method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for Fast_SumForEach_ForComparison method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for Fast_SumForEach_ForComparison method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for Fast_SumForEach_ForComparison method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for Fast_SumForEach_ForComparison method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for Fast_SumForEach_ForComparison method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for Fast_SumForEach_ForComparison method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for Fast_SumForEach_ForComparison method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for Fast_SumForEach_ForComparison method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for Fast_SumForEach_ForComparison method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for Fast_SumForEach_ForComparison method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for Fast_SumForEach_ForComparison method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for Fast_SumForEach_ForComparison method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for Fast_SumForEach_ForComparison method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for Fast_SumForEach_ForComparison method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for Fast_SumForEach_ForComparison method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for Fast_SumForEach_ForComparison method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for Fast_SumForEach_ForComparison method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for Fast_SumForEach_ForComparison method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for Fast_SumForEach_ForComparison method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for Fast_SumForEach_ForComparison method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for Fast_SumForEach_ForComparison method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for Fast_SumForEach_ForComparison method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for Fast_SumForEach_ForComparison method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for Fast_SumForEach_ForComparison method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for Fast_SumForEach_ForComparison method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for Fast_SumForEach_ForComparison method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for Fast_SumForEach_ForComparison method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_Span method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_Span method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_Span method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_Span method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_Span method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_Span method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_Span method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_Span method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_Span method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_Span method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_Span method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_Span method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_Span method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_Span method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_Span method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_Span method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_Span method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_Span method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_Span method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_Span method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_Span method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_Span method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_Span method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_Span method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_Span method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_Span method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_Span method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum_Span method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
