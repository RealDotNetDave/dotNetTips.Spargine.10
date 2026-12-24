## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.OpenTelemetryExtensionsBenchmark.AddTagsIfPresent()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,48
       lea       rbp,[rsp+80]
       xor       eax,eax
       mov       [rbp-48],rax
       mov       rbx,rcx
       mov       rcx,offset MT_System.Diagnostics.Activity
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,2267FC02258
       mov       rdx,[rcx]
       lea       rcx,[rsi+88]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rsi+0A8],1
       mov       rcx,26714CD1588
       mov       [rsi+80],rcx
       mov       [rbp-50],rsi
       mov       rcx,rsi
       call      qword ptr [7FFE3A88ED60]; System.Diagnostics.Activity.Start()
       mov       rsi,[rbx+1B0]
       test      rsi,rsi
       je        near ptr M00_L13
       mov       edi,[rsi+8]
       test      edi,edi
       je        near ptr M00_L13
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<System.Collections.Generic.KeyValuePair<System.String, System.Object>>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rcx,r14
       mov       edx,edi
       call      qword ptr [7FFE3A88F8E8]; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
M00_L00:
       mov       ecx,[r14+8]
       inc       ecx
       mov       eax,ecx
       cmp       eax,[r14+0C]
       jae       near ptr M00_L12
       mov       [r14+8],eax
       mov       rax,[r14+10]
       cmp       ecx,[rax+8]
       jae       near ptr M00_L18
       mov       ecx,ecx
       shl       rcx,4
       lea       rcx,[rax+rcx+10]
       mov       rsi,[rcx]
       mov       rdi,[rcx+8]
       mov       rcx,rsi
       test      rcx,rcx
       je        short M00_L00
       xor       r15d,r15d
       cmp       dword ptr [rsi+8],0
       jle       short M00_L00
M00_L01:
       movzx     ecx,word ptr [rsi+r15*2+0C]
       cmp       ecx,100
       jge       near ptr M00_L14
       mov       rax,7FFE8CBF6C20
       test      byte ptr [rax+rcx],80
       jne       near ptr M00_L15
M00_L02:
       test      rdi,rdi
       je        short M00_L00
       mov       rcx,[rbp-50]
       cmp       qword ptr [rcx+40],0
       jne       near ptr M00_L03
       mov       rcx,offset MT_System.Diagnostics.Activity+TagsLinkedList
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       rcx,[rbp-50]
       lea       r13,[rcx+40]
       mov       rcx,offset MT_System.Diagnostics.DiagNode<System.Collections.Generic.KeyValuePair<System.String, System.Object>>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       lea       rcx,[r12+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r12+18]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r15+8]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r15+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       test      r13,r13
       je        near ptr M00_L17
       mov       rcx,r13
       mov       rdx,r15
       xor       r8d,r8d
       call      00007FFE99E657D0
       test      rax,rax
       je        near ptr M00_L00
M00_L03:
       mov       rcx,[rbp-50]
       mov       r15,[rcx+40]
       cmp       [r15],r15b
       mov       [rbp-58],r15
       xor       eax,eax
       mov       [rbp-3C],eax
       mov       rcx,r15
       call      00007FFE99ECDBB0
       test      eax,eax
       je        near ptr M00_L09
M00_L04:
       mov       dword ptr [rbp-3C],1
       mov       r13,[r15+8]
       test      r13,r13
       je        short M00_L07
M00_L05:
       mov       r8,[r13+10]
       cmp       r8,rsi
       je        near ptr M00_L08
       test      r8,r8
       je        short M00_L06
       mov       edx,[r8+8]
       cmp       edx,[rsi+8]
       jne       short M00_L06
       lea       rcx,[r8+0C]
       mov       r8d,[r8+8]
       add       r8d,r8d
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFE3A23FBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       test      eax,eax
       jne       short M00_L08
M00_L06:
       mov       r13,[r13+8]
       test      r13,r13
       jne       short M00_L05
M00_L07:
       mov       rcx,offset MT_System.Diagnostics.DiagNode<System.Collections.Generic.KeyValuePair<System.String, System.Object>>
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       lea       rcx,[r13+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r13+18]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       cmp       qword ptr [r15+8],0
       je        short M00_L10
       mov       rcx,[r15+10]
       lea       rcx,[rcx+8]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r15+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L11
M00_L08:
       lea       rcx,[r13+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r13+18]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L11
M00_L09:
       mov       rcx,r15
       call      qword ptr [7FFE3A9269A0]; System.Threading.Monitor.Enter_Slowpath(System.Object)
       jmp       near ptr M00_L04
M00_L10:
       lea       rcx,[r15+10]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r15+8]
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       nop
M00_L11:
       mov       rcx,[rbp-58]
       call      00007FFE99ECDAD0
       test      eax,eax
       je        near ptr M00_L00
       jmp       short M00_L16
M00_L12:
       mov       ecx,[r14+0C]
       mov       [r14+8],ecx
M00_L13:
       mov       rcx,[rbp-50]
       mov       [rbp-48],rcx
       mov       rbx,[rbx+90]
       mov       rdx,[rbp-48]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rbx+8],rcx
       jmp       short M00_L19
M00_L14:
       call      qword ptr [7FFE3A926EC8]
       test      eax,eax
       je        near ptr M00_L02
M00_L15:
       inc       r15d
       cmp       [rsi+8],r15d
       jg        near ptr M00_L01
       jmp       near ptr M00_L00
M00_L16:
       mov       ecx,eax
       mov       rdx,[rbp-58]
       call      qword ptr [7FFE3A926430]
       jmp       near ptr M00_L00
M00_L17:
       call      qword ptr [7FFE3A926BC8]
       int       3
M00_L18:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L19:
       mov       rcx,[rbp-50]
       test      byte ptr [rcx+0A4],80
       jne       short M00_L20
       call      qword ptr [7FFE3A88FAB0]; System.Diagnostics.Activity.Stop()
       mov       rcx,[rbp-50]
M00_L20:
       mov       rbx,[rcx]
       test      dword ptr [rbx],100000
       jne       short M00_L22
M00_L21:
       add       rsp,48
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L22:
       call      00007FFE99E81A40
       jmp       short M00_L21
       sub       rsp,28
       cmp       dword ptr [rbp-3C],0
       je        short M00_L23
       mov       rcx,[rbp-58]
       call      00007FFE99ECDAD0
       test      eax,eax
       je        short M00_L23
       mov       ecx,eax
       mov       rdx,[rbp-58]
       call      qword ptr [7FFE3A926430]
M00_L23:
       nop
       add       rsp,28
       ret
       sub       rsp,28
       mov       rcx,[rbp-50]
       test      byte ptr [rcx+0A4],80
       jne       short M00_L24
       call      qword ptr [7FFE3A88FAB0]; System.Diagnostics.Activity.Stop()
       mov       rcx,[rbp-50]
M00_L24:
       mov       rbx,[rcx]
       test      dword ptr [rbx],100000
       je        short M00_L25
       call      00007FFE99E81A40
M00_L25:
       nop
       add       rsp,28
       ret
; Total bytes of code 965
```
```assembly
; System.Diagnostics.Activity.Start()
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0A0
       xor       eax,eax
       mov       [rsp+38],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+40],ymm4
       vmovdqu   ymmword ptr [rsp+60],ymm4
       vmovdqa   xmmword ptr [rsp+80],xmm4
       mov       [rsp+90],rax
       mov       rax,0CBF9A741DC93
       mov       [rsp+98],rax
       mov       rbx,rcx
       mov       [rsp+30],rbx
       cmp       qword ptr [rbx+10],0
       jne       near ptr M01_L21
       cmp       qword ptr [rbx+38],0
       jne       near ptr M01_L21
       mov       rcx,2267FC02260
       mov       rsi,[rcx]
       mov       rcx,gs:[58]
       mov       rcx,[rcx+40]
       cmp       dword ptr [rcx+238],4
       jle       near ptr M01_L22
       mov       rcx,[rcx+240]
       mov       rax,[rcx+20]
       test      rax,rax
       je        near ptr M01_L22
M01_L00:
       mov       rax,[rax+10]
       test      rax,rax
       jne       short M01_L01
       call      qword ptr [7FFE3A45FDB0]; System.Threading.Thread.InitializeCurrentThread()
M01_L01:
       mov       rcx,[rax+8]
       test      rcx,rcx
       je        short M01_L02
       mov       rcx,[rcx+8]
       lea       r8,[rsp+90]
       mov       rdx,rsi
       mov       r11,7FFE3A180AC8
       call      qword ptr [r11]
       mov       rdx,[rsp+90]
       jmp       short M01_L03
M01_L02:
       xor       edx,edx
M01_L03:
       xor       ecx,ecx
       mov       [rsp+90],rcx
       mov       rsi,rdx
       test      rsi,rsi
       je        short M01_L04
       mov       rcx,offset MT_System.Diagnostics.Activity
       cmp       [rsi],rcx
       je        short M01_L04
       call      qword ptr [7FFE3A23FD08]; System.Runtime.CompilerServices.CastHelpers.ChkCastClassSpecial(Void*, System.Object)
       mov       rsi,rax
M01_L04:
       mov       rdx,rsi
       lea       rcx,[rbx+78]
       call      CORINFO_HELP_ASSIGN_REF
       cmp       qword ptr [rbx+20],0
       jne       short M01_L05
       cmp       qword ptr [rbx+28],0
       jne       short M01_L05
       test      rsi,rsi
       jne       near ptr M01_L23
M01_L05:
       mov       rcx,[rbx+0B8]
       shl       rcx,2
       jne       short M01_L08
       lea       rcx,[rsp+88]
       mov       rax,7FFEC0795640
       call      rax
       mov       rbx,[rsp+88]
       mov       rax,2267FC01B20
       mov       rsi,[rax]
       sub       rbx,[rsi+8]
       cmp       dword ptr [7FFE9A183B10],0
       jne       near ptr M01_L24
M01_L06:
       mov       eax,0B2D05E00
       cmp       rbx,rax
       jae       near ptr M01_L25
       add       rbx,[rsi+10]
M01_L07:
       mov       rsi,[rsp+30]
       mov       [rsi+0B8],rbx
M01_L08:
       mov       rbx,[rsp+30]
       test      byte ptr [rbx+0A4],3
       jne       short M01_L11
       cmp       byte ptr [7FFE3A17B17C],0
       jne       short M01_L09
       cmp       qword ptr [rbx+90],0
       jne       near ptr M01_L28
       cmp       qword ptr [rbx+28],0
       jne       near ptr M01_L27
       cmp       qword ptr [rbx+20],0
       jne       near ptr M01_L26
M01_L09:
       call      qword ptr [7FFE3A88F3C0]; System.Diagnostics.Activity.get_DefaultIdFormat()
M01_L10:
       movzx     ecx,byte ptr [rbx+0A4]
       and       ecx,0FC
       movzx     eax,al
       and       eax,3
       or        ecx,eax
       mov       [rbx+0A4],cl
M01_L11:
       movzx     ecx,byte ptr [rbx+0A4]
       and       ecx,3
       cmp       ecx,2
       jne       near ptr M01_L37
       cmp       qword ptr [rbx+30],0
       jne       near ptr M01_L15
       mov       rcx,rbx
       call      qword ptr [7FFE3A88F510]; System.Diagnostics.Activity.TrySetTraceIdFromParent()
       test      eax,eax
       jne       near ptr M01_L35
       mov       rax,2267FC02278
       mov       rsi,[rax]
       test      rsi,rsi
       jne       near ptr M01_L34
       lea       rsi,[rsp+20]
       call      qword ptr [7FFE3A88F6A8]; System.Diagnostics.RandomNumberGenerator.get_Current()
       mov       rcx,[rax+10]
       lea       rdx,[rcx+rcx*4]
       rol       rdx,7
       lea       rdx,[rdx+rdx*8]
       mov       r8,rcx
       shl       r8,11
       mov       r10,[rax+18]
       mov       r9,[rax+8]
       xor       r10,r9
       mov       [rax+18],r10
       mov       r11,rcx
       xor       r11,[rax+20]
       mov       [rax+20],r11
       xor       rcx,r10
       mov       [rax+10],rcx
       xor       r9,r11
       mov       [rax+8],r9
       xor       r8,r10
       mov       [rax+18],r8
       rol       r11,2D
       mov       [rax+20],r11
       mov       [rsi],rdx
       mov       rcx,rax
       call      qword ptr [7FFE3A88F6C0]; System.Diagnostics.RandomNumberGenerator.Next()
       mov       [rsi+8],rax
       mov       rcx,2267FC01F48
       mov       rdi,[rcx]
       mov       [rsp+68],rsi
       mov       dword ptr [rsp+70],10
       mov       dword ptr [rsp+78],2020
       test      rdi,rdi
       jne       short M01_L12
       mov       rcx,offset MT_System.Buffers.SpanAction<System.Char, System.HexConverter+SpanCasingPair>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rcx,2267FC01F40
       mov       rdx,[rcx]
       lea       rcx,[rdi+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,offset System.HexConverter+<>c.<ToString>b__7_0(System.Span`1<Char>, SpanCasingPair)
       mov       [rdi+18],rcx
       mov       rcx,2267FC01F48
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
M01_L12:
       mov       rcx,offset MT_System.String
       mov       edx,20
       call      00007FFE99EC4D30
       mov       rsi,rax
       cmp       [rsi],sil
       lea       rdx,[rsi+0C]
       mov       [rsp+38],rdx
       mov       dword ptr [rsp+40],20
       lea       rdx,[rsp+38]
       lea       r8,[rsp+68]
       mov       rcx,[rdi+8]
       call      qword ptr [rdi+18]
       test      byte ptr [rbx+0A5],80
       jne       short M01_L13
       cmp       qword ptr [rbx+90],0
       jne       near ptr M01_L29
       cmp       qword ptr [rbx+20],0
       jne       near ptr M01_L30
M01_L13:
       movzx     ecx,byte ptr [rbx+0A5]
       and       ecx,0FFFFFF7F
       or        ecx,82
       mov       [rbx+0A5],cl
M01_L14:
       mov       rdx,rsi
       mov       rcx,26714CD1C58
       test      rdx,rdx
       cmove     rdx,rcx
       lea       rcx,[rbx+30]
       call      CORINFO_HELP_ASSIGN_REF
M01_L15:
       test      byte ptr [rbx+0A5],80
       je        near ptr M01_L36
M01_L16:
       lea       rsi,[rsp+60]
       call      qword ptr [7FFE3A88F6A8]; System.Diagnostics.RandomNumberGenerator.get_Current()
       mov       rcx,rax
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A88F6C0]; System.Diagnostics.RandomNumberGenerator.Next()
       mov       [rsi],rax
       lea       rcx,[rsp+60]
       mov       rax,2267FC01F48
       mov       rsi,[rax]
       mov       [rsp+48],rcx
       mov       dword ptr [rsp+50],8
       mov       dword ptr [rsp+58],2020
       test      rsi,rsi
       jne       short M01_L17
       mov       rcx,offset MT_System.Buffers.SpanAction<System.Char, System.HexConverter+SpanCasingPair>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,2267FC01F40
       mov       rdx,[rcx]
       lea       rcx,[rsi+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,offset System.HexConverter+<>c.<ToString>b__7_0(System.Span`1<Char>, SpanCasingPair)
       mov       [rsi+18],rcx
       mov       rcx,2267FC01F48
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
M01_L17:
       mov       rcx,offset MT_System.String
       mov       edx,10
       call      00007FFE99EC4D30
       mov       rdi,rax
       cmp       [rdi],dil
       lea       rdx,[rdi+0C]
       mov       [rsp+38],rdx
       mov       dword ptr [rsp+40],10
       lea       rdx,[rsp+38]
       lea       r8,[rsp+48]
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       lea       rcx,[rbx+38]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
M01_L18:
       mov       rcx,rbx
       call      qword ptr [7FFE3A88F420]; System.Diagnostics.Activity.SetCurrent(System.Diagnostics.Activity)
       mov       rcx,[rbx+88]
       mov       rsi,[rcx+8]
       test      rsi,rsi
       jne       near ptr M01_L38
M01_L19:
       mov       rax,rbx
       mov       r8,0CBF9A741DC93
       cmp       [rsp+98],r8
       je        short M01_L20
       call      CORINFO_HELP_FAIL_FAST
M01_L20:
       nop
       add       rsp,0A0
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M01_L21:
       mov       rcx,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,26714CD1D40
       call      qword ptr [7FFE3A92CBB8]
       mov       rdx,rax
       mov       rcx,rsi
       call      qword ptr [7FFE3A45D818]; System.InvalidOperationException..ctor(System.String)
       mov       rcx,rsi
       call      qword ptr [7FFE3A88EDD8]
       jmp       short M01_L19
M01_L22:
       mov       ecx,4
       call      System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       near ptr M01_L00
M01_L23:
       lea       rcx,[rbx+90]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M01_L05
M01_L24:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L06
M01_L25:
       call      qword ptr [7FFE3A766F40]; System.DateTime.UpdateLeapSecondCacheAndReturnUtcNow()
       mov       rbx,rax
       jmp       near ptr M01_L07
M01_L26:
       mov       rcx,[rbx+20]
       call      qword ptr [7FFE3A88F3A8]
       test      eax,eax
       jne       short M01_L27
       mov       eax,1
       jmp       near ptr M01_L10
M01_L27:
       mov       eax,2
       jmp       near ptr M01_L10
M01_L28:
       mov       rax,[rbx+90]
       movzx     eax,byte ptr [rax+0A4]
       and       eax,3
       jmp       near ptr M01_L10
M01_L29:
       mov       rcx,[rbx+90]
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A88F558]; System.Diagnostics.Activity.get_ActivityTraceFlags()
       movzx     ecx,al
       or        ecx,80
       mov       [rbx+0A5],cl
       jmp       near ptr M01_L13
M01_L30:
       mov       rcx,[rbx+20]
       call      qword ptr [7FFE3A88F3A8]
       test      eax,eax
       je        near ptr M01_L13
       mov       rcx,[rbx+20]
       cmp       dword ptr [rcx+8],35
       jbe       near ptr M01_L40
       movzx     ecx,word ptr [rcx+76]
       lea       edx,[rcx-30]
       cmp       edx,9
       jbe       short M01_L31
       add       ecx,0FFFFFF9F
       cmp       ecx,5
       setbe     cl
       movzx     ecx,cl
       test      ecx,ecx
       je        short M01_L33
M01_L31:
       mov       rcx,[rbx+20]
       cmp       dword ptr [rcx+8],36
       jbe       near ptr M01_L40
       movzx     ecx,word ptr [rcx+78]
       lea       edx,[rcx-30]
       cmp       edx,9
       jbe       short M01_L32
       add       ecx,0FFFFFF9F
       cmp       ecx,5
       setbe     cl
       movzx     ecx,cl
       test      ecx,ecx
       je        short M01_L33
M01_L32:
       mov       rcx,[rbx+20]
       cmp       dword ptr [rcx+8],35
       jbe       near ptr M01_L40
       movzx     ecx,word ptr [rcx+76]
       mov       rdx,[rbx+20]
       cmp       dword ptr [rdx+8],36
       jbe       near ptr M01_L40
       movzx     edx,word ptr [rdx+78]
       call      qword ptr [7FFE3A88F768]
       or        eax,80
       mov       [rbx+0A5],al
       jmp       near ptr M01_L13
M01_L33:
       mov       byte ptr [rbx+0A5],80
       jmp       near ptr M01_L13
M01_L34:
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       mov       rsi,rax
       jmp       near ptr M01_L14
M01_L35:
       mov       rcx,rbx
       call      qword ptr [7FFE3A88F5A0]
       jmp       near ptr M01_L15
M01_L36:
       mov       rcx,rbx
       call      qword ptr [7FFE3A88F5D0]; System.Diagnostics.Activity.TrySetTraceFlagsFromParent()
       jmp       near ptr M01_L16
M01_L37:
       mov       rcx,rbx
       call      qword ptr [7FFE3A88F408]
       lea       rcx,[rbx+10]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M01_L18
M01_L38:
       mov       rcx,[rsi+10]
       cmp       dword ptr [rcx+8],0
       jle       near ptr M01_L19
       mov       rcx,2267FC022D8
       mov       rdx,[rcx]
       test      rdx,rdx
       jne       short M01_L39
       mov       rcx,offset MT_System.Action<System.Diagnostics.ActivityListener, System.Object>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,2267FC02298
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,7FFE3A88B810
       call      qword ptr [7FFE3A236BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,2267FC022D8
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rdi
M01_L39:
       mov       rcx,rsi
       mov       r8,rbx
       call      qword ptr [7FFE3A88F138]; System.Diagnostics.SynchronizedList`1[[System.__Canon, System.Private.CoreLib]].EnumWithAction(System.Action`2<System.__Canon,System.Object>, System.Object)
       jmp       near ptr M01_L19
M01_L40:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1793
```
```assembly
; System.SZGenericArrayEnumeratorBase..ctor(Int32)
       mov       dword ptr [rcx+8],0FFFFFFFF
       mov       [rcx+0C],edx
       ret
; Total bytes of code 11
```
```assembly
; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       cmp       r8,8
       jb        short M03_L02
       cmp       rcx,rdx
       je        near ptr M03_L12
       cmp       r8,20
       jae       near ptr M03_L07
       cmp       r8,10
       jb        near ptr M03_L13
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFF0
       je        near ptr M03_L11
M03_L00:
       vmovups   xmm0,[rcx+rax]
       vpcmpeqb  xmm0,xmm0,[rdx+rax]
       vpmovmskb r10d,xmm0
       cmp       r10d,0FFFF
       je        near ptr M03_L10
M03_L01:
       xor       eax,eax
       vzeroupper
       ret
M03_L02:
       cmp       r8,4
       jae       short M03_L05
       xor       eax,eax
       mov       r10,r8
       and       r10,2
       je        short M03_L03
       movzx     eax,word ptr [rcx]
       movzx     r9d,word ptr [rdx]
       sub       eax,r9d
M03_L03:
       test      r8b,1
       je        short M03_L04
       movzx     r8d,byte ptr [rcx+r10]
       movzx     ecx,byte ptr [rdx+r10]
       sub       r8d,ecx
       or        eax,r8d
M03_L04:
       test      eax,eax
       sete      al
       movzx     eax,al
       jmp       short M03_L06
M03_L05:
       lea       rax,[r8-4]
       mov       r8d,[rcx]
       sub       r8d,[rdx]
       mov       ecx,[rcx+rax]
       sub       ecx,[rdx+rax]
       or        ecx,r8d
       sete      al
       movzx     eax,al
M03_L06:
       vzeroupper
       ret
M03_L07:
       xor       eax,eax
       add       r8,0FFFFFFFFFFFFFFE0
       je        short M03_L09
M03_L08:
       vmovups   ymm0,[rcx+rax]
       vpcmpeqb  ymm0,ymm0,[rdx+rax]
       vpmovmskb r10d,ymm0
       cmp       r10d,0FFFFFFFF
       jne       short M03_L01
       add       rax,20
       cmp       r8,rax
       ja        short M03_L08
M03_L09:
       vmovups   ymm0,[rcx+r8]
       vpcmpeqb  ymm0,ymm0,[rdx+r8]
       vpmovmskb eax,ymm0
       cmp       eax,0FFFFFFFF
       jne       near ptr M03_L01
       jmp       short M03_L12
M03_L10:
       add       rax,10
       cmp       r8,rax
       ja        near ptr M03_L00
M03_L11:
       vmovups   xmm0,[rcx+r8]
       vpcmpeqb  xmm0,xmm0,[rdx+r8]
       vpmovmskb ecx,xmm0
       cmp       ecx,0FFFF
       jne       near ptr M03_L01
M03_L12:
       mov       eax,1
       vzeroupper
       ret
M03_L13:
       add       r8,0FFFFFFFFFFFFFFF8
       mov       rax,[rcx]
       sub       rax,[rdx]
       mov       rcx,[rcx+r8]
       sub       rcx,[rdx+r8]
       or        rax,rcx
       sete      al
       movzx     eax,al
       jmp       near ptr M03_L06
; Total bytes of code 314
```
```assembly
; System.Threading.Monitor.Enter_Slowpath(System.Object)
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
       mov       [rbp+10],rcx
       lea       rcx,[rbp+10]
       mov       [rbp-98],rcx
       lea       rcx,[rbp-90]
       call      qword ptr [7FFE8D869030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rbp-98]
       call      qword ptr [rax]
       lea       rcx,[rbp-90]
       call      qword ptr [7FFE8D869038]; CORINFO_HELP_JIT_PINVOKE_END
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
; Total bytes of code 105
```
```assembly
; System.Diagnostics.Activity.Stop()
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       mov       rbx,rcx
       cmp       qword ptr [rbx+10],0
       jne       short M05_L00
       cmp       qword ptr [rbx+38],0
       je        near ptr M05_L06
M05_L00:
       movzx     ecx,byte ptr [rbx+0A4]
       test      cl,80
       jne       near ptr M05_L05
       or        ecx,80
       mov       [rbx+0A4],cl
       mov       [rsp+50],rbx
       mov       rcx,[rbx+0B0]
       test      rcx,rcx
       jne       near ptr M05_L03
       lea       rcx,[rsp+28]
       mov       rax,7FFEC0795640
       call      rax
       mov       rbx,[rsp+28]
       mov       rax,2267FC01B20
       mov       rsi,[rax]
       sub       rbx,[rsi+8]
       cmp       dword ptr [7FFE9A183B10],0
       jne       near ptr M05_L07
M05_L01:
       mov       eax,0B2D05E00
       cmp       rbx,rax
       jae       near ptr M05_L08
       add       rbx,[rsi+10]
M05_L02:
       mov       rcx,rbx
       shr       rcx,3E
       mov       eax,ecx
       shr       eax,1
       andn      ecx,eax,ecx
       cmp       ecx,1
       jne       near ptr M05_L09
       mov       rsi,[rsp+50]
       mov       rcx,[rsi+0B8]
       mov       rax,3FFFFFFFFFFFFFFF
       and       rax,rbx
       mov       rdx,3FFFFFFFFFFFFFFF
       and       rcx,rdx
       sub       rax,rcx
       mov       rcx,rax
       mov       [rsi+0B0],rcx
       test      rax,rax
       jle       near ptr M05_L10
       mov       [rsp+50],rsi
M05_L03:
       mov       rbx,[rsp+50]
       mov       rcx,[rbx+88]
       mov       rsi,[rcx+8]
       test      rsi,rsi
       jne       near ptr M05_L11
M05_L04:
       mov       rcx,[rbx+78]
       call      qword ptr [7FFE3A88F420]; System.Diagnostics.Activity.SetCurrent(System.Diagnostics.Activity)
M05_L05:
       nop
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M05_L06:
       mov       rcx,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,26714CD1DC0
       call      qword ptr [7FFE3A92CBB8]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFE3A45D818]; System.InvalidOperationException..ctor(System.String)
       mov       rcx,rbx
       call      qword ptr [7FFE3A88EDD8]
       jmp       short M05_L05
M05_L07:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M05_L01
M05_L08:
       call      qword ptr [7FFE3A766F40]; System.DateTime.UpdateLeapSecondCacheAndReturnUtcNow()
       mov       rbx,rax
       jmp       near ptr M05_L02
M05_L09:
       mov       rcx,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,26714CD1D90
       call      qword ptr [7FFE3A92CBB8]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFE3A45D818]; System.InvalidOperationException..ctor(System.String)
       mov       rcx,rbx
       call      qword ptr [7FFE3A88EDD8]
       jmp       near ptr M05_L03
M05_L10:
       mov       qword ptr [rsi+0B0],1
       mov       [rsp+50],rsi
       jmp       near ptr M05_L03
M05_L11:
       mov       rcx,[rsi+10]
       cmp       dword ptr [rcx+8],0
       jle       near ptr M05_L04
       mov       rcx,2267FC022E0
       mov       rdx,[rcx]
       test      rdx,rdx
       jne       short M05_L12
       mov       rcx,offset MT_System.Action<System.Diagnostics.ActivityListener, System.Object>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,2267FC02298
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,7FFE3A88BBD0
       call      qword ptr [7FFE3A236BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,2267FC022E0
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rdi
M05_L12:
       mov       rcx,rsi
       mov       r8,rbx
       call      qword ptr [7FFE3A88F138]; System.Diagnostics.SynchronizedList`1[[System.__Canon, System.Private.CoreLib]].EnumWithAction(System.Action`2<System.__Canon,System.Object>, System.Object)
       jmp       near ptr M05_L04
; Total bytes of code 563
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.OpenTelemetryExtensionsBenchmark.SetStatusIfError()
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       lea       rbp,[rsp+50]
       xor       eax,eax
       mov       [rbp-28],rax
       mov       rbx,rcx
       mov       rcx,offset MT_System.Diagnostics.Activity
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,237A5C00238
       mov       rdx,[rcx]
       lea       rcx,[rsi+88]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [rsi+0A8],1
       mov       rcx,27824C31588
       mov       [rsi+80],rcx
       mov       [rbp-30],rsi
       mov       rcx,rsi
       call      qword ptr [7FFE3A857060]; System.Diagnostics.Activity.Start()
       mov       rdi,[rbx+1A8]
       test      rdi,rdi
       je        short M00_L01
       mov       rcx,offset MT_System.InvalidOperationException
       cmp       [rdi],rcx
       jne       near ptr M00_L05
       mov       rdx,[rdi+10]
       test      rdx,rdx
       je        short M00_L02
M00_L00:
       mov       dword ptr [rsi+9C],2
       lea       rcx,[rsi+70]
       call      CORINFO_HELP_ASSIGN_REF
M00_L01:
       mov       [rbp-28],rsi
       mov       rbx,[rbx+90]
       mov       rdx,[rbp-28]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rbx+8],rcx
       jmp       short M00_L06
M00_L02:
       mov       rcx,27824C31CE8
       call      qword ptr [7FFE3A8F4438]
       mov       r14,rax
       mov       rcx,rdi
       call      qword ptr [7FFE3A22C9A8]; System.Object.GetType()
       cmp       qword ptr [rax+10],0
       je        short M00_L03
       mov       rcx,[rax+10]
       mov       rcx,[rcx]
       test      rcx,rcx
       je        short M00_L03
       jmp       short M00_L04
M00_L03:
       mov       rcx,rax
       call      qword ptr [7FFE3A227C30]; System.RuntimeType.InitializeCache()
       mov       rcx,rax
M00_L04:
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A8F4450]
       mov       rdx,rax
       mov       rcx,r14
       call      qword ptr [7FFE3A8F4468]
       mov       rdx,rax
       jmp       near ptr M00_L00
M00_L05:
       mov       rcx,rdi
       mov       rax,[rdi]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       mov       rdx,rax
       jmp       near ptr M00_L00
M00_L06:
       test      byte ptr [rsi+0A4],80
       jne       short M00_L07
       mov       rcx,rsi
       call      qword ptr [7FFE3A857C60]; System.Diagnostics.Activity.Stop()
M00_L07:
       mov       rbx,[rsi]
       test      dword ptr [rbx],100000
       jne       short M00_L09
M00_L08:
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M00_L09:
       mov       rcx,rsi
       call      00007FFE99E81A40
       jmp       short M00_L08
       sub       rsp,28
       mov       rcx,[rbp-30]
       test      byte ptr [rcx+0A4],80
       jne       short M00_L10
       call      qword ptr [7FFE3A857C60]; System.Diagnostics.Activity.Stop()
       mov       rcx,[rbp-30]
M00_L10:
       mov       rbx,[rcx]
       test      dword ptr [rbx],100000
       je        short M00_L11
       call      00007FFE99E81A40
M00_L11:
       nop
       add       rsp,28
       ret
; Total bytes of code 404
```
```assembly
; System.Diagnostics.Activity.Start()
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0A0
       xor       eax,eax
       mov       [rsp+38],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+40],ymm4
       vmovdqu   ymmword ptr [rsp+60],ymm4
       vmovdqa   xmmword ptr [rsp+80],xmm4
       mov       [rsp+90],rax
       mov       rax,0B7E3DF044D66
       mov       [rsp+98],rax
       mov       rbx,rcx
       mov       [rsp+30],rbx
       cmp       qword ptr [rbx+10],0
       jne       near ptr M01_L21
       cmp       qword ptr [rbx+38],0
       jne       near ptr M01_L21
       mov       rcx,237A5C00240
       mov       rsi,[rcx]
       mov       rcx,gs:[58]
       mov       rcx,[rcx+30]
       cmp       dword ptr [rcx+238],4
       jle       near ptr M01_L22
       mov       rcx,[rcx+240]
       mov       rax,[rcx+20]
       test      rax,rax
       je        near ptr M01_L22
M01_L00:
       mov       rax,[rax+10]
       test      rax,rax
       jne       short M01_L01
       call      qword ptr [7FFE3A44FDB0]; System.Threading.Thread.InitializeCurrentThread()
M01_L01:
       mov       rcx,[rax+8]
       test      rcx,rcx
       je        short M01_L02
       mov       rcx,[rcx+8]
       lea       r8,[rsp+90]
       mov       rdx,rsi
       mov       r11,7FFE3A170900
       call      qword ptr [r11]
       mov       rdx,[rsp+90]
       jmp       short M01_L03
M01_L02:
       xor       edx,edx
M01_L03:
       xor       ecx,ecx
       mov       [rsp+90],rcx
       mov       rsi,rdx
       test      rsi,rsi
       je        short M01_L04
       mov       rcx,offset MT_System.Diagnostics.Activity
       cmp       [rsi],rcx
       je        short M01_L04
       call      qword ptr [7FFE3A22FD08]; System.Runtime.CompilerServices.CastHelpers.ChkCastClassSpecial(Void*, System.Object)
       mov       rsi,rax
M01_L04:
       mov       rdx,rsi
       lea       rcx,[rbx+78]
       call      CORINFO_HELP_ASSIGN_REF
       cmp       qword ptr [rbx+20],0
       jne       short M01_L05
       cmp       qword ptr [rbx+28],0
       jne       short M01_L05
       test      rsi,rsi
       jne       near ptr M01_L23
M01_L05:
       mov       rcx,[rbx+0B8]
       shl       rcx,2
       jne       short M01_L08
       lea       rcx,[rsp+88]
       mov       rax,7FFEC0795640
       call      rax
       mov       rbx,[rsp+88]
       mov       rax,2378FC01B20
       mov       rsi,[rax]
       sub       rbx,[rsi+8]
       cmp       dword ptr [7FFE9A183B10],0
       jne       near ptr M01_L24
M01_L06:
       mov       eax,0B2D05E00
       cmp       rbx,rax
       jae       near ptr M01_L25
       add       rbx,[rsi+10]
M01_L07:
       mov       rsi,[rsp+30]
       mov       [rsi+0B8],rbx
M01_L08:
       mov       rbx,[rsp+30]
       test      byte ptr [rbx+0A4],3
       jne       short M01_L11
       cmp       byte ptr [7FFE3A16B17C],0
       jne       short M01_L09
       cmp       qword ptr [rbx+90],0
       jne       near ptr M01_L28
       cmp       qword ptr [rbx+28],0
       jne       near ptr M01_L27
       cmp       qword ptr [rbx+20],0
       jne       near ptr M01_L26
M01_L09:
       call      qword ptr [7FFE3A8576C0]; System.Diagnostics.Activity.get_DefaultIdFormat()
M01_L10:
       movzx     ecx,byte ptr [rbx+0A4]
       and       ecx,0FC
       movzx     eax,al
       and       eax,3
       or        ecx,eax
       mov       [rbx+0A4],cl
M01_L11:
       movzx     ecx,byte ptr [rbx+0A4]
       and       ecx,3
       cmp       ecx,2
       jne       near ptr M01_L37
       cmp       qword ptr [rbx+30],0
       jne       near ptr M01_L15
       mov       rcx,rbx
       call      qword ptr [7FFE3A857810]; System.Diagnostics.Activity.TrySetTraceIdFromParent()
       test      eax,eax
       jne       near ptr M01_L35
       mov       rax,237A5C00258
       mov       rsi,[rax]
       test      rsi,rsi
       jne       near ptr M01_L34
       lea       rsi,[rsp+20]
       call      qword ptr [7FFE3A8579A8]; System.Diagnostics.RandomNumberGenerator.get_Current()
       mov       rcx,[rax+10]
       lea       rdx,[rcx+rcx*4]
       rol       rdx,7
       lea       rdx,[rdx+rdx*8]
       mov       r8,rcx
       shl       r8,11
       mov       r10,[rax+18]
       mov       r9,[rax+8]
       xor       r10,r9
       mov       [rax+18],r10
       mov       r11,rcx
       xor       r11,[rax+20]
       mov       [rax+20],r11
       xor       rcx,r10
       mov       [rax+10],rcx
       xor       r9,r11
       mov       [rax+8],r9
       xor       r8,r10
       mov       [rax+18],r8
       rol       r11,2D
       mov       [rax+20],r11
       mov       [rsi],rdx
       mov       rcx,rax
       call      qword ptr [7FFE3A8579C0]; System.Diagnostics.RandomNumberGenerator.Next()
       mov       [rsi+8],rax
       mov       rcx,2378FC01F20
       mov       rdi,[rcx]
       mov       [rsp+68],rsi
       mov       dword ptr [rsp+70],10
       mov       dword ptr [rsp+78],2020
       test      rdi,rdi
       jne       short M01_L12
       mov       rcx,offset MT_System.Buffers.SpanAction<System.Char, System.HexConverter+SpanCasingPair>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rcx,2378FC01F18
       mov       rdx,[rcx]
       lea       rcx,[rdi+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,offset System.HexConverter+<>c.<ToString>b__7_0(System.Span`1<Char>, SpanCasingPair)
       mov       [rdi+18],rcx
       mov       rcx,2378FC01F20
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
M01_L12:
       mov       rcx,offset MT_System.String
       mov       edx,20
       call      00007FFE99EC4D30
       mov       rsi,rax
       cmp       [rsi],sil
       lea       rdx,[rsi+0C]
       mov       [rsp+38],rdx
       mov       dword ptr [rsp+40],20
       lea       rdx,[rsp+38]
       lea       r8,[rsp+68]
       mov       rcx,[rdi+8]
       call      qword ptr [rdi+18]
       test      byte ptr [rbx+0A5],80
       jne       short M01_L13
       cmp       qword ptr [rbx+90],0
       jne       near ptr M01_L29
       cmp       qword ptr [rbx+20],0
       jne       near ptr M01_L30
M01_L13:
       movzx     ecx,byte ptr [rbx+0A5]
       and       ecx,0FFFFFF7F
       or        ecx,82
       mov       [rbx+0A5],cl
M01_L14:
       mov       rdx,rsi
       mov       rcx,27824C31C58
       test      rdx,rdx
       cmove     rdx,rcx
       lea       rcx,[rbx+30]
       call      CORINFO_HELP_ASSIGN_REF
M01_L15:
       test      byte ptr [rbx+0A5],80
       je        near ptr M01_L36
M01_L16:
       lea       rsi,[rsp+60]
       call      qword ptr [7FFE3A8579A8]; System.Diagnostics.RandomNumberGenerator.get_Current()
       mov       rcx,rax
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A8579C0]; System.Diagnostics.RandomNumberGenerator.Next()
       mov       [rsi],rax
       lea       rcx,[rsp+60]
       mov       rax,2378FC01F20
       mov       rsi,[rax]
       mov       [rsp+48],rcx
       mov       dword ptr [rsp+50],8
       mov       dword ptr [rsp+58],2020
       test      rsi,rsi
       jne       short M01_L17
       mov       rcx,offset MT_System.Buffers.SpanAction<System.Char, System.HexConverter+SpanCasingPair>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,2378FC01F18
       mov       rdx,[rcx]
       lea       rcx,[rsi+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,offset System.HexConverter+<>c.<ToString>b__7_0(System.Span`1<Char>, SpanCasingPair)
       mov       [rsi+18],rcx
       mov       rcx,2378FC01F20
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
M01_L17:
       mov       rcx,offset MT_System.String
       mov       edx,10
       call      00007FFE99EC4D30
       mov       rdi,rax
       cmp       [rdi],dil
       lea       rdx,[rdi+0C]
       mov       [rsp+38],rdx
       mov       dword ptr [rsp+40],10
       lea       rdx,[rsp+38]
       lea       r8,[rsp+48]
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       lea       rcx,[rbx+38]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
M01_L18:
       mov       rcx,rbx
       call      qword ptr [7FFE3A857720]; System.Diagnostics.Activity.SetCurrent(System.Diagnostics.Activity)
       mov       rcx,[rbx+88]
       mov       rsi,[rcx+8]
       test      rsi,rsi
       jne       near ptr M01_L38
M01_L19:
       mov       rax,rbx
       mov       r8,0B7E3DF044D66
       cmp       [rsp+98],r8
       je        short M01_L20
       call      CORINFO_HELP_FAIL_FAST
M01_L20:
       nop
       add       rsp,0A0
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M01_L21:
       mov       rcx,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,27824C31D80
       call      qword ptr [7FFE3A8F48A0]
       mov       rdx,rax
       mov       rcx,rsi
       call      qword ptr [7FFE3A44D818]; System.InvalidOperationException..ctor(System.String)
       mov       rcx,rsi
       call      qword ptr [7FFE3A8570D8]
       jmp       short M01_L19
M01_L22:
       mov       ecx,4
       call      System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       near ptr M01_L00
M01_L23:
       lea       rcx,[rbx+90]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M01_L05
M01_L24:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L06
M01_L25:
       call      qword ptr [7FFE3A756F40]; System.DateTime.UpdateLeapSecondCacheAndReturnUtcNow()
       mov       rbx,rax
       jmp       near ptr M01_L07
M01_L26:
       mov       rcx,[rbx+20]
       call      qword ptr [7FFE3A8576A8]
       test      eax,eax
       jne       short M01_L27
       mov       eax,1
       jmp       near ptr M01_L10
M01_L27:
       mov       eax,2
       jmp       near ptr M01_L10
M01_L28:
       mov       rax,[rbx+90]
       movzx     eax,byte ptr [rax+0A4]
       and       eax,3
       jmp       near ptr M01_L10
M01_L29:
       mov       rcx,[rbx+90]
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A857858]; System.Diagnostics.Activity.get_ActivityTraceFlags()
       movzx     ecx,al
       or        ecx,80
       mov       [rbx+0A5],cl
       jmp       near ptr M01_L13
M01_L30:
       mov       rcx,[rbx+20]
       call      qword ptr [7FFE3A8576A8]
       test      eax,eax
       je        near ptr M01_L13
       mov       rcx,[rbx+20]
       cmp       dword ptr [rcx+8],35
       jbe       near ptr M01_L40
       movzx     ecx,word ptr [rcx+76]
       lea       edx,[rcx-30]
       cmp       edx,9
       jbe       short M01_L31
       add       ecx,0FFFFFF9F
       cmp       ecx,5
       setbe     cl
       movzx     ecx,cl
       test      ecx,ecx
       je        short M01_L33
M01_L31:
       mov       rcx,[rbx+20]
       cmp       dword ptr [rcx+8],36
       jbe       near ptr M01_L40
       movzx     ecx,word ptr [rcx+78]
       lea       edx,[rcx-30]
       cmp       edx,9
       jbe       short M01_L32
       add       ecx,0FFFFFF9F
       cmp       ecx,5
       setbe     cl
       movzx     ecx,cl
       test      ecx,ecx
       je        short M01_L33
M01_L32:
       mov       rcx,[rbx+20]
       cmp       dword ptr [rcx+8],35
       jbe       near ptr M01_L40
       movzx     ecx,word ptr [rcx+76]
       mov       rdx,[rbx+20]
       cmp       dword ptr [rdx+8],36
       jbe       near ptr M01_L40
       movzx     edx,word ptr [rdx+78]
       call      qword ptr [7FFE3A857A68]
       or        eax,80
       mov       [rbx+0A5],al
       jmp       near ptr M01_L13
M01_L33:
       mov       byte ptr [rbx+0A5],80
       jmp       near ptr M01_L13
M01_L34:
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       mov       rsi,rax
       jmp       near ptr M01_L14
M01_L35:
       mov       rcx,rbx
       call      qword ptr [7FFE3A8578A0]
       jmp       near ptr M01_L15
M01_L36:
       mov       rcx,rbx
       call      qword ptr [7FFE3A8578D0]; System.Diagnostics.Activity.TrySetTraceFlagsFromParent()
       jmp       near ptr M01_L16
M01_L37:
       mov       rcx,rbx
       call      qword ptr [7FFE3A857708]
       lea       rcx,[rbx+10]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M01_L18
M01_L38:
       mov       rcx,[rsi+10]
       cmp       dword ptr [rcx+8],0
       jle       near ptr M01_L19
       mov       rcx,237A5C002B8
       mov       rdx,[rcx]
       test      rdx,rdx
       jne       short M01_L39
       mov       rcx,offset MT_System.Action<System.Diagnostics.ActivityListener, System.Object>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,237A5C00278
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,7FFE3A853B10
       call      qword ptr [7FFE3A226BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,237A5C002B8
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rdi
M01_L39:
       mov       rcx,rsi
       mov       r8,rbx
       call      qword ptr [7FFE3A857438]; System.Diagnostics.SynchronizedList`1[[System.__Canon, System.Private.CoreLib]].EnumWithAction(System.Action`2<System.__Canon,System.Object>, System.Object)
       jmp       near ptr M01_L19
M01_L40:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1793
```
```assembly
; System.Object.GetType()
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rcx,[rbx]
       mov       rax,[rcx+20]
       add       rax,10
       mov       rax,[rax]
       test      rax,rax
       je        short M02_L01
M02_L00:
       add       rsp,20
       pop       rbx
       ret
M02_L01:
       call      qword ptr [7FFE3A225C80]; System.RuntimeTypeHandle.GetRuntimeTypeFromHandleSlow(IntPtr)
       jmp       short M02_L00
; Total bytes of code 41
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
       sub       rsp,98
       vzeroupper
       lea       rbp,[rsp+0D0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       xor       eax,eax
       mov       [rbp-40],rax
       mov       rbx,rcx
       lea       rcx,[rbp-88]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rcx,rsp
       mov       [rbp-70],rcx
       mov       rcx,rbp
       mov       [rbp-60],rcx
       cmp       qword ptr [rbx+10],0
       je        near ptr M03_L08
M03_L00:
       mov       rcx,[rbx+10]
       mov       rdx,[rcx]
       mov       rdi,rdx
       test      rdi,rdi
       je        short M03_L01
       mov       rcx,offset MT_System.RuntimeType+RuntimeTypeCache
       cmp       [rdi],rcx
       jne       near ptr M03_L09
M03_L01:
       test      rdi,rdi
       jne       near ptr M03_L07
       mov       rcx,offset MT_System.RuntimeType+RuntimeTypeCache
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       [rbp-0A0],rdi
       xor       ecx,ecx
       mov       [rdi+98],ecx
       lea       rcx,[rdi+8]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,rbx
       call      00007FFE99E6C870
       mov       r14,rax
       test      r14,r14
       je        near ptr M03_L10
M03_L02:
       mov       rax,[r14+8]
       test      rax,rax
       jne       near ptr M03_L05
       mov       [rbp+10],rbx
       mov       [rbp-0A8],r14
       mov       [rbp-50],r14
       xor       ecx,ecx
       mov       [rbp-48],rcx
       mov       rcx,[rbp-50]
       mov       rcx,[rcx+18]
       lea       rdx,[rbp-50]
       mov       [rbp-98],rdx
       mov       [rbp-90],rcx
       lea       rcx,[rbp-98]
       lea       rdx,[rbp-48]
       mov       rax,7FFE3A361B50
       mov       [rbp-78],rax
       lea       rax,[M03_L03]
       mov       [rbp-68],rax
       lea       rax,[rbp-88]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFE99D4D790
       call      rax
M03_L03:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFE9A183B10],0
       je        short M03_L04
       call      qword ptr [7FFE9A172648]; CORINFO_HELP_STOP_FOR_GC
M03_L04:
       mov       rcx,[rbp-80]
       mov       [rsi+8],rcx
       mov       rbx,[rbp-48]
       xor       ecx,ecx
       mov       [rbp-48],rcx
       mov       r14,[rbp-0A8]
       lea       rcx,[r14+8]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,rbx
       mov       rbx,[rbp+10]
M03_L05:
       cmp       rax,rbx
       sete      cl
       mov       rdi,[rbp-0A0]
       mov       [rdi+9C],cl
       mov       rcx,[rbx+10]
       mov       rdx,rdi
       xor       r8d,r8d
       call      00007FFE99E8C2E0
       mov       rdx,rax
       test      rdx,rdx
       je        short M03_L06
       mov       rcx,offset MT_System.RuntimeType+RuntimeTypeCache
       cmp       [rdx],rcx
       jne       short M03_L11
M03_L06:
       test      rdx,rdx
       cmovne    rdi,rdx
M03_L07:
       mov       rax,rdi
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
M03_L08:
       mov       [rbp-40],rbx
       lea       rcx,[rbp-40]
       mov       edx,1
       call      qword ptr [7FFE3A8FC2D0]; System.RuntimeTypeHandle.GetGCHandle(System.Runtime.InteropServices.GCHandleType)
       mov       rdx,rax
       lea       rcx,[rbx+10]
       xor       eax,eax
       lock cmpxchg [rcx],rdx
       test      rax,rax
       je        near ptr M03_L00
       lea       rcx,[rbp-40]
       call      qword ptr [7FFE3A8F57B8]
       jmp       near ptr M03_L00
M03_L09:
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastClass(Void*, System.Object)
       int       3
M03_L10:
       mov       [rbp+10],rbx
       mov       rcx,rbx
       call      qword ptr [7FFE3A227C78]; System.RuntimeTypeHandle.<GetModule>g__GetModuleWorker|48_0(System.RuntimeType)
       mov       r14,rax
       mov       rbx,[rbp+10]
       jmp       near ptr M03_L02
M03_L11:
       mov       rdx,rax
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastClass(Void*, System.Object)
       int       3
; Total bytes of code 566
```
```assembly
; System.Diagnostics.Activity.Stop()
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       mov       rbx,rcx
       cmp       qword ptr [rbx+10],0
       jne       short M04_L00
       cmp       qword ptr [rbx+38],0
       je        near ptr M04_L07
M04_L00:
       movzx     ecx,byte ptr [rbx+0A4]
       test      cl,80
       jne       near ptr M04_L05
       or        ecx,80
       mov       [rbx+0A4],cl
       mov       [rsp+50],rbx
       mov       rcx,[rbx+0B0]
       test      rcx,rcx
       jne       near ptr M04_L03
       lea       rcx,[rsp+28]
       mov       rax,7FFEC0795640
       call      rax
       mov       rbx,[rsp+28]
       mov       rax,2378FC01B20
       mov       rsi,[rax]
       sub       rbx,[rsi+8]
       cmp       dword ptr [7FFE9A183B10],0
       jne       near ptr M04_L08
M04_L01:
       mov       eax,0B2D05E00
       cmp       rbx,rax
       jae       near ptr M04_L09
       add       rbx,[rsi+10]
M04_L02:
       mov       rcx,rbx
       shr       rcx,3E
       mov       eax,ecx
       shr       eax,1
       andn      ecx,eax,ecx
       cmp       ecx,1
       jne       near ptr M04_L10
       mov       rsi,[rsp+50]
       mov       rcx,[rsi+0B8]
       mov       rax,3FFFFFFFFFFFFFFF
       and       rax,rbx
       mov       rdx,3FFFFFFFFFFFFFFF
       and       rcx,rdx
       sub       rax,rcx
       mov       rcx,rax
       mov       [rsi+0B0],rcx
       test      rax,rax
       jle       short M04_L06
       mov       [rsp+50],rsi
M04_L03:
       mov       rbx,[rsp+50]
       mov       rcx,[rbx+88]
       mov       rsi,[rcx+8]
       test      rsi,rsi
       jne       near ptr M04_L11
M04_L04:
       mov       rcx,[rbx+78]
       call      qword ptr [7FFE3A857720]; System.Diagnostics.Activity.SetCurrent(System.Diagnostics.Activity)
M04_L05:
       nop
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M04_L06:
       mov       qword ptr [rsi+0B0],1
       mov       [rsp+50],rsi
       jmp       short M04_L03
M04_L07:
       mov       rcx,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,27824C31E00
       call      qword ptr [7FFE3A8F48A0]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFE3A44D818]; System.InvalidOperationException..ctor(System.String)
       mov       rcx,rbx
       call      qword ptr [7FFE3A8570D8]
       jmp       short M04_L05
M04_L08:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M04_L01
M04_L09:
       call      qword ptr [7FFE3A756F40]; System.DateTime.UpdateLeapSecondCacheAndReturnUtcNow()
       mov       rbx,rax
       jmp       near ptr M04_L02
M04_L10:
       mov       rcx,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,27824C31DD0
       call      qword ptr [7FFE3A8F48A0]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFE3A44D818]; System.InvalidOperationException..ctor(System.String)
       mov       rcx,rbx
       call      qword ptr [7FFE3A8570D8]
       jmp       near ptr M04_L03
M04_L11:
       mov       rcx,[rsi+10]
       cmp       dword ptr [rcx+8],0
       jle       near ptr M04_L04
       mov       rcx,237A5C002C0
       mov       rdx,[rcx]
       test      rdx,rdx
       jne       short M04_L12
       mov       rcx,offset MT_System.Action<System.Diagnostics.ActivityListener, System.Object>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,237A5C00278
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,7FFE3A853D80
       call      qword ptr [7FFE3A226BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,237A5C002C0
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,rdi
M04_L12:
       mov       rcx,rsi
       mov       r8,rbx
       call      qword ptr [7FFE3A857438]; System.Diagnostics.SynchronizedList`1[[System.__Canon, System.Private.CoreLib]].EnumWithAction(System.Action`2<System.__Canon,System.Object>, System.Object)
       jmp       near ptr M04_L04
; Total bytes of code 556
```

