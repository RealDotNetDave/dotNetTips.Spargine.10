## DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark-20261219-193644
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
mov       rax,[rbx+90]
        mov       [rax+18],rdx
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M00_L06:
        xor       ecx,ecx
-       call      qword ptr [7FFD6E577270]
+       call      qword ptr [7FFD6E577360]
        mov       rsi,rax
        jmp       near ptr M00_L00
 M00_L07:
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum()
        push      rsi
        push      rbx
        sub       rsp,28
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
        test      rsi,rsi
-       je        near ptr M00_L06
+       je        near ptr M00_L07
 M00_L00:
        mov       eax,[rsi+8]
        xor       ecx,ecx
        xor       edx,edx
        cmp       eax,20
-       jl        near ptr M00_L10
+       jl        near ptr M00_L09
        vxorps    ymm0,ymm0,ymm0
        vxorps    ymm1,ymm1,ymm1
        lea       rdx,[rsi+10]
        cmp       eax,100
-       jge       short M00_L07
-M00_L01:
-       lea       r8d,[rax-20]
-       cmp       ecx,r8d
-       jg        short M00_L03
-M00_L02:
-       movsxd    r10,ecx
-       vmovups   ymm2,[rdx+r10]
-       vpsadbw   ymm2,ymm2,ymm1
-       vpaddq    ymm0,ymm2,ymm0
-       add       ecx,20
-       cmp       ecx,r8d
-       jle       short M00_L02
-M00_L03:
-       vmovaps   ymm1,ymm0
-       vextracti128 xmm0,ymm0,1
-       vpaddq    xmm0,xmm0,xmm1
-       vpsrldq   xmm1,xmm0,8
-       vpaddq    xmm0,xmm1,xmm0
-       vmovq     rdx,xmm0
-M00_L04:
-       cmp       ecx,eax
-       jl        near ptr M00_L15
-M00_L05:
-       mov       rax,[rbx+90]
-       mov       [rax+18],rdx
-       vzeroupper
-       add       rsp,28
-       pop       rbx
-       pop       rsi
-       ret
-M00_L06:
-       xor       ecx,ecx
-       call      qword ptr [7FFD6E577270]
-       mov       rsi,rax
-       jmp       near ptr M00_L00
-M00_L07:
+       jl        near ptr M00_L03
        vxorps    ymm2,ymm2,ymm2
        vxorps    ymm3,ymm3,ymm3
        vxorps    ymm4,ymm4,ymm4
        lea       r8d,[rax-80]
        test      r8d,r8d
-       jl        short M00_L09
-M00_L08:
+       jl        short M00_L02
+M00_L01:
        movsxd    r10,ecx
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm0,ymm5,ymm0
        lea       r10d,[rcx+20]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm2,ymm5,ymm2
        lea       r10d,[rcx+40]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm3,ymm5,ymm3
        lea       r10d,[rcx+60]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm4,ymm5,ymm4
        add       ecx,80
        cmp       ecx,r8d
-       jle       short M00_L08
-M00_L09:
+       jle       short M00_L01
+M00_L02:
        vpaddq    ymm0,ymm0,ymm2
        vpaddq    ymm2,ymm3,ymm4
        vpaddq    ymm0,ymm2,ymm0
-       jmp       near ptr M00_L01
-M00_L10:
+M00_L03:
+       lea       r8d,[rax-20]
+       cmp       ecx,r8d
+       jle       short M00_L08
+M00_L04:
+       vmovaps   ymm1,ymm0
+       vextracti128 xmm0,ymm0,1
+       vpaddq    xmm0,xmm0,xmm1
+       vpsrldq   xmm1,xmm0,8
+       vpaddq    xmm0,xmm1,xmm0
+       vmovq     rdx,xmm0
+M00_L05:
+       cmp       ecx,eax
+       jl        near ptr M00_L14
+M00_L06:
+       mov       rax,[rbx+90]
+       mov       [rax+18],rdx
+       vzeroupper
+       add       rsp,28
+       pop       rbx
+       pop       rsi
+       ret
+M00_L07:
+       xor       ecx,ecx
+       call      qword ptr [7FFD6E557360]
+       mov       rsi,rax
+       jmp       near ptr M00_L00
+M00_L08:
+       movsxd    r8,ecx
+       vmovups   ymm2,[rdx+r8]
+       vpsadbw   ymm2,ymm2,ymm1
+       vpaddq    ymm0,ymm2,ymm0
+       add       ecx,20
+       lea       r8d,[rax-20]
+       cmp       ecx,r8d
+       jle       short M00_L08
+       jmp       short M00_L04
+M00_L09:
        cmp       eax,10
-       jl        near ptr M00_L04
+       jl        short M00_L05
        vxorps    xmm0,xmm0,xmm0
        lea       rdx,[rsi+10]
        lea       r8d,[rax-10]
        test      r8d,r8d
-       jl        short M00_L12
-M00_L11:
+       jl        short M00_L11
+M00_L10:
        movsxd    r10,ecx
        vmovups   xmm1,[rdx+r10]
        vxorps    xmm2,xmm2,xmm2
        vpsadbw   xmm1,xmm1,xmm2
        vpaddq    xmm0,xmm1,xmm0
        add       ecx,10
        cmp       ecx,r8d
-       jle       short M00_L11
-M00_L12:
+       jle       short M00_L10
+M00_L11:
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     rdx,xmm0
-       jmp       near ptr M00_L04
-M00_L13:
+       jmp       near ptr M00_L05
+M00_L12:
        mov       r8d,ecx
        movzx     r8d,byte ptr [rsi+r8+10]
        add       rdx,r8
        inc       ecx
        cmp       ecx,eax
-       jl        short M00_L13
-       jmp       near ptr M00_L05
-M00_L14:
+       jl        short M00_L12
+       jmp       near ptr M00_L06
+M00_L13:
        mov       r8d,ecx
        movzx     r8d,byte ptr [rsi+r8+10]
        add       r8,rdx
        mov       rdx,r8
        inc       ecx
        cmp       ecx,eax
-       jl        short M00_L14
-       jmp       near ptr M00_L05
-M00_L15:
+       jl        short M00_L13
+       jmp       near ptr M00_L06
+M00_L14:
        test      ecx,ecx
-       jl        short M00_L14
+       jl        short M00_L13
        mov       r8d,[rsi+8]
-       jmp       short M00_L13
-; Total bytes of code 429
+       jmp       short M00_L12
+; Total bytes of code 430
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum()
        push      rsi
        push      rbx
        sub       rsp,28
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
        test      rsi,rsi
-       je        near ptr M00_L06
+       je        near ptr M00_L07
 M00_L00:
        mov       eax,[rsi+8]
        xor       ecx,ecx
        xor       edx,edx
        cmp       eax,20
-       jl        near ptr M00_L10
+       jl        near ptr M00_L09
        vxorps    ymm0,ymm0,ymm0
        vxorps    ymm1,ymm1,ymm1
        lea       rdx,[rsi+10]
        cmp       eax,100
-       jge       short M00_L07
-M00_L01:
-       lea       r8d,[rax-20]
-       cmp       ecx,r8d
-       jg        short M00_L03
-M00_L02:
-       movsxd    r10,ecx
-       vmovups   ymm2,[rdx+r10]
-       vpsadbw   ymm2,ymm2,ymm1
-       vpaddq    ymm0,ymm2,ymm0
-       add       ecx,20
-       cmp       ecx,r8d
-       jle       short M00_L02
-M00_L03:
-       vmovaps   ymm1,ymm0
-       vextracti128 xmm0,ymm0,1
-       vpaddq    xmm0,xmm0,xmm1
-       vpsrldq   xmm1,xmm0,8
-       vpaddq    xmm0,xmm1,xmm0
-       vmovq     rdx,xmm0
-M00_L04:
-       cmp       ecx,eax
-       jl        near ptr M00_L15
-M00_L05:
-       mov       rax,[rbx+90]
-       mov       [rax+18],rdx
-       vzeroupper
-       add       rsp,28
-       pop       rbx
-       pop       rsi
-       ret
-M00_L06:
-       xor       ecx,ecx
-       call      qword ptr [7FFD6E577270]
-       mov       rsi,rax
-       jmp       near ptr M00_L00
-M00_L07:
+       jl        near ptr M00_L03
        vxorps    ymm2,ymm2,ymm2
        vxorps    ymm3,ymm3,ymm3
        vxorps    ymm4,ymm4,ymm4
        lea       r8d,[rax-80]
        test      r8d,r8d
-       jl        short M00_L09
-M00_L08:
+       jl        short M00_L02
+M00_L01:
        movsxd    r10,ecx
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm0,ymm5,ymm0
        lea       r10d,[rcx+20]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm2,ymm5,ymm2
        lea       r10d,[rcx+40]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm3,ymm5,ymm3
        lea       r10d,[rcx+60]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm4,ymm5,ymm4
        add       ecx,80
        cmp       ecx,r8d
-       jle       short M00_L08
-M00_L09:
+       jle       short M00_L01
+M00_L02:
        vpaddq    ymm0,ymm0,ymm2
        vpaddq    ymm2,ymm3,ymm4
        vpaddq    ymm0,ymm2,ymm0
-       jmp       near ptr M00_L01
-M00_L10:
+M00_L03:
+       lea       r8d,[rax-20]
+       cmp       ecx,r8d
+       jle       short M00_L08
+M00_L04:
+       vmovaps   ymm1,ymm0
+       vextracti128 xmm0,ymm0,1
+       vpaddq    xmm0,xmm0,xmm1
+       vpsrldq   xmm1,xmm0,8
+       vpaddq    xmm0,xmm1,xmm0
+       vmovq     rdx,xmm0
+M00_L05:
+       cmp       ecx,eax
+       jl        near ptr M00_L14
+M00_L06:
+       mov       rax,[rbx+90]
+       mov       [rax+18],rdx
+       vzeroupper
+       add       rsp,28
+       pop       rbx
+       pop       rsi
+       ret
+M00_L07:
+       xor       ecx,ecx
+       call      qword ptr [7FFD6E547348]
+       mov       rsi,rax
+       jmp       near ptr M00_L00
+M00_L08:
+       movsxd    r8,ecx
+       vmovups   ymm2,[rdx+r8]
+       vpsadbw   ymm2,ymm2,ymm1
+       vpaddq    ymm0,ymm2,ymm0
+       add       ecx,20
+       lea       r8d,[rax-20]
+       cmp       ecx,r8d
+       jle       short M00_L08
+       jmp       short M00_L04
+M00_L09:
        cmp       eax,10
-       jl        near ptr M00_L04
+       jl        short M00_L05
        vxorps    xmm0,xmm0,xmm0
        lea       rdx,[rsi+10]
        lea       r8d,[rax-10]
        test      r8d,r8d
-       jl        short M00_L12
-M00_L11:
+       jl        short M00_L11
+M00_L10:
        movsxd    r10,ecx
        vmovups   xmm1,[rdx+r10]
        vxorps    xmm2,xmm2,xmm2
        vpsadbw   xmm1,xmm1,xmm2
        vpaddq    xmm0,xmm1,xmm0
        add       ecx,10
        cmp       ecx,r8d
-       jle       short M00_L11
-M00_L12:
+       jle       short M00_L10
+M00_L11:
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     rdx,xmm0
-       jmp       near ptr M00_L04
-M00_L13:
+       jmp       near ptr M00_L05
+M00_L12:
        mov       r8d,ecx
        movzx     r8d,byte ptr [rsi+r8+10]
        add       rdx,r8
        inc       ecx
        cmp       ecx,eax
-       jl        short M00_L13
-       jmp       near ptr M00_L05
-M00_L14:
+       jl        short M00_L12
+       jmp       near ptr M00_L06
+M00_L13:
        mov       r8d,ecx
        movzx     r8d,byte ptr [rsi+r8+10]
        add       r8,rdx
        mov       rdx,r8
        inc       ecx
        cmp       ecx,eax
-       jl        short M00_L14
-       jmp       near ptr M00_L05
-M00_L15:
+       jl        short M00_L13
+       jmp       near ptr M00_L06
+M00_L14:
        test      ecx,ecx
-       jl        short M00_L14
+       jl        short M00_L13
        mov       r8d,[rsi+8]
-       jmp       short M00_L13
-; Total bytes of code 429
+       jmp       short M00_L12
+; Total bytes of code 430
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum()
        push      rsi
        push      rbx
        sub       rsp,28
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
        test      rsi,rsi
-       je        near ptr M00_L06
+       je        near ptr M00_L07
 M00_L00:
        mov       eax,[rsi+8]
        xor       ecx,ecx
        xor       edx,edx
        cmp       eax,20
-       jl        near ptr M00_L10
+       jl        near ptr M00_L09
        vxorps    ymm0,ymm0,ymm0
        vxorps    ymm1,ymm1,ymm1
        lea       rdx,[rsi+10]
        cmp       eax,100
-       jge       short M00_L07
-M00_L01:
-       lea       r8d,[rax-20]
-       cmp       ecx,r8d
-       jg        short M00_L03
-M00_L02:
-       movsxd    r10,ecx
-       vmovups   ymm2,[rdx+r10]
-       vpsadbw   ymm2,ymm2,ymm1
-       vpaddq    ymm0,ymm2,ymm0
-       add       ecx,20
-       cmp       ecx,r8d
-       jle       short M00_L02
-M00_L03:
-       vmovaps   ymm1,ymm0
-       vextracti128 xmm0,ymm0,1
-       vpaddq    xmm0,xmm0,xmm1
-       vpsrldq   xmm1,xmm0,8
-       vpaddq    xmm0,xmm1,xmm0
-       vmovq     rdx,xmm0
-M00_L04:
-       cmp       ecx,eax
-       jl        near ptr M00_L15
-M00_L05:
-       mov       rax,[rbx+90]
-       mov       [rax+18],rdx
-       vzeroupper
-       add       rsp,28
-       pop       rbx
-       pop       rsi
-       ret
-M00_L06:
-       xor       ecx,ecx
-       call      qword ptr [7FFD6E577270]
-       mov       rsi,rax
-       jmp       near ptr M00_L00
-M00_L07:
+       jl        near ptr M00_L03
        vxorps    ymm2,ymm2,ymm2
        vxorps    ymm3,ymm3,ymm3
        vxorps    ymm4,ymm4,ymm4
        lea       r8d,[rax-80]
        test      r8d,r8d
-       jl        short M00_L09
-M00_L08:
+       jl        short M00_L02
+M00_L01:
        movsxd    r10,ecx
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm0,ymm5,ymm0
        lea       r10d,[rcx+20]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm2,ymm5,ymm2
        lea       r10d,[rcx+40]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm3,ymm5,ymm3
        lea       r10d,[rcx+60]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm4,ymm5,ymm4
        add       ecx,80
        cmp       ecx,r8d
-       jle       short M00_L08
-M00_L09:
+       jle       short M00_L01
+M00_L02:
        vpaddq    ymm0,ymm0,ymm2
        vpaddq    ymm2,ymm3,ymm4
        vpaddq    ymm0,ymm2,ymm0
-       jmp       near ptr M00_L01
-M00_L10:
+M00_L03:
+       lea       r8d,[rax-20]
+       cmp       ecx,r8d
+       jle       short M00_L08
+M00_L04:
+       vmovaps   ymm1,ymm0
+       vextracti128 xmm0,ymm0,1
+       vpaddq    xmm0,xmm0,xmm1
+       vpsrldq   xmm1,xmm0,8
+       vpaddq    xmm0,xmm1,xmm0
+       vmovq     rdx,xmm0
+M00_L05:
+       cmp       ecx,eax
+       jl        near ptr M00_L14
+M00_L06:
+       mov       rax,[rbx+90]
+       mov       [rax+18],rdx
+       vzeroupper
+       add       rsp,28
+       pop       rbx
+       pop       rsi
+       ret
+M00_L07:
+       xor       ecx,ecx
+       call      qword ptr [7FFD6E557348]
+       mov       rsi,rax
+       jmp       near ptr M00_L00
+M00_L08:
+       movsxd    r8,ecx
+       vmovups   ymm2,[rdx+r8]
+       vpsadbw   ymm2,ymm2,ymm1
+       vpaddq    ymm0,ymm2,ymm0
+       add       ecx,20
+       lea       r8d,[rax-20]
+       cmp       ecx,r8d
+       jle       short M00_L08
+       jmp       short M00_L04
+M00_L09:
        cmp       eax,10
-       jl        near ptr M00_L04
+       jl        short M00_L05
        vxorps    xmm0,xmm0,xmm0
        lea       rdx,[rsi+10]
        lea       r8d,[rax-10]
        test      r8d,r8d
-       jl        short M00_L12
-M00_L11:
+       jl        short M00_L11
+M00_L10:
        movsxd    r10,ecx
        vmovups   xmm1,[rdx+r10]
        vxorps    xmm2,xmm2,xmm2
        vpsadbw   xmm1,xmm1,xmm2
        vpaddq    xmm0,xmm1,xmm0
        add       ecx,10
        cmp       ecx,r8d
-       jle       short M00_L11
-M00_L12:
+       jle       short M00_L10
+M00_L11:
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     rdx,xmm0
-       jmp       near ptr M00_L04
-M00_L13:
+       jmp       near ptr M00_L05
+M00_L12:
        mov       r8d,ecx
        movzx     r8d,byte ptr [rsi+r8+10]
        add       rdx,r8
        inc       ecx
        cmp       ecx,eax
-       jl        short M00_L13
-       jmp       near ptr M00_L05
-M00_L14:
+       jl        short M00_L12
+       jmp       near ptr M00_L06
+M00_L13:
        mov       r8d,ecx
        movzx     r8d,byte ptr [rsi+r8+10]
        add       r8,rdx
        mov       rdx,r8
        inc       ecx
        cmp       ecx,eax
-       jl        short M00_L14
-       jmp       near ptr M00_L05
-M00_L15:
+       jl        short M00_L13
+       jmp       near ptr M00_L06
+M00_L14:
        test      ecx,ecx
-       jl        short M00_L14
+       jl        short M00_L13
        mov       r8d,[rsi+8]
-       jmp       short M00_L13
-; Total bytes of code 429
+       jmp       short M00_L12
+; Total bytes of code 430
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum()
        push      rsi
        push      rbx
        sub       rsp,28
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
        test      rsi,rsi
-       je        near ptr M00_L06
+       je        near ptr M00_L07
 M00_L00:
        mov       eax,[rsi+8]
        xor       ecx,ecx
        xor       edx,edx
        cmp       eax,20
-       jl        near ptr M00_L10
+       jl        near ptr M00_L09
        vxorps    ymm0,ymm0,ymm0
        vxorps    ymm1,ymm1,ymm1
        lea       rdx,[rsi+10]
        cmp       eax,100
-       jge       short M00_L07
-M00_L01:
-       lea       r8d,[rax-20]
-       cmp       ecx,r8d
-       jg        short M00_L03
-M00_L02:
-       movsxd    r10,ecx
-       vmovups   ymm2,[rdx+r10]
-       vpsadbw   ymm2,ymm2,ymm1
-       vpaddq    ymm0,ymm2,ymm0
-       add       ecx,20
-       cmp       ecx,r8d
-       jle       short M00_L02
-M00_L03:
-       vmovaps   ymm1,ymm0
-       vextracti128 xmm0,ymm0,1
-       vpaddq    xmm0,xmm0,xmm1
-       vpsrldq   xmm1,xmm0,8
-       vpaddq    xmm0,xmm1,xmm0
-       vmovq     rdx,xmm0
-M00_L04:
-       cmp       ecx,eax
-       jl        near ptr M00_L15
-M00_L05:
-       mov       rax,[rbx+90]
-       mov       [rax+18],rdx
-       vzeroupper
-       add       rsp,28
-       pop       rbx
-       pop       rsi
-       ret
-M00_L06:
-       xor       ecx,ecx
-       call      qword ptr [7FFD6E577270]
-       mov       rsi,rax
-       jmp       near ptr M00_L00
-M00_L07:
+       jl        near ptr M00_L03
        vxorps    ymm2,ymm2,ymm2
        vxorps    ymm3,ymm3,ymm3
        vxorps    ymm4,ymm4,ymm4
        lea       r8d,[rax-80]
        test      r8d,r8d
-       jl        short M00_L09
-M00_L08:
+       jl        short M00_L02
+M00_L01:
        movsxd    r10,ecx
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm0,ymm5,ymm0
        lea       r10d,[rcx+20]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm2,ymm5,ymm2
        lea       r10d,[rcx+40]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm3,ymm5,ymm3
        lea       r10d,[rcx+60]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm4,ymm5,ymm4
        add       ecx,80
        cmp       ecx,r8d
-       jle       short M00_L08
-M00_L09:
+       jle       short M00_L01
+M00_L02:
        vpaddq    ymm0,ymm0,ymm2
        vpaddq    ymm2,ymm3,ymm4
        vpaddq    ymm0,ymm2,ymm0
-       jmp       near ptr M00_L01
-M00_L10:
+M00_L03:
+       lea       r8d,[rax-20]
+       cmp       ecx,r8d
+       jle       short M00_L08
+M00_L04:
+       vmovaps   ymm1,ymm0
+       vextracti128 xmm0,ymm0,1
+       vpaddq    xmm0,xmm0,xmm1
+       vpsrldq   xmm1,xmm0,8
+       vpaddq    xmm0,xmm1,xmm0
+       vmovq     rdx,xmm0
+M00_L05:
+       cmp       ecx,eax
+       jl        near ptr M00_L14
+M00_L06:
+       mov       rax,[rbx+90]
+       mov       [rax+18],rdx
+       vzeroupper
+       add       rsp,28
+       pop       rbx
+       pop       rsi
+       ret
+M00_L07:
+       xor       ecx,ecx
+       call      qword ptr [7FFD6E567330]
+       mov       rsi,rax
+       jmp       near ptr M00_L00
+M00_L08:
+       movsxd    r8,ecx
+       vmovups   ymm2,[rdx+r8]
+       vpsadbw   ymm2,ymm2,ymm1
+       vpaddq    ymm0,ymm2,ymm0
+       add       ecx,20
+       lea       r8d,[rax-20]
+       cmp       ecx,r8d
+       jle       short M00_L08
+       jmp       short M00_L04
+M00_L09:
        cmp       eax,10
-       jl        near ptr M00_L04
+       jl        short M00_L05
        vxorps    xmm0,xmm0,xmm0
        lea       rdx,[rsi+10]
        lea       r8d,[rax-10]
        test      r8d,r8d
-       jl        short M00_L12
-M00_L11:
+       jl        short M00_L11
+M00_L10:
        movsxd    r10,ecx
        vmovups   xmm1,[rdx+r10]
        vxorps    xmm2,xmm2,xmm2
        vpsadbw   xmm1,xmm1,xmm2
        vpaddq    xmm0,xmm1,xmm0
        add       ecx,10
        cmp       ecx,r8d
-       jle       short M00_L11
-M00_L12:
+       jle       short M00_L10
+M00_L11:
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     rdx,xmm0
-       jmp       near ptr M00_L04
-M00_L13:
+       jmp       near ptr M00_L05
+M00_L12:
        mov       r8d,ecx
        movzx     r8d,byte ptr [rsi+r8+10]
        add       rdx,r8
        inc       ecx
        cmp       ecx,eax
-       jl        short M00_L13
-       jmp       near ptr M00_L05
-M00_L14:
+       jl        short M00_L12
+       jmp       near ptr M00_L06
+M00_L13:
        mov       r8d,ecx
        movzx     r8d,byte ptr [rsi+r8+10]
        add       r8,rdx
        mov       rdx,r8
        inc       ecx
        cmp       ecx,eax
-       jl        short M00_L14
-       jmp       near ptr M00_L05
-M00_L15:
+       jl        short M00_L13
+       jmp       near ptr M00_L06
+M00_L14:
        test      ecx,ecx
-       jl        short M00_L14
+       jl        short M00_L13
        mov       r8d,[rsi+8]
-       jmp       short M00_L13
-; Total bytes of code 429
+       jmp       short M00_L12
+; Total bytes of code 430
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum()
        push      rsi
        push      rbx
        sub       rsp,28
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
        test      rsi,rsi
-       je        near ptr M00_L06
+       je        near ptr M00_L07
 M00_L00:
        mov       eax,[rsi+8]
        xor       ecx,ecx
        xor       edx,edx
        cmp       eax,20
-       jl        near ptr M00_L10
+       jl        near ptr M00_L09
        vxorps    ymm0,ymm0,ymm0
        vxorps    ymm1,ymm1,ymm1
        lea       rdx,[rsi+10]
        cmp       eax,100
-       jge       short M00_L07
-M00_L01:
-       lea       r8d,[rax-20]
-       cmp       ecx,r8d
-       jg        short M00_L03
-M00_L02:
-       movsxd    r10,ecx
-       vmovups   ymm2,[rdx+r10]
-       vpsadbw   ymm2,ymm2,ymm1
-       vpaddq    ymm0,ymm2,ymm0
-       add       ecx,20
-       cmp       ecx,r8d
-       jle       short M00_L02
-M00_L03:
-       vmovaps   ymm1,ymm0
-       vextracti128 xmm0,ymm0,1
-       vpaddq    xmm0,xmm0,xmm1
-       vpsrldq   xmm1,xmm0,8
-       vpaddq    xmm0,xmm1,xmm0
-       vmovq     rdx,xmm0
-M00_L04:
-       cmp       ecx,eax
-       jl        near ptr M00_L15
-M00_L05:
-       mov       rax,[rbx+90]
-       mov       [rax+18],rdx
-       vzeroupper
-       add       rsp,28
-       pop       rbx
-       pop       rsi
-       ret
-M00_L06:
-       xor       ecx,ecx
-       call      qword ptr [7FFD6E577270]
-       mov       rsi,rax
-       jmp       near ptr M00_L00
-M00_L07:
+       jl        near ptr M00_L03
        vxorps    ymm2,ymm2,ymm2
        vxorps    ymm3,ymm3,ymm3
        vxorps    ymm4,ymm4,ymm4
        lea       r8d,[rax-80]
        test      r8d,r8d
-       jl        short M00_L09
-M00_L08:
+       jl        short M00_L02
+M00_L01:
        movsxd    r10,ecx
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm0,ymm5,ymm0
        lea       r10d,[rcx+20]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm2,ymm5,ymm2
        lea       r10d,[rcx+40]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm3,ymm5,ymm3
        lea       r10d,[rcx+60]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm4,ymm5,ymm4
        add       ecx,80
        cmp       ecx,r8d
-       jle       short M00_L08
-M00_L09:
+       jle       short M00_L01
+M00_L02:
        vpaddq    ymm0,ymm0,ymm2
        vpaddq    ymm2,ymm3,ymm4
        vpaddq    ymm0,ymm2,ymm0
-       jmp       near ptr M00_L01
-M00_L10:
+M00_L03:
+       lea       r8d,[rax-20]
+       cmp       ecx,r8d
+       jle       short M00_L08
+M00_L04:
+       vmovaps   ymm1,ymm0
+       vextracti128 xmm0,ymm0,1
+       vpaddq    xmm0,xmm0,xmm1
+       vpsrldq   xmm1,xmm0,8
+       vpaddq    xmm0,xmm1,xmm0
+       vmovq     rdx,xmm0
+M00_L05:
+       cmp       ecx,eax
+       jl        near ptr M00_L14
+M00_L06:
+       mov       rax,[rbx+90]
+       mov       [rax+18],rdx
+       vzeroupper
+       add       rsp,28
+       pop       rbx
+       pop       rsi
+       ret
+M00_L07:
+       xor       ecx,ecx
+       call      qword ptr [7FFD6E557348]
+       mov       rsi,rax
+       jmp       near ptr M00_L00
+M00_L08:
+       movsxd    r8,ecx
+       vmovups   ymm2,[rdx+r8]
+       vpsadbw   ymm2,ymm2,ymm1
+       vpaddq    ymm0,ymm2,ymm0
+       add       ecx,20
+       lea       r8d,[rax-20]
+       cmp       ecx,r8d
+       jle       short M00_L08
+       jmp       short M00_L04
+M00_L09:
        cmp       eax,10
-       jl        near ptr M00_L04
+       jl        short M00_L05
        vxorps    xmm0,xmm0,xmm0
        lea       rdx,[rsi+10]
        lea       r8d,[rax-10]
        test      r8d,r8d
-       jl        short M00_L12
-M00_L11:
+       jl        short M00_L11
+M00_L10:
        movsxd    r10,ecx
        vmovups   xmm1,[rdx+r10]
        vxorps    xmm2,xmm2,xmm2
        vpsadbw   xmm1,xmm1,xmm2
        vpaddq    xmm0,xmm1,xmm0
        add       ecx,10
        cmp       ecx,r8d
-       jle       short M00_L11
-M00_L12:
+       jle       short M00_L10
+M00_L11:
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     rdx,xmm0
-       jmp       near ptr M00_L04
-M00_L13:
+       jmp       near ptr M00_L05
+M00_L12:
        mov       r8d,ecx
        movzx     r8d,byte ptr [rsi+r8+10]
        add       rdx,r8
        inc       ecx
        cmp       ecx,eax
-       jl        short M00_L13
-       jmp       near ptr M00_L05
-M00_L14:
+       jl        short M00_L12
+       jmp       near ptr M00_L06
+M00_L13:
        mov       r8d,ecx
        movzx     r8d,byte ptr [rsi+r8+10]
        add       r8,rdx
        mov       rdx,r8
        inc       ecx
        cmp       ecx,eax
-       jl        short M00_L14
-       jmp       near ptr M00_L05
-M00_L15:
+       jl        short M00_L13
+       jmp       near ptr M00_L06
+M00_L14:
        test      ecx,ecx
-       jl        short M00_L14
+       jl        short M00_L13
        mov       r8d,[rsi+8]
-       jmp       short M00_L13
-; Total bytes of code 429
+       jmp       short M00_L12
+; Total bytes of code 430
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum()
        push      rsi
        push      rbx
        sub       rsp,28
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
        test      rsi,rsi
-       je        near ptr M00_L06
+       je        near ptr M00_L07
 M00_L00:
        mov       eax,[rsi+8]
        xor       ecx,ecx
        xor       edx,edx
        cmp       eax,20
-       jl        near ptr M00_L10
+       jl        near ptr M00_L09
        vxorps    ymm0,ymm0,ymm0
        vxorps    ymm1,ymm1,ymm1
        lea       rdx,[rsi+10]
        cmp       eax,100
-       jge       short M00_L07
-M00_L01:
-       lea       r8d,[rax-20]
-       cmp       ecx,r8d
-       jg        short M00_L03
-M00_L02:
-       movsxd    r10,ecx
-       vmovups   ymm2,[rdx+r10]
-       vpsadbw   ymm2,ymm2,ymm1
-       vpaddq    ymm0,ymm2,ymm0
-       add       ecx,20
-       cmp       ecx,r8d
-       jle       short M00_L02
-M00_L03:
-       vmovaps   ymm1,ymm0
-       vextracti128 xmm0,ymm0,1
-       vpaddq    xmm0,xmm0,xmm1
-       vpsrldq   xmm1,xmm0,8
-       vpaddq    xmm0,xmm1,xmm0
-       vmovq     rdx,xmm0
-M00_L04:
-       cmp       ecx,eax
-       jl        near ptr M00_L15
-M00_L05:
-       mov       rax,[rbx+90]
-       mov       [rax+18],rdx
-       vzeroupper
-       add       rsp,28
-       pop       rbx
-       pop       rsi
-       ret
-M00_L06:
-       xor       ecx,ecx
-       call      qword ptr [7FFD6E577270]
-       mov       rsi,rax
-       jmp       near ptr M00_L00
-M00_L07:
+       jl        near ptr M00_L03
        vxorps    ymm2,ymm2,ymm2
        vxorps    ymm3,ymm3,ymm3
        vxorps    ymm4,ymm4,ymm4
        lea       r8d,[rax-80]
        test      r8d,r8d
-       jl        short M00_L09
-M00_L08:
+       jl        short M00_L02
+M00_L01:
        movsxd    r10,ecx
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm0,ymm5,ymm0
        lea       r10d,[rcx+20]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm2,ymm5,ymm2
        lea       r10d,[rcx+40]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm3,ymm5,ymm3
        lea       r10d,[rcx+60]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm4,ymm5,ymm4
        add       ecx,80
        cmp       ecx,r8d
-       jle       short M00_L08
-M00_L09:
+       jle       short M00_L01
+M00_L02:
        vpaddq    ymm0,ymm0,ymm2
        vpaddq    ymm2,ymm3,ymm4
        vpaddq    ymm0,ymm2,ymm0
-       jmp       near ptr M00_L01
-M00_L10:
+M00_L03:
+       lea       r8d,[rax-20]
+       cmp       ecx,r8d
+       jle       short M00_L08
+M00_L04:
+       vmovaps   ymm1,ymm0
+       vextracti128 xmm0,ymm0,1
+       vpaddq    xmm0,xmm0,xmm1
+       vpsrldq   xmm1,xmm0,8
+       vpaddq    xmm0,xmm1,xmm0
+       vmovq     rdx,xmm0
+M00_L05:
+       cmp       ecx,eax
+       jl        near ptr M00_L14
+M00_L06:
+       mov       rax,[rbx+90]
+       mov       [rax+18],rdx
+       vzeroupper
+       add       rsp,28
+       pop       rbx
+       pop       rsi
+       ret
+M00_L07:
+       xor       ecx,ecx
+       call      qword ptr [7FFD6E577348]
+       mov       rsi,rax
+       jmp       near ptr M00_L00
+M00_L08:
+       movsxd    r8,ecx
+       vmovups   ymm2,[rdx+r8]
+       vpsadbw   ymm2,ymm2,ymm1
+       vpaddq    ymm0,ymm2,ymm0
+       add       ecx,20
+       lea       r8d,[rax-20]
+       cmp       ecx,r8d
+       jle       short M00_L08
+       jmp       short M00_L04
+M00_L09:
        cmp       eax,10
-       jl        near ptr M00_L04
+       jl        short M00_L05
        vxorps    xmm0,xmm0,xmm0
        lea       rdx,[rsi+10]
        lea       r8d,[rax-10]
        test      r8d,r8d
-       jl        short M00_L12
-M00_L11:
+       jl        short M00_L11
+M00_L10:
        movsxd    r10,ecx
        vmovups   xmm1,[rdx+r10]
        vxorps    xmm2,xmm2,xmm2
        vpsadbw   xmm1,xmm1,xmm2
        vpaddq    xmm0,xmm1,xmm0
        add       ecx,10
        cmp       ecx,r8d
-       jle       short M00_L11
-M00_L12:
+       jle       short M00_L10
+M00_L11:
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     rdx,xmm0
-       jmp       near ptr M00_L04
-M00_L13:
+       jmp       near ptr M00_L05
+M00_L12:
        mov       r8d,ecx
        movzx     r8d,byte ptr [rsi+r8+10]
        add       rdx,r8
        inc       ecx
        cmp       ecx,eax
-       jl        short M00_L13
-       jmp       near ptr M00_L05
-M00_L14:
+       jl        short M00_L12
+       jmp       near ptr M00_L06
+M00_L13:
        mov       r8d,ecx
        movzx     r8d,byte ptr [rsi+r8+10]
        add       r8,rdx
        mov       rdx,r8
        inc       ecx
        cmp       ecx,eax
-       jl        short M00_L14
-       jmp       near ptr M00_L05
-M00_L15:
+       jl        short M00_L13
+       jmp       near ptr M00_L06
+M00_L14:
        test      ecx,ecx
-       jl        short M00_L14
+       jl        short M00_L13
        mov       r8d,[rsi+8]
-       jmp       short M00_L13
-; Total bytes of code 429
+       jmp       short M00_L12
+; Total bytes of code 430
```
**Diff for FastSumEnumerable method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSumEnumerable()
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
-       mov       rcx,20563C01210
+       mov       rcx,1DF36801210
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
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
        mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
-       mov       rdx,20563C01208
+       mov       rdx,1DF36801208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
-       call      qword ptr [7FFD6DF26BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,20563C01210
+       call      qword ptr [7FFD6DF06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,1DF36801210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
 M00_L06:
        mov       ecx,11
-       call      qword ptr [7FFD6E14C6F0]
+       call      qword ptr [7FFD6E127E58]
        int       3
 M00_L07:
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
-       mov       r12,rax
+       mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFD6E626430]
+       call      qword ptr [7FFD6E5E61A8]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFD6DE70AB0
+       mov       r11,7FFD6DE509B8
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFD6DE70AB8
+       mov       r11,7FFD6DE509C0
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE70AC0
+       mov       r11,7FFD6DE509C8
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
-       mov       r11,7FFD6DE70AC8
+       mov       r11,7FFD6DE509D0
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE70AC8
+       mov       r11,7FFD6DE509D0
        call      qword ptr [r11]
 M00_L14:
        nop
        add       rsp,28
        ret
-; Total bytes of code 490
+; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
-       call      qword ptr [7FFD6E37E7C0]
+       call      qword ptr [7FFD6E5E5B00]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSumEnumerable method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSumEnumerable()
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
-       mov       rcx,20563C01210
+       mov       rcx,240ADC01210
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
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
        mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
-       mov       rdx,20563C01208
+       mov       rdx,240ADC01208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
-       call      qword ptr [7FFD6DF26BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,20563C01210
+       call      qword ptr [7FFD6DF16BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,240ADC01210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
 M00_L06:
        mov       ecx,11
-       call      qword ptr [7FFD6E14C6F0]
+       call      qword ptr [7FFD6E137E58]
        int       3
 M00_L07:
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
-       mov       r12,rax
+       mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFD6E626430]
+       call      qword ptr [7FFD6E5F6208]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFD6DE70AB0
+       mov       r11,7FFD6DE609B0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFD6DE70AB8
+       mov       r11,7FFD6DE609B8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE70AC0
+       mov       r11,7FFD6DE609C0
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
-       mov       r11,7FFD6DE70AC8
+       mov       r11,7FFD6DE609C8
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE70AC8
+       mov       r11,7FFD6DE609C8
        call      qword ptr [r11]
 M00_L14:
        nop
        add       rsp,28
        ret
-; Total bytes of code 490
+; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
-       call      qword ptr [7FFD6E37E7C0]
+       call      qword ptr [7FFD6E5F5B18]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSumEnumerable method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSumEnumerable()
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
-       mov       rcx,20563C01210
+       mov       rcx,14C57401210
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
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
        mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
-       mov       rdx,20563C01208
+       mov       rdx,14C57401208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
-       call      qword ptr [7FFD6DF26BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,20563C01210
+       call      qword ptr [7FFD6DEF6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,14C57401210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
 M00_L06:
        mov       ecx,11
-       call      qword ptr [7FFD6E14C6F0]
+       call      qword ptr [7FFD6E117E58]
        int       3
 M00_L07:
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
-       mov       r12,rax
+       mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFD6E626430]
+       call      qword ptr [7FFD6E5D61F0]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFD6DE70AB0
+       mov       r11,7FFD6DE409B0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFD6DE70AB8
+       mov       r11,7FFD6DE409B8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE70AC0
+       mov       r11,7FFD6DE409C0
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
-       mov       r11,7FFD6DE70AC8
+       mov       r11,7FFD6DE409C8
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE70AC8
+       mov       r11,7FFD6DE409C8
        call      qword ptr [r11]
 M00_L14:
        nop
        add       rsp,28
        ret
-; Total bytes of code 490
+; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
-       call      qword ptr [7FFD6E37E7C0]
+       call      qword ptr [7FFD6E5D5B30]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSumEnumerable method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSumEnumerable()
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
-       mov       rcx,20563C01210
+       mov       rcx,2C499401210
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
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
        mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
+       call      qword ptr [7FFD6E117E58]
+       int       3
+M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,20563C01208
+       mov       rdx,2C499401208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
-       call      qword ptr [7FFD6DF26BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,20563C01210
+       call      qword ptr [7FFD6DEF6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,2C499401210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
-M00_L06:
-       mov       ecx,11
-       call      qword ptr [7FFD6E14C6F0]
-       int       3
 M00_L07:
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
-       mov       r12,rax
+       mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFD6E626430]
+       call      qword ptr [7FFD6E55F348]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFD6DE70AB0
+       mov       r11,7FFD6DE409F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFD6DE70AB8
+       mov       r11,7FFD6DE409F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE70AC0
+       mov       r11,7FFD6DE40A00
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
-       mov       r11,7FFD6DE70AC8
+       mov       r11,7FFD6DE40A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE70AC8
+       mov       r11,7FFD6DE40A08
        call      qword ptr [r11]
 M00_L14:
        nop
        add       rsp,28
        ret
-; Total bytes of code 490
+; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
-       call      qword ptr [7FFD6E37E7C0]
+       call      qword ptr [7FFD6E5D5BD8]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSumEnumerable method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSumEnumerable()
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
-       mov       rcx,20563C01210
+       mov       rcx,1D07CC01210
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
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
        mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
+       call      qword ptr [7FFD6E137E58]
+       int       3
+M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,20563C01208
+       mov       rdx,1D07CC01208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
-       call      qword ptr [7FFD6DF26BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,20563C01210
+       call      qword ptr [7FFD6DF16BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,1D07CC01210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
-M00_L06:
-       mov       ecx,11
-       call      qword ptr [7FFD6E14C6F0]
-       int       3
 M00_L07:
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
-       mov       r12,rax
+       mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFD6E626430]
+       call      qword ptr [7FFD6E57F300]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFD6DE70AB0
+       mov       r11,7FFD6DE609F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFD6DE70AB8
+       mov       r11,7FFD6DE609F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE70AC0
+       mov       r11,7FFD6DE60A00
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
-       mov       r11,7FFD6DE70AC8
+       mov       r11,7FFD6DE60A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE70AC8
+       mov       r11,7FFD6DE60A08
        call      qword ptr [r11]
 M00_L14:
        nop
        add       rsp,28
        ret
-; Total bytes of code 490
+; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
-       call      qword ptr [7FFD6E37E7C0]
+       call      qword ptr [7FFD6E5F5BC0]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSumEnumerable method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSumEnumerable()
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
-       mov       rcx,20563C01210
+       mov       rcx,27C6E801210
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
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
        mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
+       call      qword ptr [7FFD6E127E58]
+       int       3
+M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,20563C01208
+       mov       rdx,27C6E801208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
-       call      qword ptr [7FFD6DF26BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,20563C01210
+       call      qword ptr [7FFD6DF06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,27C6E801210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
-M00_L06:
-       mov       ecx,11
-       call      qword ptr [7FFD6E14C6F0]
-       int       3
 M00_L07:
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
-       mov       r12,rax
+       mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFD6E626430]
+       call      qword ptr [7FFD6E56F2E8]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFD6DE70AB0
+       mov       r11,7FFD6DE509F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFD6DE70AB8
+       mov       r11,7FFD6DE509F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE70AC0
+       mov       r11,7FFD6DE50A00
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
-       mov       r11,7FFD6DE70AC8
+       mov       r11,7FFD6DE50A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE70AC8
+       mov       r11,7FFD6DE50A08
        call      qword ptr [r11]
 M00_L14:
        nop
        add       rsp,28
        ret
-; Total bytes of code 490
+; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
-       call      qword ptr [7FFD6E37E7C0]
+       call      qword ptr [7FFD6E5E5B78]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSumEnumerable method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSumEnumerable()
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
-       mov       rcx,20563C01210
+       mov       rcx,1E3F6401210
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
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
        mov       rcx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
+       call      qword ptr [7FFD6E117E58]
+       int       3
+M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,20563C01208
+       mov       rdx,1E3F6401208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
-       call      qword ptr [7FFD6DF26BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,20563C01210
+       call      qword ptr [7FFD6DEF6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,1E3F6401210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
-M00_L06:
-       mov       ecx,11
-       call      qword ptr [7FFD6E14C6F0]
-       int       3
 M00_L07:
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
-       mov       r12,rax
+       mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFD6E626430]
+       call      qword ptr [7FFD6E5474B0]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFD6DE70AB0
+       mov       r11,7FFD6DE40918
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFD6DE70AB8
+       mov       r11,7FFD6DE40920
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE70AC0
+       mov       r11,7FFD6DE40928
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
-       mov       r11,7FFD6DE70AC8
+       mov       r11,7FFD6DE40930
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE70AC8
+       mov       r11,7FFD6DE40930
        call      qword ptr [r11]
 M00_L14:
        nop
        add       rsp,28
        ret
-; Total bytes of code 490
+; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
-       call      qword ptr [7FFD6E37E7C0]
+       call      qword ptr [7FFD6E5C6568]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSumForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForEach method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForEach method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForEach method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForEach method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForEach method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForEach method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForEach method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumSpan method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumSpan method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumSpan method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumSpan method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumSpan method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumSpan method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumSpan method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum()
        push      rsi
        push      rbx
        sub       rsp,28
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
        test      rsi,rsi
-       je        near ptr M00_L06
+       je        near ptr M00_L07
 M00_L00:
        mov       eax,[rsi+8]
        xor       ecx,ecx
        xor       edx,edx
        cmp       eax,20
-       jl        near ptr M00_L10
+       jl        near ptr M00_L09
        vxorps    ymm0,ymm0,ymm0
        vxorps    ymm1,ymm1,ymm1
        lea       rdx,[rsi+10]
        cmp       eax,100
-       jge       short M00_L07
-M00_L01:
-       lea       r8d,[rax-20]
-       cmp       ecx,r8d
-       jg        short M00_L03
-M00_L02:
-       movsxd    r10,ecx
-       vmovups   ymm2,[rdx+r10]
-       vpsadbw   ymm2,ymm2,ymm1
-       vpaddq    ymm0,ymm2,ymm0
-       add       ecx,20
-       cmp       ecx,r8d
-       jle       short M00_L02
-M00_L03:
-       vmovaps   ymm1,ymm0
-       vextracti128 xmm0,ymm0,1
-       vpaddq    xmm0,xmm0,xmm1
-       vpsrldq   xmm1,xmm0,8
-       vpaddq    xmm0,xmm1,xmm0
-       vmovq     rdx,xmm0
-M00_L04:
-       cmp       ecx,eax
-       jl        near ptr M00_L15
-M00_L05:
-       mov       rax,[rbx+90]
-       mov       [rax+18],rdx
-       vzeroupper
-       add       rsp,28
-       pop       rbx
-       pop       rsi
-       ret
-M00_L06:
-       xor       ecx,ecx
-       call      qword ptr [7FFD6E577360]
-       mov       rsi,rax
-       jmp       near ptr M00_L00
-M00_L07:
+       jl        near ptr M00_L03
        vxorps    ymm2,ymm2,ymm2
        vxorps    ymm3,ymm3,ymm3
        vxorps    ymm4,ymm4,ymm4
        lea       r8d,[rax-80]
        test      r8d,r8d
-       jl        short M00_L09
-M00_L08:
+       jl        short M00_L02
+M00_L01:
        movsxd    r10,ecx
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm0,ymm5,ymm0
        lea       r10d,[rcx+20]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm2,ymm5,ymm2
        lea       r10d,[rcx+40]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm3,ymm5,ymm3
        lea       r10d,[rcx+60]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm4,ymm5,ymm4
        add       ecx,80
        cmp       ecx,r8d
-       jle       short M00_L08
-M00_L09:
+       jle       short M00_L01
+M00_L02:
        vpaddq    ymm0,ymm0,ymm2
        vpaddq    ymm2,ymm3,ymm4
        vpaddq    ymm0,ymm2,ymm0
-       jmp       near ptr M00_L01
-M00_L10:
+M00_L03:
+       lea       r8d,[rax-20]
+       cmp       ecx,r8d
+       jle       short M00_L08
+M00_L04:
+       vmovaps   ymm1,ymm0
+       vextracti128 xmm0,ymm0,1
+       vpaddq    xmm0,xmm0,xmm1
+       vpsrldq   xmm1,xmm0,8
+       vpaddq    xmm0,xmm1,xmm0
+       vmovq     rdx,xmm0
+M00_L05:
+       cmp       ecx,eax
+       jl        near ptr M00_L14
+M00_L06:
+       mov       rax,[rbx+90]
+       mov       [rax+18],rdx
+       vzeroupper
+       add       rsp,28
+       pop       rbx
+       pop       rsi
+       ret
+M00_L07:
+       xor       ecx,ecx
+       call      qword ptr [7FFD6E557360]
+       mov       rsi,rax
+       jmp       near ptr M00_L00
+M00_L08:
+       movsxd    r8,ecx
+       vmovups   ymm2,[rdx+r8]
+       vpsadbw   ymm2,ymm2,ymm1
+       vpaddq    ymm0,ymm2,ymm0
+       add       ecx,20
+       lea       r8d,[rax-20]
+       cmp       ecx,r8d
+       jle       short M00_L08
+       jmp       short M00_L04
+M00_L09:
        cmp       eax,10
-       jl        near ptr M00_L04
+       jl        short M00_L05
        vxorps    xmm0,xmm0,xmm0
        lea       rdx,[rsi+10]
        lea       r8d,[rax-10]
        test      r8d,r8d
-       jl        short M00_L12
-M00_L11:
+       jl        short M00_L11
+M00_L10:
        movsxd    r10,ecx
        vmovups   xmm1,[rdx+r10]
        vxorps    xmm2,xmm2,xmm2
        vpsadbw   xmm1,xmm1,xmm2
        vpaddq    xmm0,xmm1,xmm0
        add       ecx,10
        cmp       ecx,r8d
-       jle       short M00_L11
-M00_L12:
+       jle       short M00_L10
+M00_L11:
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     rdx,xmm0
-       jmp       near ptr M00_L04
-M00_L13:
+       jmp       near ptr M00_L05
+M00_L12:
        mov       r8d,ecx
        movzx     r8d,byte ptr [rsi+r8+10]
        add       rdx,r8
        inc       ecx
        cmp       ecx,eax
-       jl        short M00_L13
-       jmp       near ptr M00_L05
-M00_L14:
+       jl        short M00_L12
+       jmp       near ptr M00_L06
+M00_L13:
        mov       r8d,ecx
        movzx     r8d,byte ptr [rsi+r8+10]
        add       r8,rdx
        mov       rdx,r8
        inc       ecx
        cmp       ecx,eax
-       jl        short M00_L14
-       jmp       near ptr M00_L05
-M00_L15:
+       jl        short M00_L13
+       jmp       near ptr M00_L06
+M00_L14:
        test      ecx,ecx
-       jl        short M00_L14
+       jl        short M00_L13
        mov       r8d,[rsi+8]
-       jmp       short M00_L13
-; Total bytes of code 429
+       jmp       short M00_L12
+; Total bytes of code 430
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum()
        push      rsi
        push      rbx
        sub       rsp,28
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
        test      rsi,rsi
-       je        near ptr M00_L06
+       je        near ptr M00_L07
 M00_L00:
        mov       eax,[rsi+8]
        xor       ecx,ecx
        xor       edx,edx
        cmp       eax,20
-       jl        near ptr M00_L10
+       jl        near ptr M00_L09
        vxorps    ymm0,ymm0,ymm0
        vxorps    ymm1,ymm1,ymm1
        lea       rdx,[rsi+10]
        cmp       eax,100
-       jge       short M00_L07
-M00_L01:
-       lea       r8d,[rax-20]
-       cmp       ecx,r8d
-       jg        short M00_L03
-M00_L02:
-       movsxd    r10,ecx
-       vmovups   ymm2,[rdx+r10]
-       vpsadbw   ymm2,ymm2,ymm1
-       vpaddq    ymm0,ymm2,ymm0
-       add       ecx,20
-       cmp       ecx,r8d
-       jle       short M00_L02
-M00_L03:
-       vmovaps   ymm1,ymm0
-       vextracti128 xmm0,ymm0,1
-       vpaddq    xmm0,xmm0,xmm1
-       vpsrldq   xmm1,xmm0,8
-       vpaddq    xmm0,xmm1,xmm0
-       vmovq     rdx,xmm0
-M00_L04:
-       cmp       ecx,eax
-       jl        near ptr M00_L15
-M00_L05:
-       mov       rax,[rbx+90]
-       mov       [rax+18],rdx
-       vzeroupper
-       add       rsp,28
-       pop       rbx
-       pop       rsi
-       ret
-M00_L06:
-       xor       ecx,ecx
-       call      qword ptr [7FFD6E577360]
-       mov       rsi,rax
-       jmp       near ptr M00_L00
-M00_L07:
+       jl        near ptr M00_L03
        vxorps    ymm2,ymm2,ymm2
        vxorps    ymm3,ymm3,ymm3
        vxorps    ymm4,ymm4,ymm4
        lea       r8d,[rax-80]
        test      r8d,r8d
-       jl        short M00_L09
-M00_L08:
+       jl        short M00_L02
+M00_L01:
        movsxd    r10,ecx
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm0,ymm5,ymm0
        lea       r10d,[rcx+20]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm2,ymm5,ymm2
        lea       r10d,[rcx+40]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm3,ymm5,ymm3
        lea       r10d,[rcx+60]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm4,ymm5,ymm4
        add       ecx,80
        cmp       ecx,r8d
-       jle       short M00_L08
-M00_L09:
+       jle       short M00_L01
+M00_L02:
        vpaddq    ymm0,ymm0,ymm2
        vpaddq    ymm2,ymm3,ymm4
        vpaddq    ymm0,ymm2,ymm0
-       jmp       near ptr M00_L01
-M00_L10:
+M00_L03:
+       lea       r8d,[rax-20]
+       cmp       ecx,r8d
+       jle       short M00_L08
+M00_L04:
+       vmovaps   ymm1,ymm0
+       vextracti128 xmm0,ymm0,1
+       vpaddq    xmm0,xmm0,xmm1
+       vpsrldq   xmm1,xmm0,8
+       vpaddq    xmm0,xmm1,xmm0
+       vmovq     rdx,xmm0
+M00_L05:
+       cmp       ecx,eax
+       jl        near ptr M00_L14
+M00_L06:
+       mov       rax,[rbx+90]
+       mov       [rax+18],rdx
+       vzeroupper
+       add       rsp,28
+       pop       rbx
+       pop       rsi
+       ret
+M00_L07:
+       xor       ecx,ecx
+       call      qword ptr [7FFD6E547348]
+       mov       rsi,rax
+       jmp       near ptr M00_L00
+M00_L08:
+       movsxd    r8,ecx
+       vmovups   ymm2,[rdx+r8]
+       vpsadbw   ymm2,ymm2,ymm1
+       vpaddq    ymm0,ymm2,ymm0
+       add       ecx,20
+       lea       r8d,[rax-20]
+       cmp       ecx,r8d
+       jle       short M00_L08
+       jmp       short M00_L04
+M00_L09:
        cmp       eax,10
-       jl        near ptr M00_L04
+       jl        short M00_L05
        vxorps    xmm0,xmm0,xmm0
        lea       rdx,[rsi+10]
        lea       r8d,[rax-10]
        test      r8d,r8d
-       jl        short M00_L12
-M00_L11:
+       jl        short M00_L11
+M00_L10:
        movsxd    r10,ecx
        vmovups   xmm1,[rdx+r10]
        vxorps    xmm2,xmm2,xmm2
        vpsadbw   xmm1,xmm1,xmm2
        vpaddq    xmm0,xmm1,xmm0
        add       ecx,10
        cmp       ecx,r8d
-       jle       short M00_L11
-M00_L12:
+       jle       short M00_L10
+M00_L11:
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     rdx,xmm0
-       jmp       near ptr M00_L04
-M00_L13:
+       jmp       near ptr M00_L05
+M00_L12:
        mov       r8d,ecx
        movzx     r8d,byte ptr [rsi+r8+10]
        add       rdx,r8
        inc       ecx
        cmp       ecx,eax
-       jl        short M00_L13
-       jmp       near ptr M00_L05
-M00_L14:
+       jl        short M00_L12
+       jmp       near ptr M00_L06
+M00_L13:
        mov       r8d,ecx
        movzx     r8d,byte ptr [rsi+r8+10]
        add       r8,rdx
        mov       rdx,r8
        inc       ecx
        cmp       ecx,eax
-       jl        short M00_L14
-       jmp       near ptr M00_L05
-M00_L15:
+       jl        short M00_L13
+       jmp       near ptr M00_L06
+M00_L14:
        test      ecx,ecx
-       jl        short M00_L14
+       jl        short M00_L13
        mov       r8d,[rsi+8]
-       jmp       short M00_L13
-; Total bytes of code 429
+       jmp       short M00_L12
+; Total bytes of code 430
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum()
        push      rsi
        push      rbx
        sub       rsp,28
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
        test      rsi,rsi
-       je        near ptr M00_L06
+       je        near ptr M00_L07
 M00_L00:
        mov       eax,[rsi+8]
        xor       ecx,ecx
        xor       edx,edx
        cmp       eax,20
-       jl        near ptr M00_L10
+       jl        near ptr M00_L09
        vxorps    ymm0,ymm0,ymm0
        vxorps    ymm1,ymm1,ymm1
        lea       rdx,[rsi+10]
        cmp       eax,100
-       jge       short M00_L07
-M00_L01:
-       lea       r8d,[rax-20]
-       cmp       ecx,r8d
-       jg        short M00_L03
-M00_L02:
-       movsxd    r10,ecx
-       vmovups   ymm2,[rdx+r10]
-       vpsadbw   ymm2,ymm2,ymm1
-       vpaddq    ymm0,ymm2,ymm0
-       add       ecx,20
-       cmp       ecx,r8d
-       jle       short M00_L02
-M00_L03:
-       vmovaps   ymm1,ymm0
-       vextracti128 xmm0,ymm0,1
-       vpaddq    xmm0,xmm0,xmm1
-       vpsrldq   xmm1,xmm0,8
-       vpaddq    xmm0,xmm1,xmm0
-       vmovq     rdx,xmm0
-M00_L04:
-       cmp       ecx,eax
-       jl        near ptr M00_L15
-M00_L05:
-       mov       rax,[rbx+90]
-       mov       [rax+18],rdx
-       vzeroupper
-       add       rsp,28
-       pop       rbx
-       pop       rsi
-       ret
-M00_L06:
-       xor       ecx,ecx
-       call      qword ptr [7FFD6E577360]
-       mov       rsi,rax
-       jmp       near ptr M00_L00
-M00_L07:
+       jl        near ptr M00_L03
        vxorps    ymm2,ymm2,ymm2
        vxorps    ymm3,ymm3,ymm3
        vxorps    ymm4,ymm4,ymm4
        lea       r8d,[rax-80]
        test      r8d,r8d
-       jl        short M00_L09
-M00_L08:
+       jl        short M00_L02
+M00_L01:
        movsxd    r10,ecx
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm0,ymm5,ymm0
        lea       r10d,[rcx+20]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm2,ymm5,ymm2
        lea       r10d,[rcx+40]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm3,ymm5,ymm3
        lea       r10d,[rcx+60]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm4,ymm5,ymm4
        add       ecx,80
        cmp       ecx,r8d
-       jle       short M00_L08
-M00_L09:
+       jle       short M00_L01
+M00_L02:
        vpaddq    ymm0,ymm0,ymm2
        vpaddq    ymm2,ymm3,ymm4
        vpaddq    ymm0,ymm2,ymm0
-       jmp       near ptr M00_L01
-M00_L10:
+M00_L03:
+       lea       r8d,[rax-20]
+       cmp       ecx,r8d
+       jle       short M00_L08
+M00_L04:
+       vmovaps   ymm1,ymm0
+       vextracti128 xmm0,ymm0,1
+       vpaddq    xmm0,xmm0,xmm1
+       vpsrldq   xmm1,xmm0,8
+       vpaddq    xmm0,xmm1,xmm0
+       vmovq     rdx,xmm0
+M00_L05:
+       cmp       ecx,eax
+       jl        near ptr M00_L14
+M00_L06:
+       mov       rax,[rbx+90]
+       mov       [rax+18],rdx
+       vzeroupper
+       add       rsp,28
+       pop       rbx
+       pop       rsi
+       ret
+M00_L07:
+       xor       ecx,ecx
+       call      qword ptr [7FFD6E557348]
+       mov       rsi,rax
+       jmp       near ptr M00_L00
+M00_L08:
+       movsxd    r8,ecx
+       vmovups   ymm2,[rdx+r8]
+       vpsadbw   ymm2,ymm2,ymm1
+       vpaddq    ymm0,ymm2,ymm0
+       add       ecx,20
+       lea       r8d,[rax-20]
+       cmp       ecx,r8d
+       jle       short M00_L08
+       jmp       short M00_L04
+M00_L09:
        cmp       eax,10
-       jl        near ptr M00_L04
+       jl        short M00_L05
        vxorps    xmm0,xmm0,xmm0
        lea       rdx,[rsi+10]
        lea       r8d,[rax-10]
        test      r8d,r8d
-       jl        short M00_L12
-M00_L11:
+       jl        short M00_L11
+M00_L10:
        movsxd    r10,ecx
        vmovups   xmm1,[rdx+r10]
        vxorps    xmm2,xmm2,xmm2
        vpsadbw   xmm1,xmm1,xmm2
        vpaddq    xmm0,xmm1,xmm0
        add       ecx,10
        cmp       ecx,r8d
-       jle       short M00_L11
-M00_L12:
+       jle       short M00_L10
+M00_L11:
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     rdx,xmm0
-       jmp       near ptr M00_L04
-M00_L13:
+       jmp       near ptr M00_L05
+M00_L12:
        mov       r8d,ecx
        movzx     r8d,byte ptr [rsi+r8+10]
        add       rdx,r8
        inc       ecx
        cmp       ecx,eax
-       jl        short M00_L13
-       jmp       near ptr M00_L05
-M00_L14:
+       jl        short M00_L12
+       jmp       near ptr M00_L06
+M00_L13:
        mov       r8d,ecx
        movzx     r8d,byte ptr [rsi+r8+10]
        add       r8,rdx
        mov       rdx,r8
        inc       ecx
        cmp       ecx,eax
-       jl        short M00_L14
-       jmp       near ptr M00_L05
-M00_L15:
+       jl        short M00_L13
+       jmp       near ptr M00_L06
+M00_L14:
        test      ecx,ecx
-       jl        short M00_L14
+       jl        short M00_L13
        mov       r8d,[rsi+8]
-       jmp       short M00_L13
-; Total bytes of code 429
+       jmp       short M00_L12
+; Total bytes of code 430
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum()
        push      rsi
        push      rbx
        sub       rsp,28
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
        test      rsi,rsi
-       je        near ptr M00_L06
+       je        near ptr M00_L07
 M00_L00:
        mov       eax,[rsi+8]
        xor       ecx,ecx
        xor       edx,edx
        cmp       eax,20
-       jl        near ptr M00_L10
+       jl        near ptr M00_L09
        vxorps    ymm0,ymm0,ymm0
        vxorps    ymm1,ymm1,ymm1
        lea       rdx,[rsi+10]
        cmp       eax,100
-       jge       short M00_L07
-M00_L01:
-       lea       r8d,[rax-20]
-       cmp       ecx,r8d
-       jg        short M00_L03
-M00_L02:
-       movsxd    r10,ecx
-       vmovups   ymm2,[rdx+r10]
-       vpsadbw   ymm2,ymm2,ymm1
-       vpaddq    ymm0,ymm2,ymm0
-       add       ecx,20
-       cmp       ecx,r8d
-       jle       short M00_L02
-M00_L03:
-       vmovaps   ymm1,ymm0
-       vextracti128 xmm0,ymm0,1
-       vpaddq    xmm0,xmm0,xmm1
-       vpsrldq   xmm1,xmm0,8
-       vpaddq    xmm0,xmm1,xmm0
-       vmovq     rdx,xmm0
-M00_L04:
-       cmp       ecx,eax
-       jl        near ptr M00_L15
-M00_L05:
-       mov       rax,[rbx+90]
-       mov       [rax+18],rdx
-       vzeroupper
-       add       rsp,28
-       pop       rbx
-       pop       rsi
-       ret
-M00_L06:
-       xor       ecx,ecx
-       call      qword ptr [7FFD6E577360]
-       mov       rsi,rax
-       jmp       near ptr M00_L00
-M00_L07:
+       jl        near ptr M00_L03
        vxorps    ymm2,ymm2,ymm2
        vxorps    ymm3,ymm3,ymm3
        vxorps    ymm4,ymm4,ymm4
        lea       r8d,[rax-80]
        test      r8d,r8d
-       jl        short M00_L09
-M00_L08:
+       jl        short M00_L02
+M00_L01:
        movsxd    r10,ecx
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm0,ymm5,ymm0
        lea       r10d,[rcx+20]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm2,ymm5,ymm2
        lea       r10d,[rcx+40]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm3,ymm5,ymm3
        lea       r10d,[rcx+60]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm4,ymm5,ymm4
        add       ecx,80
        cmp       ecx,r8d
-       jle       short M00_L08
-M00_L09:
+       jle       short M00_L01
+M00_L02:
        vpaddq    ymm0,ymm0,ymm2
        vpaddq    ymm2,ymm3,ymm4
        vpaddq    ymm0,ymm2,ymm0
-       jmp       near ptr M00_L01
-M00_L10:
+M00_L03:
+       lea       r8d,[rax-20]
+       cmp       ecx,r8d
+       jle       short M00_L08
+M00_L04:
+       vmovaps   ymm1,ymm0
+       vextracti128 xmm0,ymm0,1
+       vpaddq    xmm0,xmm0,xmm1
+       vpsrldq   xmm1,xmm0,8
+       vpaddq    xmm0,xmm1,xmm0
+       vmovq     rdx,xmm0
+M00_L05:
+       cmp       ecx,eax
+       jl        near ptr M00_L14
+M00_L06:
+       mov       rax,[rbx+90]
+       mov       [rax+18],rdx
+       vzeroupper
+       add       rsp,28
+       pop       rbx
+       pop       rsi
+       ret
+M00_L07:
+       xor       ecx,ecx
+       call      qword ptr [7FFD6E567330]
+       mov       rsi,rax
+       jmp       near ptr M00_L00
+M00_L08:
+       movsxd    r8,ecx
+       vmovups   ymm2,[rdx+r8]
+       vpsadbw   ymm2,ymm2,ymm1
+       vpaddq    ymm0,ymm2,ymm0
+       add       ecx,20
+       lea       r8d,[rax-20]
+       cmp       ecx,r8d
+       jle       short M00_L08
+       jmp       short M00_L04
+M00_L09:
        cmp       eax,10
-       jl        near ptr M00_L04
+       jl        short M00_L05
        vxorps    xmm0,xmm0,xmm0
        lea       rdx,[rsi+10]
        lea       r8d,[rax-10]
        test      r8d,r8d
-       jl        short M00_L12
-M00_L11:
+       jl        short M00_L11
+M00_L10:
        movsxd    r10,ecx
        vmovups   xmm1,[rdx+r10]
        vxorps    xmm2,xmm2,xmm2
        vpsadbw   xmm1,xmm1,xmm2
        vpaddq    xmm0,xmm1,xmm0
        add       ecx,10
        cmp       ecx,r8d
-       jle       short M00_L11
-M00_L12:
+       jle       short M00_L10
+M00_L11:
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     rdx,xmm0
-       jmp       near ptr M00_L04
-M00_L13:
+       jmp       near ptr M00_L05
+M00_L12:
        mov       r8d,ecx
        movzx     r8d,byte ptr [rsi+r8+10]
        add       rdx,r8
        inc       ecx
        cmp       ecx,eax
-       jl        short M00_L13
-       jmp       near ptr M00_L05
-M00_L14:
+       jl        short M00_L12
+       jmp       near ptr M00_L06
+M00_L13:
        mov       r8d,ecx
        movzx     r8d,byte ptr [rsi+r8+10]
        add       r8,rdx
        mov       rdx,r8
        inc       ecx
        cmp       ecx,eax
-       jl        short M00_L14
-       jmp       near ptr M00_L05
-M00_L15:
+       jl        short M00_L13
+       jmp       near ptr M00_L06
+M00_L14:
        test      ecx,ecx
-       jl        short M00_L14
+       jl        short M00_L13
        mov       r8d,[rsi+8]
-       jmp       short M00_L13
-; Total bytes of code 429
+       jmp       short M00_L12
+; Total bytes of code 430
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum()
        push      rsi
        push      rbx
        sub       rsp,28
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
        test      rsi,rsi
-       je        near ptr M00_L06
+       je        near ptr M00_L07
 M00_L00:
        mov       eax,[rsi+8]
        xor       ecx,ecx
        xor       edx,edx
        cmp       eax,20
-       jl        near ptr M00_L10
+       jl        near ptr M00_L09
        vxorps    ymm0,ymm0,ymm0
        vxorps    ymm1,ymm1,ymm1
        lea       rdx,[rsi+10]
        cmp       eax,100
-       jge       short M00_L07
-M00_L01:
-       lea       r8d,[rax-20]
-       cmp       ecx,r8d
-       jg        short M00_L03
-M00_L02:
-       movsxd    r10,ecx
-       vmovups   ymm2,[rdx+r10]
-       vpsadbw   ymm2,ymm2,ymm1
-       vpaddq    ymm0,ymm2,ymm0
-       add       ecx,20
-       cmp       ecx,r8d
-       jle       short M00_L02
-M00_L03:
-       vmovaps   ymm1,ymm0
-       vextracti128 xmm0,ymm0,1
-       vpaddq    xmm0,xmm0,xmm1
-       vpsrldq   xmm1,xmm0,8
-       vpaddq    xmm0,xmm1,xmm0
-       vmovq     rdx,xmm0
-M00_L04:
-       cmp       ecx,eax
-       jl        near ptr M00_L15
-M00_L05:
-       mov       rax,[rbx+90]
-       mov       [rax+18],rdx
-       vzeroupper
-       add       rsp,28
-       pop       rbx
-       pop       rsi
-       ret
-M00_L06:
-       xor       ecx,ecx
-       call      qword ptr [7FFD6E577360]
-       mov       rsi,rax
-       jmp       near ptr M00_L00
-M00_L07:
+       jl        near ptr M00_L03
        vxorps    ymm2,ymm2,ymm2
        vxorps    ymm3,ymm3,ymm3
        vxorps    ymm4,ymm4,ymm4
        lea       r8d,[rax-80]
        test      r8d,r8d
-       jl        short M00_L09
-M00_L08:
+       jl        short M00_L02
+M00_L01:
        movsxd    r10,ecx
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm0,ymm5,ymm0
        lea       r10d,[rcx+20]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm2,ymm5,ymm2
        lea       r10d,[rcx+40]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm3,ymm5,ymm3
        lea       r10d,[rcx+60]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm4,ymm5,ymm4
        add       ecx,80
        cmp       ecx,r8d
-       jle       short M00_L08
-M00_L09:
+       jle       short M00_L01
+M00_L02:
        vpaddq    ymm0,ymm0,ymm2
        vpaddq    ymm2,ymm3,ymm4
        vpaddq    ymm0,ymm2,ymm0
-       jmp       near ptr M00_L01
-M00_L10:
+M00_L03:
+       lea       r8d,[rax-20]
+       cmp       ecx,r8d
+       jle       short M00_L08
+M00_L04:
+       vmovaps   ymm1,ymm0
+       vextracti128 xmm0,ymm0,1
+       vpaddq    xmm0,xmm0,xmm1
+       vpsrldq   xmm1,xmm0,8
+       vpaddq    xmm0,xmm1,xmm0
+       vmovq     rdx,xmm0
+M00_L05:
+       cmp       ecx,eax
+       jl        near ptr M00_L14
+M00_L06:
+       mov       rax,[rbx+90]
+       mov       [rax+18],rdx
+       vzeroupper
+       add       rsp,28
+       pop       rbx
+       pop       rsi
+       ret
+M00_L07:
+       xor       ecx,ecx
+       call      qword ptr [7FFD6E557348]
+       mov       rsi,rax
+       jmp       near ptr M00_L00
+M00_L08:
+       movsxd    r8,ecx
+       vmovups   ymm2,[rdx+r8]
+       vpsadbw   ymm2,ymm2,ymm1
+       vpaddq    ymm0,ymm2,ymm0
+       add       ecx,20
+       lea       r8d,[rax-20]
+       cmp       ecx,r8d
+       jle       short M00_L08
+       jmp       short M00_L04
+M00_L09:
        cmp       eax,10
-       jl        near ptr M00_L04
+       jl        short M00_L05
        vxorps    xmm0,xmm0,xmm0
        lea       rdx,[rsi+10]
        lea       r8d,[rax-10]
        test      r8d,r8d
-       jl        short M00_L12
-M00_L11:
+       jl        short M00_L11
+M00_L10:
        movsxd    r10,ecx
        vmovups   xmm1,[rdx+r10]
        vxorps    xmm2,xmm2,xmm2
        vpsadbw   xmm1,xmm1,xmm2
        vpaddq    xmm0,xmm1,xmm0
        add       ecx,10
        cmp       ecx,r8d
-       jle       short M00_L11
-M00_L12:
+       jle       short M00_L10
+M00_L11:
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     rdx,xmm0
-       jmp       near ptr M00_L04
-M00_L13:
+       jmp       near ptr M00_L05
+M00_L12:
        mov       r8d,ecx
        movzx     r8d,byte ptr [rsi+r8+10]
        add       rdx,r8
        inc       ecx
        cmp       ecx,eax
-       jl        short M00_L13
-       jmp       near ptr M00_L05
-M00_L14:
+       jl        short M00_L12
+       jmp       near ptr M00_L06
+M00_L13:
        mov       r8d,ecx
        movzx     r8d,byte ptr [rsi+r8+10]
        add       r8,rdx
        mov       rdx,r8
        inc       ecx
        cmp       ecx,eax
-       jl        short M00_L14
-       jmp       near ptr M00_L05
-M00_L15:
+       jl        short M00_L13
+       jmp       near ptr M00_L06
+M00_L14:
        test      ecx,ecx
-       jl        short M00_L14
+       jl        short M00_L13
        mov       r8d,[rsi+8]
-       jmp       short M00_L13
-; Total bytes of code 429
+       jmp       short M00_L12
+; Total bytes of code 430
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSum()
        push      rsi
        push      rbx
        sub       rsp,28
        mov       rbx,rcx
        mov       rsi,[rbx+1A8]
        test      rsi,rsi
-       je        near ptr M00_L06
+       je        near ptr M00_L07
 M00_L00:
        mov       eax,[rsi+8]
        xor       ecx,ecx
        xor       edx,edx
        cmp       eax,20
-       jl        near ptr M00_L10
+       jl        near ptr M00_L09
        vxorps    ymm0,ymm0,ymm0
        vxorps    ymm1,ymm1,ymm1
        lea       rdx,[rsi+10]
        cmp       eax,100
-       jge       short M00_L07
-M00_L01:
-       lea       r8d,[rax-20]
-       cmp       ecx,r8d
-       jg        short M00_L03
-M00_L02:
-       movsxd    r10,ecx
-       vmovups   ymm2,[rdx+r10]
-       vpsadbw   ymm2,ymm2,ymm1
-       vpaddq    ymm0,ymm2,ymm0
-       add       ecx,20
-       cmp       ecx,r8d
-       jle       short M00_L02
-M00_L03:
-       vmovaps   ymm1,ymm0
-       vextracti128 xmm0,ymm0,1
-       vpaddq    xmm0,xmm0,xmm1
-       vpsrldq   xmm1,xmm0,8
-       vpaddq    xmm0,xmm1,xmm0
-       vmovq     rdx,xmm0
-M00_L04:
-       cmp       ecx,eax
-       jl        near ptr M00_L15
-M00_L05:
-       mov       rax,[rbx+90]
-       mov       [rax+18],rdx
-       vzeroupper
-       add       rsp,28
-       pop       rbx
-       pop       rsi
-       ret
-M00_L06:
-       xor       ecx,ecx
-       call      qword ptr [7FFD6E577360]
-       mov       rsi,rax
-       jmp       near ptr M00_L00
-M00_L07:
+       jl        near ptr M00_L03
        vxorps    ymm2,ymm2,ymm2
        vxorps    ymm3,ymm3,ymm3
        vxorps    ymm4,ymm4,ymm4
        lea       r8d,[rax-80]
        test      r8d,r8d
-       jl        short M00_L09
-M00_L08:
+       jl        short M00_L02
+M00_L01:
        movsxd    r10,ecx
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm0,ymm5,ymm0
        lea       r10d,[rcx+20]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm2,ymm5,ymm2
        lea       r10d,[rcx+40]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm3,ymm5,ymm3
        lea       r10d,[rcx+60]
        movsxd    r10,r10d
        vmovups   ymm5,[rdx+r10]
        vpsadbw   ymm5,ymm5,ymm1
        vpaddq    ymm4,ymm5,ymm4
        add       ecx,80
        cmp       ecx,r8d
-       jle       short M00_L08
-M00_L09:
+       jle       short M00_L01
+M00_L02:
        vpaddq    ymm0,ymm0,ymm2
        vpaddq    ymm2,ymm3,ymm4
        vpaddq    ymm0,ymm2,ymm0
-       jmp       near ptr M00_L01
-M00_L10:
+M00_L03:
+       lea       r8d,[rax-20]
+       cmp       ecx,r8d
+       jle       short M00_L08
+M00_L04:
+       vmovaps   ymm1,ymm0
+       vextracti128 xmm0,ymm0,1
+       vpaddq    xmm0,xmm0,xmm1
+       vpsrldq   xmm1,xmm0,8
+       vpaddq    xmm0,xmm1,xmm0
+       vmovq     rdx,xmm0
+M00_L05:
+       cmp       ecx,eax
+       jl        near ptr M00_L14
+M00_L06:
+       mov       rax,[rbx+90]
+       mov       [rax+18],rdx
+       vzeroupper
+       add       rsp,28
+       pop       rbx
+       pop       rsi
+       ret
+M00_L07:
+       xor       ecx,ecx
+       call      qword ptr [7FFD6E577348]
+       mov       rsi,rax
+       jmp       near ptr M00_L00
+M00_L08:
+       movsxd    r8,ecx
+       vmovups   ymm2,[rdx+r8]
+       vpsadbw   ymm2,ymm2,ymm1
+       vpaddq    ymm0,ymm2,ymm0
+       add       ecx,20
+       lea       r8d,[rax-20]
+       cmp       ecx,r8d
+       jle       short M00_L08
+       jmp       short M00_L04
+M00_L09:
        cmp       eax,10
-       jl        near ptr M00_L04
+       jl        short M00_L05
        vxorps    xmm0,xmm0,xmm0
        lea       rdx,[rsi+10]
        lea       r8d,[rax-10]
        test      r8d,r8d
-       jl        short M00_L12
-M00_L11:
+       jl        short M00_L11
+M00_L10:
        movsxd    r10,ecx
        vmovups   xmm1,[rdx+r10]
        vxorps    xmm2,xmm2,xmm2
        vpsadbw   xmm1,xmm1,xmm2
        vpaddq    xmm0,xmm1,xmm0
        add       ecx,10
        cmp       ecx,r8d
-       jle       short M00_L11
-M00_L12:
+       jle       short M00_L10
+M00_L11:
        vpsrldq   xmm1,xmm0,8
        vpaddq    xmm0,xmm1,xmm0
        vmovq     rdx,xmm0
-       jmp       near ptr M00_L04
-M00_L13:
+       jmp       near ptr M00_L05
+M00_L12:
        mov       r8d,ecx
        movzx     r8d,byte ptr [rsi+r8+10]
        add       rdx,r8
        inc       ecx
        cmp       ecx,eax
-       jl        short M00_L13
-       jmp       near ptr M00_L05
-M00_L14:
+       jl        short M00_L12
+       jmp       near ptr M00_L06
+M00_L13:
        mov       r8d,ecx
        movzx     r8d,byte ptr [rsi+r8+10]
        add       r8,rdx
        mov       rdx,r8
        inc       ecx
        cmp       ecx,eax
-       jl        short M00_L14
-       jmp       near ptr M00_L05
-M00_L15:
+       jl        short M00_L13
+       jmp       near ptr M00_L06
+M00_L14:
        test      ecx,ecx
-       jl        short M00_L14
+       jl        short M00_L13
        mov       r8d,[rsi+8]
-       jmp       short M00_L13
-; Total bytes of code 429
+       jmp       short M00_L12
+; Total bytes of code 430
```
**Diff for FastSumEnumerable method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSumEnumerable()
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
-       mov       rcx,1DF36801210
+       mov       rcx,240ADC01210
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
-       mov       rdx,1DF36801208
+       mov       rdx,240ADC01208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
-       call      qword ptr [7FFD6DF06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,1DF36801210
+       call      qword ptr [7FFD6DF16BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,240ADC01210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
 M00_L06:
        mov       ecx,11
-       call      qword ptr [7FFD6E127E58]
+       call      qword ptr [7FFD6E137E58]
        int       3
 M00_L07:
        mov       rcx,[rdi+8]
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFD6E5E61A8]
+       call      qword ptr [7FFD6E5F6208]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFD6DE509B8
+       mov       r11,7FFD6DE609B0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFD6DE509C0
+       mov       r11,7FFD6DE609B8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE509C8
+       mov       r11,7FFD6DE609C0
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
-       mov       r11,7FFD6DE509D0
+       mov       r11,7FFD6DE609C8
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE509D0
+       mov       r11,7FFD6DE609C8
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
-       call      qword ptr [7FFD6E5E5B00]
+       call      qword ptr [7FFD6E5F5B18]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSumEnumerable method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSumEnumerable()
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
-       mov       rcx,1DF36801210
+       mov       rcx,14C57401210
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
-       mov       rdx,1DF36801208
+       mov       rdx,14C57401208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
-       call      qword ptr [7FFD6DF06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,1DF36801210
+       call      qword ptr [7FFD6DEF6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,14C57401210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
 M00_L06:
        mov       ecx,11
-       call      qword ptr [7FFD6E127E58]
+       call      qword ptr [7FFD6E117E58]
        int       3
 M00_L07:
        mov       rcx,[rdi+8]
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFD6E5E61A8]
+       call      qword ptr [7FFD6E5D61F0]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFD6DE509B8
+       mov       r11,7FFD6DE409B0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFD6DE509C0
+       mov       r11,7FFD6DE409B8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE509C8
+       mov       r11,7FFD6DE409C0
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
-       mov       r11,7FFD6DE509D0
+       mov       r11,7FFD6DE409C8
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE509D0
+       mov       r11,7FFD6DE409C8
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
-       call      qword ptr [7FFD6E5E5B00]
+       call      qword ptr [7FFD6E5D5B30]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSumEnumerable method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSumEnumerable()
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
-       mov       rcx,1DF36801210
+       mov       rcx,2C499401210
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
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
+       call      qword ptr [7FFD6E117E58]
+       int       3
+M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,1DF36801208
+       mov       rdx,2C499401208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
-       call      qword ptr [7FFD6DF06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,1DF36801210
+       call      qword ptr [7FFD6DEF6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,2C499401210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
-M00_L06:
-       mov       ecx,11
-       call      qword ptr [7FFD6E127E58]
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
-       call      qword ptr [7FFD6E5E61A8]
+       call      qword ptr [7FFD6E55F348]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFD6DE509B8
+       mov       r11,7FFD6DE409F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFD6DE509C0
+       mov       r11,7FFD6DE409F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE509C8
+       mov       r11,7FFD6DE40A00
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
-       mov       r11,7FFD6DE509D0
+       mov       r11,7FFD6DE40A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE509D0
+       mov       r11,7FFD6DE40A08
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
-       call      qword ptr [7FFD6E5E5B00]
+       call      qword ptr [7FFD6E5D5BD8]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSumEnumerable method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSumEnumerable()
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
-       mov       rcx,1DF36801210
+       mov       rcx,1D07CC01210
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
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
+       call      qword ptr [7FFD6E137E58]
+       int       3
+M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,1DF36801208
+       mov       rdx,1D07CC01208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
-       call      qword ptr [7FFD6DF06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,1DF36801210
+       call      qword ptr [7FFD6DF16BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,1D07CC01210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
-M00_L06:
-       mov       ecx,11
-       call      qword ptr [7FFD6E127E58]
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
-       call      qword ptr [7FFD6E5E61A8]
+       call      qword ptr [7FFD6E57F300]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFD6DE509B8
+       mov       r11,7FFD6DE609F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFD6DE509C0
+       mov       r11,7FFD6DE609F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE509C8
+       mov       r11,7FFD6DE60A00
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
-       mov       r11,7FFD6DE509D0
+       mov       r11,7FFD6DE60A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE509D0
+       mov       r11,7FFD6DE60A08
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
-       call      qword ptr [7FFD6E5E5B00]
+       call      qword ptr [7FFD6E5F5BC0]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSumEnumerable method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSumEnumerable()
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
-       mov       rcx,1DF36801210
+       mov       rcx,27C6E801210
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
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
+       call      qword ptr [7FFD6E127E58]
+       int       3
+M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,1DF36801208
+       mov       rdx,27C6E801208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
        call      qword ptr [7FFD6DF06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,1DF36801210
+       mov       rcx,27C6E801210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
-M00_L06:
-       mov       ecx,11
-       call      qword ptr [7FFD6E127E58]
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
-       call      qword ptr [7FFD6E5E61A8]
+       call      qword ptr [7FFD6E56F2E8]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFD6DE509B8
+       mov       r11,7FFD6DE509F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFD6DE509C0
+       mov       r11,7FFD6DE509F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE509C8
+       mov       r11,7FFD6DE50A00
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
-       mov       r11,7FFD6DE509D0
+       mov       r11,7FFD6DE50A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE509D0
+       mov       r11,7FFD6DE50A08
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
-       call      qword ptr [7FFD6E5E5B00]
+       call      qword ptr [7FFD6E5E5B78]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSumEnumerable method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSumEnumerable()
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
-       mov       rcx,1DF36801210
+       mov       rcx,1E3F6401210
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
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
+       call      qword ptr [7FFD6E117E58]
+       int       3
+M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,1DF36801208
+       mov       rdx,1E3F6401208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
-       call      qword ptr [7FFD6DF06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,1DF36801210
+       call      qword ptr [7FFD6DEF6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,1E3F6401210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
-M00_L06:
-       mov       ecx,11
-       call      qword ptr [7FFD6E127E58]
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
-       call      qword ptr [7FFD6E5E61A8]
+       call      qword ptr [7FFD6E5474B0]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFD6DE509B8
+       mov       r11,7FFD6DE40918
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFD6DE509C0
+       mov       r11,7FFD6DE40920
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE509C8
+       mov       r11,7FFD6DE40928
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
-       mov       r11,7FFD6DE509D0
+       mov       r11,7FFD6DE40930
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE509D0
+       mov       r11,7FFD6DE40930
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
-       call      qword ptr [7FFD6E5E5B00]
+       call      qword ptr [7FFD6E5C6568]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSumForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForEach method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForEach method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForEach method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForEach method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForEach method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForEach method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumSpan method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumSpan method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumSpan method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumSpan method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumSpan method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumSpan method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
mov       rax,[rbx+90]
        mov       [rax+18],rdx
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M00_L07:
        xor       ecx,ecx
-       call      qword ptr [7FFD6E557360]
+       call      qword ptr [7FFD6E547348]
        mov       rsi,rax
        jmp       near ptr M00_L00
 M00_L08:
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
mov       rax,[rbx+90]
        mov       [rax+18],rdx
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M00_L07:
        xor       ecx,ecx
-       call      qword ptr [7FFD6E557360]
+       call      qword ptr [7FFD6E557348]
        mov       rsi,rax
        jmp       near ptr M00_L00
 M00_L08:
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
mov       rax,[rbx+90]
        mov       [rax+18],rdx
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M00_L07:
        xor       ecx,ecx
-       call      qword ptr [7FFD6E557360]
+       call      qword ptr [7FFD6E567330]
        mov       rsi,rax
        jmp       near ptr M00_L00
 M00_L08:
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
mov       rax,[rbx+90]
        mov       [rax+18],rdx
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M00_L07:
        xor       ecx,ecx
-       call      qword ptr [7FFD6E557360]
+       call      qword ptr [7FFD6E557348]
        mov       rsi,rax
        jmp       near ptr M00_L00
 M00_L08:
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
mov       rax,[rbx+90]
        mov       [rax+18],rdx
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M00_L07:
        xor       ecx,ecx
-       call      qword ptr [7FFD6E557360]
+       call      qword ptr [7FFD6E577348]
        mov       rsi,rax
        jmp       near ptr M00_L00
 M00_L08:
```
**Diff for FastSumEnumerable method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSumEnumerable()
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
-       mov       rcx,240ADC01210
+       mov       rcx,14C57401210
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
-       mov       rdx,240ADC01208
+       mov       rdx,14C57401208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
-       call      qword ptr [7FFD6DF16BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,240ADC01210
+       call      qword ptr [7FFD6DEF6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,14C57401210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
 M00_L06:
        mov       ecx,11
-       call      qword ptr [7FFD6E137E58]
+       call      qword ptr [7FFD6E117E58]
        int       3
 M00_L07:
        mov       rcx,[rdi+8]
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFD6E5F6208]
+       call      qword ptr [7FFD6E5D61F0]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFD6DE609B0
+       mov       r11,7FFD6DE409B0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFD6DE609B8
+       mov       r11,7FFD6DE409B8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE609C0
+       mov       r11,7FFD6DE409C0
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
-       mov       r11,7FFD6DE609C8
+       mov       r11,7FFD6DE409C8
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE609C8
+       mov       r11,7FFD6DE409C8
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
-       call      qword ptr [7FFD6E5F5B18]
+       call      qword ptr [7FFD6E5D5B30]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSumEnumerable method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSumEnumerable()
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
-       mov       rcx,240ADC01210
+       mov       rcx,2C499401210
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
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
+       call      qword ptr [7FFD6E117E58]
+       int       3
+M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,240ADC01208
+       mov       rdx,2C499401208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
-       call      qword ptr [7FFD6DF16BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,240ADC01210
+       call      qword ptr [7FFD6DEF6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,2C499401210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
-M00_L06:
-       mov       ecx,11
-       call      qword ptr [7FFD6E137E58]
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
-       call      qword ptr [7FFD6E5F6208]
+       call      qword ptr [7FFD6E55F348]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFD6DE609B0
+       mov       r11,7FFD6DE409F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFD6DE609B8
+       mov       r11,7FFD6DE409F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE609C0
+       mov       r11,7FFD6DE40A00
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
-       mov       r11,7FFD6DE609C8
+       mov       r11,7FFD6DE40A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE609C8
+       mov       r11,7FFD6DE40A08
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
-       call      qword ptr [7FFD6E5F5B18]
+       call      qword ptr [7FFD6E5D5BD8]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSumEnumerable method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSumEnumerable()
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
-       mov       rcx,240ADC01210
+       mov       rcx,1D07CC01210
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
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
+       call      qword ptr [7FFD6E137E58]
+       int       3
+M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,240ADC01208
+       mov       rdx,1D07CC01208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
        call      qword ptr [7FFD6DF16BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,240ADC01210
+       mov       rcx,1D07CC01210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
-M00_L06:
-       mov       ecx,11
-       call      qword ptr [7FFD6E137E58]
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
-       call      qword ptr [7FFD6E5F6208]
+       call      qword ptr [7FFD6E57F300]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFD6DE609B0
+       mov       r11,7FFD6DE609F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFD6DE609B8
+       mov       r11,7FFD6DE609F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE609C0
+       mov       r11,7FFD6DE60A00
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
-       mov       r11,7FFD6DE609C8
+       mov       r11,7FFD6DE60A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE609C8
+       mov       r11,7FFD6DE60A08
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
-       call      qword ptr [7FFD6E5F5B18]
+       call      qword ptr [7FFD6E5F5BC0]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSumEnumerable method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSumEnumerable()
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
-       mov       rcx,240ADC01210
+       mov       rcx,27C6E801210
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
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
+       call      qword ptr [7FFD6E127E58]
+       int       3
+M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,240ADC01208
+       mov       rdx,27C6E801208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
-       call      qword ptr [7FFD6DF16BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,240ADC01210
+       call      qword ptr [7FFD6DF06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,27C6E801210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
-M00_L06:
-       mov       ecx,11
-       call      qword ptr [7FFD6E137E58]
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
-       call      qword ptr [7FFD6E5F6208]
+       call      qword ptr [7FFD6E56F2E8]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFD6DE609B0
+       mov       r11,7FFD6DE509F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFD6DE609B8
+       mov       r11,7FFD6DE509F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE609C0
+       mov       r11,7FFD6DE50A00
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
-       mov       r11,7FFD6DE609C8
+       mov       r11,7FFD6DE50A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE609C8
+       mov       r11,7FFD6DE50A08
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
-       call      qword ptr [7FFD6E5F5B18]
+       call      qword ptr [7FFD6E5E5B78]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSumEnumerable method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSumEnumerable()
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
-       mov       rcx,240ADC01210
+       mov       rcx,1E3F6401210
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
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
+       call      qword ptr [7FFD6E117E58]
+       int       3
+M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,240ADC01208
+       mov       rdx,1E3F6401208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
-       call      qword ptr [7FFD6DF16BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,240ADC01210
+       call      qword ptr [7FFD6DEF6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,1E3F6401210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
-M00_L06:
-       mov       ecx,11
-       call      qword ptr [7FFD6E137E58]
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
-       call      qword ptr [7FFD6E5F6208]
+       call      qword ptr [7FFD6E5474B0]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFD6DE609B0
+       mov       r11,7FFD6DE40918
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFD6DE609B8
+       mov       r11,7FFD6DE40920
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE609C0
+       mov       r11,7FFD6DE40928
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
-       mov       r11,7FFD6DE609C8
+       mov       r11,7FFD6DE40930
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE609C8
+       mov       r11,7FFD6DE40930
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
-       call      qword ptr [7FFD6E5F5B18]
+       call      qword ptr [7FFD6E5C6568]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSumForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForEach method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForEach method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForEach method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForEach method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForEach method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumSpan method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumSpan method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumSpan method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumSpan method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumSpan method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
mov       rax,[rbx+90]
        mov       [rax+18],rdx
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M00_L07:
        xor       ecx,ecx
-       call      qword ptr [7FFD6E547348]
+       call      qword ptr [7FFD6E557348]
        mov       rsi,rax
        jmp       near ptr M00_L00
 M00_L08:
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
mov       rax,[rbx+90]
        mov       [rax+18],rdx
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M00_L07:
        xor       ecx,ecx
-       call      qword ptr [7FFD6E547348]
+       call      qword ptr [7FFD6E567330]
        mov       rsi,rax
        jmp       near ptr M00_L00
 M00_L08:
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
mov       rax,[rbx+90]
        mov       [rax+18],rdx
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M00_L07:
        xor       ecx,ecx
-       call      qword ptr [7FFD6E547348]
+       call      qword ptr [7FFD6E557348]
        mov       rsi,rax
        jmp       near ptr M00_L00
 M00_L08:
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
mov       rax,[rbx+90]
        mov       [rax+18],rdx
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M00_L07:
        xor       ecx,ecx
-       call      qword ptr [7FFD6E547348]
+       call      qword ptr [7FFD6E577348]
        mov       rsi,rax
        jmp       near ptr M00_L00
 M00_L08:
```
**Diff for FastSumEnumerable method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSumEnumerable()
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
-       mov       rcx,14C57401210
+       mov       rcx,2C499401210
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
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
+       call      qword ptr [7FFD6E117E58]
+       int       3
+M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,14C57401208
+       mov       rdx,2C499401208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
        call      qword ptr [7FFD6DEF6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,14C57401210
+       mov       rcx,2C499401210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
-M00_L06:
-       mov       ecx,11
-       call      qword ptr [7FFD6E117E58]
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
-       call      qword ptr [7FFD6E5D61F0]
+       call      qword ptr [7FFD6E55F348]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFD6DE409B0
+       mov       r11,7FFD6DE409F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFD6DE409B8
+       mov       r11,7FFD6DE409F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE409C0
+       mov       r11,7FFD6DE40A00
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
-       mov       r11,7FFD6DE409C8
+       mov       r11,7FFD6DE40A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE409C8
+       mov       r11,7FFD6DE40A08
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
-       call      qword ptr [7FFD6E5D5B30]
+       call      qword ptr [7FFD6E5D5BD8]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSumEnumerable method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSumEnumerable()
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
-       mov       rcx,14C57401210
+       mov       rcx,1D07CC01210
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
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
+       call      qword ptr [7FFD6E137E58]
+       int       3
+M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,14C57401208
+       mov       rdx,1D07CC01208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
-       call      qword ptr [7FFD6DEF6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,14C57401210
+       call      qword ptr [7FFD6DF16BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,1D07CC01210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
-M00_L06:
-       mov       ecx,11
-       call      qword ptr [7FFD6E117E58]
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
-       call      qword ptr [7FFD6E5D61F0]
+       call      qword ptr [7FFD6E57F300]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFD6DE409B0
+       mov       r11,7FFD6DE609F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFD6DE409B8
+       mov       r11,7FFD6DE609F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE409C0
+       mov       r11,7FFD6DE60A00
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
-       mov       r11,7FFD6DE409C8
+       mov       r11,7FFD6DE60A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE409C8
+       mov       r11,7FFD6DE60A08
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
-       call      qword ptr [7FFD6E5D5B30]
+       call      qword ptr [7FFD6E5F5BC0]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSumEnumerable method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSumEnumerable()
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
-       mov       rcx,14C57401210
+       mov       rcx,27C6E801210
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
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
+       call      qword ptr [7FFD6E127E58]
+       int       3
+M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,14C57401208
+       mov       rdx,27C6E801208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
-       call      qword ptr [7FFD6DEF6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,14C57401210
+       call      qword ptr [7FFD6DF06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,27C6E801210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
-M00_L06:
-       mov       ecx,11
-       call      qword ptr [7FFD6E117E58]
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
-       call      qword ptr [7FFD6E5D61F0]
+       call      qword ptr [7FFD6E56F2E8]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFD6DE409B0
+       mov       r11,7FFD6DE509F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFD6DE409B8
+       mov       r11,7FFD6DE509F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE409C0
+       mov       r11,7FFD6DE50A00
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
-       mov       r11,7FFD6DE409C8
+       mov       r11,7FFD6DE50A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE409C8
+       mov       r11,7FFD6DE50A08
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
-       call      qword ptr [7FFD6E5D5B30]
+       call      qword ptr [7FFD6E5E5B78]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSumEnumerable method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSumEnumerable()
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
-       mov       rcx,14C57401210
+       mov       rcx,1E3F6401210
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
        mov       rdx,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
+       call      qword ptr [7FFD6E117E58]
+       int       3
+M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,14C57401208
+       mov       rdx,1E3F6401208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
        call      qword ptr [7FFD6DEF6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,14C57401210
+       mov       rcx,1E3F6401210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
-M00_L06:
-       mov       ecx,11
-       call      qword ptr [7FFD6E117E58]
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
-       call      qword ptr [7FFD6E5D61F0]
+       call      qword ptr [7FFD6E5474B0]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFD6DE409B0
+       mov       r11,7FFD6DE40918
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFD6DE409B8
+       mov       r11,7FFD6DE40920
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE409C0
+       mov       r11,7FFD6DE40928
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
-       mov       r11,7FFD6DE409C8
+       mov       r11,7FFD6DE40930
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE409C8
+       mov       r11,7FFD6DE40930
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
-       call      qword ptr [7FFD6E5D5B30]
+       call      qword ptr [7FFD6E5C6568]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSumForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForEach method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForEach method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForEach method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForEach method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumSpan method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumSpan method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumSpan method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumSpan method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
mov       rax,[rbx+90]
        mov       [rax+18],rdx
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M00_L07:
        xor       ecx,ecx
-       call      qword ptr [7FFD6E557348]
+       call      qword ptr [7FFD6E567330]
        mov       rsi,rax
        jmp       near ptr M00_L00
 M00_L08:
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
mov       rax,[rbx+90]
        mov       [rax+18],rdx
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M00_L07:
        xor       ecx,ecx
-       call      qword ptr [7FFD6E557348]
+       call      qword ptr [7FFD6E577348]
        mov       rsi,rax
        jmp       near ptr M00_L00
 M00_L08:
```
**Diff for FastSumEnumerable method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSumEnumerable()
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
-       mov       rcx,2C499401210
+       mov       rcx,1D07CC01210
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
-       call      qword ptr [7FFD6E117E58]
+       call      qword ptr [7FFD6E137E58]
        int       3
 M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,2C499401208
+       mov       rdx,1D07CC01208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
-       call      qword ptr [7FFD6DEF6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,2C499401210
+       call      qword ptr [7FFD6DF16BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,1D07CC01210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFD6E55F348]
+       call      qword ptr [7FFD6E57F300]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFD6DE409F0
+       mov       r11,7FFD6DE609F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFD6DE409F8
+       mov       r11,7FFD6DE609F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE40A00
+       mov       r11,7FFD6DE60A00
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
-       mov       r11,7FFD6DE40A08
+       mov       r11,7FFD6DE60A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE40A08
+       mov       r11,7FFD6DE60A08
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
-       call      qword ptr [7FFD6E5D5BD8]
+       call      qword ptr [7FFD6E5F5BC0]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSumEnumerable method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSumEnumerable()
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
-       mov       rcx,2C499401210
+       mov       rcx,27C6E801210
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
-       call      qword ptr [7FFD6E117E58]
+       call      qword ptr [7FFD6E127E58]
        int       3
 M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,2C499401208
+       mov       rdx,27C6E801208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
-       call      qword ptr [7FFD6DEF6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,2C499401210
+       call      qword ptr [7FFD6DF06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,27C6E801210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFD6E55F348]
+       call      qword ptr [7FFD6E56F2E8]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFD6DE409F0
+       mov       r11,7FFD6DE509F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFD6DE409F8
+       mov       r11,7FFD6DE509F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE40A00
+       mov       r11,7FFD6DE50A00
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
-       mov       r11,7FFD6DE40A08
+       mov       r11,7FFD6DE50A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE40A08
+       mov       r11,7FFD6DE50A08
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
-       call      qword ptr [7FFD6E5D5BD8]
+       call      qword ptr [7FFD6E5E5B78]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSumEnumerable method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSumEnumerable()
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
-       mov       rcx,2C499401210
+       mov       rcx,1E3F6401210
        mov       rdi,[rcx]
        test      rdi,rdi
        je        near ptr M00_L06
        mov       ecx,11
        call      qword ptr [7FFD6E117E58]
        int       3
 M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,2C499401208
+       mov       rdx,1E3F6401208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
        call      qword ptr [7FFD6DEF6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,2C499401210
+       mov       rcx,1E3F6401210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFD6E55F348]
+       call      qword ptr [7FFD6E5474B0]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFD6DE409F0
+       mov       r11,7FFD6DE40918
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFD6DE409F8
+       mov       r11,7FFD6DE40920
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE40A00
+       mov       r11,7FFD6DE40928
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
-       mov       r11,7FFD6DE40A08
+       mov       r11,7FFD6DE40930
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE40A08
+       mov       r11,7FFD6DE40930
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
-       call      qword ptr [7FFD6E5D5BD8]
+       call      qword ptr [7FFD6E5C6568]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSumForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForEach method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForEach method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForEach method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumSpan method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumSpan method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumSpan method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
mov       rax,[rbx+90]
        mov       [rax+18],rdx
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M00_L07:
        xor       ecx,ecx
-       call      qword ptr [7FFD6E567330]
+       call      qword ptr [7FFD6E557348]
        mov       rsi,rax
        jmp       near ptr M00_L00
 M00_L08:
```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
mov       rax,[rbx+90]
        mov       [rax+18],rdx
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M00_L07:
        xor       ecx,ecx
-       call      qword ptr [7FFD6E567330]
+       call      qword ptr [7FFD6E577348]
        mov       rsi,rax
        jmp       near ptr M00_L00
 M00_L08:
```
**Diff for FastSumEnumerable method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSumEnumerable()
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
-       mov       rcx,1D07CC01210
+       mov       rcx,27C6E801210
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
-       call      qword ptr [7FFD6E137E58]
+       call      qword ptr [7FFD6E127E58]
        int       3
 M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,1D07CC01208
+       mov       rdx,27C6E801208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
-       call      qword ptr [7FFD6DF16BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,1D07CC01210
+       call      qword ptr [7FFD6DF06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,27C6E801210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFD6E57F300]
+       call      qword ptr [7FFD6E56F2E8]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFD6DE609F0
+       mov       r11,7FFD6DE509F0
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFD6DE609F8
+       mov       r11,7FFD6DE509F8
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE60A00
+       mov       r11,7FFD6DE50A00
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
-       mov       r11,7FFD6DE60A08
+       mov       r11,7FFD6DE50A08
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE60A08
+       mov       r11,7FFD6DE50A08
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
-       call      qword ptr [7FFD6E5F5BC0]
+       call      qword ptr [7FFD6E5E5B78]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSumEnumerable method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSumEnumerable()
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
-       mov       rcx,1D07CC01210
+       mov       rcx,1E3F6401210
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
-       call      qword ptr [7FFD6E137E58]
+       call      qword ptr [7FFD6E117E58]
        int       3
 M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,1D07CC01208
+       mov       rdx,1E3F6401208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
-       call      qword ptr [7FFD6DF16BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,1D07CC01210
+       call      qword ptr [7FFD6DEF6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,1E3F6401210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFD6E57F300]
+       call      qword ptr [7FFD6E5474B0]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFD6DE609F0
+       mov       r11,7FFD6DE40918
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFD6DE609F8
+       mov       r11,7FFD6DE40920
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE60A00
+       mov       r11,7FFD6DE40928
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
-       mov       r11,7FFD6DE60A08
+       mov       r11,7FFD6DE40930
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE60A08
+       mov       r11,7FFD6DE40930
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
-       call      qword ptr [7FFD6E5F5BC0]
+       call      qword ptr [7FFD6E5C6568]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSumForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForEach method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForEach method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumSpan method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumSpan method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSum method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
mov       rax,[rbx+90]
        mov       [rax+18],rdx
        vzeroupper
        add       rsp,28
        pop       rbx
        pop       rsi
        ret
 M00_L07:
        xor       ecx,ecx
-       call      qword ptr [7FFD6E557348]
+       call      qword ptr [7FFD6E577348]
        mov       rsi,rax
        jmp       near ptr M00_L00
 M00_L08:
```
**Diff for FastSumEnumerable method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff
; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark.FastSumEnumerable()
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
-       mov       rcx,27C6E801210
+       mov       rcx,1E3F6401210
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
-       call      qword ptr [7FFD6E127E58]
+       call      qword ptr [7FFD6E117E58]
        int       3
 M00_L06:
        mov       rcx,offset MT_System.Func<System.Byte, System.Int64>
        call      CORINFO_HELP_NEWSFAST
        mov       rdi,rax
-       mov       rdx,27C6E801208
+       mov       rdx,1E3F6401208
        mov       rdx,[rdx]
        mov       rcx,rdi
        mov       r8,offset DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
-       call      qword ptr [7FFD6DF06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
-       mov       rcx,27C6E801210
+       call      qword ptr [7FFD6DEF6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
+       mov       rcx,1E3F6401210
        mov       rdx,rdi
        call      CORINFO_HELP_ASSIGN_REF
        jmp       near ptr M00_L00
        mov       rcx,[rdi+8]
        call      qword ptr [rdi+18]
        mov       rdx,rax
        jmp       short M00_L04
 M00_L08:
        mov       ecx,r13d
-       call      qword ptr [7FFD6E56F2E8]
+       call      qword ptr [7FFD6E5474B0]
        int       3
 M00_L09:
        mov       rcx,rsi
-       mov       r11,7FFD6DE509F0
+       mov       r11,7FFD6DE40918
        call      qword ptr [r11]
        mov       rcx,rax
        mov       [rbp-40],rcx
 M00_L10:
        mov       rcx,[rbp-40]
        mov       r11,[rcx]
-       mov       r11,7FFD6DE509F8
+       mov       r11,7FFD6DE40920
        call      qword ptr [r11]
        test      eax,eax
        je        short M00_L12
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE50A00
+       mov       r11,7FFD6DE40928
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
-       mov       r11,7FFD6DE50A08
+       mov       r11,7FFD6DE40930
        call      qword ptr [r11]
        jmp       near ptr M00_L02
 M00_L13:
        call      CORINFO_HELP_OVERFLOW
        int       3
        sub       rsp,28
        cmp       qword ptr [rbp-40],0
        je        short M00_L14
        mov       rcx,[rbp-40]
-       mov       r11,7FFD6DE50A08
+       mov       r11,7FFD6DE40930
        call      qword ptr [r11]
 M00_L14:
        nop
        nop
        add       rsp,28
        ret
 ; Total bytes of code 486
 ; DotNetTips.Spargine.Extensions.BenchmarkTests.ArrayExtensionsFastSumBenchmark+<>c.<FastSumEnumerable>b__7_0(Byte)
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
-       call      qword ptr [7FFD6E5E5B78]
+       call      qword ptr [7FFD6E5C6568]
        int       3
 ; Total bytes of code 44
```
**Diff for FastSumForLoop method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumForEach method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
**Diff for FastSumSpan method between:**
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
.NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))
```diff

```
