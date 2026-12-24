## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.NumericExtensionsBenchmark.ClampAboveMaximum()
       mov       rax,[rcx+90]
       mov       dword ptr [rax+38],64
       ret
; Total bytes of code 15
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.NumericExtensionsBenchmark.ClampBelowMinimum()
       mov       rax,[rcx+90]
       xor       ecx,ecx
       mov       [rax+38],ecx
       ret
; Total bytes of code 13
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.NumericExtensionsBenchmark.ClampWithinRange()
       mov       rax,[rcx+90]
       mov       dword ptr [rax+38],2A
       ret
; Total bytes of code 15
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.NumericExtensionsBenchmark.FormatTimeDoubleHours()
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       vmovsd    xmm0,qword ptr [rbx+1A8]
       call      qword ptr [7FFE3A846F10]; DotNetTips.Spargine.Extensions.NumericExtensions.FormatTime(Double)
       mov       [rsp+28],rax
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+28]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,30
       pop       rbx
       ret
; Total bytes of code 67
```
```assembly
; DotNetTips.Spargine.Extensions.NumericExtensions.FormatTime(Double)
; 		if (milliseconds < 1000)
; 		^^^^^^^^^^^^^^^^^^^^^^^^
; 			var ms = (int)Math.Round(milliseconds);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			return $"{ms} millisecond{(ms == 1 ? string.Empty : "s")}";
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		var timeSpan = TimeSpan.FromMilliseconds(milliseconds);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		var stringBuilderPool = _stringBuilderPool.Value;
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		var sb = stringBuilderPool.Get();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			if (timeSpan.Hours > 0)
; 			^^^^^^^^^^^^^^^^^^^^^^^
; 				_ = sb.Append(timeSpan.Hours).Append(timeSpan.Hours == 1 ? " hour" : " hours");
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			if (timeSpan.Minutes > 0)
; 			^^^^^^^^^^^^^^^^^^^^^^^^^
; 				if (sb.Length > 0)
; 				^^^^^^^^^^^^^^^^^^
; 					_ = sb.Append(ControlChars.Space);
; 					^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				_ = sb.Append(timeSpan.Minutes).Append(timeSpan.Minutes == 1 ? " minute" : " minutes");
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			if (timeSpan.Seconds > 0 || sb.Length == 0)
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				if (sb.Length > 0)
; 				^^^^^^^^^^^^^^^^^^
; 					_ = sb.Append(ControlChars.Space);
; 					^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				_ = sb.Append(timeSpan.Seconds).Append(timeSpan.Seconds == 1 ? " second" : " seconds");
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			return sb.ToString();
; 			^^^^^^^^^^^^^^^^^^^^^
; 	}
; 	^
; 			stringBuilderPool.Return(sb.Clear());
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		}
; 		^
       push      rbp
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0C8
       lea       rbp,[rsp+0F0]
       xor       eax,eax
       mov       [rbp-0C8],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-0C0],ymm4
       vmovdqu   ymmword ptr [rbp-0A0],ymm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       vmovdqa   xmmword ptr [rbp-40],xmm4
       mov       [rbp-30],rax
       vmovsd    xmm1,qword ptr [7FFE3A2B4BE0]
       vucomisd  xmm1,xmm0
       ja        near ptr M01_L75
       vucomisd  xmm0,xmm0
       jp        near ptr M01_L79
       jne       near ptr M01_L79
       vmulsd    xmm0,xmm0,qword ptr [7FFE3A2B4BE8]
       call      qword ptr [7FFE3A5ACF00]; System.TimeSpan.IntervalFromDoubleTicks(Double)
       mov       rbx,rax
       mov       rcx,19280001DE0
       mov       rcx,[rcx]
       cmp       qword ptr [rcx+8],0
       jne       near ptr M01_L80
       mov       rsi,[rcx+18]
M01_L00:
       mov       [rbp-0B8],rsi
       mov       rcx,offset MT_Microsoft.Extensions.ObjectPool.DefaultObjectPool<System.Text.StringBuilder>
       cmp       [rsi],rcx
       jne       near ptr M01_L84
       mov       rcx,[rsi+20]
       mov       [rbp-58],rcx
       cmp       qword ptr [rbp-58],0
       je        near ptr M01_L82
       lea       rcx,[rsi+20]
       mov       r8,[rbp-58]
       test      rcx,rcx
       je        near ptr M01_L81
       xor       edx,edx
       call      00007FFE99E657D0
       cmp       rax,[rbp-58]
       jne       near ptr M01_L82
M01_L01:
       mov       rsi,[rbp-58]
M01_L02:
       xor       ecx,ecx
       mov       [rbp-58],rcx
M01_L03:
       mov       [rbp-0C0],rsi
       mov       rdx,3D157FAB34C210B5
       mov       rax,rdx
       imul      rbx
       mov       rdi,rdx
       shr       rdi,3F
       sar       rdx,21
       add       rdi,rdx
       mov       rdx,2AAAAAAAAAAAAAAB
       mov       rax,rdx
       imul      rdi
       mov       rcx,rdx
       shr       rcx,3F
       sar       rdx,2
       add       rcx,rdx
       lea       rcx,[rcx+rcx*2]
       shl       rcx,3
       sub       rdi,rcx
       test      edi,edi
       jle       near ptr M01_L21
       mov       ecx,edi
       mov       rax,[rsi+8]
       mov       rdx,rax
       mov       r8d,[rsi+18]
       mov       r10d,r8d
       mov       eax,[rax+8]
       sub       eax,r8d
       mov       r8d,r10d
       mov       r9d,eax
       add       r8,r9
       mov       r9d,[rdx+8]
       cmp       r8,r9
       ja        near ptr M01_L68
       mov       r8d,r10d
       lea       rdx,[rdx+r8*2+10]
       mov       r8d,ecx
       or        r8d,1
       lzcnt     r8d,r8d
       xor       r8d,1F
       mov       r10d,ecx
       mov       r9,7FFE8CBFC408
       add       r10,[r9+r8*8]
       sar       r10,20
       cmp       r10d,eax
       jle       short M01_L04
       xor       r10d,r10d
       mov       [rbp-60],r10d
       jmp       near ptr M01_L08
M01_L04:
       mov       [rbp-60],r10d
       mov       [rbp-68],rdx
       movsxd    rax,r10d
       lea       rax,[rdx+rax*2]
       mov       edx,ecx
       cmp       edx,0A
       jb        near ptr M01_L10
       cmp       ecx,64
       jb        short M01_L06
       mov       rsi,19201BD1234
M01_L05:
       add       rax,0FFFFFFFFFFFFFFFC
       mov       r8d,edx
       imul      r8,51EB851F
       shr       r8,25
       imul      r10d,r8d,64
       sub       edx,r10d
       mov       r10,rsi
       shl       edx,2
       mov       edx,[r10+rdx]
       mov       [rax],edx
       cmp       r8d,64
       mov       edx,r8d
       jae       short M01_L05
M01_L06:
       cmp       edx,0A
       jb        near ptr M01_L10
       add       rax,0FFFFFFFFFFFFFFFC
       mov       rsi,19201BD1234
       shl       edx,2
       mov       edx,[rsi+rdx]
       mov       [rax],edx
M01_L07:
       xor       eax,eax
       mov       [rbp-68],rax
       mov       r10d,1
M01_L08:
       xor       eax,eax
       mov       [rbp-68],rax
       test      r10d,r10d
       je        near ptr M01_L11
       mov       edx,[rbp-60]
       mov       rcx,[rbp-0C0]
       add       [rcx+18],edx
M01_L09:
       mov       rcx,[rbp-0C0]
       mov       rdx,19201BE14A8
       mov       r8,19201BE1480
       cmp       edi,1
       cmovne    rdx,r8
       lea       rax,[rdx+0C]
       mov       esi,[rdx+8]
       test      esi,esi
       je        near ptr M01_L21
       mov       rdi,[rcx+8]
       mov       r14d,[rcx+18]
       lea       edx,[r14+rsi]
       cmp       edx,[rdi+8]
       ja        near ptr M01_L18
       movsxd    r8,r14d
       lea       r10,[rdi+r8*2+10]
       cmp       esi,2
       jg        near ptr M01_L19
       movzx     edx,word ptr [rax]
       mov       [r10],dx
       cmp       esi,2
       jne       near ptr M01_L20
       movzx     eax,word ptr [rax+2]
       mov       [r10+2],ax
       jmp       near ptr M01_L20
M01_L10:
       add       edx,30
       mov       [rax-2],dx
       jmp       near ptr M01_L07
M01_L11:
       cmp       ecx,12C
       jb        short M01_L13
       call      qword ptr [7FFE3A217A50]; System.Number.UInt32ToDecStr_NoSmallNumberCheck(UInt32)
M01_L12:
       test      rax,rax
       je        near ptr M01_L09
       lea       rdx,[rax+0C]
       mov       esi,[rax+8]
       test      esi,esi
       je        near ptr M01_L09
       mov       rcx,[rbp-0C0]
       mov       r14,[rcx+8]
       mov       r15d,[rcx+18]
       lea       r8d,[r15+rsi]
       cmp       r8d,[r14+8]
       ja        short M01_L15
       movsxd    r8,r15d
       lea       rax,[r14+r8*2+10]
       cmp       esi,2
       jg        short M01_L16
       movzx     r8d,word ptr [rdx]
       mov       [rax],r8w
       cmp       esi,2
       jne       short M01_L17
       movzx     edx,word ptr [rdx+2]
       mov       [rax+2],dx
       jmp       short M01_L17
M01_L13:
       mov       rax,19280000168
       mov       rax,[rax]
       mov       edx,ecx
       mov       rax,[rax+rdx*8+10]
       test      rax,rax
       je        near ptr M01_L62
M01_L14:
       jmp       short M01_L12
M01_L15:
       mov       r8d,esi
       call      qword ptr [7FFE3A38F1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       jmp       near ptr M01_L09
M01_L16:
       mov       r8d,esi
       add       r8,r8
       mov       rcx,rax
       call      qword ptr [7FFE3A215818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rcx,[rbp-0C0]
M01_L17:
       add       esi,r15d
       mov       [rcx+18],esi
       jmp       near ptr M01_L09
M01_L18:
       mov       rdx,rax
       mov       r8d,esi
       call      qword ptr [7FFE3A38F1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       jmp       short M01_L21
M01_L19:
       mov       r8d,esi
       add       r8,r8
       mov       rcx,r10
       mov       rdx,rax
       call      qword ptr [7FFE3A215818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rcx,[rbp-0C0]
M01_L20:
       add       esi,r14d
       mov       [rcx+18],esi
M01_L21:
       mov       rdx,1CA213D840BAF7D5
       mov       rax,rdx
       imul      rbx
       mov       rsi,rdx
       shr       rsi,3F
       sar       rdx,1A
       add       rsi,rdx
       mov       rdx,8888888888888889
       mov       rax,rdx
       imul      rsi
       add       rdx,rsi
       mov       rax,rdx
       shr       rax,3F
       sar       rdx,5
       add       rdx,rax
       imul      rdx,3C
       sub       rsi,rdx
       test      esi,esi
       jle       near ptr M01_L40
       mov       rcx,[rbp-0C0]
       mov       edx,[rcx+1C]
       mov       eax,[rcx+18]
       add       edx,eax
       test      edx,edx
       jle       short M01_L22
       mov       edx,eax
       mov       r8,[rcx+8]
       cmp       [r8+8],edx
       jbe       near ptr M01_L63
       cmp       edx,[r8+8]
       jae       near ptr M01_L72
       mov       word ptr [r8+rdx*2+10],20
       inc       eax
       mov       [rcx+18],eax
M01_L22:
       mov       eax,esi
       mov       rdx,[rcx+8]
       mov       r8,rdx
       mov       r10d,[rcx+18]
       mov       r9d,r10d
       mov       edx,[rdx+8]
       sub       edx,r10d
       test      r8,r8
       je        near ptr M01_L64
       mov       r10d,r9d
       mov       r11d,edx
       add       r10,r11
       mov       r11d,[r8+8]
       cmp       r10,r11
       ja        near ptr M01_L68
       lea       r8,[r8+r9*2+10]
M01_L23:
       mov       r10d,eax
       or        r10d,1
       lzcnt     r10d,r10d
       xor       r10d,1F
       mov       r9d,eax
       mov       r11,7FFE8CBFC408
       add       r9,[r11+r10*8]
       sar       r9,20
       cmp       r9d,edx
       jle       short M01_L24
       xor       r9d,r9d
       mov       [rbp-70],r9d
       jmp       near ptr M01_L28
M01_L24:
       mov       [rbp-70],r9d
       mov       [rbp-78],r8
       movsxd    rdx,r9d
       lea       rdx,[r8+rdx*2]
       mov       r8d,eax
       cmp       eax,0A
       jb        near ptr M01_L30
       cmp       eax,64
       jb        short M01_L26
       mov       r10,19201BD1234
M01_L25:
       add       rdx,0FFFFFFFFFFFFFFFC
       mov       r9d,r8d
       imul      r9,51EB851F
       shr       r9,25
       imul      r11d,r9d,64
       sub       r8d,r11d
       mov       r11,r10
       shl       r8d,2
       mov       r8d,[r11+r8]
       mov       [rdx],r8d
       cmp       r9d,64
       mov       r8d,r9d
       jae       short M01_L25
M01_L26:
       cmp       r8d,0A
       jb        near ptr M01_L30
       add       rdx,0FFFFFFFFFFFFFFFC
       mov       r10,19201BD1234
       shl       r8d,2
       mov       r8d,[r10+r8]
       mov       [rdx],r8d
M01_L27:
       xor       edx,edx
       mov       [rbp-78],rdx
       mov       r9d,1
M01_L28:
       xor       edx,edx
       mov       [rbp-78],rdx
       test      r9d,r9d
       je        near ptr M01_L31
       mov       edx,[rbp-70]
       mov       rcx,[rbp-0C0]
       add       [rcx+18],edx
M01_L29:
       mov       rcx,[rbp-0C0]
       mov       rdx,19201BE14F0
       mov       r8,19201BE14C8
       cmp       esi,1
       cmovne    rdx,r8
       lea       rax,[rdx+0C]
       mov       esi,[rdx+8]
       test      esi,esi
       je        near ptr M01_L40
       mov       rdi,[rcx+8]
       mov       r14d,[rcx+18]
       lea       edx,[r14+rsi]
       cmp       edx,[rdi+8]
       ja        near ptr M01_L37
       movsxd    r8,r14d
       lea       r10,[rdi+r8*2+10]
       cmp       esi,2
       jg        near ptr M01_L38
       movzx     edx,word ptr [rax]
       mov       [r10],dx
       cmp       esi,2
       jne       near ptr M01_L39
       movzx     eax,word ptr [rax+2]
       mov       [r10+2],ax
       jmp       near ptr M01_L39
M01_L30:
       add       r8d,30
       mov       [rdx-2],r8w
       jmp       near ptr M01_L27
M01_L31:
       cmp       eax,12C
       jb        short M01_L33
       mov       ecx,eax
       call      qword ptr [7FFE3A217A50]; System.Number.UInt32ToDecStr_NoSmallNumberCheck(UInt32)
M01_L32:
       test      rax,rax
       je        near ptr M01_L29
       lea       rdx,[rax+0C]
       mov       edi,[rax+8]
       test      edi,edi
       je        near ptr M01_L29
       mov       rcx,[rbp-0C0]
       mov       r14,[rcx+8]
       mov       r15d,[rcx+18]
       lea       r8d,[r15+rdi]
       cmp       r8d,[r14+8]
       ja        short M01_L34
       movsxd    r8,r15d
       lea       rax,[r14+r8*2+10]
       cmp       edi,2
       jg        short M01_L35
       movzx     r8d,word ptr [rdx]
       mov       [rax],r8w
       cmp       edi,2
       jne       short M01_L36
       movzx     edx,word ptr [rdx+2]
       mov       [rax+2],dx
       jmp       short M01_L36
M01_L33:
       mov       ecx,eax
       call      qword ptr [7FFE3A217A08]; System.Number.UInt32ToDecStrForKnownSmallNumber(UInt32)
       jmp       short M01_L32
M01_L34:
       mov       r8d,edi
       call      qword ptr [7FFE3A38F1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       jmp       near ptr M01_L29
M01_L35:
       mov       r8d,edi
       add       r8,r8
       mov       rcx,rax
       call      qword ptr [7FFE3A215818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rcx,[rbp-0C0]
M01_L36:
       add       edi,r15d
       mov       [rcx+18],edi
       jmp       near ptr M01_L29
M01_L37:
       mov       rdx,rax
       mov       r8d,esi
       call      qword ptr [7FFE3A38F1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       jmp       short M01_L40
M01_L38:
       mov       r8d,esi
       add       r8,r8
       mov       rcx,r10
       mov       rdx,rax
       call      qword ptr [7FFE3A215818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rcx,[rbp-0C0]
M01_L39:
       add       esi,r14d
       mov       [rcx+18],esi
M01_L40:
       mov       rdx,0D6BF94D5E57A42BD
       mov       rax,rdx
       imul      rbx
       add       rbx,rdx
       mov       rsi,rbx
       shr       rsi,3F
       sar       rbx,17
       add       rbx,rsi
       mov       rdx,8888888888888889
       mov       rax,rdx
       imul      rbx
       add       rdx,rbx
       mov       rax,rdx
       shr       rax,3F
       sar       rdx,5
       add       rdx,rax
       imul      rdx,3C
       sub       rbx,rdx
       test      ebx,ebx
       jle       near ptr M01_L65
M01_L41:
       mov       rcx,[rbp-0C0]
       mov       edx,[rcx+1C]
       mov       eax,[rcx+18]
       add       edx,eax
       test      edx,edx
       jle       short M01_L42
       mov       edx,eax
       mov       r8,[rcx+8]
       cmp       [r8+8],edx
       jbe       near ptr M01_L66
       cmp       edx,[r8+8]
       jae       near ptr M01_L72
       mov       word ptr [r8+rdx*2+10],20
       lea       edx,[rax+1]
       mov       [rcx+18],edx
M01_L42:
       mov       eax,ebx
       mov       [rbp-7C],eax
       mov       rax,[rcx+8]
       mov       rdx,rax
       mov       r8d,[rcx+18]
       mov       r10d,r8d
       mov       esi,[rax+8]
       sub       esi,r8d
       test      rdx,rdx
       je        near ptr M01_L67
       mov       eax,r10d
       mov       r8d,esi
       add       rax,r8
       mov       r8d,[rdx+8]
       cmp       rax,r8
       ja        near ptr M01_L68
       lea       rdi,[rdx+r10*2+10]
M01_L43:
       mov       r14d,[rbp-7C]
       test      r14d,r14d
       jl        near ptr M01_L69
       mov       eax,r14d
       or        eax,1
       lzcnt     eax,eax
       xor       eax,1F
       mov       edx,r14d
       mov       r8,7FFE8CBFC408
       add       rdx,[r8+rax*8]
       sar       rdx,20
       cmp       edx,esi
       jle       short M01_L44
       xor       edx,edx
       mov       [rbp-88],edx
       jmp       near ptr M01_L48
M01_L44:
       mov       [rbp-88],edx
       mov       [rbp-90],rdi
       movsxd    rax,edx
       lea       rax,[rdi+rax*2]
       cmp       r14d,0A
       jb        near ptr M01_L51
       cmp       r14d,64
       jb        short M01_L46
       mov       r10,19201BD1234
M01_L45:
       add       rax,0FFFFFFFFFFFFFFFC
       mov       edx,r14d
       imul      rdx,51EB851F
       shr       rdx,25
       imul      r8d,edx,64
       sub       r14d,r8d
       mov       r8,r10
       shl       r14d,2
       mov       r9d,r14d
       mov       r8d,[r8+r9]
       mov       [rax],r8d
       cmp       edx,64
       mov       r14d,edx
       jae       short M01_L45
M01_L46:
       cmp       r14d,0A
       jb        near ptr M01_L51
       add       rax,0FFFFFFFFFFFFFFFC
       mov       r10,19201BD1234
       mov       rdx,r10
       lea       r8d,[r14*4]
       mov       edx,[rdx+r8]
       mov       [rax],edx
M01_L47:
       xor       eax,eax
       mov       [rbp-90],rax
       mov       edx,1
M01_L48:
       xor       eax,eax
       mov       [rbp-90],rax
M01_L49:
       test      edx,edx
       je        near ptr M01_L52
       mov       edx,[rbp-88]
       mov       rcx,[rbp-0C0]
       add       [rcx+18],edx
M01_L50:
       mov       rcx,[rbp-0C0]
       mov       rdx,19201BE1540
       mov       r8,19201BE1518
       cmp       ebx,1
       cmovne    rdx,r8
       lea       rax,[rdx+0C]
       mov       ebx,[rdx+8]
       test      ebx,ebx
       je        near ptr M01_L61
       mov       rsi,[rcx+8]
       mov       edi,[rcx+18]
       lea       edx,[rdi+rbx]
       cmp       edx,[rsi+8]
       ja        near ptr M01_L58
       movsxd    r8,edi
       lea       r10,[rsi+r8*2+10]
       cmp       ebx,2
       jg        near ptr M01_L59
       movzx     edx,word ptr [rax]
       mov       [r10],dx
       cmp       ebx,2
       jne       near ptr M01_L60
       movzx     eax,word ptr [rax+2]
       mov       [r10+2],ax
       jmp       near ptr M01_L60
M01_L51:
       lea       edx,[r14+30]
       mov       [rax-2],dx
       jmp       near ptr M01_L47
M01_L52:
       mov       esi,[rbp-7C]
       test      esi,esi
       jl        near ptr M01_L73
       cmp       esi,12C
       jb        short M01_L54
       mov       ecx,esi
       call      qword ptr [7FFE3A217A50]; System.Number.UInt32ToDecStr_NoSmallNumberCheck(UInt32)
M01_L53:
       test      rax,rax
       je        near ptr M01_L50
       lea       rdx,[rax+0C]
       mov       esi,[rax+8]
       test      esi,esi
       je        near ptr M01_L50
       mov       rcx,[rbp-0C0]
       mov       rdi,[rcx+8]
       mov       r14d,[rcx+18]
       lea       r8d,[r14+rsi]
       cmp       r8d,[rdi+8]
       ja        short M01_L55
       movsxd    r8,r14d
       lea       rax,[rdi+r8*2+10]
       cmp       esi,2
       jg        short M01_L56
       movzx     r8d,word ptr [rdx]
       mov       [rax],r8w
       cmp       esi,2
       jne       short M01_L57
       movzx     edx,word ptr [rdx+2]
       mov       [rax+2],dx
       jmp       short M01_L57
M01_L54:
       mov       ecx,esi
       call      qword ptr [7FFE3A217A08]; System.Number.UInt32ToDecStrForKnownSmallNumber(UInt32)
       jmp       short M01_L53
M01_L55:
       mov       r8d,esi
       call      qword ptr [7FFE3A38F1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       jmp       near ptr M01_L50
M01_L56:
       mov       r8d,esi
       add       r8,r8
       mov       rcx,rax
       call      qword ptr [7FFE3A215818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rcx,[rbp-0C0]
M01_L57:
       add       esi,r14d
       mov       [rcx+18],esi
       jmp       near ptr M01_L50
M01_L58:
       mov       rdx,rax
       mov       r8d,ebx
       call      qword ptr [7FFE3A38F1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       mov       rcx,[rbp-0C0]
       jmp       short M01_L61
M01_L59:
       mov       r8d,ebx
       add       r8,r8
       mov       rcx,r10
       mov       rdx,rax
       call      qword ptr [7FFE3A215818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rcx,[rbp-0C0]
M01_L60:
       add       ebx,edi
       mov       [rcx+18],ebx
       mov       rcx,[rbp-0C0]
M01_L61:
       call      qword ptr [7FFE3A402200]; System.Text.StringBuilder.ToString()
       mov       [rbp-0C8],rax
       jmp       near ptr M01_L74
M01_L62:
       call      qword ptr [7FFE3A217A38]; System.Number.<UInt32ToDecStrForKnownSmallNumber>g__CreateAndCacheString|50_0(UInt32)
       jmp       near ptr M01_L14
M01_L63:
       mov       edx,20
       call      qword ptr [7FFE3A38F3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       mov       rcx,[rbp-0C0]
       jmp       near ptr M01_L22
M01_L64:
       or        r9d,edx
       jne       short M01_L68
       xor       r8d,r8d
       xor       edx,edx
       jmp       near ptr M01_L23
M01_L65:
       mov       rcx,[rbp-0C0]
       mov       edx,[rcx+1C]
       mov       eax,[rcx+18]
       add       eax,edx
       jne       short M01_L61
       jmp       near ptr M01_L41
M01_L66:
       mov       edx,20
       call      qword ptr [7FFE3A38F3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       mov       rcx,[rbp-0C0]
       jmp       near ptr M01_L42
M01_L67:
       or        r10d,esi
       jne       short M01_L68
       xor       edi,edi
       xor       esi,esi
       jmp       near ptr M01_L43
M01_L68:
       call      qword ptr [7FFE3A387198]
       int       3
M01_L69:
       call      qword ptr [7FFE3A435DD0]; System.Globalization.NumberFormatInfo.get_CurrentInfo()
       mov       r8,[rax+28]
       test      r8,r8
       jne       short M01_L70
       xor       r9d,r9d
       xor       ecx,ecx
       jmp       short M01_L71
M01_L70:
       lea       r9,[r8+0C]
       mov       ecx,[r8+8]
M01_L71:
       mov       [rbp-0A0],r9
       mov       [rbp-98],ecx
       mov       [rbp-0B0],rdi
       mov       [rbp-0A8],esi
       lea       r8,[rbp-88]
       mov       [rsp+20],r8
       lea       r8,[rbp-0A0]
       lea       r9,[rbp-0B0]
       mov       ecx,r14d
       mov       edx,0FFFFFFFF
       call      qword ptr [7FFE3A84F9F0]
       mov       edx,eax
       jmp       near ptr M01_L49
M01_L72:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L73:
       call      qword ptr [7FFE3A435DD0]; System.Globalization.NumberFormatInfo.get_CurrentInfo()
       mov       r8,[rax+28]
       mov       ecx,esi
       mov       edx,0FFFFFFFF
       call      qword ptr [7FFE3A8D4450]
       jmp       near ptr M01_L53
M01_L74:
       call      M01_L85
       nop
       mov       rax,[rbp-0C8]
       add       rsp,0C8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L75:
       vroundsd  xmm0,xmm0,xmm0,4
       call      qword ptr [7FFE3A215938]
       mov       ebx,eax
       lea       rcx,[rbp-50]
       mov       edx,0C
       mov       r8d,2
       call      qword ptr [7FFE3A434E70]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler..ctor(Int32, Int32)
       lea       rcx,[rbp-50]
       mov       edx,ebx
       call      qword ptr [7FFE3A434DB0]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.Int32, System.Private.CoreLib]](Int32)
       mov       ecx,[rbp-40]
       cmp       ecx,[rbp-30]
       jbe       short M01_L76
       call      qword ptr [7FFE3A387198]
       int       3
M01_L76:
       mov       rdx,[rbp-38]
       mov       eax,ecx
       lea       rdx,[rdx+rax*2]
       mov       eax,[rbp-30]
       sub       eax,ecx
       cmp       eax,0C
       jb        short M01_L77
       vmovups   xmm0,[7FFE3A2B4BF0]
       vmovups   [rdx],xmm0
       mov       rcx,64006E006F0063
       mov       [rdx+10],rcx
       mov       ecx,[rbp-40]
       add       ecx,0C
       mov       [rbp-40],ecx
       jmp       short M01_L78
M01_L77:
       lea       rcx,[rbp-50]
       mov       rdx,19201BE1450
       call      qword ptr [7FFE3A8449F0]
M01_L78:
       mov       rdx,19201BD0008
       mov       rcx,19201BDB588
       cmp       ebx,1
       cmovne    rdx,rcx
       lea       rcx,[rbp-50]
       call      qword ptr [7FFE3A43E430]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted(System.String)
       lea       rcx,[rbp-50]
       call      qword ptr [7FFE3A434EA0]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.ToStringAndClear()
       nop
       add       rsp,0C8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L79:
       call      qword ptr [7FFE3A84FE40]
       int       3
M01_L80:
       call      qword ptr [7FFE3A5A40D8]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       mov       rsi,rax
       jmp       near ptr M01_L00
M01_L81:
       call      qword ptr [7FFE3A84FE28]
       int       3
M01_L82:
       mov       rcx,[rsi+18]
       lea       rdx,[rbp-58]
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A7CD9B0]; System.Collections.Concurrent.ConcurrentQueue`1[[System.__Canon, System.Private.CoreLib]].TryDequeue(System.__Canon ByRef)
       test      eax,eax
       je        short M01_L83
       add       rsi,2C
       lock dec  dword ptr [rsi]
       jmp       near ptr M01_L01
M01_L83:
       mov       rax,[rsi+8]
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       rsi,rax
       jmp       near ptr M01_L02
M01_L84:
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       mov       rsi,rax
       jmp       near ptr M01_L03
M01_L85:
       sub       rsp,28
       mov       rcx,[rbp-0C0]
       cmp       dword ptr [rcx+20],0
       jge       short M01_L86
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       ecx,3AD
       mov       rdx,7FFE3A154000
       call      qword ptr [7FFE3A437798]
       mov       rbx,rax
       call      qword ptr [7FFE3A84FDC8]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFE3A43DA70]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M01_L86:
       cmp       qword ptr [rcx+10],0
       jne       short M01_L87
       xor       eax,eax
       mov       [rcx+18],rax
       jmp       near ptr M01_L97
M01_L87:
       mov       eax,[rcx+1C]
       add       eax,[rcx+18]
       mov       ebx,eax
       neg       ebx
       test      ebx,ebx
       jle       short M01_L89
       mov       rdx,[rcx+8]
       mov       r8d,[rcx+18]
       mov       eax,r8d
       mov       r10d,ebx
       add       rax,r10
       mov       r10d,[rdx+8]
       cmp       rax,r10
       ja        short M01_L88
       mov       r8d,r8d
       lea       r8,[rdx+r8*2+10]
       mov       edx,ebx
       mov       rcx,r8
       xor       r8d,r8d
       call      qword ptr [7FFE3A65C0D8]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       mov       rcx,[rbp-0C0]
       add       [rcx+18],ebx
       jmp       near ptr M01_L97
M01_L88:
       mov       rcx,[rbp-0C0]
       mov       r8d,ebx
       xor       edx,edx
       call      qword ptr [7FFE3A8D46F0]
       mov       rcx,[rbp-0C0]
       jmp       near ptr M01_L97
M01_L89:
       mov       rbx,rcx
       cmp       dword ptr [rcx+1C],0
       jle       short M01_L91
M01_L90:
       mov       rbx,[rbx+10]
       cmp       dword ptr [rbx+1C],0
       jg        short M01_L90
M01_L91:
       cmp       rbx,rcx
       je        near ptr M01_L96
       mov       rdx,[rcx+8]
       mov       r8d,[rdx+8]
       add       r8d,[rcx+1C]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       r10d,66666667
       mov       eax,r10d
       imul      edx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       edx,eax
       mov       rax,[rcx+8]
       mov       eax,[rax+8]
       cmp       edx,eax
       cmovl     edx,eax
       cmp       r8d,edx
       cmovg     r8d,edx
       sub       r8d,[rbx+1C]
       mov       rdx,[rbx+8]
       cmp       [rdx+8],r8d
       jge       short M01_L94
       cmp       r8d,400
       jge       short M01_L92
       movsxd    rdx,r8d
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rsi,rax
       jmp       short M01_L93
M01_L92:
       mov       ecx,r8d
       xor       edx,edx
       call      qword ptr [7FFE3A7C7480]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rsi,rax
M01_L93:
       mov       rcx,[rbx+8]
       mov       r8d,[rbx+18]
       mov       rdx,rsi
       call      qword ptr [7FFE3A385050]; System.Array.Copy(System.Array, System.Array, Int32)
       mov       rcx,[rbp-0C0]
       lea       rcx,[rcx+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M01_L95
M01_L94:
       lea       rcx,[rcx+8]
       call      CORINFO_HELP_ASSIGN_REF
M01_L95:
       mov       rdx,[rbx+10]
       mov       rcx,[rbp-0C0]
       lea       rcx,[rcx+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       edx,[rbx+1C]
       mov       rcx,[rbp-0C0]
       mov       [rcx+1C],edx
M01_L96:
       mov       edx,[rbx+1C]
       neg       edx
       mov       [rcx+18],edx
M01_L97:
       mov       rbx,rcx
       mov       rax,offset MT_Microsoft.Extensions.ObjectPool.DefaultObjectPool<System.Text.StringBuilder>
       mov       rsi,[rbp-0B8]
       cmp       [rsi],rax
       jne       near ptr M01_L114
       mov       rdi,[rsi+10]
       mov       rax,offset Microsoft.Extensions.ObjectPool.StringBuilderPooledObjectPolicy.Return(System.Text.StringBuilder)
       cmp       [rdi+18],rax
       jne       near ptr M01_L109
       mov       rax,[rbx+8]
       mov       eax,[rax+8]
       add       eax,[rbx+1C]
       mov       rdx,[rdi+8]
       cmp       eax,[rdx+0C]
       jg        near ptr M01_L115
       cmp       dword ptr [rbx+20],0
       jge       short M01_L98
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFE3A154000
       call      qword ptr [7FFE3A437798]
       mov       rsi,rax
       call      qword ptr [7FFE3A84FDC8]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFE3A43DA70]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M01_L98:
       cmp       qword ptr [rbx+10],0
       jne       short M01_L99
       xor       ecx,ecx
       mov       [rbx+18],rcx
       jmp       near ptr M01_L110
M01_L99:
       mov       eax,[rbx+1C]
       add       eax,[rbx+18]
       mov       edi,eax
       neg       edi
       test      edi,edi
       jle       short M01_L101
       mov       rdx,[rbx+8]
       mov       ecx,[rbx+18]
       mov       r8d,ecx
       mov       eax,edi
       add       r8,rax
       mov       eax,[rdx+8]
       cmp       r8,rax
       ja        short M01_L100
       mov       ecx,ecx
       lea       rcx,[rdx+rcx*2+10]
       mov       edx,edi
       xor       r8d,r8d
       call      qword ptr [7FFE3A65C0D8]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       add       [rbx+18],edi
       jmp       near ptr M01_L110
M01_L100:
       mov       rcx,rbx
       mov       r8d,edi
       xor       edx,edx
       call      qword ptr [7FFE3A8D46F0]
       jmp       near ptr M01_L110
M01_L101:
       mov       rdi,rbx
       cmp       dword ptr [rbx+1C],0
       jle       short M01_L103
M01_L102:
       mov       rdi,[rdi+10]
       cmp       dword ptr [rdi+1C],0
       jg        short M01_L102
M01_L103:
       cmp       rdi,rbx
       je        near ptr M01_L108
       mov       rdx,[rbx+8]
       mov       ecx,[rdx+8]
       add       ecx,[rbx+1C]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       r8d,66666667
       mov       eax,r8d
       imul      edx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       edx,eax
       mov       rax,[rbx+8]
       mov       eax,[rax+8]
       cmp       edx,eax
       cmovl     edx,eax
       cmp       ecx,edx
       cmovg     ecx,edx
       sub       ecx,[rdi+1C]
       mov       rdx,[rdi+8]
       cmp       [rdx+8],ecx
       jge       short M01_L106
       cmp       ecx,400
       jge       short M01_L104
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r14,rax
       jmp       short M01_L105
M01_L104:
       xor       edx,edx
       call      qword ptr [7FFE3A7C7480]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       r14,rax
M01_L105:
       mov       rcx,[rdi+8]
       mov       r8d,[rdi+18]
       mov       rdx,r14
       call      qword ptr [7FFE3A385050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[rbx+8]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M01_L107
M01_L106:
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
M01_L107:
       mov       rdx,[rdi+10]
       lea       rcx,[rbx+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       edx,[rdi+1C]
       mov       [rbx+1C],edx
M01_L108:
       mov       edx,[rdi+1C]
       neg       edx
       mov       [rbx+18],edx
       jmp       short M01_L110
M01_L109:
       mov       rdx,rbx
       mov       rcx,[rdi+8]
       call      qword ptr [rdi+18]
       test      eax,eax
       je        short M01_L115
M01_L110:
       cmp       qword ptr [rsi+20],0
       jne       short M01_L112
       lea       rcx,[rsi+20]
       test      rcx,rcx
       jne       short M01_L111
       call      qword ptr [7FFE3A84FE28]
       int       3
M01_L111:
       mov       rdx,rbx
       xor       r8d,r8d
       call      00007FFE99E657D0
       test      rax,rax
       je        short M01_L115
M01_L112:
       lea       rcx,[rsi+2C]
       mov       edx,1
       lock xadd [rcx],edx
       inc       edx
       cmp       edx,[rsi+28]
       jg        short M01_L113
       mov       rcx,[rsi+18]
       mov       rdx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A7CDB78]
       jmp       short M01_L115
M01_L113:
       add       rsi,2C
       lock dec  dword ptr [rsi]
       jmp       short M01_L115
M01_L114:
       mov       rcx,rsi
       mov       rdx,[rbp-0C0]
       mov       rax,[rsi]
       mov       rax,[rax+40]
       call      qword ptr [rax+28]
M01_L115:
       nop
       add       rsp,28
       ret
; Total bytes of code 4120
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.NumericExtensionsBenchmark.FormatTimeDoubleMilliseconds()
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       vmovsd    xmm0,qword ptr [rbx+1B8]
       call      qword ptr [7FFE3A857018]; DotNetTips.Spargine.Extensions.NumericExtensions.FormatTime(Double)
       mov       [rsp+28],rax
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+28]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,30
       pop       rbx
       ret
; Total bytes of code 67
```
```assembly
; DotNetTips.Spargine.Extensions.NumericExtensions.FormatTime(Double)
; 		if (milliseconds < 1000)
; 		^^^^^^^^^^^^^^^^^^^^^^^^
; 			var ms = (int)Math.Round(milliseconds);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			return $"{ms} millisecond{(ms == 1 ? string.Empty : "s")}";
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		var timeSpan = TimeSpan.FromMilliseconds(milliseconds);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		var stringBuilderPool = _stringBuilderPool.Value;
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		var sb = stringBuilderPool.Get();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			if (timeSpan.Hours > 0)
; 			^^^^^^^^^^^^^^^^^^^^^^^
; 				_ = sb.Append(timeSpan.Hours).Append(timeSpan.Hours == 1 ? " hour" : " hours");
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			if (timeSpan.Minutes > 0)
; 			^^^^^^^^^^^^^^^^^^^^^^^^^
; 				if (sb.Length > 0)
; 				^^^^^^^^^^^^^^^^^^
; 					_ = sb.Append(ControlChars.Space);
; 					^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				_ = sb.Append(timeSpan.Minutes).Append(timeSpan.Minutes == 1 ? " minute" : " minutes");
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			if (timeSpan.Seconds > 0 || sb.Length == 0)
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				if (sb.Length > 0)
; 				^^^^^^^^^^^^^^^^^^
; 					_ = sb.Append(ControlChars.Space);
; 					^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				_ = sb.Append(timeSpan.Seconds).Append(timeSpan.Seconds == 1 ? " second" : " seconds");
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			return sb.ToString();
; 			^^^^^^^^^^^^^^^^^^^^^
; 	}
; 	^
; 			stringBuilderPool.Return(sb.Clear());
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		}
; 		^
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0A8
       lea       rbp,[rsp+0E0]
       xor       eax,eax
       mov       [rbp-98],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-90],ymm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       mov       [rbp-40],rax
       vmovsd    xmm1,qword ptr [7FFE3A2C2B70]
       vucomisd  xmm1,xmm0
       jbe       near ptr M01_L40
       vroundsd  xmm0,xmm0,xmm0,4
       call      qword ptr [7FFE3A225938]; System.Math.ConvertToInt32Checked(Double)
       mov       ebx,eax
       xor       ecx,ecx
       mov       [rbp-68],rcx
       mov       rcx,128BEC00C88
       mov       rsi,[rcx]
       mov       rcx,128BEC00C90
       mov       rdi,[rcx]
       mov       rcx,gs:[58]
       mov       rcx,[rcx+30]
       cmp       dword ptr [rcx+238],3
       jle       near ptr M01_L13
       mov       rcx,[rcx+240]
       mov       rax,[rcx+18]
       test      rax,rax
       je        near ptr M01_L13
M01_L00:
       mov       rcx,[rax+10]
       test      rcx,rcx
       je        near ptr M01_L15
       mov       eax,[rcx+8]
       cmp       eax,4
       jle       near ptr M01_L15
       mov       r14,[rcx+50]
       test      r14,r14
       je        near ptr M01_L15
       xor       eax,eax
       mov       [rcx+50],rax
       cmp       byte ptr [rdi+9D],0
       jne       near ptr M01_L14
M01_L01:
       mov       [rbp-60],r14
       lea       rax,[r14+10]
       mov       ecx,[r14+8]
       mov       [rbp-50],rax
       mov       [rbp-48],ecx
       xor       eax,eax
       mov       [rbp-58],eax
       mov       byte ptr [rbp-54],0
       cmp       byte ptr [rbp-54],0
       jne       near ptr M01_L29
M01_L02:
       mov       eax,[rbp-58]
       mov       esi,[rbp-48]
       cmp       eax,esi
       ja        near ptr M01_L39
       mov       rcx,[rbp-50]
       mov       edx,eax
       lea       rdi,[rcx+rdx*2]
       sub       esi,eax
       mov       rcx,[rbp-68]
       test      ebx,ebx
       jl        near ptr M01_L31
       mov       ecx,ebx
       or        ecx,1
       xor       eax,eax
       lzcnt     eax,ecx
       xor       eax,1F
       mov       ecx,ebx
       mov       rdx,7FFE8CBFC408
       add       rcx,[rdx+rax*8]
       sar       rcx,20
       cmp       ecx,esi
       jg        near ptr M01_L36
       mov       [rbp-70],ecx
       mov       [rbp-78],rdi
       movsxd    rax,ecx
       lea       rax,[rdi+rax*2]
       mov       ecx,ebx
       cmp       ebx,0A
       jb        near ptr M01_L12
       cmp       ebx,64
       jb        short M01_L04
       mov       rdx,16953A91234
M01_L03:
       add       rax,0FFFFFFFFFFFFFFFC
       mov       r8d,ecx
       imul      r8,51EB851F
       shr       r8,25
       imul      r10d,r8d,64
       sub       ecx,r10d
       mov       r10,rdx
       shl       ecx,2
       mov       ecx,[r10+rcx]
       mov       [rax],ecx
       cmp       r8d,64
       mov       ecx,r8d
       jae       short M01_L03
M01_L04:
       cmp       ecx,0A
       jb        near ptr M01_L12
       add       rax,0FFFFFFFFFFFFFFFC
       mov       rdx,16953A91234
       shl       ecx,2
       mov       ecx,[rdx+rcx]
       mov       [rax],ecx
M01_L05:
       xor       eax,eax
       mov       [rbp-78],rax
       mov       edi,1
M01_L06:
       xor       eax,eax
       mov       [rbp-78],rax
M01_L07:
       test      edi,edi
       je        near ptr M01_L30
       mov       ecx,[rbp-58]
       add       ecx,[rbp-70]
       mov       [rbp-58],ecx
M01_L08:
       mov       ecx,[rbp-58]
       mov       edx,[rbp-48]
       cmp       ecx,edx
       ja        near ptr M01_L39
       mov       rax,[rbp-50]
       mov       r8d,ecx
       lea       rax,[rax+r8*2]
       sub       edx,ecx
       cmp       edx,0C
       jb        near ptr M01_L37
       vmovups   xmm0,[7FFE3A2C2B80]
       vmovups   [rax],xmm0
       mov       rcx,64006E006F0063
       mov       [rax+10],rcx
       mov       ecx,[rbp-58]
       add       ecx,0C
       mov       [rbp-58],ecx
M01_L09:
       mov       rdx,16953A90008
       mov       r8,16953A9B588
       cmp       ebx,1
       cmovne    rdx,r8
       cmp       byte ptr [rbp-54],0
       jne       near ptr M01_L38
       mov       r8d,[rbp-58]
       mov       ecx,[rbp-48]
       cmp       r8d,ecx
       ja        near ptr M01_L39
       mov       rax,[rbp-50]
       mov       r10d,r8d
       lea       rax,[rax+r10*2]
       sub       ecx,r8d
       mov       ebx,[rdx+8]
       cmp       ebx,ecx
       ja        near ptr M01_L38
       mov       r8d,ebx
       add       r8,r8
       add       rdx,0C
       mov       rcx,rax
       call      qword ptr [7FFE3A225818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       add       ebx,[rbp-58]
       mov       [rbp-58],ebx
M01_L10:
       mov       ecx,[rbp-58]
       cmp       ecx,[rbp-48]
       ja        near ptr M01_L39
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       [rbp-80],ecx
       lea       rcx,[rbp-88]
       call      System.String.Ctor(System.ReadOnlySpan`1<Char>)
       mov       rbx,rax
       mov       rdx,[rbp-60]
       xor       ecx,ecx
       mov       [rbp-60],rcx
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-50],xmm0
       mov       [rbp-58],ecx
       test      rdx,rdx
       je        short M01_L11
       mov       rcx,128BEC00C88
       mov       rcx,[rcx]
       xor       r8d,r8d
       call      qword ptr [7FFE3A4DFB50]; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
M01_L11:
       mov       rax,rbx
       add       rsp,0A8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L12:
       add       ecx,30
       mov       [rax-2],cx
       jmp       near ptr M01_L05
M01_L13:
       mov       ecx,3
       call      qword ptr [7FFE3A85F7B0]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       near ptr M01_L00
M01_L14:
       mov       rcx,r14
       call      qword ptr [7FFE3A66D7B8]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r15d,eax
       mov       r13d,[r14+8]
       mov       rcx,rsi
       call      qword ptr [7FFE3A66D7B8]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       dword ptr [rsp+20],4
       mov       edx,r15d
       mov       r8d,r13d
       mov       rcx,rdi
       call      qword ptr [7FFE3A85F7C8]
       jmp       near ptr M01_L01
M01_L15:
       mov       rcx,[rsi+10]
       cmp       dword ptr [rcx+8],4
       jle       near ptr M01_L27
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        near ptr M01_L26
       mov       r14,[rcx+8]
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      qword ptr [7FFE3A225740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       cmp       byte ptr [7FFE3A16B17C],0
       je        short M01_L16
       call      qword ptr [7FFE3A85F7E0]
       mov       r15d,eax
       jmp       short M01_L18
M01_L16:
       mov       ecx,9
       call      qword ptr [7FFE3A85F7F8]
       mov       r15d,[rax+10]
       mov       ecx,9
       call      qword ptr [7FFE3A85F7F8]
       lea       ecx,[r15-1]
       mov       [rax+10],ecx
       movzx     eax,r15w
       test      eax,eax
       jne       short M01_L17
       call      qword ptr [7FFE3A85F810]
       mov       r15d,eax
       jmp       short M01_L18
M01_L17:
       sar       r15d,10
M01_L18:
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      qword ptr [7FFE3A225740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       eax,r15d
       xor       edx,edx
       div       dword ptr [7FFE3A16B170]
       mov       r15d,edx
       xor       r13d,r13d
       jmp       short M01_L22
M01_L19:
       cmp       r15d,[r14+8]
       jae       near ptr M01_L47
       mov       ecx,r15d
       mov       r12,[r14+rcx*8+10]
       cmp       [r12],r12b
       xor       eax,eax
       mov       [rbp-0B0],rax
       mov       rcx,r12
       call      qword ptr [7FFE3A75E370]; System.Threading.Monitor.Enter(System.Object)
       mov       rcx,[r12+8]
       mov       eax,[r12+10]
       dec       eax
       cmp       [rcx+8],eax
       jbe       short M01_L20
       mov       edx,eax
       mov       rdx,[rcx+rdx*8+10]
       mov       [rbp-0B0],rdx
       mov       r8d,eax
       xor       r10d,r10d
       mov       [rcx+r8*8+10],r10
       mov       [r12+10],eax
M01_L20:
       mov       rcx,r12
       call      qword ptr [7FFE3A226820]; System.Threading.Monitor.Exit(System.Object)
       mov       r12,[rbp-0B0]
       test      r12,r12
       jne       short M01_L23
       inc       r15d
       cmp       [r14+8],r15d
       jne       short M01_L21
       xor       r15d,r15d
M01_L21:
       inc       r13d
M01_L22:
       cmp       [r14+8],r13d
       jg        near ptr M01_L19
       jmp       short M01_L24
M01_L23:
       mov       r14,r12
       jmp       short M01_L25
M01_L24:
       xor       r14d,r14d
M01_L25:
       test      r14,r14
       je        short M01_L26
       cmp       byte ptr [rdi+9D],0
       je        near ptr M01_L01
       mov       rcx,r14
       call      qword ptr [7FFE3A66D7B8]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r15d,eax
       mov       r13d,[r14+8]
       mov       rcx,rsi
       call      qword ptr [7FFE3A66D7B8]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       dword ptr [rsp+20],4
       mov       edx,r15d
       mov       r8d,r13d
       mov       rcx,rdi
       call      qword ptr [7FFE3A85F7C8]
       jmp       near ptr M01_L01
M01_L26:
       mov       edx,100
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r14,rax
       cmp       byte ptr [rdi+9D],0
       je        near ptr M01_L01
       jmp       short M01_L28
M01_L27:
       mov       ecx,100
       mov       rdx,16953A96F28
       call      qword ptr [7FFE3A44DA40]; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
       jmp       short M01_L26
M01_L28:
       mov       rcx,r14
       call      qword ptr [7FFE3A66D7B8]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r15d,eax
       mov       rcx,rsi
       call      qword ptr [7FFE3A66D7B8]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       edx,r15d
       mov       r8d,100
       mov       rcx,rdi
       call      qword ptr [7FFE3A85F7C8]
       mov       rcx,rsi
       call      qword ptr [7FFE3A66D7B8]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       rcx,[rsi+10]
       mov       edx,1
       mov       r8d,2
       cmp       dword ptr [rcx+8],4
       cmovg     edx,r8d
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       [rsp+28],edx
       mov       rcx,rdi
       mov       edx,r15d
       mov       r8d,100
       call      qword ptr [7FFE3A85F840]
       jmp       near ptr M01_L01
M01_L29:
       lea       rcx,[rbp-68]
       mov       edx,ebx
       xor       r8d,r8d
       call      qword ptr [7FFE3A85F858]
       jmp       near ptr M01_L08
M01_L30:
       lea       rcx,[rbp-68]
       call      qword ptr [7FFE3A7DF3A8]
       jmp       near ptr M01_L02
M01_L31:
       test      rcx,rcx
       je        short M01_L32
       call      qword ptr [7FFE3A7D56B0]; System.Globalization.NumberFormatInfo.<GetInstance>g__GetProviderNonNull|58_0(System.IFormatProvider)
       jmp       short M01_L33
M01_L32:
       call      qword ptr [7FFE3A445DD0]; System.Globalization.NumberFormatInfo.get_CurrentInfo()
M01_L33:
       mov       r8,[rax+28]
       test      r8,r8
       jne       short M01_L34
       xor       r9d,r9d
       xor       ecx,ecx
       jmp       short M01_L35
M01_L34:
       lea       r9,[r8+0C]
       mov       ecx,[r8+8]
M01_L35:
       mov       [rbp-88],r9
       mov       [rbp-80],ecx
       mov       [rbp-98],rdi
       mov       [rbp-90],esi
       lea       r8,[rbp-70]
       mov       [rsp+20],r8
       lea       r8,[rbp-88]
       lea       r9,[rbp-98]
       mov       ecx,ebx
       mov       edx,0FFFFFFFF
       call      qword ptr [7FFE3A8E4000]
       mov       edi,eax
       jmp       near ptr M01_L07
M01_L36:
       xor       eax,eax
       mov       [rbp-70],eax
       xor       edi,edi
       jmp       near ptr M01_L06
M01_L37:
       lea       rcx,[rbp-68]
       mov       rdx,16953AA1420
       call      qword ptr [7FFE3A854A08]
       jmp       near ptr M01_L09
M01_L38:
       lea       rcx,[rbp-68]
       call      qword ptr [7FFE3A85FAC8]
       jmp       near ptr M01_L10
M01_L39:
       call      qword ptr [7FFE3A397198]
       int       3
M01_L40:
       vmovsd    xmm1,qword ptr [7FFE3A2C2B90]
       call      qword ptr [7FFE3A8E4198]
       mov       [rbp-40],rax
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.NumericExtensions
       call      qword ptr [7FFE3A225728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,128BEC01DE0
       mov       rcx,[rcx]
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A5B4078]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].get_Value()
       mov       [rbp-0A0],rax
       mov       rcx,[rbp-0A0]
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       mov       [rbp-0A8],rax
       lea       rcx,[rbp-40]
       call      qword ptr [7FFE3A857048]
       test      eax,eax
       jle       short M01_L41
       lea       rcx,[rbp-40]
       call      qword ptr [7FFE3A857048]
       mov       edx,eax
       mov       rcx,[rbp-0A8]
       cmp       [rcx],cl
       call      qword ptr [7FFE3A39F198]; System.Text.StringBuilder.AppendSpanFormattable[[System.Int32, System.Private.CoreLib]](Int32)
       mov       rbx,rax
       lea       rcx,[rbp-40]
       call      qword ptr [7FFE3A857048]
       mov       rdx,16953AA1478
       mov       rcx,16953AA1450
       cmp       eax,1
       cmovne    rdx,rcx
       mov       rcx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A39F228]; System.Text.StringBuilder.Append(System.String)
M01_L41:
       lea       rcx,[rbp-40]
       call      qword ptr [7FFE3A857078]
       test      eax,eax
       jle       short M01_L43
       mov       rcx,[rbp-0A8]
       mov       edx,[rcx+1C]
       add       edx,[rcx+18]
       test      edx,edx
       jle       short M01_L42
       mov       edx,20
       call      qword ptr [7FFE3A39F180]; System.Text.StringBuilder.Append(Char)
M01_L42:
       lea       rcx,[rbp-40]
       call      qword ptr [7FFE3A857078]
       mov       edx,eax
       mov       rcx,[rbp-0A8]
       call      qword ptr [7FFE3A39F198]; System.Text.StringBuilder.AppendSpanFormattable[[System.Int32, System.Private.CoreLib]](Int32)
       mov       rbx,rax
       lea       rcx,[rbp-40]
       call      qword ptr [7FFE3A857078]
       mov       rdx,16953AA14C0
       mov       rcx,16953AA1498
       cmp       eax,1
       cmovne    rdx,rcx
       mov       rcx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A39F228]; System.Text.StringBuilder.Append(System.String)
M01_L43:
       lea       rcx,[rbp-40]
       call      qword ptr [7FFE3A8570A8]
       test      eax,eax
       jg        short M01_L44
       mov       rcx,[rbp-0A8]
       mov       edx,[rcx+1C]
       add       edx,[rcx+18]
       jne       short M01_L46
M01_L44:
       mov       rcx,[rbp-0A8]
       mov       edx,[rcx+1C]
       add       edx,[rcx+18]
       test      edx,edx
       jle       short M01_L45
       mov       edx,20
       call      qword ptr [7FFE3A39F180]; System.Text.StringBuilder.Append(Char)
M01_L45:
       lea       rcx,[rbp-40]
       call      qword ptr [7FFE3A8570A8]
       mov       edx,eax
       mov       rcx,[rbp-0A8]
       call      qword ptr [7FFE3A39F198]; System.Text.StringBuilder.AppendSpanFormattable[[System.Int32, System.Private.CoreLib]](Int32)
       mov       rbx,rax
       lea       rcx,[rbp-40]
       call      qword ptr [7FFE3A8570A8]
       mov       rdx,16953AA1510
       mov       rcx,16953AA14E8
       cmp       eax,1
       cmovne    rdx,rcx
       mov       rcx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A39F228]; System.Text.StringBuilder.Append(System.String)
       mov       rcx,[rbp-0A8]
M01_L46:
       call      qword ptr [7FFE3A412200]; System.Text.StringBuilder.ToString()
       mov       rbx,rax
       mov       rcx,[rbp-0A8]
       xor       edx,edx
       call      qword ptr [7FFE3A7DDB30]; System.Text.StringBuilder.set_Length(Int32)
       mov       rcx,[rbp-0A0]
       mov       rdx,[rbp-0A8]
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+28]
       mov       rax,rbx
       add       rsp,0A8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L47:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       sub       rsp,38
       mov       rcx,[rbp-0A8]
       cmp       [rcx],cl
       xor       edx,edx
       call      qword ptr [7FFE3A7DDB30]; System.Text.StringBuilder.set_Length(Int32)
       mov       rcx,[rbp-0A0]
       mov       rdx,[rbp-0A8]
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+28]
       nop
       add       rsp,38
       ret
; Total bytes of code 2192
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.NumericExtensionsBenchmark.FormatTimeLongHours()
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       rcx,[rbx+1B0]
       call      qword ptr [7FFE3A866F10]; DotNetTips.Spargine.Extensions.NumericExtensions.FormatTime(Int64)
       mov       [rsp+28],rax
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+28]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,30
       pop       rbx
       ret
; Total bytes of code 66
```
```assembly
; DotNetTips.Spargine.Extensions.NumericExtensions.FormatTime(Int64)
; 		if (milliseconds < 1000)
; 		^^^^^^^^^^^^^^^^^^^^^^^^
; 			return $"{milliseconds} millisecond{(milliseconds == 1 ? string.Empty : "s")}";
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		var timeSpan = TimeSpan.FromMilliseconds(milliseconds);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		var stringBuilderPool = _stringBuilderPool.Value;
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		var sb = stringBuilderPool.Get();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			if (timeSpan.Hours > 0)
; 			^^^^^^^^^^^^^^^^^^^^^^^
; 				_ = sb.Append(timeSpan.Hours).Append(timeSpan.Hours == 1 ? " hour" : " hours");
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			if (timeSpan.Minutes > 0)
; 			^^^^^^^^^^^^^^^^^^^^^^^^^
; 				if (sb.Length > 0)
; 				^^^^^^^^^^^^^^^^^^
; 				{ _ = sb.Append(ControlChars.Space); }
; 				  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				_ = sb.Append(timeSpan.Minutes).Append(timeSpan.Minutes == 1 ? " minute" : " minutes");
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			if (timeSpan.Seconds > 0 || sb.Length == 0)
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				if (sb.Length > 0)
; 				^^^^^^^^^^^^^^^^^^
; 				{ _ = sb.Append(ControlChars.Space); }
; 				  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				_ = sb.Append(timeSpan.Seconds).Append(timeSpan.Seconds == 1 ? " second" : " seconds");
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			return sb.ToString();
; 			^^^^^^^^^^^^^^^^^^^^^
; 	}
; 	^
; 			stringBuilderPool.Return(sb.Clear());
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		}
; 		^
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0D0
       lea       rbp,[rsp+100]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-0D0],ymm4
       vmovdqu   ymmword ptr [rbp-0B0],ymm4
       vmovdqu   ymmword ptr [rbp-90],ymm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqu   ymmword ptr [rbp-50],ymm4
       mov       rbx,rcx
       cmp       rbx,3E8
       jl        near ptr M01_L55
       mov       rcx,346DC5D638865
       cmp       rbx,rcx
       jg        near ptr M01_L59
       imul      rbx,2710
       mov       rcx,27516C01DE0
       mov       rcx,[rcx]
       cmp       qword ptr [rcx+8],0
       jne       near ptr M01_L60
       mov       rsi,[rcx+18]
M01_L00:
       mov       [rbp-0C0],rsi
       mov       rcx,offset MT_Microsoft.Extensions.ObjectPool.DefaultObjectPool<System.Text.StringBuilder>
       cmp       [rsi],rcx
       jne       near ptr M01_L64
       mov       rcx,[rsi+20]
       mov       [rbp-60],rcx
       cmp       qword ptr [rbp-60],0
       je        near ptr M01_L62
       lea       rcx,[rsi+20]
       mov       r8,[rbp-60]
       test      rcx,rcx
       je        near ptr M01_L61
       xor       edx,edx
       call      00007FFE99E657D0
       cmp       rax,[rbp-60]
       jne       near ptr M01_L62
M01_L01:
       mov       rsi,[rbp-60]
M01_L02:
       xor       ecx,ecx
       mov       [rbp-60],rcx
M01_L03:
       mov       [rbp-0C8],rsi
       mov       rdx,3D157FAB34C210B5
       mov       rax,rdx
       imul      rbx
       mov       rdi,rdx
       shr       rdi,3F
       sar       rdx,21
       add       rdi,rdx
       mov       rdx,2AAAAAAAAAAAAAAB
       mov       rax,rdx
       imul      rdi
       mov       rcx,rdx
       shr       rcx,3F
       sar       rdx,2
       add       rcx,rdx
       lea       rcx,[rcx+rcx*2]
       shl       rcx,3
       sub       rdi,rcx
       test      edi,edi
       jle       near ptr M01_L14
       mov       ecx,edi
       mov       rax,[rsi+8]
       mov       rdx,rax
       mov       r8d,[rsi+18]
       mov       r10d,r8d
       mov       eax,[rax+8]
       sub       eax,r8d
       mov       r8d,r10d
       mov       r9d,eax
       add       r8,r9
       mov       r9d,[rdx+8]
       cmp       r8,r9
       ja        near ptr M01_L48
       mov       r8d,r10d
       lea       rdx,[rdx+r8*2+10]
       mov       r8d,ecx
       or        r8d,1
       lzcnt     r8d,r8d
       xor       r8d,1F
       mov       r10d,ecx
       mov       r9,7FFE8CBFC408
       add       r10,[r9+r8*8]
       sar       r10,20
       cmp       r10d,eax
       jle       short M01_L04
       xor       r10d,r10d
       mov       [rbp-68],r10d
       jmp       near ptr M01_L08
M01_L04:
       mov       [rbp-68],r10d
       mov       [rbp-70],rdx
       movsxd    rax,r10d
       lea       rax,[rdx+rax*2]
       mov       edx,ecx
       cmp       edx,0A
       jb        near ptr M01_L10
       cmp       ecx,64
       jb        short M01_L06
       mov       rsi,2B5ABC51234
M01_L05:
       add       rax,0FFFFFFFFFFFFFFFC
       mov       r8d,edx
       imul      r8,51EB851F
       shr       r8,25
       imul      r10d,r8d,64
       sub       edx,r10d
       mov       r10,rsi
       shl       edx,2
       mov       edx,[r10+rdx]
       mov       [rax],edx
       cmp       r8d,64
       mov       edx,r8d
       jae       short M01_L05
M01_L06:
       cmp       edx,0A
       jb        near ptr M01_L10
       add       rax,0FFFFFFFFFFFFFFFC
       mov       rsi,2B5ABC51234
       shl       edx,2
       mov       edx,[rsi+rdx]
       mov       [rax],edx
M01_L07:
       xor       eax,eax
       mov       [rbp-70],rax
       mov       r10d,1
M01_L08:
       xor       eax,eax
       mov       [rbp-70],rax
       test      r10d,r10d
       je        near ptr M01_L42
       mov       ecx,[rbp-68]
       mov       rsi,[rbp-0C8]
       add       [rsi+18],ecx
       mov       r14,rsi
M01_L09:
       mov       rcx,2B5ABC61478
       mov       rdx,2B5ABC61450
       cmp       edi,1
       cmovne    rcx,rdx
       cmp       [r14],r14b
       lea       rdx,[rcx+0C]
       mov       edi,[rcx+8]
       test      edi,edi
       je        short M01_L14
       mov       r15,[r14+8]
       mov       r13d,[r14+18]
       lea       ecx,[rdi+r13]
       cmp       ecx,[r15+8]
       ja        short M01_L11
       movsxd    r8,r13d
       lea       rcx,[r15+r8*2+10]
       cmp       edi,2
       jg        short M01_L12
       movzx     eax,word ptr [rdx]
       mov       [rcx],ax
       cmp       edi,2
       jne       short M01_L13
       movzx     eax,word ptr [rdx+2]
       mov       [rcx+2],ax
       jmp       short M01_L13
M01_L10:
       add       edx,30
       mov       [rax-2],dx
       jmp       near ptr M01_L07
M01_L11:
       mov       rcx,r14
       mov       r8d,edi
       call      qword ptr [7FFE3A3AF1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       jmp       short M01_L14
M01_L12:
       mov       r8d,edi
       add       r8,r8
       call      qword ptr [7FFE3A235818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M01_L13:
       add       edi,r13d
       mov       [r14+18],edi
M01_L14:
       mov       rdx,1CA213D840BAF7D5
       mov       rax,rdx
       imul      rbx
       mov       rdi,rdx
       shr       rdi,3F
       sar       rdx,1A
       add       rdi,rdx
       mov       rdx,8888888888888889
       mov       rax,rdx
       imul      rdi
       add       rdx,rdi
       mov       rcx,rdx
       shr       rcx,3F
       sar       rdx,5
       add       rcx,rdx
       imul      rcx,3C
       sub       rdi,rcx
       test      edi,edi
       jle       near ptr M01_L26
       mov       rsi,[rbp-0C8]
       mov       ecx,[rsi+1C]
       mov       edx,[rsi+18]
       add       ecx,edx
       test      ecx,ecx
       jle       short M01_L15
       mov       ecx,edx
       mov       rax,[rsi+8]
       cmp       [rax+8],ecx
       jbe       near ptr M01_L43
       mov       word ptr [rax+rcx*2+10],20
       inc       edx
       mov       [rsi+18],edx
M01_L15:
       mov       ecx,edi
       mov       rax,[rsi+8]
       mov       rdx,rax
       mov       r8d,[rsi+18]
       mov       r10d,r8d
       mov       eax,[rax+8]
       sub       eax,r8d
       mov       r8d,r10d
       mov       r9d,eax
       add       r8,r9
       mov       r9d,[rdx+8]
       cmp       r8,r9
       ja        near ptr M01_L48
       mov       r8d,r10d
       lea       rdx,[rdx+r8*2+10]
       mov       r8d,ecx
       or        r8d,1
       lzcnt     r8d,r8d
       xor       r8d,1F
       mov       r10d,ecx
       mov       r9,7FFE8CBFC408
       add       r10,[r9+r8*8]
       sar       r10,20
       cmp       r10d,eax
       jle       short M01_L16
       xor       r10d,r10d
       mov       [rbp-78],r10d
       jmp       near ptr M01_L20
M01_L16:
       mov       [rbp-78],r10d
       mov       [rbp-80],rdx
       movsxd    rax,r10d
       lea       rax,[rdx+rax*2]
       mov       edx,ecx
       cmp       ecx,0A
       jb        near ptr M01_L22
       cmp       ecx,64
       jb        short M01_L18
       mov       r8,2B5ABC51234
M01_L17:
       add       rax,0FFFFFFFFFFFFFFFC
       mov       r10d,edx
       imul      r10,51EB851F
       shr       r10,25
       imul      r9d,r10d,64
       sub       edx,r9d
       mov       r9,r8
       shl       edx,2
       mov       edx,[r9+rdx]
       mov       [rax],edx
       cmp       r10d,64
       mov       edx,r10d
       jae       short M01_L17
M01_L18:
       cmp       edx,0A
       jb        near ptr M01_L22
       add       rax,0FFFFFFFFFFFFFFFC
       mov       r8,2B5ABC51234
       shl       edx,2
       mov       edx,[r8+rdx]
       mov       [rax],edx
M01_L19:
       xor       eax,eax
       mov       [rbp-80],rax
       mov       r10d,1
M01_L20:
       xor       eax,eax
       mov       [rbp-80],rax
       test      r10d,r10d
       je        near ptr M01_L44
       mov       ecx,[rbp-78]
       add       [rsi+18],ecx
       mov       r14,rsi
M01_L21:
       mov       rcx,2B5ABC614C0
       mov       rdx,2B5ABC61498
       cmp       edi,1
       cmovne    rcx,rdx
       cmp       [r14],r14b
       lea       rdx,[rcx+0C]
       mov       edi,[rcx+8]
       test      edi,edi
       je        short M01_L26
       mov       r15,[r14+8]
       mov       r13d,[r14+18]
       lea       ecx,[rdi+r13]
       cmp       ecx,[r15+8]
       ja        short M01_L23
       movsxd    r8,r13d
       lea       rcx,[r15+r8*2+10]
       cmp       edi,2
       jg        short M01_L24
       movzx     eax,word ptr [rdx]
       mov       [rcx],ax
       cmp       edi,2
       jne       short M01_L25
       movzx     eax,word ptr [rdx+2]
       mov       [rcx+2],ax
       jmp       short M01_L25
M01_L22:
       add       edx,30
       mov       [rax-2],dx
       jmp       near ptr M01_L19
M01_L23:
       mov       rcx,r14
       mov       r8d,edi
       call      qword ptr [7FFE3A3AF1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       jmp       short M01_L26
M01_L24:
       mov       r8d,edi
       add       r8,r8
       call      qword ptr [7FFE3A235818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M01_L25:
       add       edi,r13d
       mov       [r14+18],edi
M01_L26:
       mov       rdx,0D6BF94D5E57A42BD
       mov       rax,rdx
       imul      rbx
       add       rbx,rdx
       mov       rdi,rbx
       shr       rdi,3F
       sar       rbx,17
       add       rbx,rdi
       mov       rdx,8888888888888889
       mov       rax,rdx
       imul      rbx
       add       rdx,rbx
       mov       rcx,rdx
       shr       rcx,3F
       sar       rdx,5
       add       rcx,rdx
       imul      rcx,3C
       sub       rbx,rcx
       test      ebx,ebx
       jle       near ptr M01_L45
M01_L27:
       mov       rsi,[rbp-0C8]
       mov       ecx,[rsi+1C]
       mov       edx,[rsi+18]
       add       ecx,edx
       test      ecx,ecx
       jle       short M01_L28
       mov       ecx,edx
       mov       rax,[rsi+8]
       cmp       [rax+8],ecx
       jbe       near ptr M01_L46
       cmp       ecx,[rax+8]
       jae       near ptr M01_L52
       mov       word ptr [rax+rcx*2+10],20
       lea       ecx,[rdx+1]
       mov       [rsi+18],ecx
M01_L28:
       mov       eax,ebx
       mov       [rbp-84],eax
       mov       rax,[rsi+8]
       mov       rcx,rax
       mov       edx,[rsi+18]
       mov       r8d,edx
       mov       edi,[rax+8]
       sub       edi,edx
       test      rcx,rcx
       je        near ptr M01_L47
       mov       eax,r8d
       mov       edx,edi
       add       rax,rdx
       mov       edx,[rcx+8]
       cmp       rax,rdx
       ja        near ptr M01_L48
       lea       r14,[rcx+r8*2+10]
M01_L29:
       mov       r15d,[rbp-84]
       test      r15d,r15d
       jl        near ptr M01_L49
       mov       eax,r15d
       or        eax,1
       lzcnt     eax,eax
       xor       eax,1F
       mov       ecx,r15d
       mov       rdx,7FFE8CBFC408
       add       rcx,[rdx+rax*8]
       sar       rcx,20
       cmp       ecx,edi
       jle       short M01_L30
       xor       ecx,ecx
       mov       [rbp-90],ecx
       jmp       near ptr M01_L34
M01_L30:
       mov       [rbp-90],ecx
       mov       [rbp-98],r14
       movsxd    rax,ecx
       lea       rax,[r14+rax*2]
       cmp       r15d,0A
       jb        near ptr M01_L37
       cmp       r15d,64
       jb        short M01_L32
       mov       r8,2B5ABC51234
M01_L31:
       add       rax,0FFFFFFFFFFFFFFFC
       mov       ecx,r15d
       imul      rcx,51EB851F
       shr       rcx,25
       imul      edx,ecx,64
       sub       r15d,edx
       mov       rdx,r8
       shl       r15d,2
       mov       r10d,r15d
       mov       edx,[rdx+r10]
       mov       [rax],edx
       cmp       ecx,64
       mov       r15d,ecx
       jae       short M01_L31
M01_L32:
       cmp       r15d,0A
       jb        near ptr M01_L37
       add       rax,0FFFFFFFFFFFFFFFC
       mov       r8,2B5ABC51234
       mov       rcx,r8
       lea       edx,[r15*4]
       mov       ecx,[rcx+rdx]
       mov       [rax],ecx
M01_L33:
       xor       eax,eax
       mov       [rbp-98],rax
       mov       ecx,1
M01_L34:
       xor       eax,eax
       mov       [rbp-98],rax
M01_L35:
       test      ecx,ecx
       je        near ptr M01_L53
       mov       ecx,[rbp-90]
       add       [rsi+18],ecx
       mov       rdi,rsi
M01_L36:
       mov       rcx,2B5ABC61510
       mov       rdx,2B5ABC614E8
       cmp       ebx,1
       cmovne    rcx,rdx
       cmp       [rdi],dil
       lea       rdx,[rcx+0C]
       mov       ebx,[rcx+8]
       test      ebx,ebx
       je        short M01_L41
       mov       r14,[rdi+8]
       mov       r15d,[rdi+18]
       lea       ecx,[r15+rbx]
       cmp       ecx,[r14+8]
       ja        short M01_L38
       movsxd    r8,r15d
       lea       rcx,[r14+r8*2+10]
       cmp       ebx,2
       jg        short M01_L39
       movzx     eax,word ptr [rdx]
       mov       [rcx],ax
       cmp       ebx,2
       jne       short M01_L40
       movzx     eax,word ptr [rdx+2]
       mov       [rcx+2],ax
       jmp       short M01_L40
M01_L37:
       lea       ecx,[r15+30]
       mov       [rax-2],cx
       jmp       near ptr M01_L33
M01_L38:
       mov       rcx,rdi
       mov       r8d,ebx
       call      qword ptr [7FFE3A3AF1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       jmp       short M01_L41
M01_L39:
       mov       r8d,ebx
       add       r8,r8
       call      qword ptr [7FFE3A235818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M01_L40:
       add       ebx,r15d
       mov       [rdi+18],ebx
M01_L41:
       mov       rcx,rsi
       call      qword ptr [7FFE3A422200]; System.Text.StringBuilder.ToString()
       mov       [rbp-0D0],rax
       jmp       near ptr M01_L54
M01_L42:
       mov       rsi,[rbp-0C8]
       call      qword ptr [7FFE3A3AF210]; System.Number.Int32ToDecStr(Int32)
       mov       rdx,rax
       mov       rcx,rsi
       call      qword ptr [7FFE3A3AF228]; System.Text.StringBuilder.Append(System.String)
       mov       r14,rax
       jmp       near ptr M01_L09
M01_L43:
       mov       rcx,rsi
       mov       edx,20
       call      qword ptr [7FFE3A3AF3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       jmp       near ptr M01_L15
M01_L44:
       call      qword ptr [7FFE3A3AF210]; System.Number.Int32ToDecStr(Int32)
       mov       rdx,rax
       mov       rcx,rsi
       call      qword ptr [7FFE3A3AF228]; System.Text.StringBuilder.Append(System.String)
       mov       r14,rax
       jmp       near ptr M01_L21
M01_L45:
       mov       rsi,[rbp-0C8]
       mov       ecx,[rsi+1C]
       mov       edx,[rsi+18]
       add       edx,ecx
       jne       short M01_L41
       jmp       near ptr M01_L27
M01_L46:
       mov       rcx,rsi
       mov       edx,20
       call      qword ptr [7FFE3A3AF3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       jmp       near ptr M01_L28
M01_L47:
       or        r8d,edi
       jne       short M01_L48
       xor       r14d,r14d
       xor       edi,edi
       jmp       near ptr M01_L29
M01_L48:
       mov       rsi,[rbp-0C8]
       call      qword ptr [7FFE3A3A7198]
       int       3
M01_L49:
       call      qword ptr [7FFE3A455DD0]; System.Globalization.NumberFormatInfo.get_CurrentInfo()
       mov       r8,[rax+28]
       test      r8,r8
       jne       short M01_L50
       xor       r9d,r9d
       xor       ecx,ecx
       jmp       short M01_L51
M01_L50:
       lea       r9,[r8+0C]
       mov       ecx,[r8+8]
M01_L51:
       mov       [rbp-0A8],r9
       mov       [rbp-0A0],ecx
       mov       [rbp-0B8],r14
       mov       [rbp-0B0],edi
       lea       r8,[rbp-90]
       mov       [rsp+20],r8
       lea       r8,[rbp-0A8]
       lea       r9,[rbp-0B8]
       mov       ecx,r15d
       mov       edx,0FFFFFFFF
       call      qword ptr [7FFE3A86F9D8]
       mov       ecx,eax
       jmp       near ptr M01_L35
M01_L52:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L53:
       mov       ecx,[rbp-84]
       call      qword ptr [7FFE3A3AF210]; System.Number.Int32ToDecStr(Int32)
       mov       rdx,rax
       mov       rcx,rsi
       call      qword ptr [7FFE3A3AF228]; System.Text.StringBuilder.Append(System.String)
       mov       rdi,rax
       jmp       near ptr M01_L36
M01_L54:
       call      M01_L65
       nop
       mov       rax,[rbp-0D0]
       add       rsp,0D0
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L55:
       lea       rcx,[rbp-58]
       mov       edx,0C
       mov       r8d,2
       call      qword ptr [7FFE3A454E70]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler..ctor(Int32, Int32)
       lea       rcx,[rbp-58]
       mov       rdx,rbx
       call      qword ptr [7FFE3A864978]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.Int64, System.Private.CoreLib]](Int64)
       mov       ecx,[rbp-48]
       cmp       ecx,[rbp-38]
       jbe       short M01_L56
       call      qword ptr [7FFE3A3A7198]
       int       3
M01_L56:
       mov       rdx,[rbp-40]
       mov       eax,ecx
       lea       rdx,[rdx+rax*2]
       mov       eax,[rbp-38]
       sub       eax,ecx
       cmp       eax,0C
       jb        short M01_L57
       vmovups   xmm0,[7FFE3A2D51A0]
       vmovups   [rdx],xmm0
       mov       rcx,64006E006F0063
       mov       [rdx+10],rcx
       mov       ecx,[rbp-48]
       add       ecx,0C
       mov       [rbp-48],ecx
       jmp       short M01_L58
M01_L57:
       lea       rcx,[rbp-58]
       mov       rdx,2B5ABC61420
       call      qword ptr [7FFE3A8649F0]
M01_L58:
       mov       rdx,2B5ABC50008
       mov       rcx,2B5ABC5B588
       cmp       rbx,1
       cmovne    rdx,rcx
       lea       rcx,[rbp-58]
       call      qword ptr [7FFE3A45E430]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted(System.String)
       lea       rcx,[rbp-58]
       call      qword ptr [7FFE3A454EA0]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.ToStringAndClear()
       nop
       add       rsp,0D0
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L59:
       call      qword ptr [7FFE3A86FEA0]
       int       3
M01_L60:
       call      qword ptr [7FFE3A5C40D8]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       mov       rsi,rax
       jmp       near ptr M01_L00
M01_L61:
       call      qword ptr [7FFE3A86FD50]
       int       3
M01_L62:
       mov       rcx,[rsi+18]
       lea       rdx,[rbp-60]
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A7EE400]; System.Collections.Concurrent.ConcurrentQueue`1[[System.__Canon, System.Private.CoreLib]].TryDequeue(System.__Canon ByRef)
       test      eax,eax
       je        short M01_L63
       add       rsi,2C
       lock dec  dword ptr [rsi]
       jmp       near ptr M01_L01
M01_L63:
       mov       rax,[rsi+8]
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       rsi,rax
       jmp       near ptr M01_L02
M01_L64:
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       mov       rsi,rax
       jmp       near ptr M01_L03
M01_L65:
       sub       rsp,28
       mov       rsi,[rbp-0C8]
       cmp       dword ptr [rsi+20],0
       jge       short M01_L66
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       ecx,3AD
       mov       rdx,7FFE3A174000
       call      qword ptr [7FFE3A457798]
       mov       rbx,rax
       call      qword ptr [7FFE3A86FDE0]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFE3A45DA70]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M01_L66:
       cmp       qword ptr [rsi+10],0
       jne       short M01_L67
       xor       eax,eax
       mov       [rsi+18],rax
       jmp       near ptr M01_L77
M01_L67:
       mov       eax,[rsi+1C]
       add       eax,[rsi+18]
       mov       ebx,eax
       neg       ebx
       test      ebx,ebx
       jle       short M01_L69
       mov       rdx,[rsi+8]
       mov       ecx,[rsi+18]
       mov       r8d,ecx
       mov       eax,ebx
       add       r8,rax
       mov       eax,[rdx+8]
       cmp       r8,rax
       ja        short M01_L68
       mov       ecx,ecx
       lea       rcx,[rdx+rcx*2+10]
       mov       edx,ebx
       xor       r8d,r8d
       call      qword ptr [7FFE3A67C0D8]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       add       [rsi+18],ebx
       jmp       near ptr M01_L77
M01_L68:
       mov       rcx,rsi
       mov       r8d,ebx
       xor       edx,edx
       call      qword ptr [7FFE3A8F46A8]
       jmp       near ptr M01_L77
M01_L69:
       mov       rbx,rsi
       cmp       dword ptr [rsi+1C],0
       jle       short M01_L71
M01_L70:
       mov       rbx,[rbx+10]
       cmp       dword ptr [rbx+1C],0
       jg        short M01_L70
M01_L71:
       cmp       rbx,rsi
       je        near ptr M01_L76
       mov       rdx,[rsi+8]
       mov       ecx,[rdx+8]
       add       ecx,[rsi+1C]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       r8d,66666667
       mov       eax,r8d
       imul      edx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       edx,eax
       mov       rax,[rsi+8]
       mov       eax,[rax+8]
       cmp       edx,eax
       cmovl     edx,eax
       cmp       ecx,edx
       cmovg     ecx,edx
       sub       ecx,[rbx+1C]
       mov       rdx,[rbx+8]
       cmp       [rdx+8],ecx
       jge       short M01_L74
       cmp       ecx,400
       jge       short M01_L72
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rdi,rax
       jmp       short M01_L73
M01_L72:
       xor       edx,edx
       call      qword ptr [7FFE3A7E7480]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rdi,rax
M01_L73:
       mov       rcx,[rbx+8]
       mov       r8d,[rbx+18]
       mov       rdx,rdi
       call      qword ptr [7FFE3A3A5050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[rsi+8]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M01_L75
M01_L74:
       lea       rcx,[rsi+8]
       call      CORINFO_HELP_ASSIGN_REF
M01_L75:
       mov       rdx,[rbx+10]
       lea       rcx,[rsi+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       edx,[rbx+1C]
       mov       [rsi+1C],edx
M01_L76:
       mov       edx,[rbx+1C]
       neg       edx
       mov       [rsi+18],edx
M01_L77:
       mov       rbx,rsi
       mov       rax,offset MT_Microsoft.Extensions.ObjectPool.DefaultObjectPool<System.Text.StringBuilder>
       mov       rcx,[rbp-0C0]
       cmp       [rcx],rax
       jne       near ptr M01_L94
       mov       rsi,rcx
       mov       rdi,[rsi+10]
       mov       rax,offset Microsoft.Extensions.ObjectPool.StringBuilderPooledObjectPolicy.Return(System.Text.StringBuilder)
       cmp       [rdi+18],rax
       jne       near ptr M01_L89
       mov       rax,[rbx+8]
       mov       eax,[rax+8]
       add       eax,[rbx+1C]
       mov       rdx,[rdi+8]
       cmp       eax,[rdx+0C]
       jg        near ptr M01_L95
       cmp       dword ptr [rbx+20],0
       jge       short M01_L78
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFE3A174000
       call      qword ptr [7FFE3A457798]
       mov       rsi,rax
       call      qword ptr [7FFE3A86FDE0]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFE3A45DA70]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M01_L78:
       cmp       qword ptr [rbx+10],0
       jne       short M01_L79
       xor       ecx,ecx
       mov       [rbx+18],rcx
       jmp       near ptr M01_L90
M01_L79:
       mov       eax,[rbx+1C]
       add       eax,[rbx+18]
       mov       edi,eax
       neg       edi
       test      edi,edi
       jle       short M01_L81
       mov       rdx,[rbx+8]
       mov       ecx,[rbx+18]
       mov       r8d,ecx
       mov       eax,edi
       add       r8,rax
       mov       eax,[rdx+8]
       cmp       r8,rax
       ja        short M01_L80
       mov       ecx,ecx
       lea       rcx,[rdx+rcx*2+10]
       mov       edx,edi
       xor       r8d,r8d
       call      qword ptr [7FFE3A67C0D8]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       add       [rbx+18],edi
       jmp       near ptr M01_L90
M01_L80:
       mov       rcx,rbx
       mov       r8d,edi
       xor       edx,edx
       call      qword ptr [7FFE3A8F46A8]
       jmp       near ptr M01_L90
M01_L81:
       mov       rdi,rbx
       cmp       dword ptr [rbx+1C],0
       jle       short M01_L83
M01_L82:
       mov       rdi,[rdi+10]
       cmp       dword ptr [rdi+1C],0
       jg        short M01_L82
M01_L83:
       cmp       rdi,rbx
       je        near ptr M01_L88
       mov       rdx,[rbx+8]
       mov       ecx,[rdx+8]
       add       ecx,[rbx+1C]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       r8d,66666667
       mov       eax,r8d
       imul      edx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       edx,eax
       mov       rax,[rbx+8]
       mov       eax,[rax+8]
       cmp       edx,eax
       cmovl     edx,eax
       cmp       ecx,edx
       cmovg     ecx,edx
       sub       ecx,[rdi+1C]
       mov       rdx,[rdi+8]
       cmp       [rdx+8],ecx
       jge       short M01_L86
       cmp       ecx,400
       jge       short M01_L84
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r14,rax
       jmp       short M01_L85
M01_L84:
       xor       edx,edx
       call      qword ptr [7FFE3A7E7480]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       r14,rax
M01_L85:
       mov       rcx,[rdi+8]
       mov       r8d,[rdi+18]
       mov       rdx,r14
       call      qword ptr [7FFE3A3A5050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[rbx+8]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M01_L87
M01_L86:
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
M01_L87:
       mov       rdx,[rdi+10]
       lea       rcx,[rbx+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       edx,[rdi+1C]
       mov       [rbx+1C],edx
M01_L88:
       mov       edx,[rdi+1C]
       neg       edx
       mov       [rbx+18],edx
       jmp       short M01_L90
M01_L89:
       mov       rdx,rbx
       mov       rcx,[rdi+8]
       call      qword ptr [rdi+18]
       test      eax,eax
       je        short M01_L95
M01_L90:
       cmp       qword ptr [rsi+20],0
       jne       short M01_L92
       lea       rcx,[rsi+20]
       test      rcx,rcx
       jne       short M01_L91
       call      qword ptr [7FFE3A86FD50]
       int       3
M01_L91:
       mov       rdx,rbx
       xor       r8d,r8d
       call      00007FFE99E657D0
       test      rax,rax
       je        short M01_L95
M01_L92:
       lea       rcx,[rsi+2C]
       mov       edx,1
       lock xadd [rcx],edx
       inc       edx
       cmp       edx,[rsi+28]
       jg        short M01_L93
       mov       rcx,[rsi+18]
       mov       rdx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A7EE598]
       jmp       short M01_L95
M01_L93:
       add       rsi,2C
       lock dec  dword ptr [rsi]
       jmp       short M01_L95
M01_L94:
       mov       rdx,rsi
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+28]
M01_L95:
       nop
       add       rsp,28
       ret
; Total bytes of code 3417
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.NumericExtensionsBenchmark.FormatTimeLongMilliseconds()
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       ecx,1F4
       call      qword ptr [7FFE3A866FE8]; DotNetTips.Spargine.Extensions.NumericExtensions.FormatTime(Int64)
       mov       [rsp+28],rax
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+28]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,30
       pop       rbx
       ret
; Total bytes of code 64
```
```assembly
; DotNetTips.Spargine.Extensions.NumericExtensions.FormatTime(Int64)
; 		if (milliseconds < 1000)
; 		^^^^^^^^^^^^^^^^^^^^^^^^
; 			return $"{milliseconds} millisecond{(milliseconds == 1 ? string.Empty : "s")}";
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		var timeSpan = TimeSpan.FromMilliseconds(milliseconds);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		var stringBuilderPool = _stringBuilderPool.Value;
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		var sb = stringBuilderPool.Get();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			if (timeSpan.Hours > 0)
; 			^^^^^^^^^^^^^^^^^^^^^^^
; 				_ = sb.Append(timeSpan.Hours).Append(timeSpan.Hours == 1 ? " hour" : " hours");
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			if (timeSpan.Minutes > 0)
; 			^^^^^^^^^^^^^^^^^^^^^^^^^
; 				if (sb.Length > 0)
; 				^^^^^^^^^^^^^^^^^^
; 				{ _ = sb.Append(ControlChars.Space); }
; 				  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				_ = sb.Append(timeSpan.Minutes).Append(timeSpan.Minutes == 1 ? " minute" : " minutes");
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			if (timeSpan.Seconds > 0 || sb.Length == 0)
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				if (sb.Length > 0)
; 				^^^^^^^^^^^^^^^^^^
; 				{ _ = sb.Append(ControlChars.Space); }
; 				  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				_ = sb.Append(timeSpan.Seconds).Append(timeSpan.Seconds == 1 ? " second" : " seconds");
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			return sb.ToString();
; 			^^^^^^^^^^^^^^^^^^^^^
; 	}
; 	^
; 			stringBuilderPool.Return(sb.Clear());
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		}
; 		^
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0A8
       lea       rbp,[rsp+0E0]
       xor       eax,eax
       mov       [rbp-98],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-90],ymm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       mov       [rbp-40],rax
       mov       rbx,rcx
       cmp       rbx,3E8
       jge       near ptr M01_L42
       xor       ecx,ecx
       mov       [rbp-68],rcx
       mov       rcx,2AE4E400C88
       mov       rsi,[rcx]
       mov       rcx,2AE4E400C90
       mov       rdi,[rcx]
       mov       rcx,gs:[58]
       mov       rcx,[rcx+30]
       cmp       dword ptr [rcx+238],3
       jle       near ptr M01_L15
       mov       rcx,[rcx+240]
       mov       rax,[rcx+18]
       test      rax,rax
       je        near ptr M01_L15
M01_L00:
       mov       rcx,[rax+10]
       test      rcx,rcx
       je        near ptr M01_L17
       mov       eax,[rcx+8]
       cmp       eax,4
       jle       near ptr M01_L17
       mov       r14,[rcx+50]
       test      r14,r14
       je        near ptr M01_L17
       xor       eax,eax
       mov       [rcx+50],rax
       cmp       byte ptr [rdi+9D],0
       jne       near ptr M01_L16
M01_L01:
       mov       [rbp-60],r14
       lea       rdx,[r14+10]
       mov       eax,[r14+8]
       mov       [rbp-50],rdx
       mov       [rbp-48],eax
       xor       edx,edx
       mov       [rbp-58],edx
       mov       byte ptr [rbp-54],0
       cmp       byte ptr [rbp-54],0
       jne       near ptr M01_L31
M01_L02:
       mov       edx,[rbp-58]
       mov       esi,[rbp-48]
       cmp       edx,esi
       ja        near ptr M01_L41
       mov       rax,[rbp-50]
       mov       ecx,edx
       lea       rdi,[rax+rcx*2]
       sub       esi,edx
       mov       rcx,[rbp-68]
       test      rbx,rbx
       jl        near ptr M01_L33
       mov       rdx,rbx
       or        rdx,1
       lzcnt     rdx,rdx
       xor       edx,3F
       mov       rcx,7FFE8CBF7080
       movzx     edx,byte ptr [rcx+rdx]
       mov       rax,7FFE8CBFCE68
       cmp       rbx,[rax+rdx*8]
       setb      al
       movzx     eax,al
       sub       edx,eax
       cmp       edx,esi
       jg        near ptr M01_L38
       mov       [rbp-70],edx
       mov       [rbp-78],rdi
       movsxd    rdx,edx
       lea       rax,[rdi+rdx*2]
       mov       rcx,rbx
       cmp       rbx,0A
       jb        short M01_L07
       cmp       rbx,64
       jb        short M01_L04
       mov       r8,2EEE32B1234
M01_L03:
       add       rax,0FFFFFFFFFFFFFFFC
       mov       r10,28F5C28F5C28F5C3
       mov       rdx,rcx
       shr       rdx,2
       mulx      rdx,rdx,r10
       shr       rdx,2
       imul      r10,rdx,64
       sub       rcx,r10
       mov       r10,r8
       shl       ecx,2
       mov       ecx,[r10+rcx]
       mov       [rax],ecx
       cmp       rdx,64
       jb        short M01_L05
       mov       rcx,rdx
       jmp       short M01_L03
M01_L04:
       mov       rdx,rcx
M01_L05:
       cmp       rdx,0A
       jb        short M01_L06
       add       rax,0FFFFFFFFFFFFFFFC
       mov       r8,2EEE32B1234
       shl       edx,2
       mov       ecx,edx
       mov       ecx,[r8+rcx]
       mov       [rax],ecx
       jmp       short M01_L08
M01_L06:
       mov       rcx,rdx
M01_L07:
       add       ecx,30
       mov       [rax-2],cx
M01_L08:
       xor       eax,eax
       mov       [rbp-78],rax
       mov       edi,1
M01_L09:
       xor       eax,eax
       mov       [rbp-78],rax
M01_L10:
       test      edi,edi
       je        near ptr M01_L32
       mov       ecx,[rbp-58]
       add       ecx,[rbp-70]
       mov       [rbp-58],ecx
M01_L11:
       mov       ecx,[rbp-58]
       mov       edx,[rbp-48]
       cmp       ecx,edx
       ja        near ptr M01_L41
       mov       rax,[rbp-50]
       mov       r8d,ecx
       lea       rax,[rax+r8*2]
       sub       edx,ecx
       cmp       edx,0C
       jb        near ptr M01_L39
       vmovups   xmm0,[7FFE3A2D29E0]
       vmovups   [rax],xmm0
       mov       rcx,64006E006F0063
       mov       [rax+10],rcx
       mov       ecx,[rbp-58]
       add       ecx,0C
       mov       [rbp-58],ecx
M01_L12:
       mov       rdx,2EEE32B0008
       mov       r8,2EEE32BB588
       cmp       rbx,1
       cmovne    rdx,r8
       cmp       byte ptr [rbp-54],0
       jne       near ptr M01_L40
       mov       r8d,[rbp-58]
       cmp       r8d,[rbp-48]
       ja        near ptr M01_L41
       mov       rcx,[rbp-50]
       mov       eax,r8d
       lea       rcx,[rcx+rax*2]
       mov       eax,[rbp-48]
       sub       eax,r8d
       mov       ebx,[rdx+8]
       cmp       ebx,eax
       ja        near ptr M01_L40
       mov       r8d,ebx
       add       r8,r8
       add       rdx,0C
       call      qword ptr [7FFE3A235818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       add       ebx,[rbp-58]
       mov       [rbp-58],ebx
M01_L13:
       mov       ecx,[rbp-58]
       cmp       ecx,[rbp-48]
       ja        near ptr M01_L41
       mov       rax,[rbp-50]
       mov       [rbp-88],rax
       mov       [rbp-80],ecx
       lea       rcx,[rbp-88]
       call      System.String.Ctor(System.ReadOnlySpan`1<Char>)
       mov       rbx,rax
       mov       rdx,[rbp-60]
       xor       ecx,ecx
       mov       [rbp-60],rcx
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-50],xmm0
       mov       [rbp-58],ecx
       test      rdx,rdx
       je        short M01_L14
       mov       rcx,2AE4E400C88
       mov       rcx,[rcx]
       xor       r8d,r8d
       call      qword ptr [7FFE3A4EFB50]; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
M01_L14:
       mov       rax,rbx
       add       rsp,0A8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L15:
       mov       ecx,3
       call      qword ptr [7FFE3A86F780]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       near ptr M01_L00
M01_L16:
       mov       rcx,r14
       call      qword ptr [7FFE3A67D7B8]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r15d,eax
       mov       r13d,[r14+8]
       mov       rcx,rsi
       call      qword ptr [7FFE3A67D7B8]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       dword ptr [rsp+20],4
       mov       edx,r15d
       mov       r8d,r13d
       mov       rcx,rdi
       call      qword ptr [7FFE3A86F798]
       jmp       near ptr M01_L01
M01_L17:
       mov       rcx,[rsi+10]
       cmp       dword ptr [rcx+8],4
       jle       near ptr M01_L29
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        near ptr M01_L28
       mov       r14,[rcx+8]
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      qword ptr [7FFE3A235740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       cmp       byte ptr [7FFE3A17B17C],0
       je        short M01_L18
       call      qword ptr [7FFE3A86F7B0]
       mov       r15d,eax
       jmp       short M01_L20
M01_L18:
       mov       ecx,9
       call      qword ptr [7FFE3A86F7C8]
       mov       r15d,[rax+10]
       mov       ecx,9
       call      qword ptr [7FFE3A86F7C8]
       lea       ecx,[r15-1]
       mov       [rax+10],ecx
       movzx     eax,r15w
       test      eax,eax
       jne       short M01_L19
       call      qword ptr [7FFE3A86F7E0]
       mov       r15d,eax
       jmp       short M01_L20
M01_L19:
       sar       r15d,10
M01_L20:
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      qword ptr [7FFE3A235740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       eax,r15d
       xor       edx,edx
       div       dword ptr [7FFE3A17B170]
       mov       r15d,edx
       xor       r13d,r13d
       jmp       short M01_L24
M01_L21:
       cmp       r15d,[r14+8]
       jae       near ptr M01_L49
       mov       ecx,r15d
       mov       r12,[r14+rcx*8+10]
       cmp       [r12],r12b
       xor       eax,eax
       mov       [rbp-0B0],rax
       mov       rcx,r12
       call      qword ptr [7FFE3A76E058]; System.Threading.Monitor.Enter(System.Object)
       mov       rcx,[r12+8]
       mov       eax,[r12+10]
       dec       eax
       cmp       [rcx+8],eax
       jbe       short M01_L22
       mov       edx,eax
       mov       rdx,[rcx+rdx*8+10]
       mov       [rbp-0B0],rdx
       mov       r8d,eax
       xor       r10d,r10d
       mov       [rcx+r8*8+10],r10
       mov       [r12+10],eax
M01_L22:
       mov       rcx,r12
       call      qword ptr [7FFE3A236820]; System.Threading.Monitor.Exit(System.Object)
       mov       r12,[rbp-0B0]
       test      r12,r12
       jne       short M01_L25
       inc       r15d
       cmp       [r14+8],r15d
       jne       short M01_L23
       xor       r15d,r15d
M01_L23:
       inc       r13d
M01_L24:
       cmp       [r14+8],r13d
       jg        near ptr M01_L21
       jmp       short M01_L26
M01_L25:
       mov       r14,r12
       jmp       short M01_L27
M01_L26:
       xor       r14d,r14d
M01_L27:
       test      r14,r14
       je        short M01_L28
       cmp       byte ptr [rdi+9D],0
       je        near ptr M01_L01
       mov       rcx,r14
       call      qword ptr [7FFE3A67D7B8]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r15d,eax
       mov       r13d,[r14+8]
       mov       rcx,rsi
       call      qword ptr [7FFE3A67D7B8]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       dword ptr [rsp+20],4
       mov       edx,r15d
       mov       r8d,r13d
       mov       rcx,rdi
       call      qword ptr [7FFE3A86F798]
       jmp       near ptr M01_L01
M01_L28:
       mov       edx,100
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r14,rax
       cmp       byte ptr [rdi+9D],0
       je        near ptr M01_L01
       jmp       short M01_L30
M01_L29:
       mov       ecx,100
       mov       rdx,2EEE32B6F28
       call      qword ptr [7FFE3A45DA40]; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
       jmp       short M01_L28
M01_L30:
       mov       rcx,r14
       call      qword ptr [7FFE3A67D7B8]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r15d,eax
       mov       rcx,rsi
       call      qword ptr [7FFE3A67D7B8]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       edx,r15d
       mov       r8d,100
       mov       rcx,rdi
       call      qword ptr [7FFE3A86F798]
       mov       rcx,rsi
       call      qword ptr [7FFE3A67D7B8]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       rcx,[rsi+10]
       mov       edx,1
       mov       r8d,2
       cmp       dword ptr [rcx+8],4
       cmovg     edx,r8d
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       [rsp+28],edx
       mov       rcx,rdi
       mov       edx,r15d
       mov       r8d,100
       call      qword ptr [7FFE3A86F7F8]
       jmp       near ptr M01_L01
M01_L31:
       lea       rcx,[rbp-68]
       mov       rdx,rbx
       xor       r8d,r8d
       call      qword ptr [7FFE3A86F810]
       jmp       near ptr M01_L11
M01_L32:
       lea       rcx,[rbp-68]
       call      qword ptr [7FFE3A7EF390]
       jmp       near ptr M01_L02
M01_L33:
       test      rcx,rcx
       je        short M01_L34
       call      qword ptr [7FFE3A7E56B0]; System.Globalization.NumberFormatInfo.<GetInstance>g__GetProviderNonNull|58_0(System.IFormatProvider)
       jmp       short M01_L35
M01_L34:
       call      qword ptr [7FFE3A455DD0]; System.Globalization.NumberFormatInfo.get_CurrentInfo()
M01_L35:
       mov       r8,[rax+28]
       test      r8,r8
       jne       short M01_L36
       xor       r9d,r9d
       xor       ecx,ecx
       jmp       short M01_L37
M01_L36:
       lea       r9,[r8+0C]
       mov       ecx,[r8+8]
M01_L37:
       mov       [rbp-88],r9
       mov       [rbp-80],ecx
       mov       [rbp-98],rdi
       mov       [rbp-90],esi
       lea       r8,[rbp-70]
       mov       [rsp+20],r8
       lea       r8,[rbp-88]
       lea       r9,[rbp-98]
       mov       rcx,rbx
       mov       edx,0FFFFFFFF
       call      qword ptr [7FFE3A86FFC0]
       mov       edi,eax
       jmp       near ptr M01_L10
M01_L38:
       xor       eax,eax
       mov       [rbp-70],eax
       xor       edi,edi
       jmp       near ptr M01_L09
M01_L39:
       lea       rcx,[rbp-68]
       mov       rdx,2EEE32C1420
       call      qword ptr [7FFE3A8649F0]
       jmp       near ptr M01_L12
M01_L40:
       lea       rcx,[rbp-68]
       call      qword ptr [7FFE3A86FA98]
       jmp       near ptr M01_L13
M01_L41:
       call      qword ptr [7FFE3A3A7198]
       int       3
M01_L42:
       mov       rcx,rbx
       call      qword ptr [7FFE3A766C70]; System.TimeSpan.FromMilliseconds(Int64)
       mov       [rbp-40],rax
       mov       rcx,offset MT_DotNetTips.Spargine.Extensions.NumericExtensions
       call      qword ptr [7FFE3A235728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,2AE4E401DE0
       mov       rcx,[rcx]
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A5C4078]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].get_Value()
       mov       [rbp-0A0],rax
       mov       rcx,[rbp-0A0]
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       mov       [rbp-0A8],rax
       lea       rcx,[rbp-40]
       call      qword ptr [7FFE3A867000]
       test      eax,eax
       jle       short M01_L43
       lea       rcx,[rbp-40]
       call      qword ptr [7FFE3A867000]
       mov       edx,eax
       mov       rcx,[rbp-0A8]
       cmp       [rcx],cl
       call      qword ptr [7FFE3A3AF198]; System.Text.StringBuilder.AppendSpanFormattable[[System.Int32, System.Private.CoreLib]](Int32)
       mov       rbx,rax
       lea       rcx,[rbp-40]
       call      qword ptr [7FFE3A867000]
       mov       rdx,2EEE32C1478
       mov       rcx,2EEE32C1450
       cmp       eax,1
       cmovne    rdx,rcx
       mov       rcx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3AF228]; System.Text.StringBuilder.Append(System.String)
M01_L43:
       lea       rcx,[rbp-40]
       call      qword ptr [7FFE3A867030]
       test      eax,eax
       jle       short M01_L45
       mov       rcx,[rbp-0A8]
       mov       edx,[rcx+1C]
       add       edx,[rcx+18]
       test      edx,edx
       jle       short M01_L44
       mov       edx,20
       call      qword ptr [7FFE3A3AF180]; System.Text.StringBuilder.Append(Char)
M01_L44:
       lea       rcx,[rbp-40]
       call      qword ptr [7FFE3A867030]
       mov       edx,eax
       mov       rcx,[rbp-0A8]
       call      qword ptr [7FFE3A3AF198]; System.Text.StringBuilder.AppendSpanFormattable[[System.Int32, System.Private.CoreLib]](Int32)
       mov       rbx,rax
       lea       rcx,[rbp-40]
       call      qword ptr [7FFE3A867030]
       mov       rdx,2EEE32C14C0
       mov       rcx,2EEE32C1498
       cmp       eax,1
       cmovne    rdx,rcx
       mov       rcx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3AF228]; System.Text.StringBuilder.Append(System.String)
M01_L45:
       lea       rcx,[rbp-40]
       call      qword ptr [7FFE3A867060]
       test      eax,eax
       jg        short M01_L46
       mov       rcx,[rbp-0A8]
       mov       edx,[rcx+1C]
       add       edx,[rcx+18]
       jne       short M01_L48
M01_L46:
       mov       rcx,[rbp-0A8]
       mov       edx,[rcx+1C]
       add       edx,[rcx+18]
       test      edx,edx
       jle       short M01_L47
       mov       edx,20
       call      qword ptr [7FFE3A3AF180]; System.Text.StringBuilder.Append(Char)
M01_L47:
       lea       rcx,[rbp-40]
       call      qword ptr [7FFE3A867060]
       mov       edx,eax
       mov       rcx,[rbp-0A8]
       call      qword ptr [7FFE3A3AF198]; System.Text.StringBuilder.AppendSpanFormattable[[System.Int32, System.Private.CoreLib]](Int32)
       mov       rbx,rax
       lea       rcx,[rbp-40]
       call      qword ptr [7FFE3A867060]
       mov       rdx,2EEE32C1510
       mov       rcx,2EEE32C14E8
       cmp       eax,1
       cmovne    rdx,rcx
       mov       rcx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3AF228]; System.Text.StringBuilder.Append(System.String)
       mov       rcx,[rbp-0A8]
M01_L48:
       call      qword ptr [7FFE3A422200]; System.Text.StringBuilder.ToString()
       mov       rbx,rax
       mov       rcx,[rbp-0A8]
       xor       edx,edx
       call      qword ptr [7FFE3A7EDB00]; System.Text.StringBuilder.set_Length(Int32)
       mov       rcx,[rbp-0A0]
       mov       rdx,[rbp-0A8]
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+28]
       mov       rax,rbx
       add       rsp,0A8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L49:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       sub       rsp,38
       mov       rcx,[rbp-0A8]
       cmp       [rcx],cl
       xor       edx,edx
       call      qword ptr [7FFE3A7EDB00]; System.Text.StringBuilder.set_Length(Int32)
       mov       rcx,[rbp-0A0]
       mov       rdx,[rbp-0A8]
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+28]
       nop
       add       rsp,38
       ret
; Total bytes of code 2206
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.NumericExtensionsBenchmark.TryParseInvariantDecimalInvalid()
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0C0
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       vmovdqu   ymmword ptr [rsp+90],ymm4
       xor       eax,eax
       mov       [rsp+0B0],rax
       mov       rax,0B788A2CF11E8
       mov       [rsp+0B8],rax
       mov       rbx,rcx
       mov       rsi,22963FA142C
       mov       rcx,1E8CF000100
       mov       rcx,[rcx]
       call      qword ptr [7FFE3A8056B0]; System.Globalization.NumberFormatInfo.<GetInstance>g__GetProviderNonNull|58_0(System.IFormatProvider)
       lea       rdx,[rsp+30]
       xor       ecx,ecx
       mov       [rsp+88],ecx
       mov       [rsp+8C],ecx
       mov       byte ptr [rsp+90],0
       mov       byte ptr [rsp+91],0
       mov       byte ptr [rsp+92],2
       mov       [rsp+98],rdx
       mov       dword ptr [rsp+0A0],1F
       cmp       dword ptr [rsp+0A0],0
       jbe       near ptr M00_L06
       mov       rdx,[rsp+98]
       mov       byte ptr [rdx],0
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rsp+0A8],xmm0
       mov       [rsp+78],rsi
       mov       rdi,rsi
       mov       [rsp+70],rdi
       mov       [rsp+20],rax
       mov       rdx,[rsp+70]
       add       rdx,0E
       lea       rcx,[rsp+70]
       lea       r9,[rsp+88]
       mov       r8d,6F
       call      qword ptr [7FFE3A887060]; System.Number.TryParseNumber[[System.Char, System.Private.CoreLib]](Char* ByRef, Char*, System.Globalization.NumberStyles, NumberBuffer ByRef, System.Globalization.NumberFormatInfo)
       test      eax,eax
       je        short M00_L01
       mov       rcx,[rsp+70]
       sub       rcx,rdi
       mov       rdx,rcx
       shr       rdx,3F
       add       rcx,rdx
       sar       rcx,1
       cmp       ecx,7
       jge       short M00_L00
       mov       [rsp+50],rsi
       mov       dword ptr [rsp+58],7
       lea       rcx,[rsp+50]
       mov       rdx,[rsp+70]
       sub       rdx,rdi
       mov       rax,rdx
       shr       rax,3F
       add       rdx,rax
       sar       rdx,1
       call      qword ptr [7FFE3A88F3C0]
       test      eax,eax
       je        short M00_L01
M00_L00:
       xor       ecx,ecx
       mov       [rsp+78],rcx
       mov       ecx,1
       jmp       short M00_L02
M00_L01:
       xor       ecx,ecx
M00_L02:
       xor       edx,edx
       mov       [rsp+78],rdx
       test      ecx,ecx
       je        short M00_L03
       lea       rcx,[rsp+88]
       lea       rdx,[rsp+0A8]
       call      qword ptr [7FFE3A88F498]
       xor       ecx,ecx
       mov       edx,2
       test      eax,eax
       cmove     ecx,edx
       jmp       short M00_L04
M00_L03:
       mov       ecx,1
M00_L04:
       test      ecx,ecx
       sete      cl
       movzx     ecx,cl
       mov       rax,[rbx+90]
       mov       [rax+4C],cl
       vmovups   xmm0,[rsp+0A8]
       vmovups   [rsp+60],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+60]
       call      qword ptr [7FFE3A8870F0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.Decimal, System.Private.CoreLib]](System.Decimal ByRef)
       mov       r8,0B788A2CF11E8
       cmp       [rsp+0B8],r8
       je        short M00_L05
       call      CORINFO_HELP_FAIL_FAST
M00_L05:
       nop
       add       rsp,0C0
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L06:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 498
```
```assembly
; System.Globalization.NumberFormatInfo.<GetInstance>g__GetProviderNonNull|58_0(System.IFormatProvider)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rax,offset MT_System.Globalization.CultureInfo
       cmp       [rbx],rax
       jne       short M01_L00
       mov       rax,[rbx+18]
       test      rax,rax
       je        short M01_L00
       add       rsp,20
       pop       rbx
       ret
M01_L00:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Globalization.NumberFormatInfo
       call      qword ptr [7FFE3A256850]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       jne       short M01_L01
       mov       rcx,rbx
       mov       r11,7FFE3A1A0880
       mov       rdx,22963F96A68
       call      qword ptr [r11]
       mov       rdx,rax
       mov       rcx,offset MT_System.Globalization.NumberFormatInfo
       call      qword ptr [7FFE3A256850]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       jne       short M01_L01
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFE3A475DD0]; System.Globalization.NumberFormatInfo.get_CurrentInfo()
M01_L01:
       add       rsp,20
       pop       rbx
       ret
; Total bytes of code 129
```
```assembly
; System.Number.TryParseNumber[[System.Char, System.Private.CoreLib]](Char* ByRef, Char*, System.Globalization.NumberStyles, NumberBuffer ByRef, System.Globalization.NumberFormatInfo)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,98
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+40],ymm4
       vmovdqa   xmmword ptr [rsp+60],xmm4
       mov       rbp,rcx
       mov       rsi,rdx
       mov       ebx,r8d
       mov       rdi,r9
       mov       r14,[rsp+100]
       xor       r15d,r15d
       xor       r13d,r13d
       xor       r12d,r12d
       cmp       [r14],r14b
       test      ebx,100
       jne       near ptr M02_L33
       mov       r8,[r14+30]
       test      r8,r8
       jne       near ptr M02_L26
       xor       eax,eax
M02_L00:
       mov       r8,[r14+38]
       test      r8,r8
       jne       near ptr M02_L27
       xor       r10d,r10d
       xor       r9d,r9d
M02_L01:
       xor       r8d,r8d
       mov       r11,[rbp]
       cmp       r11,rsi
       jae       near ptr M02_L40
       movzx     ecx,word ptr [r11]
M02_L02:
       cmp       ecx,20
       je        near ptr M02_L41
       lea       edx,[rcx-9]
       cmp       edx,4
       jbe       near ptr M02_L41
M02_L03:
       test      bl,4
       je        near ptr M02_L15
       test      r8b,1
       jne       near ptr M02_L15
       mov       rdx,[r14+20]
       test      rdx,rdx
       jne       near ptr M02_L28
       xor       edx,edx
       mov       [rsp+50],r9d
M02_L04:
       mov       r9,r11
       mov       [rsp+68],rdx
       cmp       word ptr [rdx],0
       je        short M02_L07
M02_L05:
       cmp       r9,rsi
       jae       near ptr M02_L29
       mov       [rsp+30],r10
       movzx     r10d,word ptr [r9]
       mov       [rsp+28],r15
M02_L06:
       movzx     r15d,word ptr [rdx]
       cmp       r10d,r15d
       je        near ptr M02_L43
       cmp       r15d,0A0
       je        near ptr M02_L42
       cmp       r15d,202F
       je        near ptr M02_L42
       mov       r10,[rsp+30]
       mov       r15,[rsp+28]
M02_L07:
       xor       r9d,r9d
       mov       [rsp+68],r9
M02_L08:
       xor       edx,edx
       mov       [rsp+68],rdx
       test      r9,r9
       jne       near ptr M02_L50
       mov       r9,[r14+28]
       test      r9,r9
       jne       near ptr M02_L30
       xor       edx,edx
M02_L09:
       mov       r9,r11
       mov       [rsp+60],rdx
       cmp       word ptr [rdx],0
       je        short M02_L12
M02_L10:
       cmp       r9,rsi
       jae       near ptr M02_L31
       mov       [rsp+30],r10
       movzx     r10d,word ptr [r9]
       mov       [rsp+28],r15
M02_L11:
       movzx     r15d,word ptr [rdx]
       cmp       r10d,r15d
       je        near ptr M02_L46
       cmp       r15d,0A0
       je        near ptr M02_L45
       cmp       r15d,202F
       je        near ptr M02_L45
       mov       r10,[rsp+30]
       mov       r15,[rsp+28]
M02_L12:
       xor       r9d,r9d
       mov       [rsp+60],r9
M02_L13:
       xor       edx,edx
       mov       [rsp+60],rdx
       test      r9,r9
       jne       short M02_L14
       cmp       byte ptr [r14+12E],0
       jne       near ptr M02_L48
M02_L14:
       test      r9,r9
       jne       near ptr M02_L49
       mov       r9d,[rsp+50]
M02_L15:
       mov       [rsp+84],ecx
       cmp       ecx,28
       je        near ptr M02_L51
M02_L16:
       test      r13d,r13d
       mov       [rsp+30],r10
       mov       [rsp+50],r9d
       jne       near ptr M02_L52
       mov       [rsp+28],r15
M02_L17:
       xor       edx,edx
       mov       [rsp+80],edx
       xor       r9d,r9d
       mov       [rsp+7C],r9d
       mov       r10d,[rdi+18]
       dec       r10d
       mov       [rsp+78],r10d
       xor       r15d,r15d
       mov       [rsp+74],r15d
M02_L18:
       mov       ecx,[rsp+84]
       lea       r15d,[rcx-30]
       cmp       r15d,9
       jbe       near ptr M02_L58
       test      bl,20
       je        short M02_L23
       test      r8b,10
       jne       short M02_L23
       mov       r15,r11
       mov       [rsp+58],rax
       mov       [rsp+38],rax
       mov       r10,rax
       cmp       word ptr [r10],0
       je        short M02_L21
M02_L19:
       cmp       r15,rsi
       jae       near ptr M02_L32
       movzx     edx,word ptr [r15]
       mov       [rsp+54],edx
M02_L20:
       movzx     edx,word ptr [r10]
       cmp       [rsp+54],edx
       je        near ptr M02_L69
       cmp       edx,0A0
       je        near ptr M02_L68
       cmp       edx,202F
       je        near ptr M02_L68
M02_L21:
       xor       r10d,r10d
       mov       [rsp+58],r10
M02_L22:
       xor       r15d,r15d
       mov       [rsp+58],r15
       test      r10,r10
       jne       near ptr M02_L74
       test      r12d,r12d
       jne       near ptr M02_L70
       mov       rax,[rsp+38]
M02_L23:
       test      bl,40
       je        short M02_L24
       test      r8b,4
       jne       near ptr M02_L76
M02_L24:
       xor       r15d,r15d
       mov       r9d,[rsp+7C]
       mov       [rdi],r9d
       lea       rdx,[rdi+10]
       cmp       r9d,[rdx+8]
       jae       near ptr M02_L144
       mov       rdx,[rdx]
       mov       [rsp+7C],r9d
       mov       eax,r9d
       mov       byte ptr [rdx+rax],0
       mov       [rsp+94],r8d
       test      r8b,4
       jne       near ptr M02_L87
M02_L25:
       mov       [rbp],r11
       xor       eax,eax
       add       rsp,98
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M02_L26:
       lea       rax,[r8+0C]
       mov       r8d,[r8+8]
       jmp       near ptr M02_L00
M02_L27:
       lea       r10,[r8+0C]
       mov       r9d,[r8+8]
       jmp       near ptr M02_L01
M02_L28:
       mov       [rsp+50],r9d
       lea       r9,[rdx+0C]
       mov       edx,[rdx+8]
       mov       rdx,r9
       jmp       near ptr M02_L04
M02_L29:
       mov       [rsp+30],r10
       xor       r10d,r10d
       mov       [rsp+28],r15
       jmp       near ptr M02_L06
M02_L30:
       lea       rdx,[r9+0C]
       mov       r9d,[r9+8]
       jmp       near ptr M02_L09
M02_L31:
       mov       [rsp+30],r10
       xor       r10d,r10d
       mov       [rsp+28],r15
       jmp       near ptr M02_L11
M02_L32:
       xor       edx,edx
       mov       [rsp+54],edx
       jmp       near ptr M02_L20
M02_L33:
       mov       rax,[r14+50]
       test      rax,rax
       jne       short M02_L34
       xor       r15d,r15d
       xor       r13d,r13d
       jmp       short M02_L35
M02_L34:
       lea       r15,[rax+0C]
       mov       r13d,[rax+8]
M02_L35:
       mov       [rsp+28],r15
       mov       r10,[r14+48]
       test      r10,r10
       jne       short M02_L36
       xor       eax,eax
       jmp       short M02_L37
M02_L36:
       lea       rax,[r10+0C]
       mov       r9d,[r10+8]
M02_L37:
       mov       [rsp+38],rax
       mov       r8,[r14+40]
       test      r8,r8
       jne       short M02_L38
       xor       r10d,r10d
       xor       r9d,r9d
       jmp       short M02_L39
M02_L38:
       lea       r10,[r8+0C]
       mov       r9d,[r8+8]
M02_L39:
       mov       [rsp+30],r10
       mov       [rsp+50],r9d
       mov       r9d,1
       mov       r12d,r9d
       mov       rax,[rsp+38]
       mov       r9d,[rsp+50]
       mov       r10,[rsp+30]
       mov       r15,[rsp+28]
       jmp       near ptr M02_L01
M02_L40:
       xor       ecx,ecx
       jmp       near ptr M02_L02
M02_L41:
       test      bl,1
       je        near ptr M02_L03
       test      r8b,1
       je        near ptr M02_L54
       test      r8b,20
       jne       near ptr M02_L54
       cmp       dword ptr [r14+118],2
       je        near ptr M02_L54
       jmp       near ptr M02_L03
M02_L42:
       cmp       r10d,20
       jne       short M02_L44
M02_L43:
       add       r9,2
       add       rdx,2
       cmp       word ptr [rdx],0
       mov       r10,[rsp+30]
       mov       r15,[rsp+28]
       jne       near ptr M02_L05
       jmp       near ptr M02_L08
M02_L44:
       mov       r10,[rsp+30]
       mov       r15,[rsp+28]
       jmp       near ptr M02_L07
M02_L45:
       cmp       r10d,20
       jne       short M02_L47
M02_L46:
       add       r9,2
       add       rdx,2
       cmp       word ptr [rdx],0
       mov       r10,[rsp+30]
       mov       r15,[rsp+28]
       jne       near ptr M02_L10
       jmp       near ptr M02_L13
M02_L47:
       mov       r10,[rsp+30]
       mov       r15,[rsp+28]
       jmp       near ptr M02_L12
M02_L48:
       cmp       r11,rsi
       jae       near ptr M02_L14
       cmp       word ptr [r11],2D
       jne       near ptr M02_L14
       lea       r9,[r11+2]
       jmp       near ptr M02_L14
M02_L49:
       mov       byte ptr [rdi+8],1
M02_L50:
       or        r8d,1
       jmp       near ptr M02_L53
M02_L51:
       test      bl,10
       je        near ptr M02_L16
       test      r8b,1
       jne       near ptr M02_L16
       or        r8d,3
       mov       [rsp+94],r8d
       mov       byte ptr [rdi+8],1
       mov       r8d,[rsp+94]
       jmp       near ptr M02_L54
M02_L52:
       mov       [rsp+94],r8d
       mov       [rsp+38],rax
       mov       [rsp+40],r15
       mov       [rsp+48],r13d
       lea       r8,[rsp+40]
       mov       rdx,rsi
       mov       [rsp+88],r11
       mov       rcx,r11
       call      qword ptr [7FFE3A887078]; System.Number.MatchChars[[System.Char, System.Private.CoreLib]](Char*, Char*, System.ReadOnlySpan`1<Char>)
       mov       r9,rax
       test      r9,r9
       mov       [rsp+28],r15
       mov       r11,[rsp+88]
       je        short M02_L55
       mov       r13d,[rsp+94]
       or        r13d,20
       xor       r15d,r15d
       mov       [rsp+28],r15
       xor       r8d,r8d
       xor       eax,eax
       mov       r8d,r13d
       mov       r13d,eax
       mov       rax,[rsp+38]
       mov       r10,[rsp+30]
       mov       r15,[rsp+28]
M02_L53:
       lea       r11,[r9-2]
       mov       r9,r11
       mov       r9d,[rsp+50]
M02_L54:
       add       r11,2
       cmp       r11,rsi
       jb        short M02_L56
       xor       ecx,ecx
       jmp       short M02_L57
M02_L55:
       mov       rax,[rsp+38]
       mov       r8d,[rsp+94]
       jmp       near ptr M02_L17
M02_L56:
       movzx     ecx,word ptr [r11]
M02_L57:
       jmp       near ptr M02_L02
M02_L58:
       or        r8d,4
       mov       ecx,[rsp+84]
       cmp       ecx,30
       jne       short M02_L59
       test      r8b,8
       je        near ptr M02_L66
M02_L59:
       mov       edx,[rsp+80]
       mov       r10d,[rsp+78]
       cmp       edx,r10d
       jge       short M02_L61
       lea       rdx,[rdi+10]
       mov       r15d,[rsp+80]
       cmp       r15d,[rdx+8]
       jae       near ptr M02_L144
       mov       rdx,[rdx]
       mov       [rsp+80],r15d
       mov       [rdx+r15],cl
       cmp       ecx,30
       jne       short M02_L60
       cmp       byte ptr [rdi+0A],1
       je        short M02_L62
M02_L60:
       mov       r15d,[rsp+80]
       lea       r9d,[r15+1]
       mov       [rsp+7C],r9d
       jmp       short M02_L62
M02_L61:
       cmp       ecx,30
       je        short M02_L62
       mov       byte ptr [rdi+9],1
M02_L62:
       test      r8b,10
       jne       short M02_L63
       lea       rdx,[rdi+4]
       inc       dword ptr [rdx]
M02_L63:
       mov       edx,[rsp+80]
       cmp       edx,r10d
       jge       short M02_L65
       cmp       ecx,30
       jne       short M02_L64
       mov       ecx,[rsp+74]
       inc       ecx
       mov       [rsp+74],ecx
       jmp       short M02_L65
M02_L64:
       xor       ecx,ecx
       mov       [rsp+74],ecx
M02_L65:
       inc       edx
       or        r8d,8
       jmp       near ptr M02_L84
M02_L66:
       test      r8b,10
       je        short M02_L67
       lea       rcx,[rdi+4]
       dec       dword ptr [rcx]
       mov       edx,[rsp+80]
       mov       r10d,[rsp+78]
       jmp       near ptr M02_L84
M02_L67:
       mov       edx,[rsp+80]
       mov       r10d,[rsp+78]
       jmp       near ptr M02_L84
M02_L68:
       cmp       dword ptr [rsp+54],20
       jne       near ptr M02_L21
M02_L69:
       add       r15,2
       add       r10,2
       cmp       word ptr [r10],0
       jne       near ptr M02_L19
       mov       r10,r15
       jmp       near ptr M02_L22
M02_L70:
       mov       [rsp+94],r8d
       test      r8b,20
       jne       short M02_L71
       mov       r10,[r14+30]
       test      r10,r10
       jne       short M02_L72
       xor       r15d,r15d
       xor       r10d,r10d
       jmp       short M02_L73
M02_L71:
       mov       rax,[rsp+38]
       mov       r8d,[rsp+94]
       jmp       near ptr M02_L23
M02_L72:
       lea       r15,[r10+0C]
       mov       r10d,[r10+8]
M02_L73:
       mov       [rsp+40],r15
       mov       [rsp+48],r10d
       lea       r8,[rsp+40]
       mov       rdx,rsi
       mov       [rsp+88],r11
       mov       rcx,r11
       call      qword ptr [7FFE3A887078]; System.Number.MatchChars[[System.Char, System.Private.CoreLib]](Char*, Char*, System.ReadOnlySpan`1<Char>)
       mov       r10,rax
       test      r10,r10
       mov       r8d,[rsp+94]
       mov       r11,[rsp+88]
       je        short M02_L75
M02_L74:
       or        r8d,10
       jmp       near ptr M02_L83
M02_L75:
       mov       rax,[rsp+38]
       jmp       near ptr M02_L23
M02_L76:
       mov       [rsp+94],r8d
       test      r8b,10
       mov       [rsp+38],rax
       jne       near ptr M02_L80
       mov       r15,[rsp+30]
       mov       [rsp+40],r15
       mov       edx,[rsp+50]
       mov       [rsp+48],edx
       lea       r8,[rsp+40]
       mov       rdx,rsi
       mov       [rsp+88],r11
       mov       rcx,r11
       call      qword ptr [7FFE3A887078]; System.Number.MatchChars[[System.Char, System.Private.CoreLib]](Char*, Char*, System.ReadOnlySpan`1<Char>)
       mov       r10,rax
       test      r10,r10
       jne       short M02_L79
       test      r12d,r12d
       je        short M02_L78
       test      byte ptr [rsp+94],20
       jne       short M02_L77
       mov       r8,[r14+38]
       test      r8,r8
       jne       short M02_L81
       xor       edx,edx
       xor       ecx,ecx
       jmp       short M02_L82
M02_L77:
       mov       r8d,[rsp+94]
       mov       r11,[rsp+88]
       jmp       near ptr M02_L24
M02_L78:
       mov       r8d,[rsp+94]
       mov       r11,[rsp+88]
       jmp       near ptr M02_L24
M02_L79:
       mov       r8d,[rsp+94]
       jmp       short M02_L83
M02_L80:
       mov       r8d,[rsp+94]
       jmp       near ptr M02_L24
M02_L81:
       lea       rdx,[r8+0C]
       mov       ecx,[r8+8]
M02_L82:
       mov       [rsp+40],rdx
       mov       [rsp+48],ecx
       lea       r8,[rsp+40]
       mov       rdx,rsi
       mov       rcx,[rsp+88]
       call      qword ptr [7FFE3A887078]; System.Number.MatchChars[[System.Char, System.Private.CoreLib]](Char*, Char*, System.ReadOnlySpan`1<Char>)
       mov       r10,rax
       test      r10,r10
       mov       r8d,[rsp+94]
       mov       r11,[rsp+88]
       je        near ptr M02_L24
M02_L83:
       lea       rcx,[r10-2]
       mov       r11,rcx
       mov       rax,[rsp+38]
       mov       edx,[rsp+80]
       mov       r10d,[rsp+78]
M02_L84:
       add       r11,2
       cmp       r11,rsi
       jb        short M02_L85
       xor       ecx,ecx
       jmp       short M02_L86
M02_L85:
       movzx     ecx,word ptr [r11]
M02_L86:
       mov       [rsp+84],ecx
       mov       [rsp+80],edx
       jmp       near ptr M02_L18
M02_L87:
       mov       ecx,[rsp+84]
       cmp       ecx,45
       je        short M02_L88
       cmp       ecx,65
       jne       near ptr M02_L116
M02_L88:
       test      bl,80
       je        near ptr M02_L116
       mov       r12,r11
       lea       r11,[r12+2]
       mov       rax,r11
       cmp       rax,rsi
       jb        short M02_L89
       xor       ecx,ecx
       jmp       short M02_L90
M02_L89:
       movzx     ecx,word ptr [rax]
M02_L90:
       mov       [rsp+84],ecx
       mov       rdx,[r14+20]
       test      rdx,rdx
       jne       short M02_L91
       xor       ecx,ecx
       xor       r11d,r11d
       jmp       short M02_L92
M02_L91:
       lea       rcx,[rdx+0C]
       mov       r11d,[rdx+8]
M02_L92:
       mov       [rsp+40],rcx
       mov       [rsp+48],r11d
       lea       r8,[rsp+40]
       mov       rdx,rsi
       mov       [rsp+88],rax
       mov       rcx,rax
       call      qword ptr [7FFE3A887078]; System.Number.MatchChars[[System.Char, System.Private.CoreLib]](Char*, Char*, System.ReadOnlySpan`1<Char>)
       test      rax,rax
       je        short M02_L95
       cmp       rax,rsi
       jb        short M02_L93
       xor       r10d,r10d
       jmp       short M02_L94
M02_L93:
       movzx     r10d,word ptr [rax]
M02_L94:
       mov       [rsp+84],r10d
       jmp       near ptr M02_L103
M02_L95:
       mov       rax,[rsp+88]
       mov       r8,[r14+28]
       test      r8,r8
       jne       short M02_L96
       xor       edx,edx
       xor       ecx,ecx
       jmp       short M02_L97
M02_L96:
       lea       rdx,[r8+0C]
       mov       ecx,[r8+8]
M02_L97:
       mov       [rsp+40],rdx
       mov       [rsp+48],ecx
       lea       r8,[rsp+40]
       mov       rdx,rsi
       mov       [rsp+88],rax
       mov       rcx,rax
       call      qword ptr [7FFE3A887078]; System.Number.MatchChars[[System.Char, System.Private.CoreLib]](Char*, Char*, System.ReadOnlySpan`1<Char>)
       test      rax,rax
       jne       short M02_L98
       cmp       byte ptr [r14+12E],0
       je        short M02_L98
       mov       rdx,[rsp+88]
       cmp       rdx,rsi
       jae       short M02_L100
       lea       rcx,[rdx+2]
       cmp       word ptr [rdx],2D
       cmove     rax,rcx
       mov       [rsp+88],rdx
M02_L98:
       test      rax,rax
       je        short M02_L99
       mov       rdx,rax
       cmp       rdx,rsi
       jb        short M02_L101
       xor       r10d,r10d
       jmp       short M02_L102
M02_L99:
       mov       rax,[rsp+88]
       jmp       short M02_L103
M02_L100:
       mov       [rsp+88],rdx
       jmp       short M02_L98
M02_L101:
       movzx     r10d,word ptr [rdx]
M02_L102:
       mov       r15d,r10d
       mov       ecx,1
       mov       [rsp+84],r15d
       mov       rax,rdx
       mov       r15d,ecx
M02_L103:
       mov       r10d,[rsp+84]
       lea       ecx,[r10-30]
       cmp       ecx,9
       ja        near ptr M02_L113
       xor       ecx,ecx
M02_L104:
       cmp       ecx,5F5E100
       jge       short M02_L107
       lea       ecx,[rcx+rcx*4]
       lea       ecx,[r10+rcx*2-30]
       add       rax,2
       mov       r12,rax
       cmp       r12,rsi
       jb        short M02_L105
       xor       r10d,r10d
       jmp       short M02_L106
M02_L105:
       movzx     r10d,word ptr [r12]
M02_L106:
       mov       eax,r10d
       lea       edx,[rax-30]
       cmp       edx,9
       mov       r10d,eax
       mov       rax,r12
       jbe       short M02_L104
       jmp       short M02_L112
M02_L107:
       mov       ecx,7FFFFFFF
       xor       edx,edx
       mov       [rdi+4],edx
       jmp       short M02_L111
M02_L108:
       add       rax,2
       mov       r12,rax
       cmp       r12,rsi
       jb        short M02_L109
       xor       r10d,r10d
       jmp       short M02_L110
M02_L109:
       movzx     r10d,word ptr [r12]
M02_L110:
       mov       eax,r10d
       mov       r10d,eax
       mov       rax,r12
M02_L111:
       lea       edx,[r10-30]
       cmp       edx,9
       jbe       short M02_L108
M02_L112:
       mov       edx,ecx
       neg       edx
       test      r15d,r15d
       cmovne    ecx,edx
       lea       rdx,[rdi+4]
       add       [rdx],ecx
       mov       ecx,r10d
       mov       r11,rax
       jmp       short M02_L116
M02_L113:
       mov       rax,r12
       cmp       rax,rsi
       jb        short M02_L114
       xor       r10d,r10d
       jmp       short M02_L115
M02_L114:
       mov       [rsp+88],rax
       movzx     r10d,word ptr [rax]
       mov       rax,[rsp+88]
M02_L115:
       mov       r15d,r10d
       mov       ecx,r15d
       mov       r11,rax
M02_L116:
       cmp       byte ptr [rdi+0A],3
       jne       near ptr M02_L123
       cmp       byte ptr [rdi+9],0
       jne       near ptr M02_L122
       mov       r9d,[rsp+7C]
       mov       eax,r9d
       sub       eax,[rdi+4]
       test      eax,eax
       jle       near ptr M02_L121
       mov       r15d,[rsp+74]
       cmp       r15d,eax
       cmovle    eax,r15d
       sub       r9d,eax
       mov       [rdi],r9d
       mov       eax,[rdi]
       lea       rdx,[rdi+10]
       cmp       eax,[rdx+8]
       jae       near ptr M02_L144
       mov       rdx,[rdx]
       mov       byte ptr [rdx+rax],0
       mov       [rsp+88],r11
M02_L117:
       mov       [rsp+84],ecx
       call      qword ptr [7FFE3A476058]; System.Number.IsWhite(UInt32)
       test      eax,eax
       je        short M02_L118
       test      bl,2
       jne       near ptr M02_L137
M02_L118:
       test      bl,8
       je        short M02_L120
       mov       r15d,[rsp+94]
       test      r15b,1
       jne       short M02_L119
       mov       r8,[r14+20]
       test      r8,r8
       jne       short M02_L124
       xor       edx,edx
       xor       ecx,ecx
       jmp       short M02_L125
M02_L119:
       mov       [rsp+94],r15d
       mov       r12,[rsp+88]
       jmp       near ptr M02_L133
M02_L120:
       mov       r12,[rsp+88]
       jmp       near ptr M02_L133
M02_L121:
       mov       [rsp+88],r11
       jmp       short M02_L117
M02_L122:
       mov       [rsp+88],r11
       jmp       short M02_L117
M02_L123:
       mov       [rsp+88],r11
       jmp       short M02_L117
M02_L124:
       lea       rdx,[r8+0C]
       mov       ecx,[r8+8]
M02_L125:
       mov       [rsp+40],rdx
       mov       [rsp+48],ecx
       lea       r8,[rsp+40]
       mov       rdx,rsi
       mov       rcx,[rsp+88]
       call      qword ptr [7FFE3A887078]; System.Number.MatchChars[[System.Char, System.Private.CoreLib]](Char*, Char*, System.ReadOnlySpan`1<Char>)
       mov       r10,rax
       test      r10,r10
       jne       short M02_L129
       mov       r8,[r14+28]
       test      r8,r8
       jne       short M02_L126
       xor       edx,edx
       xor       ecx,ecx
       jmp       short M02_L127
M02_L126:
       lea       rdx,[r8+0C]
       mov       ecx,[r8+8]
M02_L127:
       mov       [rsp+40],rdx
       mov       [rsp+48],ecx
       lea       r8,[rsp+40]
       mov       rdx,rsi
       mov       rcx,[rsp+88]
       call      qword ptr [7FFE3A887078]; System.Number.MatchChars[[System.Char, System.Private.CoreLib]](Char*, Char*, System.ReadOnlySpan`1<Char>)
       mov       r10,rax
       test      r10,r10
       jne       short M02_L132
       cmp       byte ptr [r14+12E],0
       je        short M02_L131
       mov       r12,[rsp+88]
       cmp       r12,rsi
       jae       short M02_L128
       cmp       word ptr [r12],2D
       jne       short M02_L128
       lea       r10,[r12+2]
M02_L128:
       test      r10,r10
       je        short M02_L130
       mov       byte ptr [rdi+8],1
M02_L129:
       or        r15d,1
       jmp       near ptr M02_L136
M02_L130:
       mov       [rsp+94],r15d
       jmp       short M02_L133
M02_L131:
       mov       r12,[rsp+88]
       jmp       short M02_L128
M02_L132:
       mov       r12,[rsp+88]
       jmp       short M02_L128
M02_L133:
       cmp       dword ptr [rsp+84],29
       jne       short M02_L135
       mov       r15d,[rsp+94]
       test      r15b,2
       je        short M02_L134
       and       r15d,0FFFFFFFD
       mov       [rsp+88],r12
       mov       [rsp+94],r15d
       jmp       short M02_L137
M02_L134:
       mov       [rsp+94],r15d
M02_L135:
       test      r13d,r13d
       je        short M02_L140
       mov       rax,[rsp+28]
       mov       [rsp+40],rax
       mov       [rsp+48],r13d
       lea       r8,[rsp+40]
       mov       rdx,rsi
       mov       rcx,r12
       call      qword ptr [7FFE3A887078]; System.Number.MatchChars[[System.Char, System.Private.CoreLib]](Char*, Char*, System.ReadOnlySpan`1<Char>)
       mov       r10,rax
       test      r10,r10
       je        short M02_L140
       xor       eax,eax
       mov       r12,rax
       xor       r13d,r13d
       mov       [rsp+28],r12
       mov       r15d,[rsp+94]
M02_L136:
       lea       rax,[r10-2]
       mov       rcx,rax
       mov       [rsp+88],rcx
       mov       [rsp+94],r15d
M02_L137:
       mov       rcx,[rsp+88]
       add       rcx,2
       cmp       rcx,rsi
       jb        short M02_L138
       xor       eax,eax
       jmp       short M02_L139
M02_L138:
       movzx     eax,word ptr [rcx]
M02_L139:
       mov       [rsp+88],rcx
       mov       ecx,eax
       jmp       near ptr M02_L117
M02_L140:
       mov       r15d,[rsp+94]
       test      r15b,2
       jne       short M02_L143
       test      r15b,8
       jne       short M02_L142
       cmp       byte ptr [rdi+0A],2
       je        short M02_L141
       xor       eax,eax
       mov       [rdi+4],eax
M02_L141:
       cmp       byte ptr [rdi+0A],1
       jne       short M02_L142
       test      r15b,10
       jne       short M02_L142
       mov       byte ptr [rdi+8],0
M02_L142:
       mov       [rbp],r12
       mov       eax,1
       add       rsp,98
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M02_L143:
       mov       r11,r12
       jmp       near ptr M02_L25
M02_L144:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 3322
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.Decimal, System.Private.CoreLib]](System.Decimal ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.NumericExtensionsBenchmark.TryParseInvariantDecimalValid()
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0C0
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       vmovdqu   ymmword ptr [rsp+90],ymm4
       xor       eax,eax
       mov       [rsp+0B0],rax
       mov       rax,88219FCD1986
       mov       [rsp+0B8],rax
       mov       rbx,rcx
       mov       rsi,1A8E6B0142C
       mov       rcx,16851C00100
       mov       rcx,[rcx]
       call      qword ptr [7FFE3A7C56B0]; System.Globalization.NumberFormatInfo.<GetInstance>g__GetProviderNonNull|58_0(System.IFormatProvider)
       lea       rdx,[rsp+30]
       xor       ecx,ecx
       mov       [rsp+88],ecx
       mov       [rsp+8C],ecx
       mov       byte ptr [rsp+90],0
       mov       byte ptr [rsp+91],0
       mov       byte ptr [rsp+92],2
       mov       [rsp+98],rdx
       mov       dword ptr [rsp+0A0],1F
       cmp       dword ptr [rsp+0A0],0
       jbe       near ptr M00_L06
       mov       rdx,[rsp+98]
       mov       byte ptr [rdx],0
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rsp+0A8],xmm0
       mov       [rsp+78],rsi
       mov       rdi,rsi
       mov       [rsp+70],rdi
       mov       [rsp+20],rax
       mov       rdx,[rsp+70]
       add       rdx,12
       lea       rcx,[rsp+70]
       lea       r9,[rsp+88]
       mov       r8d,6F
       call      qword ptr [7FFE3A846F70]; System.Number.TryParseNumber[[System.Char, System.Private.CoreLib]](Char* ByRef, Char*, System.Globalization.NumberStyles, NumberBuffer ByRef, System.Globalization.NumberFormatInfo)
       test      eax,eax
       je        short M00_L01
       mov       rcx,[rsp+70]
       sub       rcx,rdi
       mov       rdx,rcx
       shr       rdx,3F
       add       rcx,rdx
       sar       rcx,1
       cmp       ecx,9
       jge       short M00_L00
       mov       [rsp+50],rsi
       mov       dword ptr [rsp+58],9
       lea       rcx,[rsp+50]
       mov       rdx,[rsp+70]
       sub       rdx,rdi
       mov       rax,rdx
       shr       rax,3F
       add       rdx,rax
       sar       rdx,1
       call      qword ptr [7FFE3A84F3C0]
       test      eax,eax
       je        short M00_L01
M00_L00:
       xor       ecx,ecx
       mov       [rsp+78],rcx
       mov       ecx,1
       jmp       short M00_L02
M00_L01:
       xor       ecx,ecx
M00_L02:
       xor       edx,edx
       mov       [rsp+78],rdx
       test      ecx,ecx
       je        short M00_L03
       lea       rcx,[rsp+88]
       lea       rdx,[rsp+0A8]
       call      qword ptr [7FFE3A846FA0]; System.Number.TryNumberToDecimal(NumberBuffer ByRef, System.Decimal ByRef)
       xor       ecx,ecx
       mov       edx,2
       test      eax,eax
       cmove     ecx,edx
       jmp       short M00_L04
M00_L03:
       mov       ecx,1
M00_L04:
       test      ecx,ecx
       sete      cl
       movzx     ecx,cl
       mov       rax,[rbx+90]
       mov       [rax+4C],cl
       vmovups   xmm0,[rsp+0A8]
       vmovups   [rsp+60],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+60]
       call      qword ptr [7FFE3A847018]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.Decimal, System.Private.CoreLib]](System.Decimal ByRef)
       mov       r8,88219FCD1986
       cmp       [rsp+0B8],r8
       je        short M00_L05
       call      CORINFO_HELP_FAIL_FAST
M00_L05:
       nop
       add       rsp,0C0
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L06:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 498
```
```assembly
; System.Globalization.NumberFormatInfo.<GetInstance>g__GetProviderNonNull|58_0(System.IFormatProvider)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rax,offset MT_System.Globalization.CultureInfo
       cmp       [rbx],rax
       jne       short M01_L00
       mov       rax,[rbx+18]
       test      rax,rax
       je        short M01_L00
       add       rsp,20
       pop       rbx
       ret
M01_L00:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Globalization.NumberFormatInfo
       call      qword ptr [7FFE3A216850]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       jne       short M01_L01
       mov       rcx,rbx
       mov       r11,7FFE3A160880
       mov       rdx,1A8E6AF6A68
       call      qword ptr [r11]
       mov       rdx,rax
       mov       rcx,offset MT_System.Globalization.NumberFormatInfo
       call      qword ptr [7FFE3A216850]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       jne       short M01_L01
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFE3A435DD0]; System.Globalization.NumberFormatInfo.get_CurrentInfo()
M01_L01:
       add       rsp,20
       pop       rbx
       ret
; Total bytes of code 129
```
```assembly
; System.Number.TryParseNumber[[System.Char, System.Private.CoreLib]](Char* ByRef, Char*, System.Globalization.NumberStyles, NumberBuffer ByRef, System.Globalization.NumberFormatInfo)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0C8
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       vmovdqa   xmmword ptr [rsp+90],xmm4
       mov       r14,rcx
       mov       rsi,rdx
       mov       edi,r8d
       mov       rbx,r9
       mov       rbp,[rsp+130]
       xor       r15d,r15d
       xor       r13d,r13d
       xor       r12d,r12d
       cmp       [rbp],bpl
       test      edi,100
       jne       near ptr M02_L30
       mov       r8,[rbp+30]
       test      r8,r8
       jne       near ptr M02_L28
       xor       eax,eax
M02_L00:
       mov       r8,[rbp+38]
       test      r8,r8
       jne       near ptr M02_L29
       xor       r10d,r10d
       xor       r9d,r9d
M02_L01:
       xor       r8d,r8d
       mov       r11,[r14]
       cmp       r11,rsi
       jae       near ptr M02_L80
       movzx     ecx,word ptr [r11]
M02_L02:
       cmp       ecx,20
       je        near ptr M02_L81
       lea       edx,[rcx-9]
       cmp       edx,4
       jbe       near ptr M02_L81
M02_L03:
       test      dil,4
       je        near ptr M02_L15
       test      r8b,1
       jne       near ptr M02_L15
       mov       rdx,[rbp+20]
       test      rdx,rdx
       jne       near ptr M02_L37
       xor       edx,edx
       mov       [rsp+6C],r9d
M02_L04:
       mov       r9,r11
       mov       [rsp+98],rdx
       cmp       word ptr [rdx],0
       je        short M02_L07
M02_L05:
       cmp       r9,rsi
       jae       near ptr M02_L38
       mov       [rsp+30],r10
       movzx     r10d,word ptr [r9]
       mov       [rsp+0C4],r12d
M02_L06:
       movzx     r12d,word ptr [rdx]
       cmp       r10d,r12d
       je        near ptr M02_L39
       cmp       r12d,0A0
       je        near ptr M02_L82
       cmp       r12d,202F
       je        near ptr M02_L82
       mov       r10,[rsp+30]
       mov       r12d,[rsp+0C4]
M02_L07:
       xor       r9d,r9d
       mov       [rsp+98],r9
M02_L08:
       xor       edx,edx
       mov       [rsp+98],rdx
       test      r9,r9
       jne       near ptr M02_L86
       mov       r9,[rbp+28]
       test      r9,r9
       jne       near ptr M02_L40
       xor       edx,edx
M02_L09:
       mov       r9,r11
       mov       [rsp+90],rdx
       cmp       word ptr [rdx],0
       je        short M02_L12
M02_L10:
       cmp       r9,rsi
       jae       near ptr M02_L41
       mov       [rsp+30],r10
       movzx     r10d,word ptr [r9]
       mov       [rsp+0C4],r12d
M02_L11:
       movzx     r12d,word ptr [rdx]
       cmp       r10d,r12d
       je        near ptr M02_L42
       cmp       r12d,0A0
       je        near ptr M02_L83
       cmp       r12d,202F
       je        near ptr M02_L83
       mov       r10,[rsp+30]
       mov       r12d,[rsp+0C4]
M02_L12:
       xor       r9d,r9d
       mov       [rsp+90],r9
M02_L13:
       xor       edx,edx
       mov       [rsp+90],rdx
       test      r9,r9
       jne       short M02_L14
       cmp       byte ptr [rbp+12E],0
       jne       near ptr M02_L84
M02_L14:
       test      r9,r9
       jne       near ptr M02_L85
       mov       r9d,[rsp+6C]
M02_L15:
       mov       [rsp+0B4],ecx
       cmp       ecx,28
       je        near ptr M02_L88
M02_L16:
       test      r13d,r13d
       mov       [rsp+30],r10
       mov       [rsp+6C],r9d
       jne       near ptr M02_L89
       mov       [rsp+0C4],r12d
M02_L17:
       xor       edx,edx
       xor       r9d,r9d
       mov       r10d,[rbx+18]
       dec       r10d
       mov       [rsp+0A8],r10d
       xor       r12d,r12d
       mov       [rsp+28],r15
       jmp       short M02_L24
M02_L18:
       xor       ecx,ecx
       jmp       short M02_L23
M02_L19:
       lea       r9,[rbx+4]
       inc       dword ptr [r9]
M02_L20:
       cmp       edx,r10d
       jge       short M02_L21
       cmp       ecx,30
       je        near ptr M02_L98
       xor       r12d,r12d
M02_L21:
       inc       edx
       mov       [rsp+0B0],edx
       or        r8d,8
M02_L22:
       add       r11,2
       mov       r9,r11
       cmp       r9,rsi
       jae       short M02_L18
       movzx     ecx,word ptr [r9]
M02_L23:
       mov       r11d,ecx
       mov       [rsp+0B4],r11d
       mov       r11,r9
       mov       rax,[rsp+38]
       mov       edx,[rsp+0B0]
       mov       r9d,[rsp+0AC]
       mov       r10d,[rsp+0A8]
M02_L24:
       mov       ecx,[rsp+0B4]
       lea       r15d,[rcx-30]
       cmp       r15d,9
       ja        near ptr M02_L43
       or        r8d,4
       cmp       ecx,30
       je        near ptr M02_L95
M02_L25:
       cmp       edx,r10d
       jge       near ptr M02_L97
       mov       [rsp+38],rax
       lea       r15,[rbx+10]
       cmp       edx,[r15+8]
       jae       near ptr M02_L161
       mov       r15,[r15]
       mov       eax,edx
       mov       [r15+rax],cl
       cmp       ecx,30
       je        near ptr M02_L96
M02_L26:
       lea       r9d,[rdx+1]
       mov       [rsp+0AC],r9d
M02_L27:
       test      r8b,10
       jne       near ptr M02_L20
       jmp       near ptr M02_L19
M02_L28:
       lea       rax,[r8+0C]
       mov       r8d,[r8+8]
       jmp       near ptr M02_L00
M02_L29:
       lea       r10,[r8+0C]
       mov       r9d,[r8+8]
       jmp       near ptr M02_L01
M02_L30:
       mov       rax,[rbp+50]
       test      rax,rax
       jne       short M02_L34
       xor       r15d,r15d
       xor       r13d,r13d
M02_L31:
       mov       r10,[rbp+48]
       test      r10,r10
       jne       short M02_L35
       xor       eax,eax
M02_L32:
       mov       [rsp+38],rax
       mov       r8,[rbp+40]
       test      r8,r8
       jne       short M02_L36
       xor       r10d,r10d
       xor       r9d,r9d
M02_L33:
       mov       [rsp+30],r10
       mov       [rsp+6C],r9d
       mov       dword ptr [rsp+0C4],1
       mov       rax,[rsp+38]
       mov       r9d,[rsp+6C]
       mov       r10,[rsp+30]
       mov       r12d,[rsp+0C4]
       jmp       near ptr M02_L01
M02_L34:
       lea       r15,[rax+0C]
       mov       r13d,[rax+8]
       jmp       short M02_L31
M02_L35:
       lea       rax,[r10+0C]
       mov       r9d,[r10+8]
       jmp       short M02_L32
M02_L36:
       lea       r10,[r8+0C]
       mov       r9d,[r8+8]
       jmp       short M02_L33
M02_L37:
       mov       [rsp+6C],r9d
       lea       r9,[rdx+0C]
       mov       edx,[rdx+8]
       mov       rdx,r9
       jmp       near ptr M02_L04
M02_L38:
       mov       [rsp+30],r10
       xor       r10d,r10d
       mov       [rsp+0C4],r12d
       jmp       near ptr M02_L06
M02_L39:
       add       r9,2
       add       rdx,2
       cmp       word ptr [rdx],0
       mov       r10,[rsp+30]
       mov       r12d,[rsp+0C4]
       jne       near ptr M02_L05
       jmp       near ptr M02_L08
M02_L40:
       lea       rdx,[r9+0C]
       mov       r9d,[r9+8]
       jmp       near ptr M02_L09
M02_L41:
       mov       [rsp+30],r10
       xor       r10d,r10d
       mov       [rsp+0C4],r12d
       jmp       near ptr M02_L11
M02_L42:
       add       r9,2
       add       rdx,2
       cmp       word ptr [rdx],0
       mov       r10,[rsp+30]
       mov       r12d,[rsp+0C4]
       jne       near ptr M02_L10
       jmp       near ptr M02_L13
M02_L43:
       test      dil,20
       je        short M02_L44
       test      r8b,10
       je        near ptr M02_L64
M02_L44:
       test      dil,40
       je        short M02_L45
       test      r8b,4
       je        short M02_L45
       mov       [rsp+0C0],r8d
       test      r8b,10
       mov       [rsp+0B0],edx
       mov       [rsp+38],rax
       je        near ptr M02_L109
       mov       r8d,[rsp+0C0]
M02_L45:
       xor       r15d,r15d
       mov       [rbx],r9d
       lea       rdx,[rbx+10]
       cmp       r9d,[rdx+8]
       jae       near ptr M02_L161
       mov       rdx,[rdx]
       mov       [rsp+0AC],r9d
       mov       eax,r9d
       mov       byte ptr [rdx+rax],0
       mov       [rsp+0C0],r8d
       test      r8b,4
       je        near ptr M02_L160
       cmp       ecx,45
       je        near ptr M02_L73
       cmp       ecx,65
       je        near ptr M02_L73
M02_L46:
       cmp       byte ptr [rbx+0A],3
       je        near ptr M02_L143
M02_L47:
       cmp       ecx,20
       je        near ptr M02_L144
       lea       edx,[rcx-9]
       cmp       edx,4
       jbe       near ptr M02_L144
M02_L48:
       test      dil,8
       je        near ptr M02_L60
       mov       r8d,[rsp+0C0]
       test      r8b,1
       jne       near ptr M02_L145
       mov       rdx,[rbp+20]
       test      rdx,rdx
       jne       near ptr M02_L74
       xor       eax,eax
M02_L49:
       mov       rdx,r11
       mov       [rsp+78],rax
       cmp       word ptr [rax],0
       je        short M02_L52
M02_L50:
       cmp       rdx,rsi
       jae       near ptr M02_L75
       movzx     r10d,word ptr [rdx]
M02_L51:
       movzx     r9d,word ptr [rax]
       cmp       r10d,r9d
       je        near ptr M02_L76
       cmp       r9d,0A0
       je        near ptr M02_L146
       cmp       r9d,202F
       je        near ptr M02_L146
M02_L52:
       xor       eax,eax
       mov       [rsp+78],rax
M02_L53:
       xor       edx,edx
       mov       [rsp+78],rdx
       test      rax,rax
       jne       near ptr M02_L150
       mov       rax,[rbp+28]
       test      rax,rax
       jne       near ptr M02_L77
       xor       edx,edx
M02_L54:
       mov       rax,r11
       mov       [rsp+70],rdx
       cmp       word ptr [rdx],0
       je        short M02_L57
M02_L55:
       cmp       rax,rsi
       jae       near ptr M02_L78
       movzx     r10d,word ptr [rax]
M02_L56:
       movzx     r9d,word ptr [rdx]
       cmp       r10d,r9d
       je        near ptr M02_L79
       cmp       r9d,0A0
       je        near ptr M02_L147
       cmp       r9d,202F
       je        near ptr M02_L147
M02_L57:
       xor       eax,eax
       mov       [rsp+70],rax
M02_L58:
       xor       edx,edx
       mov       [rsp+70],rdx
       test      rax,rax
       jne       short M02_L59
       cmp       byte ptr [rbp+12E],0
       jne       near ptr M02_L148
M02_L59:
       test      rax,rax
       jne       near ptr M02_L149
       mov       [rsp+0C0],r8d
M02_L60:
       cmp       ecx,29
       je        near ptr M02_L151
M02_L61:
       test      r13d,r13d
       jne       near ptr M02_L153
M02_L62:
       mov       r8d,[rsp+0C0]
       test      r8b,2
       jne       near ptr M02_L160
       test      r8b,8
       je        near ptr M02_L158
M02_L63:
       mov       [r14],r11
       mov       eax,1
       add       rsp,0C8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M02_L64:
       mov       r15,r11
       mov       [rsp+88],rax
       mov       [rsp+38],rax
       cmp       word ptr [rax],0
       je        short M02_L67
M02_L65:
       cmp       r15,rsi
       jae       short M02_L71
       mov       [rsp+68],r13d
       movzx     r13d,word ptr [r15]
       mov       [rsp+84],r13d
M02_L66:
       movzx     r13d,word ptr [rax]
       cmp       [rsp+84],r13d
       je        short M02_L72
       cmp       r13d,0A0
       je        near ptr M02_L102
       cmp       r13d,202F
       je        near ptr M02_L102
       mov       r13d,[rsp+68]
M02_L67:
       xor       eax,eax
       mov       [rsp+88],rax
M02_L68:
       xor       r15d,r15d
       mov       [rsp+88],r15
       test      rax,rax
       je        near ptr M02_L103
M02_L69:
       or        r8d,10
M02_L70:
       lea       rcx,[rax-2]
       mov       r11,rcx
       mov       [rsp+0B0],edx
       mov       [rsp+0AC],r9d
       jmp       near ptr M02_L22
M02_L71:
       mov       [rsp+68],r13d
       xor       r13d,r13d
       mov       [rsp+84],r13d
       jmp       short M02_L66
M02_L72:
       add       r15,2
       add       rax,2
       cmp       word ptr [rax],0
       mov       r13d,[rsp+68]
       jne       near ptr M02_L65
       mov       rax,r15
       jmp       short M02_L68
M02_L73:
       test      dil,80
       je        near ptr M02_L46
       jmp       near ptr M02_L116
M02_L74:
       lea       rax,[rdx+0C]
       mov       edx,[rdx+8]
       jmp       near ptr M02_L49
M02_L75:
       xor       r10d,r10d
       jmp       near ptr M02_L51
M02_L76:
       add       rdx,2
       add       rax,2
       cmp       word ptr [rax],0
       jne       near ptr M02_L50
       mov       rax,rdx
       jmp       near ptr M02_L53
M02_L77:
       lea       rdx,[rax+0C]
       mov       eax,[rax+8]
       jmp       near ptr M02_L54
M02_L78:
       xor       r10d,r10d
       jmp       near ptr M02_L56
M02_L79:
       add       rax,2
       add       rdx,2
       cmp       word ptr [rdx],0
       jne       near ptr M02_L55
       jmp       near ptr M02_L58
M02_L80:
       xor       ecx,ecx
       jmp       near ptr M02_L02
M02_L81:
       test      dil,1
       je        near ptr M02_L03
       test      r8b,1
       je        near ptr M02_L91
       test      r8b,20
       jne       near ptr M02_L91
       cmp       dword ptr [rbp+118],2
       je        near ptr M02_L91
       jmp       near ptr M02_L03
M02_L82:
       cmp       r10d,20
       je        near ptr M02_L39
       mov       r10,[rsp+30]
       mov       r12d,[rsp+0C4]
       jmp       near ptr M02_L07
M02_L83:
       cmp       r10d,20
       jne       short M02_L87
       jmp       near ptr M02_L42
M02_L84:
       cmp       r11,rsi
       jae       near ptr M02_L14
       cmp       word ptr [r11],2D
       jne       near ptr M02_L14
       lea       r9,[r11+2]
       jmp       near ptr M02_L14
M02_L85:
       mov       byte ptr [rbx+8],1
M02_L86:
       or        r8d,1
       jmp       near ptr M02_L90
M02_L87:
       mov       r10,[rsp+30]
       mov       r12d,[rsp+0C4]
       jmp       near ptr M02_L12
M02_L88:
       test      dil,10
       je        near ptr M02_L16
       test      r8b,1
       jne       near ptr M02_L16
       or        r8d,3
       mov       [rsp+0C0],r8d
       mov       byte ptr [rbx+8],1
       mov       r8d,[rsp+0C0]
       jmp       near ptr M02_L91
M02_L89:
       mov       [rsp+0C0],r8d
       mov       [rsp+38],rax
       mov       [rsp+50],r15
       mov       [rsp+58],r13d
       lea       r8,[rsp+50]
       mov       rdx,rsi
       mov       [rsp+0B8],r11
       mov       rcx,r11
       call      qword ptr [7FFE3A846F88]; System.Number.MatchChars[[System.Char, System.Private.CoreLib]](Char*, Char*, System.ReadOnlySpan`1<Char>)
       mov       r9,rax
       test      r9,r9
       mov       r11,[rsp+0B8]
       je        short M02_L92
       mov       r13d,[rsp+0C0]
       or        r13d,20
       xor       r15d,r15d
       mov       [rsp+28],r15
       xor       r8d,r8d
       mov       [rsp+68],r8d
       mov       r8d,r13d
       mov       rax,[rsp+38]
       mov       r10,[rsp+30]
       mov       r13d,[rsp+68]
       mov       r15,[rsp+28]
M02_L90:
       lea       r11,[r9-2]
       mov       r9,r11
       mov       r9d,[rsp+6C]
M02_L91:
       add       r11,2
       cmp       r11,rsi
       jb        short M02_L93
       xor       ecx,ecx
       jmp       short M02_L94
M02_L92:
       mov       [rsp+0C4],r12d
       mov       rax,[rsp+38]
       mov       r8d,[rsp+0C0]
       jmp       near ptr M02_L17
M02_L93:
       movzx     ecx,word ptr [r11]
M02_L94:
       jmp       near ptr M02_L02
M02_L95:
       test      r8b,8
       je        short M02_L100
       jmp       near ptr M02_L25
M02_L96:
       cmp       byte ptr [rbx+0A],1
       mov       [rsp+0AC],r9d
       je        near ptr M02_L27
       jmp       near ptr M02_L26
M02_L97:
       cmp       ecx,30
       je        short M02_L99
       mov       byte ptr [rbx+9],1
       mov       [rsp+0AC],r9d
       mov       [rsp+38],rax
       jmp       near ptr M02_L27
M02_L98:
       inc       r12d
       jmp       near ptr M02_L21
M02_L99:
       mov       [rsp+0AC],r9d
       mov       [rsp+38],rax
       jmp       near ptr M02_L27
M02_L100:
       test      r8b,10
       je        short M02_L101
       lea       rcx,[rbx+4]
       dec       dword ptr [rcx]
       mov       [rsp+0B0],edx
       mov       [rsp+0AC],r9d
       mov       [rsp+38],rax
       jmp       near ptr M02_L22
M02_L101:
       mov       [rsp+0B0],edx
       mov       [rsp+0AC],r9d
       mov       [rsp+38],rax
       jmp       near ptr M02_L22
M02_L102:
       cmp       dword ptr [rsp+84],20
       jne       short M02_L106
       jmp       near ptr M02_L72
M02_L103:
       cmp       dword ptr [rsp+0C4],0
       je        short M02_L105
       mov       [rsp+0C0],r8d
       test      r8b,20
       jne       short M02_L104
       mov       rax,[rbp+30]
       mov       [rsp+48],rax
       test      rax,rax
       jne       short M02_L107
       xor       eax,eax
       mov       [rsp+20],rax
       xor       eax,eax
       mov       [rsp+0B4],ecx
       mov       [rsp+0B0],edx
       mov       [rsp+0AC],r9d
       mov       [rsp+64],eax
       jmp       short M02_L108
M02_L104:
       mov       rax,[rsp+38]
       mov       r8d,[rsp+0C0]
       jmp       near ptr M02_L44
M02_L105:
       mov       rax,[rsp+38]
       jmp       near ptr M02_L44
M02_L106:
       mov       r13d,[rsp+68]
       jmp       near ptr M02_L67
M02_L107:
       add       rax,0C
       mov       [rsp+40],rax
       mov       rax,[rsp+48]
       mov       eax,[rax+8]
       mov       [rsp+80],eax
       mov       rax,[rsp+40]
       mov       [rsp+20],rax
       mov       eax,[rsp+80]
       mov       [rsp+64],eax
       mov       [rsp+0B4],ecx
       mov       [rsp+0B0],edx
       mov       [rsp+0AC],r9d
M02_L108:
       mov       rax,[rsp+20]
       mov       [rsp+50],rax
       mov       eax,[rsp+64]
       mov       [rsp+58],eax
       lea       r8,[rsp+50]
       mov       rdx,rsi
       mov       [rsp+0B8],r11
       mov       rcx,r11
       call      qword ptr [7FFE3A846F88]; System.Number.MatchChars[[System.Char, System.Private.CoreLib]](Char*, Char*, System.ReadOnlySpan`1<Char>)
       test      rax,rax
       mov       ecx,[rsp+0B4]
       mov       edx,[rsp+0B0]
       mov       r8d,[rsp+0C0]
       mov       r9d,[rsp+0AC]
       mov       r10d,[rsp+0A8]
       mov       r11,[rsp+0B8]
       je        near ptr M02_L113
       jmp       near ptr M02_L69
M02_L109:
       mov       [rsp+0B4],ecx
       mov       [rsp+0AC],r9d
       mov       r15,[rsp+30]
       mov       [rsp+50],r15
       mov       r15d,[rsp+6C]
       mov       [rsp+58],r15d
       lea       r8,[rsp+50]
       mov       rdx,rsi
       mov       [rsp+0B8],r11
       mov       rcx,r11
       call      qword ptr [7FFE3A846F88]; System.Number.MatchChars[[System.Char, System.Private.CoreLib]](Char*, Char*, System.ReadOnlySpan`1<Char>)
       test      rax,rax
       jne       short M02_L112
       cmp       dword ptr [rsp+0C4],0
       je        short M02_L111
       test      byte ptr [rsp+0C0],20
       jne       short M02_L110
       mov       r8,[rbp+38]
       test      r8,r8
       jne       near ptr M02_L114
       xor       edx,edx
       xor       ecx,ecx
       jmp       near ptr M02_L115
M02_L110:
       mov       ecx,[rsp+0B4]
       mov       r8d,[rsp+0C0]
       mov       r9d,[rsp+0AC]
       mov       r11,[rsp+0B8]
       jmp       near ptr M02_L45
M02_L111:
       mov       ecx,[rsp+0B4]
       mov       r8d,[rsp+0C0]
       mov       r9d,[rsp+0AC]
       mov       r11,[rsp+0B8]
       jmp       near ptr M02_L45
M02_L112:
       mov       [rsp+6C],r15d
       mov       edx,[rsp+0B0]
       mov       r8d,[rsp+0C0]
       mov       r9d,[rsp+0AC]
       mov       r10d,[rsp+0A8]
       jmp       near ptr M02_L70
M02_L113:
       mov       rax,[rsp+38]
       jmp       near ptr M02_L44
M02_L114:
       lea       rdx,[r8+0C]
       mov       ecx,[r8+8]
M02_L115:
       mov       [rsp+50],rdx
       mov       [rsp+58],ecx
       lea       r8,[rsp+50]
       mov       rdx,rsi
       mov       rcx,[rsp+0B8]
       call      qword ptr [7FFE3A846F88]; System.Number.MatchChars[[System.Char, System.Private.CoreLib]](Char*, Char*, System.ReadOnlySpan`1<Char>)
       test      rax,rax
       mov       [rsp+6C],r15d
       mov       ecx,[rsp+0B4]
       mov       edx,[rsp+0B0]
       mov       r8d,[rsp+0C0]
       mov       r9d,[rsp+0AC]
       mov       r10d,[rsp+0A8]
       mov       r11,[rsp+0B8]
       je        near ptr M02_L45
       jmp       near ptr M02_L70
M02_L116:
       mov       [rsp+0A0],r11
       lea       rcx,[r11+2]
       mov       rax,rcx
       cmp       rax,rsi
       jb        short M02_L117
       xor       ecx,ecx
       jmp       short M02_L118
M02_L117:
       movzx     ecx,word ptr [rax]
M02_L118:
       mov       [rsp+0B4],ecx
       mov       rdx,[rbp+20]
       test      rdx,rdx
       jne       short M02_L119
       xor       ecx,ecx
       xor       edx,edx
       jmp       short M02_L120
M02_L119:
       lea       rcx,[rdx+0C]
       mov       edx,[rdx+8]
M02_L120:
       mov       [rsp+50],rcx
       mov       [rsp+58],edx
       lea       r8,[rsp+50]
       mov       rdx,rsi
       mov       [rsp+0B8],rax
       mov       rcx,rax
       call      qword ptr [7FFE3A846F88]; System.Number.MatchChars[[System.Char, System.Private.CoreLib]](Char*, Char*, System.ReadOnlySpan`1<Char>)
       test      rax,rax
       je        short M02_L123
       cmp       rax,rsi
       jb        short M02_L121
       xor       r10d,r10d
       jmp       short M02_L122
M02_L121:
       movzx     r10d,word ptr [rax]
M02_L122:
       mov       [rsp+0B4],r10d
       jmp       near ptr M02_L131
M02_L123:
       mov       rax,[rsp+0B8]
       mov       r8,[rbp+28]
       test      r8,r8
       jne       short M02_L124
       xor       edx,edx
       xor       ecx,ecx
       jmp       short M02_L125
M02_L124:
       lea       rdx,[r8+0C]
       mov       ecx,[r8+8]
M02_L125:
       mov       [rsp+50],rdx
       mov       [rsp+58],ecx
       lea       r8,[rsp+50]
       mov       rdx,rsi
       mov       [rsp+0B8],rax
       mov       rcx,rax
       call      qword ptr [7FFE3A846F88]; System.Number.MatchChars[[System.Char, System.Private.CoreLib]](Char*, Char*, System.ReadOnlySpan`1<Char>)
       test      rax,rax
       jne       short M02_L126
       cmp       byte ptr [rbp+12E],0
       je        short M02_L126
       mov       r10,[rsp+0B8]
       cmp       r10,rsi
       jae       short M02_L128
       lea       r8,[r10+2]
       cmp       word ptr [r10],2D
       cmove     rax,r8
       mov       [rsp+0B8],r10
M02_L126:
       test      rax,rax
       je        short M02_L127
       mov       r10,rax
       cmp       r10,rsi
       jb        short M02_L129
       xor       r8d,r8d
       jmp       short M02_L130
M02_L127:
       mov       rax,[rsp+0B8]
       jmp       short M02_L131
M02_L128:
       mov       [rsp+0B8],r10
       jmp       short M02_L126
M02_L129:
       movzx     r8d,word ptr [r10]
M02_L130:
       mov       r15d,r8d
       mov       r8d,1
       mov       [rsp+0B4],r15d
       mov       rax,r10
       mov       r15d,r8d
M02_L131:
       mov       r10d,[rsp+0B4]
       lea       r8d,[r10-30]
       cmp       r8d,9
       ja        short M02_L140
       xor       r8d,r8d
M02_L132:
       cmp       r8d,5F5E100
       jge       short M02_L135
       lea       r8d,[r8+r8*4]
       lea       r8d,[r10+r8*2-30]
       add       rax,2
       cmp       rax,rsi
       jb        short M02_L133
       xor       r10d,r10d
       jmp       short M02_L134
M02_L133:
       movzx     r10d,word ptr [rax]
M02_L134:
       lea       edx,[r10-30]
       cmp       edx,9
       jbe       short M02_L132
       jmp       short M02_L139
M02_L135:
       mov       r8d,7FFFFFFF
       xor       edx,edx
       mov       [rbx+4],edx
       jmp       short M02_L138
M02_L136:
       add       rax,2
       cmp       rax,rsi
       jb        short M02_L137
       xor       r10d,r10d
       jmp       short M02_L138
M02_L137:
       movzx     r10d,word ptr [rax]
M02_L138:
       lea       edx,[r10-30]
       cmp       edx,9
       jbe       short M02_L136
M02_L139:
       mov       edx,r8d
       neg       edx
       test      r15d,r15d
       cmovne    r8d,edx
       lea       rdx,[rbx+4]
       add       [rdx],r8d
       mov       ecx,r10d
       mov       r11,rax
       jmp       near ptr M02_L46
M02_L140:
       mov       r15,[rsp+0A0]
       mov       rax,r15
       cmp       rax,rsi
       jb        short M02_L141
       xor       r10d,r10d
       jmp       short M02_L142
M02_L141:
       movzx     r10d,word ptr [rax]
M02_L142:
       mov       r15d,r10d
       mov       ecx,r15d
       mov       r11,rax
       jmp       near ptr M02_L46
M02_L143:
       cmp       byte ptr [rbx+9],0
       jne       near ptr M02_L47
       mov       r9d,[rsp+0AC]
       mov       edx,r9d
       sub       edx,[rbx+4]
       test      edx,edx
       jle       near ptr M02_L47
       cmp       r12d,edx
       cmovle    edx,r12d
       sub       r9d,edx
       mov       [rbx],r9d
       mov       edx,[rbx]
       lea       rax,[rbx+10]
       cmp       edx,[rax+8]
       jae       near ptr M02_L161
       mov       rax,[rax]
       mov       byte ptr [rax+rdx],0
       jmp       near ptr M02_L47
M02_L144:
       test      dil,2
       jne       near ptr M02_L155
       jmp       near ptr M02_L48
M02_L145:
       mov       [rsp+0C0],r8d
       jmp       near ptr M02_L60
M02_L146:
       cmp       r10d,20
       jne       near ptr M02_L52
       jmp       near ptr M02_L76
M02_L147:
       cmp       r10d,20
       jne       near ptr M02_L57
       jmp       near ptr M02_L79
M02_L148:
       cmp       r11,rsi
       jae       near ptr M02_L59
       cmp       word ptr [r11],2D
       jne       near ptr M02_L59
       lea       rax,[r11+2]
       jmp       near ptr M02_L59
M02_L149:
       mov       byte ptr [rbx+8],1
M02_L150:
       or        r8d,1
       jmp       short M02_L154
M02_L151:
       mov       r8d,[rsp+0C0]
       test      r8b,2
       je        short M02_L152
       and       r8d,0FFFFFFFD
       mov       [rsp+0C0],r8d
       jmp       short M02_L155
M02_L152:
       mov       [rsp+0C0],r8d
       jmp       near ptr M02_L61
M02_L153:
       mov       r15,[rsp+28]
       mov       [rsp+50],r15
       mov       [rsp+58],r13d
       lea       r8,[rsp+50]
       mov       rdx,rsi
       mov       [rsp+0B8],r11
       mov       rcx,r11
       call      qword ptr [7FFE3A846F88]; System.Number.MatchChars[[System.Char, System.Private.CoreLib]](Char*, Char*, System.ReadOnlySpan`1<Char>)
       test      rax,rax
       mov       r11,[rsp+0B8]
       je        near ptr M02_L62
       xor       r15d,r15d
       xor       r13d,r13d
       mov       [rsp+28],r15
       mov       r8d,[rsp+0C0]
M02_L154:
       lea       r11,[rax-2]
       mov       r12,r11
       mov       [rsp+0C0],r8d
       mov       r11,r12
M02_L155:
       add       r11,2
       mov       r12,r11
       cmp       r12,rsi
       jb        short M02_L156
       xor       ecx,ecx
       jmp       short M02_L157
M02_L156:
       movzx     ecx,word ptr [r12]
M02_L157:
       mov       eax,ecx
       mov       ecx,eax
       mov       r11,r12
       jmp       near ptr M02_L47
M02_L158:
       cmp       byte ptr [rbx+0A],2
       je        short M02_L159
       xor       eax,eax
       mov       [rbx+4],eax
M02_L159:
       cmp       byte ptr [rbx+0A],1
       jne       near ptr M02_L63
       test      r8b,10
       jne       near ptr M02_L63
       mov       byte ptr [rbx+8],0
       jmp       near ptr M02_L63
M02_L160:
       mov       [r14],r11
       xor       eax,eax
       add       rsp,0C8
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M02_L161:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 3919
```
```assembly
; System.Number.TryNumberToDecimal(NumberBuffer ByRef, System.Decimal ByRef)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,48
       mov       rbx,rdx
       mov       rdx,[rcx+10]
       mov       esi,[rcx+4]
       movzx     edi,byte ptr [rcx+8]
       movzx     eax,byte ptr [rdx]
       test      eax,eax
       je        near ptr M03_L08
       cmp       esi,1D
       jg        near ptr M03_L21
       xor       ebp,ebp
       cmp       esi,0FFFFFFE4
       jle       short M03_L02
M03_L00:
       dec       esi
       lea       r8,[rbp+rbp*4]
       add       eax,0FFFFFFD0
       lea       rbp,[rax+r8*2]
       inc       rdx
       movzx     eax,byte ptr [rdx]
       mov       r8,1999999999999999
       cmp       rbp,r8
       jae       short M03_L02
       test      eax,eax
       je        short M03_L01
       cmp       esi,0FFFFFFE4
       jg        short M03_L00
       jmp       short M03_L02
M03_L01:
       test      esi,esi
       jg        near ptr M03_L11
M03_L02:
       xor       r14d,r14d
M03_L03:
       test      esi,esi
       jg        near ptr M03_L16
       test      eax,eax
       jne       near ptr M03_L15
M03_L04:
       cmp       eax,35
       jae       near ptr M03_L17
M03_L05:
       test      esi,esi
       jg        near ptr M03_L21
       cmp       esi,0FFFFFFE3
       jle       near ptr M03_L22
       mov       ecx,esi
       neg       ecx
       movzx     esi,cl
       mov       r15d,esi
       cmp       esi,1C
       jl        short M03_L06
       cmp       esi,1C
       jg        near ptr M03_L23
M03_L06:
       mov       eax,ebp
       mov       rcx,rbp
       shr       rcx,20
       mov       ecx,ecx
       shl       rcx,20
       add       rax,rcx
       shl       esi,10
       mov       ecx,esi
       or        ecx,80000000
       test      edi,edi
       cmovne    esi,ecx
       mov       [rbx],esi
       mov       [rbx+4],r14d
       mov       [rbx+8],rax
M03_L07:
       mov       eax,1
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M03_L08:
       mov       ecx,esi
       neg       ecx
       jns       short M03_L09
       xor       ecx,ecx
       jmp       short M03_L10
M03_L09:
       mov       edx,1C
       cmp       ecx,1C
       cmovg     ecx,edx
M03_L10:
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rsp+38],xmm0
       mov       [rsp+20],edi
       movzx     ecx,cl
       mov       [rsp+28],ecx
       lea       rcx,[rsp+38]
       xor       edx,edx
       xor       r8d,r8d
       xor       r9d,r9d
       call      qword ptr [7FFE3A5AE9D0]; System.Decimal..ctor(Int32, Int32, Int32, Boolean, Byte)
       vmovups   xmm0,[rsp+38]
       vmovups   [rbx],xmm0
       jmp       short M03_L07
M03_L11:
       dec       esi
       lea       rbp,[rbp+rbp*4]
       add       rbp,rbp
       mov       r8,1999999999999999
       cmp       rbp,r8
       jae       near ptr M03_L02
       jmp       near ptr M03_L01
M03_L12:
       mov       r8d,ebp
       lea       r8,[r8+r8*4]
       add       r8,r8
       shr       rbp,20
       mov       r10d,ebp
       lea       r10,[r10+r10*4]
       mov       r9,r8
       shr       r9,20
       lea       r10,[r9+r10*2]
       mov       ebp,r8d
       mov       r8,r10
       shl       r8,20
       add       rbp,r8
       shr       r10,20
       lea       r8d,[r14+r14*4]
       lea       r14d,[r10+r8*2]
       test      eax,eax
       je        short M03_L14
       add       eax,0FFFFFFD0
       mov       r8d,eax
       add       rbp,r8
       cmp       rbp,rax
       jae       short M03_L13
       inc       r14d
M03_L13:
       inc       rdx
       movzx     eax,byte ptr [rdx]
M03_L14:
       dec       esi
       jmp       near ptr M03_L03
M03_L15:
       cmp       esi,0FFFFFFE4
       jle       near ptr M03_L04
M03_L16:
       cmp       r14d,19999999
       jb        short M03_L12
       cmp       r14d,19999999
       jne       near ptr M03_L04
       mov       r8,9999999999999999
       cmp       rbp,r8
       jb        near ptr M03_L12
       mov       r8,9999999999999999
       cmp       rbp,r8
       jne       near ptr M03_L04
       cmp       eax,35
       jbe       near ptr M03_L12
       jmp       near ptr M03_L04
M03_L17:
       cmp       eax,35
       jne       short M03_L20
       test      bpl,1
       jne       short M03_L20
       inc       rdx
       movzx     eax,byte ptr [rdx]
       cmp       byte ptr [rcx+9],0
       sete      cl
       movzx     ecx,cl
       jmp       short M03_L19
M03_L18:
       cmp       eax,30
       sete      al
       movzx     eax,al
       and       ecx,eax
       inc       rdx
       movzx     eax,byte ptr [rdx]
M03_L19:
       test      eax,eax
       setne     r8b
       movzx     r8d,r8b
       test      ecx,r8d
       jne       short M03_L18
       test      ecx,ecx
       jne       near ptr M03_L05
M03_L20:
       inc       rbp
       jne       near ptr M03_L05
       inc       r14d
       jne       near ptr M03_L05
       mov       rbp,999999999999999A
       mov       r14d,19999999
       inc       esi
       jmp       near ptr M03_L05
M03_L21:
       xor       eax,eax
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M03_L22:
       mov       eax,1C0000
       mov       ecx,801C0000
       test      edi,edi
       cmovne    eax,ecx
       mov       [rbx],eax
       xor       eax,eax
       mov       [rbx+4],eax
       mov       [rbx+8],rax
       jmp       near ptr M03_L07
M03_L23:
       mov       ecx,2DB
       mov       rdx,7FFE3A154000
       call      qword ptr [7FFE3A437798]
       mov       r8,rax
       mov       ecx,r15d
       mov       edx,1C
       call      qword ptr [7FFE3A84F9F0]
       int       3
; Total bytes of code 716
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.Decimal, System.Private.CoreLib]](System.Decimal ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.NumericExtensionsBenchmark.TryParseInvariantDoubleInvalid()
       push      rsi
       push      rbx
       sub       rsp,38
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rsp+20],xmm4
       xor       eax,eax
       mov       [rsp+30],rax
       mov       rbx,rcx
       mov       rsi,30932ED142C
       mov       rcx,2C89E000100
       mov       rcx,[rcx]
       call      qword ptr [7FFE3A7F56B0]; System.Globalization.NumberFormatInfo.<GetInstance>g__GetProviderNonNull|58_0(System.IFormatProvider)
       mov       r8,rax
       mov       [rsp+20],rsi
       mov       dword ptr [rsp+28],7
       lea       rcx,[rsp+20]
       lea       r9,[rsp+30]
       mov       edx,0E7
       call      qword ptr [7FFE3A87E2F8]; System.Number.TryParseFloat[[System.Char, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Char>, System.Globalization.NumberStyles, System.Globalization.NumberFormatInfo, Double ByRef)
       mov       rcx,[rbx+90]
       mov       [rcx+4C],al
       vmovsd    xmm0,qword ptr [rsp+30]
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm0
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 127
```
```assembly
; System.Globalization.NumberFormatInfo.<GetInstance>g__GetProviderNonNull|58_0(System.IFormatProvider)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rax,offset MT_System.Globalization.CultureInfo
       cmp       [rbx],rax
       jne       short M01_L00
       mov       rax,[rbx+18]
       test      rax,rax
       je        short M01_L00
       add       rsp,20
       pop       rbx
       ret
M01_L00:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Globalization.NumberFormatInfo
       call      qword ptr [7FFE3A246850]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       jne       short M01_L01
       mov       rcx,rbx
       mov       r11,7FFE3A1909C0
       mov       rdx,30932EC6A68
       call      qword ptr [r11]
       mov       rdx,rax
       mov       rcx,offset MT_System.Globalization.NumberFormatInfo
       call      qword ptr [7FFE3A246850]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       jne       short M01_L01
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFE3A465DD0]; System.Globalization.NumberFormatInfo.get_CurrentInfo()
M01_L01:
       add       rsp,20
       pop       rbx
       ret
; Total bytes of code 129
```
```assembly
; System.Number.TryParseFloat[[System.Char, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Char>, System.Globalization.NumberStyles, System.Globalization.NumberFormatInfo, Double ByRef)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,98
       lea       rbp,[rsp+30]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp+10],ymm4
       vmovdqu   ymmword ptr [rbp+30],ymm4
       vmovdqa   xmmword ptr [rbp+50],xmm4
       xor       eax,eax
       mov       [rbp+60],rax
       mov       rax,1B4CE631D13B
       mov       [rbp+8],rax
       mov       rbx,rcx
       mov       rsi,r8
       mov       r8d,edx
       mov       rdi,r9
       test      [rsp],esp
       sub       rsp,310
       lea       rdx,[rsp+30]
       mov       byte ptr [rbp+52],3
       mov       [rbp+58],rdx
       mov       dword ptr [rbp+60],301
       cmp       dword ptr [rbp+60],0
       jbe       near ptr M02_L62
       mov       rdx,[rbp+58]
       mov       byte ptr [rdx],0
       mov       r14,[rbx]
       mov       r15d,[rbx+8]
       mov       [rbp+40],r14
       mov       r13,r14
       mov       [rbp+38],r13
       mov       [rsp+20],rsi
       mov       rdx,[rbp+38]
       mov       ecx,r15d
       lea       rdx,[rdx+rcx*2]
       lea       rcx,[rbp+38]
       lea       r9,[rbp+48]
       call      qword ptr [7FFE3A87E328]; System.Number.TryParseNumber[[System.Char, System.Private.CoreLib]](Char* ByRef, Char*, System.Globalization.NumberStyles, NumberBuffer ByRef, System.Globalization.NumberFormatInfo)
       test      eax,eax
       je        short M02_L01
       mov       rcx,[rbp+38]
       sub       rcx,r13
       mov       rdx,rcx
       shr       rdx,3F
       add       rcx,rdx
       sar       rcx,1
       cmp       ecx,r15d
       jge       short M02_L00
       mov       [rbp+10],r14
       mov       [rbp+18],r15d
       lea       rcx,[rbp+10]
       mov       rdx,[rbp+38]
       sub       rdx,r13
       mov       rax,rdx
       shr       rax,3F
       add       rdx,rax
       sar       rdx,1
       call      qword ptr [7FFE3A915B30]
       test      eax,eax
       je        short M02_L01
M02_L00:
       xor       ecx,ecx
       mov       [rbp+40],rcx
       mov       ecx,1
       jmp       short M02_L02
M02_L01:
       xor       ecx,ecx
M02_L02:
       xor       eax,eax
       mov       [rbp+40],rax
       test      ecx,ecx
       jne       near ptr M02_L59
       mov       r14,[rbx]
       mov       ebx,[rbx+8]
       test      ebx,ebx
       je        short M02_L04
       movzx     ecx,word ptr [r14]
       cmp       ecx,100
       jge       near ptr M02_L36
       mov       rax,7FFE8CBF6C20
       test      byte ptr [rax+rcx],80
       jne       near ptr M02_L38
M02_L03:
       lea       ecx,[rbx-1]
       movzx     ecx,word ptr [r14+rcx*2]
       cmp       ecx,100
       jge       near ptr M02_L37
       mov       rax,7FFE8CBF6C20
       test      byte ptr [rax+rcx],80
       jne       near ptr M02_L38
M02_L04:
       mov       rcx,[rsi+60]
       test      rcx,rcx
       jne       near ptr M02_L21
       xor       r15d,r15d
       xor       r13d,r13d
M02_L05:
       cmp       ebx,r13d
       jne       short M02_L09
       test      r13d,r13d
       je        near ptr M02_L39
       cmp       r13d,8
       jl        short M02_L07
       cmp       r13d,10
       jl        short M02_L06
       mov       rcx,r14
       mov       rdx,r15
       mov       r8d,r13d
       call      qword ptr [7FFE3A914F48]
       jmp       short M02_L08
M02_L06:
       mov       rcx,r14
       mov       rdx,r15
       mov       r8d,r13d
       call      qword ptr [7FFE3A914F60]
       jmp       short M02_L08
M02_L07:
       mov       rcx,r14
       mov       rdx,r15
       mov       r8d,r13d
       call      qword ptr [7FFE3A87E370]; System.Globalization.Ordinal.EqualsIgnoreCase_Scalar(Char ByRef, Char ByRef, Int32)
M02_L08:
       test      eax,eax
       jne       near ptr M02_L39
M02_L09:
       mov       rcx,[rsi+68]
       test      rcx,rcx
       jne       near ptr M02_L22
       xor       edx,edx
       xor       r8d,r8d
M02_L10:
       cmp       ebx,r8d
       jne       short M02_L14
       test      r8d,r8d
       je        near ptr M02_L40
       cmp       r8d,8
       jl        short M02_L12
       cmp       r8d,10
       jl        short M02_L11
       mov       rcx,r14
       call      qword ptr [7FFE3A914F48]
       jmp       short M02_L13
M02_L11:
       mov       rcx,r14
       call      qword ptr [7FFE3A914F60]
       jmp       short M02_L13
M02_L12:
       mov       rcx,r14
       call      qword ptr [7FFE3A87E370]; System.Globalization.Ordinal.EqualsIgnoreCase_Scalar(Char ByRef, Char ByRef, Int32)
M02_L13:
       test      eax,eax
       jne       near ptr M02_L40
M02_L14:
       mov       rcx,[rsi+58]
       test      rcx,rcx
       jne       near ptr M02_L23
       xor       r12d,r12d
       xor       eax,eax
M02_L15:
       cmp       ebx,eax
       jne       short M02_L19
       test      eax,eax
       je        near ptr M02_L58
       cmp       eax,8
       jl        short M02_L17
       cmp       eax,10
       jl        short M02_L16
       mov       rcx,r14
       mov       rdx,r12
       mov       [rbp+24],eax
       mov       r8d,eax
       call      qword ptr [7FFE3A914F48]
       jmp       short M02_L18
M02_L16:
       mov       rcx,r14
       mov       rdx,r12
       mov       [rbp+24],eax
       mov       r8d,eax
       call      qword ptr [7FFE3A914F60]
       jmp       short M02_L18
M02_L17:
       mov       rcx,r14
       mov       rdx,r12
       mov       [rbp+24],eax
       mov       r8d,eax
       call      qword ptr [7FFE3A87E370]; System.Globalization.Ordinal.EqualsIgnoreCase_Scalar(Char ByRef, Char ByRef, Int32)
M02_L18:
       test      eax,eax
       mov       eax,[rbp+24]
       jne       near ptr M02_L58
M02_L19:
       mov       rcx,[rsi+20]
       test      rcx,rcx
       jne       short M02_L24
       xor       edx,edx
       xor       r10d,r10d
M02_L20:
       cmp       r10d,ebx
       jg        near ptr M02_L28
       cmp       r10d,8
       jl        short M02_L26
       cmp       r10d,10
       jl        short M02_L25
       mov       [rbp+24],eax
       mov       rcx,r14
       mov       [rbp+20],r10d
       mov       r8d,r10d
       call      qword ptr [7FFE3A914F48]
       jmp       short M02_L27
M02_L21:
       lea       r15,[rcx+0C]
       mov       r13d,[rcx+8]
       jmp       near ptr M02_L05
M02_L22:
       lea       rdx,[rcx+0C]
       mov       r8d,[rcx+8]
       jmp       near ptr M02_L10
M02_L23:
       lea       r12,[rcx+0C]
       mov       eax,[rcx+8]
       jmp       near ptr M02_L15
M02_L24:
       lea       rdx,[rcx+0C]
       mov       r10d,[rcx+8]
       jmp       short M02_L20
M02_L25:
       mov       [rbp+24],eax
       mov       rcx,r14
       mov       [rbp+20],r10d
       mov       r8d,r10d
       call      qword ptr [7FFE3A914F60]
       jmp       short M02_L27
M02_L26:
       mov       [rbp+24],eax
       mov       rcx,r14
       mov       [rbp+20],r10d
       mov       r8d,r10d
       call      qword ptr [7FFE3A87E370]; System.Globalization.Ordinal.EqualsIgnoreCase_Scalar(Char ByRef, Char ByRef, Int32)
M02_L27:
       test      eax,eax
       jne       near ptr M02_L41
       mov       eax,[rbp+24]
M02_L28:
       mov       rcx,[rsi+28]
       test      rcx,rcx
       jne       short M02_L30
       xor       edx,edx
       xor       r15d,r15d
M02_L29:
       cmp       r15d,ebx
       jg        short M02_L34
       cmp       r15d,8
       jl        short M02_L32
       cmp       r15d,10
       jl        short M02_L31
       mov       [rbp+24],eax
       mov       rcx,r14
       mov       r8d,r15d
       call      qword ptr [7FFE3A914F48]
       jmp       short M02_L33
M02_L30:
       lea       rdx,[rcx+0C]
       mov       r15d,[rcx+8]
       jmp       short M02_L29
M02_L31:
       mov       [rbp+24],eax
       mov       rcx,r14
       mov       r8d,r15d
       call      qword ptr [7FFE3A914F60]
       jmp       short M02_L33
M02_L32:
       mov       [rbp+24],eax
       mov       rcx,r14
       mov       r8d,r15d
       call      qword ptr [7FFE3A87E370]; System.Globalization.Ordinal.EqualsIgnoreCase_Scalar(Char ByRef, Char ByRef, Int32)
M02_L33:
       test      eax,eax
       jne       near ptr M02_L49
M02_L34:
       xor       eax,eax
       mov       [rdi],rax
       mov       r8,1B4CE631D13B
       cmp       [rbp+8],r8
       je        short M02_L35
       call      CORINFO_HELP_FAIL_FAST
M02_L35:
       nop
       lea       rsp,[rbp+68]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M02_L36:
       call      qword ptr [7FFE3A915ED8]
       test      eax,eax
       jne       short M02_L38
       jmp       near ptr M02_L03
M02_L37:
       call      qword ptr [7FFE3A915ED8]
       test      eax,eax
       je        near ptr M02_L04
M02_L38:
       mov       [rbp+10],r14
       mov       [rbp+18],ebx
       lea       rdx,[rbp+10]
       lea       rcx,[rbp+28]
       call      qword ptr [7FFE3A687738]; System.MemoryExtensions.<Trim>g__TrimFallback|273_0(System.ReadOnlySpan`1<Char>)
       mov       r14,[rbp+28]
       mov       ebx,[rbp+30]
       jmp       near ptr M02_L04
M02_L39:
       mov       rcx,7FF0000000000000
       mov       [rdi],rcx
       jmp       near ptr M02_L60
M02_L40:
       mov       rcx,0FFF0000000000000
       mov       [rdi],rcx
       jmp       near ptr M02_L60
M02_L41:
       mov       esi,[rbp+20]
       mov       ecx,esi
       lea       r14,[r14+rcx*2]
       sub       ebx,esi
       cmp       ebx,r13d
       jne       short M02_L45
       test      r13d,r13d
       je        short M02_L39
       cmp       r13d,8
       jge       short M02_L42
       mov       rcx,r14
       mov       rdx,r15
       mov       r8d,r13d
       call      qword ptr [7FFE3A87E370]; System.Globalization.Ordinal.EqualsIgnoreCase_Scalar(Char ByRef, Char ByRef, Int32)
       jmp       short M02_L44
M02_L42:
       cmp       r13d,10
       jl        short M02_L43
       mov       rcx,r14
       mov       rdx,r15
       mov       r8d,r13d
       call      qword ptr [7FFE3A914F48]
       jmp       short M02_L44
M02_L43:
       mov       rcx,r14
       mov       rdx,r15
       mov       r8d,r13d
       call      qword ptr [7FFE3A914F60]
M02_L44:
       test      eax,eax
       jne       short M02_L39
M02_L45:
       mov       esi,[rbp+24]
       cmp       ebx,esi
       jne       near ptr M02_L34
       test      esi,esi
       je        near ptr M02_L58
       cmp       esi,8
       jge       short M02_L46
       mov       rcx,r14
       mov       rdx,r12
       mov       r8d,esi
       call      qword ptr [7FFE3A87E370]; System.Globalization.Ordinal.EqualsIgnoreCase_Scalar(Char ByRef, Char ByRef, Int32)
       jmp       short M02_L48
M02_L46:
       cmp       esi,10
       jl        short M02_L47
       mov       rcx,r14
       mov       rdx,r12
       mov       r8d,esi
       call      qword ptr [7FFE3A914F48]
       jmp       short M02_L48
M02_L47:
       mov       rcx,r14
       mov       rdx,r12
       mov       r8d,esi
       call      qword ptr [7FFE3A914F60]
M02_L48:
       test      eax,eax
       je        near ptr M02_L34
       jmp       near ptr M02_L58
M02_L49:
       mov       ecx,r15d
       lea       rcx,[r14+rcx*2]
       mov       edx,ebx
       sub       edx,r15d
       mov       r15d,[rbp+24]
       cmp       edx,r15d
       jne       short M02_L53
       test      r15d,r15d
       je        near ptr M02_L58
       cmp       r15d,8
       jge       short M02_L50
       mov       rdx,r12
       mov       r8d,r15d
       call      qword ptr [7FFE3A87E370]; System.Globalization.Ordinal.EqualsIgnoreCase_Scalar(Char ByRef, Char ByRef, Int32)
       jmp       short M02_L52
M02_L50:
       cmp       r15d,10
       jl        short M02_L51
       mov       rdx,r12
       mov       r8d,r15d
       call      qword ptr [7FFE3A914F48]
       jmp       short M02_L52
M02_L51:
       mov       rdx,r12
       mov       r8d,r15d
       call      qword ptr [7FFE3A914F60]
M02_L52:
       test      eax,eax
       jne       near ptr M02_L58
M02_L53:
       cmp       byte ptr [rsi+12E],0
       je        near ptr M02_L34
       mov       [rbp+10],r14
       mov       [rbp+18],ebx
       lea       rcx,[rbp+10]
       mov       edx,2D
       call      qword ptr [7FFE3A915998]
       test      eax,eax
       je        near ptr M02_L34
       test      ebx,ebx
       jne       short M02_L54
       call      qword ptr [7FFE3A3B7198]
       int       3
M02_L54:
       lea       rcx,[r14+2]
       lea       edx,[rbx-1]
       cmp       edx,r15d
       jne       near ptr M02_L34
       test      r15d,r15d
       je        short M02_L58
       cmp       r15d,8
       jge       short M02_L55
       mov       rdx,r12
       mov       r8d,r15d
       call      qword ptr [7FFE3A87E370]; System.Globalization.Ordinal.EqualsIgnoreCase_Scalar(Char ByRef, Char ByRef, Int32)
       jmp       short M02_L57
M02_L55:
       cmp       r15d,10
       jl        short M02_L56
       mov       rdx,r12
       mov       r8d,r15d
       call      qword ptr [7FFE3A914F48]
       jmp       short M02_L57
M02_L56:
       mov       rdx,r12
       mov       r8d,r15d
       call      qword ptr [7FFE3A914F60]
M02_L57:
       test      eax,eax
       je        near ptr M02_L34
M02_L58:
       mov       rcx,0FFF8000000000000
       mov       [rdi],rcx
       jmp       short M02_L60
M02_L59:
       lea       rcx,[rbp+48]
       call      qword ptr [7FFE3A9159B0]
       vmovsd    qword ptr [rdi],xmm0
M02_L60:
       mov       eax,1
       mov       r8,1B4CE631D13B
       cmp       [rbp+8],r8
       je        short M02_L61
       call      CORINFO_HELP_FAIL_FAST
M02_L61:
       nop
       lea       rsp,[rbp+68]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M02_L62:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1526
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.NumericExtensionsBenchmark.TryParseInvariantDoubleValid()
       push      rsi
       push      rbx
       sub       rsp,38
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rsp+20],xmm4
       xor       eax,eax
       mov       [rsp+30],rax
       mov       rbx,rcx
       mov       rsi,2583DE9142C
       mov       rcx,217A9000100
       mov       rcx,[rcx]
       call      qword ptr [7FFE3A7C56B0]; System.Globalization.NumberFormatInfo.<GetInstance>g__GetProviderNonNull|58_0(System.IFormatProvider)
       mov       r8,rax
       mov       [rsp+20],rsi
       mov       dword ptr [rsp+28],9
       lea       rcx,[rsp+20]
       lea       r9,[rsp+30]
       mov       edx,0E7
       call      qword ptr [7FFE3A84E400]; System.Number.TryParseFloat[[System.Char, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Char>, System.Globalization.NumberStyles, System.Globalization.NumberFormatInfo, Double ByRef)
       mov       rcx,[rbx+90]
       mov       [rcx+4C],al
       vmovsd    xmm0,qword ptr [rsp+30]
       mov       rax,[rbx+90]
       vmovsd    qword ptr [rax+10],xmm0
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 127
```
```assembly
; System.Globalization.NumberFormatInfo.<GetInstance>g__GetProviderNonNull|58_0(System.IFormatProvider)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rax,offset MT_System.Globalization.CultureInfo
       cmp       [rbx],rax
       jne       short M01_L00
       mov       rax,[rbx+18]
       test      rax,rax
       je        short M01_L00
       add       rsp,20
       pop       rbx
       ret
M01_L00:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Globalization.NumberFormatInfo
       call      qword ptr [7FFE3A216850]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       jne       short M01_L01
       mov       rcx,rbx
       mov       r11,7FFE3A1609C0
       mov       rdx,2583DE86A68
       call      qword ptr [r11]
       mov       rdx,rax
       mov       rcx,offset MT_System.Globalization.NumberFormatInfo
       call      qword ptr [7FFE3A216850]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       jne       short M01_L01
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFE3A435DD0]; System.Globalization.NumberFormatInfo.get_CurrentInfo()
M01_L01:
       add       rsp,20
       pop       rbx
       ret
; Total bytes of code 129
```
```assembly
; System.Number.TryParseFloat[[System.Char, System.Private.CoreLib],[System.Double, System.Private.CoreLib]](System.ReadOnlySpan`1<Char>, System.Globalization.NumberStyles, System.Globalization.NumberFormatInfo, Double ByRef)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0A8
       lea       rbp,[rsp+30]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp+10],ymm4
       vmovdqu   ymmword ptr [rbp+30],ymm4
       vmovdqu   ymmword ptr [rbp+50],ymm4
       xor       eax,eax
       mov       [rbp+70],rax
       mov       rax,73D88C5B01A1
       mov       [rbp+8],rax
       mov       rbx,rcx
       mov       rsi,r8
       mov       r8d,edx
       mov       rdi,r9
       test      [rsp],esp
       sub       rsp,310
       lea       rdx,[rsp+30]
       mov       byte ptr [rbp+62],3
       mov       [rbp+68],rdx
       mov       dword ptr [rbp+70],301
       cmp       dword ptr [rbp+70],0
       jbe       near ptr M02_L58
       mov       rdx,[rbp+68]
       mov       byte ptr [rdx],0
       mov       r14,[rbx]
       mov       r15d,[rbx+8]
       mov       [rbp+50],r14
       mov       r13,r14
       mov       [rbp+48],r13
       mov       [rsp+20],rsi
       mov       rdx,[rbp+48]
       mov       ecx,r15d
       lea       rdx,[rdx+rcx*2]
       lea       rcx,[rbp+48]
       lea       r9,[rbp+58]
       call      qword ptr [7FFE3A84E430]; System.Number.TryParseNumber[[System.Char, System.Private.CoreLib]](Char* ByRef, Char*, System.Globalization.NumberStyles, NumberBuffer ByRef, System.Globalization.NumberFormatInfo)
       test      eax,eax
       je        short M02_L01
       mov       rcx,[rbp+48]
       sub       rcx,r13
       mov       rdx,rcx
       shr       rdx,3F
       add       rcx,rdx
       sar       rcx,1
       cmp       ecx,r15d
       jge       short M02_L00
       mov       [rbp+20],r14
       mov       [rbp+28],r15d
       lea       rcx,[rbp+20]
       mov       rdx,[rbp+48]
       sub       rdx,r13
       mov       rax,rdx
       shr       rax,3F
       add       rdx,rax
       sar       rdx,1
       call      qword ptr [7FFE3A8E5BD8]
       test      eax,eax
       je        short M02_L01
M02_L00:
       xor       ecx,ecx
       mov       [rbp+50],rcx
       mov       ecx,1
       jmp       short M02_L02
M02_L01:
       xor       ecx,ecx
M02_L02:
       xor       eax,eax
       mov       [rbp+50],rax
       test      ecx,ecx
       je        short M02_L07
       cmp       dword ptr [rbp+58],0
       je        near ptr M02_L55
       mov       ecx,[rbp+5C]
       cmp       ecx,0FFFFFEBC
       jl        near ptr M02_L55
       cmp       ecx,135
       jg        near ptr M02_L56
       lea       rcx,[rbp+58]
       call      qword ptr [7FFE3A84E478]; System.Number.NumberToFloatingPointBits[[System.Double, System.Private.CoreLib]](NumberBuffer ByRef)
       vmovq     xmm0,rax
M02_L03:
       cmp       byte ptr [rbp+60],0
       jne       near ptr M02_L57
M02_L04:
       vmovsd    qword ptr [rdi],xmm0
M02_L05:
       mov       eax,1
       mov       r8,73D88C5B01A1
       cmp       [rbp+8],r8
       je        short M02_L06
       call      CORINFO_HELP_FAIL_FAST
M02_L06:
       nop
       lea       rsp,[rbp+78]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M02_L07:
       mov       r14,[rbx]
       mov       ebx,[rbx+8]
       test      ebx,ebx
       je        short M02_L08
       movzx     ecx,word ptr [r14]
       call      qword ptr [7FFE3A7CEDC0]; System.Char.IsWhiteSpace(Char)
       test      eax,eax
       jne       short M02_L09
       lea       ecx,[rbx-1]
       movzx     ecx,word ptr [r14+rcx*2]
       call      qword ptr [7FFE3A7CEDC0]; System.Char.IsWhiteSpace(Char)
       test      eax,eax
       jne       short M02_L09
M02_L08:
       mov       [rbp+38],r14
       mov       [rbp+40],ebx
       jmp       short M02_L10
M02_L09:
       mov       [rbp+20],r14
       mov       [rbp+28],ebx
       lea       rdx,[rbp+20]
       lea       rcx,[rbp+38]
       call      qword ptr [7FFE3A657738]; System.MemoryExtensions.<Trim>g__TrimFallback|273_0(System.ReadOnlySpan`1<Char>)
M02_L10:
       mov       rbx,[rbp+38]
       mov       r14d,[rbp+40]
       mov       rcx,[rsi+60]
       test      rcx,rcx
       jne       short M02_L11
       xor       r15d,r15d
       xor       r13d,r13d
       jmp       short M02_L12
M02_L11:
       lea       r15,[rcx+0C]
       mov       r13d,[rcx+8]
M02_L12:
       cmp       r14d,r13d
       jne       short M02_L17
       test      r13d,r13d
       je        short M02_L16
       cmp       r13d,8
       jge       short M02_L13
       mov       rcx,rbx
       mov       rdx,r15
       mov       r8d,r13d
       call      qword ptr [7FFE3A8E50F8]
       jmp       short M02_L15
M02_L13:
       cmp       r13d,10
       jl        short M02_L14
       mov       rcx,rbx
       mov       rdx,r15
       mov       r8d,r13d
       call      qword ptr [7FFE3A8E50B0]
       jmp       short M02_L15
M02_L14:
       mov       rcx,rbx
       mov       rdx,r15
       mov       r8d,r13d
       call      qword ptr [7FFE3A8E50C8]
M02_L15:
       test      eax,eax
       je        short M02_L17
M02_L16:
       mov       rax,7FF0000000000000
       mov       [rdi],rax
       jmp       near ptr M02_L05
M02_L17:
       mov       rcx,[rsi+68]
       test      rcx,rcx
       jne       short M02_L18
       xor       edx,edx
       xor       r8d,r8d
       jmp       short M02_L19
M02_L18:
       lea       rdx,[rcx+0C]
       mov       r8d,[rcx+8]
M02_L19:
       cmp       r14d,r8d
       jne       short M02_L24
       test      r8d,r8d
       je        short M02_L23
       cmp       r8d,8
       jge       short M02_L20
       mov       rcx,rbx
       call      qword ptr [7FFE3A8E50F8]
       jmp       short M02_L22
M02_L20:
       cmp       r8d,10
       jl        short M02_L21
       mov       rcx,rbx
       call      qword ptr [7FFE3A8E50B0]
       jmp       short M02_L22
M02_L21:
       mov       rcx,rbx
       call      qword ptr [7FFE3A8E50C8]
M02_L22:
       test      eax,eax
       je        short M02_L24
M02_L23:
       mov       rax,0FFF0000000000000
       mov       [rdi],rax
       jmp       near ptr M02_L05
M02_L24:
       mov       rcx,[rsi+58]
       test      rcx,rcx
       jne       short M02_L25
       xor       r12d,r12d
       xor       eax,eax
       jmp       short M02_L26
M02_L25:
       lea       r12,[rcx+0C]
       mov       eax,[rcx+8]
M02_L26:
       cmp       r14d,eax
       jne       short M02_L30
       test      eax,eax
       je        near ptr M02_L52
       cmp       eax,8
       jge       short M02_L27
       mov       rcx,rbx
       mov       rdx,r12
       mov       [rbp+34],eax
       mov       r8d,eax
       call      qword ptr [7FFE3A8E50F8]
       jmp       short M02_L29
M02_L27:
       cmp       eax,10
       jl        short M02_L28
       mov       rcx,rbx
       mov       rdx,r12
       mov       [rbp+34],eax
       mov       r8d,eax
       call      qword ptr [7FFE3A8E50B0]
       jmp       short M02_L29
M02_L28:
       mov       rcx,rbx
       mov       rdx,r12
       mov       [rbp+34],eax
       mov       r8d,eax
       call      qword ptr [7FFE3A8E50C8]
M02_L29:
       test      eax,eax
       mov       eax,[rbp+34]
       jne       near ptr M02_L52
M02_L30:
       mov       rcx,[rsi+20]
       test      rcx,rcx
       jne       short M02_L31
       xor       edx,edx
       xor       r10d,r10d
       mov       [rbp+34],eax
       jmp       short M02_L32
M02_L31:
       lea       rdx,[rcx+0C]
       mov       r10d,[rcx+8]
       mov       [rbp+34],eax
M02_L32:
       vmovdqu   xmm0,xmmword ptr [rbp+38]
       vmovdqu   xmmword ptr [rbp+20],xmm0
       mov       [rbp+10],rdx
       mov       [rbp+30],r10d
       mov       [rbp+18],r10d
       lea       rcx,[rbp+20]
       lea       rdx,[rbp+10]
       mov       r8d,5
       call      qword ptr [7FFE3A8E5A28]
       test      eax,eax
       je        near ptr M02_L40
       mov       esi,[rbp+30]
       cmp       esi,r14d
       jg        near ptr M02_L47
       mov       ecx,esi
       lea       rbx,[rbx+rcx*2]
       sub       r14d,esi
       cmp       r14d,r13d
       jne       short M02_L36
       test      r13d,r13d
       je        near ptr M02_L16
       cmp       r13d,8
       jge       short M02_L33
       mov       rcx,rbx
       mov       rdx,r15
       mov       r8d,r13d
       call      qword ptr [7FFE3A8E50F8]
       jmp       short M02_L35
M02_L33:
       cmp       r13d,10
       jl        short M02_L34
       mov       rcx,rbx
       mov       rdx,r15
       mov       r8d,r13d
       call      qword ptr [7FFE3A8E50B0]
       jmp       short M02_L35
M02_L34:
       mov       rcx,rbx
       mov       rdx,r15
       mov       r8d,r13d
       call      qword ptr [7FFE3A8E50C8]
M02_L35:
       test      eax,eax
       jne       near ptr M02_L16
M02_L36:
       mov       esi,[rbp+34]
       cmp       r14d,esi
       jne       near ptr M02_L53
       test      esi,esi
       je        near ptr M02_L52
       cmp       esi,8
       jge       short M02_L37
       mov       rcx,rbx
       mov       rdx,r12
       mov       r8d,esi
       call      qword ptr [7FFE3A8E50F8]
       jmp       short M02_L39
M02_L37:
       cmp       esi,10
       jl        short M02_L38
       mov       rcx,rbx
       mov       rdx,r12
       mov       r8d,esi
       call      qword ptr [7FFE3A8E50B0]
       jmp       short M02_L39
M02_L38:
       mov       rcx,rbx
       mov       rdx,r12
       mov       r8d,esi
       call      qword ptr [7FFE3A8E50C8]
M02_L39:
       test      eax,eax
       je        near ptr M02_L53
       jmp       near ptr M02_L52
M02_L40:
       mov       rcx,[rsi+28]
       test      rcx,rcx
       jne       short M02_L41
       xor       edx,edx
       xor       r15d,r15d
       jmp       short M02_L42
M02_L41:
       lea       rdx,[rcx+0C]
       mov       r15d,[rcx+8]
M02_L42:
       vmovdqu   xmm0,xmmword ptr [rbp+38]
       vmovdqu   xmmword ptr [rbp+20],xmm0
       mov       [rbp+10],rdx
       mov       [rbp+18],r15d
       lea       rcx,[rbp+20]
       lea       rdx,[rbp+10]
       mov       r8d,5
       call      qword ptr [7FFE3A8E5A28]
       test      eax,eax
       je        near ptr M02_L53
       cmp       r15d,r14d
       jg        near ptr M02_L47
       mov       ecx,r15d
       lea       rcx,[rbx+rcx*2]
       mov       edx,r14d
       sub       edx,r15d
       mov       r15d,[rbp+34]
       cmp       edx,r15d
       jne       short M02_L46
       test      r15d,r15d
       je        near ptr M02_L52
       cmp       r15d,8
       jge       short M02_L43
       mov       rdx,r12
       mov       r8d,r15d
       call      qword ptr [7FFE3A8E50F8]
       jmp       short M02_L45
M02_L43:
       cmp       r15d,10
       jl        short M02_L44
       mov       rdx,r12
       mov       r8d,r15d
       call      qword ptr [7FFE3A8E50B0]
       jmp       short M02_L45
M02_L44:
       mov       rdx,r12
       mov       r8d,r15d
       call      qword ptr [7FFE3A8E50C8]
M02_L45:
       test      eax,eax
       jne       near ptr M02_L52
M02_L46:
       cmp       byte ptr [rsi+12E],0
       je        near ptr M02_L53
       vmovdqu   xmm0,xmmword ptr [rbp+38]
       vmovdqu   xmmword ptr [rbp+20],xmm0
       lea       rcx,[rbp+20]
       mov       edx,2D
       call      qword ptr [7FFE3A8E5A58]
       test      eax,eax
       je        short M02_L53
       test      r14d,r14d
       jne       short M02_L48
M02_L47:
       call      qword ptr [7FFE3A387198]
       int       3
M02_L48:
       lea       rcx,[rbx+2]
       lea       edx,[r14-1]
       cmp       edx,r15d
       jne       short M02_L53
       test      r15d,r15d
       je        short M02_L52
       cmp       r15d,8
       jge       short M02_L49
       mov       rdx,r12
       mov       r8d,r15d
       call      qword ptr [7FFE3A8E50F8]
       jmp       short M02_L51
M02_L49:
       cmp       r15d,10
       jl        short M02_L50
       mov       rdx,r12
       mov       r8d,r15d
       call      qword ptr [7FFE3A8E50B0]
       jmp       short M02_L51
M02_L50:
       mov       rdx,r12
       mov       r8d,r15d
       call      qword ptr [7FFE3A8E50C8]
M02_L51:
       test      eax,eax
       je        short M02_L53
M02_L52:
       mov       rax,0FFF8000000000000
       mov       [rdi],rax
       jmp       near ptr M02_L05
M02_L53:
       xor       eax,eax
       mov       [rdi],rax
       mov       r8,73D88C5B01A1
       cmp       [rbp+8],r8
       je        short M02_L54
       call      CORINFO_HELP_FAIL_FAST
M02_L54:
       nop
       lea       rsp,[rbp+78]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M02_L55:
       vxorps    xmm0,xmm0,xmm0
       jmp       near ptr M02_L03
M02_L56:
       vmovsd    xmm0,qword ptr [7FFE3A2C7DA0]
       jmp       near ptr M02_L03
M02_L57:
       vxorps    xmm0,xmm0,[7FFE3A2C7DB0]
       jmp       near ptr M02_L04
M02_L58:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1465
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.NumericExtensionsBenchmark.TryParseInvariantIntInvalid()
       push      rsi
       push      rbx
       sub       rsp,38
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rsp+20],xmm4
       xor       eax,eax
       mov       [rsp+30],rax
       mov       rbx,rcx
       mov       rsi,26B201B142C
       mov       rcx,22A8B000100
       mov       rcx,[rcx]
       call      qword ptr [7FFE3A7F56B0]; System.Globalization.NumberFormatInfo.<GetInstance>g__GetProviderNonNull|58_0(System.IFormatProvider)
       mov       r8,rax
       mov       [rsp+20],rsi
       mov       dword ptr [rsp+28],7
       lea       rcx,[rsp+20]
       lea       r9,[rsp+30]
       mov       edx,7
       call      qword ptr [7FFE3A466040]; System.Number.TryParseBinaryIntegerStyle[[System.Char, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]](System.ReadOnlySpan`1<Char>, System.Globalization.NumberStyles, System.Globalization.NumberFormatInfo, Int32 ByRef)
       test      eax,eax
       sete      al
       movzx     eax,al
       mov       rcx,[rbx+90]
       mov       [rcx+4C],al
       mov       eax,[rsp+30]
       mov       rcx,[rbx+90]
       mov       [rcx+38],eax
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 131
```
```assembly
; System.Globalization.NumberFormatInfo.<GetInstance>g__GetProviderNonNull|58_0(System.IFormatProvider)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rax,offset MT_System.Globalization.CultureInfo
       cmp       [rbx],rax
       jne       short M01_L00
       mov       rax,[rbx+18]
       test      rax,rax
       je        short M01_L00
       add       rsp,20
       pop       rbx
       ret
M01_L00:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Globalization.NumberFormatInfo
       call      qword ptr [7FFE3A246850]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       jne       short M01_L01
       mov       rcx,rbx
       mov       r11,7FFE3A1909C0
       mov       rdx,26B201A6A68
       call      qword ptr [r11]
       mov       rdx,rax
       mov       rcx,offset MT_System.Globalization.NumberFormatInfo
       call      qword ptr [7FFE3A246850]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       jne       short M01_L01
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFE3A465DD0]; System.Globalization.NumberFormatInfo.get_CurrentInfo()
M01_L01:
       add       rsp,20
       pop       rbx
       ret
; Total bytes of code 129
```
```assembly
; System.Number.TryParseBinaryIntegerStyle[[System.Char, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]](System.ReadOnlySpan`1<Char>, System.Globalization.NumberStyles, System.Globalization.NumberFormatInfo, Int32 ByRef)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,48
       xor       eax,eax
       mov       [rsp+28],rax
       mov       ebx,edx
       mov       rdi,r8
       mov       rsi,r9
       mov       rbp,[rcx]
       mov       r14d,[rcx+8]
       test      r14d,r14d
       je        short M02_L02
       xor       r15d,r15d
       movzx     r13d,word ptr [rbp]
       test      bl,1
       je        short M02_L00
       cmp       r13d,20
       je        short M02_L04
       lea       ecx,[r13-9]
       cmp       ecx,4
       jbe       short M02_L04
M02_L00:
       xor       r12d,r12d
       test      bl,4
       je        short M02_L01
       cmp       byte ptr [rdi+12D],0
       je        short M02_L07
       cmp       r13d,2D
       je        short M02_L05
       cmp       r13d,2B
       je        short M02_L06
M02_L01:
       xor       edi,edi
       xor       ecx,ecx
       lea       eax,[r13-30]
       cmp       eax,9
       jbe       near ptr M02_L18
M02_L02:
       xor       eax,eax
       mov       [rsi],eax
       mov       eax,1
M02_L03:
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
M02_L04:
       inc       r15d
       cmp       r15d,r14d
       jae       short M02_L02
       mov       ecx,r15d
       movzx     r13d,word ptr [rbp+rcx*2]
       mov       ecx,r13d
       call      qword ptr [7FFE3A466058]; System.Number.IsWhite(UInt32)
       test      eax,eax
       jne       short M02_L04
       jmp       short M02_L00
M02_L05:
       mov       r12d,1
       inc       r15d
       cmp       r15d,r14d
       jae       short M02_L02
       jmp       short M02_L08
M02_L06:
       inc       r15d
       cmp       r15d,r14d
       jae       short M02_L02
       jmp       short M02_L08
M02_L07:
       cmp       byte ptr [rdi+12E],0
       je        short M02_L09
       cmp       r13d,2D
       jne       short M02_L09
       mov       r12d,1
       inc       r15d
       cmp       r15d,r14d
       jae       short M02_L02
M02_L08:
       mov       r8d,r15d
       movzx     r13d,word ptr [rbp+r8*2]
       jmp       near ptr M02_L01
M02_L09:
       cmp       r15d,r14d
       jbe       short M02_L10
       call      qword ptr [7FFE3A3B7198]
       int       3
M02_L10:
       mov       r8d,r15d
       lea       rbp,[rbp+r8*2]
       sub       r14d,r15d
       xor       r15d,r15d
       mov       r8,[rdi+20]
       test      r8,r8
       jne       short M02_L11
       xor       edx,edx
       xor       eax,eax
       jmp       short M02_L12
M02_L11:
       lea       rdx,[r8+0C]
       mov       eax,[r8+8]
M02_L12:
       mov       r8,[rdi+28]
       test      r8,r8
       jne       short M02_L13
       xor       edi,edi
       xor       r10d,r10d
       jmp       short M02_L14
M02_L13:
       lea       rdi,[r8+0C]
       mov       r10d,[r8+8]
       mov       [rsp+3C],r10d
       mov       r10d,[rsp+3C]
M02_L14:
       test      eax,eax
       je        short M02_L15
       cmp       eax,r14d
       jg        short M02_L15
       mov       [rsp+3C],r10d
       mov       [rsp+40],eax
       mov       r8d,eax
       add       r8,r8
       mov       rcx,rbp
       call      qword ptr [7FFE3A24FBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       test      eax,eax
       mov       r10d,[rsp+3C]
       jne       short M02_L16
M02_L15:
       test      r10d,r10d
       je        near ptr M02_L01
       jmp       short M02_L17
M02_L16:
       mov       r15d,[rsp+40]
       cmp       r15d,r14d
       jae       near ptr M02_L02
       mov       r8d,r15d
       movzx     r13d,word ptr [rbp+r8*2]
       jmp       near ptr M02_L01
M02_L17:
       cmp       r10d,r14d
       jg        near ptr M02_L01
       mov       [rsp+3C],r10d
       mov       r8d,r10d
       add       r8,r8
       mov       rcx,rbp
       mov       rdx,rdi
       call      qword ptr [7FFE3A24FBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       test      eax,eax
       je        near ptr M02_L01
       mov       r12d,1
       mov       r15d,[rsp+3C]
       cmp       r15d,r14d
       jae       near ptr M02_L02
       mov       eax,r15d
       movzx     r13d,word ptr [rbp+rax*2]
       jmp       near ptr M02_L01
M02_L18:
       cmp       r13d,30
       jne       short M02_L20
M02_L19:
       inc       r15d
       cmp       r15d,r14d
       jae       short M02_L21
       mov       eax,r15d
       movzx     r13d,word ptr [rbp+rax*2]
       cmp       r13d,30
       je        short M02_L19
       lea       eax,[r13-30]
       cmp       eax,9
       mov       [rsp+44],ecx
       ja        near ptr M02_L29
M02_L20:
       add       r13d,0FFFFFFD0
       mov       ecx,r13d
       mov       r13d,ecx
       inc       r15d
       mov       ecx,9
       jmp       short M02_L23
M02_L21:
       mov       r13d,ecx
       jmp       near ptr M02_L31
M02_L22:
       cmp       r15d,r14d
       jae       near ptr M02_L31
       mov       eax,r15d
       movzx     eax,word ptr [rbp+rax*2]
       lea       edx,[rax-30]
       cmp       edx,9
       ja        near ptr M02_L26
       inc       r15d
       lea       r13d,[r13+r13*4]
       add       r13d,r13d
       add       eax,0FFFFFFD0
       add       r13d,eax
M02_L23:
       dec       ecx
       jne       short M02_L22
       cmp       r15d,r14d
       jae       near ptr M02_L31
       mov       ecx,r15d
       movzx     eax,word ptr [rbp+rcx*2]
       lea       ecx,[rax-30]
       cmp       ecx,9
       ja        short M02_L25
       inc       r15d
       cmp       r13d,0CCCCCCC
       setg      dil
       movzx     edi,dil
       lea       r13d,[r13+r13*4]
       add       r13d,r13d
       add       eax,0FFFFFFD0
       add       r13d,eax
       test      r12d,r12d
       setne     cl
       movzx     ecx,cl
       add       ecx,7FFFFFFF
       mov       [rsp+44],r13d
       cmp       r13d,ecx
       seta      cl
       movzx     ecx,cl
       or        ecx,edi
       movzx     edi,cl
       cmp       r15d,r14d
       jae       short M02_L30
M02_L24:
       cmp       r15d,r14d
       jae       near ptr M02_L36
       mov       ecx,r15d
       movzx     eax,word ptr [rbp+rcx*2]
       lea       ecx,[rax-30]
       cmp       ecx,9
       mov       r13d,eax
       jbe       short M02_L27
       jmp       short M02_L29
M02_L25:
       mov       [rsp+44],r13d
       mov       r13d,eax
       jmp       short M02_L29
M02_L26:
       mov       [rsp+44],r13d
       mov       r13d,eax
       jmp       short M02_L29
M02_L27:
       mov       edi,1
       inc       r15d
       cmp       r15d,r14d
       jb        short M02_L24
M02_L28:
       xor       eax,eax
       mov       [rsi],eax
       mov       eax,2
       jmp       near ptr M02_L03
M02_L29:
       mov       ecx,r13d
       call      qword ptr [7FFE3A466058]; System.Number.IsWhite(UInt32)
       test      eax,eax
       je        short M02_L35
       jmp       short M02_L32
M02_L30:
       test      edi,edi
       mov       r13d,[rsp+44]
       jne       short M02_L28
M02_L31:
       mov       eax,r13d
       neg       eax
       test      r12d,r12d
       cmove     eax,r13d
       mov       [rsi],eax
       xor       eax,eax
       jmp       near ptr M02_L03
M02_L32:
       test      bl,2
       je        near ptr M02_L02
M02_L33:
       inc       r15d
       cmp       r15d,r14d
       jge       short M02_L34
       cmp       r15d,r14d
       jae       short M02_L36
       mov       ecx,r15d
       movzx     ecx,word ptr [rbp+rcx*2]
       call      qword ptr [7FFE3A466058]; System.Number.IsWhite(UInt32)
       test      eax,eax
       jne       short M02_L33
M02_L34:
       cmp       r15d,r14d
       jae       short M02_L30
M02_L35:
       mov       [rsp+28],rbp
       mov       [rsp+30],r14d
       lea       rcx,[rsp+28]
       mov       edx,r15d
       call      qword ptr [7FFE3A9151B8]
       test      eax,eax
       jne       short M02_L30
       jmp       near ptr M02_L02
M02_L36:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 909
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.NumericExtensionsBenchmark.TryParseInvariantIntValid()
       push      rsi
       push      rbx
       sub       rsp,38
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rsp+20],xmm4
       xor       eax,eax
       mov       [rsp+30],rax
       mov       rbx,rcx
       mov       rsi,2C10249142C
       mov       rcx,2806D400100
       mov       rcx,[rcx]
       call      qword ptr [7FFE3A7D56B0]; System.Globalization.NumberFormatInfo.<GetInstance>g__GetProviderNonNull|58_0(System.IFormatProvider)
       mov       r8,rax
       mov       [rsp+20],rsi
       mov       dword ptr [rsp+28],5
       lea       rcx,[rsp+20]
       lea       r9,[rsp+30]
       mov       edx,7
       call      qword ptr [7FFE3A446040]; System.Number.TryParseBinaryIntegerStyle[[System.Char, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]](System.ReadOnlySpan`1<Char>, System.Globalization.NumberStyles, System.Globalization.NumberFormatInfo, Int32 ByRef)
       test      eax,eax
       sete      al
       movzx     eax,al
       mov       rcx,[rbx+90]
       mov       [rcx+4C],al
       mov       eax,[rsp+30]
       mov       rcx,[rbx+90]
       mov       [rcx+38],eax
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 131
```
```assembly
; System.Globalization.NumberFormatInfo.<GetInstance>g__GetProviderNonNull|58_0(System.IFormatProvider)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rax,offset MT_System.Globalization.CultureInfo
       cmp       [rbx],rax
       jne       short M01_L00
       mov       rax,[rbx+18]
       test      rax,rax
       je        short M01_L00
       add       rsp,20
       pop       rbx
       ret
M01_L00:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Globalization.NumberFormatInfo
       call      qword ptr [7FFE3A226850]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       jne       short M01_L01
       mov       rcx,rbx
       mov       r11,7FFE3A1709C0
       mov       rdx,2C102486A68
       call      qword ptr [r11]
       mov       rdx,rax
       mov       rcx,offset MT_System.Globalization.NumberFormatInfo
       call      qword ptr [7FFE3A226850]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       jne       short M01_L01
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFE3A445DD0]; System.Globalization.NumberFormatInfo.get_CurrentInfo()
M01_L01:
       add       rsp,20
       pop       rbx
       ret
; Total bytes of code 129
```
```assembly
; System.Number.TryParseBinaryIntegerStyle[[System.Char, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]](System.ReadOnlySpan`1<Char>, System.Globalization.NumberStyles, System.Globalization.NumberFormatInfo, Int32 ByRef)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,38
       xor       eax,eax
       mov       [rsp+20],rax
       mov       ebx,edx
       mov       rdi,r8
       mov       rsi,r9
       mov       rbp,[rcx]
       mov       r14d,[rcx+8]
       test      r14d,r14d
       je        near ptr M02_L08
       xor       r15d,r15d
       movzx     r13d,word ptr [rbp]
       test      bl,1
       je        short M02_L00
       cmp       r13d,20
       je        near ptr M02_L07
       lea       ecx,[r13-9]
       cmp       ecx,4
       jbe       near ptr M02_L07
M02_L00:
       xor       r12d,r12d
       test      bl,4
       je        short M02_L01
       cmp       byte ptr [rdi+12D],0
       je        near ptr M02_L11
       cmp       r13d,2D
       je        near ptr M02_L09
       cmp       r13d,2B
       je        near ptr M02_L10
M02_L01:
       xor       edi,edi
       xor       ecx,ecx
       lea       eax,[r13-30]
       cmp       eax,9
       ja        near ptr M02_L08
       cmp       r13d,30
       je        near ptr M02_L22
M02_L02:
       add       r13d,0FFFFFFD0
       mov       ecx,r13d
       mov       r13d,ecx
       inc       r15d
       cmp       r15d,r14d
       jae       short M02_L04
       mov       ecx,8
M02_L03:
       cmp       r15d,r14d
       jae       near ptr M02_L35
       mov       eax,r15d
       movzx     eax,word ptr [rbp+rax*2]
       lea       edx,[rax-30]
       cmp       edx,9
       ja        near ptr M02_L29
       inc       r15d
       lea       r13d,[r13+r13*4]
       add       r13d,r13d
       add       r13d,edx
       dec       ecx
       je        near ptr M02_L24
       cmp       r15d,r14d
       jb        short M02_L03
M02_L04:
       mov       eax,r13d
       neg       eax
       test      r12d,r12d
       cmove     eax,r13d
       mov       [rsi],eax
       xor       eax,eax
M02_L05:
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
M02_L06:
       mov       ecx,r15d
       movzx     r13d,word ptr [rbp+rcx*2]
       mov       ecx,r13d
       call      qword ptr [7FFE3A446058]; System.Number.IsWhite(UInt32)
       test      eax,eax
       je        near ptr M02_L00
M02_L07:
       inc       r15d
       cmp       r15d,r14d
       jb        short M02_L06
M02_L08:
       xor       eax,eax
       mov       [rsi],eax
       mov       eax,1
       jmp       short M02_L05
M02_L09:
       mov       r12d,1
       inc       r15d
       cmp       r15d,r14d
       jae       short M02_L08
       jmp       short M02_L12
M02_L10:
       inc       r15d
       cmp       r15d,r14d
       jae       short M02_L08
       jmp       short M02_L12
M02_L11:
       cmp       byte ptr [rdi+12E],0
       je        short M02_L13
       cmp       r13d,2D
       jne       short M02_L13
       mov       r12d,1
       inc       r15d
       cmp       r15d,r14d
       jae       short M02_L08
M02_L12:
       mov       r8d,r15d
       movzx     r13d,word ptr [rbp+r8*2]
       jmp       near ptr M02_L01
M02_L13:
       cmp       r15d,r14d
       jbe       short M02_L14
       call      qword ptr [7FFE3A397198]
       int       3
M02_L14:
       mov       r8d,r15d
       lea       rbp,[rbp+r8*2]
       sub       r14d,r15d
       xor       r15d,r15d
       mov       r8,[rdi+20]
       test      r8,r8
       jne       short M02_L15
       xor       edx,edx
       xor       eax,eax
       jmp       short M02_L16
M02_L15:
       lea       rdx,[r8+0C]
       mov       eax,[r8+8]
M02_L16:
       mov       r8,[rdi+28]
       test      r8,r8
       jne       short M02_L17
       xor       edi,edi
       xor       r10d,r10d
       jmp       short M02_L18
M02_L17:
       lea       rdi,[r8+0C]
       mov       r10d,[r8+8]
       mov       [rsp+30],r10d
       mov       r10d,[rsp+30]
M02_L18:
       test      eax,eax
       je        short M02_L19
       cmp       eax,r14d
       jg        short M02_L19
       mov       [rsp+30],r10d
       mov       [rsp+34],eax
       mov       r8d,eax
       add       r8,r8
       mov       rcx,rbp
       call      qword ptr [7FFE3A22FBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       test      eax,eax
       mov       r10d,[rsp+30]
       jne       short M02_L20
M02_L19:
       test      r10d,r10d
       je        near ptr M02_L01
       jmp       short M02_L21
M02_L20:
       mov       r15d,[rsp+34]
       cmp       r15d,r14d
       jae       near ptr M02_L08
       mov       r8d,r15d
       movzx     r13d,word ptr [rbp+r8*2]
       jmp       near ptr M02_L01
M02_L21:
       cmp       r10d,r14d
       jg        near ptr M02_L01
       mov       [rsp+30],r10d
       mov       r8d,r10d
       add       r8,r8
       mov       rcx,rbp
       mov       rdx,rdi
       call      qword ptr [7FFE3A22FBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       test      eax,eax
       je        near ptr M02_L01
       mov       r12d,1
       mov       r15d,[rsp+30]
       cmp       r15d,r14d
       jae       near ptr M02_L08
       mov       eax,r15d
       movzx     r13d,word ptr [rbp+rax*2]
       jmp       near ptr M02_L01
M02_L22:
       inc       r15d
       cmp       r15d,r14d
       jae       short M02_L23
       mov       eax,r15d
       movzx     r13d,word ptr [rbp+rax*2]
       cmp       r13d,30
       je        short M02_L22
       lea       eax,[r13-30]
       cmp       eax,9
       ja        near ptr M02_L26
       jmp       near ptr M02_L02
M02_L23:
       mov       r13d,ecx
       jmp       near ptr M02_L04
M02_L24:
       cmp       r15d,r14d
       jae       near ptr M02_L04
       mov       eax,r15d
       movzx     eax,word ptr [rbp+rax*2]
       lea       ecx,[rax-30]
       cmp       ecx,9
       ja        near ptr M02_L29
       inc       r15d
       cmp       r13d,0CCCCCCC
       setg      dil
       movzx     edi,dil
       lea       r13d,[r13+r13*4]
       add       r13d,r13d
       add       eax,0FFFFFFD0
       add       r13d,eax
       test      r12d,r12d
       setne     cl
       movzx     ecx,cl
       add       ecx,7FFFFFFF
       cmp       r13d,ecx
       seta      cl
       movzx     ecx,cl
       or        ecx,edi
       movzx     edi,cl
       cmp       r15d,r14d
       jae       short M02_L30
M02_L25:
       cmp       r15d,r14d
       jae       near ptr M02_L35
       mov       ecx,r15d
       movzx     eax,word ptr [rbp+rcx*2]
       lea       ecx,[rax-30]
       cmp       ecx,9
       jbe       short M02_L27
       jmp       short M02_L29
M02_L26:
       mov       eax,r13d
       mov       r13d,ecx
       jmp       short M02_L29
M02_L27:
       mov       edi,1
       inc       r15d
       cmp       r15d,r14d
       jb        short M02_L25
M02_L28:
       xor       eax,eax
       mov       [rsi],eax
       mov       eax,2
       jmp       near ptr M02_L05
M02_L29:
       mov       ecx,eax
       call      qword ptr [7FFE3A446058]; System.Number.IsWhite(UInt32)
       test      eax,eax
       je        short M02_L34
       jmp       short M02_L31
M02_L30:
       test      edi,edi
       jne       short M02_L28
       jmp       near ptr M02_L04
M02_L31:
       test      bl,2
       je        near ptr M02_L08
M02_L32:
       inc       r15d
       cmp       r15d,r14d
       jge       short M02_L33
       cmp       r15d,r14d
       jae       short M02_L35
       mov       ecx,r15d
       movzx     ecx,word ptr [rbp+rcx*2]
       call      qword ptr [7FFE3A446058]; System.Number.IsWhite(UInt32)
       test      eax,eax
       jne       short M02_L32
M02_L33:
       cmp       r15d,r14d
       jae       short M02_L30
M02_L34:
       mov       [rsp+20],rbp
       mov       [rsp+28],r14d
       lea       rcx,[rsp+20]
       mov       edx,r15d
       call      qword ptr [7FFE3A8F55A8]
       test      eax,eax
       jne       short M02_L30
       jmp       near ptr M02_L08
M02_L35:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 929
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.NumericExtensionsBenchmark.RoundToNearestMultiple()
       mov       rax,[rcx+90]
       mov       dword ptr [rax+38],30
       ret
; Total bytes of code 15
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.NumericExtensionsBenchmark.ToWords()
       push      rbp
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,38
       lea       rbp,[rsp+60]
       xor       eax,eax
       mov       [rbp-30],rax
       mov       [rbp-38],rax
       mov       rbx,rcx
       mov       esi,[rbx+1C0]
       test      esi,esi
       je        near ptr M00_L59
       test      esi,esi
       jl        near ptr M00_L60
       mov       rcx,2166F801DE0
       mov       rcx,[rcx]
       cmp       qword ptr [rcx+8],0
       jne       near ptr M00_L62
       mov       rdi,[rcx+18]
M00_L00:
       mov       rcx,offset MT_Microsoft.Extensions.ObjectPool.DefaultObjectPool<System.Text.StringBuilder>
       cmp       [rdi],rcx
       jne       near ptr M00_L67
       mov       rcx,[rdi+20]
       mov       [rbp-30],rcx
       cmp       qword ptr [rbp-30],0
       je        near ptr M00_L57
       lea       rcx,[rdi+20]
       mov       r8,[rbp-30]
       test      rcx,rcx
       je        near ptr M00_L63
       xor       edx,edx
       call      00007FFE99E657D0
       cmp       rax,[rbp-30]
       jne       near ptr M00_L57
M00_L01:
       mov       rdi,[rbp-30]
M00_L02:
       xor       ecx,ecx
       mov       [rbp-30],rcx
M00_L03:
       mov       [rbp-40],rdi
       mov       ecx,esi
       imul      rcx,431BDE83
       shr       rcx,32
       test      ecx,ecx
       jg        near ptr M00_L32
M00_L04:
       mov       edx,10624DD3
       mov       eax,edx
       imul      esi
       mov       r14d,edx
       shr       r14d,1F
       sar       edx,6
       add       r14d,edx
       test      r14d,r14d
       jg        near ptr M00_L13
M00_L05:
       mov       edx,51EB851F
       mov       eax,edx
       imul      esi
       mov       r14d,edx
       shr       r14d,1F
       sar       edx,5
       add       r14d,edx
       test      r14d,r14d
       jg        near ptr M00_L20
M00_L06:
       test      esi,esi
       jle       near ptr M00_L11
       mov       eax,[rdi+1C]
       add       eax,[rdi+18]
       test      eax,eax
       jg        near ptr M00_L27
M00_L07:
       cmp       esi,14
       jl        near ptr M00_L30
       mov       edx,66666667
       mov       eax,edx
       imul      esi
       mov       r14d,edx
       shr       r14d,1F
       sar       edx,2
       add       r14d,edx
       mov       r8,2166F801DE8
       mov       r8,[r8]
       cmp       r14d,0A
       jae       near ptr M00_L51
       mov       ecx,r14d
       mov       r8,[r8+rcx*8+10]
       test      r8,r8
       je        short M00_L09
       lea       rdx,[r8+0C]
       mov       r8d,[r8+8]
       test      r8d,r8d
       je        short M00_L09
       mov       rcx,[rdi+8]
       mov       eax,[rdi+18]
       lea       r15d,[rax+r8]
       cmp       r15d,[rcx+8]
       ja        near ptr M00_L52
       cdqe
       lea       rcx,[rcx+rax*2+10]
       cmp       r8d,2
       jle       near ptr M00_L50
       mov       r8d,r8d
       add       r8,r8
       call      qword ptr [7FFE3A245818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M00_L08:
       mov       [rdi+18],r15d
M00_L09:
       lea       ecx,[r14+r14*4]
       add       ecx,ecx
       sub       esi,ecx
       test      esi,esi
       jle       short M00_L11
       mov       ecx,[rdi+18]
       mov       edx,ecx
       mov       rax,[rdi+8]
       mov       r8d,[rax+8]
       cmp       r8d,edx
       jbe       near ptr M00_L53
       cmp       edx,r8d
       jae       near ptr M00_L51
       mov       word ptr [rax+rdx*2+10],2D
       inc       ecx
       mov       [rdi+18],ecx
M00_L10:
       mov       r8,2166F801DF0
       mov       r14,[r8]
       cmp       esi,14
       jae       near ptr M00_L51
       mov       r8d,esi
       mov       rdx,[r14+r8*8+10]
       test      rdx,rdx
       je        short M00_L11
       mov       r8d,[rdx+8]
       add       rdx,0C
       mov       rcx,rdi
       call      qword ptr [7FFE3A3BF150]; System.Text.StringBuilder.Append(Char ByRef, Int32)
M00_L11:
       mov       rcx,rdi
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A432200]; System.Text.StringBuilder.ToString()
       mov       rsi,rax
       mov       r14d,[rsi+8]
       test      r14d,r14d
       je        short M00_L12
       movzx     ecx,word ptr [rsi+0C]
       call      qword ptr [7FFE3A7FEDC0]; System.Char.IsWhiteSpace(Char)
       test      eax,eax
       jne       near ptr M00_L54
       lea       ecx,[r14-1]
       cmp       ecx,r14d
       jae       near ptr M00_L51
       movzx     ecx,word ptr [rsi+rcx*2+0C]
       call      qword ptr [7FFE3A7FEDC0]; System.Char.IsWhiteSpace(Char)
       test      eax,eax
       jne       near ptr M00_L54
M00_L12:
       mov       r14,rsi
       jmp       near ptr M00_L55
M00_L13:
       mov       ecx,r14d
       call      qword ptr [7FFE3A87E2B0]; DotNetTips.Spargine.Extensions.NumericExtensions.ToWords(Int32)
       cmp       [rdi],dil
       test      rax,rax
       je        short M00_L15
       lea       rdx,[rax+0C]
       mov       r8d,[rax+8]
       test      r8d,r8d
       je        short M00_L15
       mov       rcx,[rdi+8]
       mov       eax,[rdi+18]
       lea       r15d,[rax+r8]
       cmp       r15d,[rcx+8]
       ja        near ptr M00_L34
       cdqe
       lea       rcx,[rcx+rax*2+10]
       cmp       r8d,2
       jle       near ptr M00_L33
       mov       r8d,r8d
       add       r8,r8
       call      qword ptr [7FFE3A245818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M00_L14:
       mov       [rdi+18],r15d
M00_L15:
       mov       ecx,[rdi+18]
       mov       edx,ecx
       mov       rax,[rdi+8]
       mov       r8d,[rax+8]
       cmp       r8d,edx
       jbe       near ptr M00_L35
       mov       word ptr [rax+rdx*2+10],20
       inc       ecx
       mov       [rdi+18],ecx
M00_L16:
       call      qword ptr [7FFE3A87E340]; DotNetTips.Spargine.Extensions.Properties.Resources.get_Thousand()
       test      rax,rax
       je        short M00_L18
       lea       rdx,[rax+0C]
       mov       r8d,[rax+8]
       test      r8d,r8d
       je        short M00_L18
       mov       rcx,[rdi+8]
       mov       eax,[rdi+18]
       lea       r15d,[rax+r8]
       cmp       r15d,[rcx+8]
       ja        near ptr M00_L37
       cdqe
       lea       rcx,[rcx+rax*2+10]
       cmp       r8d,2
       jle       near ptr M00_L36
       mov       r8d,r8d
       add       r8,r8
       call      qword ptr [7FFE3A245818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M00_L17:
       mov       [rdi+18],r15d
M00_L18:
       mov       ecx,[rdi+18]
       mov       edx,ecx
       mov       rax,[rdi+8]
       mov       r8d,[rax+8]
       cmp       r8d,edx
       jbe       near ptr M00_L38
       mov       word ptr [rax+rdx*2+10],20
       inc       ecx
       mov       [rdi+18],ecx
M00_L19:
       imul      eax,r14d,3E8
       sub       esi,eax
       jmp       near ptr M00_L05
M00_L20:
       mov       ecx,r14d
       call      qword ptr [7FFE3A87E2B0]; DotNetTips.Spargine.Extensions.NumericExtensions.ToWords(Int32)
       cmp       [rdi],dil
       test      rax,rax
       je        short M00_L22
       lea       rdx,[rax+0C]
       mov       r8d,[rax+8]
       test      r8d,r8d
       je        short M00_L22
       mov       rcx,[rdi+8]
       mov       eax,[rdi+18]
       lea       r15d,[rax+r8]
       cmp       r15d,[rcx+8]
       ja        near ptr M00_L40
       cdqe
       lea       rcx,[rcx+rax*2+10]
       cmp       r8d,2
       jle       near ptr M00_L39
       mov       r8d,r8d
       add       r8,r8
       call      qword ptr [7FFE3A245818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M00_L21:
       mov       [rdi+18],r15d
M00_L22:
       mov       ecx,[rdi+18]
       mov       edx,ecx
       mov       rax,[rdi+8]
       mov       r8d,[rax+8]
       cmp       r8d,edx
       jbe       near ptr M00_L41
       cmp       edx,r8d
       jae       near ptr M00_L51
       mov       word ptr [rax+rdx*2+10],20
       inc       ecx
       mov       [rdi+18],ecx
M00_L23:
       call      qword ptr [7FFE3A87E358]; DotNetTips.Spargine.Extensions.Properties.Resources.get_Hundred()
       test      rax,rax
       je        short M00_L25
       lea       rdx,[rax+0C]
       mov       r8d,[rax+8]
       test      r8d,r8d
       je        short M00_L25
       mov       rcx,[rdi+8]
       mov       eax,[rdi+18]
       lea       r15d,[rax+r8]
       cmp       r15d,[rcx+8]
       ja        near ptr M00_L43
       cdqe
       lea       rcx,[rcx+rax*2+10]
       cmp       r8d,2
       jle       near ptr M00_L42
       mov       r8d,r8d
       add       r8,r8
       call      qword ptr [7FFE3A245818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M00_L24:
       mov       [rdi+18],r15d
M00_L25:
       mov       ecx,[rdi+18]
       mov       edx,ecx
       mov       rax,[rdi+8]
       mov       r8d,[rax+8]
       cmp       r8d,edx
       jbe       near ptr M00_L44
       cmp       edx,r8d
       jae       near ptr M00_L51
       mov       word ptr [rax+rdx*2+10],20
       inc       ecx
       mov       [rdi+18],ecx
M00_L26:
       imul      eax,r14d,64
       sub       esi,eax
       jmp       near ptr M00_L06
M00_L27:
       call      qword ptr [7FFE3A87E388]; DotNetTips.Spargine.Extensions.Properties.Resources.get_AndLowerCase()
       test      rax,rax
       je        short M00_L29
       lea       rdx,[rax+0C]
       mov       r8d,[rax+8]
       test      r8d,r8d
       je        short M00_L29
       mov       rcx,[rdi+8]
       mov       eax,[rdi+18]
       lea       r14d,[rax+r8]
       cmp       r14d,[rcx+8]
       ja        near ptr M00_L46
       cdqe
       lea       rcx,[rcx+rax*2+10]
       cmp       r8d,2
       jle       near ptr M00_L45
       mov       r8d,r8d
       add       r8,r8
       call      qword ptr [7FFE3A245818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M00_L28:
       mov       [rdi+18],r14d
M00_L29:
       mov       ecx,[rdi+18]
       mov       edx,ecx
       mov       rax,[rdi+8]
       mov       r8d,[rax+8]
       cmp       r8d,edx
       jbe       near ptr M00_L47
       cmp       edx,r8d
       jae       near ptr M00_L51
       mov       word ptr [rax+rdx*2+10],20
       inc       ecx
       mov       [rdi+18],ecx
       jmp       near ptr M00_L07
M00_L30:
       mov       r8,2166F801DF0
       mov       r14,[r8]
       cmp       esi,14
       jae       near ptr M00_L51
       mov       r8d,esi
       mov       r8,[r14+r8*8+10]
       test      r8,r8
       je        near ptr M00_L11
       lea       rdx,[r8+0C]
       mov       r8d,[r8+8]
       test      r8d,r8d
       je        near ptr M00_L11
       mov       rcx,[rdi+8]
       mov       eax,[rdi+18]
       lea       esi,[rax+r8]
       cmp       esi,[rcx+8]
       ja        near ptr M00_L49
       cdqe
       lea       rcx,[rcx+rax*2+10]
       cmp       r8d,2
       jle       near ptr M00_L48
       mov       r8d,r8d
       add       r8,r8
       call      qword ptr [7FFE3A245818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M00_L31:
       mov       [rdi+18],esi
       jmp       near ptr M00_L11
M00_L32:
       mov       ecx,esi
       imul      rcx,431BDE83
       shr       rcx,32
       call      qword ptr [7FFE3A87E2B0]; DotNetTips.Spargine.Extensions.NumericExtensions.ToWords(Int32)
       mov       rdx,rax
       mov       rcx,rdi
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       mov       rcx,rax
       mov       edx,20
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF180]; System.Text.StringBuilder.Append(Char)
       mov       r14,rax
       call      qword ptr [7FFE3A87E328]
       mov       rdx,rax
       mov       rcx,r14
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       mov       rcx,rax
       mov       edx,20
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF180]; System.Text.StringBuilder.Append(Char)
       mov       eax,esi
       imul      rax,431BDE83
       shr       rax,32
       imul      eax,0F4240
       sub       esi,eax
       jmp       near ptr M00_L04
M00_L33:
       movzx     eax,word ptr [rdx]
       mov       [rcx],ax
       cmp       r8d,2
       jne       near ptr M00_L14
       movzx     edx,word ptr [rdx+2]
       mov       [rcx+2],dx
       jmp       near ptr M00_L14
M00_L34:
       mov       rcx,rdi
       call      qword ptr [7FFE3A3BF1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       jmp       near ptr M00_L15
M00_L35:
       mov       rcx,rdi
       mov       edx,20
       call      qword ptr [7FFE3A3BF3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       jmp       near ptr M00_L16
M00_L36:
       movzx     eax,word ptr [rdx]
       mov       [rcx],ax
       cmp       r8d,2
       jne       near ptr M00_L17
       movzx     edx,word ptr [rdx+2]
       mov       [rcx+2],dx
       jmp       near ptr M00_L17
M00_L37:
       mov       rcx,rdi
       call      qword ptr [7FFE3A3BF1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       jmp       near ptr M00_L18
M00_L38:
       mov       rcx,rdi
       mov       edx,20
       call      qword ptr [7FFE3A3BF3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       jmp       near ptr M00_L19
M00_L39:
       movzx     eax,word ptr [rdx]
       mov       [rcx],ax
       cmp       r8d,2
       jne       near ptr M00_L21
       movzx     edx,word ptr [rdx+2]
       mov       [rcx+2],dx
       jmp       near ptr M00_L21
M00_L40:
       mov       rcx,rdi
       call      qword ptr [7FFE3A3BF1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       jmp       near ptr M00_L22
M00_L41:
       mov       rcx,rdi
       mov       edx,20
       call      qword ptr [7FFE3A3BF3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       jmp       near ptr M00_L23
M00_L42:
       movzx     eax,word ptr [rdx]
       mov       [rcx],ax
       cmp       r8d,2
       jne       near ptr M00_L24
       movzx     edx,word ptr [rdx+2]
       mov       [rcx+2],dx
       jmp       near ptr M00_L24
M00_L43:
       mov       rcx,rdi
       call      qword ptr [7FFE3A3BF1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       jmp       near ptr M00_L25
M00_L44:
       mov       rcx,rdi
       mov       edx,20
       call      qword ptr [7FFE3A3BF3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       jmp       near ptr M00_L26
M00_L45:
       movzx     eax,word ptr [rdx]
       mov       [rcx],ax
       cmp       r8d,2
       jne       near ptr M00_L28
       movzx     edx,word ptr [rdx+2]
       mov       [rcx+2],dx
       jmp       near ptr M00_L28
M00_L46:
       mov       rcx,rdi
       call      qword ptr [7FFE3A3BF1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       jmp       near ptr M00_L29
M00_L47:
       mov       rcx,rdi
       mov       edx,20
       call      qword ptr [7FFE3A3BF3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       jmp       near ptr M00_L07
M00_L48:
       movzx     eax,word ptr [rdx]
       mov       [rcx],ax
       cmp       r8d,2
       jne       near ptr M00_L31
       movzx     edx,word ptr [rdx+2]
       mov       [rcx+2],dx
       jmp       near ptr M00_L31
M00_L49:
       mov       rcx,rdi
       call      qword ptr [7FFE3A3BF1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       jmp       near ptr M00_L11
M00_L50:
       movzx     eax,word ptr [rdx]
       mov       [rcx],ax
       cmp       r8d,2
       jne       near ptr M00_L08
       movzx     edx,word ptr [rdx+2]
       mov       [rcx+2],dx
       jmp       near ptr M00_L08
M00_L51:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L52:
       mov       rcx,rdi
       call      qword ptr [7FFE3A3BF1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       jmp       near ptr M00_L09
M00_L53:
       mov       rcx,rdi
       mov       edx,2D
       call      qword ptr [7FFE3A3BF3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       jmp       near ptr M00_L10
M00_L54:
       mov       rcx,rsi
       mov       edx,3
       call      qword ptr [7FFE3A915FF8]
       mov       r14,rax
M00_L55:
       mov       rcx,2166F801DE0
       mov       rcx,[rcx]
       call      qword ptr [7FFE3A5D4078]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].get_Value()
       mov       rsi,rax
       mov       rcx,rdi
       xor       edx,edx
       call      qword ptr [7FFE3A874EE8]; System.Text.StringBuilder.set_Length(Int32)
       mov       rcx,offset MT_Microsoft.Extensions.ObjectPool.DefaultObjectPool<System.Text.StringBuilder>
       cmp       [rsi],rcx
       jne       near ptr M00_L68
       mov       rcx,rsi
       mov       rdx,rdi
       call      qword ptr [7FFE3A874F00]; Microsoft.Extensions.ObjectPool.DefaultObjectPool`1[[System.__Canon, System.Private.CoreLib]].ReturnCore(System.__Canon)
M00_L56:
       mov       [rbp-38],r14
       mov       rcx,[rbx+90]
       lea       r8,[rbp-38]
       mov       rdx,7FFE3A8DF2B8
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A87E838]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,38
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L57:
       mov       r14,[rdi+18]
       mov       r15,[r14+18]
       lea       rdx,[rbp-30]
       mov       rcx,r15
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A874D98]; System.Collections.Concurrent.ConcurrentQueueSegment`1[[System.__Canon, System.Private.CoreLib]].TryDequeue(System.__Canon ByRef)
       test      eax,eax
       je        short M00_L64
M00_L58:
       add       rdi,2C
       lock dec  dword ptr [rdi]
       jmp       near ptr M00_L01
M00_L59:
       call      qword ptr [7FFE3A87E2C8]; DotNetTips.Spargine.Extensions.Properties.Resources.get_Zero()
       mov       r14,rax
       jmp       short M00_L56
M00_L60:
       call      qword ptr [7FFE3A87E2E0]
       mov       r14,rax
       mov       ecx,1
       call      qword ptr [7FFE3A246670]; System.String.FastAllocateString(IntPtr)
       mov       rdi,rax
       mov       word ptr [rdi+0C],20
       mov       ecx,esi
       neg       ecx
       jns       short M00_L61
       call      qword ptr [7FFE3A9175E8]
       int       3
M00_L61:
       call      qword ptr [7FFE3A87E2B0]; DotNetTips.Spargine.Extensions.NumericExtensions.ToWords(Int32)
       mov       r8,rax
       mov       rdx,rdi
       mov       rcx,r14
       call      qword ptr [7FFE3A247828]; System.String.Concat(System.String, System.String, System.String)
       mov       r14,rax
       jmp       near ptr M00_L56
M00_L62:
       call      qword ptr [7FFE3A5D40D8]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       mov       rdi,rax
       jmp       near ptr M00_L00
M00_L63:
       call      qword ptr [7FFE3A915DB8]
       int       3
M00_L64:
       cmp       qword ptr [r15+10],0
       jne       short M00_L65
       xor       edx,edx
       mov       [rbp-30],rdx
       jmp       short M00_L66
M00_L65:
       lea       rdx,[rbp-30]
       mov       rcx,r14
       call      qword ptr [7FFE3A916310]
       test      eax,eax
       jne       near ptr M00_L58
M00_L66:
       mov       rax,[rdi+8]
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       rdi,rax
       jmp       near ptr M00_L02
M00_L67:
       mov       rcx,rdi
       mov       rax,[rdi]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       mov       rdi,rax
       jmp       near ptr M00_L03
M00_L68:
       mov       rcx,rsi
       mov       rdx,rdi
       mov       rax,[rsi]
       mov       rax,[rax+40]
       call      qword ptr [rax+28]
       jmp       near ptr M00_L56
       sub       rsp,28
       mov       rcx,2166F801DE0
       mov       rcx,[rcx]
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A5D4078]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].get_Value()
       mov       r14,rax
       mov       rdx,[rbp-40]
       cmp       [rdx],dl
       mov       rcx,rdx
       xor       edx,edx
       call      qword ptr [7FFE3A874EE8]; System.Text.StringBuilder.set_Length(Int32)
       mov       rcx,offset MT_Microsoft.Extensions.ObjectPool.DefaultObjectPool<System.Text.StringBuilder>
       cmp       [r14],rcx
       jne       short M00_L69
       mov       rcx,r14
       mov       rdx,[rbp-40]
       call      qword ptr [7FFE3A874F00]; Microsoft.Extensions.ObjectPool.DefaultObjectPool`1[[System.__Canon, System.Private.CoreLib]].ReturnCore(System.__Canon)
       jmp       short M00_L70
M00_L69:
       mov       rcx,r14
       mov       rdx,[rbp-40]
       mov       rax,[r14]
       mov       rax,[rax+40]
       call      qword ptr [rax+28]
M00_L70:
       nop
       add       rsp,28
       ret
; Total bytes of code 2335
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M01_L11
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M01_L11
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       ja        short M01_L02
       test      r8b,18
       je        short M01_L01
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rdx,[rax-8]
       mov       [r10-8],rdx
M01_L00:
       vzeroupper
       ret
M01_L01:
       test      r8b,4
       je        near ptr M01_L09
       mov       r8d,[rdx]
       mov       [rcx],r8d
       mov       edx,[rax-4]
       mov       [r10-4],edx
       jmp       short M01_L00
M01_L02:
       cmp       r8,40
       ja        short M01_L05
M01_L03:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        short M01_L08
M01_L04:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
       jmp       short M01_L00
M01_L05:
       cmp       r8,800
       ja        near ptr M01_L12
       cmp       r8,100
       jae       short M01_L10
M01_L06:
       mov       r9,r8
       shr       r9,6
M01_L07:
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M01_L07
       and       r8,3F
       cmp       r8,10
       ja        short M01_L03
       jmp       short M01_L04
M01_L08:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M01_L04
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M01_L04
M01_L09:
       test      r8,r8
       je        near ptr M01_L00
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        near ptr M01_L00
       movsx     r8,word ptr [rax-2]
       mov       [r10-2],r8w
       jmp       near ptr M01_L00
M01_L10:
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
       jmp       near ptr M01_L06
M01_L11:
       cmp       rcx,rdx
       jne       short M01_L12
       cmp       [rdx],dl
       jmp       near ptr M01_L00
M01_L12:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFE3A2466E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 336
```
```assembly
; System.Text.StringBuilder.Append(Char ByRef, Int32)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       test      r8d,r8d
       je        short M02_L01
       mov       rcx,[rbx+8]
       mov       eax,[rbx+18]
       lea       esi,[rax+r8]
       cmp       esi,[rcx+8]
       ja        short M02_L03
       cdqe
       lea       rcx,[rcx+rax*2+10]
       cmp       r8d,2
       jle       short M02_L02
       mov       r8d,r8d
       add       r8,r8
       call      qword ptr [7FFE3A245818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M02_L00:
       mov       [rbx+18],esi
M02_L01:
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M02_L02:
       movzx     eax,word ptr [rdx]
       mov       [rcx],ax
       cmp       r8d,2
       jne       short M02_L00
       movzx     edx,word ptr [rdx+2]
       mov       [rcx+2],dx
       jmp       short M02_L00
M02_L03:
       mov       rcx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFE3A3BF1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
; Total bytes of code 102
```
```assembly
; System.Text.StringBuilder.ToString()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       edx,[rbx+1C]
       add       edx,[rbx+18]
       je        short M03_L02
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFE99EC4D30
       mov       rsi,rax
M03_L00:
       mov       r8d,[rbx+18]
       test      r8d,r8d
       jle       short M03_L01
       mov       rdx,[rbx+8]
       mov       ecx,[rbx+1C]
       lea       eax,[r8+rcx]
       cmp       eax,[rsi+8]
       ja        short M03_L03
       cmp       [rdx+8],r8d
       jb        short M03_L03
       movsxd    rcx,ecx
       lea       rcx,[rsi+rcx*2+0C]
       movsxd    r8,r8d
       add       r8,r8
       add       rdx,10
       call      qword ptr [7FFE3A245818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M03_L01:
       mov       rbx,[rbx+10]
       test      rbx,rbx
       jne       short M03_L00
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M03_L02:
       mov       rax,257045E0008
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M03_L03:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       ecx,19655
       mov       rdx,7FFE3A184000
       call      qword ptr [7FFE3A467798]
       mov       rbx,rax
       call      qword ptr [7FFE3A915FC8]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFE3A46DA70]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 201
```
```assembly
; System.Char.IsWhiteSpace(Char)
       movzx     ecx,cx
       cmp       ecx,100
       jge       short M04_L00
       mov       eax,ecx
       mov       rcx,7FFE8CBF6C20
       test      byte ptr [rcx+rax],80
       setne     al
       movzx     eax,al
       ret
M04_L00:
       jmp       qword ptr [7FFE3A915FE0]
; Total bytes of code 40
```
```assembly
; DotNetTips.Spargine.Extensions.NumericExtensions.ToWords(Int32)
; 		if (value == 0)
; 		^^^^^^^^^^^^^^^
; 			return Resources.Zero;
; 			^^^^^^^^^^^^^^^^^^^^^^
; 		if (value < 0)
; 		^^^^^^^^^^^^^^
; 			return string.Concat(Resources.Minus, ControlChars.Space.ToString(), ToWords(Math.Abs(value)));
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		var sb = _stringBuilderPool.Value.Get();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			if ((value / 1000000) > 0)
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				_ = sb.Append(ToWords(value / 1000000)).Append(ControlChars.Space).Append(Resources.Million).Append(ControlChars.Space);
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				value %= 1000000;
; 				^^^^^^^^^^^^^^^^^
; 			if ((value / 1000) > 0)
; 			^^^^^^^^^^^^^^^^^^^^^^^
; 				_ = sb.Append(ToWords(value / 1000)).Append(ControlChars.Space).Append(Resources.Thousand).Append(ControlChars.Space);
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				value %= 1000;
; 				^^^^^^^^^^^^^^
; 			if ((value / 100) > 0)
; 			^^^^^^^^^^^^^^^^^^^^^^
; 				_ = sb.Append(ToWords(value / 100)).Append(ControlChars.Space).Append(Resources.Hundred).Append(ControlChars.Space);
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				value %= 100;
; 				^^^^^^^^^^^^^
; 			if (value > 0)
; 			^^^^^^^^^^^^^^
; 				if (sb.Length > 0)
; 				^^^^^^^^^^^^^^^^^^
; 					_ = sb.Append(Resources.AndLowerCase).Append(ControlChars.Space);
; 					^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				if (value < 20)
; 				^^^^^^^^^^^^^^^
; 					_ = sb.Append(_toWordsUnits[value]);
; 					^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 					_ = sb.Append(_toWordsTens[value / 10]);
; 					^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 					if ((value % 10) > 0)
; 					^^^^^^^^^^^^^^^^^^^^^
; 						_ = sb.Append(ControlChars.Dash).Append(_toWordsUnits[value % 10]);
; 						^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			return sb.ToString().Trim();
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 	}
; 	^
; 			_stringBuilderPool.Value.Return(sb.Clear());
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		}
; 		^
M05_L00:
       push      rbp
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       lea       rbp,[rsp+90]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqu   ymmword ptr [rbp-50],ymm4
       xor       eax,eax
       mov       [rbp-30],rax
       mov       [rbp+10],ecx
       cmp       dword ptr [rbp+10],0
       je        near ptr M05_L120
       cmp       dword ptr [rbp+10],0
       jl        near ptr M05_L121
       mov       rcx,2166F801DE0
       mov       rcx,[rcx]
       cmp       qword ptr [rcx+8],0
       jne       near ptr M05_L134
       mov       rbx,[rcx+18]
M05_L01:
       mov       rcx,offset MT_Microsoft.Extensions.ObjectPool.DefaultObjectPool<System.Text.StringBuilder>
       cmp       [rbx],rcx
       jne       near ptr M05_L139
       mov       rcx,[rbx+20]
       mov       [rbp-30],rcx
       cmp       qword ptr [rbp-30],0
       je        near ptr M05_L118
       lea       rcx,[rbx+20]
       mov       r8,[rbp-30]
       test      rcx,rcx
       je        near ptr M05_L135
       xor       edx,edx
       call      00007FFE99E657D0
       cmp       rax,[rbp-30]
       jne       near ptr M05_L118
M05_L02:
       mov       rbx,[rbp-30]
M05_L03:
       xor       ecx,ecx
       mov       [rbp-30],rcx
M05_L04:
       mov       [rbp-38],rbx
       mov       ecx,[rbp+10]
       imul      rcx,431BDE83
       shr       rcx,32
       test      ecx,ecx
       jg        near ptr M05_L85
M05_L05:
       mov       edx,10624DD3
       mov       eax,edx
       imul      dword ptr [rbp+10]
       mov       ebx,edx
       shr       ebx,1F
       sar       edx,6
       add       ebx,edx
       test      ebx,ebx
       jg        near ptr M05_L18
M05_L06:
       mov       edx,51EB851F
       mov       eax,edx
       imul      dword ptr [rbp+10]
       mov       esi,edx
       shr       esi,1F
       sar       edx,5
       add       esi,edx
       test      esi,esi
       jg        near ptr M05_L56
M05_L07:
       cmp       dword ptr [rbp+10],0
       jle       near ptr M05_L14
       mov       rbx,[rbp-38]
       mov       eax,[rbx+1C]
       add       eax,[rbx+18]
       test      eax,eax
       jle       short M05_L09
       call      qword ptr [7FFE3A87E388]; DotNetTips.Spargine.Extensions.Properties.Resources.get_AndLowerCase()
       mov       rdx,rax
       test      rdx,rdx
       je        short M05_L08
       mov       r8d,[rdx+8]
       add       rdx,0C
       mov       rcx,rbx
       call      qword ptr [7FFE3A3BF150]; System.Text.StringBuilder.Append(Char ByRef, Int32)
M05_L08:
       mov       ecx,[rbx+18]
       mov       rdx,[rbx+8]
       cmp       [rdx+8],ecx
       jbe       near ptr M05_L107
       cmp       ecx,[rdx+8]
       jae       near ptr M05_L113
       mov       word ptr [rdx+rcx*2+10],20
       inc       dword ptr [rbx+18]
M05_L09:
       cmp       dword ptr [rbp+10],14
       jl        near ptr M05_L84
       mov       edx,66666667
       mov       eax,edx
       imul      dword ptr [rbp+10]
       mov       eax,edx
       shr       eax,1F
       sar       edx,2
       add       eax,edx
       mov       rdx,2166F801DE8
       mov       r8,[rdx]
       cmp       eax,0A
       jae       near ptr M05_L113
       mov       edx,66666667
       mov       eax,edx
       imul      dword ptr [rbp+10]
       mov       ecx,edx
       shr       ecx,1F
       sar       edx,2
       add       ecx,edx
       mov       r8,[r8+rcx*8+10]
       test      r8,r8
       je        short M05_L11
       lea       rdx,[r8+0C]
       mov       esi,[r8+8]
       test      esi,esi
       je        short M05_L11
       mov       r8,[rbx+8]
       mov       edi,[rbx+18]
       lea       ecx,[rdi+rsi]
       cmp       ecx,[r8+8]
       ja        near ptr M05_L109
       movsxd    rcx,edi
       lea       rcx,[r8+rcx*2+10]
       cmp       esi,2
       jle       near ptr M05_L108
       mov       r8d,esi
       add       r8,r8
       call      qword ptr [7FFE3A245818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M05_L10:
       add       esi,edi
       mov       [rbx+18],esi
M05_L11:
       mov       edx,66666667
       mov       eax,edx
       imul      dword ptr [rbp+10]
       mov       ecx,edx
       shr       ecx,1F
       sar       edx,2
       add       ecx,edx
       lea       ecx,[rcx+rcx*4]
       add       ecx,ecx
       mov       edx,[rbp+10]
       sub       edx,ecx
       test      edx,edx
       jle       near ptr M05_L14
       mov       ecx,[rbx+18]
       mov       rdx,[rbx+8]
       cmp       [rdx+8],ecx
       jbe       near ptr M05_L110
       cmp       ecx,[rdx+8]
       jae       near ptr M05_L113
       mov       word ptr [rdx+rcx*2+10],2D
       inc       dword ptr [rbx+18]
M05_L12:
       mov       edx,66666667
       mov       eax,edx
       imul      dword ptr [rbp+10]
       mov       eax,edx
       shr       eax,1F
       sar       edx,2
       add       eax,edx
       lea       eax,[rax+rax*4]
       add       eax,eax
       mov       edx,[rbp+10]
       sub       edx,eax
       mov       rax,2166F801DF0
       mov       r14,[rax]
       cmp       edx,14
       jae       near ptr M05_L113
       mov       edx,66666667
       mov       eax,edx
       imul      dword ptr [rbp+10]
       mov       r8d,edx
       shr       r8d,1F
       sar       edx,2
       add       r8d,edx
       lea       r8d,[r8+r8*4]
       add       r8d,r8d
       mov       ecx,[rbp+10]
       sub       ecx,r8d
       mov       r8d,ecx
       mov       r8,[r14+r8*8+10]
       test      r8,r8
       je        short M05_L14
       lea       rdx,[r8+0C]
       mov       r14d,[r8+8]
       test      r14d,r14d
       je        short M05_L14
       mov       r8,[rbx+8]
       mov       esi,[rbx+18]
       lea       ecx,[rsi+r14]
       cmp       ecx,[r8+8]
       ja        near ptr M05_L112
       movsxd    rcx,esi
       lea       rcx,[r8+rcx*2+10]
       cmp       r14d,2
       jle       near ptr M05_L111
       mov       r8d,r14d
       add       r8,r8
       call      qword ptr [7FFE3A245818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M05_L13:
       add       r14d,esi
       mov       [rbx+18],r14d
M05_L14:
       mov       rbx,[rbp-38]
       mov       rcx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A432200]; System.Text.StringBuilder.ToString()
       mov       r14,rax
       cmp       dword ptr [r14+8],0
       je        short M05_L16
       movzx     ecx,word ptr [r14+0C]
       cmp       ecx,100
       jge       near ptr M05_L114
       cmp       ecx,100
       jae       near ptr M05_L113
       mov       rax,7FFE8CBF6C20
       test      byte ptr [rax+rcx],80
       jne       near ptr M05_L116
M05_L15:
       mov       ecx,[r14+8]
       dec       ecx
       cmp       ecx,[r14+8]
       jae       near ptr M05_L113
       mov       ecx,[r14+8]
       dec       ecx
       movzx     ecx,word ptr [r14+rcx*2+0C]
       cmp       ecx,100
       jge       near ptr M05_L115
       cmp       ecx,100
       jae       near ptr M05_L113
       mov       rax,7FFE8CBF6C20
       test      byte ptr [rax+rcx],80
       jne       near ptr M05_L116
M05_L16:
       mov       rcx,r14
M05_L17:
       mov       [rbp-40],rcx
       jmp       near ptr M05_L117
M05_L18:
       mov       rcx,2166F801DE0
       mov       rcx,[rcx]
       cmp       qword ptr [rcx+8],0
       jne       near ptr M05_L93
       mov       rcx,[rcx+18]
M05_L19:
       mov       rax,offset MT_Microsoft.Extensions.ObjectPool.DefaultObjectPool<System.Text.StringBuilder>
       cmp       [rcx],rax
       jne       near ptr M05_L94
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A81D0E0]; Microsoft.Extensions.ObjectPool.DefaultObjectPool`1[[System.__Canon, System.Private.CoreLib]].Get()
       mov       rsi,rax
M05_L20:
       mov       [rbp-58],rsi
       mov       edx,431BDE83
       mov       eax,edx
       imul      ebx
       mov       eax,edx
       shr       eax,1F
       sar       edx,12
       add       eax,edx
       test      eax,eax
       jg        near ptr M05_L38
M05_L21:
       mov       edx,10624DD3
       mov       eax,edx
       imul      ebx
       mov       edi,edx
       shr       edi,1F
       sar       edx,6
       add       edi,edx
       test      edi,edi
       jg        near ptr M05_L31
M05_L22:
       mov       edx,51EB851F
       mov       eax,edx
       imul      ebx
       mov       edi,edx
       shr       edi,1F
       sar       edx,5
       add       edi,edx
       test      edi,edi
       jg        near ptr M05_L34
M05_L23:
       test      ebx,ebx
       jle       near ptr M05_L27
       mov       eax,[rsi+1C]
       add       eax,[rsi+18]
       test      eax,eax
       jle       short M05_L24
       call      qword ptr [7FFE3A87E388]; DotNetTips.Spargine.Extensions.Properties.Resources.get_AndLowerCase()
       mov       rdx,rax
       mov       rcx,rsi
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       mov       ecx,[rax+18]
       mov       edx,ecx
       mov       r8,[rax+8]
       mov       r10d,[r8+8]
       cmp       r10d,edx
       jbe       near ptr M05_L43
       cmp       edx,r10d
       jae       near ptr M05_L47
       mov       word ptr [r8+rdx*2+10],20
       inc       ecx
       mov       [rax+18],ecx
M05_L24:
       cmp       ebx,14
       jl        near ptr M05_L37
       mov       edx,66666667
       mov       eax,edx
       imul      ebx
       mov       edi,edx
       shr       edi,1F
       sar       edx,2
       add       edi,edx
       mov       r8,2166F801DE8
       mov       r8,[r8]
       cmp       edi,0A
       jae       near ptr M05_L47
       mov       edx,edi
       mov       rdx,[r8+rdx*8+10]
       test      rdx,rdx
       je        short M05_L25
       mov       r8d,[rdx+8]
       add       rdx,0C
       mov       rcx,rsi
       call      qword ptr [7FFE3A3BF150]; System.Text.StringBuilder.Append(Char ByRef, Int32)
M05_L25:
       lea       ecx,[rdi+rdi*4]
       add       ecx,ecx
       sub       ebx,ecx
       test      ebx,ebx
       jle       short M05_L27
       mov       ecx,[rsi+18]
       mov       edx,ecx
       mov       rax,[rsi+8]
       mov       r8d,[rax+8]
       cmp       r8d,edx
       jbe       near ptr M05_L44
       cmp       edx,r8d
       jae       near ptr M05_L47
       mov       word ptr [rax+rdx*2+10],2D
       inc       ecx
       mov       [rsi+18],ecx
M05_L26:
       mov       r8,2166F801DF0
       mov       r14,[r8]
       cmp       ebx,14
       jae       near ptr M05_L47
       mov       r8d,ebx
       mov       rdx,[r14+r8*8+10]
       test      rdx,rdx
       je        short M05_L27
       mov       r8d,[rdx+8]
       add       rdx,0C
       mov       rcx,rsi
       call      qword ptr [7FFE3A3BF150]; System.Text.StringBuilder.Append(Char ByRef, Int32)
M05_L27:
       mov       rcx,rsi
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A432200]; System.Text.StringBuilder.ToString()
       mov       r14,rax
       cmp       dword ptr [r14+8],0
       je        short M05_L29
       movzx     ecx,word ptr [r14+0C]
       cmp       ecx,100
       jge       near ptr M05_L45
       cmp       ecx,100
       jae       near ptr M05_L47
       mov       rax,7FFE8CBF6C20
       test      byte ptr [rax+rcx],80
       jne       near ptr M05_L48
M05_L28:
       mov       ecx,[r14+8]
       dec       ecx
       cmp       ecx,[r14+8]
       jae       near ptr M05_L47
       movzx     ecx,word ptr [r14+rcx*2+0C]
       cmp       ecx,100
       jge       near ptr M05_L46
       cmp       ecx,100
       jae       near ptr M05_L47
       mov       rax,7FFE8CBF6C20
       test      byte ptr [rax+rcx],80
       jne       near ptr M05_L48
M05_L29:
       mov       r8,r14
M05_L30:
       mov       [rbp-60],r8
       jmp       near ptr M05_L49
M05_L31:
       mov       ecx,edi
       call      qword ptr [7FFE3A87E2B0]
       mov       rdx,rax
       mov       rcx,rsi
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       mov       r14,rax
       mov       ecx,[r14+18]
       mov       edx,ecx
       mov       rax,[r14+8]
       mov       r8d,[rax+8]
       cmp       r8d,edx
       jbe       near ptr M05_L39
       cmp       edx,r8d
       jae       near ptr M05_L47
       mov       word ptr [rax+rdx*2+10],20
       inc       ecx
       mov       [r14+18],ecx
M05_L32:
       call      qword ptr [7FFE3A87E340]; DotNetTips.Spargine.Extensions.Properties.Resources.get_Thousand()
       mov       rdx,rax
       mov       rcx,r14
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       mov       ecx,[rax+18]
       mov       edx,ecx
       mov       r8,[rax+8]
       mov       r10d,[r8+8]
       cmp       r10d,edx
       jbe       near ptr M05_L40
       cmp       edx,r10d
       jae       near ptr M05_L47
       mov       word ptr [r8+rdx*2+10],20
       inc       ecx
       mov       [rax+18],ecx
M05_L33:
       imul      eax,edi,3E8
       sub       ebx,eax
       jmp       near ptr M05_L22
M05_L34:
       mov       ecx,edi
       call      qword ptr [7FFE3A87E2B0]
       mov       rdx,rax
       mov       rcx,rsi
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       mov       r14,rax
       mov       ecx,[r14+18]
       mov       edx,ecx
       mov       rax,[r14+8]
       mov       r8d,[rax+8]
       cmp       r8d,edx
       jbe       near ptr M05_L41
       cmp       edx,r8d
       jae       near ptr M05_L47
       mov       word ptr [rax+rdx*2+10],20
       inc       ecx
       mov       [r14+18],ecx
M05_L35:
       call      qword ptr [7FFE3A87E358]; DotNetTips.Spargine.Extensions.Properties.Resources.get_Hundred()
       mov       rdx,rax
       mov       rcx,r14
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       mov       ecx,[rax+18]
       mov       edx,ecx
       mov       r8,[rax+8]
       mov       r10d,[r8+8]
       cmp       r10d,edx
       jbe       near ptr M05_L42
       cmp       edx,r10d
       jae       near ptr M05_L47
       mov       word ptr [r8+rdx*2+10],20
       inc       ecx
       mov       [rax+18],ecx
M05_L36:
       imul      eax,edi,64
       sub       ebx,eax
       jmp       near ptr M05_L23
M05_L37:
       mov       rdx,2166F801DF0
       mov       r14,[rdx]
       cmp       ebx,14
       jae       near ptr M05_L47
       mov       edx,ebx
       mov       rdx,[r14+rdx*8+10]
       mov       rcx,rsi
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       jmp       near ptr M05_L27
M05_L38:
       mov       edx,431BDE83
       mov       eax,edx
       imul      ebx
       mov       ecx,edx
       shr       ecx,1F
       sar       edx,12
       add       ecx,edx
       call      qword ptr [7FFE3A87E2B0]
       mov       rdx,rax
       mov       rcx,rsi
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       mov       rcx,rax
       mov       edx,20
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF180]; System.Text.StringBuilder.Append(Char)
       mov       rdi,rax
       call      qword ptr [7FFE3A87E328]
       mov       rdx,rax
       mov       rcx,rdi
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       mov       rcx,rax
       mov       edx,20
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF180]; System.Text.StringBuilder.Append(Char)
       mov       edx,431BDE83
       mov       eax,edx
       imul      ebx
       mov       eax,edx
       shr       eax,1F
       sar       edx,12
       add       eax,edx
       imul      eax,0F4240
       sub       ebx,eax
       jmp       near ptr M05_L21
M05_L39:
       mov       rcx,r14
       mov       edx,20
       call      qword ptr [7FFE3A3BF3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       jmp       near ptr M05_L32
M05_L40:
       mov       rcx,rax
       mov       edx,20
       call      qword ptr [7FFE3A3BF3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       jmp       near ptr M05_L33
M05_L41:
       mov       rcx,r14
       mov       edx,20
       call      qword ptr [7FFE3A3BF3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       jmp       near ptr M05_L35
M05_L42:
       mov       rcx,rax
       mov       edx,20
       call      qword ptr [7FFE3A3BF3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       jmp       near ptr M05_L36
M05_L43:
       mov       rcx,rax
       mov       edx,20
       call      qword ptr [7FFE3A3BF3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       jmp       near ptr M05_L24
M05_L44:
       mov       rcx,rsi
       mov       edx,2D
       call      qword ptr [7FFE3A3BF3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       jmp       near ptr M05_L26
M05_L45:
       call      qword ptr [7FFE3A915FE0]
       test      eax,eax
       jne       short M05_L48
       jmp       near ptr M05_L28
M05_L46:
       call      qword ptr [7FFE3A915FE0]
       test      eax,eax
       jne       short M05_L48
       jmp       near ptr M05_L29
M05_L47:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M05_L48:
       mov       rcx,r14
       mov       edx,3
       call      qword ptr [7FFE3A915FF8]
       mov       r8,rax
       jmp       near ptr M05_L30
M05_L49:
       call      M05_L140
       nop
       mov       r8,[rbp-60]
       mov       rbx,[rbp-38]
       cmp       [rbx],bl
       test      r8,r8
       je        short M05_L51
       lea       rdx,[r8+0C]
       mov       r8d,[r8+8]
       test      r8d,r8d
       je        short M05_L51
       mov       rcx,[rbx+8]
       mov       eax,[rbx+18]
       lea       esi,[rax+r8]
       cmp       esi,[rcx+8]
       ja        near ptr M05_L96
       cdqe
       lea       rcx,[rcx+rax*2+10]
       cmp       r8d,2
       jle       near ptr M05_L95
       mov       r8d,r8d
       add       r8,r8
       call      qword ptr [7FFE3A245818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M05_L50:
       mov       [rbx+18],esi
M05_L51:
       mov       ecx,[rbx+18]
       mov       edx,ecx
       mov       rax,[rbx+8]
       mov       r8d,[rax+8]
       cmp       r8d,edx
       jbe       near ptr M05_L97
       cmp       edx,r8d
       jae       near ptr M05_L113
       mov       word ptr [rax+rdx*2+10],20
       inc       ecx
       mov       [rbx+18],ecx
M05_L52:
       call      qword ptr [7FFE3A87E340]; DotNetTips.Spargine.Extensions.Properties.Resources.get_Thousand()
       test      rax,rax
       je        short M05_L54
       lea       rdx,[rax+0C]
       mov       r8d,[rax+8]
       test      r8d,r8d
       je        short M05_L54
       mov       rcx,[rbx+8]
       mov       eax,[rbx+18]
       lea       esi,[rax+r8]
       cmp       esi,[rcx+8]
       ja        near ptr M05_L99
       cdqe
       lea       rcx,[rcx+rax*2+10]
       cmp       r8d,2
       jle       near ptr M05_L98
       mov       r8d,r8d
       add       r8,r8
       call      qword ptr [7FFE3A245818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M05_L53:
       mov       [rbx+18],esi
M05_L54:
       mov       ecx,[rbx+18]
       mov       edx,ecx
       mov       rax,[rbx+8]
       mov       r8d,[rax+8]
       cmp       r8d,edx
       jbe       near ptr M05_L100
       cmp       edx,r8d
       jae       near ptr M05_L113
       mov       word ptr [rax+rdx*2+10],20
       inc       ecx
       mov       [rbx+18],ecx
M05_L55:
       mov       edx,10624DD3
       mov       eax,edx
       imul      dword ptr [rbp+10]
       mov       eax,edx
       shr       eax,1F
       sar       edx,6
       add       eax,edx
       imul      eax,3E8
       mov       edx,[rbp+10]
       sub       edx,eax
       mov       [rbp+10],edx
       jmp       near ptr M05_L06
M05_L56:
       mov       rcx,2166F801DE0
       mov       rcx,[rcx]
       cmp       qword ptr [rcx+8],0
       jne       near ptr M05_L101
       mov       rcx,[rcx+18]
M05_L57:
       mov       rax,offset MT_Microsoft.Extensions.ObjectPool.DefaultObjectPool<System.Text.StringBuilder>
       cmp       [rcx],rax
       jne       near ptr M05_L102
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A81D0E0]; Microsoft.Extensions.ObjectPool.DefaultObjectPool`1[[System.__Canon, System.Private.CoreLib]].Get()
       mov       rdi,rax
M05_L58:
       mov       [rbp-68],rdi
       mov       edx,431BDE83
       mov       eax,edx
       imul      esi
       mov       eax,edx
       shr       eax,1F
       sar       edx,12
       add       eax,edx
       test      eax,eax
       jg        near ptr M05_L72
M05_L59:
       mov       edx,10624DD3
       mov       eax,edx
       imul      esi
       mov       r14d,edx
       shr       r14d,1F
       sar       edx,6
       add       r14d,edx
       test      r14d,r14d
       jg        near ptr M05_L69
M05_L60:
       mov       edx,51EB851F
       mov       eax,edx
       imul      esi
       mov       r14d,edx
       shr       r14d,1F
       sar       edx,5
       add       r14d,edx
       test      r14d,r14d
       jg        near ptr M05_L70
M05_L61:
       test      esi,esi
       jle       near ptr M05_L65
       mov       eax,[rdi+1C]
       add       eax,[rdi+18]
       test      eax,eax
       jle       short M05_L62
       call      qword ptr [7FFE3A87E388]; DotNetTips.Spargine.Extensions.Properties.Resources.get_AndLowerCase()
       mov       rdx,rax
       mov       rcx,rdi
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       mov       rcx,rax
       mov       edx,20
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF180]; System.Text.StringBuilder.Append(Char)
M05_L62:
       cmp       esi,14
       jl        near ptr M05_L71
       mov       edx,66666667
       mov       eax,edx
       imul      esi
       mov       r14d,edx
       shr       r14d,1F
       sar       edx,2
       add       r14d,edx
       mov       r8,2166F801DE8
       mov       r8,[r8]
       cmp       r14d,0A
       jae       near ptr M05_L76
       mov       edx,r14d
       mov       rdx,[r8+rdx*8+10]
       test      rdx,rdx
       je        short M05_L63
       mov       r8d,[rdx+8]
       add       rdx,0C
       mov       rcx,rdi
       call      qword ptr [7FFE3A3BF150]; System.Text.StringBuilder.Append(Char ByRef, Int32)
M05_L63:
       lea       ecx,[r14+r14*4]
       add       ecx,ecx
       sub       esi,ecx
       test      esi,esi
       jle       short M05_L65
       mov       ecx,[rdi+18]
       mov       edx,ecx
       mov       rax,[rdi+8]
       mov       r8d,[rax+8]
       cmp       r8d,edx
       jbe       near ptr M05_L73
       cmp       edx,r8d
       jae       near ptr M05_L76
       mov       word ptr [rax+rdx*2+10],2D
       inc       ecx
       mov       [rdi+18],ecx
M05_L64:
       mov       r8,2166F801DF0
       mov       r14,[r8]
       cmp       esi,14
       jae       near ptr M05_L76
       mov       r8d,esi
       mov       rdx,[r14+r8*8+10]
       test      rdx,rdx
       je        short M05_L65
       mov       r8d,[rdx+8]
       add       rdx,0C
       mov       rcx,rdi
       call      qword ptr [7FFE3A3BF150]; System.Text.StringBuilder.Append(Char ByRef, Int32)
M05_L65:
       mov       rcx,rdi
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A432200]; System.Text.StringBuilder.ToString()
       mov       r14,rax
       cmp       dword ptr [r14+8],0
       je        short M05_L67
       movzx     ecx,word ptr [r14+0C]
       cmp       ecx,100
       jge       near ptr M05_L74
       cmp       ecx,100
       jae       near ptr M05_L76
       mov       rax,7FFE8CBF6C20
       test      byte ptr [rax+rcx],80
       jne       near ptr M05_L77
M05_L66:
       mov       ecx,[r14+8]
       dec       ecx
       cmp       ecx,[r14+8]
       jae       near ptr M05_L76
       mov       ecx,[r14+8]
       dec       ecx
       movzx     ecx,word ptr [r14+rcx*2+0C]
       cmp       ecx,100
       jge       near ptr M05_L75
       cmp       ecx,100
       jae       near ptr M05_L76
       mov       rax,7FFE8CBF6C20
       test      byte ptr [rax+rcx],80
       jne       near ptr M05_L77
M05_L67:
       mov       r8,r14
M05_L68:
       mov       [rbp-70],r8
       jmp       near ptr M05_L78
M05_L69:
       mov       ecx,r14d
       call      qword ptr [7FFE3A87E2B0]
       mov       rdx,rax
       mov       rcx,rdi
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       mov       rcx,rax
       mov       edx,20
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF180]; System.Text.StringBuilder.Append(Char)
       mov       r15,rax
       call      qword ptr [7FFE3A87E340]; DotNetTips.Spargine.Extensions.Properties.Resources.get_Thousand()
       mov       rdx,rax
       mov       rcx,r15
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       mov       rcx,rax
       mov       edx,20
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF180]; System.Text.StringBuilder.Append(Char)
       imul      eax,r14d,3E8
       sub       esi,eax
       jmp       near ptr M05_L60
M05_L70:
       mov       ecx,r14d
       call      qword ptr [7FFE3A87E2B0]
       mov       rdx,rax
       mov       rcx,rdi
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       mov       rcx,rax
       mov       edx,20
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF180]; System.Text.StringBuilder.Append(Char)
       mov       r15,rax
       call      qword ptr [7FFE3A87E358]; DotNetTips.Spargine.Extensions.Properties.Resources.get_Hundred()
       mov       rdx,rax
       mov       rcx,r15
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       mov       rcx,rax
       mov       edx,20
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF180]; System.Text.StringBuilder.Append(Char)
       imul      eax,r14d,64
       sub       esi,eax
       jmp       near ptr M05_L61
M05_L71:
       mov       rdx,2166F801DF0
       mov       r14,[rdx]
       cmp       esi,14
       jae       near ptr M05_L76
       mov       edx,esi
       mov       rdx,[r14+rdx*8+10]
       mov       rcx,rdi
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       jmp       near ptr M05_L65
M05_L72:
       mov       edx,431BDE83
       mov       eax,edx
       imul      esi
       mov       ecx,edx
       shr       ecx,1F
       sar       edx,12
       add       ecx,edx
       call      qword ptr [7FFE3A87E2B0]
       mov       rdx,rax
       mov       rcx,rdi
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       mov       rcx,rax
       mov       edx,20
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF180]; System.Text.StringBuilder.Append(Char)
       mov       r14,rax
       call      qword ptr [7FFE3A87E328]
       mov       rdx,rax
       mov       rcx,r14
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       mov       rcx,rax
       mov       edx,20
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF180]; System.Text.StringBuilder.Append(Char)
       mov       edx,431BDE83
       mov       eax,edx
       imul      esi
       mov       eax,edx
       shr       eax,1F
       sar       edx,12
       add       eax,edx
       imul      eax,0F4240
       sub       esi,eax
       jmp       near ptr M05_L59
M05_L73:
       mov       rcx,rdi
       mov       edx,2D
       call      qword ptr [7FFE3A3BF3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       jmp       near ptr M05_L64
M05_L74:
       call      qword ptr [7FFE3A915FE0]
       test      eax,eax
       jne       short M05_L77
       jmp       near ptr M05_L66
M05_L75:
       call      qword ptr [7FFE3A915FE0]
       test      eax,eax
       jne       short M05_L77
       jmp       near ptr M05_L67
M05_L76:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M05_L77:
       mov       rcx,r14
       mov       edx,3
       call      qword ptr [7FFE3A915FF8]
       mov       r8,rax
       jmp       near ptr M05_L68
M05_L78:
       call      M05_L150
       nop
       mov       r8,[rbp-70]
       mov       rbx,[rbp-38]
       cmp       [rbx],bl
       test      r8,r8
       je        short M05_L80
       lea       rdx,[r8+0C]
       mov       esi,[r8+8]
       test      esi,esi
       je        short M05_L80
       mov       r8,[rbx+8]
       mov       edi,[rbx+18]
       lea       ecx,[rdi+rsi]
       cmp       ecx,[r8+8]
       ja        near ptr M05_L104
       movsxd    rcx,edi
       lea       rcx,[r8+rcx*2+10]
       cmp       esi,2
       jle       near ptr M05_L103
       mov       r8d,esi
       add       r8,r8
       call      qword ptr [7FFE3A245818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M05_L79:
       add       esi,edi
       mov       [rbx+18],esi
M05_L80:
       mov       ecx,[rbx+18]
       mov       rdx,[rbx+8]
       cmp       [rdx+8],ecx
       jbe       near ptr M05_L105
       cmp       ecx,[rdx+8]
       jae       near ptr M05_L113
       mov       word ptr [rdx+rcx*2+10],20
       inc       dword ptr [rbx+18]
M05_L81:
       call      qword ptr [7FFE3A87E358]; DotNetTips.Spargine.Extensions.Properties.Resources.get_Hundred()
       mov       rdx,rax
       test      rdx,rdx
       je        short M05_L82
       mov       r8d,[rdx+8]
       add       rdx,0C
       mov       rcx,rbx
       call      qword ptr [7FFE3A3BF150]; System.Text.StringBuilder.Append(Char ByRef, Int32)
M05_L82:
       mov       ecx,[rbx+18]
       mov       rdx,[rbx+8]
       cmp       [rdx+8],ecx
       jbe       near ptr M05_L106
       cmp       ecx,[rdx+8]
       jae       near ptr M05_L113
       mov       word ptr [rdx+rcx*2+10],20
       inc       dword ptr [rbx+18]
M05_L83:
       mov       edx,51EB851F
       mov       eax,edx
       imul      dword ptr [rbp+10]
       mov       esi,edx
       shr       esi,1F
       sar       edx,5
       add       esi,edx
       imul      eax,esi,64
       mov       ecx,[rbp+10]
       sub       ecx,eax
       mov       [rbp+10],ecx
       jmp       near ptr M05_L07
M05_L84:
       mov       r8,2166F801DF0
       mov       r14,[r8]
       cmp       dword ptr [rbp+10],14
       jae       near ptr M05_L113
       mov       r8d,[rbp+10]
       mov       rdx,[r14+r8*8+10]
       test      rdx,rdx
       je        near ptr M05_L14
       mov       r8d,[rdx+8]
       add       rdx,0C
       mov       rcx,rbx
       call      qword ptr [7FFE3A3BF150]; System.Text.StringBuilder.Append(Char ByRef, Int32)
       jmp       near ptr M05_L14
M05_L85:
       mov       ecx,[rbp+10]
       imul      rsi,rcx,431BDE83
       shr       rsi,32
       mov       rcx,2166F801DE0
       mov       rcx,[rcx]
       call      qword ptr [7FFE3A5D4078]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].get_Value()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       mov       [rbp-50],rax
       mov       ecx,esi
       imul      rcx,431BDE83
       shr       rcx,32
       test      ecx,ecx
       jle       short M05_L86
       mov       ecx,esi
       imul      rcx,431BDE83
       shr       rcx,32
       call      qword ptr [7FFE3A87E2B0]
       mov       rdx,rax
       mov       rcx,[rbp-50]
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       mov       rcx,rax
       mov       edx,20
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF180]; System.Text.StringBuilder.Append(Char)
       mov       rdi,rax
       call      qword ptr [7FFE3A87E328]
       mov       rdx,rax
       mov       rcx,rdi
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       mov       rcx,rax
       mov       edx,20
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF180]; System.Text.StringBuilder.Append(Char)
       mov       eax,esi
       imul      rax,431BDE83
       shr       rax,32
       imul      eax,0F4240
       sub       esi,eax
M05_L86:
       mov       edx,10624DD3
       mov       eax,edx
       imul      esi
       mov       eax,edx
       shr       eax,1F
       sar       edx,6
       add       eax,edx
       test      eax,eax
       jle       short M05_L87
       mov       edx,10624DD3
       mov       eax,edx
       imul      esi
       mov       ecx,edx
       shr       ecx,1F
       sar       edx,6
       add       ecx,edx
       call      qword ptr [7FFE3A87E2B0]
       mov       rdx,rax
       mov       rcx,[rbp-50]
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       mov       rcx,rax
       mov       edx,20
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF180]; System.Text.StringBuilder.Append(Char)
       mov       rdi,rax
       call      qword ptr [7FFE3A87E340]; DotNetTips.Spargine.Extensions.Properties.Resources.get_Thousand()
       mov       rdx,rax
       mov       rcx,rdi
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       mov       rcx,rax
       mov       edx,20
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF180]; System.Text.StringBuilder.Append(Char)
       mov       edx,10624DD3
       mov       eax,edx
       imul      esi
       mov       eax,edx
       shr       eax,1F
       sar       edx,6
       add       eax,edx
       imul      eax,3E8
       sub       esi,eax
M05_L87:
       mov       edx,51EB851F
       mov       eax,edx
       imul      esi
       mov       eax,edx
       shr       eax,1F
       sar       edx,5
       add       eax,edx
       test      eax,eax
       jle       short M05_L88
       mov       edx,51EB851F
       mov       eax,edx
       imul      esi
       mov       ecx,edx
       shr       ecx,1F
       sar       edx,5
       add       ecx,edx
       call      qword ptr [7FFE3A87E2B0]
       mov       rdx,rax
       mov       rcx,[rbp-50]
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       mov       rcx,rax
       mov       edx,20
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF180]; System.Text.StringBuilder.Append(Char)
       mov       rdi,rax
       call      qword ptr [7FFE3A87E358]; DotNetTips.Spargine.Extensions.Properties.Resources.get_Hundred()
       mov       rdx,rax
       mov       rcx,rdi
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       mov       rcx,rax
       mov       edx,20
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF180]; System.Text.StringBuilder.Append(Char)
       mov       edx,51EB851F
       mov       eax,edx
       imul      esi
       mov       eax,edx
       shr       eax,1F
       sar       edx,5
       add       eax,edx
       imul      eax,64
       sub       esi,eax
M05_L88:
       test      esi,esi
       jle       near ptr M05_L92
       mov       rcx,[rbp-50]
       mov       eax,[rcx+1C]
       add       eax,[rcx+18]
       test      eax,eax
       jle       short M05_L89
       call      qword ptr [7FFE3A87E388]; DotNetTips.Spargine.Extensions.Properties.Resources.get_AndLowerCase()
       mov       rdx,rax
       mov       rcx,[rbp-50]
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       mov       rcx,rax
       mov       edx,20
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF180]; System.Text.StringBuilder.Append(Char)
M05_L89:
       cmp       esi,14
       jge       short M05_L91
       mov       rdx,2166F801DF0
       mov       r14,[rdx]
       cmp       esi,14
       jae       short M05_L90
       mov       edx,esi
       mov       rdx,[r14+rdx*8+10]
       mov       rcx,[rbp-50]
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       jmp       near ptr M05_L92
M05_L90:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M05_L91:
       mov       edx,66666667
       mov       eax,edx
       imul      esi
       mov       eax,edx
       shr       eax,1F
       sar       edx,2
       add       eax,edx
       mov       rdx,2166F801DE8
       mov       rdi,[rdx]
       cmp       eax,0A
       jae       short M05_L90
       mov       edx,66666667
       mov       eax,edx
       imul      esi
       mov       eax,edx
       shr       eax,1F
       sar       edx,2
       add       edx,eax
       mov       rdx,[rdi+rdx*8+10]
       mov       rcx,[rbp-50]
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       mov       edx,66666667
       mov       eax,edx
       imul      esi
       mov       ecx,edx
       shr       ecx,1F
       sar       edx,2
       add       ecx,edx
       lea       ecx,[rcx+rcx*4]
       add       ecx,ecx
       mov       edx,esi
       sub       edx,ecx
       test      edx,edx
       jle       short M05_L92
       mov       rcx,[rbp-50]
       mov       edx,2D
       call      qword ptr [7FFE3A3BF180]; System.Text.StringBuilder.Append(Char)
       mov       rcx,rax
       mov       edx,66666667
       mov       eax,edx
       imul      esi
       mov       eax,edx
       shr       eax,1F
       sar       edx,2
       add       eax,edx
       lea       eax,[rax+rax*4]
       add       eax,eax
       mov       edx,esi
       sub       edx,eax
       mov       rax,2166F801DF0
       mov       r14,[rax]
       cmp       edx,14
       jae       near ptr M05_L90
       mov       edx,66666667
       mov       eax,edx
       imul      esi
       mov       eax,edx
       shr       eax,1F
       sar       edx,2
       add       edx,eax
       lea       edx,[rdx+rdx*4]
       add       edx,edx
       mov       eax,esi
       sub       eax,edx
       mov       edx,eax
       mov       rdx,[r14+rdx*8+10]
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
M05_L92:
       mov       rcx,[rbp-50]
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A432200]; System.Text.StringBuilder.ToString()
       mov       rcx,rax
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A684960]; System.String.Trim()
       mov       rdi,rax
       mov       rcx,2166F801DE0
       mov       rcx,[rcx]
       call      qword ptr [7FFE3A5D4078]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].get_Value()
       mov       r14,rax
       mov       rcx,[rbp-50]
       xor       edx,edx
       call      qword ptr [7FFE3A874EE8]; System.Text.StringBuilder.set_Length(Int32)
       mov       rcx,r14
       mov       rdx,[rbp-50]
       mov       rax,[r14]
       mov       rax,[rax+40]
       call      qword ptr [rax+28]
       mov       rdx,rdi
       mov       rcx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       mov       rcx,rax
       mov       edx,20
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF180]; System.Text.StringBuilder.Append(Char)
       mov       rbx,rax
       call      qword ptr [7FFE3A87E328]
       mov       rdx,rax
       mov       rcx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       mov       rcx,rax
       mov       edx,20
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF180]; System.Text.StringBuilder.Append(Char)
       mov       eax,[rbp+10]
       imul      rax,431BDE83
       shr       rax,32
       imul      eax,0F4240
       mov       edx,[rbp+10]
       sub       edx,eax
       mov       [rbp+10],edx
       jmp       near ptr M05_L05
M05_L93:
       call      qword ptr [7FFE3A5D40D8]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       mov       rcx,rax
       jmp       near ptr M05_L19
M05_L94:
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       mov       rsi,rax
       jmp       near ptr M05_L20
M05_L95:
       movzx     eax,word ptr [rdx]
       mov       [rcx],ax
       cmp       r8d,2
       jne       near ptr M05_L50
       movzx     edx,word ptr [rdx+2]
       mov       [rcx+2],dx
       jmp       near ptr M05_L50
M05_L96:
       mov       rcx,rbx
       call      qword ptr [7FFE3A3BF1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       jmp       near ptr M05_L51
M05_L97:
       mov       rcx,rbx
       mov       edx,20
       call      qword ptr [7FFE3A3BF3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       jmp       near ptr M05_L52
M05_L98:
       movzx     eax,word ptr [rdx]
       mov       [rcx],ax
       cmp       r8d,2
       jne       near ptr M05_L53
       movzx     edx,word ptr [rdx+2]
       mov       [rcx+2],dx
       jmp       near ptr M05_L53
M05_L99:
       mov       rcx,rbx
       call      qword ptr [7FFE3A3BF1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       jmp       near ptr M05_L54
M05_L100:
       mov       rcx,rbx
       mov       edx,20
       call      qword ptr [7FFE3A3BF3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       jmp       near ptr M05_L55
M05_L101:
       call      qword ptr [7FFE3A5D40D8]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       mov       rcx,rax
       jmp       near ptr M05_L57
M05_L102:
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       mov       rdi,rax
       jmp       near ptr M05_L58
M05_L103:
       movzx     r8d,word ptr [rdx]
       mov       [rcx],r8w
       cmp       esi,2
       jne       near ptr M05_L79
       movzx     edx,word ptr [rdx+2]
       mov       [rcx+2],dx
       jmp       near ptr M05_L79
M05_L104:
       mov       rcx,rbx
       mov       r8d,esi
       call      qword ptr [7FFE3A3BF1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       jmp       near ptr M05_L80
M05_L105:
       mov       rcx,rbx
       mov       edx,20
       call      qword ptr [7FFE3A3BF3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       jmp       near ptr M05_L81
M05_L106:
       mov       rcx,rbx
       mov       edx,20
       call      qword ptr [7FFE3A3BF3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       jmp       near ptr M05_L83
M05_L107:
       mov       rcx,rbx
       mov       edx,20
       call      qword ptr [7FFE3A3BF3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       jmp       near ptr M05_L09
M05_L108:
       movzx     r8d,word ptr [rdx]
       mov       [rcx],r8w
       cmp       esi,2
       jne       near ptr M05_L10
       movzx     edx,word ptr [rdx+2]
       mov       [rcx+2],dx
       jmp       near ptr M05_L10
M05_L109:
       mov       rcx,rbx
       mov       r8d,esi
       call      qword ptr [7FFE3A3BF1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       jmp       near ptr M05_L11
M05_L110:
       mov       rcx,rbx
       mov       edx,2D
       call      qword ptr [7FFE3A3BF3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       jmp       near ptr M05_L12
M05_L111:
       movzx     r8d,word ptr [rdx]
       mov       [rcx],r8w
       cmp       r14d,2
       jne       near ptr M05_L13
       movzx     edx,word ptr [rdx+2]
       mov       [rcx+2],dx
       jmp       near ptr M05_L13
M05_L112:
       mov       rcx,rbx
       mov       r8d,r14d
       call      qword ptr [7FFE3A3BF1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       jmp       near ptr M05_L14
M05_L113:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M05_L114:
       call      qword ptr [7FFE3A915FE0]
       test      eax,eax
       jne       short M05_L116
       jmp       near ptr M05_L15
M05_L115:
       call      qword ptr [7FFE3A915FE0]
       test      eax,eax
       je        near ptr M05_L16
M05_L116:
       mov       rcx,r14
       mov       edx,3
       call      qword ptr [7FFE3A915FF8]
       mov       rcx,rax
       jmp       near ptr M05_L17
M05_L117:
       call      M05_L160
       nop
       mov       rax,[rbp-40]
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       pop       rbp
       ret
M05_L118:
       mov       rsi,[rbx+18]
       mov       rdi,[rsi+18]
       lea       rdx,[rbp-30]
       mov       rcx,rdi
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A874D98]; System.Collections.Concurrent.ConcurrentQueueSegment`1[[System.__Canon, System.Private.CoreLib]].TryDequeue(System.__Canon ByRef)
       test      eax,eax
       je        near ptr M05_L136
M05_L119:
       add       rbx,2C
       lock dec  dword ptr [rbx]
       jmp       near ptr M05_L02
M05_L120:
       call      qword ptr [7FFE3A87E2C8]; DotNetTips.Spargine.Extensions.Properties.Resources.get_Zero()
       nop
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       pop       rbp
       ret
M05_L121:
       call      qword ptr [7FFE3A87E2E0]
       mov       rbx,rax
       mov       ecx,1
       call      qword ptr [7FFE3A246670]; System.String.FastAllocateString(IntPtr)
       mov       rsi,rax
       mov       word ptr [rsi+0C],20
       mov       ecx,[rbp+10]
       mov       edi,ecx
       neg       edi
       js        short M05_L123
       mov       r14d,edi
       test      r14d,r14d
       jne       short M05_L122
       call      qword ptr [7FFE3A87E2C8]; DotNetTips.Spargine.Extensions.Properties.Resources.get_Zero()
       mov       rdi,rax
       jmp       near ptr M05_L133
M05_L122:
       test      r14d,r14d
       jge       short M05_L125
       call      qword ptr [7FFE3A87E2E0]
       mov       r14,rax
       mov       ecx,1
       call      qword ptr [7FFE3A246670]; System.String.FastAllocateString(IntPtr)
       mov       r15,rax
       mov       word ptr [r15+0C],20
       mov       ecx,edi
       neg       ecx
       jns       short M05_L124
M05_L123:
       call      qword ptr [7FFE3A9175E8]
       int       3
M05_L124:
       call      qword ptr [7FFE3A87E2B0]
       mov       r8,rax
       mov       rdx,r15
       mov       rcx,r14
       call      qword ptr [7FFE3A247828]; System.String.Concat(System.String, System.String, System.String)
       mov       rdi,rax
       jmp       near ptr M05_L133
M05_L125:
       mov       rcx,2166F801DE0
       mov       rcx,[rcx]
       call      qword ptr [7FFE3A5D4078]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].get_Value()
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       mov       [rbp-48],rax
       mov       ecx,r14d
       imul      rcx,431BDE83
       shr       rcx,32
       test      ecx,ecx
       jle       short M05_L126
       mov       ecx,edi
       imul      rcx,431BDE83
       shr       rcx,32
       call      qword ptr [7FFE3A87E2B0]
       mov       rdx,rax
       mov       rcx,[rbp-48]
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       mov       rcx,rax
       mov       edx,20
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF180]; System.Text.StringBuilder.Append(Char)
       mov       r14,rax
       call      qword ptr [7FFE3A87E328]
       mov       rdx,rax
       mov       rcx,r14
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       mov       rcx,rax
       mov       edx,20
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF180]; System.Text.StringBuilder.Append(Char)
       mov       eax,edi
       imul      rax,431BDE83
       shr       rax,32
       imul      eax,0F4240
       mov       r14d,edi
       sub       r14d,eax
M05_L126:
       mov       edx,10624DD3
       mov       eax,edx
       imul      r14d
       mov       eax,edx
       shr       eax,1F
       sar       edx,6
       add       eax,edx
       test      eax,eax
       jle       near ptr M05_L127
       mov       edx,10624DD3
       mov       eax,edx
       imul      r14d
       mov       ecx,edx
       shr       ecx,1F
       sar       edx,6
       add       ecx,edx
       call      qword ptr [7FFE3A87E2B0]
       mov       rdx,rax
       mov       rcx,[rbp-48]
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       mov       rcx,rax
       mov       edx,20
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF180]; System.Text.StringBuilder.Append(Char)
       mov       rdi,rax
       call      qword ptr [7FFE3A87E340]; DotNetTips.Spargine.Extensions.Properties.Resources.get_Thousand()
       mov       rdx,rax
       mov       rcx,rdi
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       mov       rcx,rax
       mov       edx,20
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF180]; System.Text.StringBuilder.Append(Char)
       mov       edx,10624DD3
       mov       eax,edx
       imul      r14d
       mov       eax,edx
       shr       eax,1F
       sar       edx,6
       add       eax,edx
       imul      eax,3E8
       sub       r14d,eax
M05_L127:
       mov       edx,51EB851F
       mov       eax,edx
       imul      r14d
       mov       eax,edx
       shr       eax,1F
       sar       edx,5
       add       eax,edx
       test      eax,eax
       jle       short M05_L128
       mov       edx,51EB851F
       mov       eax,edx
       imul      r14d
       mov       ecx,edx
       shr       ecx,1F
       sar       edx,5
       add       ecx,edx
       call      qword ptr [7FFE3A87E2B0]
       mov       rdx,rax
       mov       rcx,[rbp-48]
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       mov       rcx,rax
       mov       edx,20
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF180]; System.Text.StringBuilder.Append(Char)
       mov       rdi,rax
       call      qword ptr [7FFE3A87E358]; DotNetTips.Spargine.Extensions.Properties.Resources.get_Hundred()
       mov       rdx,rax
       mov       rcx,rdi
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       mov       rcx,rax
       mov       edx,20
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF180]; System.Text.StringBuilder.Append(Char)
       mov       edx,51EB851F
       mov       eax,edx
       imul      r14d
       mov       eax,edx
       shr       eax,1F
       sar       edx,5
       add       eax,edx
       imul      eax,64
       sub       r14d,eax
M05_L128:
       test      r14d,r14d
       jle       near ptr M05_L132
       mov       rcx,[rbp-48]
       mov       eax,[rcx+1C]
       add       eax,[rcx+18]
       test      eax,eax
       jle       short M05_L129
       call      qword ptr [7FFE3A87E388]; DotNetTips.Spargine.Extensions.Properties.Resources.get_AndLowerCase()
       mov       rdx,rax
       mov       rcx,[rbp-48]
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       mov       rcx,rax
       mov       edx,20
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF180]; System.Text.StringBuilder.Append(Char)
M05_L129:
       cmp       r14d,14
       jge       short M05_L131
       mov       rdx,2166F801DF0
       mov       r8,[rdx]
       mov       edx,r14d
       mov       rdx,[r8+rdx*8+10]
       mov       rcx,[rbp-48]
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       jmp       near ptr M05_L132
M05_L130:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M05_L131:
       mov       edx,0CCCCCCCD
       mov       eax,r14d
       imul      rdx,rax
       shr       rdx,23
       mov       rax,2166F801DE8
       mov       r8,[rax]
       cmp       edx,0A
       jae       short M05_L130
       mov       edx,0CCCCCCCD
       mov       eax,r14d
       imul      rdx,rax
       shr       rdx,23
       mov       edx,edx
       mov       rdx,[r8+rdx*8+10]
       mov       rcx,[rbp-48]
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
       mov       ecx,0CCCCCCCD
       mov       edx,r14d
       imul      rcx,rdx
       shr       rcx,23
       lea       ecx,[rcx+rcx*4]
       add       ecx,ecx
       mov       edx,r14d
       sub       edx,ecx
       test      edx,edx
       jle       short M05_L132
       mov       rcx,[rbp-48]
       mov       edx,2D
       call      qword ptr [7FFE3A3BF180]; System.Text.StringBuilder.Append(Char)
       mov       rcx,rax
       mov       edx,0CCCCCCCD
       mov       eax,r14d
       imul      rdx,rax
       shr       rdx,23
       lea       edx,[rdx+rdx*4]
       add       edx,edx
       mov       eax,r14d
       sub       eax,edx
       mov       rdx,2166F801DF0
       mov       rdx,[rdx]
       mov       r8,rdx
       cmp       eax,14
       jae       near ptr M05_L130
       mov       edx,0CCCCCCCD
       mov       eax,r14d
       imul      rdx,rax
       shr       rdx,23
       lea       edx,[rdx+rdx*4]
       add       edx,edx
       mov       eax,r14d
       sub       eax,edx
       mov       edx,eax
       mov       rdx,[r8+rdx*8+10]
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A3BF228]; System.Text.StringBuilder.Append(System.String)
M05_L132:
       mov       rcx,[rbp-48]
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A432200]; System.Text.StringBuilder.ToString()
       mov       rcx,rax
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A684960]; System.String.Trim()
       mov       rdi,rax
       mov       rcx,2166F801DE0
       mov       rcx,[rcx]
       call      qword ptr [7FFE3A5D4078]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].get_Value()
       mov       r14,rax
       mov       rcx,[rbp-48]
       xor       edx,edx
       call      qword ptr [7FFE3A874EE8]; System.Text.StringBuilder.set_Length(Int32)
       mov       rcx,r14
       mov       rdx,[rbp-48]
       mov       rax,[r14]
       mov       rax,[rax+40]
       call      qword ptr [rax+28]
M05_L133:
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       call      qword ptr [7FFE3A247828]; System.String.Concat(System.String, System.String, System.String)
       nop
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       pop       rbp
       ret
M05_L134:
       call      qword ptr [7FFE3A5D40D8]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       mov       rbx,rax
       jmp       near ptr M05_L01
M05_L135:
       call      qword ptr [7FFE3A915DB8]
       int       3
M05_L136:
       cmp       qword ptr [rdi+10],0
       jne       short M05_L137
       xor       edx,edx
       mov       [rbp-30],rdx
       jmp       short M05_L138
M05_L137:
       lea       rdx,[rbp-30]
       mov       rcx,rsi
       call      qword ptr [7FFE3A916310]
       test      eax,eax
       jne       near ptr M05_L119
M05_L138:
       mov       rax,[rbx+8]
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       rbx,rax
       jmp       near ptr M05_L03
M05_L139:
       mov       rcx,rbx
       mov       rax,[rbx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       mov       rbx,rax
       jmp       near ptr M05_L04
       sub       rsp,28
       mov       rcx,2166F801DE0
       mov       rcx,[rcx]
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A5D4078]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].get_Value()
       mov       rdi,rax
       mov       rcx,[rbp-50]
       cmp       [rcx],cl
       xor       edx,edx
       call      qword ptr [7FFE3A874EE8]; System.Text.StringBuilder.set_Length(Int32)
       mov       rcx,rdi
       mov       rdx,[rbp-50]
       mov       rax,[rdi]
       mov       rax,[rax+40]
       call      qword ptr [rax+28]
       nop
       add       rsp,28
       ret
M05_L140:
       sub       rsp,28
       mov       rcx,2166F801DE0
       mov       rcx,[rcx]
       cmp       qword ptr [rcx+8],0
       je        short M05_L141
       call      qword ptr [7FFE3A5D40D8]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       mov       rbx,rax
       jmp       short M05_L142
M05_L141:
       mov       rbx,[rcx+18]
M05_L142:
       mov       rdx,[rbp-58]
       cmp       [rdx],dl
       mov       rcx,rdx
       xor       edx,edx
       call      qword ptr [7FFE3A874EE8]; System.Text.StringBuilder.set_Length(Int32)
       mov       rcx,offset MT_Microsoft.Extensions.ObjectPool.DefaultObjectPool<System.Text.StringBuilder>
       cmp       [rbx],rcx
       jne       near ptr M05_L148
       mov       rsi,[rbx+10]
       mov       rcx,offset Microsoft.Extensions.ObjectPool.StringBuilderPooledObjectPolicy.Return(System.Text.StringBuilder)
       cmp       [rsi+18],rcx
       jne       short M05_L143
       mov       rcx,[rsi+8]
       mov       rdx,[rbp-58]
       call      qword ptr [7FFE3A81C600]; Microsoft.Extensions.ObjectPool.StringBuilderPooledObjectPolicy.Return(System.Text.StringBuilder)
       jmp       short M05_L144
M05_L143:
       mov       rdx,[rbp-58]
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
M05_L144:
       test      eax,eax
       je        near ptr M05_L149
       cmp       qword ptr [rbx+20],0
       jne       short M05_L146
       lea       rcx,[rbx+20]
       test      rcx,rcx
       jne       short M05_L145
       call      qword ptr [7FFE3A915DB8]
       int       3
M05_L145:
       mov       rdx,[rbp-58]
       xor       r8d,r8d
       call      00007FFE99E657D0
       test      rax,rax
       je        short M05_L149
M05_L146:
       lea       rcx,[rbx+2C]
       mov       edx,1
       lock xadd [rcx],edx
       inc       edx
       cmp       edx,[rbx+28]
       jg        short M05_L147
       mov       rbx,[rbx+18]
       mov       rcx,[rbx+10]
       mov       rdx,[rbp-58]
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A87E820]; System.Collections.Concurrent.ConcurrentQueueSegment`1[[System.__Canon, System.Private.CoreLib]].TryEnqueue(System.__Canon)
       test      eax,eax
       jne       short M05_L149
       mov       rcx,rbx
       mov       rdx,[rbp-58]
       call      qword ptr [7FFE3A916400]
       jmp       short M05_L149
M05_L147:
       add       rbx,2C
       lock dec  dword ptr [rbx]
       jmp       short M05_L149
M05_L148:
       mov       rcx,rbx
       mov       rdx,[rbp-58]
       mov       rax,[rbx]
       mov       rax,[rax+40]
       call      qword ptr [rax+28]
M05_L149:
       nop
       add       rsp,28
       ret
M05_L150:
       sub       rsp,28
       mov       rcx,2166F801DE0
       mov       rcx,[rcx]
       cmp       qword ptr [rcx+8],0
       je        short M05_L151
       call      qword ptr [7FFE3A5D40D8]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       mov       rbx,rax
       jmp       short M05_L152
M05_L151:
       mov       rbx,[rcx+18]
M05_L152:
       mov       rdx,[rbp-68]
       cmp       [rdx],dl
       mov       rcx,rdx
       xor       edx,edx
       call      qword ptr [7FFE3A874EE8]; System.Text.StringBuilder.set_Length(Int32)
       mov       rcx,offset MT_Microsoft.Extensions.ObjectPool.DefaultObjectPool<System.Text.StringBuilder>
       cmp       [rbx],rcx
       jne       near ptr M05_L158
       mov       rsi,[rbx+10]
       mov       rcx,offset Microsoft.Extensions.ObjectPool.StringBuilderPooledObjectPolicy.Return(System.Text.StringBuilder)
       cmp       [rsi+18],rcx
       jne       short M05_L153
       mov       rcx,[rsi+8]
       mov       rdx,[rbp-68]
       call      qword ptr [7FFE3A81C600]; Microsoft.Extensions.ObjectPool.StringBuilderPooledObjectPolicy.Return(System.Text.StringBuilder)
       jmp       short M05_L154
M05_L153:
       mov       rdx,[rbp-68]
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
M05_L154:
       test      eax,eax
       je        near ptr M05_L159
       cmp       qword ptr [rbx+20],0
       jne       short M05_L156
       lea       rcx,[rbx+20]
       test      rcx,rcx
       jne       short M05_L155
       call      qword ptr [7FFE3A915DB8]
       int       3
M05_L155:
       mov       rdx,[rbp-68]
       xor       r8d,r8d
       call      00007FFE99E657D0
       test      rax,rax
       je        short M05_L159
M05_L156:
       lea       rcx,[rbx+2C]
       mov       edx,1
       lock xadd [rcx],edx
       inc       edx
       cmp       edx,[rbx+28]
       jg        short M05_L157
       mov       rbx,[rbx+18]
       mov       rcx,[rbx+10]
       mov       rdx,[rbp-68]
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A87E820]; System.Collections.Concurrent.ConcurrentQueueSegment`1[[System.__Canon, System.Private.CoreLib]].TryEnqueue(System.__Canon)
       test      eax,eax
       jne       short M05_L159
       mov       rcx,rbx
       mov       rdx,[rbp-68]
       call      qword ptr [7FFE3A916400]
       jmp       short M05_L159
M05_L157:
       add       rbx,2C
       lock dec  dword ptr [rbx]
       jmp       short M05_L159
M05_L158:
       mov       rcx,rbx
       mov       rdx,[rbp-68]
       mov       rax,[rbx]
       mov       rax,[rax+40]
       call      qword ptr [rax+28]
M05_L159:
       nop
       add       rsp,28
       ret
M05_L160:
       sub       rsp,28
       mov       rcx,2166F801DE0
       mov       rcx,[rcx]
       cmp       qword ptr [rcx+8],0
       je        short M05_L161
       call      qword ptr [7FFE3A5D40D8]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       mov       rbx,rax
       jmp       short M05_L162
M05_L161:
       mov       rbx,[rcx+18]
M05_L162:
       mov       rsi,[rbp-38]
       cmp       dword ptr [rsi+20],0
       jge       short M05_L163
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       ecx,3AD
       mov       rdx,7FFE3A184000
       call      qword ptr [7FFE3A467798]
       mov       rbx,rax
       call      qword ptr [7FFE3A916130]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFE3A46DA70]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M05_L163:
       cmp       qword ptr [rsi+10],0
       jne       short M05_L164
       xor       eax,eax
       mov       [rsi+18],rax
       jmp       near ptr M05_L174
M05_L164:
       mov       eax,[rsi+1C]
       add       eax,[rsi+18]
       mov       edi,eax
       neg       edi
       test      edi,edi
       jle       short M05_L166
       mov       rdx,[rsi+8]
       mov       ecx,[rsi+18]
       mov       r8d,ecx
       mov       eax,edi
       add       r8,rax
       mov       eax,[rdx+8]
       cmp       r8,rax
       ja        short M05_L165
       mov       ecx,ecx
       lea       rcx,[rdx+rcx*2+10]
       mov       edx,edi
       xor       r8d,r8d
       call      qword ptr [7FFE3A68C0D8]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       add       [rsi+18],edi
       jmp       near ptr M05_L174
M05_L165:
       mov       rcx,rsi
       mov       r8d,edi
       xor       edx,edx
       call      qword ptr [7FFE3A9175B8]
       jmp       near ptr M05_L174
M05_L166:
       mov       rdi,rsi
       cmp       dword ptr [rsi+1C],0
       jle       short M05_L168
M05_L167:
       mov       rdi,[rdi+10]
       cmp       dword ptr [rdi+1C],0
       jg        short M05_L167
M05_L168:
       cmp       rdi,rsi
       je        near ptr M05_L173
       mov       rax,[rsi+8]
       mov       ecx,[rax+8]
       add       ecx,[rsi+1C]
       mov       eax,[rsi+1C]
       add       eax,[rsi+18]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       r8d,66666667
       mov       eax,r8d
       imul      edx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       edx,eax
       mov       rax,[rsi+8]
       mov       eax,[rax+8]
       cmp       edx,eax
       cmovl     edx,eax
       cmp       ecx,edx
       cmovg     ecx,edx
       sub       ecx,[rdi+1C]
       mov       rdx,[rdi+8]
       cmp       [rdx+8],ecx
       jge       short M05_L171
       cmp       ecx,400
       jge       short M05_L169
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r14,rax
       jmp       short M05_L170
M05_L169:
       xor       edx,edx
       call      qword ptr [7FFE3A7FE838]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       r14,rax
M05_L170:
       mov       rcx,[rdi+8]
       mov       r8d,[rdi+18]
       mov       rdx,r14
       call      qword ptr [7FFE3A3B5050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[rsi+8]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M05_L172
M05_L171:
       mov       rdx,[rdi+8]
       lea       rcx,[rsi+8]
       call      CORINFO_HELP_ASSIGN_REF
M05_L172:
       mov       rdx,[rdi+10]
       lea       rcx,[rsi+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       edx,[rdi+1C]
       mov       [rsi+1C],edx
M05_L173:
       mov       edx,[rdi+1C]
       neg       edx
       mov       [rsi+18],edx
M05_L174:
       mov       rdi,rsi
       mov       rax,offset MT_Microsoft.Extensions.ObjectPool.DefaultObjectPool<System.Text.StringBuilder>
       cmp       [rbx],rax
       jne       near ptr M05_L191
       mov       rsi,[rbx+10]
       mov       rax,offset Microsoft.Extensions.ObjectPool.StringBuilderPooledObjectPolicy.Return(System.Text.StringBuilder)
       cmp       [rsi+18],rax
       jne       near ptr M05_L186
       mov       rax,[rdi+8]
       mov       eax,[rax+8]
       add       eax,[rdi+1C]
       mov       rdx,[rsi+8]
       cmp       eax,[rdx+0C]
       jg        near ptr M05_L192
       cmp       dword ptr [rdi+20],0
       jge       short M05_L175
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       ecx,3AD
       mov       rdx,7FFE3A184000
       call      qword ptr [7FFE3A467798]
       mov       rbx,rax
       call      qword ptr [7FFE3A916130]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rdi
       call      qword ptr [7FFE3A46DA70]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
M05_L175:
       cmp       qword ptr [rdi+10],0
       jne       short M05_L176
       xor       ecx,ecx
       mov       [rdi+18],rcx
       jmp       near ptr M05_L187
M05_L176:
       mov       eax,[rdi+1C]
       add       eax,[rdi+18]
       mov       esi,eax
       neg       esi
       test      esi,esi
       jle       short M05_L178
       mov       rdx,[rdi+8]
       mov       ecx,[rdi+18]
       mov       r8d,ecx
       mov       eax,esi
       add       r8,rax
       mov       eax,[rdx+8]
       cmp       r8,rax
       ja        short M05_L177
       mov       ecx,ecx
       lea       rcx,[rdx+rcx*2+10]
       mov       edx,esi
       xor       r8d,r8d
       call      qword ptr [7FFE3A68C0D8]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       add       [rdi+18],esi
       jmp       near ptr M05_L187
M05_L177:
       mov       rcx,rdi
       mov       r8d,esi
       xor       edx,edx
       call      qword ptr [7FFE3A9175B8]
       jmp       near ptr M05_L187
M05_L178:
       mov       rsi,rdi
       cmp       dword ptr [rdi+1C],0
       jle       short M05_L180
M05_L179:
       mov       rsi,[rsi+10]
       cmp       dword ptr [rsi+1C],0
       jg        short M05_L179
M05_L180:
       cmp       rsi,rdi
       je        near ptr M05_L185
       mov       rax,[rdi+8]
       mov       ecx,[rax+8]
       add       ecx,[rdi+1C]
       mov       eax,[rdi+1C]
       add       eax,[rdi+18]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       r8d,66666667
       mov       eax,r8d
       imul      edx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       edx,eax
       mov       rax,[rdi+8]
       mov       eax,[rax+8]
       cmp       edx,eax
       cmovl     edx,eax
       cmp       ecx,edx
       cmovg     ecx,edx
       sub       ecx,[rsi+1C]
       mov       rdx,[rsi+8]
       cmp       [rdx+8],ecx
       jge       short M05_L183
       cmp       ecx,400
       jge       short M05_L181
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r14,rax
       jmp       short M05_L182
M05_L181:
       xor       edx,edx
       call      qword ptr [7FFE3A7FE838]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       r14,rax
M05_L182:
       mov       rcx,[rsi+8]
       mov       r8d,[rsi+18]
       mov       rdx,r14
       call      qword ptr [7FFE3A3B5050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[rdi+8]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M05_L184
M05_L183:
       mov       rdx,[rsi+8]
       lea       rcx,[rdi+8]
       call      CORINFO_HELP_ASSIGN_REF
M05_L184:
       mov       rdx,[rsi+10]
       lea       rcx,[rdi+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       edx,[rsi+1C]
       mov       [rdi+1C],edx
M05_L185:
       mov       edx,[rsi+1C]
       neg       edx
       mov       [rdi+18],edx
       jmp       short M05_L187
M05_L186:
       mov       rdx,rdi
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       test      eax,eax
       je        short M05_L192
M05_L187:
       cmp       qword ptr [rbx+20],0
       jne       short M05_L189
       lea       rcx,[rbx+20]
       test      rcx,rcx
       jne       short M05_L188
       call      qword ptr [7FFE3A915DB8]
       int       3
M05_L188:
       mov       rdx,rdi
       xor       r8d,r8d
       call      00007FFE99E657D0
       test      rax,rax
       je        short M05_L192
M05_L189:
       lea       rcx,[rbx+2C]
       mov       edx,1
       lock xadd [rcx],edx
       inc       edx
       cmp       edx,[rbx+28]
       jg        short M05_L190
       mov       rbx,[rbx+18]
       mov       rcx,[rbx+10]
       mov       rdx,rdi
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A87E820]; System.Collections.Concurrent.ConcurrentQueueSegment`1[[System.__Canon, System.Private.CoreLib]].TryEnqueue(System.__Canon)
       test      eax,eax
       jne       short M05_L192
       mov       rcx,rbx
       mov       rdx,rdi
       call      qword ptr [7FFE3A916400]
       jmp       short M05_L192
M05_L190:
       add       rbx,2C
       lock dec  dword ptr [rbx]
       jmp       short M05_L192
M05_L191:
       mov       rcx,rbx
       mov       rdx,rsi
       mov       rax,[rbx]
       mov       rax,[rax+40]
       call      qword ptr [rax+28]
M05_L192:
       nop
       add       rsp,28
       ret
       sub       rsp,28
       mov       rcx,2166F801DE0
       mov       rcx,[rcx]
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A5D4078]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].get_Value()
       mov       rdi,rax
       mov       rcx,[rbp-48]
       cmp       [rcx],cl
       xor       edx,edx
       call      qword ptr [7FFE3A874EE8]; System.Text.StringBuilder.set_Length(Int32)
       mov       rcx,rdi
       mov       rdx,[rbp-48]
       mov       rax,[rdi]
       mov       rax,[rax+40]
       call      qword ptr [rax+28]
       nop
       add       rsp,28
       ret
; Total bytes of code 7960
```
```assembly
; DotNetTips.Spargine.Extensions.Properties.Resources.get_Thousand()
;                 return ResourceManager.GetString("Thousand", resourceCulture);
;                 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,28
       call      qword ptr [7FFE3A87E730]; DotNetTips.Spargine.Extensions.Properties.Resources.get_ResourceManager()
       mov       rcx,rax
       mov       r8,2166F802220
       mov       r8,[r8]
       mov       rdx,257045F1AE0
       mov       rax,[rax]
       mov       rax,[rax+48]
       add       rsp,28
       jmp       qword ptr [rax+28]
; Total bytes of code 51
```
```assembly
; DotNetTips.Spargine.Extensions.Properties.Resources.get_Hundred()
;                 return ResourceManager.GetString("Hundred", resourceCulture);
;                 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,28
       call      qword ptr [7FFE3A87E730]; DotNetTips.Spargine.Extensions.Properties.Resources.get_ResourceManager()
       mov       rcx,rax
       mov       r8,2166F802220
       mov       r8,[r8]
       mov       rdx,257045F1B08
       mov       rax,[rax]
       mov       rax,[rax+48]
       add       rsp,28
       jmp       qword ptr [rax+28]
; Total bytes of code 51
```
```assembly
; DotNetTips.Spargine.Extensions.Properties.Resources.get_AndLowerCase()
;                 return ResourceManager.GetString("AndLowerCase", resourceCulture);
;                 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,28
       call      qword ptr [7FFE3A87E730]; DotNetTips.Spargine.Extensions.Properties.Resources.get_ResourceManager()
       mov       rcx,rax
       mov       r8,2166F802220
       mov       r8,[r8]
       mov       rdx,257045F1B30
       mov       rax,[rax]
       mov       rax,[rax+48]
       add       rsp,28
       jmp       qword ptr [rax+28]
; Total bytes of code 51
```
```assembly
; System.Text.StringBuilder.Append(System.String)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       test      rdx,rdx
       je        short M09_L01
       lea       rax,[rdx+0C]
       mov       r8d,[rdx+8]
       test      r8d,r8d
       je        short M09_L01
       mov       rcx,[rbx+8]
       mov       edx,[rbx+18]
       lea       esi,[rdx+r8]
       cmp       esi,[rcx+8]
       ja        short M09_L03
       movsxd    rdx,edx
       lea       rcx,[rcx+rdx*2+10]
       cmp       r8d,2
       jle       short M09_L02
       mov       r8d,r8d
       add       r8,r8
       mov       rdx,rax
       call      qword ptr [7FFE3A245818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M09_L00:
       mov       [rbx+18],esi
M09_L01:
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M09_L02:
       movzx     edx,word ptr [rax]
       mov       [rcx],dx
       cmp       r8d,2
       jne       short M09_L00
       movzx     eax,word ptr [rax+2]
       mov       [rcx+2],ax
       jmp       short M09_L00
M09_L03:
       mov       rcx,rbx
       mov       rdx,rax
       call      qword ptr [7FFE3A3BF1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       jmp       short M09_L01
; Total bytes of code 121
```
```assembly
; System.Text.StringBuilder.Append(Char)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       ecx,[rbx+18]
       mov       eax,ecx
       mov       r8,[rbx+8]
       mov       r10d,[r8+8]
       cmp       r10d,eax
       jbe       short M10_L01
       mov       [r8+rax*2+10],dx
       inc       ecx
       mov       [rbx+18],ecx
M10_L00:
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
M10_L01:
       movzx     edx,dx
       mov       rcx,rbx
       call      qword ptr [7FFE3A3BF3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       jmp       short M10_L00
; Total bytes of code 60
```
```assembly
; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rdi,rdx
       mov       esi,r8d
       mov       eax,[rbx+1C]
       mov       ecx,[rbx+18]
       add       eax,ecx
       add       eax,esi
       cmp       eax,[rbx+20]
       jg        near ptr M11_L06
       cmp       eax,esi
       jl        near ptr M11_L06
       mov       rax,[rbx+8]
       mov       ebp,[rax+8]
       sub       ebp,ecx
       test      ebp,ebp
       jg        short M11_L01
M11_L00:
       sub       esi,ebp
       mov       ecx,[rbx+1C]
       lea       edx,[rsi+rcx]
       mov       eax,[rbx+18]
       add       edx,eax
       cmp       edx,[rbx+20]
       jg        near ptr M11_L09
       cmp       edx,esi
       jl        near ptr M11_L09
       add       ecx,eax
       mov       edx,ecx
       mov       eax,1F40
       cmp       edx,1F40
       cmovg     edx,eax
       cmp       esi,edx
       mov       eax,edx
       cmovge    eax,esi
       add       ecx,eax
       cmp       ecx,eax
       jl        near ptr M11_L10
       cmp       eax,400
       jge       short M11_L03
       movsxd    rdx,eax
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r14,rax
       jmp       short M11_L04
M11_L01:
       mov       rax,[rbx+8]
       test      rax,rax
       je        near ptr M11_L07
       mov       edx,[rax+8]
       cmp       edx,ecx
       jb        near ptr M11_L08
       mov       r8d,ecx
       lea       rax,[rax+r8*2+10]
       sub       edx,ecx
M11_L02:
       cmp       ebp,edx
       ja        near ptr M11_L12
       mov       r8d,ebp
       add       r8,r8
       mov       rcx,rax
       mov       rdx,rdi
       call      qword ptr [7FFE3A245818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rcx,[rbx+8]
       mov       ecx,[rcx+8]
       mov       [rbx+18],ecx
       jmp       near ptr M11_L00
M11_L03:
       mov       ecx,eax
       xor       edx,edx
       call      qword ptr [7FFE3A7FE838]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       r14,rax
M11_L04:
       mov       rcx,offset MT_System.Text.StringBuilder
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       ecx,[rbx+18]
       mov       [r15+18],ecx
       mov       ecx,[rbx+1C]
       mov       [r15+1C],ecx
       mov       rdx,[rbx+8]
       lea       rcx,[r15+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdx,[rbx+10]
       lea       rcx,[r15+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbx+20]
       mov       [r15+20],ecx
       lea       rcx,[rbx+10]
       mov       rdx,r15
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rbx+18]
       add       [rbx+1C],ecx
       xor       ecx,ecx
       mov       [rbx+18],ecx
       lea       rcx,[rbx+8]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       movsxd    r8,ebp
       lea       rdx,[rdi+r8*2]
       mov       r8,[rbx+8]
       test      r8,r8
       je        near ptr M11_L11
       lea       rcx,[r8+10]
       mov       r8d,[r8+8]
M11_L05:
       cmp       esi,r8d
       ja        near ptr M11_L12
       mov       r8d,esi
       add       r8,r8
       call      qword ptr [7FFE3A245818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       [rbx+18],esi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M11_L06:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,19685
       mov       rdx,7FFE3A184000
       call      qword ptr [7FFE3A467798]
       mov       rsi,rax
       call      qword ptr [7FFE3A9160E8]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFE3A46DA70]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M11_L07:
       test      ecx,ecx
       jne       short M11_L08
       xor       eax,eax
       xor       edx,edx
       jmp       near ptr M11_L02
M11_L08:
       call      qword ptr [7FFE3A3B7198]
       int       3
M11_L09:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,1969B
       mov       rdx,7FFE3A184000
       call      qword ptr [7FFE3A467798]
       mov       rsi,rax
       call      qword ptr [7FFE3A916130]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFE3A46DA70]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M11_L10:
       mov       rcx,offset MT_System.OutOfMemoryException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,rbx
       call      qword ptr [7FFE3A916148]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M11_L11:
       xor       ecx,ecx
       xor       r8d,r8d
       jmp       near ptr M11_L05
M11_L12:
       call      qword ptr [7FFE3A68D110]
       int       3
; Total bytes of code 626
```
```assembly
; System.Text.StringBuilder.AppendWithExpansion(Char)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       esi,edx
       mov       rcx,rbx
       mov       edx,1
       call      qword ptr [7FFE8D8837E0]; Precode of System.Text.StringBuilder.ExpandByABlock(Int32)
       mov       rax,[rbx+8]
       cmp       dword ptr [rax+8],0
       jbe       short M12_L00
       mov       [rax+10],si
       inc       dword ptr [rbx+18]
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M12_L00:
       call      qword ptr [7FFE8D868FD8]
       int       3
; Total bytes of code 56
```
```assembly
; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].get_Value()
       cmp       qword ptr [rcx+8],0
       jne       short M13_L00
       mov       rax,[rcx+18]
       ret
M13_L00:
       jmp       qword ptr [7FFE3A5D40D8]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
; Total bytes of code 18
```
```assembly
; System.Text.StringBuilder.set_Length(Int32)
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       esi,edx
       test      esi,esi
       jl        short M14_L01
       cmp       esi,[rbx+20]
       jg        short M14_L02
       test      esi,esi
       jne       near ptr M14_L03
       cmp       qword ptr [rbx+10],0
       jne       short M14_L03
       xor       ecx,ecx
       mov       [rbx+18],rcx
M14_L00:
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M14_L01:
       mov       ecx,3AD
       mov       rdx,7FFE3A184000
       call      qword ptr [7FFE3A467798]
       mov       rdx,rax
       mov       ecx,esi
       call      qword ptr [7FFE3A9152C0]
       int       3
M14_L02:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFE3A184000
       call      qword ptr [7FFE3A467798]
       mov       rsi,rax
       call      qword ptr [7FFE3A916130]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFE3A46DA70]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M14_L03:
       mov       ecx,[rbx+1C]
       add       ecx,[rbx+18]
       mov       r8d,esi
       sub       r8d,ecx
       test      r8d,r8d
       jle       short M14_L04
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFE3A9162C8]
       jmp       near ptr M14_L00
M14_L04:
       mov       rcx,rbx
       mov       edx,esi
       call      qword ptr [7FFE3A9162E0]
       mov       rdi,rax
       cmp       rdi,rbx
       je        near ptr M14_L09
       mov       rax,[rbx+8]
       mov       ecx,[rax+8]
       add       ecx,[rbx+1C]
       mov       eax,[rbx+1C]
       add       eax,[rbx+18]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       r8d,66666667
       mov       eax,r8d
       imul      edx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       edx,eax
       mov       rax,[rbx+8]
       mov       eax,[rax+8]
       cmp       edx,eax
       cmovl     edx,eax
       cmp       ecx,edx
       cmovg     ecx,edx
       sub       ecx,[rdi+1C]
       mov       rdx,[rdi+8]
       cmp       [rdx+8],ecx
       jge       short M14_L07
       cmp       ecx,400
       jge       short M14_L05
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       jmp       short M14_L06
M14_L05:
       xor       edx,edx
       call      qword ptr [7FFE3A7FE838]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rbp,rax
M14_L06:
       mov       rcx,[rdi+8]
       mov       r8d,[rdi+18]
       mov       rdx,rbp
       call      qword ptr [7FFE3A3B5050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[rbx+8]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M14_L08
M14_L07:
       mov       rdx,[rdi+8]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
M14_L08:
       mov       rdx,[rdi+10]
       lea       rcx,[rbx+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rdi+1C]
       mov       [rbx+1C],ecx
M14_L09:
       sub       esi,[rdi+1C]
       mov       [rbx+18],esi
       jmp       near ptr M14_L00
; Total bytes of code 399
```
```assembly
; Microsoft.Extensions.ObjectPool.DefaultObjectPool`1[[System.__Canon, System.Private.CoreLib]].ReturnCore(System.__Canon)
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rsi,rcx
       mov       rbx,rdx
       mov       rdi,[rsi+10]
       mov       rcx,offset Microsoft.Extensions.ObjectPool.StringBuilderPooledObjectPolicy.Return(System.Text.StringBuilder)
       cmp       [rdi+18],rcx
       jne       near ptr M15_L11
       mov       rcx,[rbx+8]
       mov       ecx,[rcx+8]
       add       ecx,[rbx+1C]
       mov       rdx,[rdi+8]
       cmp       ecx,[rdx+0C]
       jg        near ptr M15_L12
       cmp       dword ptr [rbx+20],0
       jl        short M15_L03
       cmp       qword ptr [rbx+10],0
       jne       near ptr M15_L04
       xor       ecx,ecx
       mov       [rbx+18],rcx
M15_L00:
       cmp       qword ptr [rsi+20],0
       jne       short M15_L02
       lea       rcx,[rsi+20]
       test      rcx,rcx
       je        near ptr M15_L13
       mov       rdx,rbx
       xor       r8d,r8d
       call      00007FFE99E657D0
       test      rax,rax
       jne       short M15_L02
M15_L01:
       mov       eax,1
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M15_L02:
       lea       rcx,[rsi+2C]
       mov       edx,1
       lock xadd [rcx],edx
       inc       edx
       cmp       edx,[rsi+28]
       jg        near ptr M15_L15
       mov       rsi,[rsi+18]
       mov       rcx,[rsi+10]
       mov       rdx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFE3A87E820]; System.Collections.Concurrent.ConcurrentQueueSegment`1[[System.__Canon, System.Private.CoreLib]].TryEnqueue(System.__Canon)
       test      eax,eax
       jne       short M15_L01
       jmp       near ptr M15_L14
M15_L03:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFE3A184000
       call      qword ptr [7FFE3A467798]
       mov       rsi,rax
       call      qword ptr [7FFE3A916130]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFE3A46DA70]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M15_L04:
       mov       ecx,[rbx+1C]
       add       ecx,[rbx+18]
       mov       r8d,ecx
       neg       r8d
       test      r8d,r8d
       jle       short M15_L05
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFE3A9162C8]
       jmp       near ptr M15_L00
M15_L05:
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFE3A9162E0]
       mov       rdi,rax
       cmp       rdi,rbx
       je        near ptr M15_L10
       mov       rax,[rbx+8]
       mov       ecx,[rax+8]
       add       ecx,[rbx+1C]
       mov       eax,[rbx+1C]
       add       eax,[rbx+18]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       r8d,66666667
       mov       eax,r8d
       imul      edx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       edx,eax
       mov       rax,[rbx+8]
       mov       eax,[rax+8]
       cmp       edx,eax
       cmovl     edx,eax
       cmp       ecx,edx
       cmovg     ecx,edx
       sub       ecx,[rdi+1C]
       mov       rdx,[rdi+8]
       cmp       [rdx+8],ecx
       jge       short M15_L08
       cmp       ecx,400
       jge       short M15_L06
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       jmp       short M15_L07
M15_L06:
       xor       edx,edx
       call      qword ptr [7FFE3A7FE838]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rbp,rax
M15_L07:
       mov       rcx,[rdi+8]
       mov       r8d,[rdi+18]
       mov       rdx,rbp
       call      qword ptr [7FFE3A3B5050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[rbx+8]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M15_L09
M15_L08:
       mov       rdx,[rdi+8]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
M15_L09:
       mov       rdx,[rdi+10]
       lea       rcx,[rbx+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rdi+1C]
       mov       [rbx+1C],ecx
M15_L10:
       mov       ecx,[rdi+1C]
       neg       ecx
       mov       [rbx+18],ecx
       jmp       near ptr M15_L00
M15_L11:
       mov       rdx,rbx
       mov       rcx,[rdi+8]
       call      qword ptr [rdi+18]
       test      eax,eax
       jne       near ptr M15_L00
M15_L12:
       xor       eax,eax
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M15_L13:
       call      qword ptr [7FFE3A915DB8]
       int       3
M15_L14:
       mov       rcx,rsi
       mov       rdx,rbx
       call      qword ptr [7FFE3A916400]
       jmp       near ptr M15_L01
M15_L15:
       add       rsi,2C
       lock dec  dword ptr [rsi]
       jmp       short M15_L12
; Total bytes of code 564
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
; System.Collections.Concurrent.ConcurrentQueueSegment`1[[System.__Canon, System.Private.CoreLib]].TryDequeue(System.__Canon ByRef)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,30
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rdi,[rbx+8]
       xor       eax,eax
       mov       [rsp+28],eax
M17_L00:
       mov       ebp,[rbx+60]
       mov       eax,ebp
       and       eax,[rbx+18]
       mov       r14d,[rdi+8]
       cmp       eax,r14d
       jae       near ptr M17_L05
       mov       r15d,eax
       shl       r15,4
       lea       r13,[rdi+r15+10]
       mov       ecx,[r13+8]
       lea       edx,[rbp+1]
       sub       ecx,edx
       jne       short M17_L02
       lea       rcx,[rbx+60]
       mov       eax,ebp
       lock cmpxchg [rcx],edx
       cmp       eax,ebp
       jne       short M17_L00
       mov       rdx,[rdi+r15+10]
       mov       rcx,rsi
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       cmp       byte ptr [rbx+1C],0
       jne       short M17_L01
       xor       eax,eax
       mov       [rdi+r15+10],rax
       add       ebp,r14d
       mov       [r13+8],ebp
M17_L01:
       mov       eax,1
       add       rsp,30
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M17_L02:
       test      ecx,ecx
       jge       short M17_L00
       movzx     ecx,byte ptr [rbx+1D]
       mov       edx,[rbx+0A0]
       mov       eax,edx
       sub       eax,ebp
       test      eax,eax
       jle       short M17_L04
       test      ecx,ecx
       je        short M17_L03
       mov       rcx,[rbx+8]
       mov       ecx,[rcx+8]
       add       ecx,ecx
       sub       edx,ecx
       sub       edx,ebp
       test      edx,edx
       jle       short M17_L04
M17_L03:
       lea       rcx,[rsp+28]
       mov       edx,0FFFFFFFF
       call      qword ptr [7FFE3A9163E8]
       jmp       near ptr M17_L00
M17_L04:
       xor       eax,eax
       mov       [rsi],rax
       add       rsp,30
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M17_L05:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 231
```
```assembly
; DotNetTips.Spargine.Extensions.Properties.Resources.get_Zero()
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
;                 return ResourceManager.GetString("Zero", resourceCulture);
;                 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       call      qword ptr [7FFE3A87E730]; DotNetTips.Spargine.Extensions.Properties.Resources.get_ResourceManager()
       mov       [rbp-8],rax
       mov       rcx,[rbp-8]
       mov       rax,2166F802220
       mov       r8,[rax]
       mov       rdx,257045F16F0
       mov       rax,[rbp-8]
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+28]
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 74
```
```assembly
; System.String.FastAllocateString(IntPtr)
       mov       rdx,rcx
       mov       rcx,offset MT_System.String
       jmp       near ptr 00007FFE99EC4D30
; Total bytes of code 18
```
```assembly
; System.String.Concat(System.String, System.String, System.String)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rdi,rdx
       mov       rsi,r8
       test      rbx,rbx
       je        near ptr M20_L02
       mov       ebp,[rbx+8]
       test      ebp,ebp
       je        near ptr M20_L02
       test      rdi,rdi
       je        near ptr M20_L01
       mov       r14d,[rdi+8]
       test      r14d,r14d
       je        near ptr M20_L01
       test      rsi,rsi
       je        near ptr M20_L00
       cmp       dword ptr [rsi+8],0
       je        near ptr M20_L00
       mov       r15d,ebp
       mov       ecx,r14d
       add       rcx,r15
       mov       eax,[rsi+8]
       add       rcx,rax
       cmp       rcx,7FFFFFFF
       jg        near ptr M20_L03
       movsxd    rcx,ecx
       call      qword ptr [7FFE8D87B9F0]; Precode of System.String.FastAllocateString(IntPtr)
       mov       r13,rax
       cmp       [r13],r13b
       lea       r12,[r13+0C]
       mov       rcx,r12
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFE8D87D930]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       lea       rcx,[r12+r15*2]
       mov       r8d,r14d
       add       r8,r8
       lea       rdx,[rdi+0C]
       call      qword ptr [7FFE8D87D930]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       add       ebp,r14d
       movsxd    rcx,ebp
       lea       rcx,[r12+rcx*2]
       mov       r8d,[rsi+8]
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFE8D87D930]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,r13
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M20_L00:
       mov       rdx,rdi
       mov       rcx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax]
M20_L01:
       mov       rdx,rsi
       mov       rcx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax]
M20_L02:
       mov       rdx,rsi
       mov       rcx,rdi
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [rax]
M20_L03:
       call      qword ptr [7FFE8D87F490]
       int       3
; Total bytes of code 323
```
```assembly
; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
M21_L00:
       mov       rsi,[rbx+8]
       test      rsi,rsi
       je        short M21_L01
       mov       ecx,[rsi+10]
       cmp       ecx,8
       jne       short M21_L03
       mov       rcx,rbx
       mov       rdx,rsi
       xor       r8d,r8d
       call      qword ptr [7FFE8D88E1B0]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ExecutionAndPublication(System.LazyHelper, Boolean)
M21_L01:
       cmp       qword ptr [rbx+8],0
       jne       short M21_L02
       mov       rax,[rbx+18]
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M21_L02:
       mov       rcx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [rax]
M21_L03:
       cmp       ecx,8
       ja        short M21_L04
       mov       ecx,ecx
       lea       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       edx,[rdx+rcx*4]
       lea       r8,[M21_L00]
       add       rdx,r8
       jmp       rdx
M21_L04:
       mov       rcx,[rsi+8]
       cmp       [rcx],ecx
       call      qword ptr [7FFE8D884C80]
       int       3
       mov       rcx,rbx
       call      qword ptr [7FFE8D88E1A0]
       jmp       short M21_L01
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFE8D88E1A8]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ViaFactory(System.Threading.LazyThreadSafetyMode)
       jmp       short M21_L01
       mov       rcx,[rbx]
       call      qword ptr [7FFE8D86B838]
       mov       rcx,rax
       call      qword ptr [7FFE8D872EA0]
       mov       rcx,rax
       call      qword ptr [7FFE8D894010]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFE8D88E1B8]
       jmp       near ptr M21_L01
       mov       rax,[rbx+10]
       test      rax,rax
       je        short M21_L05
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFE8D88E1B8]
       jmp       near ptr M21_L01
M21_L05:
       mov       rcx,rbx
       call      qword ptr [7FFE8D88E1C8]
       jmp       near ptr M21_L01
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8d,1
       call      qword ptr [7FFE8D88E1B0]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ExecutionAndPublication(System.LazyHelper, Boolean)
       jmp       near ptr M21_L01
; Total bytes of code 269
```

