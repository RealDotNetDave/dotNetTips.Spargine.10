## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateAddressRef()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,1A8
       lea       rbp,[rsp+1E0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-180],xmm4
       vmovdqa   xmmword ptr [rbp-170],xmm4
       mov       rax,0FFFFFFFFFFFFFEE0
M00_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M00_L00
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       lea       rcx,[rbp-148]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       [rbp-110],rax
       mov       rcx,rsp
       mov       [rbp-130],rcx
       mov       rcx,rbp
       mov       [rbp-120],rcx
       mov       rcx,298B10012F0
       mov       rcx,[rcx]
       cmp       qword ptr [rcx+8],0
       jne       near ptr M00_L52
       mov       rdx,[rcx+18]
M00_L01:
       test      rdx,rdx
       je        near ptr M00_L53
       mov       rbx,rdx
       test      rbx,rbx
       je        near ptr M00_L61
       mov       rcx,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Data.Models.Country>
       cmp       [rbx],rcx
       je        near ptr M00_L34
       mov       rcx,rbx
       mov       r11,7FFC89600A00
       call      qword ptr [r11]
M00_L02:
       test      eax,eax
       je        near ptr M00_L42
       mov       rcx,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Data.Models.Country>
       cmp       [rbx],rcx
       je        near ptr M00_L37
       mov       rcx,rbx
       mov       r11,7FFC89600A08
       call      qword ptr [r11]
       mov       esi,eax
M00_L03:
       mov       edi,esi
       test      edi,edi
       jl        near ptr M00_L54
       mov       rcx,gs:[58]
       mov       rcx,[rcx+30]
       cmp       dword ptr [rcx+238],8
       jle       near ptr M00_L55
       mov       rcx,[rcx+240]
       mov       rax,[rcx+40]
       test      rax,rax
       je        near ptr M00_L55
M00_L04:
       mov       rcx,[rax+10]
       test      rcx,rcx
       jne       short M00_L05
       call      qword ptr [7FFC89C8FBA0]; System.Random+ThreadSafeRandom.Create()
       mov       rcx,rax
M00_L05:
       mov       rax,[rcx+8]
       mov       rdx,[rcx+10]
       mov       r11,[rcx+18]
       mov       r8,[rcx+20]
       mov       r10,rdx
       shl       r10,11
       xor       r11,rax
       xor       r8,rdx
       lea       r9,[rdx+rdx*4]
       rol       r9,7
       lea       r9,[r9+r9*8]
       xor       rdx,r11
       xor       rax,r8
       xor       r11,r10
       rol       r8,2D
       mov       [rcx+8],rax
       mov       [rcx+10],rdx
       mov       [rcx+18],r11
       mov       [rcx+20],r8
       mov       r11d,edi
       shr       r9,20
       mov       r8d,r9d
       imul      r11,r8
       mov       r8d,r11d
       cmp       r8d,edi
       jb        near ptr M00_L56
M00_L06:
       shr       r11,20
       mov       edx,r11d
       mov       rcx,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Data.Models.Country>
       cmp       [rbx],rcx
       je        near ptr M00_L40
       mov       rcx,rbx
       mov       r11,7FFC89600A10
       call      qword ptr [r11]
M00_L07:
       mov       [rbp-150],rax
       xor       ecx,ecx
       mov       [rbp-40],rcx
       mov       [rbp-40],rcx
       mov       rcx,298B10012E8
       mov       rbx,[rcx]
       cmp       qword ptr [rbx+8],0
       je        near ptr M00_L83
       mov       rsi,[rbx+18]
       mov       rcx,offset MT_System.Collections.Generic.ObjectEqualityComparer<System.Type>
       cmp       [rsi],rcx
       jne       near ptr M00_L74
       mov       rcx,2D945F5B860
       mov       [rbp-90],rcx
       xor       ecx,ecx
       mov       [rbp-98],rcx
       lea       rcx,[rbp-90]
       cmp       qword ptr [rbp-98],0
       jne       short M00_L08
       mov       rcx,[rbp-90]
       mov       [rbp-98],rcx
       lea       rcx,[rbp-98]
       cmp       qword ptr [rbp-98],0
       je        near ptr M00_L72
M00_L08:
       mov       rdi,[rcx]
       mov       rcx,offset MT_System.RuntimeType
       cmp       [rdi],rcx
       jne       near ptr M00_L73
       mov       rcx,rdi
       call      00007FFCE92B0F30
       test      eax,eax
       je        near ptr M00_L43
M00_L09:
       mov       edi,eax
M00_L10:
       xor       ecx,ecx
       mov       [rbp-98],rcx
M00_L11:
       mov       rcx,[rbx+8]
       mov       edx,edi
       imul      rdx,[rbx+30]
       shr       rdx,20
       inc       rdx
       mov       eax,[rcx+8]
       imul      rdx,rax
       shr       rdx,20
       cmp       edx,[rcx+8]
       jae       near ptr M00_L114
       mov       edx,edx
       lea       rcx,[rcx+rdx*4+10]
       mov       r14d,[rcx]
       mov       rbx,[rbx+10]
       xor       r15d,r15d
       dec       r14d
       mov       r13d,[rbx+8]
       cmp       r13d,r14d
       jbe       near ptr M00_L83
       mov       rcx,offset MT_System.Collections.Generic.ObjectEqualityComparer<System.Type>
       cmp       [rsi],rcx
       jne       near ptr M00_L46
M00_L12:
       mov       ecx,r14d
       lea       rcx,[rcx+rcx*2]
       lea       r12,[rbx+rcx*8+10]
       cmp       [r12+10],edi
       jne       near ptr M00_L45
       mov       rax,[r12]
       test      rax,rax
       je        near ptr M00_L45
       mov       rcx,offset MT_System.RuntimeType
       cmp       [rax],rcx
       jne       near ptr M00_L44
       mov       rcx,2D945F5B860
       cmp       rax,rcx
       sete      r8b
       movzx     r8d,r8b
M00_L13:
       test      r8d,r8d
       je        near ptr M00_L45
M00_L14:
       add       r12,8
M00_L15:
       test      r12,r12
       je        near ptr M00_L84
       mov       rbx,[r12]
       mov       [rbp-158],rbx
       mov       rcx,[rbp-150]
       mov       rbx,[rcx+8]
       test      rbx,rbx
       je        near ptr M00_L85
M00_L16:
       test      rbx,rbx
       je        near ptr M00_L48
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.IList<DotNetTips.Spargine.Tester.Data.Models.State>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       test      rsi,rsi
       je        near ptr M00_L91
       mov       rcx,rsi
       mov       r11,7FFC89600A68
       call      qword ptr [r11]
       test      eax,eax
       je        near ptr M00_L47
       mov       rcx,rsi
       mov       r11,7FFC89600A70
       call      qword ptr [r11]
       mov       ebx,eax
       test      ebx,ebx
       jl        near ptr M00_L86
       mov       rcx,gs:[58]
       mov       rcx,[rcx+30]
       cmp       dword ptr [rcx+238],8
       jle       near ptr M00_L87
       mov       rcx,[rcx+240]
       mov       rax,[rcx+40]
       test      rax,rax
       je        near ptr M00_L87
M00_L17:
       mov       rcx,[rax+10]
       test      rcx,rcx
       jne       short M00_L18
       call      qword ptr [7FFC89C8FBA0]; System.Random+ThreadSafeRandom.Create()
       mov       rcx,rax
M00_L18:
       mov       rax,[rcx+8]
       mov       rdx,[rcx+10]
       mov       r11,[rcx+18]
       mov       r8,[rcx+20]
       mov       r10,rdx
       shl       r10,11
       xor       r11,rax
       xor       r8,rdx
       lea       r9,[rdx+rdx*4]
       rol       r9,7
       lea       r9,[r9+r9*8]
       xor       rdx,r11
       xor       rax,r8
       xor       r11,r10
       rol       r8,2D
       mov       [rcx+8],rax
       mov       [rcx+10],rdx
       mov       [rcx+18],r11
       mov       [rcx+20],r8
       mov       r11d,ebx
       shr       r9,20
       mov       r8d,r9d
       imul      r11,r8
       mov       r8d,r11d
       cmp       r8d,ebx
       jb        near ptr M00_L88
M00_L19:
       mov       rdx,r11
       shr       rdx,20
       mov       rcx,rsi
       mov       r11,7FFC89600A78
       call      qword ptr [r11]
M00_L20:
       mov       rbx,rax
M00_L21:
       test      rbx,rbx
       je        near ptr M00_L50
       mov       rsi,[rbx+8]
       test      rsi,rsi
       je        near ptr M00_L102
M00_L22:
       test      rsi,rsi
       je        near ptr M00_L50
       mov       rdx,rsi
       mov       rcx,offset MT_System.Collections.Generic.IList<DotNetTips.Spargine.Tester.Data.Models.City>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       je        near ptr M00_L108
       mov       rcx,rdi
       mov       r11,7FFC89600AA8
       call      qword ptr [r11]
       test      eax,eax
       je        near ptr M00_L49
       mov       rcx,rdi
       mov       r11,7FFC89600AB0
       call      qword ptr [r11]
       mov       esi,eax
       test      esi,esi
       jl        near ptr M00_L103
       mov       rcx,gs:[58]
       mov       rcx,[rcx+30]
       cmp       dword ptr [rcx+238],8
       jle       near ptr M00_L104
       mov       rcx,[rcx+240]
       mov       rax,[rcx+40]
       test      rax,rax
       je        near ptr M00_L104
M00_L23:
       mov       rcx,[rax+10]
       test      rcx,rcx
       jne       short M00_L24
       call      qword ptr [7FFC89C8FBA0]; System.Random+ThreadSafeRandom.Create()
       mov       rcx,rax
M00_L24:
       mov       rax,[rcx+8]
       mov       rdx,[rcx+10]
       mov       r11,[rcx+18]
       mov       r8,[rcx+20]
       mov       r10,rdx
       shl       r10,11
       xor       r11,rax
       xor       r8,rdx
       lea       r9,[rdx+rdx*4]
       rol       r9,7
       lea       r9,[r9+r9*8]
       xor       rdx,r11
       xor       rax,r8
       xor       r11,r10
       rol       r8,2D
       mov       [rcx+8],rax
       mov       [rcx+10],rdx
       mov       [rcx+18],r11
       mov       [rcx+20],r8
       mov       r11d,esi
       shr       r9,20
       mov       r8d,r9d
       imul      r11,r8
       mov       r8d,r11d
       cmp       r8d,esi
       jb        near ptr M00_L105
M00_L25:
       mov       rdx,r11
       shr       rdx,20
       mov       rcx,rdi
       mov       r11,7FFC89600AB8
       call      qword ptr [r11]
M00_L26:
       mov       rsi,rax
M00_L27:
       mov       [rbp-170],rbx
       mov       [rbp-188],rsi
M00_L28:
       lea       rcx,[rbp-100]
       mov       rax,7FFC899E1FF0
       mov       [rbp-138],rax
       lea       rax,[M00_L29]
       mov       [rbp-128],rax
       mov       rax,[rbp-110]
       lea       rdx,[rbp-148]
       mov       [rax+8],rdx
       mov       rax,[rbp-110]
       mov       byte ptr [rax+4],0
       mov       rax,7FFD85198980
       vzeroupper
       call      rax
M00_L29:
       mov       rcx,[rbp-110]
       mov       byte ptr [rcx+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M00_L30
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M00_L30:
       mov       r8,[rbp-110]
       mov       rcx,[rbp-140]
       mov       [r8+8],rcx
       test      eax,eax
       jne       near ptr M00_L111
       vmovups   xmm0,[rbp-100]
       vmovups   [rbp-0F0],xmm0
       mov       r8,298B1000100
       mov       r8,[r8]
       lea       rcx,[rbp-0F0]
       mov       rdx,2D945F60050
       call      qword ptr [7FFC896B7120]; System.Guid.ToString(System.String, System.IFormatProvider)
       mov       rbx,rax
       mov       ecx,5
       call      qword ptr [7FFC89C8F780]; DotNetTips.Spargine.Tester.RandomData.GenerateNumber(Int32)
       mov       rsi,rax
       mov       ecx,13
       mov       edx,61
       mov       r8d,7A
       call      qword ptr [7FFC89D04600]; DotNetTips.Spargine.Tester.RandomData.GenerateWord(Int32, Char, Char)
       mov       r8,rax
       mov       rcx,rsi
       mov       rdx,2D945F57C88
       call      qword ptr [7FFC896B7828]; System.String.Concat(System.String, System.String, System.String)
       mov       rsi,rax
       mov       ecx,19
       call      qword ptr [7FFC89D048A0]; DotNetTips.Spargine.Tester.RandomData.GenerateAddressLineTwo(Int32)
       mov       rdi,rax
       mov       rcx,[rbp-188]
       call      qword ptr [7FFC89D048B8]; DotNetTips.Spargine.Tester.RandomData.GetCityName(DotNetTips.Spargine.Tester.Data.Models.City)
       mov       r14,rax
       mov       rcx,[rbp-150]
       mov       r15,[rcx+68]
       mov       rcx,2D945F50008
       test      r15,r15
       cmove     r15,rcx
       mov       ecx,14
       mov       edx,61
       mov       r8d,7A
       call      qword ptr [7FFC89D04600]; DotNetTips.Spargine.Tester.RandomData.GenerateWord(Int32, Char, Char)
       mov       r13,rax
       mov       rcx,[rbp-150]
       mov       ecx,[rcx+0B8]
       call      qword ptr [7FFC89C8F780]; DotNetTips.Spargine.Tester.RandomData.GenerateNumber(Int32)
       mov       r12,rax
       mov       rcx,[rbp-150]
       mov       rdx,[rbp-188]
       call      qword ptr [7FFC89D04900]; DotNetTips.Spargine.Tester.RandomData.GeneratePostalCode(DotNetTips.Spargine.Tester.Data.Models.Country, DotNetTips.Spargine.Tester.Data.Models.City)
       mov       rcx,[rbp-170]
       test      rcx,rcx
       je        near ptr M00_L51
       mov       rcx,[rcx+20]
M00_L31:
       mov       rdx,2D945F50008
       test      rcx,rcx
       cmove     rcx,rdx
       mov       [rsp+20],r14
       mov       [rsp+28],r15
       mov       [rsp+30],r13
       mov       [rsp+38],r12
       mov       [rsp+40],rax
       mov       [rsp+48],rcx
       lea       rcx,[rbp-0E0]
       mov       rdx,rbx
       mov       r8,rsi
       mov       r9,rdi
       call      qword ptr [7FFC89D04930]; DotNetTips.Spargine.Tester.RandomData+AddressComponents..ctor(System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String)
       vmovdqu   ymm0,ymmword ptr [rbp-0E0]
       vmovdqu   ymmword ptr [rbp-88],ymm0
       vmovdqu   ymm0,ymmword ptr [rbp-0C0]
       vmovdqu   ymmword ptr [rbp-68],ymm0
       mov       rcx,[rbp-0A0]
       mov       [rbp-48],rcx
       mov       rcx,offset DotNetTips.Spargine.Tester.RandomData+<>c.<.cctor>b__110_2(AddressComponents)
       mov       rbx,[rbp-158]
       cmp       [rbx+18],rcx
       jne       near ptr M00_L112
       mov       rcx,[rbx+8]
       lea       rdx,[rbp-88]
       call      qword ptr [7FFC89AF5440]; DotNetTips.Spargine.Tester.RandomData+<>c.<.cctor>b__110_2(AddressComponents)
M00_L32:
       mov       rcx,rax
       test      rcx,rcx
       je        short M00_L33
       mov       r10,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Address
       cmp       [rcx],r10
       jne       near ptr M00_L113
M00_L33:
       mov       [rbp-108],rcx
       mov       rax,[rbp+10]
       mov       rcx,[rax+90]
       lea       r8,[rbp-108]
       mov       rdx,7FFC89D6F3D0
       cmp       [rcx],ecx
       call      qword ptr [7FFC89D0E2F8]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       vzeroupper
       add       rsp,1A8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L34:
       mov       rcx,[rbx+8]
       mov       rax,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Data.Models.Country>
       cmp       [rcx],rax
       jne       short M00_L36
       call      qword ptr [7FFC89B07D98]; System.Collections.ObjectModel.ReadOnlyCollection`1[[System.__Canon, System.Private.CoreLib]].get_Count()
M00_L35:
       jmp       near ptr M00_L02
M00_L36:
       mov       r11,7FFC89600A18
       call      qword ptr [r11]
       jmp       short M00_L35
M00_L37:
       mov       rcx,[rbx+8]
       mov       rax,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Data.Models.Country>
       cmp       [rcx],rax
       jne       short M00_L39
       call      qword ptr [7FFC89B07D98]; System.Collections.ObjectModel.ReadOnlyCollection`1[[System.__Canon, System.Private.CoreLib]].get_Count()
       mov       esi,eax
M00_L38:
       jmp       near ptr M00_L03
M00_L39:
       mov       r11,7FFC89600A20
       call      qword ptr [r11]
       mov       esi,eax
       jmp       short M00_L38
M00_L40:
       mov       rcx,[rbx+8]
       mov       rax,offset MT_DotNetTips.Spargine.Tester.Data.Models.Country[]
       cmp       [rcx],rax
       jne       near ptr M00_L60
       cmp       [rcx+8],edx
       jbe       near ptr M00_L59
       mov       eax,edx
       mov       rax,[rcx+rax*8+10]
M00_L41:
       jmp       near ptr M00_L07
M00_L42:
       xor       eax,eax
       jmp       near ptr M00_L07
M00_L43:
       mov       rcx,rdi
       call      qword ptr [7FFC896BE970]; System.Runtime.CompilerServices.RuntimeHelpers.<GetHashCode>g__GetHashCodeWorker|15_0(System.Object)
       jmp       near ptr M00_L09
M00_L44:
       mov       rcx,rax
       mov       rdx,2D945F5B860
       mov       rax,[rax]
       mov       rax,[rax+40]
       call      qword ptr [rax+10]
       mov       r8d,eax
       jmp       near ptr M00_L13
M00_L45:
       mov       r14d,[r12+14]
       inc       r15d
       mov       r13d,[rbx+8]
       cmp       r13d,r15d
       jb        near ptr M00_L82
       cmp       r13d,r14d
       jbe       near ptr M00_L83
       jmp       near ptr M00_L12
M00_L46:
       mov       ecx,r14d
       lea       rcx,[rcx+rcx*2]
       lea       r12,[rbx+rcx*8+10]
       cmp       [r12+10],edi
       jne       near ptr M00_L77
       jmp       near ptr M00_L75
M00_L47:
       xor       eax,eax
       jmp       near ptr M00_L20
M00_L48:
       xor       ebx,ebx
       jmp       near ptr M00_L21
M00_L49:
       xor       eax,eax
       jmp       near ptr M00_L26
M00_L50:
       xor       esi,esi
       mov       [rbp-188],rsi
       mov       [rbp-170],rbx
       jmp       near ptr M00_L28
M00_L51:
       xor       ecx,ecx
       jmp       near ptr M00_L31
M00_L52:
       call      qword ptr [7FFC89A441B0]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       mov       rdx,rax
       jmp       near ptr M00_L01
M00_L53:
       call      qword ptr [7FFC89C8E820]
       mov       ecx,71
       mov       rdx,7FFC89AB2030
       call      qword ptr [7FFC898D7798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFC89994F28
       call      qword ptr [7FFC898D7798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC896B7840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,1
       mov       rdx,7FFC89AB2030
       call      qword ptr [7FFC898D7798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC896B7840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFC89DA7078]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFC89DA6370]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L54:
       mov       ecx,21AC
       mov       rdx,7FFC895F4000
       call      qword ptr [7FFC898D7798]
       mov       rdx,rax
       mov       ecx,esi
       call      qword ptr [7FFC89DA4D80]
       int       3
M00_L55:
       mov       ecx,8
       call      qword ptr [7FFC89DA50E0]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       near ptr M00_L04
M00_L56:
       mov       eax,edi
       neg       eax
       xor       edx,edx
       div       edi
       jmp       short M00_L58
M00_L57:
       mov       r11,[rcx+8]
       mov       r8,[rcx+10]
       mov       rax,[rcx+18]
       mov       r10,[rcx+20]
       mov       r9,r8
       shl       r9,11
       xor       rax,r11
       xor       r10,r8
       lea       rsi,[r8+r8*4]
       rol       rsi,7
       lea       rsi,[rsi+rsi*8]
       xor       r8,rax
       xor       r11,r10
       xor       rax,r9
       rol       r10,2D
       mov       [rcx+8],r11
       mov       [rcx+10],r8
       mov       [rcx+18],rax
       mov       [rcx+20],r10
       mov       r11d,edi
       shr       rsi,20
       mov       eax,esi
       imul      r11,rax
       mov       r8d,r11d
M00_L58:
       cmp       r8d,edx
       jb        short M00_L57
       jmp       near ptr M00_L06
M00_L59:
       call      qword ptr [7FFC89D0ED48]
       int       3
M00_L60:
       mov       r11,7FFC89600A28
       call      qword ptr [r11]
       jmp       near ptr M00_L41
M00_L61:
       mov       rbx,rdx
       test      rbx,rbx
       je        near ptr M00_L70
       mov       rcx,rbx
       mov       r11,7FFC89600A30
       call      qword ptr [r11]
       test      eax,eax
       jne       short M00_L62
       xor       eax,eax
       mov       [rbp-168],rax
       jmp       near ptr M00_L68
M00_L62:
       mov       rcx,298B1001DC0
       mov       rcx,[rcx]
       mov       edx,eax
       call      qword ptr [7FFC89CEBDA0]; System.Random+ThreadSafeRandom.Next(Int32)
       mov       esi,eax
       xor       edi,edi
       mov       rcx,rbx
       mov       r11,7FFC89600A38
       call      qword ptr [r11]
       mov       [rbp-160],rax
M00_L63:
       mov       rcx,[rbp-160]
       mov       r11,7FFC89600A40
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L66
       mov       rcx,[rbp-160]
       mov       r11,7FFC89600A48
       call      qword ptr [r11]
       cmp       edi,esi
       je        short M00_L64
       add       edi,1
       jo        short M00_L65
       jmp       short M00_L63
M00_L64:
       mov       [rbp-168],rax
       jmp       short M00_L67
M00_L65:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L66:
       mov       rcx,[rbp-160]
       mov       r11,7FFC89600A50
       call      qword ptr [r11]
       xor       eax,eax
       jmp       short M00_L69
M00_L67:
       call      M00_L115
       nop
M00_L68:
       mov       rax,[rbp-168]
M00_L69:
       jmp       near ptr M00_L07
M00_L70:
       mov       rcx,7FFC89E949B0
       call      qword ptr [7FFC89A46BC8]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       rbx,rax
       cmp       dword ptr [rbx+8],0
       je        short M00_L71
       mov       rcx,298B1001DC0
       mov       rcx,[rcx]
       mov       edx,[rbx+8]
       call      qword ptr [7FFC89CEBDA0]; System.Random+ThreadSafeRandom.Next(Int32)
       cmp       eax,[rbx+8]
       jae       near ptr M00_L114
       mov       ecx,eax
       mov       rax,[rbx+rcx*8+10]
       jmp       near ptr M00_L07
M00_L71:
       xor       eax,eax
       jmp       near ptr M00_L07
M00_L72:
       xor       edi,edi
       jmp       near ptr M00_L10
M00_L73:
       mov       rcx,rdi
       mov       rax,[rdi]
       mov       rax,[rax+40]
       call      qword ptr [rax+18]
       mov       edi,eax
       jmp       near ptr M00_L10
M00_L74:
       mov       rcx,rsi
       mov       r11,7FFC89600A58
       mov       rdx,2D945F5B860
       call      qword ptr [r11]
       mov       edi,eax
       jmp       near ptr M00_L11
M00_L75:
       mov       rax,[r12]
       mov       rcx,offset MT_System.Collections.Generic.ObjectEqualityComparer<System.Type>
       cmp       [rsi],rcx
       je        short M00_L76
       mov       rcx,rsi
       mov       rdx,rax
       mov       r11,7FFC89600A60
       mov       r8,2D945F5B860
       call      qword ptr [r11]
       mov       r8d,eax
       jmp       short M00_L80
M00_L76:
       test      rax,rax
       jne       short M00_L78
M00_L77:
       mov       r14d,[r12+14]
       inc       r15d
       mov       r13d,[rbx+8]
       cmp       r13d,r15d
       jae       short M00_L81
       jmp       short M00_L82
M00_L78:
       mov       rcx,offset MT_System.RuntimeType
       cmp       [rax],rcx
       je        short M00_L79
       mov       rcx,rax
       mov       rdx,2D945F5B860
       mov       rax,[rax]
       mov       rax,[rax+40]
       call      qword ptr [rax+10]
       mov       r8d,eax
       jmp       short M00_L80
M00_L79:
       mov       rcx,2D945F5B860
       cmp       rax,rcx
       sete      r8b
       movzx     r8d,r8b
M00_L80:
       test      r8d,r8d
       jne       near ptr M00_L14
       jmp       short M00_L77
M00_L81:
       cmp       r13d,r14d
       jbe       short M00_L83
       jmp       near ptr M00_L46
M00_L82:
       call      qword ptr [7FFC898D7A08]
       int       3
M00_L83:
       xor       r12d,r12d
       jmp       near ptr M00_L15
M00_L84:
       call      qword ptr [7FFC898D5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rbx,rax
       mov       rcx,offset MT_System.NotSupportedException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,2D945F5B860
       call      qword ptr [7FFC895FA310]; Precode of System.RuntimeType.get_FullName()
       mov       rdi,rax
       mov       ecx,0C89
       mov       rdx,7FFC89994458
       call      qword ptr [7FFC898D7798]
       mov       [rsp+20],rax
       mov       r9,rdi
       mov       r8,298B1001308
       mov       r8,[r8]
       mov       rdx,rbx
       mov       rcx,7FFC89B04E38
       call      qword ptr [7FFC89AF5110]
       mov       rdx,rax
       mov       rcx,rsi
       call      qword ptr [7FFC898D77B0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L85:
       mov       rcx,offset MT_System.Collections.ObjectModel.Collection<DotNetTips.Spargine.Tester.Data.Models.State>
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC89C8FA68]; System.Collections.ObjectModel.Collection`1[[System.__Canon, System.Private.CoreLib]]..ctor()
       mov       rcx,[rbp-150]
       lea       rcx,[rcx+8]
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L16
M00_L86:
       mov       ecx,21AC
       mov       rdx,7FFC895F4000
       call      qword ptr [7FFC898D7798]
       mov       rdx,rax
       mov       ecx,ebx
       call      qword ptr [7FFC89DA4D80]
       int       3
M00_L87:
       mov       ecx,8
       call      qword ptr [7FFC89DA50E0]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       near ptr M00_L17
M00_L88:
       mov       eax,ebx
       neg       eax
       xor       edx,edx
       div       ebx
       jmp       short M00_L90
M00_L89:
       mov       r11,[rcx+8]
       mov       r8,[rcx+10]
       mov       rax,[rcx+18]
       mov       r10,[rcx+20]
       mov       r9,r8
       shl       r9,11
       xor       rax,r11
       xor       r10,r8
       lea       rdi,[r8+r8*4]
       rol       rdi,7
       lea       rdi,[rdi+rdi*8]
       xor       r8,rax
       xor       r11,r10
       xor       rax,r9
       rol       r10,2D
       mov       [rcx+8],r11
       mov       [rcx+10],r8
       mov       [rcx+18],rax
       mov       [rcx+20],r10
       mov       r11d,ebx
       shr       rdi,20
       mov       eax,edi
       imul      r11,rax
       mov       r8d,r11d
M00_L90:
       cmp       r8d,edx
       jb        short M00_L89
       jmp       near ptr M00_L19
M00_L91:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Data.Models.State>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       mov       rsi,rax
       test      rsi,rsi
       je        near ptr M00_L100
       mov       rcx,rsi
       mov       r11,7FFC89600A80
       call      qword ptr [r11]
       test      eax,eax
       jne       short M00_L92
       xor       ecx,ecx
       mov       [rbp-180],rcx
       jmp       near ptr M00_L98
M00_L92:
       mov       rcx,298B1001DC0
       mov       rcx,[rcx]
       mov       edx,eax
       call      qword ptr [7FFC89CEBDA0]; System.Random+ThreadSafeRandom.Next(Int32)
       mov       ebx,eax
       xor       edi,edi
       mov       rcx,rsi
       mov       r11,7FFC89600A88
       call      qword ptr [r11]
       mov       [rbp-178],rax
M00_L93:
       mov       rcx,[rbp-178]
       mov       r11,7FFC89600A90
       call      qword ptr [r11]
       test      eax,eax
       je        short M00_L96
       mov       rcx,[rbp-178]
       mov       r11,7FFC89600A98
       call      qword ptr [r11]
       cmp       edi,ebx
       je        short M00_L94
       add       edi,1
       jo        short M00_L95
       jmp       short M00_L93
M00_L94:
       mov       [rbp-180],rax
       jmp       short M00_L97
M00_L95:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L96:
       mov       rcx,[rbp-178]
       mov       r11,7FFC89600AA0
       call      qword ptr [r11]
       xor       ebx,ebx
       jmp       short M00_L99
M00_L97:
       call      M00_L117
       nop
M00_L98:
       mov       rbx,[rbp-180]
M00_L99:
       jmp       near ptr M00_L21
M00_L100:
       mov       rdx,rbx
       mov       rcx,7FFC89E94F28
       call      qword ptr [7FFC89A46BC8]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       rsi,rax
       cmp       dword ptr [rsi+8],0
       je        short M00_L101
       mov       rcx,298B1001DC0
       mov       rcx,[rcx]
       mov       edx,[rsi+8]
       call      qword ptr [7FFC89CEBDA0]; System.Random+ThreadSafeRandom.Next(Int32)
       cmp       eax,[rsi+8]
       jae       near ptr M00_L114
       mov       ecx,eax
       mov       rbx,[rsi+rcx*8+10]
       jmp       near ptr M00_L21
M00_L101:
       xor       ebx,ebx
       jmp       near ptr M00_L21
M00_L102:
       mov       rcx,offset MT_System.Collections.ObjectModel.Collection<DotNetTips.Spargine.Tester.Data.Models.City>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       call      qword ptr [7FFC89C8FA68]; System.Collections.ObjectModel.Collection`1[[System.__Canon, System.Private.CoreLib]]..ctor()
       mov       [rbp-170],rbx
       lea       rcx,[rbx+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rbx,[rbp-170]
       jmp       near ptr M00_L22
M00_L103:
       mov       ecx,21AC
       mov       rdx,7FFC895F4000
       call      qword ptr [7FFC898D7798]
       mov       rdx,rax
       mov       ecx,esi
       call      qword ptr [7FFC89DA4D80]
       int       3
M00_L104:
       mov       ecx,8
       call      qword ptr [7FFC89DA50E0]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       near ptr M00_L23
M00_L105:
       mov       eax,esi
       neg       eax
       xor       edx,edx
       div       esi
       jmp       short M00_L107
M00_L106:
       mov       r11,[rcx+8]
       mov       r8,[rcx+10]
       mov       rax,[rcx+18]
       mov       r10,[rcx+20]
       mov       r9,r8
       shl       r9,11
       xor       rax,r11
       xor       r10,r8
       lea       r14,[r8+r8*4]
       rol       r14,7
       lea       r14,[r14+r14*8]
       xor       r8,rax
       xor       r11,r10
       xor       rax,r9
       rol       r10,2D
       mov       [rcx+8],r11
       mov       [rcx+10],r8
       mov       [rcx+18],rax
       mov       [rcx+20],r10
       mov       r11d,esi
       shr       r14,20
       mov       eax,r14d
       imul      r11,rax
       mov       r8d,r11d
M00_L107:
       cmp       r8d,edx
       jb        short M00_L106
       jmp       near ptr M00_L25
M00_L108:
       mov       rdx,rsi
       mov       rcx,offset MT_System.Collections.Generic.ICollection<DotNetTips.Spargine.Tester.Data.Models.City>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       test      rax,rax
       je        short M00_L109
       mov       rdx,rax
       mov       rcx,7FFC89E95280
       call      qword ptr [7FFC89D049D8]
       mov       rsi,rax
       jmp       near ptr M00_L27
M00_L109:
       mov       rdx,rsi
       mov       rcx,7FFC89E95308
       call      qword ptr [7FFC89A46BC8]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       rsi,rax
       cmp       dword ptr [rsi+8],0
       je        short M00_L110
       mov       rcx,298B1001DC0
       mov       rcx,[rcx]
       mov       edx,[rsi+8]
       call      qword ptr [7FFC89CEBDA0]; System.Random+ThreadSafeRandom.Next(Int32)
       cmp       eax,[rsi+8]
       jae       short M00_L114
       mov       edx,eax
       mov       rsi,[rsi+rdx*8+10]
       jmp       near ptr M00_L27
M00_L110:
       xor       esi,esi
       jmp       near ptr M00_L27
M00_L111:
       mov       ecx,eax
       call      qword ptr [7FFC89DA5F80]
       int       3
M00_L112:
       lea       rdx,[rbp-88]
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       jmp       near ptr M00_L32
M00_L113:
       mov       rdx,rax
       mov       rcx,r10
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastClass(Void*, System.Object)
       int       3
M00_L114:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L115:
       sub       rsp,58
       cmp       qword ptr [rbp-160],0
       je        short M00_L116
       mov       rcx,[rbp-160]
       mov       r11,7FFC89600A50
       call      qword ptr [r11]
M00_L116:
       nop
       vzeroupper
       add       rsp,58
       ret
M00_L117:
       sub       rsp,58
       cmp       qword ptr [rbp-178],0
       je        short M00_L118
       mov       rcx,[rbp-178]
       mov       r11,7FFC89600AA0
       call      qword ptr [r11]
M00_L118:
       nop
       vzeroupper
       add       rsp,58
       ret
; Total bytes of code 4377
```
```assembly
; System.Random+ThreadSafeRandom.Create()
       push      rbx
       sub       rsp,20
       call      qword ptr [7FFC82D93778]
       mov       rbx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC82D9D780]
       call      qword ptr [7FFC82D8AEA8]
       lea       rcx,[rax+10]
       mov       rdx,rbx
       call      qword ptr [7FFC82D88FE8]; CORINFO_HELP_ASSIGN_REF
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
; Total bytes of code 51
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfInterface(Void*, System.Object)
       test      rdx,rdx
       je        short M02_L01
       mov       rax,[rdx]
       movzx     r8d,word ptr [rax+0E]
       test      r8,r8
       je        short M02_L04
       mov       r10,[rax+38]
       cmp       r8,4
       jl        short M02_L03
M02_L00:
       cmp       [r10],rcx
       jne       short M02_L02
M02_L01:
       mov       rax,rdx
       ret
M02_L02:
       cmp       [r10+8],rcx
       je        short M02_L01
       cmp       [r10+10],rcx
       je        short M02_L01
       cmp       [r10+18],rcx
       je        short M02_L01
       add       r10,20
       add       r8,0FFFFFFFFFFFFFFFC
       cmp       r8,4
       jge       short M02_L00
       test      r8,r8
       je        short M02_L04
M02_L03:
       cmp       [r10],rcx
       je        short M02_L01
       add       r10,8
       dec       r8
       test      r8,r8
       jg        short M02_L03
M02_L04:
       test      dword ptr [rax],500C0000
       jne       short M02_L05
       xor       edx,edx
       jmp       short M02_L01
M02_L05:
       jmp       qword ptr [7FFC89A4DA28]; System.Runtime.CompilerServices.CastHelpers.IsInstance_Helper(Void*, System.Object)
; Total bytes of code 109
```
```assembly
; System.Guid.ToString(System.String, System.IFormatProvider)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,48
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   xmmword ptr [rsp+28],xmm4
       xor       eax,eax
       mov       [rsp+38],rax
       mov       rsi,rcx
       mov       rbx,rdx
       test      rbx,rbx
       je        near ptr M03_L04
       mov       edi,[rbx+8]
       test      edi,edi
       je        near ptr M03_L04
       cmp       edi,1
       jne       near ptr M03_L17
       movzx     eax,word ptr [rbx+0C]
       or        eax,20
       cmp       eax,64
       jle       near ptr M03_L13
       cmp       eax,6E
       jne       near ptr M03_L15
       mov       ecx,20
M03_L00:
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       rbp,rax
       lea       r14,[rbp+0C]
       mov       r15d,[rbp+8]
       test      rbx,rbx
       jne       near ptr M03_L05
       xor       edx,edx
       xor       r8d,r8d
M03_L01:
       test      r8d,r8d
       je        near ptr M03_L21
       cmp       r8d,1
       jne       near ptr M03_L17
       movzx     eax,word ptr [rdx]
       or        eax,20
       cmp       eax,64
       jle       near ptr M03_L18
       cmp       eax,6E
       jne       near ptr M03_L20
       mov       ebx,20
M03_L02:
       movzx     eax,bl
       cmp       eax,r15d
       jg        near ptr M03_L24
       movzx     eax,bl
       mov       [rsp+40],eax
       sar       ebx,8
       mov       [rsp+38],r14
       mov       rax,r14
       test      bl,bl
       jne       near ptr M03_L25
M03_L03:
       sar       ebx,8
       vmovups   xmm0,[rsi]
       vmovups   xmm1,[7FFC89DF54D0]
       vpsrlq    xmm2,xmm0,4
       vpunpcklbw xmm3,xmm2,xmm0
       vpunpckhbw xmm0,xmm2,xmm0
       vbroadcastss xmm2,dword ptr [7FFC89DF54E0]
       vpand     xmm3,xmm2,xmm3
       vpshufb   xmm3,xmm1,xmm3
       vpand     xmm0,xmm2,xmm0
       vpshufb   xmm0,xmm1,xmm0
       vpshufb   xmm1,xmm3,[7FFC89DF54F0]
       test      ebx,ebx
       jge       short M03_L06
       vpshufb   xmm2,xmm0,[7FFC89DF5500]
       vpshufb   xmm3,xmm1,[7FFC89DF5510]
       vpshufb   xmm1,xmm1,[7FFC89DF5520]
       vpshufb   xmm0,xmm0,[7FFC89DF5530]
       vpor      xmm0,xmm0,xmm1
       vpor      xmm0,xmm0,[7FFC89DF5540]
       vmovaps   xmm1,xmm3
       jmp       short M03_L07
M03_L04:
       mov       ecx,24
       jmp       near ptr M03_L00
M03_L05:
       lea       rdx,[rbx+0C]
       mov       edi,[rbx+8]
       mov       r8d,edi
       jmp       near ptr M03_L01
M03_L06:
       vxorps    xmm2,xmm2,xmm2
       vmovaps   xmm3,xmm0
       vmovaps   xmm0,xmm2
       vmovaps   xmm2,xmm3
M03_L07:
       vpmovzxbw xmm3,xmm1
       vpsrldq   xmm1,xmm1,8
       vpmovzxbw xmm1,xmm1
       vpmovzxbw xmm4,xmm2
       vpsrldq   xmm2,xmm2,8
       vpmovzxbw xmm2,xmm2
       test      ebx,ebx
       jge       short M03_L12
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [rax],xmm3
       vmovups   [rax+28],xmm4
       vmovups   [rax+38],xmm2
       vmovups   [rax+10],xmm1
       vmovups   [rax+20],xmm0
       add       rax,48
M03_L08:
       test      bl,bl
       jne       near ptr M03_L26
M03_L09:
       xor       eax,eax
       mov       [rsp+38],rax
M03_L10:
       xor       eax,eax
       mov       [rsp+38],rax
M03_L11:
       mov       rax,rbp
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M03_L12:
       vmovups   [rax],xmm3
       vmovups   [rax+10],xmm1
       vmovups   [rax+20],xmm4
       vmovups   [rax+30],xmm2
       add       rax,40
       jmp       short M03_L08
M03_L13:
       cmp       eax,62
       je        short M03_L16
       cmp       eax,64
       je        near ptr M03_L04
M03_L14:
       call      qword ptr [7FFC89DA5800]
       int       3
M03_L15:
       cmp       eax,70
       je        short M03_L16
       cmp       eax,78
       jne       short M03_L14
       mov       ecx,44
       jmp       near ptr M03_L00
M03_L16:
       mov       ecx,26
       jmp       near ptr M03_L00
M03_L17:
       call      qword ptr [7FFC89DA5800]
       int       3
M03_L18:
       cmp       eax,62
       je        short M03_L23
       cmp       eax,64
       je        short M03_L21
M03_L19:
       call      qword ptr [7FFC89DA5800]
       int       3
M03_L20:
       cmp       eax,70
       je        short M03_L22
       cmp       eax,78
       jne       short M03_L19
       mov       [rsp+28],r14
       mov       [rsp+30],r15d
       lea       rdx,[rsp+28]
       lea       r8,[rsp+40]
       mov       rcx,rsi
       call      qword ptr [7FFC89DA5848]
       jmp       near ptr M03_L11
M03_L21:
       mov       ebx,80000024
       jmp       near ptr M03_L02
M03_L22:
       mov       ebx,80292826
       jmp       near ptr M03_L02
M03_L23:
       mov       ebx,807D7B26
       jmp       near ptr M03_L02
M03_L24:
       xor       eax,eax
       mov       [rsp+40],eax
       jmp       near ptr M03_L10
M03_L25:
       lea       rax,[r14+2]
       movzx     ecx,bl
       mov       [r14],cx
       jmp       near ptr M03_L03
M03_L26:
       movzx     ecx,bl
       mov       [rax],cx
       jmp       near ptr M03_L09
; Total bytes of code 713
```
```assembly
; DotNetTips.Spargine.Tester.RandomData.GenerateNumber(Int32)
; 		length = length.ArgumentInRange(min: 1, defaultValue: 1);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		return string.Create(length, 0, static (digits, _) =>
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		{
; 		 
; 			const int range = 10;
; 			                     
; 			const int domain = char.MaxValue + 1;
; 			                                     
; 			const int limit = domain - (domain % range);
; 			                                            
; 
; 
; 			RandomNumberGenerator.Fill(MemoryMarshal.AsBytes(digits));
; 			                                                          
; 			foreach (ref var sample in digits)
; 			                                  
; 			{
; 			 
; 				var digit = sample < limit ? sample % range : RandomNumberGenerator.GetInt32(range);
; 				                                                                                    
; 				sample = (char)('0' + digit);
; 				                             
; 			}
; 			 
; 		});
; 		   
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,88
       vzeroupper
       lea       rbp,[rsp+0C0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-90],ymm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       xor       eax,eax
       mov       [rbp-40],rax
       mov       ebx,ecx
       lea       rcx,[rbp-80]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rcx,rsp
       mov       [rbp-68],rcx
       mov       rcx,rbp
       mov       [rbp-58],rcx
       mov       byte ptr [rbp-40],1
       mov       dword ptr [rbp-3C],1
       test      ebx,ebx
       setg      cl
       movzx     ecx,cl
       test      ecx,ecx
       je        near ptr M04_L09
M04_L00:
       mov       rcx,298B1001388
       mov       rdi,[rcx]
       test      rdi,rdi
       je        near ptr M04_L12
M04_L01:
       test      ebx,ebx
       jle       near ptr M04_L13
       movsxd    rdx,ebx
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       r14,rax
       mov       [rbp-98],r14
       cmp       [r14],r14b
       lea       r15,[r14+0C]
       mov       [rbp-0A0],r15
       mov       rdx,offset DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateNumber>b__56_0(System.Span`1<Char>, Int32)
       cmp       [rdi+18],rdx
       jne       near ptr M04_L17
       imul      r8d,ebx,2
       jo        near ptr M04_L18
       test      r8d,r8d
       jle       short M04_L04
       mov       rdx,r15
       mov       [rbp-48],rdx
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89B032E8
       mov       [rbp-70],rax
       lea       rax,[M04_L02]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFD83793670
       call      rax
M04_L02:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M04_L03
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M04_L03:
       mov       rcx,[rbp-78]
       mov       [rsi+8],rcx
       test      eax,eax
       jne       near ptr M04_L15
       xor       eax,eax
       mov       [rbp-48],rax
       mov       r15,[rbp-0A0]
M04_L04:
       xor       ecx,ecx
       mov       [rbp-48],rcx
       xor       edi,edi
M04_L05:
       lea       rsi,[r15+rdi]
       movzx     eax,word ptr [rsi]
       cmp       eax,0FFFA
       jge       near ptr M04_L16
       mov       ecx,0CCCCCCCD
       mov       edx,eax
       imul      rcx,rdx
       shr       rcx,23
       imul      ecx,0A
       sub       eax,ecx
M04_L06:
       add       eax,30
       jo        near ptr M04_L18
       cmp       eax,0FFFF
       ja        near ptr M04_L18
       mov       edx,eax
       mov       [rsi],dx
       add       rdi,2
       dec       ebx
       jne       short M04_L05
M04_L07:
       mov       r14,[rbp-98]
M04_L08:
       mov       rax,r14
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
M04_L09:
       movzx     ecx,byte ptr [rbp-40]
       test      cl,cl
       je        short M04_L10
       lea       rcx,[rbp-40]
       call      qword ptr [7FFC89C8F660]
       mov       ebx,eax
       jmp       near ptr M04_L00
M04_L10:
       call      qword ptr [7FFC89C8F678]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M04_L11
       call      qword ptr [7FFC89DA7060]
       mov       rbx,rax
M04_L11:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2D945F52288
       call      qword ptr [7FFC898DDB60]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M04_L12:
       mov       rcx,offset MT_System.Buffers.SpanAction<System.Char, System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,298B1001378
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateNumber>b__56_0(System.Span`1<Char>, Int32)
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,298B1001388
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M04_L01
M04_L13:
       test      ebx,ebx
       jne       short M04_L14
       mov       r14,2D945F50008
       jmp       near ptr M04_L08
M04_L14:
       mov       ecx,28
       call      qword ptr [7FFC898D78D0]
       int       3
M04_L15:
       mov       ecx,eax
       call      qword ptr [7FFC89DA4FC0]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M04_L16:
       mov       ecx,0A
       call      qword ptr [7FFC89D045A0]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32)
       jmp       near ptr M04_L06
M04_L17:
       mov       [rbp-90],r15
       mov       [rbp-88],ebx
       lea       rdx,[rbp-90]
       xor       r8d,r8d
       mov       rcx,[rdi+8]
       call      qword ptr [rdi+18]
       jmp       near ptr M04_L07
M04_L18:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 716
```
```assembly
; DotNetTips.Spargine.Tester.RandomData.GenerateWord(Int32, Char, Char)
; 		length = length.ArgumentInRange(min: 1, defaultValue: 1);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		ArgumentOutOfRangeException.ThrowIfLessThan(maxCharacter, minCharacter);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		return string.Create(length, (minCharacter, maxCharacter), static (destination, bounds) =>
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			FillWordChars(destination, bounds.minCharacter, bounds.maxCharacter));
; 			                                                                      
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0A8
       vzeroupper
       lea       rbp,[rsp+0E0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-0B0],ymm4
       vmovdqu   ymmword ptr [rbp-90],ymm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       xor       eax,eax
       mov       [rbp-40],rax
       mov       ebx,ecx
       mov       esi,edx
       mov       edi,r8d
       lea       rcx,[rbp-88]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       r14,rax
       mov       rcx,rsp
       mov       [rbp-70],rcx
       mov       rcx,rbp
       mov       [rbp-60],rcx
       mov       byte ptr [rbp-40],1
       mov       dword ptr [rbp-3C],1
       test      ebx,ebx
       setg      cl
       movzx     ecx,cl
       test      ecx,ecx
       je        near ptr M05_L12
M05_L00:
       movzx     edi,di
       mov       r15d,edi
       movzx     esi,si
       mov       ecx,r15d
       sub       ecx,esi
       js        near ptr M05_L15
       mov       rcx,298B1001390
       mov       r15,[rcx]
       test      r15,r15
       je        near ptr M05_L16
M05_L01:
       test      ebx,ebx
       jle       near ptr M05_L17
       movsxd    rdx,ebx
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       r13,rax
       mov       [rbp-0B8],r13
       cmp       [r13],r13b
       lea       r12,[r13+0C]
       mov       [rbp-0C0],r12
       mov       rdx,offset DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateWord>b__83_0(System.Span`1<Char>, System.ValueTuple`2<Char,Char>)
       cmp       [r15+18],rdx
       jne       near ptr M05_L26
       mov       r15,r12
       mov       [rbp-8C],ebx
       cmp       esi,edi
       je        near ptr M05_L19
       cmp       esi,61
       jne       near ptr M05_L21
       cmp       edi,7A
       jne       near ptr M05_L21
       imul      r8d,ebx,2
       jo        near ptr M05_L28
       test      r8d,r8d
       jle       short M05_L04
       mov       rdx,r12
       mov       [rbp-50],rdx
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89B032E8
       mov       [rbp-78],rax
       lea       rax,[M05_L02]
       mov       [rbp-68],rax
       lea       rax,[rbp-88]
       mov       [r14+8],rax
       mov       byte ptr [r14+4],0
       mov       rax,7FFD83793670
       call      rax
M05_L02:
       mov       byte ptr [r14+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M05_L03
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M05_L03:
       mov       rcx,[rbp-80]
       mov       [r14+8],rcx
       test      eax,eax
       jne       near ptr M05_L20
       xor       eax,eax
       mov       [rbp-50],rax
       mov       r12,[rbp-0C0]
M05_L04:
       xor       ecx,ecx
       mov       [rbp-50],rcx
       xor       esi,esi
M05_L05:
       lea       rdi,[r12+rsi]
       movzx     eax,word ptr [rdi]
       cmp       eax,0FFF0
       jge       short M05_L09
       mov       ecx,eax
       imul      rcx,4EC4EC4F
       shr       rcx,23
       imul      ecx,1A
       sub       eax,ecx
M05_L06:
       add       eax,61
       jo        near ptr M05_L28
       cmp       eax,0FFFF
       ja        near ptr M05_L28
       mov       [rdi],ax
       add       rsi,2
       dec       ebx
       jne       short M05_L05
M05_L07:
       mov       r13,[rbp-0B8]
M05_L08:
       mov       rax,r13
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
M05_L09:
       mov       ecx,1A
       call      qword ptr [7FFC89D045A0]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32)
       jmp       short M05_L06
M05_L10:
       add       r9,2
       dec       r11d
       je        near ptr M05_L24
M05_L11:
       movzx     eax,word ptr [r15+r9]
       cmp       eax,ebx
       jge       short M05_L10
       mov       edx,ecx
       add       edx,1
       jo        near ptr M05_L28
       mov       [rbp-44],edx
       cmp       ecx,r10d
       jae       near ptr M05_L27
       mov       ecx,ecx
       cdq
       idiv      edi
       add       edx,esi
       jo        near ptr M05_L28
       cmp       edx,0FFFF
       ja        near ptr M05_L28
       mov       eax,edx
       mov       [r8+rcx*2],ax
       mov       ecx,[rbp-44]
       jmp       short M05_L10
M05_L12:
       movzx     ecx,byte ptr [rbp-40]
       test      cl,cl
       je        short M05_L13
       lea       rcx,[rbp-40]
       call      qword ptr [7FFC89C8F660]
       mov       ebx,eax
       jmp       near ptr M05_L00
M05_L13:
       call      qword ptr [7FFC89C8F678]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M05_L14
       call      qword ptr [7FFC89DA7060]
       mov       rbx,rax
M05_L14:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2D945F52288
       call      qword ptr [7FFC898DDB60]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M05_L15:
       mov       ecx,0F15
       mov       rdx,7FFC89994458
       call      qword ptr [7FFC898D7798]
       mov       r8,rax
       mov       edx,esi
       mov       ecx,r15d
       call      qword ptr [7FFC89D046D8]
       int       3
M05_L16:
       mov       rcx,offset MT_System.Buffers.SpanAction<System.Char, System.ValueTuple<System.Char, System.Char>>
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       rdx,298B1001378
       mov       rdx,[rdx]
       mov       rcx,r15
       mov       r8,offset DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateWord>b__83_0(System.Span`1<Char>, System.ValueTuple`2<Char,Char>)
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,298B1001390
       mov       rdx,r15
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M05_L01
M05_L17:
       test      ebx,ebx
       jne       short M05_L18
       mov       r13,2D945F50008
       jmp       near ptr M05_L08
M05_L18:
       mov       ecx,28
       call      qword ptr [7FFC898D78D0]
       int       3
M05_L19:
       mov       edx,ebx
       mov       rcx,r12
       mov       r8d,edi
       call      qword ptr [7FFC89AFC1B0]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       jmp       near ptr M05_L07
M05_L20:
       mov       ecx,eax
       call      qword ptr [7FFC89DA4FC0]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M05_L21:
       sub       edi,esi
       jo        near ptr M05_L28
       add       edi,1
       jo        near ptr M05_L28
       cmp       edi,10000
       jne       short M05_L22
       imul      ecx,ebx,2
       jo        near ptr M05_L28
       mov       [rbp-0B0],r12
       mov       [rbp-0A8],ecx
       lea       rcx,[rbp-0B0]
       call      qword ptr [7FFC89AF5050]; System.Security.Cryptography.RandomNumberGeneratorImplementation.FillSpan(System.Span`1<Byte>)
       jmp       near ptr M05_L07
M05_L22:
       mov       eax,10000
       xor       edx,edx
       idiv      edi
       mov       ebx,10000
       sub       ebx,edx
       jo        near ptr M05_L28
M05_L23:
       mov       r12d,[rbp-8C]
       imul      ecx,r12d,2
       jo        near ptr M05_L28
       mov       [rbp-0B0],r15
       mov       [rbp-0A8],ecx
       lea       rcx,[rbp-0B0]
       call      qword ptr [7FFC89AF5050]; System.Security.Cryptography.RandomNumberGeneratorImplementation.FillSpan(System.Span`1<Byte>)
       xor       ecx,ecx
       mov       r8,r15
       mov       r10d,r12d
       test      r12d,r12d
       jle       short M05_L24
       xor       r9d,r9d
       mov       r11d,r12d
       jmp       near ptr M05_L11
M05_L24:
       cmp       ecx,r12d
       ja        short M05_L25
       mov       eax,ecx
       lea       r15,[r15+rax*2]
       sub       r12d,ecx
       mov       [rbp-8C],r12d
       jne       short M05_L23
       jmp       near ptr M05_L07
M05_L25:
       call      qword ptr [7FFC89827198]
       int       3
M05_L26:
       mov       [rbp-0A0],r12
       mov       [rbp-98],ebx
       lea       rdx,[rbp-0A0]
       mov       r8d,edi
       shl       r8d,10
       or        r8d,esi
       mov       rcx,[r15+8]
       call      qword ptr [r15+18]
       jmp       near ptr M05_L07
M05_L27:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M05_L28:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1122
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
       mov       rsi,rdx
       mov       rdi,r8
       test      rbx,rbx
       je        near ptr M06_L02
       mov       ebp,[rbx+8]
       test      ebp,ebp
       je        near ptr M06_L02
       test      rsi,rsi
       je        near ptr M06_L01
       mov       r14d,[rsi+8]
       test      r14d,r14d
       je        near ptr M06_L01
       test      rdi,rdi
       je        near ptr M06_L00
       mov       r15d,[rdi+8]
       test      r15d,r15d
       je        near ptr M06_L00
       mov       r13d,ebp
       mov       edx,r14d
       add       rdx,r13
       mov       ecx,r15d
       add       rdx,rcx
       cmp       rdx,7FFFFFFF
       jg        near ptr M06_L03
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       r12,rax
       cmp       [r12],r12b
       lea       rax,[r12+0C]
       mov       [rsp+20],rax
       mov       rcx,rax
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFC896B5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rbx,[rsp+20]
       lea       rcx,[rbx+r13*2]
       mov       r8d,r14d
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFC896B5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       add       ebp,r14d
       movsxd    rcx,ebp
       lea       rcx,[rbx+rcx*2]
       mov       r8d,r15d
       add       r8,r8
       lea       rdx,[rdi+0C]
       call      qword ptr [7FFC896B5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,r12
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
M06_L00:
       mov       rcx,rbx
       mov       rdx,rsi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC896B7840]; System.String.Concat(System.String, System.String)
M06_L01:
       mov       rcx,rbx
       mov       rdx,rdi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC896B7840]; System.String.Concat(System.String, System.String)
M06_L02:
       mov       rcx,rsi
       mov       rdx,rdi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC896B7840]; System.String.Concat(System.String, System.String)
M06_L03:
       call      qword ptr [7FFC89DA54A0]
       int       3
; Total bytes of code 333
```
```assembly
; DotNetTips.Spargine.Tester.RandomData.GenerateAddressLineTwo(Int32)
; 		return $"{GenerateWord(addressLength - AddressNumberCount - 1)} {GenerateNumber(AddressNumberCount)}";
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0B8
       vzeroupper
       lea       rbp,[rsp+0F0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-0A0],ymm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       mov       ebx,ecx
       lea       rcx,[rbp-90]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rcx,rsp
       mov       [rbp-78],rcx
       mov       rcx,rbp
       mov       [rbp-68],rcx
       sub       ebx,5
       jo        near ptr M07_L32
       sub       ebx,1
       jo        near ptr M07_L32
       xor       ecx,ecx
       mov       [rbp-40],rcx
       mov       byte ptr [rbp-40],1
       mov       dword ptr [rbp-3C],1
       test      ebx,ebx
       setg      cl
       movzx     ecx,cl
       test      ecx,ecx
       je        near ptr M07_L17
M07_L00:
       mov       rcx,298B1001390
       mov       rdi,[rcx]
       test      rdi,rdi
       je        near ptr M07_L20
M07_L01:
       test      ebx,ebx
       jle       near ptr M07_L21
       movsxd    rdx,ebx
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       r14,rax
       mov       [rbp-0B0],r14
       cmp       [r14],r14b
       lea       r15,[r14+0C]
       mov       [rbp-0C0],r15
       mov       rdx,offset DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateWord>b__83_0(System.Span`1<Char>, System.ValueTuple`2<Char,Char>)
       cmp       [rdi+18],rdx
       jne       near ptr M07_L23
       imul      r8d,ebx,2
       jo        near ptr M07_L32
       test      r8d,r8d
       jle       short M07_L04
       mov       rdx,r15
       mov       [rbp-48],rdx
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89B032E8
       mov       [rbp-80],rax
       lea       rax,[M07_L02]
       mov       [rbp-70],rax
       lea       rax,[rbp-90]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFD83793670
       call      rax
M07_L02:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M07_L03
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M07_L03:
       mov       rcx,[rbp-88]
       mov       [rsi+8],rcx
       test      eax,eax
       jne       near ptr M07_L22
       xor       eax,eax
       mov       [rbp-48],rax
       mov       r15,[rbp-0C0]
M07_L04:
       xor       ecx,ecx
       mov       [rbp-48],rcx
       xor       edi,edi
M07_L05:
       lea       r13,[r15+rdi]
       movzx     eax,word ptr [r13]
       cmp       eax,0FFF0
       jge       near ptr M07_L16
       mov       ecx,eax
       imul      rcx,4EC4EC4F
       shr       rcx,23
       imul      ecx,1A
       sub       eax,ecx
M07_L06:
       add       eax,61
       jo        near ptr M07_L32
       cmp       eax,0FFFF
       ja        near ptr M07_L32
       mov       edx,eax
       mov       [r13],dx
       add       rdi,2
       dec       ebx
       jne       short M07_L05
M07_L07:
       mov       r14,[rbp-0B0]
M07_L08:
       mov       [rbp-0A8],r14
       xor       ecx,ecx
       mov       [rbp-50],rcx
       mov       byte ptr [rbp-50],1
       mov       dword ptr [rbp-4C],1
       mov       rcx,298B1001388
       mov       rbx,[rcx]
       test      rbx,rbx
       je        near ptr M07_L24
M07_L09:
       mov       edx,5
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       rdi,rax
       mov       [rbp-0B8],rdi
       cmp       [rdi],dil
       lea       r15,[rdi+0C]
       mov       [rbp-0C8],r15
       mov       rdx,offset DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateNumber>b__56_0(System.Span`1<Char>, Int32)
       cmp       [rbx+18],rdx
       jne       near ptr M07_L28
       mov       [rbp-58],r15
       mov       rdx,r15
       mov       r8d,0A
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89B032E8
       mov       [rbp-80],rax
       lea       rax,[M07_L10]
       mov       [rbp-70],rax
       lea       rax,[rbp-90]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFD83793670
       call      rax
M07_L10:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M07_L11
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M07_L11:
       mov       rcx,[rbp-88]
       mov       [rsi+8],rcx
       test      eax,eax
       jne       near ptr M07_L26
       xor       ecx,ecx
       mov       [rbp-58],rcx
       mov       [rbp-58],rcx
       mov       r15,[rbp-0C8]
       xor       ebx,ebx
       mov       esi,5
M07_L12:
       lea       rdi,[r15+rbx]
       movzx     eax,word ptr [rdi]
       cmp       eax,0FFFA
       jge       near ptr M07_L27
       mov       ecx,0CCCCCCCD
       mov       edx,eax
       imul      rcx,rdx
       shr       rcx,23
       imul      ecx,0A
       sub       eax,ecx
M07_L13:
       add       eax,30
       jo        near ptr M07_L32
       cmp       eax,0FFFF
       ja        near ptr M07_L32
       mov       ecx,eax
       mov       [rdi],cx
       add       rbx,2
       dec       esi
       jne       short M07_L12
M07_L14:
       mov       rdi,[rbp-0B8]
       mov       r14,[rbp-0A8]
       mov       ebx,[r14+8]
       test      ebx,ebx
       je        near ptr M07_L29
       cmp       dword ptr [rdi+8],0
       je        near ptr M07_L30
       mov       edx,ebx
       mov       ecx,[rdi+8]
       lea       rdx,[rdx+rcx+1]
       cmp       rdx,7FFFFFFF
       jg        near ptr M07_L31
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       rsi,rax
       cmp       [rsi],sil
       lea       rcx,[rsi+0C]
       mov       r8d,ebx
       add       r8,r8
       lea       rdx,[r14+0C]
       call      qword ptr [7FFC896B5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,ebx
       lea       rcx,[rsi+rcx*2+0C]
       mov       word ptr [rcx],20
       inc       ebx
       movsxd    rcx,ebx
       lea       rcx,[rsi+rcx*2+0C]
       mov       r8d,[rdi+8]
       add       r8,r8
       lea       rdx,[rdi+0C]
       call      qword ptr [7FFC896B5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M07_L15:
       mov       rax,rsi
       add       rsp,0B8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M07_L16:
       mov       ecx,1A
       call      qword ptr [7FFC89D045A0]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32)
       jmp       near ptr M07_L06
M07_L17:
       movzx     ecx,byte ptr [rbp-40]
       test      cl,cl
       je        short M07_L18
       lea       rcx,[rbp-40]
       call      qword ptr [7FFC89C8F660]
       mov       ebx,eax
       jmp       near ptr M07_L00
M07_L18:
       call      qword ptr [7FFC89C8F678]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M07_L19
       call      qword ptr [7FFC89DA7060]
       mov       rbx,rax
M07_L19:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2D945F52288
       call      qword ptr [7FFC898DDB60]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M07_L20:
       mov       rcx,offset MT_System.Buffers.SpanAction<System.Char, System.ValueTuple<System.Char, System.Char>>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,298B1001378
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateWord>b__83_0(System.Span`1<Char>, System.ValueTuple`2<Char,Char>)
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,298B1001390
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M07_L01
M07_L21:
       test      ebx,ebx
       jne       near ptr M07_L25
       mov       r14,2D945F50008
       jmp       near ptr M07_L08
M07_L22:
       mov       ecx,eax
       call      qword ptr [7FFC89DA4FC0]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M07_L23:
       mov       [rbp-0A0],r15
       mov       [rbp-98],ebx
       lea       rdx,[rbp-0A0]
       mov       r8d,7A0061
       mov       rcx,[rdi+8]
       call      qword ptr [rdi+18]
       jmp       near ptr M07_L07
M07_L24:
       mov       rcx,offset MT_System.Buffers.SpanAction<System.Char, System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rdx,298B1001378
       mov       rdx,[rdx]
       mov       rcx,rbx
       mov       r8,offset DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateNumber>b__56_0(System.Span`1<Char>, Int32)
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,298B1001388
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M07_L09
M07_L25:
       mov       ecx,28
       call      qword ptr [7FFC898D78D0]
       int       3
M07_L26:
       mov       ecx,eax
       call      qword ptr [7FFC89DA4FC0]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M07_L27:
       mov       ecx,0A
       call      qword ptr [7FFC89D045A0]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32)
       jmp       near ptr M07_L13
M07_L28:
       mov       [rbp-0A0],r15
       mov       dword ptr [rbp-98],5
       lea       rdx,[rbp-0A0]
       xor       r8d,r8d
       mov       rcx,[rbx+8]
       call      qword ptr [rbx+18]
       jmp       near ptr M07_L14
M07_L29:
       mov       rdx,rdi
       mov       rcx,2D945F57C88
       call      qword ptr [7FFC896B7840]; System.String.Concat(System.String, System.String)
       mov       rsi,rax
       jmp       near ptr M07_L15
M07_L30:
       mov       rcx,r14
       mov       rdx,2D945F57C88
       call      qword ptr [7FFC896B7840]; System.String.Concat(System.String, System.String)
       mov       rsi,rax
       jmp       near ptr M07_L15
M07_L31:
       call      qword ptr [7FFC89DA54A0]
       int       3
M07_L32:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1416
```
```assembly
; DotNetTips.Spargine.Tester.RandomData.GetCityName(DotNetTips.Spargine.Tester.Data.Models.City)
; 		city?.Name ?? ControlChars.EmptyString;
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       test      rcx,rcx
       je        short M08_L01
       mov       rax,[rcx+18]
M08_L00:
       mov       rcx,2D945F50008
       test      rax,rax
       cmove     rax,rcx
       ret
M08_L01:
       xor       eax,eax
       jmp       short M08_L00
; Total bytes of code 31
```
```assembly
; DotNetTips.Spargine.Tester.RandomData.GeneratePostalCode(DotNetTips.Spargine.Tester.Data.Models.Country, DotNetTips.Spargine.Tester.Data.Models.City)
; 		country = country.ArgumentNotNull();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		if (string.IsNullOrEmpty(country.PostalFormat))
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			return string.Empty;
; 			^^^^^^^^^^^^^^^^^^^^
; 		var postalFormats = _postalFormatsCache.GetOrAdd(country, static c => c.PostalFormat!.Split(ControlChars.Comma));
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		var sb = _stringBuilderPool.Get().SetCapacity(format.Length);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			FillPostalCodeFromFormat(sb, format);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			_ = sb.Replace("CC", country.Iso2);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			ApplyCityReplacement(sb, format, city);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			return sb.ToString();
; 			^^^^^^^^^^^^^^^^^^^^^
; 	}
; 	^
; 			_stringBuilderPool.Return(sb.Clear());
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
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
       sub       rsp,128
       vzeroupper
       lea       rbp,[rsp+160]
       xor       eax,eax
       mov       [rbp-0E8],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-0E0],ymm4
       vmovdqu   ymmword ptr [rbp-0C0],ymm4
       vmovdqu   ymmword ptr [rbp-0A0],ymm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       mov       [rbp-40],rax
       mov       [rbp+18],rdx
       mov       rbx,rcx
       lea       rcx,[rbp-0A0]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rcx,rsp
       mov       [rbp-88],rcx
       mov       rcx,rbp
       mov       [rbp-78],rcx
       test      rbx,rbx
       je        near ptr M09_L47
       mov       rcx,[rbx+88]
       test      rcx,rcx
       je        near ptr M09_L40
       cmp       dword ptr [rcx+8],0
       je        near ptr M09_L40
       mov       rcx,298B1001398
       mov       r14,[rcx]
       mov       rcx,298B1001338
       mov       r15,[rcx]
       test      r14,r14
       je        near ptr M09_L48
M09_L00:
       mov       r13,rbx
       mov       r12,[r15+8]
       mov       rcx,[r12+8]
       cmp       byte ptr [r15+19],0
       je        near ptr M09_L49
       mov       rcx,r13
       call      00007FFCE92B0F30
       test      eax,eax
       je        near ptr M09_L41
M09_L01:
       mov       r13d,eax
M09_L02:
       mov       rax,[r12+8]
       mov       [rbp-0F0],rax
       mov       rcx,[r12+10]
       mov       r8d,r13d
       imul      r8,[r12+28]
       shr       r8,20
       inc       r8
       mov       edx,[rcx+8]
       mov       r11d,edx
       imul      r8,r11
       shr       r8,20
       cmp       r8d,edx
       jae       near ptr M09_L61
       mov       r8d,r8d
       mov       r10,[rcx+r8*8+10]
       test      r10,r10
       je        near ptr M09_L53
       test      rax,rax
       je        near ptr M09_L43
       mov       rcx,offset MT_System.Collections.Generic.ObjectEqualityComparer<DotNetTips.Spargine.Tester.Data.Models.Country>
       cmp       [rax],rcx
       jne       near ptr M09_L43
M09_L03:
       cmp       r13d,[r10+20]
       jne       near ptr M09_L42
       mov       rdx,[r10+8]
       test      rdx,rdx
       je        near ptr M09_L42
       cmp       rdx,rbx
       jne       near ptr M09_L42
M09_L04:
       mov       rdx,[r10+10]
       mov       [rbp-40],rdx
M09_L05:
       mov       rcx,[rbp-40]
       xor       edx,edx
       mov       [rbp-40],rdx
       test      rcx,rcx
       je        near ptr M09_L44
       lea       r14,[rcx+10]
       mov       r15d,[rcx+8]
M09_L06:
       test      r15d,r15d
       je        near ptr M09_L54
       lea       r13d,[r15-1]
       test      r13d,r13d
       jne       near ptr M09_L45
       xor       r12d,r12d
M09_L07:
       cmp       r12d,r15d
       jae       near ptr M09_L61
       mov       ecx,r12d
       mov       r14,[r14+rcx*8]
       mov       [rbp-0D8],r14
       mov       rcx,298B1001340
       mov       r15,[rcx]
       mov       rcx,[r15+20]
       mov       [rbp-58],rcx
       cmp       qword ptr [rbp-58],0
       je        near ptr M09_L57
       lea       rcx,[r15+20]
       mov       r8,[rbp-58]
       test      rcx,rcx
       je        near ptr M09_L56
       xor       edx,edx
       call      00007FFCE92D57D0
       cmp       rax,[rbp-58]
       jne       near ptr M09_L57
M09_L08:
       mov       r15,[rbp-58]
M09_L09:
       xor       ecx,ecx
       mov       [rbp-58],rcx
       mov       edx,[r14+8]
       test      r15,r15
       je        near ptr M09_L59
       mov       rcx,[r15+8]
       mov       ecx,[rcx+8]
       add       ecx,[r15+1C]
       cmp       ecx,edx
       jl        near ptr M09_L60
M09_L10:
       mov       rcx,[r15+8]
       mov       ecx,[rcx+8]
       mov       [rbp-0E0],r15
       lea       r15,[r14+0C]
       mov       r13d,[r14+8]
       mov       [rbp-118],r15
       xor       r12d,r12d
       cmp       r12d,r13d
       jge       near ptr M09_L23
M09_L11:
       cmp       r12d,r13d
       jae       near ptr M09_L35
       movzx     edx,word ptr [r15+r12*2]
       cmp       edx,41
       je        near ptr M09_L22
       cmp       edx,4E
       jne       near ptr M09_L21
       mov       rcx,298B1001388
       mov       rax,[rcx]
       test      rax,rax
       mov       [rbp-100],rax
       je        near ptr M09_L28
M09_L12:
       mov       rcx,offset MT_System.String
       mov       edx,1
       call      00007FFCE9334D30
       mov       [rbp-110],rax
       cmp       [rax],al
       lea       r10,[rax+0C]
       mov       [rbp-120],r10
       mov       rdx,offset DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateNumber>b__56_0(System.Span`1<Char>, Int32)
       mov       r11,[rbp-100]
       cmp       [r11+18],rdx
       jne       near ptr M09_L29
       mov       [rbp+10],rbx
       mov       [rbp-60],r10
       mov       rdx,r10
       xor       ecx,ecx
       mov       r8d,2
       mov       r9d,2
       mov       r11,7FFC89B032E8
       mov       [rbp-90],r11
       lea       r11,[M09_L13]
       mov       [rbp-80],r11
       lea       r11,[rbp-0A0]
       mov       [rdi+8],r11
       mov       byte ptr [rdi+4],0
       mov       rax,7FFD83793670
       call      rax
M09_L13:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M09_L14
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M09_L14:
       mov       rcx,[rbp-98]
       mov       [rdi+8],rcx
       test      eax,eax
       jne       near ptr M09_L34
       xor       ecx,ecx
       mov       [rbp-60],rcx
       mov       rbx,[rbp-120]
       xor       esi,esi
M09_L15:
       lea       r14,[rbx+rsi*2]
       movzx     eax,word ptr [r14]
       cmp       eax,0FFFA
       jge       near ptr M09_L20
       mov       ecx,0CCCCCCCD
       mov       edx,eax
       imul      rcx,rdx
       shr       rcx,23
       imul      ecx,0A
       sub       eax,ecx
M09_L16:
       add       eax,30
       jo        near ptr M09_L36
       cmp       eax,0FFFF
       ja        near ptr M09_L36
       mov       edx,eax
       mov       [r14],dx
       inc       esi
       test      esi,esi
       jle       short M09_L15
M09_L17:
       mov       r8,[rbp-110]
       lea       rdx,[r8+0C]
       mov       eax,[r8+8]
       mov       [rbp-64],eax
       test      eax,eax
       je        short M09_L19
       mov       r10,[rbp-0E0]
       mov       r8,[r10+8]
       mov       r9d,[r10+18]
       mov       [rbp-68],r9d
       lea       ecx,[r9+rax]
       cmp       ecx,[r8+8]
       ja        near ptr M09_L32
       movsxd    rcx,r9d
       lea       rcx,[r8+rcx*2+10]
       cmp       eax,2
       jg        near ptr M09_L31
       movzx     r8d,word ptr [rdx]
       mov       [rcx],r8w
       cmp       eax,2
       je        near ptr M09_L30
M09_L18:
       add       eax,[rbp-68]
       mov       r10,[rbp-0E0]
       mov       [r10+18],eax
M09_L19:
       inc       r12d
       cmp       r12d,r13d
       mov       r15,[rbp-118]
       jge       near ptr M09_L24
       mov       rbx,[rbp+10]
       jmp       near ptr M09_L11
M09_L20:
       mov       ecx,0A
       call      qword ptr [7FFC89D045A0]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32)
       jmp       near ptr M09_L16
M09_L21:
       mov       rax,[rbp-0E0]
       mov       ecx,[rax+18]
       mov       r8,[rax+8]
       mov       r10d,[r8+8]
       cmp       r10d,ecx
       jbe       near ptr M09_L33
       cmp       ecx,r10d
       jae       near ptr M09_L35
       mov       [r8+rcx*2+10],dx
       inc       dword ptr [rax+18]
       mov       [rbp+10],rbx
       jmp       short M09_L19
M09_L22:
       mov       ecx,41
       mov       edx,5B
       call      qword ptr [7FFC89C8FD38]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       cmp       eax,0FFFF
       ja        near ptr M09_L36
       mov       edx,eax
       mov       rcx,[rbp-0E0]
       call      qword ptr [7FFC8982F180]; System.Text.StringBuilder.Append(Char)
       mov       [rbp+10],rbx
       jmp       near ptr M09_L19
M09_L23:
       mov       [rbp+10],rbx
M09_L24:
       mov       rbx,[rbp+10]
       mov       rdx,[rbx+48]
       mov       r15,[rbp-0E0]
       mov       r8d,[r15+1C]
       add       r8d,[r15+18]
       mov       rcx,2D945F60074
       test      rdx,rdx
       jne       near ptr M09_L27
       xor       r9d,r9d
       xor       eax,eax
M09_L25:
       mov       [rbp-0C0],rcx
       mov       dword ptr [rbp-0B8],2
       mov       [rbp-0D0],r9
       mov       [rbp-0C8],eax
       mov       [rsp+20],r8d
       lea       rdx,[rbp-0C0]
       lea       r8,[rbp-0D0]
       mov       rcx,r15
       xor       r9d,r9d
       call      qword ptr [7FFC89D04F48]; System.Text.StringBuilder.Replace(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, Int32, Int32)
       mov       rsi,[rbp+18]
       test      rsi,rsi
       je        short M09_L26
       mov       r14,[rbp-0D8]
       mov       edx,[r14+8]
       mov       ecx,[r14+8]
       add       r14,0C
       mov       rcx,r14
       mov       r8,2D945F600D4
       mov       r9d,4
       call      qword ptr [7FFC89D04F60]; System.SpanHelpers.IndexOf(Char ByRef, Int32, Char ByRef, Int32)
       test      eax,eax
       jge       near ptr M09_L37
M09_L26:
       mov       rcx,r15
       call      qword ptr [7FFC898A2200]; System.Text.StringBuilder.ToString()
       mov       [rbp-0E8],rax
       jmp       near ptr M09_L38
M09_L27:
       lea       r9,[rdx+0C]
       mov       eax,[rdx+8]
       jmp       near ptr M09_L25
M09_L28:
       mov       rcx,offset MT_System.Buffers.SpanAction<System.Char, System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-108],rax
       mov       rcx,298B1001378
       mov       rdx,[rcx]
       lea       rcx,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,offset DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateNumber>b__56_0(System.Span`1<Char>, Int32)
       mov       rax,[rbp-108]
       mov       [rax+18],rcx
       mov       rcx,298B1001388
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-108]
       mov       [rbp-100],rax
       jmp       near ptr M09_L12
M09_L29:
       mov       [rbp-0B0],r10
       mov       dword ptr [rbp-0A8],1
       lea       rdx,[rbp-0B0]
       xor       r8d,r8d
       mov       rcx,[r11+8]
       call      qword ptr [r11+18]
       mov       [rbp+10],rbx
       jmp       near ptr M09_L17
M09_L30:
       movzx     r8d,word ptr [rdx+2]
       mov       [rcx+2],r8w
       jmp       near ptr M09_L18
M09_L31:
       mov       r8d,eax
       add       r8,r8
       call      qword ptr [7FFC896B5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       eax,[rbp-64]
       jmp       near ptr M09_L18
M09_L32:
       mov       r10,[rbp-0E0]
       mov       rcx,r10
       mov       r8d,eax
       call      qword ptr [7FFC8982F1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       jmp       near ptr M09_L19
M09_L33:
       mov       rcx,rax
       call      qword ptr [7FFC8982F3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       mov       [rbp+10],rbx
       jmp       near ptr M09_L19
M09_L34:
       mov       ecx,eax
       call      qword ptr [7FFC89DA4FC0]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M09_L35:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M09_L36:
       call      CORINFO_HELP_OVERFLOW
       int       3
M09_L37:
       mov       r8,[rsi+18]
       mov       ecx,[r15+1C]
       add       ecx,[r15+18]
       mov       [rsp+20],ecx
       mov       rcx,r15
       mov       rdx,2D945F600C8
       xor       r9d,r9d
       call      qword ptr [7FFC89D04F30]; System.Text.StringBuilder.Replace(System.String, System.String, Int32, Int32)
       jmp       near ptr M09_L26
M09_L38:
       call      M09_L62
       nop
       mov       r15,[rbp-0E8]
M09_L39:
       mov       rax,r15
       add       rsp,128
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M09_L40:
       mov       r15,2D945F50008
       jmp       short M09_L39
M09_L41:
       mov       rcx,r13
       call      qword ptr [7FFC896BE970]; System.Runtime.CompilerServices.RuntimeHelpers.<GetHashCode>g__GetHashCodeWorker|15_0(System.Object)
       jmp       near ptr M09_L01
M09_L42:
       mov       r10,[r10+18]
       test      r10,r10
       jne       near ptr M09_L03
       jmp       near ptr M09_L53
M09_L43:
       cmp       r13d,[r10+20]
       jne       near ptr M09_L52
       mov       [rbp-0F8],r10
       mov       rdx,[r10+8]
       mov       rcx,offset MT_System.Collections.Generic.ObjectEqualityComparer<DotNetTips.Spargine.Tester.Data.Models.Country>
       cmp       [rax],rcx
       jne       near ptr M09_L50
       test      rdx,rdx
       je        near ptr M09_L51
       cmp       rdx,rbx
       mov       r10,[rbp-0F8]
       jne       near ptr M09_L52
       jmp       near ptr M09_L04
M09_L44:
       xor       r14d,r14d
       xor       r15d,r15d
       jmp       near ptr M09_L06
M09_L45:
       mov       r12d,r13d
       shr       r12d,1
       or        r12d,r13d
       mov       ecx,r12d
       shr       ecx,2
       or        r12d,ecx
       mov       ecx,r12d
       shr       ecx,4
       or        r12d,ecx
       mov       ecx,r12d
       shr       ecx,8
       or        r12d,ecx
       mov       ecx,r12d
       shr       ecx,10
       or        r12d,ecx
       xor       ecx,ecx
       mov       [rbp-44],ecx
M09_L46:
       lea       rcx,[rbp-44]
       mov       [rbp-50],rcx
       lea       rcx,[rbp-44]
       mov       edx,4
       call      qword ptr [7FFC89AF5080]; System.Security.Cryptography.RandomNumberGeneratorImplementation.GetBytes(Byte*, Int32)
       xor       ecx,ecx
       mov       [rbp-50],rcx
       mov       [rbp-50],rcx
       mov       ecx,r12d
       and       ecx,[rbp-44]
       cmp       ecx,r13d
       ja        short M09_L46
       mov       r12d,ecx
       jmp       near ptr M09_L07
M09_L47:
       call      qword ptr [7FFC89C8E820]
       mov       ecx,921
       mov       rdx,7FFC89994458
       call      qword ptr [7FFC898D7798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFC89994F28
       call      qword ptr [7FFC898D7798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC896B7840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,0A75
       mov       rdx,7FFC89994458
       call      qword ptr [7FFC898D7798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC896B7840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFC89DA7078]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFC89DA6370]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M09_L48:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Tester.Data.Models.Country, System.String[]>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rdx,298B1001378
       mov       rdx,[rdx]
       mov       rcx,r14
       mov       r8,offset DotNetTips.Spargine.Tester.RandomData+<>c.<GeneratePostalCode>b__100_0(DotNetTips.Spargine.Tester.Data.Models.Country)
       call      qword ptr [7FFC896B6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,298B1001398
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M09_L00
M09_L49:
       mov       rdx,r13
       mov       r11,7FFC89600CE8
       call      qword ptr [r11]
       mov       r13d,eax
       jmp       near ptr M09_L02
M09_L50:
       mov       rcx,rax
       mov       r8,rbx
       mov       r11,7FFC89600CF0
       call      qword ptr [r11]
       test      eax,eax
       mov       rax,[rbp-0F0]
       mov       r10,[rbp-0F8]
       je        short M09_L52
       jmp       near ptr M09_L04
M09_L51:
       mov       r10,[rbp-0F8]
M09_L52:
       mov       r10,[r10+18]
       test      r10,r10
       jne       near ptr M09_L43
M09_L53:
       xor       edx,edx
       mov       [rbp-40],rdx
       mov       rdx,rbx
       mov       rcx,[r14+8]
       call      qword ptr [r14+18]
       xor       r9d,r9d
       mov       [rsp+28],r9d
       mov       dword ptr [rsp+30],1
       lea       r9,[rbp-40]
       mov       [rsp+38],r9
       mov       [rsp+20],rax
       mov       r9d,r13d
       shl       r9,20
       or        r9,1
       mov       rdx,r12
       mov       [rbp+10],rbx
       mov       r8,rbx
       mov       rcx,r15
       call      qword ptr [7FFC89A4C840]; System.Collections.Concurrent.ConcurrentDictionary`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].TryAddInternal(Tables<System.__Canon,System.__Canon>, System.__Canon, System.Nullable`1<Int32>, System.__Canon, Boolean, Boolean, System.__Canon ByRef)
       mov       rbx,[rbp+10]
       jmp       near ptr M09_L05
M09_L54:
       call      qword ptr [7FFC89D04D80]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M09_L55
       call      qword ptr [7FFC89DA7078]
       mov       rbx,rax
M09_L55:
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2D945F60088
       call      qword ptr [7FFC89DA6370]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M09_L56:
       call      qword ptr [7FFC89DA54D0]
       int       3
M09_L57:
       mov       rcx,[r15+18]
       lea       rdx,[rbp-58]
       cmp       [rcx],ecx
       call      qword ptr [7FFC89D04E58]; System.Collections.Concurrent.ConcurrentQueue`1[[System.__Canon, System.Private.CoreLib]].TryDequeue(System.__Canon ByRef)
       test      eax,eax
       je        short M09_L58
       add       r15,2C
       lock dec  dword ptr [r15]
       jmp       near ptr M09_L08
M09_L58:
       mov       rax,[r15+8]
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       r15,rax
       jmp       near ptr M09_L09
M09_L59:
       call      qword ptr [7FFC89C8E820]
       mov       ecx,0CBE
       mov       rdx,7FFC89AB2030
       call      qword ptr [7FFC898D7798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFC89994F28
       call      qword ptr [7FFC898D7798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC896B7840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,1
       mov       rdx,7FFC89AB2030
       call      qword ptr [7FFC898D7798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC896B7840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFC89DA7078]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFC89DA6370]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M09_L60:
       mov       rcx,r15
       call      qword ptr [7FFC89DA6088]
       jmp       near ptr M09_L10
M09_L61:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M09_L62:
       sub       rsp,48
       vzeroupper
       mov       r15,[rbp-0E0]
       cmp       dword ptr [r15+20],0
       jge       short M09_L63
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       ecx,3AD
       mov       rdx,7FFC895F4000
       call      qword ptr [7FFC898D7798]
       mov       rbx,rax
       call      qword ptr [7FFC89DA5B30]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,r15
       call      qword ptr [7FFC898DDB60]
       mov       rcx,r15
       call      CORINFO_HELP_THROW
       int       3
M09_L63:
       cmp       qword ptr [r15+10],0
       jne       short M09_L64
       xor       eax,eax
       mov       [r15+18],rax
       jmp       near ptr M09_L74
M09_L64:
       mov       eax,[r15+1C]
       add       eax,[r15+18]
       mov       ebx,eax
       neg       ebx
       test      ebx,ebx
       jle       short M09_L66
       mov       rdx,[r15+8]
       mov       ecx,[r15+18]
       mov       r8d,ecx
       mov       eax,ebx
       add       r8,rax
       mov       eax,[rdx+8]
       cmp       r8,rax
       ja        short M09_L65
       mov       ecx,ecx
       lea       rcx,[rdx+rcx*2+10]
       mov       edx,ebx
       xor       r8d,r8d
       call      qword ptr [7FFC89AFC1B0]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       add       [r15+18],ebx
       jmp       near ptr M09_L74
M09_L65:
       mov       rcx,r15
       mov       r8d,ebx
       xor       edx,edx
       call      qword ptr [7FFC89DA7318]
       jmp       near ptr M09_L74
M09_L66:
       mov       rbx,r15
       cmp       dword ptr [r15+1C],0
       jle       short M09_L68
M09_L67:
       mov       rbx,[rbx+10]
       cmp       dword ptr [rbx+1C],0
       jg        short M09_L67
M09_L68:
       cmp       rbx,r15
       je        near ptr M09_L73
       mov       rdx,[r15+8]
       mov       ecx,[rdx+8]
       add       ecx,[r15+1C]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       r8d,66666667
       mov       eax,r8d
       imul      edx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       edx,eax
       mov       rax,[r15+8]
       mov       eax,[rax+8]
       cmp       edx,eax
       cmovl     edx,eax
       cmp       ecx,edx
       cmovg     ecx,edx
       sub       ecx,[rbx+1C]
       mov       rdx,[rbx+8]
       cmp       [rdx+8],ecx
       jge       short M09_L71
       cmp       ecx,400
       jge       short M09_L69
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rsi,rax
       jmp       short M09_L70
M09_L69:
       xor       edx,edx
       call      qword ptr [7FFC89C8E928]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rsi,rax
M09_L70:
       mov       rcx,[rbx+8]
       mov       r8d,[rbx+18]
       mov       rdx,rsi
       call      qword ptr [7FFC89825050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[r15+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M09_L72
M09_L71:
       lea       rcx,[r15+8]
       call      CORINFO_HELP_ASSIGN_REF
M09_L72:
       mov       rdx,[rbx+10]
       lea       rcx,[r15+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       edx,[rbx+1C]
       mov       [r15+1C],edx
M09_L73:
       mov       edx,[rbx+1C]
       neg       edx
       mov       [r15+18],edx
M09_L74:
       mov       rax,298B1001340
       mov       rbx,[rax]
       mov       rsi,[rbx+10]
       mov       rax,offset Microsoft.Extensions.ObjectPool.StringBuilderPooledObjectPolicy.Return(System.Text.StringBuilder)
       cmp       [rsi+18],rax
       jne       near ptr M09_L86
       mov       rax,[r15+8]
       mov       eax,[rax+8]
       add       eax,[r15+1C]
       mov       rdx,[rsi+8]
       cmp       eax,[rdx+0C]
       jg        near ptr M09_L91
       cmp       dword ptr [r15+20],0
       jge       short M09_L75
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       ecx,3AD
       mov       rdx,7FFC895F4000
       call      qword ptr [7FFC898D7798]
       mov       rbx,rax
       call      qword ptr [7FFC89DA5B30]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,r15
       call      qword ptr [7FFC898DDB60]
       mov       rcx,r15
       call      CORINFO_HELP_THROW
       int       3
M09_L75:
       cmp       qword ptr [r15+10],0
       jne       short M09_L76
       xor       ecx,ecx
       mov       [r15+18],rcx
       jmp       near ptr M09_L87
M09_L76:
       mov       eax,[r15+1C]
       add       eax,[r15+18]
       mov       esi,eax
       neg       esi
       test      esi,esi
       jle       short M09_L78
       mov       rdx,[r15+8]
       mov       ecx,[r15+18]
       mov       r8d,ecx
       mov       eax,esi
       add       r8,rax
       mov       eax,[rdx+8]
       cmp       r8,rax
       ja        short M09_L77
       mov       ecx,ecx
       lea       rcx,[rdx+rcx*2+10]
       mov       edx,esi
       xor       r8d,r8d
       call      qword ptr [7FFC89AFC1B0]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       add       [r15+18],esi
       jmp       near ptr M09_L87
M09_L77:
       mov       rcx,r15
       mov       r8d,esi
       xor       edx,edx
       call      qword ptr [7FFC89DA7318]
       jmp       near ptr M09_L87
M09_L78:
       mov       rsi,r15
       cmp       dword ptr [r15+1C],0
       jle       short M09_L80
M09_L79:
       mov       rsi,[rsi+10]
       cmp       dword ptr [rsi+1C],0
       jg        short M09_L79
M09_L80:
       cmp       rsi,r15
       je        near ptr M09_L85
       mov       rdx,[r15+8]
       mov       ecx,[rdx+8]
       add       ecx,[r15+1C]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       r8d,66666667
       mov       eax,r8d
       imul      edx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       edx,eax
       mov       rax,[r15+8]
       mov       eax,[rax+8]
       cmp       edx,eax
       cmovl     edx,eax
       cmp       ecx,edx
       cmovg     ecx,edx
       sub       ecx,[rsi+1C]
       mov       rdx,[rsi+8]
       cmp       [rdx+8],ecx
       jge       short M09_L83
       cmp       ecx,400
       jge       short M09_L81
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rdi,rax
       jmp       short M09_L82
M09_L81:
       xor       edx,edx
       call      qword ptr [7FFC89C8E928]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rdi,rax
M09_L82:
       mov       rcx,[rsi+8]
       mov       r8d,[rsi+18]
       mov       rdx,rdi
       call      qword ptr [7FFC89825050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[r15+8]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M09_L84
M09_L83:
       lea       rcx,[r15+8]
       call      CORINFO_HELP_ASSIGN_REF
M09_L84:
       mov       rdx,[rsi+10]
       lea       rcx,[r15+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       edx,[rsi+1C]
       mov       [r15+1C],edx
M09_L85:
       mov       edx,[rsi+1C]
       neg       edx
       mov       [r15+18],edx
       jmp       short M09_L87
M09_L86:
       mov       rdx,r15
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       test      eax,eax
       je        short M09_L91
M09_L87:
       cmp       qword ptr [rbx+20],0
       jne       short M09_L89
       lea       rcx,[rbx+20]
       test      rcx,rcx
       jne       short M09_L88
       call      qword ptr [7FFC89DA54D0]
       int       3
M09_L88:
       mov       rdx,r15
       xor       r8d,r8d
       call      00007FFCE92D57D0
       test      rax,rax
       je        short M09_L91
M09_L89:
       lea       rcx,[rbx+2C]
       mov       edx,1
       lock xadd [rcx],edx
       inc       edx
       cmp       edx,[rbx+28]
       jg        short M09_L90
       mov       rcx,[rbx+18]
       mov       rdx,r15
       cmp       [rcx],ecx
       call      qword ptr [7FFC89D04FF0]
       jmp       short M09_L91
M09_L90:
       add       rbx,2C
       lock dec  dword ptr [rbx]
M09_L91:
       add       rsp,48
       ret
; Total bytes of code 3593
```
```assembly
; DotNetTips.Spargine.Tester.RandomData+AddressComponents..ctor(System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String, System.String)
       push      rdi
       push      rsi
       push      rbx
       mov       rbx,rcx
       mov       rsi,r8
       mov       rdi,r9
       mov       rcx,rbx
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       lea       rcx,[rbx+8]
       mov       rdx,rsi
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       lea       rcx,[rbx+10]
       mov       rdx,rdi
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       lea       rcx,[rbx+18]
       mov       rdx,[rsp+40]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       lea       rcx,[rbx+20]
       mov       rdx,[rsp+48]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       lea       rcx,[rbx+28]
       mov       rdx,[rsp+50]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       lea       rcx,[rbx+30]
       mov       rdx,[rsp+58]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       lea       rcx,[rbx+38]
       mov       rdx,[rsp+60]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       lea       rcx,[rbx+40]
       mov       rdx,[rsp+68]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       nop
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 133
```
```assembly
; DotNetTips.Spargine.Tester.RandomData+<>c.<.cctor>b__110_2(AddressComponents)
; 		[typeof(Address)] = c => new Address
; 		                         ^^^^^^^^^^^
; 		{
; 		 
; 			Id = c.Id,
; 			          
; 			Address1 = c.Address1,
; 			                      
; 			Address2 = c.Address2,
; 			                      
; 			City = c.CityName,
; 			                  
; 			Country = c.CountryName,
; 			                        
; 			CountyProvince = c.CountyProvince,
; 			                                  
; 			Phone = c.Phone,
; 			                
; 			PostalCode = c.PostalCode,
; 			                          
; 			State = c.StateName
; 			                   
; 		},
; 		 
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rdx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Address
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       call      qword ptr [7FFC89D05AA0]; DotNetTips.Spargine.Tester.Models.RefTypes.Address..ctor()
       mov       rdx,[rbx]
       mov       rcx,rsi
       call      qword ptr [7FFC89AB6728]; DotNetTips.Spargine.Tester.Models.RefTypes.Address.set_Id(System.String)
       mov       rdx,[rbx+8]
       mov       rcx,rsi
       call      qword ptr [7FFC89D05AD0]; DotNetTips.Spargine.Tester.Models.RefTypes.Address.set_Address1(System.String)
       mov       rdx,[rbx+10]
       mov       rcx,rsi
       call      qword ptr [7FFC89D05AE8]; DotNetTips.Spargine.Tester.Models.RefTypes.Address.set_Address2(System.String)
       mov       rdx,[rbx+18]
       mov       rcx,rsi
       call      qword ptr [7FFC89D05B00]; DotNetTips.Spargine.Tester.Models.RefTypes.Address.set_City(System.String)
       mov       rdx,[rbx+20]
       mov       rcx,rsi
       call      qword ptr [7FFC89D05B18]; DotNetTips.Spargine.Tester.Models.RefTypes.Address.set_Country(System.String)
       mov       rdx,[rbx+28]
       mov       rcx,rsi
       call      qword ptr [7FFC89D05B30]; DotNetTips.Spargine.Tester.Models.RefTypes.Address.set_CountyProvince(System.String)
       mov       rdx,[rbx+30]
       mov       rcx,rsi
       call      qword ptr [7FFC89D05B48]; DotNetTips.Spargine.Tester.Models.RefTypes.Address.set_Phone(System.String)
       mov       rdx,[rbx+38]
       mov       rcx,rsi
       call      qword ptr [7FFC89D05B60]; DotNetTips.Spargine.Tester.Models.RefTypes.Address.set_PostalCode(System.String)
       mov       rdx,[rbx+40]
       mov       rcx,rsi
       call      qword ptr [7FFC89D05B78]; DotNetTips.Spargine.Tester.Models.RefTypes.Address.set_State(System.String)
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 162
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
; System.Collections.ObjectModel.ReadOnlyCollection`1[[System.__Canon, System.Private.CoreLib]].get_Count()
       push      rbx
       sub       rsp,30
       mov       [rsp+28],rcx
       mov       rbx,rcx
       mov       rcx,[rbx]
       mov       rdx,[rcx+30]
       mov       rdx,[rdx]
       mov       r11,[rdx+38]
       test      r11,r11
       je        short M13_L01
M13_L00:
       mov       rcx,[rbx+8]
       cmp       [rcx],ecx
       add       rsp,30
       pop       rbx
       jmp       qword ptr [r11]
M13_L01:
       mov       rdx,7FFC89DE1AE8
       call      qword ptr [7FFC896BC5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r11,rax
       jmp       short M13_L00
; Total bytes of code 67
```
```assembly
; System.Runtime.CompilerServices.RuntimeHelpers.<GetHashCode>g__GetHashCodeWorker|15_0(System.Object)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,58
       vzeroupper
       lea       rbp,[rsp+90]
       mov       [rbp+10],rcx
       lea       rcx,[rbp-70]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rbx,rax
       mov       rcx,rsp
       mov       [rbp-58],rcx
       mov       rcx,rbp
       mov       [rbp-48],rcx
       cmp       qword ptr [rbp+10],0
       je        short M14_L03
       mov       rcx,7FFC89DD014C
       call      CORINFO_HELP_COUNTPROFILE32
       lea       rcx,[rbp+10]
       mov       rax,7FFC89809CB0
       mov       [rbp-60],rax
       lea       rax,[M14_L00]
       mov       [rbp-50],rax
       lea       rax,[rbp-70]
       mov       [rbx+8],rax
       mov       byte ptr [rbx+4],0
       mov       rax,7FFCE92DAA40
       call      rax
M14_L00:
       mov       byte ptr [rbx+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M14_L01
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M14_L01:
       mov       rcx,[rbp-68]
       mov       [rbx+8],rcx
M14_L02:
       add       rsp,58
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M14_L03:
       mov       rcx,7FFC89DD0148
       call      CORINFO_HELP_COUNTPROFILE32
       xor       eax,eax
       jmp       short M14_L02
; Total bytes of code 195
```
```assembly
; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
M15_L00:
       mov       rsi,[rbx+8]
       test      rsi,rsi
       je        short M15_L01
       mov       ecx,[rsi+10]
       cmp       ecx,8
       jne       short M15_L03
       mov       rcx,rbx
       mov       rdx,rsi
       xor       r8d,r8d
       call      qword ptr [7FFC82DAE1B0]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ExecutionAndPublication(System.LazyHelper, Boolean)
M15_L01:
       cmp       qword ptr [rbx+8],0
       jne       short M15_L02
       mov       rax,[rbx+18]
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M15_L02:
       mov       rcx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [rax]
M15_L03:
       cmp       ecx,8
       ja        short M15_L04
       mov       ecx,ecx
       lea       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       edx,[rdx+rcx*4]
       lea       r8,[M15_L00]
       add       rdx,r8
       jmp       rdx
M15_L04:
       mov       rcx,[rsi+8]
       cmp       [rcx],ecx
       call      qword ptr [7FFC82DA4C80]
       int       3
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1A0]
       jmp       short M15_L01
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFC82DAE1A8]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ViaFactory(System.Threading.LazyThreadSafetyMode)
       jmp       short M15_L01
       mov       rcx,[rbx]
       call      qword ptr [7FFC82D8B838]
       mov       rcx,rax
       call      qword ptr [7FFC82D92EA0]
       mov       rcx,rax
       call      qword ptr [7FFC82DB4010]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1B8]
       jmp       near ptr M15_L01
       mov       rax,[rbx+10]
       test      rax,rax
       je        short M15_L05
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1B8]
       jmp       near ptr M15_L01
M15_L05:
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1C8]
       jmp       near ptr M15_L01
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8d,1
       call      qword ptr [7FFC82DAE1B0]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ExecutionAndPublication(System.LazyHelper, Boolean)
       jmp       near ptr M15_L01
; Total bytes of code 269
```
```assembly
; System.String.Concat(System.String, System.String)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,rdx
       test      rbx,rbx
       je        near ptr M16_L01
       mov       edi,[rbx+8]
       test      edi,edi
       je        near ptr M16_L01
       test      rsi,rsi
       je        short M16_L00
       mov       ebp,[rsi+8]
       test      ebp,ebp
       je        short M16_L00
       mov       r14d,edi
       lea       edx,[r14+rbp]
       test      edx,edx
       jl        near ptr M16_L04
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       rcx,[r15+0C]
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFC896B5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r15+rcx*2+0C]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFC896B5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,r15
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M16_L00:
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M16_L01:
       test      rsi,rsi
       je        short M16_L02
       mov       ebp,[rsi+8]
       test      ebp,ebp
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M16_L03
M16_L02:
       mov       rax,2D945F50008
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M16_L03:
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M16_L04:
       call      qword ptr [7FFC89DA54A0]
       int       3
; Total bytes of code 231
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       push      rbx
       sub       rsp,20
       mov       ebx,ecx
       call      qword ptr [7FFC82DA1D20]; Precode of System.Threading.Thread.GetThreadStaticsBase()
       mov       ecx,ebx
       and       ecx,0FFFFFF
       mov       edx,ecx
       mov       r8d,ebx
       sar       r8d,18
       jne       short M17_L01
       cmp       [rax],ecx
       jle       short M17_L03
       mov       rax,[rax+8]
       cmp       [rax],al
       add       edx,0FFFFFFFE
       movsxd    rcx,edx
       mov       rax,[rax+rcx*8+10]
       test      rax,rax
       je        short M17_L03
M17_L00:
       add       rsp,20
       pop       rbx
       ret
M17_L01:
       mov       ecx,ebx
       sar       ecx,18
       cmp       ecx,2
       jne       short M17_L02
       movsxd    rcx,edx
       add       rax,rcx
       jmp       short M17_L00
M17_L02:
       cmp       [rax+4],edx
       jle       short M17_L03
       mov       rcx,[rax+10]
       movsxd    rax,edx
       mov       rcx,[rcx+rax*8]
       test      rcx,rcx
       je        short M17_L03
       mov       rax,[rcx]
       test      rax,rax
       je        short M17_L03
       jmp       short M17_L00
M17_L03:
       mov       ecx,ebx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
; Total bytes of code 130
```
```assembly
; System.Random+ThreadSafeRandom.Next(Int32)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       ebx,edx
       test      ebx,ebx
       jl        near ptr M18_L03
       mov       rcx,gs:[58]
       mov       rcx,[rcx+30]
       cmp       dword ptr [rcx+238],8
       jle       near ptr M18_L04
       mov       rcx,[rcx+240]
       mov       rax,[rcx+40]
       test      rax,rax
       je        near ptr M18_L04
M18_L00:
       mov       rcx,[rax+10]
       test      rcx,rcx
       jne       short M18_L01
       call      qword ptr [7FFC89C8FBA0]; System.Random+ThreadSafeRandom.Create()
       mov       rcx,rax
M18_L01:
       mov       rax,[rcx+8]
       mov       rdx,[rcx+10]
       mov       r8,[rcx+18]
       mov       r10,[rcx+20]
       mov       r9,rdx
       shl       r9,11
       xor       r8,rax
       xor       r10,rdx
       lea       r11,[rdx+rdx*4]
       rol       r11,7
       lea       r11,[r11+r11*8]
       xor       rdx,r8
       xor       rax,r10
       xor       r8,r9
       rol       r10,2D
       mov       [rcx+8],rax
       mov       [rcx+10],rdx
       mov       [rcx+18],r8
       mov       [rcx+20],r10
       mov       r8d,ebx
       shr       r11,20
       mov       r10d,r11d
       imul      r8,r10
       mov       r10d,r8d
       cmp       r10d,ebx
       jb        short M18_L05
M18_L02:
       mov       rax,r8
       shr       rax,20
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M18_L03:
       mov       ecx,21AC
       mov       rdx,7FFC895F4000
       call      qword ptr [7FFC898D7798]
       mov       rdx,rax
       mov       ecx,ebx
       call      qword ptr [7FFC89DA4D80]
       int       3
M18_L04:
       mov       ecx,8
       call      qword ptr [7FFC89DA50E0]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       near ptr M18_L00
M18_L05:
       mov       eax,ebx
       neg       eax
       xor       edx,edx
       div       ebx
       cmp       r10d,edx
       jae       short M18_L02
M18_L06:
       mov       r8,[rcx+8]
       mov       r10,[rcx+10]
       mov       rax,[rcx+18]
       mov       r9,[rcx+20]
       mov       r11,r10
       shl       r11,11
       xor       rax,r8
       xor       r9,r10
       lea       rsi,[r10+r10*4]
       rol       rsi,7
       lea       rsi,[rsi+rsi*8]
       xor       r10,rax
       xor       r8,r9
       xor       rax,r11
       rol       r9,2D
       mov       [rcx+8],r8
       mov       [rcx+10],r10
       mov       [rcx+18],rax
       mov       [rcx+20],r9
       mov       r8d,ebx
       shr       rsi,20
       mov       eax,esi
       imul      r8,rax
       mov       r10d,r8d
       cmp       r10d,edx
       jb        short M18_L06
       jmp       near ptr M18_L02
; Total bytes of code 344
```
```assembly
; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       mov       [rsp+28],rcx
       mov       rbx,rcx
       mov       rsi,rdx
       call      qword ptr [7FFD55E45730]
       cmp       byte ptr [rax],0
       jne       short M19_L00
       mov       rcx,rbx
       call      qword ptr [7FFD55E47868]
       mov       rcx,rax
       mov       rdx,rsi
       call      qword ptr [7FFD55E456E8]; Precode of System.Runtime.CompilerServices.CastHelpers.IsInstanceOfAny(Void*, System.Object)
       test      rax,rax
       jne       short M19_L02
M19_L00:
       mov       rcx,rbx
       call      qword ptr [7FFD55E47870]
       mov       rcx,rax
       mov       rdx,rsi
       call      qword ptr [7FFD55E456E8]; Precode of System.Runtime.CompilerServices.CastHelpers.IsInstanceOfAny(Void*, System.Object)
       mov       rdi,rax
       test      rdi,rdi
       jne       short M19_L01
       mov       rcx,rbx
       call      qword ptr [7FFD55E48220]
       mov       rcx,rax
       mov       rdx,rsi
       lea       rax,[System.Linq.Enumerable.Select[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)]
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       jmp       qword ptr [rax]
M19_L01:
       mov       rcx,rbx
       call      qword ptr [7FFD55E48218]
       mov       rcx,rax
       mov       rdx,rdi
       lea       rax,[System.Linq.Enumerable.Select[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)]
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       jmp       qword ptr [rax]
M19_L02:
       mov       rcx,rax
       lea       r11,[System.Linq.Enumerable.Select[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.__Canon>)]
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       jmp       qword ptr [r11]
; Total bytes of code 168
```
```assembly
; System.Globalization.CultureInfo.get_CurrentCulture()
       sub       rsp,28
       mov       rcx,gs:[58]
       mov       rcx,[rcx+30]
       cmp       dword ptr [rcx+238],2
       jle       short M20_L02
       mov       rcx,[rcx+240]
       mov       rax,[rcx+10]
       test      rax,rax
       je        short M20_L02
M20_L00:
       mov       rax,[rax+10]
       test      rax,rax
       jne       short M20_L01
       mov       rax,298B1000110
       mov       rax,[rax]
       test      rax,rax
       jne       short M20_L01
       mov       rax,298B10000F0
       mov       rax,[rax]
       test      rax,rax
       je        short M20_L03
M20_L01:
       add       rsp,28
       ret
M20_L02:
       mov       ecx,2
       call      qword ptr [7FFC89DA50E0]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M20_L00
M20_L03:
       add       rsp,28
       jmp       qword ptr [7FFC898D5E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
; Total bytes of code 115
```
```assembly
; System.Collections.ObjectModel.Collection`1[[System.__Canon, System.Private.CoreLib]]..ctor()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
       mov       rcx,[rbx]
       call      qword ptr [7FFC82D8BC80]
       mov       rcx,rax
       call      qword ptr [7FFC82D89080]; CORINFO_HELP_NEWFAST
       mov       rsi,rax
       mov       rcx,[rsi]
       call      qword ptr [7FFC82D8C570]
       mov       rcx,rax
       call      qword ptr [7FFC82D890A0]; Precode of System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rdx,[rax]
       lea       rcx,[rsi+8]
       call      qword ptr [7FFC82D88FE8]; CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rbx+8]
       mov       rdx,rsi
       call      qword ptr [7FFC82D88FE8]; CORINFO_HELP_ASSIGN_REF
       nop
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 87
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.ChkCastClass(Void*, System.Object)
       test      rdx,rdx
       je        short M22_L00
       cmp       [rdx],rcx
       jne       short M22_L01
M22_L00:
       mov       rax,rdx
       ret
M22_L01:
       jmp       qword ptr [7FFC896BFD08]; System.Runtime.CompilerServices.CastHelpers.ChkCastClassSpecial(Void*, System.Object)
; Total bytes of code 20
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateCharacterMinMax()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-3C],eax
       mov       [rbp-48],rax
       mov       [rbp+10],rcx
       lea       rcx,[rbp-80]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rdx,rsp
       mov       [rbp-68],rdx
       mov       rdx,rbp
       mov       [rbp-58],rdx
M00_L00:
       lea       rdx,[rbp-3C]
       mov       [rbp-48],rdx
       lea       rdx,[rbp-3C]
       mov       r8d,4
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89AD32E8
       mov       [rbp-70],rax
       lea       rax,[M00_L01]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFD83793670
       call      rax
M00_L01:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M00_L02
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M00_L02:
       mov       rcx,[rbp-78]
       mov       [rsi+8],rcx
       test      eax,eax
       jne       short M00_L03
       xor       eax,eax
       mov       [rbp-48],rax
       mov       [rbp-48],rax
       movzx     ecx,word ptr [rbp-3C]
       cmp       ecx,0FFFF
       ja        short M00_L00
       cmp       ecx,0FFFF
       ja        short M00_L04
       mov       rbx,[rbp+10]
       mov       rax,[rbx+90]
       mov       [rax+48],cx
       add       rsp,68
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
       mov       ecx,eax
       call      qword ptr [7FFC89D74FF0]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M00_L04:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 257
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GeneratePersonRef()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,48
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rsp+30],xmm4
       xor       eax,eax
       mov       [rsp+40],rax
       mov       rbx,rcx
       mov       rcx,2C6BE001328
       mov       rsi,[rcx]
       cmp       qword ptr [rsi+8],0
       je        near ptr M00_L24
       mov       rdi,[rsi+18]
       mov       rcx,offset MT_System.Collections.Generic.ObjectEqualityComparer<System.Type>
       cmp       [rdi],rcx
       jne       near ptr M00_L15
       mov       rcx,30752E0B8D8
       mov       [rsp+40],rcx
       xor       ecx,ecx
       mov       [rsp+38],rcx
       lea       rcx,[rsp+40]
       cmp       qword ptr [rsp+38],0
       jne       short M00_L00
       mov       rcx,[rsp+40]
       mov       [rsp+38],rcx
       lea       rcx,[rsp+38]
       cmp       qword ptr [rsp+38],0
       je        near ptr M00_L13
M00_L00:
       mov       rbp,[rcx]
       mov       rcx,offset MT_System.RuntimeType
       cmp       [rbp],rcx
       jne       near ptr M00_L14
       mov       rcx,rbp
       call      00007FFCE92B0F30
       test      eax,eax
       je        near ptr M00_L05
M00_L01:
       mov       ebp,eax
M00_L02:
       xor       ecx,ecx
       mov       [rsp+38],rcx
M00_L03:
       mov       rcx,[rsi+8]
       mov       edx,ebp
       imul      rdx,[rsi+30]
       shr       rdx,20
       inc       rdx
       mov       eax,[rcx+8]
       mov       r8d,eax
       imul      rdx,r8
       shr       rdx,20
       cmp       edx,eax
       jae       near ptr M00_L27
       mov       edx,edx
       lea       rcx,[rcx+rdx*4+10]
       mov       r14d,[rcx]
       mov       rsi,[rsi+10]
       xor       r15d,r15d
       dec       r14d
       mov       r13d,[rsi+8]
       cmp       r13d,r14d
       jbe       near ptr M00_L24
       mov       rcx,offset MT_System.Collections.Generic.ObjectEqualityComparer<System.Type>
       cmp       [rdi],rcx
       jne       near ptr M00_L12
M00_L04:
       mov       ecx,r14d
       lea       rcx,[rcx+rcx*2]
       lea       r12,[rsi+rcx*8+10]
       cmp       [r12+10],ebp
       jne       near ptr M00_L11
       mov       rax,[r12]
       test      rax,rax
       je        near ptr M00_L11
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Data.Models.Country
       cmp       [rax],rcx
       jne       short M00_L06
       mov       rcx,30752E0B8D8
       cmp       rax,rcx
       sete      al
       movzx     eax,al
       jmp       short M00_L07
M00_L05:
       mov       rcx,rbp
       call      qword ptr [7FFC896AE970]; System.Runtime.CompilerServices.RuntimeHelpers.<GetHashCode>g__GetHashCodeWorker|15_0(System.Object)
       jmp       near ptr M00_L01
M00_L06:
       mov       rcx,rax
       mov       rdx,30752E0B8D8
       mov       rax,[rax]
       mov       rax,[rax+40]
       call      qword ptr [rax+10]
M00_L07:
       test      eax,eax
       je        short M00_L11
M00_L08:
       add       r12,8
M00_L09:
       test      r12,r12
       je        near ptr M00_L26
       mov       rax,[r12]
       mov       edx,2
       mov       r8d,19
       mov       r9d,14
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       rcx,rax
       test      rcx,rcx
       je        short M00_L10
       mov       r8,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person
       cmp       [rcx],r8
       jne       near ptr M00_L25
M00_L10:
       mov       [rsp+30],rcx
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+30]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       edx,edx
       mov       [rbx+8],rdx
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
M00_L11:
       mov       r14d,[r12+14]
       inc       r15d
       mov       r13d,[rsi+8]
       cmp       r13d,r15d
       jb        near ptr M00_L23
       cmp       r13d,r14d
       jbe       near ptr M00_L24
       jmp       near ptr M00_L04
M00_L12:
       mov       ecx,r14d
       lea       rcx,[rcx+rcx*2]
       lea       r12,[rsi+rcx*8+10]
       cmp       [r12+10],ebp
       jne       short M00_L18
       jmp       short M00_L16
M00_L13:
       xor       ebp,ebp
       jmp       near ptr M00_L02
M00_L14:
       mov       rcx,rbp
       mov       rax,[rbp]
       mov       rax,[rax+40]
       call      qword ptr [rax+18]
       mov       ebp,eax
       jmp       near ptr M00_L02
M00_L15:
       mov       rcx,rdi
       mov       r11,7FFC895F0BB0
       mov       rdx,30752E0B8D8
       call      qword ptr [r11]
       mov       ebp,eax
       jmp       near ptr M00_L03
M00_L16:
       mov       rax,[r12]
       mov       rcx,offset MT_System.Collections.Generic.ObjectEqualityComparer<System.Type>
       cmp       [rdi],rcx
       je        short M00_L17
       mov       rcx,rdi
       mov       rdx,rax
       mov       r11,7FFC895F0BB8
       mov       r8,30752E0B8D8
       call      qword ptr [r11]
       jmp       short M00_L21
M00_L17:
       test      rax,rax
       jne       short M00_L19
M00_L18:
       mov       r14d,[r12+14]
       inc       r15d
       mov       r13d,[rsi+8]
       cmp       r13d,r15d
       jae       short M00_L22
       jmp       short M00_L23
M00_L19:
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Data.Models.Country
       cmp       [rax],rcx
       je        short M00_L20
       mov       rcx,rax
       mov       rdx,30752E0B8D8
       mov       rax,[rax]
       mov       rax,[rax+40]
       call      qword ptr [rax+10]
       jmp       short M00_L21
M00_L20:
       mov       rcx,30752E0B8D8
       cmp       rax,rcx
       sete      al
       movzx     eax,al
M00_L21:
       test      eax,eax
       jne       near ptr M00_L08
       jmp       short M00_L18
M00_L22:
       cmp       r13d,r14d
       jbe       short M00_L24
       jmp       near ptr M00_L12
M00_L23:
       call      qword ptr [7FFC898C7A08]
       int       3
M00_L24:
       xor       r12d,r12d
       jmp       near ptr M00_L09
M00_L25:
       mov       rdx,rax
       mov       rcx,r8
       call      qword ptr [7FFC896A6328]; System.Runtime.CompilerServices.CastHelpers.ChkCastClass(Void*, System.Object)
       int       3
M00_L26:
       call      qword ptr [7FFC898C5DE8]; System.Globalization.CultureInfo.get_CurrentCulture()
       mov       rbx,rax
       mov       rcx,offset MT_System.NotSupportedException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,30752E0B8D8
       call      qword ptr [7FFC895EA310]; Precode of System.RuntimeType.get_FullName()
       mov       rdi,rax
       mov       ecx,0E59
       mov       rdx,7FFC89984458
       call      qword ptr [7FFC898C7798]
       mov       [rsp+20],rax
       mov       r9,rdi
       mov       r8,2C6BE001308
       mov       r8,[r8]
       mov       rdx,rbx
       mov       rcx,7FFC89AF4E38
       call      qword ptr [7FFC89AE5110]
       mov       rdx,rax
       mov       rcx,rsi
       call      qword ptr [7FFC898C77B0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L27:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 947
```
```assembly
; System.Runtime.CompilerServices.RuntimeHelpers.<GetHashCode>g__GetHashCodeWorker|15_0(System.Object)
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
       cmp       qword ptr [rbp+10],0
       je        short M01_L01
       lea       rcx,[rbp+10]
       mov       [rbp-98],rcx
       lea       rcx,[rbp-90]
       call      qword ptr [7FFC82D89030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rbp-98]
       call      qword ptr [rax]
       mov       ebx,eax
       lea       rcx,[rbp-90]
       call      qword ptr [7FFC82D89038]; CORINFO_HELP_JIT_PINVOKE_END
       mov       eax,ebx
M01_L00:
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
M01_L01:
       xor       eax,eax
       jmp       short M01_L00
; Total bytes of code 119
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.ChkCastClass(Void*, System.Object)
       test      rdx,rdx
       je        short M02_L00
       cmp       [rdx],rcx
       jne       short M02_L01
M02_L00:
       mov       rax,rdx
       ret
M02_L01:
       jmp       qword ptr [7FFC896AFD08]; System.Runtime.CompilerServices.CastHelpers.ChkCastClassSpecial(Void*, System.Object)
; Total bytes of code 20
```
```assembly
; System.Globalization.CultureInfo.get_CurrentCulture()
       sub       rsp,28
       mov       rcx,gs:[58]
       mov       rcx,[rcx+40]
       cmp       dword ptr [rcx+238],2
       jle       short M03_L02
       mov       rcx,[rcx+240]
       mov       rax,[rcx+10]
       test      rax,rax
       je        short M03_L02
M03_L00:
       mov       rax,[rax+10]
       test      rax,rax
       jne       short M03_L01
       mov       rax,2C6BE000110
       mov       rax,[rax]
       test      rax,rax
       jne       short M03_L01
       mov       rax,2C6BE0000F0
       mov       rax,[rax]
       test      rax,rax
       je        short M03_L03
M03_L01:
       add       rsp,28
       ret
M03_L02:
       mov       ecx,2
       call      qword ptr [7FFC89CFF9D8]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       short M03_L00
M03_L03:
       add       rsp,28
       jmp       qword ptr [7FFC898C5E00]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
; Total bytes of code 115
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateRandomFileNameWithPath()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,68
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       vmovdqa   xmmword ptr [rsp+50],xmm4
       xor       eax,eax
       mov       [rsp+60],rax
       mov       rbx,rcx
       mov       rsi,[rbx+1A8]
       mov       ecx,0A
       call      qword ptr [7FFC89CEE8F8]; DotNetTips.Spargine.Tester.RandomData.GenerateFileNameWord(Int32)
       mov       rdi,rax
       mov       rcx,offset MT_System.String
       mov       edx,1
       call      00007FFCE9334D30
       mov       rbp,rax
       mov       word ptr [rbp+0C],2E
       test      rdi,rdi
       je        near ptr M00_L06
       mov       r14d,[rdi+8]
       test      r14d,r14d
       je        near ptr M00_L06
       mov       r15d,[rbp+8]
       test      r15d,r15d
       je        near ptr M00_L07
       mov       r13d,r14d
       mov       edx,r15d
       lea       rdx,[r13+rdx+0F]
       cmp       rdx,7FFFFFFF
       jg        near ptr M00_L08
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       r12,rax
       cmp       [r12],r12b
       lea       rax,[r12+0C]
       mov       [rsp+28],rax
       mov       rcx,rax
       mov       r8d,r14d
       add       r8,r8
       lea       rdx,[rdi+0C]
       call      qword ptr [7FFC89685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rdi,[rsp+28]
       lea       rcx,[rdi+r13*2]
       mov       r8d,r15d
       add       r8,r8
       lea       rdx,[rbp+0C]
       call      qword ptr [7FFC89685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       add       r14d,r15d
       movsxd    rax,r14d
       lea       rax,[rdi+rax*2]
       vmovups   xmm0,[7FFC8973A860]
       vmovups   [rax],xmm0
       mov       rcx,74002E00730070
       mov       [rax+10],rcx
       mov       dword ptr [rax+18],6D0065
       mov       word ptr [rax+1C],70
M00_L00:
       test      rsi,rsi
       je        near ptr M00_L09
       test      r12,r12
       je        near ptr M00_L10
       cmp       dword ptr [rsi+8],0
       je        near ptr M00_L05
       cmp       dword ptr [r12+8],0
       je        near ptr M00_L04
       lea       rcx,[r12+0C]
       mov       eax,[r12+8]
       mov       [rsp+50],rcx
       mov       [rsp+58],eax
       lea       rcx,[rsp+50]
       call      qword ptr [7FFC898AD878]; System.IO.Path.IsPathRooted(System.ReadOnlySpan`1<Char>)
       test      eax,eax
       jne       near ptr M00_L05
       lea       rdi,[rsi+0C]
       mov       esi,[rsi+8]
       lea       rbp,[r12+0C]
       mov       r12d,[r12+8]
       lea       ecx,[rsi-1]
       movzx     ecx,word ptr [rdi+rcx*2]
       cmp       ecx,5C
       je        short M00_L02
       cmp       ecx,2F
       je        short M00_L02
       movzx     ecx,word ptr [rbp]
       cmp       ecx,5C
       je        near ptr M00_L11
       cmp       ecx,2F
       sete      cl
       movzx     ecx,cl
M00_L01:
       test      ecx,ecx
       jne       short M00_L02
       mov       rcx,227B9697394
       mov       [rsp+50],rdi
       mov       [rsp+58],esi
       mov       [rsp+40],rcx
       mov       dword ptr [rsp+48],1
       mov       [rsp+30],rbp
       mov       [rsp+38],r12d
       lea       rcx,[rsp+50]
       lea       rdx,[rsp+40]
       lea       r8,[rsp+30]
       call      qword ptr [7FFC898AD8A8]; System.String.Concat(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>)
       mov       r12,rax
       jmp       short M00_L03
M00_L02:
       mov       [rsp+50],rdi
       mov       [rsp+58],esi
       mov       [rsp+40],rbp
       mov       [rsp+48],r12d
       lea       rcx,[rsp+50]
       lea       rdx,[rsp+40]
       call      qword ptr [7FFC89A1DB00]; System.String.Concat(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>)
       mov       r12,rax
M00_L03:
       jmp       short M00_L05
M00_L04:
       mov       r12,rsi
M00_L05:
       mov       [rsp+60],r12
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+60]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rbx+8],rcx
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
M00_L06:
       mov       rcx,rbp
       mov       rdx,227B96A16B8
       call      qword ptr [7FFC89687840]; System.String.Concat(System.String, System.String)
       mov       r12,rax
       jmp       near ptr M00_L00
M00_L07:
       mov       rcx,rdi
       mov       rdx,227B96A16B8
       call      qword ptr [7FFC89687840]; System.String.Concat(System.String, System.String)
       mov       r12,rax
       jmp       near ptr M00_L00
M00_L08:
       call      qword ptr [7FFC89D75938]
       int       3
M00_L09:
       mov       ecx,1C47E
       mov       rdx,7FFC895C4000
       call      qword ptr [7FFC898A7798]
       mov       rcx,rax
       call      qword ptr [7FFC89D74F48]
       int       3
M00_L10:
       mov       ecx,1C48A
       mov       rdx,7FFC895C4000
       call      qword ptr [7FFC898A7798]
       mov       rcx,rax
       call      qword ptr [7FFC89D74F48]
       int       3
M00_L11:
       mov       ecx,1
       jmp       near ptr M00_L01
; Total bytes of code 710
```
```assembly
; DotNetTips.Spargine.Tester.RandomData.GenerateFileNameWord(Int32)
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,40
       lea       rbp,[rsp+20]
       xor       eax,eax
       mov       [rbp+18],rax
       mov       rax,201C2F524C67
       mov       [rbp+8],rax
       mov       ebx,ecx
; 		Span<byte> randomBytes = stackalloc byte[length];
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       ecx,ebx
       mov       rsi,rcx
       test      rsi,rsi
       je        short M01_L01
       add       rsi,0F
       shr       rsi,4
       add       rsp,20
M01_L00:
       push      0
       push      0
       dec       rsi
       jne       short M01_L00
       sub       rsp,20
       lea       rsi,[rsp+20]
M01_L01:
       test      ebx,ebx
       jl        near ptr M01_L10
       mov       edi,ebx
; 		RandomNumberGenerator.Fill(randomBytes);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       test      edi,edi
       jle       short M01_L02
       mov       rcx,rsi
       mov       [rbp+18],rcx
       mov       edx,edi
       call      qword ptr [7FFC89AC5080]; System.Security.Cryptography.RandomNumberGeneratorImplementation.GetBytes(Byte*, Int32)
       xor       ecx,ecx
       mov       [rbp+18],rcx
M01_L02:
       xor       ecx,ecx
       mov       [rbp+18],rcx
; 		var charBuffer = ArrayPool<char>.Shared.Rent(length);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rcx,1E724800C88
       mov       r14,[rcx]
       mov       rcx,r14
       mov       edx,edi
       call      qword ptr [7FFC8994FB48]; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Rent(Int32)
       mov       rdx,rax
       mov       [rbp+10],rdx
; 			for (var wordIndex = 0; wordIndex < length; wordIndex++)
; 			     ^^^^^^^^^^^^^^^^^
       xor       ecx,ecx
       test      edi,edi
       jle       short M01_L04
       test      rdx,rdx
       je        short M01_L05
       cmp       [rdx+8],edi
       jl        short M01_L05
; 				charBuffer[wordIndex] = (char)(DefaultMinCharacterRandomFile + (randomBytes[wordIndex] % range));
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
M01_L03:
       mov       r8d,ecx
       movzx     eax,byte ptr [rsi+r8]
       mov       r10d,eax
       imul      r10,4EC4EC4F
       shr       r10,23
       imul      r10d,1A
       sub       eax,r10d
       add       eax,41
       jo        short M01_L07
       cmp       eax,0FFFF
       ja        short M01_L07
       mov       [rdx+r8*2+10],ax
       add       ecx,1
       jo        short M01_L07
       cmp       ecx,ebx
       jl        short M01_L03
; 			return new string(charBuffer, 0, length);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
M01_L04:
       mov       rcx,rdx
       mov       r8d,ebx
       xor       edx,edx
       call      System.String.Ctor(Char[], Int32, Int32)
       mov       rbx,rax
       jmp       short M01_L08
M01_L05:
       mov       eax,ecx
       movzx     r8d,byte ptr [rsi+rax]
       mov       eax,r8d
       imul      rax,4EC4EC4F
       shr       rax,23
       imul      eax,1A
       sub       r8d,eax
       add       r8d,41
       jo        short M01_L07
       cmp       r8d,0FFFF
       ja        short M01_L07
       mov       eax,r8d
       cmp       ecx,[rdx+8]
       jae       short M01_L06
       mov       r8d,ecx
       mov       [rdx+r8*2+10],ax
       add       ecx,1
       jo        short M01_L07
       cmp       ecx,edi
       jl        short M01_L05
       jmp       short M01_L04
M01_L06:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L07:
       call      CORINFO_HELP_OVERFLOW
       int       3
; 			ArrayPool<char>.Shared.Return(charBuffer);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
M01_L08:
       mov       rcx,r14
       mov       rdx,[rbp+10]
       xor       r8d,r8d
       call      qword ptr [7FFC8994FB50]; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
; 	}
; 	^
       mov       rax,rbx
       mov       r8,201C2F524C67
       cmp       [rbp+8],r8
       je        short M01_L09
       call      CORINFO_HELP_FAIL_FAST
M01_L09:
       nop
       lea       rsp,[rbp+20]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M01_L10:
       call      qword ptr [7FFC897F7198]
       int       3
       sub       rsp,28
       mov       rcx,1E724800C88
       mov       r14,[rcx]
       mov       rcx,r14
       mov       rdx,[rbp+10]
       xor       r8d,r8d
       call      qword ptr [7FFC8994FB50]; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
; 		}
; 		^
       nop
       add       rsp,28
       ret
; Total bytes of code 419
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M02_L11
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M02_L11
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       jbe       near ptr M02_L07
       cmp       r8,40
       ja        short M02_L03
M02_L00:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        short M02_L06
M02_L01:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M02_L02:
       vzeroupper
       ret
M02_L03:
       cmp       r8,800
       ja        near ptr M02_L12
       cmp       r8,100
       jae       near ptr M02_L10
M02_L04:
       mov       r9,r8
       shr       r9,6
M02_L05:
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M02_L05
       and       r8,3F
       cmp       r8,10
       ja        short M02_L00
       jmp       short M02_L01
M02_L06:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M02_L01
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M02_L01
M02_L07:
       test      r8b,18
       jne       short M02_L08
       test      r8b,4
       jne       short M02_L09
       test      r8,r8
       je        short M02_L02
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        near ptr M02_L02
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       near ptr M02_L02
M02_L08:
       mov       rdx,[rdx]
       mov       [rcx],rdx
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       near ptr M02_L02
M02_L09:
       mov       edx,[rdx]
       mov       [rcx],edx
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       near ptr M02_L02
M02_L10:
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
       jmp       near ptr M02_L04
M02_L11:
       cmp       rcx,rdx
       jne       short M02_L12
       cmp       [rdx],dl
       jmp       near ptr M02_L02
M02_L12:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFC896866E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 340
```
```assembly
; System.IO.Path.IsPathRooted(System.ReadOnlySpan`1<Char>)
       mov       rdx,[rcx]
       mov       ecx,[rcx+8]
       test      ecx,ecx
       jle       short M03_L00
       movzx     eax,word ptr [rdx]
       cmp       eax,5C
       je        short M03_L01
       cmp       eax,2F
       je        short M03_L01
M03_L00:
       cmp       ecx,2
       jl        short M03_L02
       movzx     eax,word ptr [rdx]
       or        eax,20
       add       eax,0FFFFFF9F
       cmp       eax,19
       ja        short M03_L02
       cmp       word ptr [rdx+2],3A
       sete      al
       movzx     eax,al
       ret
M03_L01:
       mov       eax,1
       ret
M03_L02:
       xor       eax,eax
       ret
; Total bytes of code 63
```
```assembly
; System.String.Concat(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,38
       mov       rbx,[r8]
       mov       esi,[r8+8]
       mov       rdi,[rdx]
       mov       ebp,[rdx+8]
       mov       r14,[rcx]
       mov       r15d,[rcx+8]
       mov       edx,r15d
       add       edx,ebp
       jo        near ptr M04_L02
       add       edx,esi
       jo        near ptr M04_L02
       test      edx,edx
       je        near ptr M04_L00
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       r13,rax
       lea       r12,[r13+0C]
       mov       eax,[r13+8]
       mov       [rsp+34],eax
       cmp       r15d,eax
       ja        near ptr M04_L01
       mov       r10d,r15d
       add       r10,r10
       mov       [rsp+28],r10
       mov       r8,r10
       mov       rcx,r12
       mov       rdx,r14
       call      qword ptr [7FFC89685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       r14,[rsp+28]
       add       r14,r12
       mov       r12d,[rsp+34]
       sub       r12d,r15d
       cmp       ebp,r12d
       ja        short M04_L01
       mov       r15d,ebp
       add       r15,r15
       mov       r8,r15
       mov       rcx,r14
       mov       rdx,rdi
       call      qword ptr [7FFC89685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       lea       rcx,[r14+r15]
       sub       r12d,ebp
       cmp       esi,r12d
       ja        short M04_L01
       mov       r8d,esi
       add       r8,r8
       mov       rdx,rbx
       call      qword ptr [7FFC89685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,r13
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
M04_L00:
       mov       rax,227B9690008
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
M04_L01:
       call      qword ptr [7FFC89ACD1E8]
       int       3
M04_L02:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 260
```
```assembly
; System.String.Concat(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rbx,[rdx]
       mov       esi,[rdx+8]
       mov       rdi,[rcx]
       mov       ebp,[rcx+8]
       mov       ecx,ebp
       add       ecx,esi
       jo        near ptr M05_L02
       test      ecx,ecx
       je        short M05_L00
       movsxd    rcx,ecx
       call      qword ptr [7FFC82D9B9F0]; Precode of System.String.FastAllocateString(IntPtr)
       mov       r14,rax
       lea       r15,[r14+0C]
       mov       r13d,[r14+8]
       cmp       ebp,r13d
       ja        short M05_L01
       mov       r12d,ebp
       add       r12,r12
       mov       r8,r12
       mov       rcx,r15
       mov       rdx,rdi
       call      qword ptr [7FFC82D9D930]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       lea       rcx,[r15+r12]
       sub       r13d,ebp
       cmp       esi,r13d
       ja        short M05_L01
       mov       r8d,esi
       add       r8,r8
       mov       rdx,rbx
       call      qword ptr [7FFC82D9D930]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,r14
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
M05_L00:
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rax,[rax]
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
M05_L01:
       call      qword ptr [7FFC82D9F2C8]
       int       3
M05_L02:
       call      qword ptr [7FFC82D88FD0]
       int       3
; Total bytes of code 176
```
```assembly
; System.String.Concat(System.String, System.String)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rsi,rcx
       mov       rbx,rdx
       test      rsi,rsi
       je        near ptr M06_L00
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M06_L00
       test      rbx,rbx
       je        near ptr M06_L03
       mov       ebp,[rbx+8]
       test      ebp,ebp
       je        near ptr M06_L03
       mov       r14d,edi
       lea       edx,[r14+rbp]
       test      edx,edx
       jl        near ptr M06_L04
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       rcx,[r15+0C]
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFC89685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r15+rcx*2+0C]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFC89685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,r15
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L00:
       test      rbx,rbx
       je        short M06_L01
       mov       ebp,[rbx+8]
       test      ebp,ebp
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M06_L02
M06_L01:
       mov       rax,227B9690008
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L02:
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L03:
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L04:
       call      qword ptr [7FFC89D75938]
       int       3
; Total bytes of code 235
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateBoolean()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-3C],eax
       mov       [rbp-48],rax
       mov       [rbp+10],rcx
       lea       rcx,[rbp-80]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rdx,rsp
       mov       [rbp-68],rdx
       mov       rdx,rbp
       mov       [rbp-58],rdx
M00_L00:
       lea       rdx,[rbp-3C]
       mov       [rbp-48],rdx
       lea       rdx,[rbp-3C]
       mov       r8d,4
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89AE32E8
       mov       [rbp-70],rax
       lea       rax,[M00_L01]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFD83793670
       call      rax
M00_L01:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M00_L02
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M00_L02:
       mov       rcx,[rbp-78]
       mov       [rsi+8],rcx
       test      eax,eax
       jne       short M00_L03
       xor       eax,eax
       mov       [rbp-48],rax
       mov       [rbp-48],rax
       mov       ecx,[rbp-3C]
       and       ecx,1
       cmp       ecx,1
       ja        short M00_L00
       cmp       ecx,1
       sete      cl
       movzx     ecx,cl
       mov       rbx,[rbp+10]
       mov       rax,[rbx+90]
       mov       [rax+4C],cl
       add       rsp,68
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
       mov       ecx,eax
       call      qword ptr [7FFC89D85140]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 250
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateCharacter()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-3C],eax
       mov       [rbp-48],rax
       mov       [rbp+10],rcx
       lea       rcx,[rbp-80]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rdx,rsp
       mov       [rbp-68],rdx
       mov       rdx,rbp
       mov       [rbp-58],rdx
M00_L00:
       lea       rdx,[rbp-3C]
       mov       [rbp-48],rdx
       lea       rdx,[rbp-3C]
       mov       r8d,4
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89AF32E8
       mov       [rbp-70],rax
       lea       rax,[M00_L01]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFD83793670
       call      rax
M00_L01:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M00_L02
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M00_L02:
       mov       rcx,[rbp-78]
       mov       [rsi+8],rcx
       test      eax,eax
       jne       short M00_L03
       xor       eax,eax
       mov       [rbp-48],rax
       mov       [rbp-48],rax
       mov       ecx,[rbp-3C]
       and       ecx,1F
       cmp       ecx,19
       ja        short M00_L00
       add       ecx,61
       cmp       ecx,0FFFF
       ja        short M00_L04
       mov       rbx,[rbp+10]
       mov       rax,[rbx+90]
       mov       [rax+48],cx
       add       rsp,68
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
       mov       ecx,eax
       call      qword ptr [7FFC89CFF300]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M00_L04:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 259
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateCompanyName()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,198
       vzeroupper
       lea       rbp,[rsp+1D0]
       xor       eax,eax
       mov       [rbp-178],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-170],xmm4
       mov       rax,0FFFFFFFFFFFFFEE0
M00_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M00_L00
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       lea       rcx,[rbp-158]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rcx,rsp
       mov       [rbp-140],rcx
       mov       rcx,rbp
       mov       [rbp-130],rcx
       mov       rcx,offset MT_System.String[]
       mov       [rbp-120],rcx
       lea       rcx,[rbp-120]
       mov       dword ptr [rcx+8],0A
       lea       rdi,[rbp-120]
       mov       rcx,24985B90C38
       mov       [rdi+10],rcx
       mov       rcx,24985B90C58
       mov       [rdi+18],rcx
       mov       rcx,24985B90C78
       mov       [rdi+20],rcx
       mov       rcx,24985B90C98
       mov       [rdi+28],rcx
       mov       rcx,24985B90CB8
       mov       [rdi+30],rcx
       mov       rcx,24985B90CD8
       mov       [rdi+38],rcx
       mov       rcx,24985B90D00
       mov       [rdi+40],rcx
       mov       rcx,24985B90D30
       mov       [rdi+48],rcx
       mov       rcx,24985B90D58
       mov       [rdi+50],rcx
       mov       rcx,24985B90D88
       mov       [rdi+58],rcx
       mov       byte ptr [rbp-68],1
       mov       dword ptr [rbp-64],1
       mov       byte ptr [rbp-68],1
       mov       dword ptr [rbp-64],1
       mov       ecx,5
       mov       edx,0C
       call      qword ptr [7FFC89CF4630]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       mov       r14d,eax
       mov       byte ptr [rbp-70],1
       mov       dword ptr [rbp-6C],1
       test      r14d,r14d
       setg      cl
       movzx     ecx,cl
       test      ecx,ecx
       je        near ptr M00_L14
M00_L01:
       mov       rcx,208F0C01390
       mov       r15,[rcx]
       test      r15,r15
       je        near ptr M00_L17
M00_L02:
       test      r14d,r14d
       jle       near ptr M00_L18
       movsxd    rdx,r14d
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       r13,rax
       mov       [rbp-180],r13
       cmp       [r13],r13b
       lea       r12,[r13+0C]
       mov       [rbp-198],r12
       mov       rdx,offset DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateWord>b__83_0(System.Span`1<Char>, System.ValueTuple`2<Char,Char>)
       cmp       [r15+18],rdx
       jne       near ptr M00_L21
       imul      r8d,r14d,2
       jo        near ptr M00_L41
       test      r8d,r8d
       jle       near ptr M00_L05
       mov       rdx,r12
       mov       [rbp-78],rdx
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89AD32E8
       mov       [rbp-148],rax
       lea       rax,[M00_L03]
       mov       [rbp-138],rax
       lea       rax,[rbp-158]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFD83793670
       call      rax
M00_L03:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M00_L04
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M00_L04:
       mov       rcx,[rbp-150]
       mov       [rsi+8],rcx
       test      eax,eax
       jne       near ptr M00_L20
       xor       eax,eax
       mov       [rbp-78],rax
       mov       r12,[rbp-198]
M00_L05:
       xor       ecx,ecx
       mov       [rbp-78],rcx
       xor       r15d,r15d
M00_L06:
       lea       rsi,[r12+r15]
       movzx     eax,word ptr [rsi]
       cmp       eax,0FFF0
       jge       near ptr M00_L13
       mov       ecx,eax
       imul      rcx,4EC4EC4F
       shr       rcx,23
       imul      ecx,1A
       sub       eax,ecx
M00_L07:
       add       eax,61
       jo        near ptr M00_L41
       cmp       eax,0FFFF
       ja        near ptr M00_L41
       mov       edx,eax
       mov       [rsi],dx
       add       r15,2
       dec       r14d
       jne       short M00_L06
M00_L08:
       mov       r13,[rbp-180]
M00_L09:
       xor       ecx,ecx
       mov       [rbp-60],rcx
       mov       rcx,208F0C00C88
       mov       rsi,[rcx]
       mov       rcx,208F0C00C90
       mov       r14,[rcx]
       mov       rcx,gs:[58]
       mov       rcx,[rcx+40]
       cmp       dword ptr [rcx+238],3
       jle       near ptr M00_L22
       mov       rcx,[rcx+240]
       mov       rax,[rcx+18]
       test      rax,rax
       je        near ptr M00_L22
M00_L10:
       mov       rcx,[rax+10]
       test      rcx,rcx
       je        near ptr M00_L24
       mov       eax,[rcx+8]
       cmp       eax,4
       jle       near ptr M00_L24
       mov       r15,[rcx+50]
       test      r15,r15
       je        near ptr M00_L24
       xor       eax,eax
       mov       [rcx+50],rax
       cmp       byte ptr [r14+9D],0
       jne       near ptr M00_L23
M00_L11:
       mov       [rbp-58],r15
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-98],xmm0
       lea       rcx,[rbp-98]
       mov       rdx,r15
       call      qword ptr [7FFC89D77468]; System.Span`1[[System.Char, System.Private.CoreLib]]..ctor(Char[])
       vmovdqu   xmm0,xmmword ptr [rbp-98]
       vmovdqu   xmmword ptr [rbp-48],xmm0
       xor       ecx,ecx
       mov       [rbp-50],ecx
       mov       byte ptr [rbp-4C],0
       mov       esi,[r13+8]
       test      esi,esi
       je        near ptr M00_L40
       movzx     ecx,word ptr [r13+0C]
       call      qword ptr [7FFC89D77480]; System.Globalization.TextInfo.ToUpperInvariant(Char)
       mov       edx,eax
       lea       rcx,[rbp-60]
       call      qword ptr [7FFC89CF6970]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.Char, System.Private.CoreLib]](Char)
       test      esi,esi
       je        near ptr M00_L38
       add       r13,0E
       dec       esi
       mov       [rbp-0A8],r13
       mov       [rbp-0A0],esi
       lea       rcx,[rbp-48]
       lea       rdx,[rbp-0B8]
       mov       r8d,[rbp-50]
       call      qword ptr [7FFC89ACD320]; System.Span`1[[System.Char, System.Private.CoreLib]].Slice(Int32)
       lea       rcx,[rbp-0A8]
       lea       rdx,[rbp-0B8]
       call      qword ptr [7FFC89D77498]; System.ReadOnlySpan`1[[System.Char, System.Private.CoreLib]].TryCopyTo(System.Span`1<Char>)
       test      eax,eax
       je        near ptr M00_L39
       mov       edx,[rbp-50]
       add       edx,[rbp-0A0]
       mov       [rbp-50],edx
M00_L12:
       lea       rcx,[rbp-60]
       mov       rdx,24985B87C88
       call      qword ptr [7FFC898A4E88]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendLiteral(System.String)
       mov       edx,0A
       xor       ecx,ecx
       call      qword ptr [7FFC89CF4630]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       cmp       eax,0A
       jae       near ptr M00_L40
       mov       edx,eax
       mov       rdx,[rdi+rdx*8+10]
       lea       rcx,[rbp-60]
       call      qword ptr [7FFC898AE520]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted(System.String)
       lea       rcx,[rbp-60]
       call      qword ptr [7FFC898A4EA0]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.ToStringAndClear()
       mov       [rbp-0C0],rax
       mov       rbx,[rbp+10]
       mov       rcx,[rbx+90]
       lea       r8,[rbp-0C0]
       mov       rdx,7FFC89D651F8
       cmp       [rcx],ecx
       call      qword ptr [7FFC89CFED48]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,198
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L13:
       xor       ecx,ecx
       mov       edx,1A
       call      qword ptr [7FFC89CF4630]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       jmp       near ptr M00_L07
M00_L14:
       movzx     ecx,byte ptr [rbp-70]
       test      cl,cl
       je        short M00_L15
       lea       rcx,[rbp-70]
       call      qword ptr [7FFC89C5FF48]
       mov       r14d,eax
       jmp       near ptr M00_L01
M00_L15:
       call      qword ptr [7FFC89C5FF60]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L16
       call      qword ptr [7FFC89D77210]
       mov       rbx,rax
M00_L16:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,24985B82288
       call      qword ptr [7FFC898ADB60]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L17:
       mov       rcx,offset MT_System.Buffers.SpanAction<System.Char, System.ValueTuple<System.Char, System.Char>>
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       rdx,208F0C01378
       mov       rdx,[rdx]
       mov       rcx,r15
       mov       r8,offset DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateWord>b__83_0(System.Span`1<Char>, System.ValueTuple`2<Char,Char>)
       call      qword ptr [7FFC89686BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,208F0C01390
       mov       rdx,r15
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L02
M00_L18:
       test      r14d,r14d
       jne       short M00_L19
       mov       r13,24985B80008
       jmp       near ptr M00_L09
M00_L19:
       mov       ecx,28
       call      qword ptr [7FFC898A78D0]
       int       3
M00_L20:
       mov       ecx,eax
       call      qword ptr [7FFC89D75650]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M00_L21:
       mov       [rbp-168],r12
       mov       [rbp-160],r14d
       lea       rdx,[rbp-168]
       mov       r8d,7A0061
       mov       rcx,[r15+8]
       call      qword ptr [r15+18]
       jmp       near ptr M00_L08
M00_L22:
       mov       ecx,3
       call      qword ptr [7FFC89D75770]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       near ptr M00_L10
M00_L23:
       mov       rcx,r15
       call      qword ptr [7FFC89ACD890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r12d,eax
       mov       eax,[r15+8]
       mov       [rbp-80],eax
       mov       rcx,rsi
       call      qword ptr [7FFC89ACD890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       dword ptr [rsp+20],4
       mov       edx,r12d
       mov       r8d,[rbp-80]
       mov       rcx,r14
       call      qword ptr [7FFC89D75E18]
       jmp       near ptr M00_L11
M00_L24:
       mov       rcx,[rsi+10]
       cmp       dword ptr [rcx+8],4
       jle       near ptr M00_L36
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        near ptr M00_L35
       mov       r15,[rcx+8]
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      qword ptr [7FFC89685740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       cmp       byte ptr [7FFC895CB184],0
       je        short M00_L25
       call      qword ptr [7FFC89D75E30]
       mov       r12d,eax
       jmp       short M00_L27
M00_L25:
       mov       ecx,9
       call      qword ptr [7FFC89D75E48]
       mov       r12d,[rax+10]
       mov       ecx,9
       call      qword ptr [7FFC89D75E48]
       lea       ecx,[r12-1]
       mov       [rax+10],ecx
       movzx     eax,r12w
       test      eax,eax
       jne       short M00_L26
       call      qword ptr [7FFC89D75E60]
       mov       r12d,eax
       jmp       short M00_L27
M00_L26:
       sar       r12d,10
M00_L27:
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      qword ptr [7FFC89685740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       eax,r12d
       xor       edx,edx
       div       dword ptr [7FFC895CB178]
       mov       r12d,edx
       xor       eax,eax
       jmp       near ptr M00_L31
M00_L28:
       cmp       r12d,[r15+8]
       jae       near ptr M00_L40
       mov       ecx,r12d
       mov       rdx,[r15+rcx*8+10]
       mov       [rbp-190],rdx
       cmp       [rdx],dl
       xor       r8d,r8d
       mov       [rbp-188],r8
       mov       rcx,rdx
       call      qword ptr [7FFC89BDE448]; System.Threading.Monitor.Enter(System.Object)
       mov       rdx,[rbp-190]
       mov       rcx,[rdx+8]
       mov       eax,[rdx+10]
       dec       eax
       cmp       [rcx+8],eax
       jbe       short M00_L29
       mov       r8d,eax
       mov       r8,[rcx+r8*8+10]
       mov       [rbp-188],r8
       mov       r10d,eax
       xor       r9d,r9d
       mov       [rcx+r10*8+10],r9
       mov       [rdx+10],eax
M00_L29:
       mov       rcx,rdx
       call      qword ptr [7FFC89686820]; System.Threading.Monitor.Exit(System.Object)
       mov       rcx,[rbp-188]
       test      rcx,rcx
       jne       short M00_L32
       inc       r12d
       cmp       [r15+8],r12d
       jne       short M00_L30
       xor       r12d,r12d
M00_L30:
       mov       eax,[rbp-84]
       inc       eax
M00_L31:
       mov       [rbp-84],eax
       cmp       [r15+8],eax
       jg        near ptr M00_L28
       jmp       short M00_L33
M00_L32:
       mov       r15,rcx
       jmp       short M00_L34
M00_L33:
       xor       r15d,r15d
M00_L34:
       test      r15,r15
       je        short M00_L35
       cmp       byte ptr [r14+9D],0
       je        near ptr M00_L11
       mov       rcx,r15
       call      qword ptr [7FFC89ACD890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r12d,eax
       mov       eax,[r15+8]
       mov       [rbp-7C],eax
       mov       rcx,rsi
       call      qword ptr [7FFC89ACD890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       dword ptr [rsp+20],4
       mov       edx,r12d
       mov       r8d,[rbp-7C]
       mov       rcx,r14
       call      qword ptr [7FFC89D75E18]
       jmp       near ptr M00_L11
M00_L35:
       mov       edx,100
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r15,rax
       cmp       byte ptr [r14+9D],0
       je        near ptr M00_L11
       jmp       short M00_L37
M00_L36:
       mov       ecx,100
       mov       rdx,24985B86F28
       call      qword ptr [7FFC898ADB30]; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
       jmp       short M00_L35
M00_L37:
       mov       rcx,r15
       call      qword ptr [7FFC89ACD890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r12d,eax
       mov       rcx,rsi
       call      qword ptr [7FFC89ACD890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       edx,r12d
       mov       r8d,100
       mov       rcx,r14
       call      qword ptr [7FFC89D75E18]
       mov       rcx,rsi
       call      qword ptr [7FFC89ACD890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       rcx,[rsi+10]
       mov       edx,1
       mov       r8d,2
       cmp       dword ptr [rcx+8],4
       cmovg     edx,r8d
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       [rsp+28],edx
       mov       rcx,r14
       mov       edx,r12d
       mov       r8d,100
       call      qword ptr [7FFC89D75E78]
       jmp       near ptr M00_L11
M00_L38:
       mov       ecx,21
       call      qword ptr [7FFC898A78D0]
       int       3
M00_L39:
       vmovdqu   xmm0,xmmword ptr [rbp-0A8]
       vmovdqu   xmmword ptr [rbp-178],xmm0
       lea       rdx,[rbp-178]
       lea       rcx,[rbp-60]
       call      qword ptr [7FFC89D762C8]
       jmp       near ptr M00_L12
M00_L40:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L41:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 2145
```
```assembly
; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-48],rax
       mov       ebx,ecx
       mov       esi,edx
       lea       rcx,[rbp-80]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rdx,rsp
       mov       [rbp-68],rdx
       mov       rdx,rbp
       mov       [rbp-58],rdx
       cmp       ebx,esi
       jge       near ptr M01_L04
       sub       esi,ebx
       dec       esi
       je        near ptr M01_L05
       mov       r14d,esi
       shr       r14d,1
       or        r14d,esi
       mov       edx,r14d
       shr       edx,2
       or        r14d,edx
       mov       edx,r14d
       shr       edx,4
       or        r14d,edx
       mov       edx,r14d
       shr       edx,8
       or        r14d,edx
       mov       edx,r14d
       shr       edx,10
       or        r14d,edx
       xor       edx,edx
       mov       [rbp-3C],edx
M01_L00:
       lea       rdx,[rbp-3C]
       mov       [rbp-48],rdx
       lea       rdx,[rbp-3C]
       mov       r8d,4
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89AD32E8
       mov       [rbp-70],rax
       lea       rax,[M01_L01]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFD83793670
       call      rax
M01_L01:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M01_L02
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M01_L02:
       mov       rcx,[rbp-78]
       mov       [rdi+8],rcx
       test      eax,eax
       jne       short M01_L06
       xor       eax,eax
       mov       [rbp-48],rax
       mov       [rbp-48],rax
       mov       eax,r14d
       and       eax,[rbp-3C]
       cmp       eax,esi
       ja        short M01_L00
       add       eax,ebx
M01_L03:
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L04:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFC89D76220]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC89A14498]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M01_L05:
       mov       eax,ebx
       jmp       short M01_L03
M01_L06:
       mov       ecx,eax
       call      qword ptr [7FFC89D75650]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 342
```
```assembly
; DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateWord>b__83_0(System.Span`1<Char>, System.ValueTuple`2<Char,Char>)
; 			FillWordChars(destination, bounds.minCharacter, bounds.maxCharacter));
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,78
       vzeroupper
       lea       rbp,[rsp+0B0]
       xor       eax,eax
       mov       [rbp-88],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       mov       [rbp-40],rax
       mov       [rbp+20],r8d
       mov       rsi,rdx
       mov       ebx,r8d
       movzx     ebx,bx
       lea       rcx,[rbp-78]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rdx,rsp
       mov       [rbp-60],rdx
       mov       rdx,rbp
       mov       [rbp-50],rdx
       mov       r14,[rsi]
       mov       esi,[rsi+8]
       movzx     r8d,word ptr [rbp+22]
       cmp       ebx,r8d
       je        near ptr M02_L07
       cmp       ebx,61
       jne       near ptr M02_L09
       cmp       r8d,7A
       jne       near ptr M02_L09
       imul      r8d,esi,2
       jo        near ptr M02_L17
       test      r8d,r8d
       jle       short M02_L02
       mov       [rbp-90],r14
       mov       rdx,r14
       mov       [rbp-40],rdx
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89AD32E8
       mov       [rbp-68],rax
       lea       rax,[M02_L00]
       mov       [rbp-58],rax
       lea       rax,[rbp-78]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFD83793670
       call      rax
M02_L00:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M02_L01
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M02_L01:
       mov       rcx,[rbp-70]
       mov       [rdi+8],rcx
       test      eax,eax
       jne       near ptr M02_L08
       xor       eax,eax
       mov       [rbp-40],rax
       mov       r14,[rbp-90]
M02_L02:
       xor       ecx,ecx
       mov       [rbp-40],rcx
       test      esi,esi
       jle       short M02_L05
       xor       ebx,ebx
M02_L03:
       lea       rdi,[r14+rbx]
       movzx     eax,word ptr [rdi]
       cmp       eax,0FFF0
       jge       short M02_L06
       mov       ecx,eax
       imul      rcx,4EC4EC4F
       shr       rcx,23
       imul      ecx,1A
       sub       eax,ecx
M02_L04:
       add       eax,61
       jo        near ptr M02_L17
       cmp       eax,0FFFF
       ja        near ptr M02_L17
       mov       [rdi],ax
       add       rbx,2
       dec       esi
       jne       short M02_L03
M02_L05:
       add       rsp,78
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M02_L06:
       xor       ecx,ecx
       mov       edx,1A
       call      qword ptr [7FFC89CF4630]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       jmp       short M02_L04
M02_L07:
       mov       edx,esi
       mov       rcx,r14
       call      qword ptr [7FFC89ACC1B0]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       jmp       short M02_L05
M02_L08:
       mov       ecx,eax
       call      qword ptr [7FFC89D75650]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M02_L09:
       sub       r8d,ebx
       jo        near ptr M02_L17
       mov       edi,r8d
       add       edi,1
       jo        near ptr M02_L17
       cmp       edi,10000
       jne       short M02_L10
       imul      ecx,esi,2
       jo        near ptr M02_L17
       mov       [rbp-88],r14
       mov       [rbp-80],ecx
       lea       rcx,[rbp-88]
       call      qword ptr [7FFC89AC5050]; System.Security.Cryptography.RandomNumberGeneratorImplementation.FillSpan(System.Span`1<Byte>)
       jmp       short M02_L05
M02_L10:
       mov       eax,10000
       xor       edx,edx
       idiv      edi
       mov       r15d,10000
       sub       r15d,edx
       jo        near ptr M02_L17
       test      esi,esi
       je        near ptr M02_L05
M02_L11:
       imul      ecx,esi,2
       jo        near ptr M02_L17
       mov       [rbp-88],r14
       mov       [rbp-80],ecx
       lea       rcx,[rbp-88]
       call      qword ptr [7FFC89AC5050]; System.Security.Cryptography.RandomNumberGeneratorImplementation.FillSpan(System.Span`1<Byte>)
       xor       ecx,ecx
       mov       r8,r14
       mov       r10d,esi
       xor       r9d,r9d
       cmp       r9d,esi
       jge       short M02_L14
M02_L12:
       mov       eax,r9d
       movzx     eax,word ptr [r14+rax*2]
       cmp       eax,r15d
       jge       short M02_L13
       mov       edx,ecx
       add       edx,1
       jo        short M02_L17
       mov       r11d,edx
       cmp       ecx,r10d
       jae       short M02_L16
       mov       ecx,ecx
       cdq
       idiv      edi
       add       edx,ebx
       jo        short M02_L17
       cmp       edx,0FFFF
       ja        short M02_L17
       mov       eax,edx
       mov       [r8+rcx*2],ax
       mov       ecx,r11d
M02_L13:
       inc       r9d
       cmp       r9d,esi
       jl        short M02_L12
M02_L14:
       cmp       ecx,esi
       ja        short M02_L15
       mov       eax,ecx
       lea       r14,[r14+rax*2]
       sub       esi,ecx
       jne       short M02_L11
       jmp       near ptr M02_L05
M02_L15:
       call      qword ptr [7FFC897F7198]
       int       3
M02_L16:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M02_L17:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 647
```
```assembly
; System.Span`1[[System.Char, System.Private.CoreLib]]..ctor(Char[])
       test      rdx,rdx
       je        short M03_L01
       lea       rax,[rdx+10]
       mov       [rcx],rax
       mov       eax,[rdx+8]
       mov       [rcx+8],eax
M03_L00:
       ret
M03_L01:
       xor       eax,eax
       mov       [rcx],rax
       mov       [rcx+8],rax
       jmp       short M03_L00
; Total bytes of code 30
```
```assembly
; System.Globalization.TextInfo.ToUpperInvariant(Char)
       movzx     eax,cx
       cmp       eax,7F
       jg        short M04_L00
       lea       ecx,[rax-61]
       mov       edx,eax
       and       edx,5F
       cmp       ecx,19
       cmovbe    eax,edx
       ret
M04_L00:
       mov       rcx,208F0C02108
       mov       rcx,[rcx]
       mov       edx,eax
       mov       r8d,1
       jmp       qword ptr [7FFC89D76268]
; Total bytes of code 50
```
```assembly
; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.Char, System.Private.CoreLib]](Char)
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       esi,edx
       cmp       byte ptr [rbx+14],0
       jne       short M05_L01
M05_L00:
       movzx     edi,si
       lea       rcx,[rbx+18]
       mov       eax,[rbx+10]
       mov       edx,[rcx+8]
       cmp       eax,edx
       ja        short M05_L03
       mov       rcx,[rcx]
       mov       r8d,eax
       lea       rbp,[rcx+r8*2]
       sub       edx,eax
       je        short M05_L02
       mov       [rbp],di
       inc       dword ptr [rbx+10]
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M05_L01:
       movzx     edx,si
       mov       rcx,rbx
       xor       r8d,r8d
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       jmp       qword ptr [7FFC89D76280]
M05_L02:
       mov       rcx,rbx
       call      qword ptr [7FFC89CF70F0]
       jmp       short M05_L00
M05_L03:
       call      qword ptr [7FFC897F7198]
       int       3
; Total bytes of code 107
```
```assembly
; System.Span`1[[System.Char, System.Private.CoreLib]].Slice(Int32)
       sub       rsp,28
       mov       eax,[rcx+8]
       cmp       r8d,eax
       ja        short M06_L00
       mov       rcx,[rcx]
       mov       r10d,r8d
       lea       rcx,[rcx+r10*2]
       sub       eax,r8d
       mov       [rdx],rcx
       mov       [rdx+8],eax
       mov       rax,rdx
       add       rsp,28
       ret
M06_L00:
       call      qword ptr [7FFC897F7198]
       int       3
; Total bytes of code 46
```
```assembly
; System.ReadOnlySpan`1[[System.Char, System.Private.CoreLib]].TryCopyTo(System.Span`1<Char>)
       sub       rsp,28
       mov       rax,rdx
       xor       r10d,r10d
       mov       r8d,[rcx+8]
       cmp       r8d,[rax+8]
       ja        short M07_L00
       add       r8,r8
       mov       rdx,[rcx]
       mov       rcx,[rax]
       call      qword ptr [7FFC89685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       r10d,1
M07_L00:
       mov       eax,r10d
       add       rsp,28
       ret
; Total bytes of code 49
```
```assembly
; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendLiteral(System.String)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       lea       r8,[rbx+18]
       mov       ecx,[rbx+10]
       mov       eax,[r8+8]
       cmp       ecx,eax
       ja        short M08_L00
       mov       r8,[r8]
       mov       r10d,ecx
       lea       r10,[r8+r10*2]
       sub       eax,ecx
       mov       esi,[rdx+8]
       cmp       esi,eax
       ja        short M08_L01
       mov       r8d,esi
       add       r8,r8
       add       rdx,0C
       mov       rcx,r10
       call      qword ptr [7FFC89685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       add       [rbx+10],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M08_L00:
       call      qword ptr [7FFC897F7198]
       int       3
M08_L01:
       mov       rcx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFC89CFC750]
; Total bytes of code 94
```
```assembly
; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted(System.String)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       cmp       byte ptr [rbx+14],0
       jne       short M09_L01
       test      rdx,rdx
       je        short M09_L01
       lea       r8,[rbx+18]
       mov       ecx,[rbx+10]
       mov       eax,[r8+8]
       cmp       ecx,eax
       ja        short M09_L00
       mov       r8,[r8]
       mov       r10d,ecx
       lea       r10,[r8+r10*2]
       sub       eax,ecx
       mov       esi,[rdx+8]
       cmp       esi,eax
       ja        short M09_L01
       mov       r8d,esi
       add       r8,r8
       add       rdx,0C
       mov       rcx,r10
       call      qword ptr [7FFC89685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       add       [rbx+10],esi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M09_L00:
       call      qword ptr [7FFC897F7198]
       int       3
M09_L01:
       mov       rcx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFC89D75D10]
; Total bytes of code 105
```
```assembly
; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.ToStringAndClear()
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+20],rax
       mov       rbx,rcx
       lea       rsi,[rbx+18]
       mov       rcx,rsi
       mov       eax,[rbx+10]
       cmp       eax,[rcx+8]
       ja        short M10_L01
       mov       rcx,[rcx]
       mov       [rsp+20],rcx
       mov       [rsp+28],eax
       lea       rcx,[rsp+20]
       call      System.String.Ctor(System.ReadOnlySpan`1<Char>)
       mov       rdi,rax
       mov       rdx,[rbx+8]
       xor       ecx,ecx
       mov       [rbx+8],rcx
       mov       [rsi],rcx
       mov       [rsi+8],rcx
       mov       [rbx+10],ecx
       test      rdx,rdx
       je        short M10_L00
       mov       rcx,208F0C00C88
       mov       rcx,[rcx]
       xor       r8d,r8d
       call      qword ptr [7FFC8994FB50]; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
M10_L00:
       mov       rax,rdi
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M10_L01:
       call      qword ptr [7FFC897F7198]
       int       3
; Total bytes of code 122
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
       call      qword ptr [7FFC89D758C0]
       int       3
; Total bytes of code 44
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       push      rbx
       sub       rsp,20
       mov       ebx,ecx
       call      qword ptr [7FFC82DA1D20]; Precode of System.Threading.Thread.GetThreadStaticsBase()
       mov       ecx,ebx
       and       ecx,0FFFFFF
       mov       edx,ecx
       mov       r8d,ebx
       sar       r8d,18
       jne       short M13_L01
       cmp       [rax],ecx
       jle       short M13_L03
       mov       rax,[rax+8]
       cmp       [rax],al
       add       edx,0FFFFFFFE
       movsxd    rcx,edx
       mov       rax,[rax+rcx*8+10]
       test      rax,rax
       je        short M13_L03
M13_L00:
       add       rsp,20
       pop       rbx
       ret
M13_L01:
       mov       ecx,ebx
       sar       ecx,18
       cmp       ecx,2
       jne       short M13_L02
       movsxd    rcx,edx
       add       rax,rcx
       jmp       short M13_L00
M13_L02:
       cmp       [rax+4],edx
       jle       short M13_L03
       mov       rcx,[rax+10]
       movsxd    rax,edx
       mov       rcx,[rcx+rax*8]
       test      rcx,rcx
       je        short M13_L03
       mov       rax,[rcx]
       test      rax,rax
       je        short M13_L03
       jmp       short M13_L00
M13_L03:
       mov       ecx,ebx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
; Total bytes of code 130
```
```assembly
; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rcx,rbx
       call      qword ptr [7FFC82DA4DD0]
       test      eax,eax
       je        short M14_L00
       add       rsp,20
       pop       rbx
       ret
M14_L00:
       mov       rcx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
; Total bytes of code 45
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-10]
       mov       rdx,rax
       test      dl,1
       jne       short M15_L00
       ret
M15_L00:
       jmp       qword ptr [7FFC898AE2B0]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; System.Threading.Monitor.Enter(System.Object)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       test      rbx,rbx
       je        short M16_L01
       mov       rcx,rbx
       call      qword ptr [7FFC82DA1BE0]
       test      eax,eax
       je        short M16_L00
       add       rsp,20
       pop       rbx
       ret
M16_L00:
       mov       rcx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
M16_L01:
       xor       ecx,ecx
       call      qword ptr [7FFC82D9C210]
       int       3
; Total bytes of code 59
```
```assembly
; System.Threading.Monitor.Exit(System.Object)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       test      rbx,rbx
       je        short M17_L00
       mov       rcx,rbx
       call      00007FFCE933DAD0
       test      eax,eax
       jne       short M17_L01
       add       rsp,20
       pop       rbx
       ret
M17_L00:
       xor       ecx,ecx
       call      qword ptr [7FFC89D75458]
       int       3
M17_L01:
       mov       ecx,eax
       mov       rdx,rbx
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFC89D75578]
; Total bytes of code 56
```
```assembly
; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
       sub       rsp,28
       test      ecx,ecx
       jl        short M18_L00
       add       rsp,28
       ret
M18_L00:
       call      qword ptr [7FFC82DB1910]
       int       3
; Total bytes of code 20
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateCoordinate()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0A8
       vzeroupper
       lea       rbp,[rsp+0E0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       mov       rax,0D666AA31D2C7
       mov       [rbp-40],rax
       mov       rbx,rcx
       lea       rcx,[rbp-0A8]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rdx,rsp
       mov       [rbp-90],rdx
       mov       rdx,rbp
       mov       [rbp-80],rdx
       mov       [rbp-0B8],rbx
       lea       rdi,[rbp-50]
       mov       [rbp-0B0],rdi
       mov       [rbp-60],rdi
       mov       rdx,rdi
       xor       ecx,ecx
       mov       r8d,0C
       mov       r9d,2
       mov       rax,7FFC89B132E8
       mov       [rbp-98],rax
       lea       rax,[M00_L00]
       mov       [rbp-88],rax
       lea       rax,[rbp-0A8]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFD83793670
       call      rax
M00_L00:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M00_L01
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M00_L01:
       mov       rcx,[rbp-0A0]
       mov       [rsi+8],rcx
       test      eax,eax
       jne       near ptr M00_L05
       xor       ecx,ecx
       mov       [rbp-60],rcx
       mov       rcx,26C6686B838
       mov       rax,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Coordinate
       mov       eax,[rax]
       and       eax,0C0000
       cmp       eax,40000
       sete      al
       movzx     eax,al
       test      eax,eax
       jne       short M00_L04
       call      qword ptr [7FFC896C7BE8]; System.RuntimeType.CreateInstanceOfT()
M00_L02:
       xor       ecx,ecx
       mov       [rbp-68],rcx
       mov       rdi,[rbp-0B0]
       mov       ecx,[rdi]
       mov       [rax+8],ecx
       mov       ecx,[rdi+4]
       mov       [rax+0C],ecx
       mov       ecx,[rdi+8]
       mov       [rax+10],ecx
       mov       [rbp-70],rax
       mov       rbx,[rbp-0B8]
       mov       rbx,[rbx+90]
       mov       rdx,[rbp-70]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rbx+8],rcx
       mov       r8,0D666AA31D2C7
       cmp       [rbp-40],r8
       je        short M00_L03
       call      CORINFO_HELP_FAIL_FAST
M00_L03:
       nop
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
M00_L04:
       xor       edx,edx
       mov       [rbp-68],rdx
       lea       rdx,[rbp-68]
       call      qword ptr [7FFC89DB5E00]
       mov       rax,[rbp-68]
       jmp       near ptr M00_L02
M00_L05:
       mov       ecx,eax
       call      qword ptr [7FFC89DB5608]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 433
```
```assembly
; System.RuntimeType.CreateInstanceOfT()
       push      rbp
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,28
       lea       rbp,[rsp+40]
       mov       rbx,rcx
       mov       rcx,[rbx+10]
       test      rcx,rcx
       je        short M01_L00
       mov       rsi,[rcx]
       test      rsi,rsi
       jne       short M01_L03
M01_L00:
       mov       rcx,rbx
       call      qword ptr [7FFC896C7C48]; System.RuntimeType.InitializeCache()
M01_L01:
       mov       rdx,[rax+80]
       test      rdx,rdx
       je        short M01_L05
       mov       rcx,[rdx]
       mov       rax,offset MT_System.RuntimeType+ActivatorCache
       cmp       rcx,rax
       jne       short M01_L04
       mov       rsi,rdx
M01_L02:
       cmp       byte ptr [rsi+28],0
       je        short M01_L06
       mov       rax,[rsi+8]
       mov       rcx,[rsi+10]
       call      rax
       mov       rdi,rax
       mov       rax,[rsi+18]
       mov       rcx,rdi
       call      rax
       nop
       mov       rax,rdi
       add       rsp,28
       pop       rbx
       pop       rsi
       pop       rdi
       pop       rbp
       ret
M01_L03:
       mov       rax,rsi
       jmp       short M01_L01
M01_L04:
       mov       rax,offset MT_System.RuntimeType+CompositeCacheEntry
       cmp       rcx,rax
       jne       short M01_L05
       mov       rsi,[rdx+8]
       test      rsi,rsi
       je        short M01_L05
       jmp       short M01_L02
M01_L05:
       mov       rdx,rbx
       mov       rcx,offset MT_System.RuntimeType+IGenericCacheEntry<System.RuntimeType+ActivatorCache>
       call      qword ptr [7FFC896CC510]; System.RuntimeType+IGenericCacheEntry`1[[System.__Canon, System.Private.CoreLib]].CreateAndCache(System.RuntimeType)
       mov       rsi,rax
       jmp       short M01_L02
M01_L06:
       mov       rcx,offset MT_System.MissingMethodException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFC89DB5E48]
       mov       rcx,rax
       mov       rdx,rbx
       call      qword ptr [7FFC89DB5E60]
       mov       rdx,rax
       mov       rcx,rsi
       call      qword ptr [7FFC89DB5E78]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
       sub       rsp,28
       mov       rdi,rcx
       mov       rcx,offset MT_System.Reflection.TargetInvocationException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,rbx
       mov       rdx,rdi
       call      qword ptr [7FFC89DB5E90]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 274
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateCurrencyAmount()
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0D0
       xor       eax,eax
       mov       [rsp+0C8],rax
       mov       rbx,rcx
       mov       byte ptr [rsp+0C8],1
       xor       ecx,ecx
       mov       [rsp+0CC],ecx
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rsp+0B8],xmm0
       mov       qword ptr [rsp+0C0],64
       mov       [rsp+0B8],ecx
       mov       esi,[rsp+0B8]
       mov       edi,[rsp+0BC]
       mov       rbp,[rsp+0C0]
       mov       dword ptr [rsp+0A8],20000
       mov       [rsp+0AC],ecx
       mov       qword ptr [rsp+0B0],1
       mov       [rsp+98],esi
       mov       [rsp+9C],edi
       mov       [rsp+0A0],rbp
       lea       rcx,[rsp+0A8]
       lea       rdx,[rsp+98]
       call      qword ptr [7FFC89D26478]; System.Decimal+DecCalc.VarDecMul(DecCalc ByRef, DecCalc ByRef)
       vmovups   xmm0,[rsp+0A8]
       vmovups   [rsp+88],xmm0
       mov       edx,[rsp+88]
       test      edx,0FF0000
       je        short M00_L00
       sar       edx,10
       movzx     edx,dl
       lea       rcx,[rsp+88]
       mov       r8d,2
       call      qword ptr [7FFC89D264A8]; System.Decimal+DecCalc.InternalRound(DecCalc ByRef, UInt32, System.MidpointRounding)
M00_L00:
       mov       ecx,[rsp+8C]
       mov       rdx,[rsp+90]
       shr       rdx,20
       or        ecx,edx
       jne       near ptr M00_L07
       mov       r14d,[rsp+90]
       mov       ecx,[rsp+88]
       test      ecx,ecx
       jge       short M00_L01
       neg       r14d
       test      r14d,r14d
       jle       short M00_L02
       jmp       near ptr M00_L07
M00_L01:
       test      r14d,r14d
       jl        near ptr M00_L07
M00_L02:
       mov       dword ptr [rsp+78],20000
       xor       ecx,ecx
       mov       [rsp+7C],ecx
       mov       qword ptr [rsp+80],0F4240
       mov       [rsp+68],esi
       mov       [rsp+6C],edi
       mov       [rsp+70],rbp
       lea       rcx,[rsp+78]
       lea       rdx,[rsp+68]
       call      qword ptr [7FFC89D26478]; System.Decimal+DecCalc.VarDecMul(DecCalc ByRef, DecCalc ByRef)
       vmovups   xmm0,[rsp+78]
       vmovups   [rsp+58],xmm0
       mov       edx,[rsp+58]
       test      edx,0FF0000
       je        short M00_L03
       sar       edx,10
       movzx     edx,dl
       lea       rcx,[rsp+58]
       mov       r8d,2
       call      qword ptr [7FFC89D264A8]; System.Decimal+DecCalc.InternalRound(DecCalc ByRef, UInt32, System.MidpointRounding)
M00_L03:
       mov       ecx,[rsp+5C]
       mov       rdx,[rsp+60]
       shr       rdx,20
       or        ecx,edx
       jne       near ptr M00_L08
       mov       ecx,[rsp+60]
       mov       edx,[rsp+58]
       test      edx,edx
       jge       short M00_L04
       neg       ecx
       test      ecx,ecx
       jle       short M00_L05
       jmp       near ptr M00_L08
M00_L04:
       test      ecx,ecx
       jl        near ptr M00_L08
M00_L05:
       mov       edx,r14d
       add       edx,1
       jo        near ptr M00_L10
       cmp       ecx,edx
       cmovge    edx,ecx
       mov       ecx,r14d
       call      qword ptr [7FFC89C9FF00]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       test      eax,eax
       jl        near ptr M00_L09
       xor       ecx,ecx
M00_L06:
       mov       edx,eax
       mov       [rsp+48],ecx
       xor       ecx,ecx
       mov       [rsp+4C],ecx
       mov       [rsp+50],rdx
       mov       [rsp+38],esi
       mov       [rsp+3C],edi
       mov       [rsp+40],rbp
       lea       rcx,[rsp+48]
       lea       rdx,[rsp+38]
       call      qword ptr [7FFC89D264C0]; System.Decimal+DecCalc.VarDecDiv(DecCalc ByRef, DecCalc ByRef)
       vmovups   xmm0,[rsp+48]
       vmovups   [rsp+28],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFC89D2E6E8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.Decimal, System.Private.CoreLib]](System.Decimal ByRef)
       nop
       add       rsp,0D0
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M00_L07:
       mov       rcx,offset MT_System.OverflowException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFC89DB5A40]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC89DB5A58]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M00_L08:
       mov       rcx,offset MT_System.OverflowException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFC89DB5A40]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC89DB5A58]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M00_L09:
       mov       ecx,80000000
       neg       eax
       jmp       near ptr M00_L06
M00_L10:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 689
```
```assembly
; System.Decimal+DecCalc.VarDecMul(DecCalc ByRef, DecCalc ByRef)
       push      rsi
       push      rbx
       sub       rsp,68
       mov       rbx,rcx
       mov       rsi,rdx
       mov       eax,[rbx]
       add       eax,[rsi]
       shr       eax,10
       movzx     r8d,al
       mov       eax,[rbx+4]
       or        eax,[rbx+0C]
       jne       near ptr M01_L08
       mov       eax,[rsi+4]
       or        eax,[rsi+0C]
       jne       near ptr M01_L06
       mov       ecx,[rbx+8]
       mov       r10d,[rsi+8]
       imul      rcx,r10
       cmp       r8d,1C
       jg        short M01_L03
M01_L00:
       mov       [rbx+8],rcx
M01_L01:
       mov       eax,[rsi]
       xor       eax,[rbx]
       and       eax,80000000
       mov       ecx,r8d
       shl       ecx,10
       or        eax,ecx
       mov       [rbx],eax
M01_L02:
       add       rsp,68
       pop       rbx
       pop       rsi
       ret
M01_L03:
       cmp       r8d,2F
       jg        near ptr M01_L18
       add       r8d,0FFFFFFE3
       mov       eax,r8d
       mov       rdx,7FFC82129570
       mov       r8,[rdx+rax*8]
       mov       rax,rcx
       xor       edx,edx
       div       r8
       mov       rdx,rax
       imul      rdx,r8
       sub       rcx,rdx
       mov       rdx,rax
       shr       r8,1
       cmp       rcx,r8
       jb        short M01_L05
       ja        short M01_L04
       test      al,1
       je        short M01_L05
M01_L04:
       lea       rdx,[rax+1]
M01_L05:
       mov       r8d,1C
       mov       rcx,rdx
       jmp       short M01_L00
M01_L06:
       mov       rdx,[rsi+8]
       mov       ecx,[rbx+8]
       lea       rax,[rsp+48]
       mulx      rdx,r10,rcx
       mov       [rax],r10
       mov       rcx,[rsp+48]
       mov       rax,rdx
       mov       [rsp+50],rcx
       cmp       dword ptr [rsi+4],0
       je        short M01_L09
       mov       eax,[rbx+8]
       mov       ecx,[rsi+4]
       imul      rax,rcx
       add       rax,rdx
       mov       rdx,rax
       shr       rdx,20
       je        short M01_L09
M01_L07:
       mov       [rsp+58],rax
       mov       edx,3
       jmp       near ptr M01_L15
M01_L08:
       mov       edx,[rsi+4]
       or        edx,[rsi+0C]
       jne       short M01_L11
       mov       rdx,[rbx+8]
       mov       eax,[rsi+8]
       lea       rcx,[rsp+40]
       mulx      rax,r10,rax
       mov       [rcx],r10
       mov       rdx,[rsp+40]
       mov       rcx,rax
       mov       [rsp+50],rdx
       cmp       dword ptr [rbx+4],0
       je        short M01_L10
       mov       ecx,[rsi+8]
       mov       edx,[rbx+4]
       imul      rcx,rdx
       add       rcx,rax
       mov       rdx,rcx
       shr       rdx,20
       mov       rax,rcx
       jne       short M01_L07
M01_L09:
       mov       [rsp+58],eax
       mov       edx,2
       jmp       near ptr M01_L14
M01_L10:
       mov       rax,rcx
       jmp       short M01_L09
M01_L11:
       mov       rdx,[rbx+8]
       mov       rax,[rsi+8]
       lea       rcx,[rsp+38]
       mulx      rax,r10,rax
       mov       [rcx],r10
       mov       rdx,[rsp+38]
       mov       rcx,rdx
       mov       [rsp+50],rcx
       mov       edx,[rbx+4]
       or        edx,[rsi+4]
       je        short M01_L12
       mov       r10d,[rbx+4]
       mov       r9d,[rsi+4]
       imul      r10,r9
       mov       rdx,[rbx+8]
       mov       ecx,[rsi+4]
       lea       r9,[rsp+30]
       mulx      rdx,r11,rcx
       mov       [r9],r11
       mov       rcx,[rsp+30]
       add       r10,rdx
       add       rax,rcx
       lea       rdx,[r10+1]
       cmp       rax,rcx
       cmovb     r10,rdx
       mov       rdx,[rsi+8]
       mov       ecx,[rbx+4]
       lea       r9,[rsp+28]
       mulx      rcx,r11,rcx
       mov       [r9],r11
       mov       rdx,[rsp+28]
       add       r10,rcx
       add       rax,rdx
       lea       rcx,[r10+1]
       cmp       rax,rdx
       cmovb     r10,rcx
       mov       [rsp+58],rax
       mov       [rsp+60],r10
       mov       edx,5
       jmp       short M01_L14
M01_L12:
       mov       [rsp+58],rax
       mov       edx,3
       jmp       short M01_L14
M01_L13:
       test      edx,edx
       je        short M01_L18
       dec       edx
M01_L14:
       lea       rcx,[rsp+50]
       mov       eax,edx
       cmp       dword ptr [rcx+rax*4],0
       je        short M01_L13
M01_L15:
       cmp       edx,2
       ja        short M01_L16
       cmp       r8d,1C
       jle       short M01_L17
M01_L16:
       lea       rcx,[rsp+50]
       call      qword ptr [7FFC89DB5A28]
       mov       r8d,eax
M01_L17:
       mov       rax,[rsp+50]
       mov       [rbx+8],rax
       mov       eax,[rsp+58]
       mov       [rbx+4],eax
       jmp       near ptr M01_L01
M01_L18:
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rbx],xmm0
       jmp       near ptr M01_L02
; Total bytes of code 587
```
```assembly
; System.Decimal+DecCalc.InternalRound(DecCalc ByRef, UInt32, System.MidpointRounding)
       push      rsi
       push      rbx
       push      rax
       mov       eax,edx
       mov       edx,eax
       shl       edx,10
       sub       [rcx],edx
       xor       r10d,r10d
       cmp       eax,9
       jae       short M02_L04
M02_L00:
       mov       r9d,eax
       mov       rax,7FFC82123700
       mov       r9d,[rax+r9*4]
       mov       ebx,[rcx+4]
       test      ebx,ebx
       jne       near ptr M02_L08
       mov       r11,[rcx+8]
       test      r11,r11
       je        short M02_L03
       mov       esi,r9d
       mov       rax,r11
       xor       edx,edx
       div       rsi
       mov       [rcx+8],rax
       imul      eax,esi
       sub       r11d,eax
M02_L01:
       cmp       r8d,2
       jne       near ptr M02_L10
M02_L02:
       add       rsp,8
       pop       rbx
       pop       rsi
       ret
M02_L03:
       cmp       r8d,2
       jle       short M02_L02
       xor       r11d,r11d
       jmp       short M02_L01
M02_L04:
       add       eax,0FFFFFFF7
       mov       r9d,[rcx+4]
       test      r9d,r9d
       jne       short M02_L05
       mov       r11,[rcx+8]
       mov       r9,44B82FA09B5A53
       mov       rdx,r11
       shr       rdx,9
       mulx      rdx,rdx,r9
       shr       rdx,0B
       mov       [rcx+8],rdx
       imul      edx,3B9ACA00
       sub       r11d,edx
       jmp       near ptr M02_L07
M02_L05:
       lea       r11,[rcx+4]
       mov       edx,r9d
       shr       edx,9
       imul      rdx,44B83
       shr       rdx,27
       imul      ebx,edx,3B9ACA00
       sub       r9d,ebx
       mov       [r11],edx
       mov       r11d,r9d
       mov       edx,[rcx+0C]
       mov       ebx,edx
       or        ebx,r11d
       je        short M02_L06
       mov       r11d,r9d
       shl       r11,20
       mov       [rsp+4],edx
       mov       r9d,edx
       or        r9,r11
       mov       r11,44B82FA09B5A53
       mov       rdx,r9
       shr       rdx,9
       mulx      rdx,rdx,r11
       shr       rdx,0B
       mov       [rcx+0C],edx
       imul      edx,3B9ACA00
       mov       r9d,[rsp+4]
       mov       r11d,r9d
       sub       r11d,edx
M02_L06:
       mov       r9d,[rcx+8]
       mov       edx,r9d
       or        edx,r11d
       je        short M02_L07
       mov       edx,r11d
       shl       rdx,20
       mov       r11d,r9d
       or        rdx,r11
       mov       r11,44B82FA09B5A53
       shr       rdx,9
       mulx      rdx,rdx,r11
       shr       rdx,0B
       mov       [rcx+8],edx
       imul      edx,3B9ACA00
       mov       r11d,r9d
       sub       r11d,edx
M02_L07:
       mov       r9d,3B9ACA00
       test      eax,eax
       je        near ptr M02_L01
       or        r10d,r11d
       cmp       eax,9
       jae       near ptr M02_L04
       jmp       near ptr M02_L00
M02_L08:
       lea       r11,[rcx+4]
       mov       eax,ebx
       xor       edx,edx
       div       r9d
       mov       edx,eax
       imul      edx,r9d
       sub       ebx,edx
       mov       [r11],eax
       mov       r11d,ebx
       mov       eax,[rcx+0C]
       mov       edx,eax
       mov       eax,edx
       or        eax,r11d
       je        short M02_L09
       mov       eax,ebx
       shl       rax,20
       mov       [rsp],edx
       mov       r11d,edx
       or        rax,r11
       mov       esi,r9d
       xor       edx,edx
       div       rsi
       mov       [rcx+0C],eax
       imul      eax,r9d
       mov       ebx,[rsp]
       mov       r11d,ebx
       sub       r11d,eax
M02_L09:
       mov       ebx,[rcx+8]
       mov       eax,ebx
       or        eax,r11d
       je        near ptr M02_L01
       mov       eax,r11d
       shl       rax,20
       mov       edx,ebx
       or        rax,rdx
       mov       esi,r9d
       xor       edx,edx
       div       rsi
       mov       [rcx+8],eax
       imul      eax,r9d
       mov       r11d,ebx
       sub       r11d,eax
       jmp       near ptr M02_L01
M02_L10:
       test      r8d,r8d
       jne       short M02_L12
       add       r11d,r11d
       mov       r8d,[rcx+8]
       and       r8d,1
       or        r8d,r10d
       je        short M02_L11
       inc       r11d
M02_L11:
       cmp       r9d,r11d
       jb        short M02_L15
       jmp       near ptr M02_L02
M02_L12:
       cmp       r8d,1
       jne       short M02_L13
       lea       r8d,[r11+r11]
       cmp       r9d,r8d
       jbe       short M02_L15
       jmp       near ptr M02_L02
M02_L13:
       cmp       r8d,3
       jne       short M02_L14
       or        r10d,r11d
       je        near ptr M02_L02
       cmp       dword ptr [rcx],0
       jl        short M02_L15
       jmp       near ptr M02_L02
M02_L14:
       mov       eax,r11d
       or        eax,r10d
       je        near ptr M02_L02
       cmp       dword ptr [rcx],0
       jl        near ptr M02_L02
M02_L15:
       mov       rax,[rcx+8]
       inc       rax
       mov       [rcx+8],rax
       test      rax,rax
       jne       near ptr M02_L02
       add       rcx,4
       inc       dword ptr [rcx]
       jmp       near ptr M02_L02
; Total bytes of code 628
```
```assembly
; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-48],rax
       mov       ebx,ecx
       mov       esi,edx
       lea       rcx,[rbp-80]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rdx,rsp
       mov       [rbp-68],rdx
       mov       rdx,rbp
       mov       [rbp-58],rdx
       cmp       ebx,esi
       jge       near ptr M03_L04
       sub       esi,ebx
       dec       esi
       je        near ptr M03_L05
       mov       r14d,esi
       shr       r14d,1
       or        r14d,esi
       mov       edx,r14d
       shr       edx,2
       or        r14d,edx
       mov       edx,r14d
       shr       edx,4
       or        r14d,edx
       mov       edx,r14d
       shr       edx,8
       or        r14d,edx
       mov       edx,r14d
       shr       edx,10
       or        r14d,edx
       xor       edx,edx
       mov       [rbp-3C],edx
M03_L00:
       lea       rdx,[rbp-3C]
       mov       [rbp-48],rdx
       lea       rdx,[rbp-3C]
       mov       r8d,4
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89B132E8
       mov       [rbp-70],rax
       lea       rax,[M03_L01]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFD83793670
       call      rax
M03_L01:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M03_L02
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M03_L02:
       mov       rcx,[rbp-78]
       mov       [rdi+8],rcx
       test      eax,eax
       jne       short M03_L06
       xor       eax,eax
       mov       [rbp-48],rax
       mov       [rbp-48],rax
       mov       eax,r14d
       and       eax,[rbp-3C]
       cmp       eax,esi
       ja        short M03_L00
       add       eax,ebx
M03_L03:
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M03_L04:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFC89DB5B78]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC89A54498]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M03_L05:
       mov       eax,ebx
       jmp       short M03_L03
M03_L06:
       mov       ecx,eax
       call      qword ptr [7FFC89DB4FF0]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 342
```
```assembly
; System.Decimal+DecCalc.VarDecDiv(DecCalc ByRef, DecCalc ByRef)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,60
       mov       rbx,rcx
       mov       rsi,rdx
       mov       eax,[rbx]
       sub       eax,[rsi]
       shr       eax,10
       movsx     rdi,al
       xor       ebp,ebp
       mov       eax,[rsi+4]
       or        eax,[rsi+0C]
       jne       near ptr M04_L32
       mov       r8d,[rsi+8]
       test      r8d,r8d
       je        near ptr M04_L13
       mov       rax,[rbx+8]
       mov       [rsp+50],rax
       mov       eax,[rbx+4]
       mov       [rsp+58],eax
       xor       edx,edx
       cmp       dword ptr [rsp+58],0
       jne       near ptr M04_L14
       mov       eax,[rsp+54]
       cmp       eax,r8d
       jae       near ptr M04_L15
       mov       edx,eax
       xor       eax,eax
       mov       [rsp+54],eax
M04_L00:
       mov       eax,[rsp+50]
       div       r8d
       mov       [rsp+50],eax
       mov       ecx,edx
M04_L01:
       test      ecx,ecx
       je        near ptr M04_L05
       mov       ebp,1
       cmp       edi,1C
       je        near ptr M04_L31
       mov       edx,[rsp+58]
       mov       rax,[rsp+50]
       xor       r10d,r10d
       cmp       edx,19999999
       ja        near ptr M04_L20
       mov       r10,2855AC01F20
       mov       r10,[r10]
       cmp       edi,13
       jg        near ptr M04_L19
       cmp       edx,4
       jae       near ptr M04_L21
M04_L02:
       mov       r14d,9
M04_L03:
       test      r14d,r14d
       je        near ptr M04_L31
M04_L04:
       cmp       r14d,0A
       jae       near ptr M04_L53
       mov       edx,r14d
       mov       rax,7FFC82123700
       mov       r15d,[rax+rdx*4]
       add       edi,r14d
       mov       rdx,[rsp+50]
       mov       eax,r15d
       lea       r10,[rsp+28]
       mulx      rdx,r9,rax
       mov       [r10],r9
       mov       r10,[rsp+28]
       mov       [rsp+50],r10
       mov       r10d,[rsp+58]
       imul      r10,rax
       add       rdx,r10
       mov       [rsp+58],edx
       shr       rdx,20
       test      edx,edx
       jne       near ptr M04_L52
       mov       edx,ecx
       imul      rax,rdx
       mov       rdx,rax
       shr       rdx,20
       div       r8d
       mov       ecx,edx
       mov       r10d,eax
       add       r10,[rsp+50]
       mov       [rsp+50],r10
       cmp       r10,rax
       jae       near ptr M04_L01
       mov       eax,[rsp+58]
       inc       eax
       mov       [rsp+58],eax
       test      eax,eax
       jne       near ptr M04_L01
       test      edx,edx
       setne     r8b
       movzx     r8d,r8b
       lea       rcx,[rsp+50]
       mov       edx,edi
       call      qword ptr [7FFC89DB5BD8]
       mov       edi,eax
       jmp       short M04_L06
M04_L05:
       test      edi,edi
       jl        near ptr M04_L16
M04_L06:
       test      ebp,ebp
       je        near ptr M04_L50
       mov       eax,[rsp+50]
       mov       rcx,[rsp+54]
       test      al,al
       je        near ptr M04_L12
M04_L07:
       test      al,0F
       jne       short M04_L08
       cmp       edi,4
       jl        short M04_L08
       mov       rdx,346DC5D63886594B
       mulx      r8,r8,rcx
       shr       r8,0B
       imul      rdx,r8,2710
       mov       r10,rcx
       sub       r10,rdx
       shl       r10,20
       mov       edx,eax
       add       rdx,r10
       mov       r10,346DC5D63886594B
       mulx      rdx,rdx,r10
       shr       rdx,0B
       imul      r10d,edx,2710
       cmp       eax,r10d
       jne       short M04_L08
       mov       rcx,r8
       mov       eax,edx
       add       edi,0FFFFFFFC
M04_L08:
       test      al,3
       jne       short M04_L09
       cmp       edi,2
       jl        short M04_L09
       mov       r8,28F5C28F5C28F5C3
       mov       rdx,rcx
       shr       rdx,2
       mulx      r8,r8,r8
       shr       r8,2
       imul      rdx,r8,64
       mov       r10,rcx
       sub       r10,rdx
       shl       r10,20
       mov       edx,eax
       add       rdx,r10
       mov       r10,28F5C28F5C28F5C3
       shr       rdx,2
       mulx      rdx,rdx,r10
       shr       rdx,2
       imul      r10d,edx,64
       cmp       eax,r10d
       jne       short M04_L09
       mov       rcx,r8
       mov       eax,edx
       add       edi,0FFFFFFFE
M04_L09:
       test      al,1
       jne       short M04_L10
       test      edi,edi
       jle       short M04_L10
       mov       rdx,0CCCCCCCCCCCCCCCD
       mulx      r8,r8,rcx
       shr       r8,3
       lea       rdx,[r8+r8*4]
       add       rdx,rdx
       mov       r10,rcx
       sub       r10,rdx
       shl       r10,20
       mov       edx,eax
       add       rdx,r10
       mov       r10,0CCCCCCCCCCCCCCCD
       mulx      rdx,rdx,r10
       shr       rdx,3
       lea       r10d,[rdx+rdx*4]
       add       r10d,r10d
       cmp       eax,r10d
       jne       short M04_L10
       mov       rcx,r8
       mov       eax,edx
       dec       edi
M04_L10:
       mov       [rbx+8],eax
       mov       [rbx+0C],ecx
       shr       rcx,20
       mov       [rbx+4],ecx
M04_L11:
       mov       eax,[rbx]
       xor       eax,[rsi]
       and       eax,80000000
       mov       ecx,edi
       shl       ecx,10
       or        eax,ecx
       mov       [rbx],eax
       add       rsp,60
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M04_L12:
       cmp       edi,8
       jl        near ptr M04_L07
       mov       rdx,0ABCC77118461CEFD
       mulx      r8,r8,rcx
       shr       r8,1A
       imul      rdx,r8,5F5E100
       mov       r10,rcx
       sub       r10,rdx
       shl       r10,20
       mov       edx,eax
       add       rdx,r10
       mov       r10,0ABCC77118461CEFD
       mulx      rdx,rdx,r10
       shr       rdx,1A
       imul      r10d,edx,5F5E100
       cmp       eax,r10d
       jne       near ptr M04_L07
       mov       rcx,r8
       mov       eax,edx
       add       edi,0FFFFFFF8
       test      al,al
       jne       near ptr M04_L07
       jmp       short M04_L12
M04_L13:
       mov       rcx,offset MT_System.DivideByZeroException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       call      qword ptr [7FFC89DB5BC0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M04_L14:
       mov       eax,[rsp+58]
       xor       edx,edx
       div       r8d
       mov       [rsp+58],eax
M04_L15:
       mov       eax,[rsp+54]
       div       r8d
       mov       [rsp+54],eax
       jmp       near ptr M04_L00
M04_L16:
       mov       r14d,edi
       neg       r14d
       cmp       r14d,9
       jge       short M04_L17
       mov       edx,r14d
       jmp       short M04_L18
M04_L17:
       mov       edx,9
M04_L18:
       mov       r14d,edx
       jmp       near ptr M04_L04
M04_L19:
       mov       r9d,edi
       neg       r9d
       add       r9d,1C
       lea       r11d,[r9-1]
       cmp       r11d,8
       jae       near ptr M04_L53
       lea       r11d,[r9-1]
       shl       r11,4
       cmp       [r10+r11+10],edx
       jbe       short M04_L22
       mov       r10d,r9d
M04_L20:
       lea       edx,[r10+rdi]
       test      edx,edx
       jge       near ptr M04_L30
       jmp       near ptr M04_L52
M04_L21:
       cmp       edx,4
       jne       short M04_L22
       mov       r9,4B82FA09B5A52CB9
       cmp       rax,r9
       jbe       near ptr M04_L02
M04_L22:
       cmp       edx,0A7C5
       jbe       short M04_L24
       cmp       edx,418937
       jbe       short M04_L23
       mov       r9d,2
       cmp       edx,28F5C28
       jbe       short M04_L27
       jmp       short M04_L25
M04_L23:
       mov       r9d,4
       cmp       edx,68DB8
       jbe       short M04_L27
       jmp       short M04_L25
M04_L24:
       cmp       edx,1AD
       jbe       short M04_L26
       mov       r9d,6
       cmp       edx,10C6
       jbe       short M04_L27
M04_L25:
       dec       r9d
       jmp       short M04_L27
M04_L26:
       mov       r9d,8
       cmp       edx,2A
       ja        short M04_L25
M04_L27:
       lea       r11d,[r9-1]
       shl       r11,4
       cmp       [r10+r11+10],edx
       jne       short M04_L29
       lea       edx,[r9-1]
       shl       rdx,4
       cmp       [r10+rdx+18],rax
       jae       short M04_L28
       dec       r9d
       mov       r10d,r9d
       jmp       near ptr M04_L20
M04_L28:
       mov       r10d,r9d
       jmp       near ptr M04_L20
M04_L29:
       mov       r10d,r9d
       jmp       near ptr M04_L20
M04_L30:
       mov       r14d,r10d
       jmp       near ptr M04_L03
M04_L31:
       lea       r13d,[rcx+rcx]
       cmp       r13d,ecx
       jb        near ptr M04_L48
       cmp       r13d,r8d
       jb        near ptr M04_L06
       ja        near ptr M04_L48
       test      byte ptr [rsp+50],1
       je        near ptr M04_L06
       jmp       near ptr M04_L48
M04_L32:
       mov       r13d,[rsi+4]
       test      r13d,r13d
       jne       short M04_L33
       mov       r13d,[rsi+0C]
M04_L33:
       xor       r14d,r14d
       lzcnt     r14d,r13d
       shlx      rax,[rbx+8],r14
       mov       [rsp+40],rax
       mov       eax,[rbx+0C]
       mov       edx,[rbx+4]
       shl       rdx,20
       add       rax,rdx
       mov       edx,r14d
       neg       edx
       add       edx,20
       shrx      rax,rax,rdx
       mov       [rsp+48],rax
       shlx      r13,[rsi+8],r14
       cmp       dword ptr [rsi+4],0
       jne       near ptr M04_L41
       xor       eax,eax
       mov       [rsp+58],eax
       mov       rax,[rsp+40]
       mov       rdx,[rsp+48]
       div       r13
       mov       [rsp+40],rdx
       mov       [rsp+50],rax
M04_L34:
       cmp       qword ptr [rsp+40],0
       jne       short M04_L37
       test      edi,edi
       jge       near ptr M04_L06
       mov       r14d,edi
       neg       r14d
       cmp       r14d,9
       jge       short M04_L35
       mov       ecx,r14d
       jmp       short M04_L36
M04_L35:
       mov       ecx,9
M04_L36:
       mov       r14d,ecx
       jmp       short M04_L38
M04_L37:
       mov       ebp,1
       cmp       edi,1C
       je        near ptr M04_L39
       lea       rcx,[rsp+50]
       mov       edx,edi
       call      qword ptr [7FFC89D264D8]; System.Decimal+DecCalc.SearchScale(Buf12 ByRef, Int32)
       mov       r14d,eax
       test      r14d,r14d
       je        short M04_L39
M04_L38:
       cmp       r14d,0A
       jae       near ptr M04_L53
       mov       ecx,r14d
       mov       rdx,7FFC82123700
       mov       r15d,[rdx+rcx*4]
       add       edi,r14d
       lea       rcx,[rsp+50]
       mov       edx,r15d
       call      qword ptr [7FFC89D26568]; System.Decimal+DecCalc.IncreaseScale(Buf12 ByRef, UInt32)
       test      eax,eax
       jne       near ptr M04_L52
       lea       rcx,[rsp+40]
       mov       edx,r15d
       call      qword ptr [7FFC89DB5BF0]
       lea       rcx,[rsp+40]
       mov       rdx,r13
       call      qword ptr [7FFC89DB5C08]
       mov       edx,eax
       lea       rcx,[rsp+50]
       call      qword ptr [7FFC89D26598]; System.Decimal+DecCalc.Add32To96(Buf12 ByRef, UInt32)
       test      eax,eax
       jne       near ptr M04_L34
       jmp       short M04_L40
M04_L39:
       mov       rcx,[rsp+40]
       test      rcx,rcx
       jl        near ptr M04_L48
       add       rcx,rcx
       cmp       rcx,r13
       ja        near ptr M04_L48
       jne       near ptr M04_L06
       test      byte ptr [rsp+50],1
       je        near ptr M04_L06
       jmp       near ptr M04_L48
M04_L40:
       cmp       qword ptr [rsp+40],0
       setne     r8b
       movzx     r8d,r8b
       lea       rcx,[rsp+50]
       mov       edx,edi
       call      qword ptr [7FFC89DB5BD8]
       mov       edi,eax
       jmp       near ptr M04_L06
M04_L41:
       mov       [rsp+30],r13
       mov       ecx,[rsi+0C]
       mov       edx,[rsi+4]
       shl       rdx,20
       add       rcx,rdx
       mov       edx,r14d
       neg       edx
       add       edx,20
       shrx      rcx,rcx,rdx
       mov       [rsp+38],ecx
       lea       rcx,[rsp+40]
       lea       rdx,[rsp+30]
       call      qword ptr [7FFC89DB5C20]
       mov       ecx,eax
       mov       [rsp+50],rcx
       xor       ecx,ecx
       mov       [rsp+58],ecx
M04_L42:
       mov       ecx,[rsp+48]
       or        rcx,[rsp+40]
       jne       short M04_L45
       test      edi,edi
       jge       near ptr M04_L06
       mov       r14d,edi
       neg       r14d
       cmp       r14d,9
       jge       short M04_L43
       mov       ecx,r14d
       jmp       short M04_L44
M04_L43:
       mov       ecx,9
M04_L44:
       jmp       short M04_L46
M04_L45:
       mov       ebp,1
       cmp       edi,1C
       je        near ptr M04_L47
       lea       rcx,[rsp+50]
       mov       edx,edi
       call      qword ptr [7FFC89D264D8]; System.Decimal+DecCalc.SearchScale(Buf12 ByRef, Int32)
       mov       ecx,eax
       test      ecx,ecx
       je        near ptr M04_L47
M04_L46:
       cmp       ecx,0A
       jae       near ptr M04_L53
       mov       edx,ecx
       mov       rax,7FFC82123700
       mov       r15d,[rax+rdx*4]
       add       edi,ecx
       lea       rcx,[rsp+50]
       mov       edx,r15d
       call      qword ptr [7FFC89D26568]; System.Decimal+DecCalc.IncreaseScale(Buf12 ByRef, UInt32)
       test      eax,eax
       jne       near ptr M04_L52
       mov       rdx,[rsp+40]
       mov       ecx,r15d
       lea       rax,[rsp+20]
       mulx      rcx,r8,rcx
       mov       [rax],r8
       mov       rdx,[rsp+20]
       mov       [rsp+40],rdx
       mov       edx,[rsp+48]
       mov       eax,r15d
       imul      rdx,rax
       add       rcx,rdx
       mov       [rsp+48],rcx
       lea       rcx,[rsp+40]
       lea       rdx,[rsp+30]
       call      qword ptr [7FFC89DB5C20]
       mov       edx,eax
       lea       rcx,[rsp+50]
       call      qword ptr [7FFC89D26598]; System.Decimal+DecCalc.Add32To96(Buf12 ByRef, UInt32)
       test      eax,eax
       jne       near ptr M04_L42
       jmp       near ptr M04_L49
M04_L47:
       cmp       dword ptr [rsp+48],0
       jl        short M04_L48
       mov       r13d,[rsp+44]
       shr       r13d,1F
       mov       rcx,[rsp+40]
       add       rcx,rcx
       mov       [rsp+40],rcx
       mov       ecx,[rsp+48]
       lea       ecx,[r13+rcx*2]
       mov       [rsp+48],ecx
       mov       ecx,[rsp+48]
       cmp       ecx,[rsp+38]
       ja        short M04_L48
       mov       ecx,[rsp+48]
       cmp       ecx,[rsp+38]
       jne       near ptr M04_L06
       mov       rcx,[rsp+40]
       cmp       rcx,[rsp+30]
       ja        short M04_L48
       mov       rcx,[rsp+40]
       cmp       rcx,[rsp+30]
       jne       near ptr M04_L06
       test      byte ptr [rsp+50],1
       je        near ptr M04_L06
M04_L48:
       mov       rcx,[rsp+50]
       inc       rcx
       mov       [rsp+50],rcx
       test      rcx,rcx
       jne       near ptr M04_L06
       jmp       short M04_L51
M04_L49:
       mov       r8,[rsp+40]
       or        r8,[rsp+48]
       setne     r8b
       movzx     r8d,r8b
       lea       rcx,[rsp+50]
       mov       edx,edi
       call      qword ptr [7FFC89DB5BD8]
       mov       edi,eax
       jmp       near ptr M04_L06
M04_L50:
       mov       rax,[rsp+50]
       mov       [rbx+8],rax
       mov       eax,[rsp+58]
       mov       [rbx+4],eax
       jmp       near ptr M04_L11
M04_L51:
       mov       ecx,[rsp+58]
       inc       ecx
       mov       [rsp+58],ecx
       test      ecx,ecx
       jne       near ptr M04_L06
       lea       rcx,[rsp+50]
       mov       edx,edi
       mov       r8d,1
       call      qword ptr [7FFC89DB5BD8]
       mov       edi,eax
       jmp       near ptr M04_L06
M04_L52:
       mov       ecx,0F405
       mov       rdx,7FFC89604000
       call      qword ptr [7FFC898E7798]
       mov       rcx,rax
       call      qword ptr [7FFC89DB5AA0]
       mov       rcx,rax
       call      qword ptr [7FFC89DB5AB8]
       int       3
M04_L53:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 2146
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.Decimal, System.Private.CoreLib]](System.Decimal ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateDateOnly()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,78
       vzeroupper
       lea       rbp,[rsp+0B0]
       xor       eax,eax
       mov       [rbp-3C],eax
       mov       [rbp-48],rax
       mov       [rbp+10],rcx
       lea       rcx,[rbp-88]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rdx,rsp
       mov       [rbp-70],rdx
       mov       rdx,rbp
       mov       [rbp-60],rdx
       xor       edx,edx
       mov       [rbp-3C],edx
M00_L00:
       lea       rdx,[rbp-3C]
       mov       [rbp-48],rdx
       lea       rdx,[rbp-3C]
       mov       r8d,4
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89AE32E8
       mov       [rbp-78],rax
       lea       rax,[M00_L01]
       mov       [rbp-68],rax
       lea       rax,[rbp-88]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFD83793670
       call      rax
M00_L01:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M00_L02
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M00_L02:
       mov       rcx,[rbp-80]
       mov       [rsi+8],rcx
       test      eax,eax
       jne       short M00_L03
       xor       ecx,ecx
       mov       [rbp-48],rcx
       mov       [rbp-48],rcx
       movzx     ecx,word ptr [rbp-3C]
       cmp       ecx,8EAC
       ja        near ptr M00_L00
       add       ecx,0B2407
       cmp       ecx,37B9DA
       ja        short M00_L04
       mov       [rbp-50],ecx
       mov       rbx,[rbp+10]
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rbp-50]
       call      qword ptr [7FFC89D0ECE8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.DateOnly, System.Private.CoreLib]](System.DateOnly ByRef)
       nop
       add       rsp,78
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
       mov       ecx,eax
       call      qword ptr [7FFC89D85638]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M00_L04:
       call      qword ptr [7FFC89D861D8]
       int       3
; Total bytes of code 291
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.DateOnly, System.Private.CoreLib]](System.DateOnly ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateDateTimeOffset()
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
       xor       eax,eax
       mov       [rbp-48],rax
       mov       [rbp-58],rax
       mov       rax,6AC11B83EF85
       mov       [rbp-40],rax
       mov       rbx,rcx
       lea       rcx,[rbp-0A0]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rdx,rsp
       mov       [rbp-88],rdx
       mov       rdx,rbp
       mov       [rbp-78],rdx
       mov       [rbp-0B0],rbx
       lea       rdi,[rbp-48]
       mov       [rbp-0A8],rdi
       mov       [rbp-58],rdi
       mov       rdx,rdi
       xor       ecx,ecx
       mov       r8d,8
       mov       r9d,2
       mov       rax,7FFC89B032E8
       mov       [rbp-90],rax
       lea       rax,[M00_L00]
       mov       [rbp-80],rax
       lea       rax,[rbp-0A0]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFD83793670
       call      rax
M00_L00:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M00_L01
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M00_L01:
       mov       rcx,[rbp-98]
       mov       [rsi+8],rcx
       test      eax,eax
       jne       near ptr M00_L06
       xor       eax,eax
       mov       [rbp-58],rax
       mov       rdi,[rbp-0A8]
       mov       rbx,[rdi]
       test      rbx,rbx
       jge       short M00_L02
       neg       rbx
       js        near ptr M00_L07
M00_L02:
       mov       rdx,491158716E771F75
       mov       rax,rdx
       imul      rbx
       mov       rcx,rdx
       shr       rcx,3F
       sar       rdx,35
       add       rcx,rdx
       mov       rax,701D78515E2981
       imul      rcx,rax
       sub       rbx,rcx
       mov       rcx,8C1220247E44000
       add       rcx,rbx
       mov       rax,rcx
       mov       rdx,2BCA2875F4373FFF
       cmp       rax,rdx
       ja        short M00_L05
       mov       rax,3FFFFFFFFFFFFFFF
       and       rcx,rax
       mov       rax,2BCA2875F4373FFF
       cmp       rcx,rax
       ja        short M00_L04
       xor       eax,eax
       mov       [rbp-68],eax
       mov       [rbp-60],rcx
       mov       rbx,[rbp-0B0]
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rbp-68]
       call      qword ptr [7FFC89D2EDA8]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.DateTimeOffset, System.Private.CoreLib]](System.DateTimeOffset ByRef)
       mov       r8,6AC11B83EF85
       cmp       [rbp-40],r8
       je        short M00_L03
       call      CORINFO_HELP_FAIL_FAST
M00_L03:
       nop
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
M00_L04:
       call      qword ptr [7FFC89DA5A40]
       int       3
M00_L05:
       mov       ecx,3AD
       mov       rdx,7FFC895F4000
       call      qword ptr [7FFC898D7798]
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFC89DA69E8]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFC898DDB60]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L06:
       mov       ecx,eax
       call      qword ptr [7FFC89DA5020]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M00_L07:
       call      qword ptr [7FFC89DA5AA0]
       int       3
; Total bytes of code 537
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.DateTimeOffset, System.Private.CoreLib]](System.DateTimeOffset ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateDecimal()
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0D0
       xor       eax,eax
       mov       [rsp+0C8],rax
       mov       rbx,rcx
       mov       byte ptr [rsp+0C8],1
       xor       ecx,ecx
       mov       [rsp+0CC],ecx
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rsp+0B8],xmm0
       mov       qword ptr [rsp+0C0],64
       mov       [rsp+0B8],ecx
       mov       esi,[rsp+0B8]
       mov       edi,[rsp+0BC]
       mov       rbp,[rsp+0C0]
       vmovups   [rsp+0A8],xmm0
       mov       [rsp+98],esi
       mov       [rsp+9C],edi
       mov       [rsp+0A0],rbp
       lea       rcx,[rsp+0A8]
       lea       rdx,[rsp+98]
       call      qword ptr [7FFC89D36B98]; System.Decimal+DecCalc.VarDecMul(DecCalc ByRef, DecCalc ByRef)
       vmovups   xmm0,[rsp+0A8]
       vmovups   [rsp+88],xmm0
       mov       edx,[rsp+88]
       test      edx,0FF0000
       je        short M00_L00
       sar       edx,10
       movzx     edx,dl
       lea       rcx,[rsp+88]
       mov       r8d,2
       call      qword ptr [7FFC89D36BC8]; System.Decimal+DecCalc.InternalRound(DecCalc ByRef, UInt32, System.MidpointRounding)
M00_L00:
       mov       ecx,[rsp+8C]
       mov       rdx,[rsp+90]
       shr       rdx,20
       or        ecx,edx
       jne       near ptr M00_L07
       mov       r14d,[rsp+90]
       mov       ecx,[rsp+88]
       test      ecx,ecx
       jge       short M00_L01
       neg       r14d
       test      r14d,r14d
       jle       short M00_L02
       jmp       near ptr M00_L07
M00_L01:
       test      r14d,r14d
       jl        near ptr M00_L07
M00_L02:
       xor       ecx,ecx
       mov       [rsp+78],ecx
       mov       [rsp+7C],ecx
       mov       qword ptr [rsp+80],3E8
       mov       [rsp+68],esi
       mov       [rsp+6C],edi
       mov       [rsp+70],rbp
       lea       rcx,[rsp+78]
       lea       rdx,[rsp+68]
       call      qword ptr [7FFC89D36B98]; System.Decimal+DecCalc.VarDecMul(DecCalc ByRef, DecCalc ByRef)
       vmovups   xmm0,[rsp+78]
       vmovups   [rsp+58],xmm0
       mov       edx,[rsp+58]
       test      edx,0FF0000
       je        short M00_L03
       sar       edx,10
       movzx     edx,dl
       lea       rcx,[rsp+58]
       mov       r8d,2
       call      qword ptr [7FFC89D36BC8]; System.Decimal+DecCalc.InternalRound(DecCalc ByRef, UInt32, System.MidpointRounding)
M00_L03:
       mov       ecx,[rsp+5C]
       mov       rdx,[rsp+60]
       shr       rdx,20
       or        ecx,edx
       jne       near ptr M00_L08
       mov       ecx,[rsp+60]
       mov       edx,[rsp+58]
       test      edx,edx
       jge       short M00_L04
       neg       ecx
       test      ecx,ecx
       jle       short M00_L05
       jmp       near ptr M00_L08
M00_L04:
       test      ecx,ecx
       jl        near ptr M00_L08
M00_L05:
       mov       edx,r14d
       add       edx,1
       jo        near ptr M00_L10
       cmp       ecx,edx
       cmovge    edx,ecx
       mov       ecx,r14d
       call      qword ptr [7FFC89D34690]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       test      eax,eax
       jl        near ptr M00_L09
       xor       ecx,ecx
M00_L06:
       mov       edx,eax
       mov       [rsp+48],ecx
       xor       ecx,ecx
       mov       [rsp+4C],ecx
       mov       [rsp+50],rdx
       mov       [rsp+38],esi
       mov       [rsp+3C],edi
       mov       [rsp+40],rbp
       lea       rcx,[rsp+48]
       lea       rdx,[rsp+38]
       call      qword ptr [7FFC89D36BE0]; System.Decimal+DecCalc.VarDecDiv(DecCalc ByRef, DecCalc ByRef)
       vmovups   xmm0,[rsp+48]
       vmovups   [rsp+28],xmm0
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFC89D3ED30]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.Decimal, System.Private.CoreLib]](System.Decimal ByRef)
       nop
       add       rsp,0D0
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M00_L07:
       mov       rcx,offset MT_System.OverflowException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFC89DB6088]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC89DB60A0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M00_L08:
       mov       rcx,offset MT_System.OverflowException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFC89DB6088]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC89DB60A0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M00_L09:
       mov       ecx,80000000
       neg       eax
       jmp       near ptr M00_L06
M00_L10:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 664
```
```assembly
; System.Decimal+DecCalc.VarDecMul(DecCalc ByRef, DecCalc ByRef)
       push      rsi
       push      rbx
       sub       rsp,68
       mov       rbx,rcx
       mov       rsi,rdx
       mov       eax,[rbx]
       add       eax,[rsi]
       shr       eax,10
       movzx     r8d,al
       mov       eax,[rbx+4]
       or        eax,[rbx+0C]
       jne       near ptr M01_L08
       mov       eax,[rsi+4]
       or        eax,[rsi+0C]
       jne       near ptr M01_L06
       mov       ecx,[rbx+8]
       mov       r10d,[rsi+8]
       imul      rcx,r10
       cmp       r8d,1C
       jg        short M01_L03
M01_L00:
       mov       [rbx+8],rcx
M01_L01:
       mov       eax,[rsi]
       xor       eax,[rbx]
       and       eax,80000000
       mov       ecx,r8d
       shl       ecx,10
       or        eax,ecx
       mov       [rbx],eax
M01_L02:
       add       rsp,68
       pop       rbx
       pop       rsi
       ret
M01_L03:
       cmp       r8d,2F
       jg        near ptr M01_L18
       add       r8d,0FFFFFFE3
       mov       eax,r8d
       mov       rdx,7FFC82129570
       mov       r8,[rdx+rax*8]
       mov       rax,rcx
       xor       edx,edx
       div       r8
       mov       rdx,rax
       imul      rdx,r8
       sub       rcx,rdx
       mov       rdx,rax
       shr       r8,1
       cmp       rcx,r8
       jb        short M01_L05
       ja        short M01_L04
       test      al,1
       je        short M01_L05
M01_L04:
       lea       rdx,[rax+1]
M01_L05:
       mov       r8d,1C
       mov       rcx,rdx
       jmp       short M01_L00
M01_L06:
       mov       rdx,[rsi+8]
       mov       ecx,[rbx+8]
       lea       rax,[rsp+48]
       mulx      rdx,r10,rcx
       mov       [rax],r10
       mov       rcx,[rsp+48]
       mov       rax,rdx
       mov       [rsp+50],rcx
       cmp       dword ptr [rsi+4],0
       je        short M01_L09
       mov       eax,[rbx+8]
       mov       ecx,[rsi+4]
       imul      rax,rcx
       add       rax,rdx
       mov       rdx,rax
       shr       rdx,20
       je        short M01_L09
M01_L07:
       mov       [rsp+58],rax
       mov       edx,3
       jmp       near ptr M01_L15
M01_L08:
       mov       edx,[rsi+4]
       or        edx,[rsi+0C]
       jne       short M01_L11
       mov       rdx,[rbx+8]
       mov       eax,[rsi+8]
       lea       rcx,[rsp+40]
       mulx      rax,r10,rax
       mov       [rcx],r10
       mov       rdx,[rsp+40]
       mov       rcx,rax
       mov       [rsp+50],rdx
       cmp       dword ptr [rbx+4],0
       je        short M01_L10
       mov       ecx,[rsi+8]
       mov       edx,[rbx+4]
       imul      rcx,rdx
       add       rcx,rax
       mov       rdx,rcx
       shr       rdx,20
       mov       rax,rcx
       jne       short M01_L07
M01_L09:
       mov       [rsp+58],eax
       mov       edx,2
       jmp       near ptr M01_L14
M01_L10:
       mov       rax,rcx
       jmp       short M01_L09
M01_L11:
       mov       rdx,[rbx+8]
       mov       rax,[rsi+8]
       lea       rcx,[rsp+38]
       mulx      rax,r10,rax
       mov       [rcx],r10
       mov       rdx,[rsp+38]
       mov       rcx,rdx
       mov       [rsp+50],rcx
       mov       edx,[rbx+4]
       or        edx,[rsi+4]
       je        short M01_L12
       mov       r10d,[rbx+4]
       mov       r9d,[rsi+4]
       imul      r10,r9
       mov       rdx,[rbx+8]
       mov       ecx,[rsi+4]
       lea       r9,[rsp+30]
       mulx      rdx,r11,rcx
       mov       [r9],r11
       mov       rcx,[rsp+30]
       add       r10,rdx
       add       rax,rcx
       lea       rdx,[r10+1]
       cmp       rax,rcx
       cmovb     r10,rdx
       mov       rdx,[rsi+8]
       mov       ecx,[rbx+4]
       lea       r9,[rsp+28]
       mulx      rcx,r11,rcx
       mov       [r9],r11
       mov       rdx,[rsp+28]
       add       r10,rcx
       add       rax,rdx
       lea       rcx,[r10+1]
       cmp       rax,rdx
       cmovb     r10,rcx
       mov       [rsp+58],rax
       mov       [rsp+60],r10
       mov       edx,5
       jmp       short M01_L14
M01_L12:
       mov       [rsp+58],rax
       mov       edx,3
       jmp       short M01_L14
M01_L13:
       test      edx,edx
       je        short M01_L18
       dec       edx
M01_L14:
       lea       rcx,[rsp+50]
       mov       eax,edx
       cmp       dword ptr [rcx+rax*4],0
       je        short M01_L13
M01_L15:
       cmp       edx,2
       ja        short M01_L16
       cmp       r8d,1C
       jle       short M01_L17
M01_L16:
       lea       rcx,[rsp+50]
       call      qword ptr [7FFC89DB6070]
       mov       r8d,eax
M01_L17:
       mov       rax,[rsp+50]
       mov       [rbx+8],rax
       mov       eax,[rsp+58]
       mov       [rbx+4],eax
       jmp       near ptr M01_L01
M01_L18:
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rbx],xmm0
       jmp       near ptr M01_L02
; Total bytes of code 587
```
```assembly
; System.Decimal+DecCalc.InternalRound(DecCalc ByRef, UInt32, System.MidpointRounding)
       push      rbx
       sub       rsp,10
       mov       r10d,edx
       mov       eax,r10d
       shl       eax,10
       sub       [rcx],eax
       xor       r9d,r9d
       cmp       r10d,9
       jb        near ptr M02_L04
M02_L00:
       add       r10d,0FFFFFFF7
       mov       r11d,[rcx+4]
       test      r11d,r11d
       je        near ptr M02_L02
       lea       rax,[rcx+4]
       mov       edx,r11d
       shr       edx,9
       imul      rdx,44B83
       shr       rdx,27
       imul      ebx,edx,3B9ACA00
       sub       r11d,ebx
       mov       [rax],edx
       mov       ebx,r11d
       mov       eax,[rcx+0C]
       mov       edx,eax
       mov       eax,edx
       or        eax,ebx
       je        short M02_L01
       mov       eax,r11d
       shl       rax,20
       mov       [rsp+0C],edx
       mov       r11d,edx
       or        rax,r11
       mov       r11,44B82FA09B5A53
       shr       rax,9
       mul       r11
       shr       rdx,0B
       mov       [rcx+0C],edx
       imul      eax,edx,3B9ACA00
       mov       r11d,[rsp+0C]
       mov       ebx,r11d
       sub       ebx,eax
M02_L01:
       mov       r11d,[rcx+8]
       mov       eax,r11d
       or        eax,ebx
       je        short M02_L03
       mov       eax,ebx
       shl       rax,20
       mov       edx,r11d
       or        rax,rdx
       mov       rdx,44B82FA09B5A53
       shr       rax,9
       mul       rdx
       shr       rdx,0B
       mov       [rcx+8],edx
       imul      eax,edx,3B9ACA00
       mov       ebx,r11d
       sub       ebx,eax
       jmp       short M02_L03
M02_L02:
       mov       rbx,[rcx+8]
       mov       rdx,44B82FA09B5A53
       mov       rax,rbx
       shr       rax,9
       mul       rdx
       shr       rdx,0B
       mov       [rcx+8],rdx
       imul      eax,edx,3B9ACA00
       sub       ebx,eax
M02_L03:
       mov       r11d,3B9ACA00
       test      r10d,r10d
       je        near ptr M02_L08
       or        r9d,ebx
       cmp       r10d,9
       jae       near ptr M02_L00
M02_L04:
       mov       r11d,r10d
       lea       rax,[7FFC82123700]
       mov       r11d,[rax+r11*4]
       mov       r10d,[rcx+4]
       test      r10d,r10d
       je        near ptr M02_L06
       lea       rbx,[rcx+4]
       mov       eax,r10d
       xor       edx,edx
       div       r11d
       mov       edx,eax
       imul      edx,r11d
       sub       r10d,edx
       mov       [rbx],eax
       mov       ebx,r10d
       mov       eax,[rcx+0C]
       mov       edx,eax
       mov       eax,edx
       or        eax,ebx
       je        short M02_L05
       mov       eax,r10d
       shl       rax,20
       mov       [rsp+8],edx
       mov       r10d,edx
       or        rax,r10
       mov       r10d,r11d
       xor       edx,edx
       div       r10
       mov       [rcx+0C],eax
       imul      eax,r11d
       mov       r10d,[rsp+8]
       mov       ebx,r10d
       sub       ebx,eax
M02_L05:
       mov       r10d,[rcx+8]
       mov       eax,r10d
       or        eax,ebx
       je        short M02_L08
       mov       eax,ebx
       shl       rax,20
       mov       edx,r10d
       or        rax,rdx
       mov       ebx,r11d
       xor       edx,edx
       div       rbx
       mov       [rcx+8],eax
       imul      eax,r11d
       mov       ebx,r10d
       sub       ebx,eax
       jmp       short M02_L08
M02_L06:
       mov       rbx,[rcx+8]
       test      rbx,rbx
       je        short M02_L07
       mov       r10d,r11d
       mov       rax,rbx
       xor       edx,edx
       div       r10
       mov       [rcx+8],rax
       mov       edx,r11d
       imul      eax,edx
       sub       ebx,eax
       jmp       short M02_L08
M02_L07:
       cmp       r8d,2
       jle       short M02_L14
       xor       ebx,ebx
M02_L08:
       cmp       r8d,2
       je        short M02_L14
       test      r8d,r8d
       je        short M02_L11
       cmp       r8d,1
       je        short M02_L10
       cmp       r8d,3
       je        short M02_L09
       or        r9d,ebx
       je        short M02_L14
       cmp       dword ptr [rcx],0
       jl        short M02_L14
       jmp       short M02_L13
M02_L09:
       mov       r11d,ebx
       or        r11d,r9d
       je        short M02_L14
       cmp       dword ptr [rcx],0
       jl        short M02_L13
       jmp       short M02_L14
M02_L10:
       lea       r9d,[rbx+rbx]
       cmp       r11d,r9d
       jbe       short M02_L13
       jmp       short M02_L14
M02_L11:
       add       ebx,ebx
       mov       eax,[rcx+8]
       and       eax,1
       or        eax,r9d
       je        short M02_L12
       inc       ebx
M02_L12:
       cmp       r11d,ebx
       jae       short M02_L14
M02_L13:
       mov       rax,[rcx+8]
       inc       rax
       mov       [rcx+8],rax
       test      rax,rax
       jne       short M02_L14
       add       rcx,4
       inc       dword ptr [rcx]
M02_L14:
       add       rsp,10
       pop       rbx
       ret
; Total bytes of code 579
```
```assembly
; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-48],rax
       mov       ebx,ecx
       mov       esi,edx
       lea       rcx,[rbp-80]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rdx,rsp
       mov       [rbp-68],rdx
       mov       rdx,rbp
       mov       [rbp-58],rdx
       cmp       ebx,esi
       jge       near ptr M03_L04
       sub       esi,ebx
       dec       esi
       je        near ptr M03_L05
       mov       r14d,esi
       shr       r14d,1
       or        r14d,esi
       mov       edx,r14d
       shr       edx,2
       or        r14d,edx
       mov       edx,r14d
       shr       edx,4
       or        r14d,edx
       mov       edx,r14d
       shr       edx,8
       or        r14d,edx
       mov       edx,r14d
       shr       edx,10
       or        r14d,edx
       xor       edx,edx
       mov       [rbp-3C],edx
M03_L00:
       lea       rdx,[rbp-3C]
       mov       [rbp-48],rdx
       lea       rdx,[rbp-3C]
       mov       r8d,4
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89B132E8
       mov       [rbp-70],rax
       lea       rax,[M03_L01]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFD83793670
       call      rax
M03_L01:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M03_L02
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M03_L02:
       mov       rcx,[rbp-78]
       mov       [rdi+8],rcx
       test      eax,eax
       jne       short M03_L06
       xor       eax,eax
       mov       [rbp-48],rax
       mov       [rbp-48],rax
       mov       eax,r14d
       and       eax,[rbp-3C]
       cmp       eax,esi
       ja        short M03_L00
       add       eax,ebx
M03_L03:
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M03_L04:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFC89DB61C0]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC89A54498]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M03_L05:
       mov       eax,ebx
       jmp       short M03_L03
M03_L06:
       mov       ecx,eax
       call      qword ptr [7FFC89DB5698]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 342
```
```assembly
; System.Decimal+DecCalc.VarDecDiv(DecCalc ByRef, DecCalc ByRef)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,68
       mov       rbx,rcx
       mov       rsi,rdx
       mov       eax,[rbx]
       sub       eax,[rsi]
       shr       eax,10
       movsx     rdi,al
       xor       ebp,ebp
       mov       eax,[rsi+4]
       or        eax,[rsi+0C]
       jne       near ptr M04_L33
       mov       r14d,[rsi+8]
       test      r14d,r14d
       je        near ptr M04_L16
       mov       rax,[rbx+8]
       mov       [rsp+58],rax
       mov       eax,[rbx+4]
       mov       [rsp+60],eax
       xor       edx,edx
       cmp       dword ptr [rsp+60],0
       jne       near ptr M04_L17
       mov       eax,[rsp+5C]
       cmp       eax,r14d
       jae       near ptr M04_L18
       mov       edx,eax
       xor       eax,eax
       mov       [rsp+5C],eax
M04_L00:
       mov       eax,[rsp+58]
       div       r14d
       mov       [rsp+58],eax
       mov       r10d,edx
M04_L01:
       test      r10d,r10d
       jne       near ptr M04_L10
       test      edi,edi
       jl        near ptr M04_L08
M04_L02:
       test      ebp,ebp
       je        near ptr M04_L15
       mov       eax,[rsp+58]
       mov       rcx,[rsp+5C]
       test      al,al
       je        near ptr M04_L14
M04_L03:
       test      al,0F
       jne       short M04_L04
       cmp       edi,4
       jl        short M04_L04
       mov       rdx,346DC5D63886594B
       mulx      r8,r8,rcx
       shr       r8,0B
       imul      rdx,r8,2710
       mov       r10,rcx
       sub       r10,rdx
       shl       r10,20
       mov       edx,eax
       add       rdx,r10
       mov       r10,346DC5D63886594B
       mulx      rdx,rdx,r10
       shr       rdx,0B
       imul      r10d,edx,2710
       cmp       eax,r10d
       jne       short M04_L04
       mov       rcx,r8
       mov       eax,edx
       add       edi,0FFFFFFFC
M04_L04:
       test      al,3
       jne       short M04_L05
       cmp       edi,2
       jl        short M04_L05
       mov       r8,28F5C28F5C28F5C3
       mov       rdx,rcx
       shr       rdx,2
       mulx      r8,r8,r8
       shr       r8,2
       imul      rdx,r8,64
       mov       r10,rcx
       sub       r10,rdx
       shl       r10,20
       mov       edx,eax
       add       rdx,r10
       mov       r10,28F5C28F5C28F5C3
       shr       rdx,2
       mulx      rdx,rdx,r10
       shr       rdx,2
       imul      r10d,edx,64
       cmp       eax,r10d
       jne       short M04_L05
       mov       rcx,r8
       mov       eax,edx
       add       edi,0FFFFFFFE
M04_L05:
       test      al,1
       jne       short M04_L06
       test      edi,edi
       jle       short M04_L06
       mov       rdx,0CCCCCCCCCCCCCCCD
       mulx      r8,r8,rcx
       shr       r8,3
       lea       rdx,[r8+r8*4]
       add       rdx,rdx
       mov       r10,rcx
       sub       r10,rdx
       shl       r10,20
       mov       edx,eax
       add       rdx,r10
       mov       r10,0CCCCCCCCCCCCCCCD
       mulx      rdx,rdx,r10
       shr       rdx,3
       lea       r10d,[rdx+rdx*4]
       add       r10d,r10d
       cmp       eax,r10d
       jne       short M04_L06
       mov       rcx,r8
       mov       eax,edx
       dec       edi
M04_L06:
       mov       [rbx+8],eax
       mov       [rbx+0C],ecx
       shr       rcx,20
       mov       [rbx+4],ecx
M04_L07:
       mov       eax,[rbx]
       xor       eax,[rsi]
       and       eax,80000000
       mov       ecx,edi
       shl       ecx,10
       or        eax,ecx
       mov       [rbx],eax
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
M04_L08:
       mov       edx,edi
       neg       edx
       cmp       edx,9
       jl        near ptr M04_L19
       mov       r15d,9
M04_L09:
       jmp       short M04_L13
M04_L10:
       mov       ebp,1
       cmp       edi,1C
       je        near ptr M04_L32
       mov       edx,[rsp+60]
       mov       rax,[rsp+58]
       xor       r8d,r8d
       cmp       edx,19999999
       ja        near ptr M04_L21
       mov       r8,24415C01F38
       mov       r8,[r8]
       cmp       edi,13
       jg        near ptr M04_L20
       cmp       edx,4
       jae       near ptr M04_L22
M04_L11:
       mov       r15d,9
M04_L12:
       test      r15d,r15d
       je        near ptr M04_L32
M04_L13:
       cmp       r15d,0A
       jae       near ptr M04_L53
       mov       edx,r15d
       mov       rax,7FFC82123700
       mov       r13d,[rax+rdx*4]
       add       edi,r15d
       mov       rdx,[rsp+58]
       mov       eax,r13d
       lea       r8,[rsp+30]
       mulx      rdx,rcx,rax
       mov       [r8],rcx
       mov       r8,[rsp+30]
       mov       [rsp+58],r8
       mov       r8d,[rsp+60]
       imul      r8,rax
       add       rdx,r8
       mov       [rsp+60],edx
       shr       rdx,20
       test      edx,edx
       jne       near ptr M04_L52
       mov       edx,r10d
       imul      rax,rdx
       mov       rdx,rax
       shr       rdx,20
       div       r14d
       mov       r10d,edx
       mov       r8d,eax
       add       r8,[rsp+58]
       mov       [rsp+58],r8
       mov       ecx,eax
       cmp       r8,rcx
       jae       near ptr M04_L01
       mov       r8d,[rsp+60]
       inc       r8d
       mov       [rsp+60],r8d
       test      r8d,r8d
       jne       near ptr M04_L01
       test      edx,edx
       setne     r8b
       movzx     r8d,r8b
       lea       rcx,[rsp+58]
       mov       edx,edi
       call      qword ptr [7FFC89DB6220]
       mov       edi,eax
       jmp       near ptr M04_L02
M04_L14:
       cmp       edi,8
       jl        near ptr M04_L03
       mov       rdx,0ABCC77118461CEFD
       mulx      r8,r8,rcx
       shr       r8,1A
       imul      rdx,r8,5F5E100
       mov       r10,rcx
       sub       r10,rdx
       shl       r10,20
       mov       edx,eax
       add       rdx,r10
       mov       r10,0ABCC77118461CEFD
       mulx      rdx,rdx,r10
       shr       rdx,1A
       imul      r10d,edx,5F5E100
       cmp       eax,r10d
       jne       near ptr M04_L03
       mov       rcx,r8
       mov       eax,edx
       add       edi,0FFFFFFF8
       test      al,al
       jne       near ptr M04_L03
       jmp       short M04_L14
M04_L15:
       mov       rax,[rsp+58]
       mov       [rbx+8],rax
       mov       eax,[rsp+60]
       mov       [rbx+4],eax
       jmp       near ptr M04_L07
M04_L16:
       mov       rcx,offset MT_System.DivideByZeroException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       call      qword ptr [7FFC89DB6208]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M04_L17:
       mov       eax,[rsp+60]
       xor       edx,edx
       div       r14d
       mov       [rsp+60],eax
M04_L18:
       mov       eax,[rsp+5C]
       div       r14d
       mov       [rsp+5C],eax
       jmp       near ptr M04_L00
M04_L19:
       mov       r15d,edx
       jmp       near ptr M04_L09
M04_L20:
       mov       ecx,edi
       neg       ecx
       add       ecx,1C
       lea       r9d,[rcx-1]
       cmp       r9d,8
       jae       near ptr M04_L53
       lea       r9d,[rcx-1]
       shl       r9,4
       cmp       [r8+r9+10],edx
       jbe       short M04_L23
       mov       r8d,ecx
M04_L21:
       lea       edx,[r8+rdi]
       test      edx,edx
       jge       near ptr M04_L31
       jmp       near ptr M04_L52
M04_L22:
       cmp       edx,4
       jne       short M04_L23
       mov       rcx,4B82FA09B5A52CB9
       cmp       rax,rcx
       jbe       near ptr M04_L11
M04_L23:
       cmp       edx,0A7C5
       jbe       short M04_L25
       cmp       edx,418937
       jbe       short M04_L24
       mov       ecx,2
       cmp       edx,28F5C28
       jbe       short M04_L28
       jmp       short M04_L26
M04_L24:
       mov       ecx,4
       cmp       edx,68DB8
       jbe       short M04_L28
       jmp       short M04_L26
M04_L25:
       cmp       edx,1AD
       jbe       short M04_L27
       mov       ecx,6
       cmp       edx,10C6
       jbe       short M04_L28
M04_L26:
       dec       ecx
       jmp       short M04_L28
M04_L27:
       mov       ecx,8
       cmp       edx,2A
       ja        short M04_L26
M04_L28:
       lea       r9d,[rcx-1]
       shl       r9,4
       cmp       [r8+r9+10],edx
       jne       short M04_L30
       lea       edx,[rcx-1]
       shl       rdx,4
       cmp       [r8+rdx+18],rax
       jae       short M04_L29
       dec       ecx
       mov       r8d,ecx
       jmp       near ptr M04_L21
M04_L29:
       mov       r8d,ecx
       jmp       near ptr M04_L21
M04_L30:
       mov       r8d,ecx
       jmp       near ptr M04_L21
M04_L31:
       mov       r15d,r8d
       jmp       near ptr M04_L12
M04_L32:
       lea       r12d,[r10+r10]
       cmp       r12d,r10d
       jb        near ptr M04_L49
       cmp       r12d,r14d
       jb        near ptr M04_L02
       ja        near ptr M04_L49
       test      byte ptr [rsp+58],1
       je        near ptr M04_L02
       jmp       near ptr M04_L49
M04_L33:
       mov       r12d,[rsi+4]
       test      r12d,r12d
       jne       short M04_L34
       mov       r12d,[rsi+0C]
M04_L34:
       xor       r15d,r15d
       lzcnt     r15d,r12d
       shlx      rax,[rbx+8],r15
       mov       [rsp+48],rax
       mov       eax,[rbx+0C]
       mov       edx,[rbx+4]
       shl       rdx,20
       add       rax,rdx
       mov       edx,r15d
       neg       edx
       add       edx,20
       shrx      rax,rax,rdx
       mov       [rsp+50],rax
       shlx      r12,[rsi+8],r15
       cmp       dword ptr [rsi+4],0
       jne       near ptr M04_L42
       xor       eax,eax
       mov       [rsp+60],eax
       mov       rax,[rsp+48]
       mov       rdx,[rsp+50]
       div       r12
       mov       [rsp+48],rdx
       mov       [rsp+58],rax
M04_L35:
       cmp       qword ptr [rsp+48],0
       jne       short M04_L38
       test      edi,edi
       jge       near ptr M04_L02
       mov       r15d,edi
       neg       r15d
       cmp       r15d,9
       jge       short M04_L36
       mov       ecx,r15d
       jmp       short M04_L37
M04_L36:
       mov       ecx,9
M04_L37:
       mov       r15d,ecx
       jmp       short M04_L39
M04_L38:
       mov       ebp,1
       cmp       edi,1C
       je        near ptr M04_L40
       lea       rcx,[rsp+58]
       mov       edx,edi
       call      qword ptr [7FFC89D36BF8]; System.Decimal+DecCalc.SearchScale(Buf12 ByRef, Int32)
       mov       r15d,eax
       test      r15d,r15d
       je        short M04_L40
M04_L39:
       cmp       r15d,0A
       jae       near ptr M04_L53
       mov       ecx,r15d
       mov       rdx,7FFC82123700
       mov       r13d,[rdx+rcx*4]
       add       edi,r15d
       lea       rcx,[rsp+58]
       mov       edx,r13d
       call      qword ptr [7FFC89D36C88]; System.Decimal+DecCalc.IncreaseScale(Buf12 ByRef, UInt32)
       test      eax,eax
       jne       near ptr M04_L52
       lea       rcx,[rsp+48]
       mov       edx,r13d
       call      qword ptr [7FFC89DB6238]
       lea       rcx,[rsp+48]
       mov       rdx,r12
       call      qword ptr [7FFC89DB6250]
       mov       edx,eax
       lea       rcx,[rsp+58]
       call      qword ptr [7FFC89D36CB8]; System.Decimal+DecCalc.Add32To96(Buf12 ByRef, UInt32)
       test      eax,eax
       jne       near ptr M04_L35
       jmp       short M04_L41
M04_L40:
       mov       rcx,[rsp+48]
       test      rcx,rcx
       jl        near ptr M04_L49
       add       rcx,rcx
       cmp       rcx,r12
       ja        near ptr M04_L49
       jne       near ptr M04_L02
       test      byte ptr [rsp+58],1
       je        near ptr M04_L02
       jmp       near ptr M04_L49
M04_L41:
       cmp       qword ptr [rsp+48],0
       setne     r8b
       movzx     r8d,r8b
       lea       rcx,[rsp+58]
       mov       edx,edi
       call      qword ptr [7FFC89DB6220]
       mov       edi,eax
       jmp       near ptr M04_L02
M04_L42:
       mov       [rsp+38],r12
       mov       ecx,[rsi+0C]
       mov       edx,[rsi+4]
       shl       rdx,20
       add       rcx,rdx
       mov       edx,r15d
       neg       edx
       add       edx,20
       shrx      rcx,rcx,rdx
       mov       [rsp+40],ecx
       lea       rcx,[rsp+48]
       lea       rdx,[rsp+38]
       call      qword ptr [7FFC89DB6268]
       mov       ecx,eax
       mov       [rsp+58],rcx
       xor       ecx,ecx
       mov       [rsp+60],ecx
M04_L43:
       mov       ecx,[rsp+50]
       or        rcx,[rsp+48]
       jne       short M04_L46
       test      edi,edi
       jge       near ptr M04_L02
       mov       r15d,edi
       neg       r15d
       cmp       r15d,9
       jge       short M04_L44
       mov       ecx,r15d
       jmp       short M04_L45
M04_L44:
       mov       ecx,9
M04_L45:
       jmp       short M04_L47
M04_L46:
       mov       ebp,1
       cmp       edi,1C
       je        near ptr M04_L48
       lea       rcx,[rsp+58]
       mov       edx,edi
       call      qword ptr [7FFC89D36BF8]; System.Decimal+DecCalc.SearchScale(Buf12 ByRef, Int32)
       mov       ecx,eax
       test      ecx,ecx
       je        near ptr M04_L48
M04_L47:
       cmp       ecx,0A
       jae       near ptr M04_L53
       mov       edx,ecx
       mov       rax,7FFC82123700
       mov       r13d,[rax+rdx*4]
       add       edi,ecx
       lea       rcx,[rsp+58]
       mov       edx,r13d
       call      qword ptr [7FFC89D36C88]; System.Decimal+DecCalc.IncreaseScale(Buf12 ByRef, UInt32)
       test      eax,eax
       jne       near ptr M04_L52
       mov       rdx,[rsp+48]
       mov       ecx,r13d
       lea       rax,[rsp+28]
       mulx      rcx,r8,rcx
       mov       [rax],r8
       mov       rdx,[rsp+28]
       mov       [rsp+48],rdx
       mov       edx,[rsp+50]
       mov       eax,r13d
       imul      rdx,rax
       add       rcx,rdx
       mov       [rsp+50],rcx
       lea       rcx,[rsp+48]
       lea       rdx,[rsp+38]
       call      qword ptr [7FFC89DB6268]
       mov       edx,eax
       lea       rcx,[rsp+58]
       call      qword ptr [7FFC89D36CB8]; System.Decimal+DecCalc.Add32To96(Buf12 ByRef, UInt32)
       test      eax,eax
       jne       near ptr M04_L43
       jmp       near ptr M04_L50
M04_L48:
       cmp       dword ptr [rsp+50],0
       jl        short M04_L49
       mov       r12d,[rsp+4C]
       shr       r12d,1F
       mov       rcx,[rsp+48]
       add       rcx,rcx
       mov       [rsp+48],rcx
       mov       ecx,[rsp+50]
       lea       ecx,[r12+rcx*2]
       mov       [rsp+50],ecx
       mov       ecx,[rsp+50]
       cmp       ecx,[rsp+40]
       ja        short M04_L49
       mov       ecx,[rsp+50]
       cmp       ecx,[rsp+40]
       jne       near ptr M04_L02
       mov       rcx,[rsp+48]
       cmp       rcx,[rsp+38]
       ja        short M04_L49
       mov       rcx,[rsp+48]
       cmp       rcx,[rsp+38]
       jne       near ptr M04_L02
       test      byte ptr [rsp+58],1
       je        near ptr M04_L02
M04_L49:
       mov       rcx,[rsp+58]
       inc       rcx
       mov       [rsp+58],rcx
       test      rcx,rcx
       jne       near ptr M04_L02
       jmp       short M04_L51
M04_L50:
       mov       r8,[rsp+48]
       or        r8,[rsp+50]
       setne     r8b
       movzx     r8d,r8b
       lea       rcx,[rsp+58]
       mov       edx,edi
       call      qword ptr [7FFC89DB6220]
       mov       edi,eax
       jmp       near ptr M04_L02
M04_L51:
       mov       ecx,[rsp+60]
       inc       ecx
       mov       [rsp+60],ecx
       test      ecx,ecx
       jne       near ptr M04_L02
       lea       rcx,[rsp+58]
       mov       edx,edi
       mov       r8d,1
       call      qword ptr [7FFC89DB6220]
       mov       edi,eax
       jmp       near ptr M04_L02
M04_L52:
       mov       ecx,0F405
       mov       rdx,7FFC89604000
       call      qword ptr [7FFC898E7798]
       mov       rcx,rax
       call      qword ptr [7FFC89DB60E8]
       mov       rcx,rax
       call      qword ptr [7FFC89DB6100]
       int       3
M04_L53:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 2151
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.Decimal, System.Private.CoreLib]](System.Decimal ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateDomainExtension()
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       rcx,1AFAEC012F8
       mov       rcx,[rcx]
       cmp       qword ptr [rcx+8],0
       jne       short M00_L01
       mov       rsi,[rcx+18]
M00_L00:
       mov       edi,[rsi+8]
       mov       edx,edi
       mov       ecx,1
       test      edx,edx
       cmovle    edx,ecx
       xor       ecx,ecx
       call      qword ptr [7FFC89C8C990]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       cmp       eax,edi
       jae       short M00_L02
       mov       ecx,eax
       mov       rcx,[rsi+rcx*8+10]
       mov       [rsp+28],rcx
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+28]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L01:
       call      qword ptr [7FFC89A441B0]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       mov       rsi,rax
       jmp       short M00_L00
M00_L02:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 132
```
```assembly
; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-48],rax
       mov       ebx,ecx
       mov       esi,edx
       lea       rcx,[rbp-80]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rdx,rsp
       mov       [rbp-68],rdx
       mov       rdx,rbp
       mov       [rbp-58],rdx
       cmp       ebx,esi
       jge       near ptr M01_L04
       sub       esi,ebx
       dec       esi
       je        near ptr M01_L05
       mov       r14d,esi
       shr       r14d,1
       or        r14d,esi
       mov       edx,r14d
       shr       edx,2
       or        r14d,edx
       mov       edx,r14d
       shr       edx,4
       or        r14d,edx
       mov       edx,r14d
       shr       edx,8
       or        r14d,edx
       mov       edx,r14d
       shr       edx,10
       or        r14d,edx
       xor       edx,edx
       mov       [rbp-3C],edx
M01_L00:
       lea       rdx,[rbp-3C]
       mov       [rbp-48],rdx
       lea       rdx,[rbp-3C]
       mov       r8d,4
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89B032E8
       mov       [rbp-70],rax
       lea       rax,[M01_L01]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFD83793670
       call      rax
M01_L01:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M01_L02
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M01_L02:
       mov       rcx,[rbp-78]
       mov       [rdi+8],rcx
       test      eax,eax
       jne       short M01_L06
       xor       eax,eax
       mov       [rbp-48],rax
       mov       [rbp-48],rax
       mov       eax,r14d
       and       eax,[rbp-3C]
       cmp       eax,esi
       ja        short M01_L00
       add       eax,ebx
M01_L03:
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L04:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFC89D0F4F8]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC89A44498]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M01_L05:
       mov       eax,ebx
       jmp       short M01_L03
M01_L06:
       mov       ecx,eax
       call      qword ptr [7FFC89D0F3F0]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 342
```
```assembly
; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
M02_L00:
       mov       rsi,[rbx+8]
       test      rsi,rsi
       je        short M02_L01
       mov       ecx,[rsi+10]
       cmp       ecx,8
       jne       short M02_L03
       mov       rcx,rbx
       mov       rdx,rsi
       xor       r8d,r8d
       call      qword ptr [7FFC82DAE1B0]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ExecutionAndPublication(System.LazyHelper, Boolean)
M02_L01:
       cmp       qword ptr [rbx+8],0
       jne       short M02_L02
       mov       rax,[rbx+18]
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M02_L02:
       mov       rcx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [rax]
M02_L03:
       cmp       ecx,8
       ja        short M02_L04
       mov       ecx,ecx
       lea       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       edx,[rdx+rcx*4]
       lea       r8,[M02_L00]
       add       rdx,r8
       jmp       rdx
M02_L04:
       mov       rcx,[rsi+8]
       cmp       [rcx],ecx
       call      qword ptr [7FFC82DA4C80]
       int       3
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1A0]
       jmp       short M02_L01
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFC82DAE1A8]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ViaFactory(System.Threading.LazyThreadSafetyMode)
       jmp       short M02_L01
       mov       rcx,[rbx]
       call      qword ptr [7FFC82D8B838]
       mov       rcx,rax
       call      qword ptr [7FFC82D92EA0]
       mov       rcx,rax
       call      qword ptr [7FFC82DB4010]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1B8]
       jmp       near ptr M02_L01
       mov       rax,[rbx+10]
       test      rax,rax
       je        short M02_L05
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1B8]
       jmp       near ptr M02_L01
M02_L05:
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1C8]
       jmp       near ptr M02_L01
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8d,1
       call      qword ptr [7FFC82DAE1B0]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ExecutionAndPublication(System.LazyHelper, Boolean)
       jmp       near ptr M02_L01
; Total bytes of code 269
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateEnum()
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       mov       rbx,rcx
M00_L00:
       mov       rsi,23E01B90E10
       mov       rcx,offset MT_System.DayOfWeek
       call      00007FFCE92F2970
       add       eax,0FFFFFFFD
       cmp       eax,5
       jne       near ptr M00_L08
       mov       rcx,1FD6C8D1120
       mov       rax,[rcx]
       test      rax,rax
       je        near ptr M00_L34
M00_L01:
       mov       rcx,[rax+80]
       test      rcx,rcx
       je        near ptr M00_L06
       mov       rdx,offset MT_System.Enum+EnumInfo<System.UInt32>
       cmp       [rcx],rdx
       je        short M00_L02
       mov       rdx,offset MT_System.RuntimeType+CompositeCacheEntry
       cmp       [rcx],rdx
       jne       near ptr M00_L06
       mov       rax,[rcx+28]
       jmp       short M00_L03
M00_L02:
       mov       rax,rcx
M00_L03:
       test      rax,rax
       je        near ptr M00_L07
M00_L04:
       mov       rdi,[rax+8]
M00_L05:
       mov       rcx,rdi
       cmp       [rcx],ecx
       call      qword ptr [7FFC89CE6508]; System.Array.get_Length()
       movsxd    rdx,eax
       mov       rcx,offset MT_System.DayOfWeek[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rsi,rax
       mov       rcx,rdi
       cmp       [rcx],ecx
       call      qword ptr [7FFC89CE6508]; System.Array.get_Length()
       mov       r8d,eax
       mov       rdx,rsi
       mov       rcx,rdi
       call      qword ptr [7FFC89815050]; System.Array.Copy(System.Array, System.Array, Int32)
       mov       edi,[rsi+8]
       test      edi,edi
       je        near ptr M00_L49
       mov       edx,edi
       xor       ecx,ecx
       call      qword ptr [7FFC89C7FCF0]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       cmp       eax,edi
       jae       near ptr M00_L51
       mov       ecx,eax
       mov       ecx,[rsi+rcx*4+10]
       mov       [rsp+28],ecx
       mov       rcx,[rbx+90]
       lea       rdx,[rsp+28]
       cmp       [rcx],ecx
       call      qword ptr [7FFC89CEE328]; BenchmarkDotNet.Engines.Consumer.Consume[[System.DayOfWeek, System.Private.CoreLib]](System.DayOfWeek ByRef)
       nop
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L06:
       xor       eax,eax
       jmp       near ptr M00_L03
M00_L07:
       mov       rcx,rsi
       xor       edx,edx
       call      qword ptr [7FFC898CE040]; System.Enum.<GetEnumInfo>g__InitializeEnumInfo|5_0[[System.UInt32, System.Private.CoreLib]](System.RuntimeType, Boolean)
       jmp       near ptr M00_L04
M00_L08:
       cmp       eax,16
       ja        short M00_L09
       mov       ecx,eax
       lea       rdx,[7FFC89756550]
       mov       edx,[rdx+rcx*4]
       lea       rax,[M00_L00]
       add       rdx,rax
       jmp       rdx
M00_L09:
       call      qword ptr [7FFC89D96328]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
       mov       rcx,1FD6C8D1120
       mov       rax,[rcx]
       test      rax,rax
       je        short M00_L10
       jmp       short M00_L11
M00_L10:
       mov       rcx,rsi
       call      qword ptr [7FFC896A7C30]; System.RuntimeType.InitializeCache()
M00_L11:
       mov       rdi,[rax+80]
       test      rdi,rdi
       je        short M00_L13
       mov       rdx,rdi
       mov       rcx,offset MT_System.Enum+EnumInfo<System.Byte>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M00_L12
       jmp       short M00_L14
M00_L12:
       mov       rdx,rdi
       mov       rcx,offset MT_System.RuntimeType+CompositeCacheEntry
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M00_L13
       mov       rax,[rax+28]
       jmp       short M00_L14
M00_L13:
       xor       eax,eax
M00_L14:
       test      rax,rax
       jne       short M00_L15
       mov       rcx,rsi
       xor       edx,edx
       call      qword ptr [7FFC89D96058]
M00_L15:
       mov       rdi,[rax+8]
       jmp       near ptr M00_L05
       mov       rcx,1FD6C8D1120
       mov       rax,[rcx]
       test      rax,rax
       je        short M00_L16
       jmp       short M00_L17
M00_L16:
       mov       rcx,rsi
       call      qword ptr [7FFC896A7C30]; System.RuntimeType.InitializeCache()
M00_L17:
       mov       rdi,[rax+80]
       test      rdi,rdi
       je        short M00_L19
       mov       rdx,rdi
       mov       rcx,offset MT_System.Enum+EnumInfo<System.Byte>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M00_L18
       jmp       short M00_L20
M00_L18:
       mov       rdx,rdi
       mov       rcx,offset MT_System.RuntimeType+CompositeCacheEntry
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M00_L19
       mov       rax,[rax+28]
       jmp       short M00_L20
M00_L19:
       xor       eax,eax
M00_L20:
       test      rax,rax
       jne       short M00_L21
       mov       rcx,rsi
       xor       edx,edx
       call      qword ptr [7FFC89D96058]
M00_L21:
       mov       rdi,[rax+8]
       jmp       near ptr M00_L05
       mov       rcx,1FD6C8D1120
       mov       rax,[rcx]
       test      rax,rax
       je        short M00_L22
       jmp       short M00_L23
M00_L22:
       mov       rcx,rsi
       call      qword ptr [7FFC896A7C30]; System.RuntimeType.InitializeCache()
M00_L23:
       mov       rdi,[rax+80]
       test      rdi,rdi
       je        short M00_L25
       mov       rdx,rdi
       mov       rcx,offset MT_System.Enum+EnumInfo<System.UInt16>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M00_L24
       jmp       short M00_L26
M00_L24:
       mov       rdx,rdi
       mov       rcx,offset MT_System.RuntimeType+CompositeCacheEntry
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M00_L25
       mov       rax,[rax+28]
       jmp       short M00_L26
M00_L25:
       xor       eax,eax
M00_L26:
       test      rax,rax
       jne       short M00_L27
       mov       rcx,rsi
       xor       edx,edx
       call      qword ptr [7FFC89D960E8]
M00_L27:
       mov       rdi,[rax+8]
       jmp       near ptr M00_L05
       mov       rcx,1FD6C8D1120
       mov       rax,[rcx]
       test      rax,rax
       je        short M00_L28
       jmp       short M00_L29
M00_L28:
       mov       rcx,rsi
       call      qword ptr [7FFC896A7C30]; System.RuntimeType.InitializeCache()
M00_L29:
       mov       rdi,[rax+80]
       test      rdi,rdi
       je        short M00_L31
       mov       rdx,rdi
       mov       rcx,offset MT_System.Enum+EnumInfo<System.UInt16>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M00_L30
       jmp       short M00_L32
M00_L30:
       mov       rdx,rdi
       mov       rcx,offset MT_System.RuntimeType+CompositeCacheEntry
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M00_L31
       mov       rax,[rax+28]
       jmp       short M00_L32
M00_L31:
       xor       eax,eax
M00_L32:
       test      rax,rax
       jne       short M00_L33
       mov       rcx,rsi
       xor       edx,edx
       call      qword ptr [7FFC89D960E8]
M00_L33:
       mov       rdi,[rax+8]
       jmp       near ptr M00_L05
M00_L34:
       mov       rcx,rsi
       call      qword ptr [7FFC896A7C30]; System.RuntimeType.InitializeCache()
       jmp       near ptr M00_L01
       mov       rcx,1FD6C8D1120
       mov       rax,[rcx]
       test      rax,rax
       je        short M00_L35
       jmp       short M00_L36
M00_L35:
       mov       rcx,rsi
       call      qword ptr [7FFC896A7C30]; System.RuntimeType.InitializeCache()
M00_L36:
       mov       rdi,[rax+80]
       test      rdi,rdi
       je        short M00_L38
       mov       rdx,rdi
       mov       rcx,offset MT_System.Enum+EnumInfo<System.UInt32>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M00_L37
       jmp       short M00_L39
M00_L37:
       mov       rdx,rdi
       mov       rcx,offset MT_System.RuntimeType+CompositeCacheEntry
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M00_L38
       mov       rax,[rax+28]
       jmp       short M00_L39
M00_L38:
       xor       eax,eax
M00_L39:
       test      rax,rax
       jne       short M00_L40
       mov       rcx,rsi
       xor       edx,edx
       call      qword ptr [7FFC898CE040]; System.Enum.<GetEnumInfo>g__InitializeEnumInfo|5_0[[System.UInt32, System.Private.CoreLib]](System.RuntimeType, Boolean)
M00_L40:
       mov       rdi,[rax+8]
       jmp       near ptr M00_L05
       mov       rcx,1FD6C8D1120
       mov       rax,[rcx]
       test      rax,rax
       je        short M00_L41
       jmp       short M00_L42
M00_L41:
       mov       rcx,rsi
       call      qword ptr [7FFC896A7C30]; System.RuntimeType.InitializeCache()
M00_L42:
       mov       rdi,[rax+80]
       test      rdi,rdi
       je        short M00_L44
       mov       rdx,rdi
       mov       rcx,offset MT_System.Enum+EnumInfo<System.UInt64>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M00_L43
       jmp       short M00_L45
M00_L43:
       mov       rdx,rdi
       mov       rcx,offset MT_System.RuntimeType+CompositeCacheEntry
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M00_L44
       mov       rax,[rax+28]
       jmp       short M00_L45
M00_L44:
       xor       eax,eax
M00_L45:
       test      rax,rax
       jne       short M00_L46
       mov       rcx,rsi
       xor       edx,edx
       call      qword ptr [7FFC89D96160]
M00_L46:
       mov       rdi,[rax+8]
       jmp       near ptr M00_L05
       mov       rcx,offset MT_System.RuntimeType+IGenericCacheEntry<System.Enum+EnumInfo<System.UInt64>>
       mov       rdx,rsi
       call      qword ptr [7FFC89D96BF8]
       test      rax,rax
       jne       short M00_L47
       mov       rcx,rsi
       xor       edx,edx
       call      qword ptr [7FFC89D96160]
M00_L47:
       mov       rdi,[rax+8]
       jmp       near ptr M00_L05
       mov       rcx,offset MT_System.RuntimeType+IGenericCacheEntry<System.Enum+EnumInfo<System.UIntPtr>>
       mov       rdx,rsi
       call      qword ptr [7FFC89D96BF8]
       test      rax,rax
       jne       short M00_L48
       mov       rcx,rsi
       xor       edx,edx
       call      qword ptr [7FFC89D961C0]
M00_L48:
       mov       rdi,[rax+8]
       jmp       near ptr M00_L05
       mov       rcx,rsi
       xor       edx,edx
       call      qword ptr [7FFC89D95E48]
       mov       rdi,[rax+8]
       jmp       near ptr M00_L05
       mov       rcx,rsi
       xor       edx,edx
       call      qword ptr [7FFC89D95ED8]
       mov       rdi,[rax+8]
       jmp       near ptr M00_L05
       mov       rcx,rsi
       xor       edx,edx
       call      qword ptr [7FFC89D95EC0]
       mov       rdi,[rax+8]
       jmp       near ptr M00_L05
       mov       rcx,rsi
       xor       edx,edx
       call      qword ptr [7FFC89D96010]
       mov       rdi,[rax+8]
       jmp       near ptr M00_L05
M00_L49:
       mov       rcx,1FD6CC00100
       mov       rcx,[rcx]
       mov       rdx,1FD6CC01300
       mov       rdx,[rdx]
       mov       r8,1FD6CC01B08
       mov       r8,[r8]
       call      qword ptr [7FFC89CE64D8]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L50
       call      qword ptr [7FFC89D96C10]
       mov       rbx,rax
M00_L50:
       mov       rcx,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       rdx,rbx
       call      qword ptr [7FFC89A362E0]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L51:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1355
```
```assembly
; System.Array.get_Length()
       sub       rsp,28
       mov       eax,[rcx+8]
       test      eax,eax
       jl        short M01_L00
       add       rsp,28
       ret
M01_L00:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 22
```
```assembly
; System.Array.Copy(System.Array, System.Array, Int32)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,38
       mov       ebx,r8d
       test      rcx,rcx
       je        near ptr M02_L13
       test      rdx,rdx
       je        short M02_L00
       mov       r8,[rcx]
       cmp       r8,[rdx]
       je        near ptr M02_L17
M02_L00:
       mov       rax,[rcx]
       mov       eax,[rax+4]
       add       eax,0FFFFFFE8
       shr       eax,3
       jne       near ptr M02_L12
       xor       esi,esi
M02_L01:
       mov       rdi,rcx
M02_L02:
       test      rdx,rdx
       je        near ptr M02_L19
       mov       rcx,[rdx]
       mov       ecx,[rcx+4]
       add       ecx,0FFFFFFE8
       shr       ecx,3
       jne       near ptr M02_L14
       xor       ebp,ebp
M02_L03:
       mov       r14,rdx
M02_L04:
       test      rdi,rdi
       je        near ptr M02_L20
       test      r14,r14
       je        near ptr M02_L21
       mov       r15,[rdi]
       mov       r13,[r14]
       cmp       r15,r13
       je        short M02_L05
       mov       rcx,r15
       mov       ecx,[rcx+4]
       add       ecx,0FFFFFFE8
       shr       ecx,3
       mov       eax,1
       test      ecx,ecx
       cmove     ecx,eax
       mov       rax,r13
       mov       eax,[rax+4]
       add       eax,0FFFFFFE8
       shr       eax,3
       mov       edx,1
       test      eax,eax
       cmove     eax,edx
       cmp       ecx,eax
       jne       near ptr M02_L22
M02_L05:
       test      ebx,ebx
       jl        near ptr M02_L23
       mov       rcx,r15
       mov       ecx,[rcx+4]
       add       ecx,0FFFFFFE8
       shr       ecx,3
       jne       near ptr M02_L15
       xor       r12d,r12d
M02_L06:
       cmp       esi,r12d
       jl        near ptr M02_L24
       sub       esi,r12d
       js        near ptr M02_L25
       lea       ecx,[rsi+rbx]
       cmp       ecx,[rdi+8]
       ja        near ptr M02_L25
       mov       rcx,r13
       mov       ecx,[rcx+4]
       add       ecx,0FFFFFFE8
       shr       ecx,3
       jne       near ptr M02_L16
       xor       r12d,r12d
M02_L07:
       cmp       ebp,r12d
       jl        near ptr M02_L26
       sub       ebp,r12d
       js        near ptr M02_L27
       lea       ecx,[rbx+rbp]
       cmp       ecx,[r14+8]
       ja        near ptr M02_L27
       cmp       r15,r13
       je        short M02_L08
       mov       rcx,rdi
       mov       rdx,r14
       call      qword ptr [7FFC89CE6580]; System.Array.CanAssignArrayType(System.Array, System.Array)
       test      eax,eax
       jne       near ptr M02_L38
M02_L08:
       mov       rcx,r15
       movzx     edx,word ptr [rcx]
       mov       r8d,ebx
       imul      r8,rdx
       add       rdi,8
       mov       eax,[r15+4]
       add       rax,0FFFFFFFFFFFFFFF0
       add       rax,rdi
       mov       r10d,esi
       imul      r10,rdx
       add       r10,rax
       add       r14,8
       mov       eax,[r13+4]
       add       rax,0FFFFFFFFFFFFFFF0
       add       rax,r14
       mov       r9d,ebp
       imul      rdx,r9
       add       rdx,rax
       test      dword ptr [rcx],1000000
       jne       near ptr M02_L28
       mov       rcx,rdx
       mov       rax,r10
       mov       r9,r8
       mov       r11,rcx
       sub       r11,rax
       cmp       r11,r9
       jb        near ptr M02_L36
       mov       r11,rax
       sub       r11,rcx
       cmp       r11,r9
       jb        near ptr M02_L36
       lea       r11,[rax+r9]
       lea       r12,[rcx+r9]
       cmp       r9,10
       jbe       near ptr M02_L30
       cmp       r9,40
       ja        near ptr M02_L33
M02_L09:
       vmovups   xmm0,[rax]
       vmovups   [rcx],xmm0
       cmp       r9,20
       ja        near ptr M02_L29
M02_L10:
       vmovups   xmm0,[r11-10]
       vmovups   [r12-10],xmm0
M02_L11:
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
M02_L12:
       cdqe
       mov       esi,[rcx+rax*4+10]
       jmp       near ptr M02_L01
M02_L13:
       xor       edi,edi
       xor       esi,esi
       jmp       near ptr M02_L02
M02_L14:
       movsxd    rcx,ecx
       mov       ebp,[rdx+rcx*4+10]
       jmp       near ptr M02_L03
M02_L15:
       movsxd    rcx,ecx
       mov       r12d,[rdi+rcx*4+10]
       jmp       near ptr M02_L06
M02_L16:
       movsxd    rcx,ecx
       mov       r12d,[r14+rcx*4+10]
       jmp       near ptr M02_L07
M02_L17:
       cmp       dword ptr [r8+4],18
       jne       near ptr M02_L00
       cmp       ebx,[rcx+8]
       ja        near ptr M02_L00
       cmp       ebx,[rdx+8]
       ja        near ptr M02_L00
       mov       eax,ebx
       movzx     r10d,word ptr [r8]
       imul      r10,rax
       add       rcx,10
       mov       rax,rcx
       lea       rcx,[rdx+10]
       test      dword ptr [r8],1000000
       je        short M02_L18
       mov       rdx,rax
       mov       r8,r10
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
       jmp       qword ptr [7FFC896A57A0]; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
M02_L18:
       mov       rdx,rax
       mov       r8,r10
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M02_L11
M02_L19:
       xor       r14d,r14d
       xor       ebp,ebp
       jmp       near ptr M02_L04
M02_L20:
       mov       ecx,12D
       mov       rdx,7FFC895E4000
       call      qword ptr [7FFC898C7798]
       mov       rcx,rax
       call      qword ptr [7FFC89D94C78]
       int       3
M02_L21:
       mov       ecx,145
       mov       rdx,7FFC895E4000
       call      qword ptr [7FFC898C7798]
       mov       rcx,rax
       call      qword ptr [7FFC89D94C78]
       int       3
M02_L22:
       mov       rcx,offset MT_System.RankException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFC89D96388]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC89D963A0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M02_L23:
       mov       ecx,0B3
       mov       rdx,7FFC895E4000
       call      qword ptr [7FFC898C7798]
       mov       rdx,rax
       mov       ecx,ebx
       call      qword ptr [7FFC89D94C48]
       int       3
M02_L24:
       mov       ecx,167
       mov       rdx,7FFC895E4000
       call      qword ptr [7FFC898C7798]
       mov       r8,rax
       mov       edx,r12d
       mov       ecx,esi
       call      qword ptr [7FFC89D96358]
       int       3
M02_L25:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFC89D963B8]
       mov       rsi,rax
       mov       ecx,12D
       mov       rdx,7FFC895E4000
       call      qword ptr [7FFC898C7798]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFC89A36388]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M02_L26:
       mov       ecx,17F
       mov       rdx,7FFC895E4000
       call      qword ptr [7FFC898C7798]
       mov       r8,rax
       mov       edx,r12d
       mov       ecx,ebp
       call      qword ptr [7FFC89D96358]
       int       3
M02_L27:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFC89D963D0]
       mov       rsi,rax
       mov       ecx,145
       mov       rdx,7FFC895E4000
       call      qword ptr [7FFC898C7798]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFC89A36388]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M02_L28:
       mov       rcx,rdx
       mov       rdx,r10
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
       jmp       qword ptr [7FFC896A57A0]; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
M02_L29:
       vmovups   xmm0,[rax+10]
       vmovups   [rcx+10],xmm0
       cmp       r9,30
       jbe       near ptr M02_L10
       vmovups   xmm0,[rax+20]
       vmovups   [rcx+20],xmm0
       jmp       near ptr M02_L10
M02_L30:
       test      r8b,18
       je        short M02_L31
       mov       r10,[r10]
       mov       [rdx],r10
       mov       rdx,[r11-8]
       mov       [r12-8],rdx
       jmp       near ptr M02_L11
M02_L31:
       test      r8b,4
       je        short M02_L32
       mov       r8d,[r10]
       mov       [rdx],r8d
       mov       r10d,[r11-4]
       mov       [r12-4],r10d
       jmp       near ptr M02_L11
M02_L32:
       test      r8,r8
       je        near ptr M02_L11
       movzx     r10d,byte ptr [r10]
       mov       [rdx],r10b
       test      r8b,2
       je        near ptr M02_L11
       movsx     rdx,word ptr [r11-2]
       mov       [r12-2],dx
       jmp       near ptr M02_L11
M02_L33:
       cmp       r9,800
       ja        near ptr M02_L37
       cmp       r9,100
       jb        short M02_L34
       mov       rax,rdx
       and       rax,3F
       mov       r9,rax
       neg       r9
       add       r9,40
       vmovdqu   ymm0,ymmword ptr [r10]
       vmovdqu   ymmword ptr [rdx],ymm0
       vmovdqu   ymm0,ymmword ptr [r10+20]
       vmovdqu   ymmword ptr [rdx+20],ymm0
       lea       rax,[r10+r9]
       lea       rcx,[rdx+r9]
       sub       r8,r9
       mov       r9,r8
M02_L34:
       mov       r10,r9
       shr       r10,6
M02_L35:
       vmovdqu   ymm0,ymmword ptr [rax]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rax+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       add       rax,40
       dec       r10
       jne       short M02_L35
       and       r9,3F
       cmp       r9,10
       ja        near ptr M02_L09
       jmp       near ptr M02_L10
M02_L36:
       cmp       rdx,r10
       jne       short M02_L37
       cmp       [r10],r10b
       jmp       near ptr M02_L11
M02_L37:
       cmp       [rdx],dl
       cmp       [r10],r10b
       mov       rcx,rdx
       mov       rdx,r10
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
       jmp       qword ptr [7FFC896A66E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
M02_L38:
       mov       [rsp+20],ebx
       mov       [rsp+28],eax
       mov       rcx,rdi
       mov       edx,esi
       mov       r8,r14
       mov       r9d,ebp
       call      qword ptr [7FFC89D96418]
       jmp       near ptr M02_L11
; Total bytes of code 1410
```
```assembly
; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-48],rax
       mov       ebx,ecx
       mov       esi,edx
       lea       rcx,[rbp-80]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rdx,rsp
       mov       [rbp-68],rdx
       mov       rdx,rbp
       mov       [rbp-58],rdx
       cmp       ebx,esi
       jge       near ptr M03_L04
       sub       esi,ebx
       dec       esi
       je        near ptr M03_L05
       mov       r14d,esi
       shr       r14d,1
       or        r14d,esi
       mov       edx,r14d
       shr       edx,2
       or        r14d,edx
       mov       edx,r14d
       shr       edx,4
       or        r14d,edx
       mov       edx,r14d
       shr       edx,8
       or        r14d,edx
       mov       edx,r14d
       shr       edx,10
       or        r14d,edx
       xor       edx,edx
       mov       [rbp-3C],edx
M03_L00:
       lea       rdx,[rbp-3C]
       mov       [rbp-48],rdx
       lea       rdx,[rbp-3C]
       mov       r8d,4
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89AF32E8
       mov       [rbp-70],rax
       lea       rax,[M03_L01]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFD83793670
       call      rax
M03_L01:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M03_L02
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M03_L02:
       mov       rcx,[rbp-78]
       mov       [rdi+8],rcx
       test      eax,eax
       jne       short M03_L06
       xor       eax,eax
       mov       [rbp-48],rax
       mov       [rbp-48],rax
       mov       eax,r14d
       and       eax,[rbp-3C]
       cmp       eax,esi
       ja        short M03_L00
       add       eax,ebx
M03_L03:
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M03_L04:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFC89D964D8]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC89A34498]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M03_L05:
       mov       eax,ebx
       jmp       short M03_L03
M03_L06:
       mov       ecx,eax
       call      qword ptr [7FFC89D94E88]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 342
```
```assembly
; BenchmarkDotNet.Engines.Consumer.Consume[[System.DayOfWeek, System.Private.CoreLib]](System.DayOfWeek ByRef)
       mov       rcx,rdx
       jmp       qword ptr [7FFC89CEE370]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.DayOfWeek, System.Private.CoreLib]](System.DayOfWeek ByRef)
; Total bytes of code 9
```
```assembly
; System.Enum.<GetEnumInfo>g__InitializeEnumInfo|5_0[[System.UInt32, System.Private.CoreLib]](System.RuntimeType, Boolean)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0A8
       vzeroupper
       lea       rbp,[rsp+0E0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       xor       eax,eax
       mov       [rbp-40],rax
       mov       rbx,rcx
       mov       esi,edx
       lea       rcx,[rbp-98]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rcx,rsp
       mov       [rbp-80],rcx
       mov       rcx,rbp
       mov       [rbp-70],rcx
       test      sil,sil
       jne       near ptr M05_L04
       mov       rcx,[rbx+10]
       test      rcx,rcx
       je        near ptr M05_L09
       mov       rax,[rcx]
       test      rax,rax
       je        near ptr M05_L09
M05_L00:
       mov       rdx,[rax+80]
       test      rdx,rdx
       je        short M05_L03
       mov       rcx,[rdx]
       mov       rax,offset MT_System.Enum+EnumInfo<System.UInt32>
       cmp       rcx,rax
       je        short M05_L01
       mov       rax,offset MT_System.RuntimeType+CompositeCacheEntry
       cmp       rcx,rax
       jne       short M05_L03
       mov       rax,[rdx+28]
       test      rax,rax
       je        short M05_L03
       jmp       short M05_L02
M05_L01:
       mov       rax,rdx
M05_L02:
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
M05_L03:
       mov       rdx,rbx
       mov       rcx,offset MT_System.RuntimeType+IGenericCacheEntry<System.Enum+EnumInfo<System.UInt32>>
       call      qword ptr [7FFC896AC4F8]; System.RuntimeType+IGenericCacheEntry`1[[System.__Canon, System.Private.CoreLib]].CreateAndCache(System.RuntimeType)
       jmp       short M05_L02
M05_L04:
       mov       [rbp+10],rbx
       mov       [rbp-50],rbx
       xor       ecx,ecx
       mov       [rbp-40],rcx
       mov       [rbp-48],rcx
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rbp-60],xmm0
       lea       rcx,[rbp-50]
       mov       [rbp-60],rcx
       mov       rcx,[rbp-50]
       test      rcx,rcx
       je        near ptr M05_L10
       mov       rcx,[rcx+18]
M05_L05:
       mov       [rbp-58],rcx
       vmovups   xmm0,[rbp-60]
       vmovups   [rbp-0A8],xmm0
       lea       rcx,[rbp-0A8]
       lea       rdx,[rbp-40]
       lea       r8,[rbp-48]
       mov       r9d,1
       mov       rax,7FFC895E4EE8
       mov       [rbp-88],rax
       lea       rax,[M05_L06]
       mov       [rbp-78],rax
       lea       rax,[rbp-98]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFCE9241C20
       call      rax
M05_L06:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M05_L07
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M05_L07:
       mov       rcx,[rbp-90]
       mov       [rdi+8],rcx
       mov       rcx,[rbp-50]
       cmp       [rcx],cl
       mov       rdx,23E01B85F08
       xor       r8d,r8d
       call      qword ptr [7FFC8981F7E0]; System.Reflection.CustomAttribute.IsDefined(System.RuntimeType, System.RuntimeType, Boolean)
       mov       ebx,eax
       mov       rcx,offset MT_System.Enum+EnumInfo<System.UInt32>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdi,[rbp-40]
       mov       r14,[rbp-48]
       mov       [rsi+18],bl
       lea       rcx,[rsi+8]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[rsi+10]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,rdi
       call      qword ptr [7FFC898CE130]; System.Enum.AreSorted[[System.UInt32, System.Private.CoreLib]](UInt32[])
       test      eax,eax
       jne       short M05_L08
       test      rdi,rdi
       je        short M05_L11
       mov       edx,[rdi+8]
       mov       [rsp+20],edx
       xor       edx,edx
       mov       [rsp+28],rdx
       mov       rdx,rdi
       mov       r8,r14
       mov       rcx,7FFC899DE490
       xor       r9d,r9d
       call      qword ptr [7FFC898CE100]
M05_L08:
       mov       rcx,rdi
       call      qword ptr [7FFC898CE148]; System.Enum.AreSequentialFromZero[[System.UInt32, System.Private.CoreLib]](UInt32[])
       mov       [rsi+19],al
       xor       r8d,r8d
       mov       [rbp-40],r8
       mov       [rbp-48],r8
       mov       rbx,[rbp+10]
       cmp       [rbx],bl
       mov       r8,rsi
       mov       rdx,rbx
       mov       rcx,offset MT_System.RuntimeType+IGenericCacheEntry<System.Enum+EnumInfo<System.UInt32>>
       call      qword ptr [7FFC898CE160]; System.RuntimeType+IGenericCacheEntry`1[[System.__Canon, System.Private.CoreLib]].Replace(System.RuntimeType, System.__Canon)
       mov       rax,rsi
       jmp       near ptr M05_L02
M05_L09:
       mov       rcx,rbx
       call      qword ptr [7FFC896A7C30]; System.RuntimeType.InitializeCache()
       jmp       near ptr M05_L00
M05_L10:
       xor       ecx,ecx
       jmp       near ptr M05_L05
M05_L11:
       mov       ecx,48
       call      qword ptr [7FFC898CC228]
       int       3
; Total bytes of code 617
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
       je        near ptr M06_L08
M06_L00:
       mov       rcx,[rbx+10]
       mov       rdx,[rcx]
       mov       rdi,rdx
       test      rdi,rdi
       je        short M06_L01
       mov       rcx,offset MT_System.RuntimeType+RuntimeTypeCache
       cmp       [rdi],rcx
       jne       near ptr M06_L09
M06_L01:
       test      rdi,rdi
       jne       near ptr M06_L07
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
       call      00007FFCE92DC870
       mov       r14,rax
       test      r14,r14
       je        near ptr M06_L10
M06_L02:
       mov       rax,[r14+8]
       test      rax,rax
       jne       near ptr M06_L05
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
       mov       rax,7FFC897E1B50
       mov       [rbp-78],rax
       lea       rax,[M06_L03]
       mov       [rbp-68],rax
       lea       rax,[rbp-88]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFCE91BD790
       call      rax
M06_L03:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M06_L04
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M06_L04:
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
M06_L05:
       cmp       rax,rbx
       sete      cl
       mov       rdi,[rbp-0A0]
       mov       [rdi+9C],cl
       mov       rcx,[rbx+10]
       mov       rdx,rdi
       xor       r8d,r8d
       call      00007FFCE92FC2E0
       mov       rdx,rax
       test      rdx,rdx
       je        short M06_L06
       mov       rcx,offset MT_System.RuntimeType+RuntimeTypeCache
       cmp       [rdx],rcx
       jne       short M06_L11
M06_L06:
       test      rdx,rdx
       cmovne    rdi,rdx
M06_L07:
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
M06_L08:
       mov       [rbp-40],rbx
       lea       rcx,[rbp-40]
       mov       edx,1
       call      qword ptr [7FFC89D96E08]; System.RuntimeTypeHandle.GetGCHandle(System.Runtime.InteropServices.GCHandleType)
       mov       rdx,rax
       lea       rcx,[rbx+10]
       xor       eax,eax
       lock cmpxchg [rcx],rdx
       test      rax,rax
       je        near ptr M06_L00
       lea       rcx,[rbp-40]
       call      qword ptr [7FFC89D958C0]
       jmp       near ptr M06_L00
M06_L09:
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastClass(Void*, System.Object)
       int       3
M06_L10:
       mov       [rbp+10],rbx
       mov       rcx,rbx
       call      qword ptr [7FFC896A7C78]; System.RuntimeTypeHandle.<GetModule>g__GetModuleWorker|48_0(System.RuntimeType)
       mov       r14,rax
       mov       rbx,[rbp+10]
       jmp       near ptr M06_L02
M06_L11:
       mov       rdx,rax
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastClass(Void*, System.Object)
       int       3
; Total bytes of code 566
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rdx,rdx
       je        short M07_L00
       cmp       [rdx],rcx
       jne       short M07_L01
M07_L00:
       mov       rax,rdx
       ret
M07_L01:
       mov       rax,[rdx]
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M07_L00
M07_L02:
       test      rax,rax
       je        short M07_L03
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M07_L00
       test      rax,rax
       je        short M07_L03
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M07_L00
       test      rax,rax
       je        short M07_L03
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M07_L00
       test      rax,rax
       je        short M07_L03
       mov       rax,[rax+10]
       cmp       rax,rcx
       je        short M07_L00
       jmp       short M07_L02
M07_L03:
       xor       edx,edx
       jmp       short M07_L00
; Total bytes of code 88
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateFirstName()
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       rcx,20A9AC01310
       mov       rcx,[rcx]
       cmp       qword ptr [rcx+8],0
       jne       short M00_L01
       mov       rsi,[rcx+18]
M00_L00:
       mov       edi,[rsi+8]
       mov       edx,edi
       mov       ecx,1
       test      edx,edx
       cmovle    edx,ecx
       xor       ecx,ecx
       call      qword ptr [7FFC89C8C978]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       cmp       eax,edi
       jae       short M00_L02
       mov       ecx,eax
       mov       rcx,[rsi+rcx*8+10]
       mov       [rsp+28],rcx
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+28]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L01:
       call      qword ptr [7FFC89A441B0]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       mov       rsi,rax
       jmp       short M00_L00
M00_L02:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 132
```
```assembly
; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-48],rax
       mov       ebx,ecx
       mov       esi,edx
       lea       rcx,[rbp-80]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rdx,rsp
       mov       [rbp-68],rdx
       mov       rdx,rbp
       mov       [rbp-58],rdx
       cmp       ebx,esi
       jge       near ptr M01_L04
       sub       esi,ebx
       dec       esi
       je        near ptr M01_L05
       mov       r14d,esi
       shr       r14d,1
       or        r14d,esi
       mov       edx,r14d
       shr       edx,2
       or        r14d,edx
       mov       edx,r14d
       shr       edx,4
       or        r14d,edx
       mov       edx,r14d
       shr       edx,8
       or        r14d,edx
       mov       edx,r14d
       shr       edx,10
       or        r14d,edx
       xor       edx,edx
       mov       [rbp-3C],edx
M01_L00:
       lea       rdx,[rbp-3C]
       mov       [rbp-48],rdx
       lea       rdx,[rbp-3C]
       mov       r8d,4
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89B032E8
       mov       [rbp-70],rax
       lea       rax,[M01_L01]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFD83793670
       call      rax
M01_L01:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M01_L02
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M01_L02:
       mov       rcx,[rbp-78]
       mov       [rdi+8],rcx
       test      eax,eax
       jne       short M01_L06
       xor       eax,eax
       mov       [rbp-48],rax
       mov       [rbp-48],rax
       mov       eax,r14d
       and       eax,[rbp-3C]
       cmp       eax,esi
       ja        short M01_L00
       add       eax,ebx
M01_L03:
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L04:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFC89D0F4E0]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC89A44498]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M01_L05:
       mov       eax,ebx
       jmp       short M01_L03
M01_L06:
       mov       ecx,eax
       call      qword ptr [7FFC89D0F3D8]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 342
```
```assembly
; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
M02_L00:
       mov       rsi,[rbx+8]
       test      rsi,rsi
       je        short M02_L01
       mov       ecx,[rsi+10]
       cmp       ecx,8
       jne       short M02_L03
       mov       rcx,rbx
       mov       rdx,rsi
       xor       r8d,r8d
       call      qword ptr [7FFC82DAE1B0]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ExecutionAndPublication(System.LazyHelper, Boolean)
M02_L01:
       cmp       qword ptr [rbx+8],0
       jne       short M02_L02
       mov       rax,[rbx+18]
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M02_L02:
       mov       rcx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [rax]
M02_L03:
       cmp       ecx,8
       ja        short M02_L04
       mov       ecx,ecx
       lea       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       edx,[rdx+rcx*4]
       lea       r8,[M02_L00]
       add       rdx,r8
       jmp       rdx
M02_L04:
       mov       rcx,[rsi+8]
       cmp       [rcx],ecx
       call      qword ptr [7FFC82DA4C80]
       int       3
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1A0]
       jmp       short M02_L01
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFC82DAE1A8]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ViaFactory(System.Threading.LazyThreadSafetyMode)
       jmp       short M02_L01
       mov       rcx,[rbx]
       call      qword ptr [7FFC82D8B838]
       mov       rcx,rax
       call      qword ptr [7FFC82D92EA0]
       mov       rcx,rax
       call      qword ptr [7FFC82DB4010]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1B8]
       jmp       near ptr M02_L01
       mov       rax,[rbx+10]
       test      rax,rax
       je        short M02_L05
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1B8]
       jmp       near ptr M02_L01
M02_L05:
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1C8]
       jmp       near ptr M02_L01
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8d,1
       call      qword ptr [7FFC82DAE1B0]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ExecutionAndPublication(System.LazyHelper, Boolean)
       jmp       near ptr M02_L01
; Total bytes of code 269
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateGuid()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,78
       vzeroupper
       lea       rbp,[rsp+0B0]
       xor       eax,eax
       mov       [rbp-48],rax
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       lea       rcx,[rbp-90]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rcx,rsp
       mov       [rbp-78],rcx
       mov       rcx,rbp
       mov       [rbp-68],rcx
       lea       rcx,[rbp-48]
       mov       rax,7FFC899E1FF0
       mov       [rbp-80],rax
       lea       rax,[M00_L00]
       mov       [rbp-70],rax
       lea       rax,[rbp-90]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFD85198980
       call      rax
M00_L00:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M00_L01
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M00_L01:
       mov       rcx,[rbp-88]
       mov       [rsi+8],rcx
       test      eax,eax
       jne       short M00_L02
       vmovups   xmm0,[rbp-48]
       vmovups   [rbp-58],xmm0
       mov       rbx,[rbp+10]
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rbp-58]
       call      qword ptr [7FFC89D070F0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.Guid, System.Private.CoreLib]](System.Guid ByRef)
       nop
       add       rsp,78
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L02:
       mov       ecx,eax
       call      qword ptr [7FFC89D0F318]
       int       3
; Total bytes of code 220
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.Guid, System.Private.CoreLib]](System.Guid ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateHashString()
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       ecx,20
       call      qword ptr [7FFC89A4EB98]; DotNetTips.Spargine.Tester.RandomData.GenerateHashString(Int32)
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
; DotNetTips.Spargine.Tester.RandomData.GenerateHashString(Int32)
; 		length = length.ArgumentInRange(min: 1, max: 128, defaultValue: 32);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		var byteCount = (length + 1) / 2;
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		Span<byte> bytes = stackalloc byte[byteCount];
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		RandomNumberGenerator.Fill(bytes);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		return Convert.ToHexStringLower(bytes)[..length];
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0A8
       vzeroupper
       lea       rbp,[rsp+20]
       xor       eax,eax
       mov       [rbp+18],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp+20],ymm4
       vmovdqu   ymmword ptr [rbp+40],ymm4
       vmovdqu   ymmword ptr [rbp+60],ymm4
       mov       [rbp+80],rax
       mov       rax,0B5E7C7547C82
       mov       [rbp+8],rax
       mov       ebx,ecx
       lea       rcx,[rbp+28]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rcx,rsp
       mov       [rbp+40],rcx
       mov       rcx,rbp
       mov       [rbp+50],rcx
       mov       byte ptr [rbp+80],1
       mov       dword ptr [rbp+84],20
       xor       ecx,ecx
       cmp       ebx,80
       setle     al
       movzx     eax,al
       test      ebx,ebx
       cmovg     ecx,eax
       test      ecx,ecx
       je        near ptr M01_L14
M01_L00:
       mov       edi,ebx
       add       edi,1
       jo        near ptr M01_L24
       mov       r14d,edi
       shr       r14d,1F
       add       edi,r14d
       sar       edi,1
       mov       edx,edi
       mov       r14,rdx
       test      r14,r14
       je        short M01_L02
       add       r14,0F
       shr       r14,4
       add       rsp,20
M01_L01:
       push      0
       push      0
       dec       r14
       jne       short M01_L01
       sub       rsp,20
       lea       r14,[rsp+20]
M01_L02:
       test      edi,edi
       jl        near ptr M01_L17
       mov       [rbp+10],r14
       test      edi,edi
       jle       short M01_L05
       mov       rdx,r14
       mov       [rbp+78],rdx
       mov       r8d,edi
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89B032E8
       mov       [rbp+38],rax
       lea       rax,[M01_L03]
       mov       [rbp+48],rax
       lea       rax,[rbp+28]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFD83793670
       call      rax
M01_L03:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M01_L04
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M01_L04:
       mov       rcx,[rbp+30]
       mov       [rsi+8],rcx
       test      eax,eax
       jne       near ptr M01_L18
       xor       eax,eax
       mov       [rbp+78],rax
       mov       r14,[rbp+10]
M01_L05:
       xor       ecx,ecx
       mov       [rbp+78],rcx
       test      edi,edi
       je        near ptr M01_L19
       cmp       edi,3FFFFFFF
       jl        short M01_L06
       cmp       edi,3FFFFFFF
       jg        near ptr M01_L20
M01_L06:
       mov       rcx,23ACA401F48
       mov       rsi,[rcx]
       lea       r15d,[rdi+rdi]
       mov       [rbp+60],r14
       mov       [rbp+68],edi
       mov       dword ptr [rbp+70],2020
       test      rsi,rsi
       jne       short M01_L07
       mov       rcx,offset MT_System.Buffers.SpanAction<System.Char, System.HexConverter+SpanCasingPair>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,23ACA401F40
       mov       rdx,[rcx]
       lea       rcx,[rsi+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,offset System.HexConverter+<>c.<ToString>b__7_0(System.Span`1<Char>, SpanCasingPair)
       mov       [rsi+18],rcx
       mov       rcx,23ACA401F48
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
M01_L07:
       test      r15d,r15d
       jle       near ptr M01_L12
       mov       edx,r15d
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       rdi,rax
       cmp       [rdi],dil
       lea       rdx,[rdi+0C]
       mov       [rbp+18],rdx
       mov       [rbp+20],r15d
       lea       rdx,[rbp+18]
       lea       r8,[rbp+60]
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
M01_L08:
       mov       rcx,rdi
M01_L09:
       mov       r8d,[rcx+8]
       cmp       r8d,ebx
       jb        near ptr M01_L21
       test      ebx,ebx
       je        near ptr M01_L22
       cmp       r8d,ebx
       jne       near ptr M01_L23
       mov       rax,rcx
M01_L10:
       mov       r8,0B5E7C7547C82
       cmp       [rbp+8],r8
       je        short M01_L11
       call      CORINFO_HELP_FAIL_FAST
M01_L11:
       nop
       lea       rsp,[rbp+88]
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
       test      r15d,r15d
       je        short M01_L13
       mov       ecx,28
       call      qword ptr [7FFC898D78D0]
       int       3
M01_L13:
       mov       rdi,27B5F540008
       jmp       short M01_L08
M01_L14:
       movzx     ecx,byte ptr [rbp+80]
       test      cl,cl
       je        short M01_L15
       lea       rcx,[rbp+80]
       call      qword ptr [7FFC89C8FFA8]
       mov       ebx,eax
       jmp       near ptr M01_L00
M01_L15:
       call      qword ptr [7FFC89C8FFC0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M01_L16
       call      qword ptr [7FFC89DA6EE0]
       mov       rbx,rax
M01_L16:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,27B5F542288
       call      qword ptr [7FFC898DDB60]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M01_L17:
       call      qword ptr [7FFC89827198]
       int       3
M01_L18:
       mov       ecx,eax
       call      qword ptr [7FFC89DA56C8]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M01_L19:
       mov       rcx,27B5F540008
       jmp       near ptr M01_L09
M01_L20:
       mov       ecx,11AD
       mov       rdx,7FFC895F4000
       call      qword ptr [7FFC898D7798]
       mov       r8,rax
       mov       ecx,edi
       mov       edx,3FFFFFFF
       call      qword ptr [7FFC89DA6028]
       int       3
M01_L21:
       mov       r8d,ebx
       xor       edx,edx
       call      qword ptr [7FFC89DA5DA0]
       int       3
M01_L22:
       mov       rax,27B5F540008
       jmp       near ptr M01_L10
M01_L23:
       mov       r8d,ebx
       xor       edx,edx
       call      qword ptr [7FFC89DA6EB0]
       jmp       near ptr M01_L10
M01_L24:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 874
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateInteger()
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       ecx,80000000
       mov       edx,7FFFFFFF
       call      qword ptr [7FFC89D14690]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       mov       rcx,[rbx+90]
       mov       [rcx+38],eax
       add       rsp,20
       pop       rbx
       ret
; Total bytes of code 40
```
```assembly
; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-48],rax
       mov       ebx,ecx
       mov       esi,edx
       lea       rcx,[rbp-80]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rdx,rsp
       mov       [rbp-68],rdx
       mov       rdx,rbp
       mov       [rbp-58],rdx
       cmp       ebx,esi
       jge       near ptr M01_L04
       sub       esi,ebx
       dec       esi
       je        near ptr M01_L05
       mov       r14d,esi
       shr       r14d,1
       or        r14d,esi
       mov       edx,r14d
       shr       edx,2
       or        r14d,edx
       mov       edx,r14d
       shr       edx,4
       or        r14d,edx
       mov       edx,r14d
       shr       edx,8
       or        r14d,edx
       mov       edx,r14d
       shr       edx,10
       or        r14d,edx
       xor       edx,edx
       mov       [rbp-3C],edx
M01_L00:
       lea       rdx,[rbp-3C]
       mov       [rbp-48],rdx
       lea       rdx,[rbp-3C]
       mov       r8d,4
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89AF32E8
       mov       [rbp-70],rax
       lea       rax,[M01_L01]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFD83793670
       call      rax
M01_L01:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M01_L02
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M01_L02:
       mov       rcx,[rbp-78]
       mov       [rdi+8],rcx
       test      eax,eax
       jne       short M01_L06
       xor       eax,eax
       mov       [rbp-48],rax
       mov       [rbp-48],rax
       mov       eax,r14d
       and       eax,[rbp-3C]
       cmp       eax,esi
       ja        short M01_L00
       add       eax,ebx
M01_L03:
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L04:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFC89D96058]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC89A34498]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M01_L05:
       mov       eax,ebx
       jmp       short M01_L03
M01_L06:
       mov       ecx,eax
       call      qword ptr [7FFC89D95650]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 342
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateIPv4Address()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0D8
       vzeroupper
       lea       rbp,[rsp+110]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-0D0],ymm4
       vmovdqu   ymmword ptr [rbp-0B0],ymm4
       vmovdqu   ymmword ptr [rbp-90],ymm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       mov       rax,0F45A8BED1FA7
       mov       [rbp-40],rax
       mov       rbx,rcx
       lea       rcx,[rbp-0C0]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rdx,rsp
       mov       [rbp-0A8],rdx
       mov       rdx,rbp
       mov       [rbp-98],rdx
       mov       [rbp-0E0],rbx
       lea       rdi,[rbp-48]
       mov       [rbp-0D8],rdi
       mov       [rbp-80],rdi
       mov       rdx,rdi
       xor       ecx,ecx
       mov       r8d,4
       mov       r9d,2
       mov       rax,7FFC89AE32E8
       mov       [rbp-0B0],rax
       lea       rax,[M00_L00]
       mov       [rbp-0A0],rax
       lea       rax,[rbp-0C0]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFD83793670
       call      rax
M00_L00:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M00_L01
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M00_L01:
       mov       rcx,[rbp-0B8]
       mov       [rsi+8],rcx
       test      eax,eax
       jne       near ptr M00_L09
       xor       ecx,ecx
       mov       [rbp-80],rcx
       mov       [rbp-70],rcx
       mov       rcx,1F354800C88
       mov       rbx,[rcx]
       mov       rcx,1F354800C90
       mov       rsi,[rcx]
       mov       rcx,gs:[58]
       mov       rcx,[rcx+40]
       cmp       dword ptr [rcx+238],3
       jle       near ptr M00_L10
       mov       rcx,[rcx+240]
       mov       rax,[rcx+18]
       test      rax,rax
       je        near ptr M00_L10
M00_L02:
       mov       rcx,[rax+10]
       test      rcx,rcx
       je        near ptr M00_L12
       mov       eax,[rcx+8]
       cmp       eax,4
       jle       near ptr M00_L12
       mov       rdi,[rcx+50]
       test      rdi,rdi
       je        near ptr M00_L12
       xor       eax,eax
       mov       [rcx+50],rax
       cmp       byte ptr [rsi+9D],0
       jne       near ptr M00_L11
M00_L03:
       mov       [rbp-68],rdi
       lea       rdx,[rdi+10]
       mov       ecx,[rdi+8]
       mov       [rbp-58],rdx
       mov       [rbp-50],ecx
       xor       edx,edx
       mov       [rbp-60],edx
       mov       byte ptr [rbp-5C],0
       mov       rdi,[rbp-0D8]
       movzx     edx,byte ptr [rdi]
       lea       rcx,[rbp-70]
       call      qword ptr [7FFC89CF6CB8]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.Byte, System.Private.CoreLib]](Byte)
       mov       ecx,[rbp-60]
       mov       edx,[rbp-50]
       cmp       ecx,edx
       ja        near ptr M00_L29
       mov       rax,[rbp-58]
       mov       r8d,ecx
       lea       rax,[rax+r8*2]
       sub       edx,ecx
       je        near ptr M00_L26
       mov       rbx,233E9940658
       mov       word ptr [rax],2E
       mov       ecx,[rbp-60]
       inc       ecx
       mov       [rbp-60],ecx
M00_L04:
       movzx     edx,byte ptr [rdi+1]
       lea       rcx,[rbp-70]
       call      qword ptr [7FFC89CF6CB8]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.Byte, System.Private.CoreLib]](Byte)
       mov       ecx,[rbp-60]
       mov       edx,[rbp-50]
       cmp       ecx,edx
       ja        near ptr M00_L29
       mov       rax,[rbp-58]
       mov       r8d,ecx
       lea       rax,[rax+r8*2]
       sub       edx,ecx
       je        near ptr M00_L27
       mov       word ptr [rax],2E
       mov       ecx,[rbp-60]
       inc       ecx
       mov       [rbp-60],ecx
M00_L05:
       movzx     edx,byte ptr [rdi+2]
       lea       rcx,[rbp-70]
       call      qword ptr [7FFC89CF6CB8]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.Byte, System.Private.CoreLib]](Byte)
       mov       ecx,[rbp-60]
       mov       edx,[rbp-50]
       cmp       ecx,edx
       ja        near ptr M00_L29
       mov       rax,[rbp-58]
       mov       r8d,ecx
       lea       rax,[rax+r8*2]
       sub       edx,ecx
       je        near ptr M00_L28
       mov       word ptr [rax],2E
       mov       ecx,[rbp-60]
       inc       ecx
       mov       [rbp-60],ecx
M00_L06:
       movzx     edx,byte ptr [rdi+3]
       lea       rcx,[rbp-70]
       call      qword ptr [7FFC89CF6CB8]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.Byte, System.Private.CoreLib]](Byte)
       mov       ecx,[rbp-60]
       cmp       ecx,[rbp-50]
       ja        near ptr M00_L29
       mov       rax,[rbp-58]
       mov       [rbp-0D0],rax
       mov       [rbp-0C8],ecx
       lea       rcx,[rbp-0D0]
       call      System.String.Ctor(System.ReadOnlySpan`1<Char>)
       mov       rbx,rax
       mov       rdx,[rbp-68]
       xor       ecx,ecx
       mov       [rbp-68],rcx
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-58],xmm0
       mov       [rbp-60],ecx
       test      rdx,rdx
       je        short M00_L07
       mov       rcx,1F354800C88
       mov       rcx,[rcx]
       xor       r8d,r8d
       call      qword ptr [7FFC8995FB50]; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
M00_L07:
       mov       [rbp-88],rbx
       mov       rbx,[rbp-0E0]
       mov       rbx,[rbx+90]
       mov       rdx,[rbp-88]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       mov       r8,0F45A8BED1FA7
       cmp       [rbp-40],r8
       je        short M00_L08
       call      CORINFO_HELP_FAIL_FAST
M00_L08:
       nop
       add       rsp,0D8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L09:
       mov       ecx,eax
       call      qword ptr [7FFC89D856C8]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M00_L10:
       mov       ecx,3
       call      qword ptr [7FFC89D857E8]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       near ptr M00_L02
M00_L11:
       mov       rcx,rdi
       call      qword ptr [7FFC89ADD890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r14d,eax
       mov       r15d,[rdi+8]
       mov       rcx,rbx
       call      qword ptr [7FFC89ADD890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       dword ptr [rsp+20],4
       mov       edx,r14d
       mov       r8d,r15d
       mov       rcx,rsi
       call      qword ptr [7FFC89D86058]
       jmp       near ptr M00_L03
M00_L12:
       mov       rcx,[rbx+10]
       cmp       dword ptr [rcx+8],4
       jle       near ptr M00_L24
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        near ptr M00_L23
       mov       rdi,[rcx+8]
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      qword ptr [7FFC89695740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       cmp       byte ptr [7FFC895DB184],0
       je        short M00_L13
       call      qword ptr [7FFC89D86070]
       mov       r14d,eax
       jmp       short M00_L15
M00_L13:
       mov       ecx,9
       call      qword ptr [7FFC89D86088]
       mov       r14d,[rax+10]
       mov       ecx,9
       call      qword ptr [7FFC89D86088]
       lea       ecx,[r14-1]
       mov       [rax+10],ecx
       movzx     eax,r14w
       test      eax,eax
       jne       short M00_L14
       call      qword ptr [7FFC89D860A0]
       mov       r14d,eax
       jmp       short M00_L15
M00_L14:
       sar       r14d,10
M00_L15:
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      qword ptr [7FFC89695740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       eax,r14d
       xor       edx,edx
       div       dword ptr [7FFC895DB178]
       mov       r14d,edx
       xor       r15d,r15d
       jmp       short M00_L19
M00_L16:
       cmp       r14d,[rdi+8]
       jae       near ptr M00_L30
       mov       ecx,r14d
       mov       r13,[rdi+rcx*8+10]
       cmp       [r13],r13b
       xor       r12d,r12d
       mov       rcx,r13
       call      qword ptr [7FFC89BEE448]; System.Threading.Monitor.Enter(System.Object)
       mov       rcx,[r13+8]
       mov       eax,[r13+10]
       dec       eax
       cmp       [rcx+8],eax
       jbe       short M00_L17
       mov       edx,eax
       mov       r12,[rcx+rdx*8+10]
       mov       edx,eax
       xor       r8d,r8d
       mov       [rcx+rdx*8+10],r8
       mov       [r13+10],eax
M00_L17:
       mov       rcx,r13
       call      qword ptr [7FFC89696820]; System.Threading.Monitor.Exit(System.Object)
       test      r12,r12
       jne       short M00_L20
       inc       r14d
       cmp       [rdi+8],r14d
       jne       short M00_L18
       xor       r14d,r14d
M00_L18:
       inc       r15d
M00_L19:
       cmp       [rdi+8],r15d
       jg        short M00_L16
       jmp       short M00_L21
M00_L20:
       mov       rdi,r12
       jmp       short M00_L22
M00_L21:
       xor       edi,edi
M00_L22:
       test      rdi,rdi
       je        short M00_L23
       cmp       byte ptr [rsi+9D],0
       je        near ptr M00_L03
       mov       rcx,rdi
       call      qword ptr [7FFC89ADD890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r14d,eax
       mov       r15d,[rdi+8]
       mov       rcx,rbx
       call      qword ptr [7FFC89ADD890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       dword ptr [rsp+20],4
       mov       edx,r14d
       mov       r8d,r15d
       mov       rcx,rsi
       call      qword ptr [7FFC89D86058]
       jmp       near ptr M00_L03
M00_L23:
       mov       edx,100
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rdi,rax
       cmp       byte ptr [rsi+9D],0
       je        near ptr M00_L03
       jmp       short M00_L25
M00_L24:
       mov       ecx,100
       mov       rdx,233E9946F28
       call      qword ptr [7FFC898BDB30]; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
       jmp       short M00_L23
M00_L25:
       mov       rcx,rdi
       call      qword ptr [7FFC89ADD890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r14d,eax
       mov       rcx,rbx
       call      qword ptr [7FFC89ADD890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       edx,r14d
       mov       r8d,100
       mov       rcx,rsi
       call      qword ptr [7FFC89D86058]
       mov       rcx,rbx
       call      qword ptr [7FFC89ADD890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       rcx,[rbx+10]
       mov       edx,1
       mov       r8d,2
       cmp       dword ptr [rcx+8],4
       cmovg     edx,r8d
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       [rsp+28],edx
       mov       rcx,rsi
       mov       edx,r14d
       mov       r8d,100
       call      qword ptr [7FFC89D860B8]
       jmp       near ptr M00_L03
M00_L26:
       lea       rcx,[rbp-70]
       mov       rbx,233E9940658
       mov       rdx,rbx
       call      qword ptr [7FFC89CFC360]
       jmp       near ptr M00_L04
M00_L27:
       lea       rcx,[rbp-70]
       mov       rdx,rbx
       call      qword ptr [7FFC89CFC360]
       jmp       near ptr M00_L05
M00_L28:
       lea       rcx,[rbp-70]
       mov       rdx,rbx
       call      qword ptr [7FFC89CFC360]
       jmp       near ptr M00_L06
M00_L29:
       call      qword ptr [7FFC89807198]
       int       3
M00_L30:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1502
```
```assembly
; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.Byte, System.Private.CoreLib]](Byte)
       push      rsi
       push      rbx
       sub       rsp,38
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       esi,edx
       cmp       byte ptr [rbx+14],0
       jne       near ptr M01_L07
M01_L00:
       movzx     ecx,sil
       lea       rax,[rbx+18]
       mov       edx,[rbx+10]
       mov       r8d,[rax+8]
       cmp       edx,r8d
       ja        near ptr M01_L10
       mov       rax,[rax]
       mov       r10d,edx
       lea       rax,[rax+r10*2]
       sub       r8d,edx
       mov       edx,ecx
       or        edx,1
       lzcnt     edx,edx
       xor       edx,1F
       mov       r10d,ecx
       mov       r9,7FFC8211C408
       add       r10,[r9+rdx*8]
       sar       r10,20
       cmp       r10d,r8d
       jg        near ptr M01_L09
       mov       [rsp+30],r10d
       mov       [rsp+28],rax
       movsxd    rdx,r10d
       lea       rax,[rax+rdx*2]
       cmp       ecx,0A
       jb        near ptr M01_L06
       cmp       ecx,64
       jb        short M01_L02
       mov       rdx,233E9941234
M01_L01:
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
       jae       short M01_L01
M01_L02:
       cmp       ecx,0A
       jb        short M01_L06
       add       rax,0FFFFFFFFFFFFFFFC
       mov       rdx,233E9941234
       shl       ecx,2
       mov       ecx,[rdx+rcx]
       mov       [rax],ecx
M01_L03:
       xor       ecx,ecx
       mov       [rsp+28],rcx
       mov       ecx,1
M01_L04:
       xor       eax,eax
       mov       [rsp+28],rax
       test      ecx,ecx
       je        short M01_L08
       mov       eax,[rsp+30]
       add       [rbx+10],eax
M01_L05:
       add       rsp,38
       pop       rbx
       pop       rsi
       ret
M01_L06:
       add       ecx,30
       mov       [rax-2],cx
       jmp       short M01_L03
M01_L07:
       movzx     edx,sil
       mov       rcx,rbx
       xor       r8d,r8d
       call      qword ptr [7FFC89CF6CD0]
       jmp       short M01_L05
M01_L08:
       mov       rcx,rbx
       call      qword ptr [7FFC89CF6D00]
       jmp       near ptr M01_L00
M01_L09:
       xor       ecx,ecx
       mov       [rsp+30],ecx
       jmp       short M01_L04
M01_L10:
       call      qword ptr [7FFC89807198]
       int       3
; Total bytes of code 314
```
```assembly
; System.String.Ctor(System.ReadOnlySpan`1<Char>)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,[rcx]
       mov       esi,[rcx+8]
       test      esi,esi
       je        short M02_L00
       mov       edx,esi
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       rdi,rax
       cmp       [rdi],dil
       lea       rcx,[rdi+0C]
       mov       r8d,esi
       add       r8,r8
       mov       rdx,rbx
       call      qword ptr [7FFC89695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rdi
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M02_L00:
       mov       rax,233E9940008
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 88
```
```assembly
; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,48
       mov       rdi,rcx
       mov       rbx,rdx
       mov       esi,r8d
       test      rbx,rbx
       je        near ptr M03_L05
       mov       ebp,[rbx+8]
       lea       ecx,[rbp-1]
       or        ecx,0F
       xor       r14d,r14d
       lzcnt     r14d,ecx
       xor       r14d,1F
       add       r14d,0FFFFFFFD
       mov       rcx,gs:[58]
       mov       rcx,[rcx+40]
       cmp       dword ptr [rcx+238],3
       jle       near ptr M03_L06
       mov       rcx,[rcx+240]
       mov       rax,[rcx+18]
       test      rax,rax
       je        near ptr M03_L06
M03_L00:
       mov       r15,[rax+10]
       test      r15,r15
       je        near ptr M03_L07
M03_L01:
       xor       r13d,r13d
       mov       r12d,1
       mov       ecx,[r15+8]
       cmp       ecx,r14d
       jbe       short M03_L03
       mov       r13d,1
       test      sil,sil
       jne       near ptr M03_L08
M03_L02:
       mov       ecx,10
       shlx      ecx,ecx,r14d
       cmp       ebp,ecx
       jne       near ptr M03_L09
       mov       ecx,r14d
       shl       rcx,4
       lea       rsi,[r15+rcx+10]
       mov       r15,[rsi]
       mov       rcx,rsi
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rsi+8],ecx
       test      r15,r15
       jne       near ptr M03_L10
M03_L03:
       mov       rcx,1F354800C90
       mov       rsi,[rcx]
       cmp       byte ptr [rsi+9D],0
       jne       near ptr M03_L25
M03_L04:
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
M03_L05:
       mov       ecx,2
       call      qword ptr [7FFC898BC228]
       int       3
M03_L06:
       mov       ecx,3
       call      qword ptr [7FFC89D857E8]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       near ptr M03_L00
M03_L07:
       mov       rcx,rdi
       call      qword ptr [7FFC898BCE88]; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].InitializeTlsBucketsAndTrimming()
       mov       r15,rax
       jmp       near ptr M03_L01
M03_L08:
       mov       rcx,rbx
       call      qword ptr [7FFC89D86130]
       jmp       near ptr M03_L02
M03_L09:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       call      qword ptr [7FFC89D86148]
       mov       rbx,rax
       mov       ecx,29B
       mov       rdx,7FFC895D4000
       call      qword ptr [7FFC898B7798]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rbp
       call      qword ptr [7FFC89A26388]
       mov       rcx,rbp
       call      CORINFO_HELP_THROW
       int       3
M03_L10:
       mov       rcx,[rdi+10]
       cmp       r14d,[rcx+8]
       jae       near ptr M03_L28
       mov       edx,r14d
       mov       rax,[rcx+rdx*8+10]
       test      rax,rax
       jne       short M03_L11
       mov       rcx,rdi
       mov       edx,r14d
       call      qword ptr [7FFC89D86160]
M03_L11:
       mov       r12,[rax+8]
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      qword ptr [7FFC89695740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       cmp       byte ptr [7FFC895DB184],0
       je        short M03_L12
       call      qword ptr [7FFC89D86070]
       mov       esi,eax
       jmp       short M03_L14
M03_L12:
       mov       ecx,9
       call      qword ptr [7FFC89D86088]
       mov       esi,[rax+10]
       mov       ecx,9
       call      qword ptr [7FFC89D86088]
       lea       ecx,[rsi-1]
       mov       [rax+10],ecx
       movzx     eax,si
       test      eax,eax
       jne       short M03_L13
       call      qword ptr [7FFC89D860A0]
       mov       esi,eax
       jmp       short M03_L14
M03_L13:
       sar       esi,10
M03_L14:
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      qword ptr [7FFC89695740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       eax,esi
       xor       edx,edx
       div       dword ptr [7FFC895DB178]
       mov       esi,edx
       xor       eax,eax
       jmp       near ptr M03_L21
M03_L15:
       cmp       esi,[r12+8]
       jae       near ptr M03_L28
       mov       ecx,esi
       mov       rdx,[r12+rcx*8+10]
       mov       [rsp+30],rdx
       cmp       [rdx],dl
       xor       r8d,r8d
       mov       [rsp+3C],r8d
       mov       rcx,rdx
       call      qword ptr [7FFC89BEE448]; System.Threading.Monitor.Enter(System.Object)
       mov       rax,[rsp+30]
       mov       rcx,[rax+8]
       mov       r8d,[rax+10]
       mov       [rsp+38],r8d
       cmp       [rcx+8],r8d
       jbe       short M03_L17
       test      r8d,r8d
       jne       short M03_L18
       xor       edx,edx
       mov       [rax+14],edx
M03_L16:
       mov       edx,r8d
       lea       rcx,[rcx+rdx*8+10]
       mov       rdx,r15
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rsp+38]
       inc       ecx
       mov       rax,[rsp+30]
       mov       [rax+10],ecx
       mov       dword ptr [rsp+3C],1
M03_L17:
       mov       rcx,rax
       call      qword ptr [7FFC89696820]; System.Threading.Monitor.Exit(System.Object)
       cmp       dword ptr [rsp+3C],0
       je        short M03_L19
       jmp       short M03_L22
M03_L18:
       jmp       short M03_L16
M03_L19:
       inc       esi
       cmp       [r12+8],esi
       jne       short M03_L20
       xor       esi,esi
M03_L20:
       mov       eax,[rsp+40]
       inc       eax
M03_L21:
       mov       [rsp+40],eax
       cmp       [r12+8],eax
       jg        near ptr M03_L15
       jmp       short M03_L23
M03_L22:
       mov       r12d,1
       jmp       short M03_L24
M03_L23:
       xor       r12d,r12d
M03_L24:
       jmp       near ptr M03_L03
M03_L25:
       test      ebp,ebp
       je        near ptr M03_L04
       mov       rcx,rbx
       call      qword ptr [7FFC89ADD890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r15d,eax
       mov       [rsp+44],ebp
       cmp       [rdi],dil
       mov       rcx,rdi
       call      qword ptr [7FFC89ADD890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       [rsp+20],eax
       mov       rcx,rsi
       mov       r8d,r15d
       mov       r9d,[rsp+44]
       mov       edx,3
       call      qword ptr [7FFC89D86178]
       test      r12d,r13d
       jne       near ptr M03_L04
       mov       rcx,rbx
       call      qword ptr [7FFC89ADD890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       ebx,eax
       mov       rcx,rdi
       call      qword ptr [7FFC89ADD890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       test      r13d,r13d
       jne       short M03_L26
       mov       ecx,0FFFFFFFF
       mov       edx,1
       jmp       short M03_L27
M03_L26:
       mov       ecx,r14d
       xor       edx,edx
M03_L27:
       mov       [rsp+20],ecx
       mov       [rsp+28],edx
       mov       rcx,rsi
       mov       edx,ebx
       mov       r8d,ebp
       call      qword ptr [7FFC89D86190]
       jmp       near ptr M03_L04
M03_L28:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 880
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       push      rbx
       sub       rsp,20
       mov       ebx,ecx
       call      qword ptr [7FFC82DA1D20]; Precode of System.Threading.Thread.GetThreadStaticsBase()
       mov       ecx,ebx
       and       ecx,0FFFFFF
       mov       edx,ecx
       mov       r8d,ebx
       sar       r8d,18
       jne       short M04_L01
       cmp       [rax],ecx
       jle       short M04_L03
       mov       rax,[rax+8]
       cmp       [rax],al
       add       edx,0FFFFFFFE
       movsxd    rcx,edx
       mov       rax,[rax+rcx*8+10]
       test      rax,rax
       je        short M04_L03
M04_L00:
       add       rsp,20
       pop       rbx
       ret
M04_L01:
       mov       ecx,ebx
       sar       ecx,18
       cmp       ecx,2
       jne       short M04_L02
       movsxd    rcx,edx
       add       rax,rcx
       jmp       short M04_L00
M04_L02:
       cmp       [rax+4],edx
       jle       short M04_L03
       mov       rcx,[rax+10]
       movsxd    rax,edx
       mov       rcx,[rcx+rax*8]
       test      rcx,rcx
       je        short M04_L03
       mov       rax,[rcx]
       test      rax,rax
       je        short M04_L03
       jmp       short M04_L00
M04_L03:
       mov       ecx,ebx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
; Total bytes of code 130
```
```assembly
; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rcx,rbx
       call      qword ptr [7FFC82DA4DD0]
       test      eax,eax
       je        short M05_L00
       add       rsp,20
       pop       rbx
       ret
M05_L00:
       mov       rcx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
; Total bytes of code 45
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-10]
       mov       rdx,rax
       test      dl,1
       jne       short M06_L00
       ret
M06_L00:
       jmp       qword ptr [7FFC898BE2B0]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; System.Threading.Monitor.Enter(System.Object)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       test      rbx,rbx
       je        short M07_L01
       mov       rcx,rbx
       call      qword ptr [7FFC82DA1BE0]
       test      eax,eax
       je        short M07_L00
       add       rsp,20
       pop       rbx
       ret
M07_L00:
       mov       rcx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
M07_L01:
       xor       ecx,ecx
       call      qword ptr [7FFC82D9C210]
       int       3
; Total bytes of code 59
```
```assembly
; System.Threading.Monitor.Exit(System.Object)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       test      rbx,rbx
       je        short M08_L00
       mov       rcx,rbx
       call      00007FFCE933DAD0
       test      eax,eax
       jne       short M08_L01
       add       rsp,20
       pop       rbx
       ret
M08_L00:
       xor       ecx,ecx
       call      qword ptr [7FFC89D854D0]
       int       3
M08_L01:
       mov       ecx,eax
       mov       rdx,rbx
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFC89D855F0]
; Total bytes of code 56
```
```assembly
; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
       sub       rsp,28
       test      ecx,ecx
       jl        short M09_L00
       add       rsp,28
       ret
M09_L00:
       call      qword ptr [7FFC82DB1910]
       int       3
; Total bytes of code 20
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateIPv6Address()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,108
       vzeroupper
       lea       rbp,[rsp+140]
       vxorps    xmm4,xmm4,xmm4
       mov       rax,0FFFFFFFFFFFFFF40
M00_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M00_L00
       mov       rax,0DD1DCDD5D402
       mov       [rbp-40],rax
       mov       rbx,rcx
       lea       rcx,[rbp-0E0]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rdx,rsp
       mov       [rbp-0C8],rdx
       mov       rdx,rbp
       mov       [rbp-0B8],rdx
       mov       [rbp-110],rbx
       lea       rdi,[rbp-50]
       mov       [rbp-108],rdi
       mov       [rbp-88],rdi
       mov       rdx,rdi
       xor       ecx,ecx
       mov       r8d,10
       mov       r9d,2
       mov       rax,7FFC89AF32E8
       mov       [rbp-0D0],rax
       lea       rax,[M00_L01]
       mov       [rbp-0C0],rax
       lea       rax,[rbp-0E0]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFD83793670
       call      rax
M00_L01:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M00_L02
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M00_L02:
       mov       rcx,[rbp-0D8]
       mov       [rsi+8],rcx
       test      eax,eax
       jne       near ptr M00_L15
       xor       ecx,ecx
       mov       [rbp-88],rcx
       mov       [rbp-78],rcx
       mov       rcx,24D0FC00C88
       mov       rbx,[rcx]
       mov       rcx,24D0FC00C90
       mov       rsi,[rcx]
       mov       rcx,gs:[58]
       mov       rcx,[rcx+30]
       cmp       dword ptr [rcx+238],3
       jle       near ptr M00_L16
       mov       rcx,[rcx+240]
       mov       rax,[rcx+18]
       test      rax,rax
       je        near ptr M00_L16
M00_L03:
       mov       rcx,[rax+10]
       test      rcx,rcx
       je        near ptr M00_L18
       mov       eax,[rcx+8]
       cmp       eax,4
       jle       near ptr M00_L18
       mov       rdi,[rcx+50]
       test      rdi,rdi
       je        near ptr M00_L18
       xor       eax,eax
       mov       [rcx+50],rax
       cmp       byte ptr [rsi+9D],0
       jne       near ptr M00_L17
M00_L04:
       mov       [rbp-70],rdi
       lea       rdx,[rdi+10]
       mov       r9d,[rdi+8]
       mov       [rbp-60],rdx
       mov       [rbp-58],r9d
       xor       edx,edx
       mov       [rbp-68],edx
       mov       byte ptr [rbp-64],0
       mov       rdi,[rbp-108]
       movzx     ebx,byte ptr [rdi]
       cmp       byte ptr [rbp-64],0
       jne       near ptr M00_L32
       mov       esi,[rbp-68]
       cmp       esi,[rbp-58]
       ja        near ptr M00_L40
       mov       r14,28DA4AE0F38
       lea       r15,[r14+0C]
M00_L05:
       mov       rdx,[rbp-60]
       mov       r9d,esi
       lea       rdx,[rdx+r9*2]
       mov       r9d,[rbp-58]
       sub       r9d,esi
       mov       r8,r15
       mov       rcx,[rbp-78]
       mov       eax,ebx
       mov       [rbp-0F0],r8
       mov       dword ptr [rbp-0E8],2
       mov       [rbp-100],rdx
       mov       [rbp-0F8],r9d
       lea       rdx,[rbp-90]
       mov       [rsp+20],rdx
       lea       rdx,[rbp-0F0]
       lea       r9,[rbp-100]
       mov       r8,rcx
       mov       ecx,eax
       call      qword ptr [7FFC89D06D78]; System.Number.<TryFormatUInt32>g__TryFormatUInt32Slow|24_0[[System.Char, System.Private.CoreLib]](UInt32, System.ReadOnlySpan`1<Char>, System.IFormatProvider, System.Span`1<Char>, Int32 ByRef)
       test      eax,eax
       je        near ptr M00_L33
       mov       ecx,[rbp-68]
       add       ecx,[rbp-90]
       mov       [rbp-68],ecx
M00_L06:
       movzx     edx,byte ptr [rdi+1]
       lea       rcx,[rbp-78]
       mov       r8,r14
       call      qword ptr [7FFC89D06D60]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.Byte, System.Private.CoreLib]](Byte, System.String)
       mov       ecx,[rbp-68]
       cmp       ecx,[rbp-58]
       ja        near ptr M00_L40
       mov       rdx,[rbp-60]
       mov       eax,ecx
       lea       rdx,[rdx+rax*2]
       mov       eax,[rbp-58]
       sub       eax,ecx
       je        near ptr M00_L34
       mov       rbx,28DA4AD0640
       mov       word ptr [rdx],3A
       mov       ecx,[rbp-68]
       inc       ecx
       mov       [rbp-68],ecx
M00_L07:
       movzx     edx,byte ptr [rdi+2]
       lea       rcx,[rbp-78]
       mov       r8,r14
       call      qword ptr [7FFC89D06D60]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.Byte, System.Private.CoreLib]](Byte, System.String)
       movzx     edx,byte ptr [rdi+3]
       lea       rcx,[rbp-78]
       mov       r8,r14
       call      qword ptr [7FFC89D06D60]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.Byte, System.Private.CoreLib]](Byte, System.String)
       mov       ecx,[rbp-68]
       cmp       ecx,[rbp-58]
       ja        near ptr M00_L40
       mov       rdx,[rbp-60]
       mov       eax,ecx
       lea       rdx,[rdx+rax*2]
       mov       eax,[rbp-58]
       sub       eax,ecx
       je        near ptr M00_L35
       mov       word ptr [rdx],3A
       mov       ecx,[rbp-68]
       inc       ecx
       mov       [rbp-68],ecx
M00_L08:
       movzx     edx,byte ptr [rdi+4]
       lea       rcx,[rbp-78]
       mov       r8,r14
       call      qword ptr [7FFC89D06D60]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.Byte, System.Private.CoreLib]](Byte, System.String)
       movzx     edx,byte ptr [rdi+5]
       lea       rcx,[rbp-78]
       mov       r8,r14
       call      qword ptr [7FFC89D06D60]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.Byte, System.Private.CoreLib]](Byte, System.String)
       mov       ecx,[rbp-68]
       cmp       ecx,[rbp-58]
       ja        near ptr M00_L40
       mov       rdx,[rbp-60]
       mov       eax,ecx
       lea       rdx,[rdx+rax*2]
       mov       eax,[rbp-58]
       sub       eax,ecx
       je        near ptr M00_L36
       mov       word ptr [rdx],3A
       mov       ecx,[rbp-68]
       inc       ecx
       mov       [rbp-68],ecx
M00_L09:
       movzx     edx,byte ptr [rdi+6]
       lea       rcx,[rbp-78]
       mov       r8,r14
       call      qword ptr [7FFC89D06D60]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.Byte, System.Private.CoreLib]](Byte, System.String)
       movzx     edx,byte ptr [rdi+7]
       lea       rcx,[rbp-78]
       mov       r8,r14
       call      qword ptr [7FFC89D06D60]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.Byte, System.Private.CoreLib]](Byte, System.String)
       mov       ecx,[rbp-68]
       cmp       ecx,[rbp-58]
       ja        near ptr M00_L40
       mov       rdx,[rbp-60]
       mov       eax,ecx
       lea       rdx,[rdx+rax*2]
       mov       eax,[rbp-58]
       sub       eax,ecx
       je        near ptr M00_L37
       mov       word ptr [rdx],3A
       mov       ecx,[rbp-68]
       inc       ecx
       mov       [rbp-68],ecx
M00_L10:
       movzx     edx,byte ptr [rdi+8]
       lea       rcx,[rbp-78]
       mov       r8,r14
       call      qword ptr [7FFC89D06D60]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.Byte, System.Private.CoreLib]](Byte, System.String)
       movzx     edx,byte ptr [rdi+9]
       lea       rcx,[rbp-78]
       mov       r8,r14
       call      qword ptr [7FFC89D06D60]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.Byte, System.Private.CoreLib]](Byte, System.String)
       mov       ecx,[rbp-68]
       cmp       ecx,[rbp-58]
       ja        near ptr M00_L40
       mov       rdx,[rbp-60]
       mov       eax,ecx
       lea       rdx,[rdx+rax*2]
       mov       eax,[rbp-58]
       sub       eax,ecx
       je        near ptr M00_L38
       mov       word ptr [rdx],3A
       mov       ecx,[rbp-68]
       inc       ecx
       mov       [rbp-68],ecx
M00_L11:
       movzx     edx,byte ptr [rdi+0A]
       lea       rcx,[rbp-78]
       mov       r8,r14
       call      qword ptr [7FFC89D06D60]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.Byte, System.Private.CoreLib]](Byte, System.String)
       movzx     edx,byte ptr [rdi+0B]
       lea       rcx,[rbp-78]
       mov       r8,r14
       call      qword ptr [7FFC89D06D60]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.Byte, System.Private.CoreLib]](Byte, System.String)
       mov       ecx,[rbp-68]
       cmp       ecx,[rbp-58]
       ja        near ptr M00_L40
       mov       rdx,[rbp-60]
       mov       eax,ecx
       lea       rdx,[rdx+rax*2]
       mov       eax,[rbp-58]
       sub       eax,ecx
       je        near ptr M00_L39
       mov       word ptr [rdx],3A
       mov       ecx,[rbp-68]
       inc       ecx
       mov       [rbp-68],ecx
M00_L12:
       movzx     edx,byte ptr [rdi+0C]
       lea       rcx,[rbp-78]
       mov       r8,r14
       call      qword ptr [7FFC89D06D60]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.Byte, System.Private.CoreLib]](Byte, System.String)
       movzx     edx,byte ptr [rdi+0D]
       lea       rcx,[rbp-78]
       mov       r8,r14
       call      qword ptr [7FFC89D06D60]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.Byte, System.Private.CoreLib]](Byte, System.String)
       mov       ecx,[rbp-68]
       cmp       ecx,[rbp-58]
       ja        near ptr M00_L40
       mov       rdx,[rbp-60]
       mov       eax,ecx
       lea       rdx,[rdx+rax*2]
       mov       eax,[rbp-58]
       sub       eax,ecx
       je        near ptr M00_L41
       mov       word ptr [rdx],3A
       mov       ecx,[rbp-68]
       inc       ecx
       mov       [rbp-68],ecx
M00_L13:
       movzx     edx,byte ptr [rdi+0E]
       lea       rcx,[rbp-78]
       mov       r8,r14
       call      qword ptr [7FFC89D06D60]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.Byte, System.Private.CoreLib]](Byte, System.String)
       movzx     edx,byte ptr [rdi+0F]
       lea       rcx,[rbp-78]
       mov       r8,r14
       call      qword ptr [7FFC89D06D60]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.Byte, System.Private.CoreLib]](Byte, System.String)
       lea       rcx,[rbp-60]
       lea       rdx,[rbp-0A0]
       mov       r9d,[rbp-68]
       xor       r8d,r8d
       call      qword ptr [7FFC898CF0F0]; System.Span`1[[System.Char, System.Private.CoreLib]].Slice(Int32, Int32)
       mov       rcx,[rbp-0A0]
       mov       eax,[rbp-98]
       mov       [rbp-0F0],rcx
       mov       [rbp-0E8],eax
       lea       rcx,[rbp-0F0]
       call      System.String.Ctor(System.ReadOnlySpan`1<Char>)
       mov       rbx,rax
       lea       rcx,[rbp-78]
       call      qword ptr [7FFC89D97750]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.Clear()
       mov       [rbp-0A8],rbx
       mov       rbx,[rbp-110]
       mov       rcx,[rbx+90]
       lea       r8,[rbp-0A8]
       mov       rdx,7FFC89D80928
       cmp       [rcx],ecx
       call      qword ptr [7FFC89D0E970]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       mov       r8,0DD1DCDD5D402
       cmp       [rbp-40],r8
       je        short M00_L14
       call      CORINFO_HELP_FAIL_FAST
M00_L14:
       nop
       add       rsp,108
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L15:
       mov       ecx,eax
       call      qword ptr [7FFC89D95638]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M00_L16:
       mov       ecx,3
       call      qword ptr [7FFC89D95770]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       near ptr M00_L03
M00_L17:
       mov       rcx,rdi
       call      qword ptr [7FFC89AED890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r14d,eax
       mov       r15d,[rdi+8]
       mov       rcx,rbx
       call      qword ptr [7FFC89AED890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       dword ptr [rsp+20],4
       mov       edx,r14d
       mov       r8d,r15d
       mov       rcx,rsi
       call      qword ptr [7FFC89D95E00]
       jmp       near ptr M00_L04
M00_L18:
       mov       rcx,[rbx+10]
       cmp       dword ptr [rcx+8],4
       jle       near ptr M00_L30
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        near ptr M00_L29
       mov       rdi,[rcx+8]
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      qword ptr [7FFC896A5740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       cmp       byte ptr [7FFC895EB184],0
       je        short M00_L19
       call      qword ptr [7FFC89D95E18]
       mov       r14d,eax
       jmp       short M00_L21
M00_L19:
       mov       ecx,9
       call      qword ptr [7FFC89D95E30]
       mov       r14d,[rax+10]
       mov       ecx,9
       call      qword ptr [7FFC89D95E30]
       lea       ecx,[r14-1]
       mov       [rax+10],ecx
       movzx     eax,r14w
       test      eax,eax
       jne       short M00_L20
       call      qword ptr [7FFC89D95E48]
       mov       r14d,eax
       jmp       short M00_L21
M00_L20:
       sar       r14d,10
M00_L21:
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      qword ptr [7FFC896A5740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       eax,r14d
       xor       edx,edx
       div       dword ptr [7FFC895EB178]
       mov       r14d,edx
       xor       r15d,r15d
       jmp       short M00_L25
M00_L22:
       cmp       r14d,[rdi+8]
       jae       near ptr M00_L42
       mov       ecx,r14d
       mov       r13,[rdi+rcx*8+10]
       cmp       [r13],r13b
       xor       r12d,r12d
       mov       rcx,r13
       call      qword ptr [7FFC89BFE448]; System.Threading.Monitor.Enter(System.Object)
       mov       rcx,[r13+8]
       mov       eax,[r13+10]
       dec       eax
       cmp       [rcx+8],eax
       jbe       short M00_L23
       mov       edx,eax
       mov       r12,[rcx+rdx*8+10]
       mov       edx,eax
       xor       r8d,r8d
       mov       [rcx+rdx*8+10],r8
       mov       [r13+10],eax
M00_L23:
       mov       rcx,r13
       call      qword ptr [7FFC896A6820]; System.Threading.Monitor.Exit(System.Object)
       test      r12,r12
       jne       short M00_L26
       inc       r14d
       cmp       [rdi+8],r14d
       jne       short M00_L24
       xor       r14d,r14d
M00_L24:
       inc       r15d
M00_L25:
       cmp       [rdi+8],r15d
       jg        short M00_L22
       jmp       short M00_L27
M00_L26:
       mov       rdi,r12
       jmp       short M00_L28
M00_L27:
       xor       edi,edi
M00_L28:
       test      rdi,rdi
       je        short M00_L29
       cmp       byte ptr [rsi+9D],0
       je        near ptr M00_L04
       mov       rcx,rdi
       call      qword ptr [7FFC89AED890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r14d,eax
       mov       r15d,[rdi+8]
       mov       rcx,rbx
       call      qword ptr [7FFC89AED890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       dword ptr [rsp+20],4
       mov       edx,r14d
       mov       r8d,r15d
       mov       rcx,rsi
       call      qword ptr [7FFC89D95E00]
       jmp       near ptr M00_L04
M00_L29:
       mov       edx,100
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rdi,rax
       cmp       byte ptr [rsi+9D],0
       je        near ptr M00_L04
       jmp       short M00_L31
M00_L30:
       mov       ecx,100
       mov       rdx,28DA4AD6F28
       call      qword ptr [7FFC898CDB30]; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
       jmp       short M00_L29
M00_L31:
       mov       rcx,rdi
       call      qword ptr [7FFC89AED890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r14d,eax
       mov       rcx,rbx
       call      qword ptr [7FFC89AED890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       edx,r14d
       mov       r8d,100
       mov       rcx,rsi
       call      qword ptr [7FFC89D95E00]
       mov       rcx,rbx
       call      qword ptr [7FFC89AED890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       rcx,[rbx+10]
       mov       edx,1
       mov       r8d,2
       cmp       dword ptr [rcx+8],4
       cmovg     edx,r8d
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       [rsp+28],edx
       mov       rcx,rsi
       mov       edx,r14d
       mov       r8d,100
       call      qword ptr [7FFC89D95E60]
       jmp       near ptr M00_L04
M00_L32:
       lea       rcx,[rbp-78]
       mov       edx,ebx
       mov       r14,28DA4AE0F38
       mov       r8,r14
       call      qword ptr [7FFC89D06CE8]
       jmp       near ptr M00_L06
M00_L33:
       lea       rcx,[rbp-78]
       call      qword ptr [7FFC89D06D18]
       mov       esi,[rbp-68]
       cmp       esi,[rbp-58]
       jbe       near ptr M00_L05
       jmp       short M00_L40
M00_L34:
       lea       rcx,[rbp-78]
       mov       rbx,28DA4AD0640
       mov       rdx,rbx
       call      qword ptr [7FFC89D0C378]
       jmp       near ptr M00_L07
M00_L35:
       lea       rcx,[rbp-78]
       mov       rdx,rbx
       call      qword ptr [7FFC89D0C378]
       jmp       near ptr M00_L08
M00_L36:
       lea       rcx,[rbp-78]
       mov       rdx,rbx
       call      qword ptr [7FFC89D0C378]
       jmp       near ptr M00_L09
M00_L37:
       lea       rcx,[rbp-78]
       mov       rdx,rbx
       call      qword ptr [7FFC89D0C378]
       jmp       near ptr M00_L10
M00_L38:
       lea       rcx,[rbp-78]
       mov       rdx,rbx
       call      qword ptr [7FFC89D0C378]
       jmp       near ptr M00_L11
M00_L39:
       lea       rcx,[rbp-78]
       mov       rdx,rbx
       call      qword ptr [7FFC89D0C378]
       jmp       near ptr M00_L12
M00_L40:
       call      qword ptr [7FFC89817198]
       int       3
M00_L41:
       lea       rcx,[rbp-78]
       mov       rdx,rbx
       call      qword ptr [7FFC89D0C378]
       jmp       near ptr M00_L13
M00_L42:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 2159
```
```assembly
; System.Number.<TryFormatUInt32>g__TryFormatUInt32Slow|24_0[[System.Char, System.Private.CoreLib]](UInt32, System.ReadOnlySpan`1<Char>, System.IFormatProvider, System.Span`1<Char>, Int32 ByRef)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0B8
       lea       rbp,[rsp+30]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp],ymm4
       vmovdqu   ymmword ptr [rbp+20],ymm4
       vmovdqu   ymmword ptr [rbp+40],ymm4
       vmovdqa   xmmword ptr [rbp+60],xmm4
       mov       rax,0DD1DCDD5D402
       mov       [rbp+80],rax
       mov       rbx,[rbp+0F0]
       mov       rsi,r9
       mov       rdi,rdx
       mov       r14d,ecx
       mov       r15,[rdi]
       mov       r13d,[rdi+8]
       xor       r12d,r12d
       test      r13d,r13d
       jle       near ptr M01_L18
       movzx     r12d,word ptr [r15]
       mov       eax,r12d
       or        eax,20
       add       eax,0FFFFFF9F
       cmp       eax,19
       ja        near ptr M01_L18
       cmp       r13d,1
       je        near ptr M01_L10
       cmp       r13d,2
       jne       near ptr M01_L11
       movzx     eax,word ptr [r15+2]
       add       eax,0FFFFFFD0
       cmp       eax,0A
       jae       near ptr M01_L12
       mov       r15d,eax
M01_L00:
       mov       r13d,r12d
       and       r12d,0FFDF
       cmp       r12d,47
       je        near ptr M01_L20
       cmp       r12d,44
       je        near ptr M01_L21
M01_L01:
       cmp       r12d,58
       jne       near ptr M01_L23
       mov       rax,[rsi]
       mov       r8d,[rsi+8]
       mov       ecx,1
       test      r15d,r15d
       cmovle    r15d,ecx
       mov       ecx,r14d
       or        rcx,1
       lzcnt     rcx,rcx
       xor       ecx,3F
       sar       ecx,2
       inc       ecx
       cmp       r15d,ecx
       cmovge    ecx,r15d
       cmp       ecx,r8d
       jg        near ptr M01_L09
       mov       [rbx],ecx
       mov       [rbp+28],rax
       movsxd    rcx,ecx
       lea       rax,[rax+rcx*2]
       mov       ecx,r15d
       jmp       short M01_L04
M01_L02:
       lea       r8d,[r13-21]
       movzx     r8d,r8w
M01_L03:
       add       edx,r8d
       mov       [rax],dx
       shr       r14d,4
M01_L04:
       dec       ecx
       js        short M01_L06
M01_L05:
       mov       edx,r14d
       and       edx,0F
       add       rax,0FFFFFFFFFFFFFFFE
       cmp       edx,0A
       jge       short M01_L02
       mov       r8d,30
       jmp       short M01_L03
M01_L06:
       test      r14d,r14d
       jne       short M01_L05
       xor       eax,eax
       mov       [rbp+28],rax
       mov       eax,1
M01_L07:
       mov       r8,0DD1DCDD5D402
       cmp       [rbp+80],r8
       je        short M01_L08
       call      CORINFO_HELP_FAIL_FAST
M01_L08:
       nop
       lea       rsp,[rbp+88]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L09:
       xor       eax,eax
       mov       [rbx],eax
       jmp       short M01_L07
M01_L10:
       mov       r15d,0FFFFFFFF
       jmp       near ptr M01_L00
M01_L11:
       cmp       r13d,3
       jne       short M01_L12
       movzx     eax,word ptr [r15+2]
       add       eax,0FFFFFFD0
       movzx     ecx,word ptr [r15+4]
       add       ecx,0FFFFFFD0
       cmp       eax,0A
       jae       short M01_L12
       cmp       ecx,0A
       jae       short M01_L12
       lea       eax,[rax+rax*4]
       lea       r15d,[rcx+rax*2]
       jmp       near ptr M01_L00
M01_L12:
       xor       eax,eax
       mov       ecx,1
       jmp       short M01_L14
M01_L13:
       cmp       eax,5F5E100
       jge       short M01_L15
       lea       edx,[rcx+1]
       mov       ecx,ecx
       movzx     ecx,word ptr [r15+rcx*2]
       lea       eax,[rax+rax*4]
       lea       eax,[rcx+rax*2-30]
       mov       ecx,edx
M01_L14:
       cmp       ecx,r13d
       jae       short M01_L17
       mov       edx,ecx
       movzx     edx,word ptr [r15+rdx*2]
       add       edx,0FFFFFFD0
       cmp       edx,9
       jbe       short M01_L13
       jmp       short M01_L16
M01_L15:
       call      qword ptr [7FFC89D953B0]
       int       3
M01_L16:
       mov       ecx,ecx
       cmp       word ptr [r15+rcx*2],0
       jne       short M01_L18
M01_L17:
       mov       r15d,eax
       jmp       near ptr M01_L00
M01_L18:
       mov       r15d,0FFFFFFFF
       test      r13d,r13d
       je        short M01_L19
       test      r12d,r12d
       je        short M01_L19
       xor       r12d,r12d
       jmp       near ptr M01_L00
M01_L19:
       mov       r12d,47
       jmp       near ptr M01_L00
M01_L20:
       test      r15d,r15d
       jg        near ptr M01_L01
M01_L21:
       mov       ecx,r14d
       mov       edx,r15d
       mov       r8,rsi
       mov       r9,rbx
       call      qword ptr [7FFC89D96268]
       mov       r8,0DD1DCDD5D402
       cmp       [rbp+80],r8
       je        short M01_L22
       call      CORINFO_HELP_FAIL_FAST
M01_L22:
       nop
       lea       rsp,[rbp+88]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L23:
       cmp       r12d,42
       jne       short M01_L25
       mov       ecx,r14d
       mov       edx,r15d
       mov       r8,rsi
       mov       r9,rbx
       call      qword ptr [7FFC89D96220]
       mov       r8,0DD1DCDD5D402
       cmp       [rbp+80],r8
       je        short M01_L24
       call      CORINFO_HELP_FAIL_FAST
M01_L24:
       nop
       lea       rsp,[rbp+88]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L25:
       test      r8,r8
       je        short M01_L26
       mov       rcx,r8
       call      qword ptr [7FFC89C75788]; System.Globalization.NumberFormatInfo.<GetInstance>g__GetProviderNonNull|58_0(System.IFormatProvider)
       mov       r12,rax
       jmp       short M01_L27
M01_L26:
       call      qword ptr [7FFC898C5DD0]; System.Globalization.NumberFormatInfo.get_CurrentInfo()
       mov       r12,rax
M01_L27:
       lea       r8,[rbp+70]
       mov       [rbp+10],r8
       mov       dword ptr [rbp+18],0B
       lea       r8,[rbp+10]
       lea       rcx,[rbp+50]
       mov       edx,1
       call      qword ptr [7FFC89D976C0]
       mov       dword ptr [rbp+50],0A
       mov       byte ptr [rbp+58],0
       lea       rcx,[rbp+50]
       call      qword ptr [7FFC89D976D8]
       lea       rcx,[rax+0A]
       mov       edx,r14d
       xor       r8d,r8d
       cmp       edx,64
       jb        short M01_L29
M01_L28:
       add       rcx,0FFFFFFFFFFFFFFFE
       add       r8d,0FFFFFFFE
       mov       r10d,edx
       imul      r10,51EB851F
       shr       r10,25
       imul      r9d,r10d,64
       sub       edx,r9d
       add       edx,edx
       mov       r9,7FFC821205B0
       mov       dx,[r9+rdx]
       mov       [rcx],dx
       cmp       r10d,64
       mov       edx,r10d
       jae       short M01_L28
M01_L29:
       test      edx,edx
       je        short M01_L31
M01_L30:
       dec       r8d
       mov       r10d,0CCCCCCCD
       mov       r9d,edx
       imul      r10,r9
       shr       r10,23
       lea       r9d,[r10+r10*4]
       add       r9d,r9d
       mov       r11d,edx
       sub       r11d,r9d
       mov       edx,r10d
       dec       rcx
       add       r11d,30
       mov       [rcx],r11b
       jmp       short M01_L29
M01_L31:
       test      r8d,r8d
       jg        short M01_L30
       mov       r14,rcx
       add       eax,0A
       sub       eax,ecx
       mov       [rbp+50],eax
       mov       [rbp+24],eax
       mov       [rbp+54],eax
       lea       rcx,[rbp+50]
       call      qword ptr [7FFC89D976D8]
       jmp       short M01_L33
M01_L32:
       lea       rcx,[rax+1]
       lea       r8,[r14+1]
       movzx     r10d,byte ptr [r14]
       mov       [rax],r10b
       mov       [rbp+24],edx
       mov       rax,rcx
       mov       r14,r8
M01_L33:
       mov       edx,[rbp+24]
       dec       edx
       jns       short M01_L32
       mov       byte ptr [rax],0
       test      [rsp],esp
       sub       rsp,40
       lea       rdx,[rsp+30]
       mov       [rbp],rdx
       mov       dword ptr [rbp+8],20
       lea       rdx,[rbp]
       lea       rcx,[rbp+30]
       call      qword ptr [7FFC89D976F0]
       test      r13d,r13d
       je        short M01_L34
       mov       [rsp+20],r12
       lea       rcx,[rbp+30]
       lea       rdx,[rbp+50]
       mov       r8d,r13d
       mov       r9d,r15d
       call      qword ptr [7FFC89D961F0]
       jmp       short M01_L35
M01_L34:
       lea       rcx,[rbp+30]
       lea       rdx,[rbp+50]
       mov       r8,rdi
       mov       r9,r12
       call      qword ptr [7FFC89D0CDF8]; System.Number.NumberToStringFormat[[System.Char, System.Private.CoreLib]](System.Collections.Generic.ValueListBuilder`1<Char> ByRef, NumberBuffer ByRef, System.ReadOnlySpan`1<Char>, System.Globalization.NumberFormatInfo)
M01_L35:
       lea       rcx,[rbp+30]
       mov       rdx,rsi
       mov       r8,rbx
       call      qword ptr [7FFC89D97708]
       mov       r15d,eax
       mov       rdx,[rbp+30]
       test      rdx,rdx
       je        short M01_L36
       xor       ecx,ecx
       mov       [rbp+30],rcx
       mov       rcx,24D0FC00C88
       mov       rcx,[rcx]
       xor       r8d,r8d
       call      qword ptr [7FFC8996FB50]; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
M01_L36:
       mov       eax,r15d
       mov       r8,0DD1DCDD5D402
       cmp       [rbp+80],r8
       je        short M01_L37
       call      CORINFO_HELP_FAIL_FAST
M01_L37:
       nop
       lea       rsp,[rbp+88]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 1169
```
```assembly
; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.Byte, System.Private.CoreLib]](Byte, System.String)
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,58
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       mov       rbx,rcx
       mov       edi,edx
       mov       rsi,r8
       cmp       byte ptr [rbx+14],0
       jne       near ptr M02_L10
M02_L00:
       movzx     ecx,dil
       lea       rdx,[rbx+18]
       mov       r9d,[rbx+10]
       mov       r8d,[rdx+8]
       cmp       r9d,r8d
       ja        near ptr M02_L14
       mov       rdx,[rdx]
       mov       eax,r9d
       lea       rdx,[rdx+rax*2]
       sub       r8d,r9d
       test      rsi,rsi
       jne       near ptr M02_L08
       xor       r9d,r9d
       xor       eax,eax
M02_L01:
       mov       r10,[rbx]
       test      eax,eax
       jne       near ptr M02_L13
       mov       r9d,ecx
       or        r9d,1
       xor       eax,eax
       lzcnt     eax,r9d
       xor       eax,1F
       mov       r9d,ecx
       mov       r10d,eax
       mov       rax,7FFC8211C408
       add       r9,[rax+r10*8]
       sar       r9,20
       cmp       r9d,r8d
       jg        near ptr M02_L12
       mov       [rsp+50],r9d
       mov       [rsp+48],rdx
       movsxd    r8,r9d
       lea       rdx,[rdx+r8*2]
       cmp       ecx,0A
       jb        near ptr M02_L09
       cmp       ecx,64
       jb        short M02_L03
       mov       r9,28DA4AD1234
M02_L02:
       add       rdx,0FFFFFFFFFFFFFFFC
       mov       r8d,ecx
       imul      r8,51EB851F
       shr       r8,25
       imul      eax,r8d,64
       sub       ecx,eax
       mov       rax,r9
       shl       ecx,2
       mov       ecx,[rax+rcx]
       mov       [rdx],ecx
       cmp       r8d,64
       mov       ecx,r8d
       jae       short M02_L02
M02_L03:
       cmp       ecx,0A
       jb        short M02_L09
       add       rdx,0FFFFFFFFFFFFFFFC
       mov       r9,28DA4AD1234
       shl       ecx,2
       mov       r8d,ecx
       mov       r9d,[r9+r8]
       mov       [rdx],r9d
M02_L04:
       xor       edx,edx
       mov       [rsp+48],rdx
       mov       ebp,1
M02_L05:
       xor       edx,edx
       mov       [rsp+48],rdx
M02_L06:
       test      ebp,ebp
       je        short M02_L11
       mov       eax,[rsp+50]
       add       [rbx+10],eax
M02_L07:
       add       rsp,58
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M02_L08:
       lea       r9,[rsi+0C]
       mov       eax,[rsi+8]
       jmp       near ptr M02_L01
M02_L09:
       lea       r9d,[rcx+30]
       mov       [rdx-2],r9w
       jmp       short M02_L04
M02_L10:
       movzx     edx,dil
       mov       rcx,rbx
       mov       r8,rsi
       call      qword ptr [7FFC89D06CE8]
       jmp       short M02_L07
M02_L11:
       mov       rcx,rbx
       call      qword ptr [7FFC89D06D18]
       jmp       near ptr M02_L00
M02_L12:
       xor       edx,edx
       mov       [rsp+50],edx
       xor       ebp,ebp
       jmp       short M02_L05
M02_L13:
       mov       [rsp+38],r9
       mov       [rsp+40],eax
       mov       [rsp+28],rdx
       mov       [rsp+30],r8d
       lea       rdx,[rsp+50]
       mov       [rsp+20],rdx
       lea       rdx,[rsp+38]
       lea       r9,[rsp+28]
       mov       r8,r10
       call      qword ptr [7FFC89D06D78]; System.Number.<TryFormatUInt32>g__TryFormatUInt32Slow|24_0[[System.Char, System.Private.CoreLib]](UInt32, System.ReadOnlySpan`1<Char>, System.IFormatProvider, System.Span`1<Char>, Int32 ByRef)
       mov       ebp,eax
       jmp       near ptr M02_L06
M02_L14:
       call      qword ptr [7FFC89817198]
       int       3
; Total bytes of code 439
```
```assembly
; System.Span`1[[System.Char, System.Private.CoreLib]].Slice(Int32, Int32)
       sub       rsp,28
       mov       eax,r8d
       mov       r8d,r9d
       add       r8,rax
       mov       r10d,[rcx+8]
       cmp       r8,r10
       ja        short M03_L00
       mov       rcx,[rcx]
       lea       rax,[rcx+rax*2]
       mov       [rdx],rax
       mov       [rdx+8],r9d
       mov       rax,rdx
       add       rsp,28
       ret
M03_L00:
       call      qword ptr [7FFC89817198]
       int       3
; Total bytes of code 51
```
```assembly
; System.String.Ctor(System.ReadOnlySpan`1<Char>)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,[rcx]
       mov       esi,[rcx+8]
       test      esi,esi
       je        short M04_L00
       mov       edx,esi
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       rdi,rax
       cmp       [rdi],dil
       lea       rcx,[rdi+0C]
       mov       r8d,esi
       add       r8,r8
       mov       rdx,rbx
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rdi
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M04_L00:
       mov       rax,28DA4AD0008
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 88
```
```assembly
; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.Clear()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,48
       mov       rbx,[rcx+8]
       xor       eax,eax
       mov       [rcx+8],rax
       mov       [rcx+18],rax
       mov       [rcx+20],rax
       mov       [rcx+10],eax
       test      rbx,rbx
       je        near ptr M05_L03
       mov       rcx,24D0FC00C88
       mov       rsi,[rcx]
       mov       edi,[rbx+8]
       lea       ecx,[rdi-1]
       or        ecx,0F
       xor       ebp,ebp
       lzcnt     ebp,ecx
       xor       ebp,1F
       add       ebp,0FFFFFFFD
       mov       rcx,gs:[58]
       mov       rcx,[rcx+30]
       cmp       dword ptr [rcx+238],3
       jle       near ptr M05_L04
       mov       rcx,[rcx+240]
       mov       rax,[rcx+18]
       test      rax,rax
       je        near ptr M05_L04
M05_L00:
       mov       rax,[rax+10]
       test      rax,rax
       je        near ptr M05_L05
M05_L01:
       xor       r14d,r14d
       mov       r15d,1
       mov       ecx,[rax+8]
       cmp       ecx,ebp
       jbe       short M05_L02
       mov       r14d,1
       mov       ecx,10
       shlx      ecx,ecx,ebp
       cmp       edi,ecx
       jne       short M05_L06
       mov       ecx,ebp
       shl       rcx,4
       lea       r13,[rax+rcx+10]
       mov       r12,[r13]
       mov       rcx,r13
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [r13+8],ecx
       test      r12,r12
       jne       near ptr M05_L07
M05_L02:
       mov       rcx,24D0FC00C90
       mov       r13,[rcx]
       cmp       byte ptr [r13+9D],0
       jne       near ptr M05_L22
M05_L03:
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
M05_L04:
       mov       ecx,3
       call      qword ptr [7FFC89D95770]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       near ptr M05_L00
M05_L05:
       mov       rcx,rsi
       call      qword ptr [7FFC898CCE88]; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].InitializeTlsBucketsAndTrimming()
       jmp       near ptr M05_L01
M05_L06:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFC89D95EF0]
       mov       rbx,rax
       mov       ecx,29B
       mov       rdx,7FFC895E4000
       call      qword ptr [7FFC898C7798]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rdi
       call      qword ptr [7FFC89A36388]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
M05_L07:
       mov       rcx,[rsi+10]
       cmp       ebp,[rcx+8]
       jae       near ptr M05_L25
       mov       edx,ebp
       mov       rax,[rcx+rdx*8+10]
       test      rax,rax
       jne       short M05_L08
       mov       rcx,rsi
       mov       edx,ebp
       call      qword ptr [7FFC89D95F08]
M05_L08:
       mov       r15,[rax+8]
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      qword ptr [7FFC896A5740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       cmp       byte ptr [7FFC895EB184],0
       je        short M05_L09
       call      qword ptr [7FFC89D95E18]
       mov       r13d,eax
       jmp       short M05_L11
M05_L09:
       mov       ecx,9
       call      qword ptr [7FFC89D95E30]
       mov       r13d,[rax+10]
       mov       ecx,9
       call      qword ptr [7FFC89D95E30]
       lea       ecx,[r13-1]
       mov       [rax+10],ecx
       movzx     eax,r13w
       test      eax,eax
       jne       short M05_L10
       call      qword ptr [7FFC89D95E48]
       mov       r13d,eax
       jmp       short M05_L11
M05_L10:
       sar       r13d,10
M05_L11:
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      qword ptr [7FFC896A5740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       eax,r13d
       xor       edx,edx
       div       dword ptr [7FFC895EB178]
       mov       r13d,edx
       xor       eax,eax
       jmp       near ptr M05_L18
M05_L12:
       cmp       r13d,[r15+8]
       jae       near ptr M05_L25
       mov       ecx,r13d
       mov       rdx,[r15+rcx*8+10]
       mov       [rsp+30],rdx
       cmp       [rdx],dl
       xor       r8d,r8d
       mov       [rsp+3C],r8d
       mov       rcx,rdx
       call      qword ptr [7FFC89BFE448]; System.Threading.Monitor.Enter(System.Object)
       mov       rax,[rsp+30]
       mov       rcx,[rax+8]
       mov       r8d,[rax+10]
       mov       [rsp+38],r8d
       cmp       [rcx+8],r8d
       jbe       short M05_L14
       test      r8d,r8d
       jne       short M05_L15
       xor       edx,edx
       mov       [rax+14],edx
M05_L13:
       mov       edx,r8d
       lea       rcx,[rcx+rdx*8+10]
       mov       rdx,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rsp+38]
       inc       ecx
       mov       rax,[rsp+30]
       mov       [rax+10],ecx
       mov       dword ptr [rsp+3C],1
M05_L14:
       mov       rcx,rax
       call      qword ptr [7FFC896A6820]; System.Threading.Monitor.Exit(System.Object)
       cmp       dword ptr [rsp+3C],0
       je        short M05_L16
       jmp       short M05_L19
M05_L15:
       jmp       short M05_L13
M05_L16:
       inc       r13d
       cmp       [r15+8],r13d
       jne       short M05_L17
       xor       r13d,r13d
M05_L17:
       mov       eax,[rsp+40]
       inc       eax
M05_L18:
       mov       [rsp+40],eax
       cmp       [r15+8],eax
       jg        near ptr M05_L12
       jmp       short M05_L20
M05_L19:
       mov       r15d,1
       jmp       short M05_L21
M05_L20:
       xor       r15d,r15d
M05_L21:
       jmp       near ptr M05_L02
M05_L22:
       test      edi,edi
       je        near ptr M05_L03
       mov       rcx,rbx
       call      qword ptr [7FFC89AED890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r12d,eax
       mov       [rsp+44],edi
       mov       rcx,rsi
       call      qword ptr [7FFC89AED890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       [rsp+20],eax
       mov       rcx,r13
       mov       r8d,r12d
       mov       r9d,[rsp+44]
       mov       edx,3
       call      qword ptr [7FFC89D95F20]
       test      r15d,r14d
       jne       near ptr M05_L03
       mov       rcx,rbx
       call      qword ptr [7FFC89AED890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       ebx,eax
       mov       rcx,rsi
       call      qword ptr [7FFC89AED890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       test      r14d,r14d
       jne       short M05_L23
       mov       ecx,0FFFFFFFF
       mov       edx,1
       jmp       short M05_L24
M05_L23:
       mov       ecx,ebp
       xor       edx,edx
M05_L24:
       mov       [rsp+20],ecx
       mov       [rsp+28],edx
       mov       rcx,r13
       mov       edx,ebx
       mov       r8d,edi
       call      qword ptr [7FFC89D95F38]
       jmp       near ptr M05_L03
M05_L25:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 860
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
; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       push      rbx
       sub       rsp,20
       mov       ebx,ecx
       call      qword ptr [7FFC82DA1D20]; Precode of System.Threading.Thread.GetThreadStaticsBase()
       mov       ecx,ebx
       and       ecx,0FFFFFF
       mov       edx,ecx
       mov       r8d,ebx
       sar       r8d,18
       jne       short M07_L01
       cmp       [rax],ecx
       jle       short M07_L03
       mov       rax,[rax+8]
       cmp       [rax],al
       add       edx,0FFFFFFFE
       movsxd    rcx,edx
       mov       rax,[rax+rcx*8+10]
       test      rax,rax
       je        short M07_L03
M07_L00:
       add       rsp,20
       pop       rbx
       ret
M07_L01:
       mov       ecx,ebx
       sar       ecx,18
       cmp       ecx,2
       jne       short M07_L02
       movsxd    rcx,edx
       add       rax,rcx
       jmp       short M07_L00
M07_L02:
       cmp       [rax+4],edx
       jle       short M07_L03
       mov       rcx,[rax+10]
       movsxd    rax,edx
       mov       rcx,[rcx+rax*8]
       test      rcx,rcx
       je        short M07_L03
       mov       rax,[rcx]
       test      rax,rax
       je        short M07_L03
       jmp       short M07_L00
M07_L03:
       mov       ecx,ebx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
; Total bytes of code 130
```
```assembly
; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rcx,rbx
       call      qword ptr [7FFC82DA4DD0]
       test      eax,eax
       je        short M08_L00
       add       rsp,20
       pop       rbx
       ret
M08_L00:
       mov       rcx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
; Total bytes of code 45
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-10]
       mov       rdx,rax
       test      dl,1
       jne       short M09_L00
       ret
M09_L00:
       jmp       qword ptr [7FFC898CE2B0]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; System.Threading.Monitor.Enter(System.Object)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       test      rbx,rbx
       je        short M10_L01
       mov       rcx,rbx
       call      qword ptr [7FFC82DA1BE0]
       test      eax,eax
       je        short M10_L00
       add       rsp,20
       pop       rbx
       ret
M10_L00:
       mov       rcx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
M10_L01:
       xor       ecx,ecx
       call      qword ptr [7FFC82D9C210]
       int       3
; Total bytes of code 59
```
```assembly
; System.Threading.Monitor.Exit(System.Object)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       test      rbx,rbx
       je        short M11_L01
       mov       rcx,rbx
       call      00007FFCE933DAD0
       mov       esi,eax
       test      esi,esi
       je        short M11_L00
       mov       rcx,7FFC89DC64A4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       ecx,esi
       mov       rdx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFC89D95578]
M11_L00:
       mov       rcx,7FFC89DC64A0
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M11_L01:
       xor       ecx,ecx
       call      qword ptr [7FFC89D95458]
       int       3
; Total bytes of code 92
```
```assembly
; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
       sub       rsp,28
       test      ecx,ecx
       jl        short M12_L00
       add       rsp,28
       ret
M12_L00:
       call      qword ptr [7FFC82DB1910]
       int       3
; Total bytes of code 20
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateJsonObject()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0E8
       vzeroupper
       lea       rbp,[rsp+120]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-0C0],ymm4
       vmovdqu   ymmword ptr [rbp-0A0],ymm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       xor       eax,eax
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       lea       rcx,[rbp-0B0]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rcx,rsp
       mov       [rbp-98],rcx
       mov       rcx,rbp
       mov       [rbp-88],rcx
       mov       byte ptr [rbp-40],1
       mov       dword ptr [rbp-3C],5
       mov       rcx,1F790401340
       mov       rdi,[rcx]
       mov       [rbp-100],rdi
       mov       r14,rdi
       mov       rcx,[r14+20]
       mov       [rbp-48],rcx
       cmp       qword ptr [rbp-48],0
       je        near ptr M00_L43
       lea       rcx,[r14+20]
       mov       r8,[rbp-48]
       test      rcx,rcx
       je        near ptr M00_L42
       xor       edx,edx
       call      00007FFCE92D57D0
       cmp       rax,[rbp-48]
       jne       near ptr M00_L43
M00_L00:
       mov       rcx,[rbp-48]
M00_L01:
       xor       edx,edx
       mov       [rbp-48],rdx
       mov       [rbp-0D0],rcx
       mov       edx,[rcx+18]
       mov       eax,edx
       mov       r8,[rcx+8]
       cmp       [r8+8],eax
       jbe       near ptr M00_L25
       mov       word ptr [r8+rax*2+10],7B
       inc       edx
       mov       [rcx+18],edx
M00_L02:
       xor       r14d,r14d
       cmp       r14d,5
       jge       near ptr M00_L20
M00_L03:
       test      r14d,r14d
       jle       short M00_L04
       mov       rax,[rbp-0D0]
       mov       ecx,[rax+18]
       mov       edx,ecx
       mov       r8,[rax+8]
       cmp       [r8+8],edx
       jbe       near ptr M00_L26
       mov       word ptr [r8+rdx*2+10],2C
       inc       ecx
       mov       [rax+18],ecx
M00_L04:
       mov       ecx,5
       mov       edx,0A
       call      qword ptr [7FFC89C8C978]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       mov       r15d,eax
       test      r15d,r15d
       jle       near ptr M00_L27
       mov       ecx,1
M00_L05:
       test      ecx,ecx
       je        near ptr M00_L28
M00_L06:
       mov       rcx,1F790401390
       mov       r13,[rcx]
       test      r13,r13
       je        near ptr M00_L29
M00_L07:
       test      r15d,r15d
       jle       near ptr M00_L30
       movsxd    rdx,r15d
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       r12,rax
       mov       [rbp-0D8],r12
       cmp       [r12],r12b
       lea       rax,[r12+0C]
       mov       [rbp-0F0],rax
       mov       rdx,offset DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateWord>b__83_0(System.Span`1<Char>, System.ValueTuple`2<Char,Char>)
       cmp       [r13+18],rdx
       jne       near ptr M00_L31
       imul      r8d,r15d,2
       jo        near ptr M00_L40
       test      r8d,r8d
       jle       near ptr M00_L10
       mov       rdx,rax
       mov       [rbp-50],rdx
       xor       ecx,ecx
       mov       r9d,2
       mov       r10,7FFC89B032E8
       mov       [rbp-0A0],r10
       lea       r10,[M00_L08]
       mov       [rbp-90],r10
       lea       r10,[rbp-0B0]
       mov       [rsi+8],r10
       mov       byte ptr [rsi+4],0
       mov       rax,7FFD83793670
       call      rax
M00_L08:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M00_L09
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M00_L09:
       mov       rdx,[rbp-0A8]
       mov       [rsi+8],rdx
       test      eax,eax
       jne       near ptr M00_L37
       xor       edx,edx
       mov       [rbp-50],rdx
       mov       rax,[rbp-0F0]
M00_L10:
       xor       edx,edx
       mov       [rbp-50],rdx
       mov       r13,rax
       mov       [rbp-0F8],r13
       xor       eax,eax
M00_L11:
       mov       [rbp-0C8],rax
       lea       r10,[rax+r13]
       mov       [rbp-0E0],r10
       movzx     r11d,word ptr [r10]
       cmp       r11d,0FFF0
       jge       near ptr M00_L21
       mov       edx,r11d
       imul      rdx,4EC4EC4F
       shr       rdx,23
       imul      edx,1A
       sub       r11d,edx
M00_L12:
       add       r11d,61
       jo        near ptr M00_L40
       cmp       r11d,0FFFF
       ja        near ptr M00_L40
       mov       edx,r11d
       mov       r10,[rbp-0E0]
       mov       [r10],dx
       mov       rax,[rbp-0C8]
       add       rax,2
       dec       r15d
       mov       r13,[rbp-0F8]
       jne       short M00_L11
M00_L13:
       mov       r12,[rbp-0D8]
M00_L14:
       mov       ecx,5
       mov       edx,0F
       call      qword ptr [7FFC89C8C978]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       mov       r15d,eax
       test      r15d,r15d
       jle       near ptr M00_L32
       mov       ecx,1
M00_L15:
       test      ecx,ecx
       je        near ptr M00_L33
M00_L16:
       mov       rcx,1F790401390
       mov       r13,[rcx]
       test      r13,r13
       je        near ptr M00_L34
M00_L17:
       test      r15d,r15d
       jle       near ptr M00_L35
       mov       ecx,r15d
       call      qword ptr [7FFC896B6670]; System.String.FastAllocateString(IntPtr)
       mov       [rbp-0E8],rax
       cmp       [rax],al
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-70],xmm0
       lea       rdx,[rax+0C]
       lea       rcx,[rbp-70]
       mov       r8d,r15d
       call      qword ptr [7FFC89C8D368]; System.Span`1[[System.Char, System.Private.CoreLib]]..ctor(Char ByRef, Int32)
       mov       rcx,offset DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateWord>b__83_0(System.Span`1<Char>, System.ValueTuple`2<Char,Char>)
       cmp       [r13+18],rcx
       jne       near ptr M00_L36
       mov       rcx,[r13+8]
       vmovdqu   xmm0,xmmword ptr [rbp-70]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rdx,[rbp-0C0]
       mov       r8d,7A0061
       call      qword ptr [7FFC89C8D2C0]; DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateWord>b__83_0(System.Span`1<Char>, System.ValueTuple`2<Char,Char>)
M00_L18:
       mov       r13,[rbp-0E8]
M00_L19:
       mov       rcx,[rbp-0D0]
       mov       edx,22
       call      qword ptr [7FFC8982F180]; System.Text.StringBuilder.Append(Char)
       mov       rcx,[rbp-0D0]
       mov       rdx,r12
       call      qword ptr [7FFC8982F228]; System.Text.StringBuilder.Append(System.String)
       mov       rcx,[rbp-0D0]
       mov       edx,22
       call      qword ptr [7FFC8982F180]; System.Text.StringBuilder.Append(Char)
       mov       rcx,[rbp-0D0]
       mov       edx,3A
       call      qword ptr [7FFC8982F180]; System.Text.StringBuilder.Append(Char)
       mov       rcx,[rbp-0D0]
       mov       edx,22
       call      qword ptr [7FFC8982F180]; System.Text.StringBuilder.Append(Char)
       mov       rcx,[rbp-0D0]
       mov       rdx,r13
       call      qword ptr [7FFC8982F228]; System.Text.StringBuilder.Append(System.String)
       mov       rcx,[rbp-0D0]
       mov       edx,22
       call      qword ptr [7FFC8982F180]; System.Text.StringBuilder.Append(Char)
       add       r14d,1
       jo        near ptr M00_L40
       cmp       r14d,5
       jl        near ptr M00_L03
M00_L20:
       mov       rcx,[rbp-0D0]
       mov       edx,7D
       call      qword ptr [7FFC8982F180]; System.Text.StringBuilder.Append(Char)
       mov       rcx,[rbp-0D0]
       call      qword ptr [7FFC898A2200]; System.Text.StringBuilder.ToString()
       mov       rsi,rax
       jmp       near ptr M00_L41
M00_L21:
       xor       edx,edx
       mov       [rbp-54],edx
M00_L22:
       lea       rdx,[rbp-54]
       mov       [rbp-60],rdx
       lea       rdx,[rbp-54]
       mov       r8d,4
       xor       ecx,ecx
       mov       r9d,2
       mov       r11,7FFC89B032E8
       mov       [rbp-0A0],r11
       lea       r11,[M00_L23]
       mov       [rbp-90],r11
       lea       r11,[rbp-0B0]
       mov       [rsi+8],r11
       mov       byte ptr [rsi+4],0
       mov       r10,7FFD83793670
       call      r10
M00_L23:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M00_L24
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M00_L24:
       mov       rdx,[rbp-0A8]
       mov       [rsi+8],rdx
       test      eax,eax
       jne       near ptr M00_L38
       xor       edx,edx
       mov       [rbp-60],rdx
       mov       [rbp-60],rdx
       mov       r11d,[rbp-54]
       and       r11d,1F
       cmp       r11d,19
       ja        near ptr M00_L22
       jmp       near ptr M00_L12
M00_L25:
       mov       edx,7B
       call      qword ptr [7FFC8982F3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       jmp       near ptr M00_L02
M00_L26:
       mov       rcx,rax
       mov       edx,2C
       call      qword ptr [7FFC8982F3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       jmp       near ptr M00_L04
M00_L27:
       xor       ecx,ecx
       jmp       near ptr M00_L05
M00_L28:
       mov       r15d,1
       jmp       near ptr M00_L06
M00_L29:
       mov       rcx,offset MT_System.Buffers.SpanAction<System.Char, System.ValueTuple<System.Char, System.Char>>
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       rcx,1F790401378
       mov       rdx,[rcx]
       lea       rcx,[r13+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,offset DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateWord>b__83_0(System.Span`1<Char>, System.ValueTuple`2<Char,Char>)
       mov       [r13+18],rcx
       mov       rcx,1F790401390
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L07
M00_L30:
       test      r15d,r15d
       jne       near ptr M00_L39
       mov       r12,238253F0008
       jmp       near ptr M00_L14
M00_L31:
       mov       [rbp-0C0],rax
       mov       [rbp-0B8],r15d
       lea       rdx,[rbp-0C0]
       mov       r8d,7A0061
       mov       rcx,[r13+8]
       call      qword ptr [r13+18]
       jmp       near ptr M00_L13
M00_L32:
       xor       ecx,ecx
       jmp       near ptr M00_L15
M00_L33:
       mov       r15d,1
       jmp       near ptr M00_L16
M00_L34:
       mov       rcx,offset MT_System.Buffers.SpanAction<System.Char, System.ValueTuple<System.Char, System.Char>>
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       rcx,1F790401378
       mov       rdx,[rcx]
       lea       rcx,[r13+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,offset DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateWord>b__83_0(System.Span`1<Char>, System.ValueTuple`2<Char,Char>)
       mov       [r13+18],rcx
       mov       rcx,1F790401390
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L17
M00_L35:
       test      r15d,r15d
       jne       short M00_L39
       mov       r13,238253F0008
       jmp       near ptr M00_L19
M00_L36:
       vmovdqu   xmm0,xmmword ptr [rbp-70]
       vmovdqu   xmmword ptr [rbp-0C0],xmm0
       lea       rdx,[rbp-0C0]
       mov       r8d,7A0061
       mov       rcx,[r13+8]
       call      qword ptr [r13+18]
       jmp       near ptr M00_L18
M00_L37:
       mov       ecx,eax
       call      qword ptr [7FFC89D0F3C0]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M00_L38:
       mov       ecx,eax
       call      qword ptr [7FFC89D0F3C0]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M00_L39:
       mov       ecx,28
       call      qword ptr [7FFC898D78D0]
       int       3
M00_L40:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L41:
       mov       rdi,[rbp-100]
       mov       rcx,[rbp-0D0]
       xor       edx,edx
       call      qword ptr [7FFC89C8DC08]; System.Text.StringBuilder.set_Length(Int32)
       mov       rcx,rdi
       mov       rdx,[rbp-0D0]
       call      qword ptr [7FFC89C8DC20]; Microsoft.Extensions.ObjectPool.DefaultObjectPool`1[[System.__Canon, System.Private.CoreLib]].ReturnCore(System.__Canon)
       mov       [rbp-78],rsi
       mov       rbx,[rbp+10]
       mov       rcx,[rbx+90]
       lea       r8,[rbp-78]
       mov       rdx,7FFC89D3F2D0
       cmp       [rcx],ecx
       call      qword ptr [7FFC89D070D8]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,0E8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L42:
       call      qword ptr [7FFC89D0F780]
       int       3
M00_L43:
       mov       rcx,[r14+18]
       lea       rdx,[rbp-48]
       cmp       [rcx],ecx
       call      qword ptr [7FFC89C8DA88]; System.Collections.Concurrent.ConcurrentQueue`1[[System.__Canon, System.Private.CoreLib]].TryDequeue(System.__Canon ByRef)
       test      eax,eax
       je        short M00_L44
       add       r14,2C
       lock dec  dword ptr [r14]
       jmp       near ptr M00_L00
M00_L44:
       mov       rax,[r14+8]
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       rcx,rax
       jmp       near ptr M00_L01
       sub       rsp,28
       vzeroupper
       mov       rcx,[rbp-0D0]
       cmp       [rcx],cl
       xor       edx,edx
       call      qword ptr [7FFC89C8DC08]; System.Text.StringBuilder.set_Length(Int32)
       mov       rcx,1F790401340
       mov       rdi,[rcx]
       mov       rcx,rdi
       mov       rdx,[rbp-0D0]
       call      qword ptr [7FFC89C8DC20]; Microsoft.Extensions.ObjectPool.DefaultObjectPool`1[[System.__Canon, System.Private.CoreLib]].ReturnCore(System.__Canon)
       nop
       add       rsp,28
       ret
; Total bytes of code 1852
```
```assembly
; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-48],rax
       mov       ebx,ecx
       mov       esi,edx
       lea       rcx,[rbp-80]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rdx,rsp
       mov       [rbp-68],rdx
       mov       rdx,rbp
       mov       [rbp-58],rdx
       cmp       ebx,esi
       jge       near ptr M01_L04
       sub       esi,ebx
       dec       esi
       je        near ptr M01_L05
       mov       r14d,esi
       shr       r14d,1
       or        r14d,esi
       mov       edx,r14d
       shr       edx,2
       or        r14d,edx
       mov       edx,r14d
       shr       edx,4
       or        r14d,edx
       mov       edx,r14d
       shr       edx,8
       or        r14d,edx
       mov       edx,r14d
       shr       edx,10
       or        r14d,edx
       xor       edx,edx
       mov       [rbp-3C],edx
M01_L00:
       lea       rdx,[rbp-3C]
       mov       [rbp-48],rdx
       lea       rdx,[rbp-3C]
       mov       r8d,4
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89B032E8
       mov       [rbp-70],rax
       lea       rax,[M01_L01]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFD83793670
       call      rax
M01_L01:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M01_L02
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M01_L02:
       mov       rcx,[rbp-78]
       mov       [rdi+8],rcx
       test      eax,eax
       jne       short M01_L06
       xor       eax,eax
       mov       [rbp-48],rax
       mov       [rbp-48],rax
       mov       eax,r14d
       and       eax,[rbp-3C]
       cmp       eax,esi
       ja        short M01_L00
       add       eax,ebx
M01_L03:
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L04:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFC89D0F648]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC89A44498]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M01_L05:
       mov       eax,ebx
       jmp       short M01_L03
M01_L06:
       mov       ecx,eax
       call      qword ptr [7FFC89D0F3C0]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 342
```
```assembly
; DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateWord>b__83_0(System.Span`1<Char>, System.ValueTuple`2<Char,Char>)
; 			FillWordChars(destination, bounds.minCharacter, bounds.maxCharacter));
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,78
       vzeroupper
       lea       rbp,[rsp+0B0]
       xor       eax,eax
       mov       [rbp-88],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       mov       [rbp-40],rax
       mov       [rbp+20],r8d
       mov       rsi,rdx
       mov       ebx,r8d
       movzx     ebx,bx
       lea       rcx,[rbp-78]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rdx,rsp
       mov       [rbp-60],rdx
       mov       rdx,rbp
       mov       [rbp-50],rdx
       mov       r14,[rsi]
       mov       esi,[rsi+8]
       movzx     r8d,word ptr [rbp+22]
       cmp       ebx,r8d
       je        near ptr M02_L07
       cmp       ebx,61
       jne       near ptr M02_L09
       cmp       r8d,7A
       jne       near ptr M02_L09
       imul      r8d,esi,2
       jo        near ptr M02_L17
       test      r8d,r8d
       jle       short M02_L02
       mov       [rbp-90],r14
       mov       rdx,r14
       mov       [rbp-40],rdx
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89B032E8
       mov       [rbp-68],rax
       lea       rax,[M02_L00]
       mov       [rbp-58],rax
       lea       rax,[rbp-78]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFD83793670
       call      rax
M02_L00:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M02_L01
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M02_L01:
       mov       rcx,[rbp-70]
       mov       [rdi+8],rcx
       test      eax,eax
       jne       near ptr M02_L08
       xor       eax,eax
       mov       [rbp-40],rax
       mov       r14,[rbp-90]
M02_L02:
       xor       ecx,ecx
       mov       [rbp-40],rcx
       test      esi,esi
       jle       short M02_L05
       xor       ebx,ebx
M02_L03:
       lea       rdi,[r14+rbx]
       movzx     eax,word ptr [rdi]
       cmp       eax,0FFF0
       jge       short M02_L06
       mov       ecx,eax
       imul      rcx,4EC4EC4F
       shr       rcx,23
       imul      ecx,1A
       sub       eax,ecx
M02_L04:
       add       eax,61
       jo        near ptr M02_L17
       cmp       eax,0FFFF
       ja        near ptr M02_L17
       mov       [rdi],ax
       add       rbx,2
       dec       esi
       jne       short M02_L03
M02_L05:
       add       rsp,78
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M02_L06:
       xor       ecx,ecx
       mov       edx,1A
       call      qword ptr [7FFC89C8C978]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       jmp       short M02_L04
M02_L07:
       mov       edx,esi
       mov       rcx,r14
       call      qword ptr [7FFC89AFC1B0]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       jmp       short M02_L05
M02_L08:
       mov       ecx,eax
       call      qword ptr [7FFC89D0F3C0]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M02_L09:
       sub       r8d,ebx
       jo        near ptr M02_L17
       mov       edi,r8d
       add       edi,1
       jo        near ptr M02_L17
       cmp       edi,10000
       jne       short M02_L10
       imul      ecx,esi,2
       jo        near ptr M02_L17
       mov       [rbp-88],r14
       mov       [rbp-80],ecx
       lea       rcx,[rbp-88]
       call      qword ptr [7FFC89AF5050]; System.Security.Cryptography.RandomNumberGeneratorImplementation.FillSpan(System.Span`1<Byte>)
       jmp       short M02_L05
M02_L10:
       mov       eax,10000
       xor       edx,edx
       idiv      edi
       mov       r15d,10000
       sub       r15d,edx
       jo        near ptr M02_L17
       test      esi,esi
       je        near ptr M02_L05
M02_L11:
       imul      ecx,esi,2
       jo        near ptr M02_L17
       mov       [rbp-88],r14
       mov       [rbp-80],ecx
       lea       rcx,[rbp-88]
       call      qword ptr [7FFC89AF5050]; System.Security.Cryptography.RandomNumberGeneratorImplementation.FillSpan(System.Span`1<Byte>)
       xor       ecx,ecx
       mov       r8,r14
       mov       r10d,esi
       xor       r9d,r9d
       cmp       r9d,esi
       jge       short M02_L14
M02_L12:
       mov       eax,r9d
       movzx     eax,word ptr [r14+rax*2]
       cmp       eax,r15d
       jge       short M02_L13
       mov       edx,ecx
       add       edx,1
       jo        short M02_L17
       mov       r11d,edx
       cmp       ecx,r10d
       jae       short M02_L16
       mov       ecx,ecx
       cdq
       idiv      edi
       add       edx,ebx
       jo        short M02_L17
       cmp       edx,0FFFF
       ja        short M02_L17
       mov       eax,edx
       mov       [r8+rcx*2],ax
       mov       ecx,r11d
M02_L13:
       inc       r9d
       cmp       r9d,esi
       jl        short M02_L12
M02_L14:
       cmp       ecx,esi
       ja        short M02_L15
       mov       eax,ecx
       lea       r14,[r14+rax*2]
       sub       esi,ecx
       jne       short M02_L11
       jmp       near ptr M02_L05
M02_L15:
       call      qword ptr [7FFC89827198]
       int       3
M02_L16:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M02_L17:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 647
```
```assembly
; System.String.FastAllocateString(IntPtr)
       mov       rdx,rcx
       mov       rcx,offset MT_System.String
       jmp       near ptr 00007FFCE9334D30
; Total bytes of code 18
```
```assembly
; System.Span`1[[System.Char, System.Private.CoreLib]]..ctor(Char ByRef, Int32)
       mov       [rcx],rdx
       mov       [rcx+8],r8d
       ret
; Total bytes of code 8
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
       jbe       short M05_L01
       mov       [r8+rax*2+10],dx
       inc       ecx
       mov       [rbx+18],ecx
M05_L00:
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
M05_L01:
       movzx     edx,dx
       mov       rcx,rbx
       call      qword ptr [7FFC8982F3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       jmp       short M05_L00
; Total bytes of code 60
```
```assembly
; System.Text.StringBuilder.Append(System.String)
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       test      rdx,rdx
       je        short M06_L02
       lea       rax,[rdx+0C]
       mov       esi,[rdx+8]
       test      esi,esi
       je        short M06_L02
       mov       rdi,[rbx+8]
       mov       ebp,[rbx+18]
       lea       ecx,[rsi+rbp]
       cmp       ecx,[rdi+8]
       jbe       short M06_L00
       mov       rcx,rbx
       mov       rdx,rax
       mov       r8d,esi
       call      qword ptr [7FFC8982F1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       jmp       short M06_L02
M06_L00:
       movsxd    r8,ebp
       lea       rcx,[rdi+r8*2+10]
       cmp       esi,2
       jle       short M06_L03
       mov       r8d,esi
       add       r8,r8
       mov       rdx,rax
       call      qword ptr [7FFC896B5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M06_L01:
       add       esi,ebp
       mov       [rbx+18],esi
M06_L02:
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M06_L03:
       movzx     edx,word ptr [rax]
       mov       [rcx],dx
       cmp       esi,2
       jne       short M06_L01
       movzx     eax,word ptr [rax+2]
       mov       [rcx+2],ax
       jmp       short M06_L01
; Total bytes of code 125
```
```assembly
; System.Text.StringBuilder.ToString()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       edx,[rbx+1C]
       add       edx,[rbx+18]
       je        short M07_L02
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       rsi,rax
M07_L00:
       mov       r8d,[rbx+18]
       test      r8d,r8d
       jle       short M07_L01
       mov       rdx,[rbx+8]
       mov       ecx,[rbx+1C]
       lea       eax,[r8+rcx]
       cmp       eax,[rsi+8]
       ja        short M07_L03
       cmp       [rdx+8],r8d
       jb        short M07_L03
       movsxd    rcx,ecx
       lea       rcx,[rsi+rcx*2+0C]
       movsxd    r8,r8d
       add       r8,r8
       add       rdx,10
       call      qword ptr [7FFC896B5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M07_L01:
       mov       rbx,[rbx+10]
       test      rbx,rbx
       jne       short M07_L00
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M07_L02:
       mov       rax,238253F0008
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M07_L03:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       ecx,19655
       mov       rdx,7FFC895F4000
       call      qword ptr [7FFC898D7798]
       mov       rbx,rax
       call      qword ptr [7FFC89D0F798]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFC898DDB60]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 201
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
       call      qword ptr [7FFC82DA37E0]; Precode of System.Text.StringBuilder.ExpandByABlock(Int32)
       mov       rax,[rbx+8]
       cmp       dword ptr [rax+8],0
       jbe       short M08_L00
       mov       [rax+10],si
       inc       dword ptr [rbx+18]
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M08_L00:
       call      qword ptr [7FFC82D88FD8]
       int       3
; Total bytes of code 56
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
       jl        short M09_L01
       cmp       esi,[rbx+20]
       jg        short M09_L02
       test      esi,esi
       jne       near ptr M09_L03
       cmp       qword ptr [rbx+10],0
       jne       short M09_L03
       xor       ecx,ecx
       mov       [rbx+18],rcx
M09_L00:
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M09_L01:
       mov       ecx,3AD
       mov       rdx,7FFC895F4000
       call      qword ptr [7FFC898D7798]
       mov       rdx,rax
       mov       ecx,esi
       call      qword ptr [7FFC89D0F6A8]
       int       3
M09_L02:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFC895F4000
       call      qword ptr [7FFC898D7798]
       mov       rsi,rax
       call      qword ptr [7FFC89D0F720]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFC898DDB60]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M09_L03:
       mov       ecx,[rbx+1C]
       add       ecx,[rbx+18]
       mov       r8d,esi
       sub       r8d,ecx
       test      r8d,r8d
       jle       short M09_L04
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFC89D0F738]
       jmp       near ptr M09_L00
M09_L04:
       mov       rcx,rbx
       mov       edx,esi
       call      qword ptr [7FFC89D0F750]
       mov       rdi,rax
       cmp       rdi,rbx
       je        near ptr M09_L09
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
       jge       short M09_L07
       cmp       ecx,400
       jge       short M09_L05
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       jmp       short M09_L06
M09_L05:
       xor       edx,edx
       call      qword ptr [7FFC89C87558]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rbp,rax
M09_L06:
       mov       rcx,[rdi+8]
       mov       r8d,[rdi+18]
       mov       rdx,rbp
       call      qword ptr [7FFC89825050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[rbx+8]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M09_L08
M09_L07:
       mov       rdx,[rdi+8]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
M09_L08:
       mov       rdx,[rdi+10]
       lea       rcx,[rbx+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rdi+1C]
       mov       [rbx+1C],ecx
M09_L09:
       sub       esi,[rdi+1C]
       mov       [rbx+18],esi
       jmp       near ptr M09_L00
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
       jne       near ptr M10_L10
       mov       rcx,[rbx+8]
       mov       ecx,[rcx+8]
       add       ecx,[rbx+1C]
       mov       rdx,[rdi+8]
       cmp       ecx,[rdx+0C]
       jg        near ptr M10_L11
       cmp       dword ptr [rbx+20],0
       jl        short M10_L02
       cmp       qword ptr [rbx+10],0
       jne       near ptr M10_L03
       xor       ecx,ecx
       mov       [rbx+18],rcx
M10_L00:
       cmp       qword ptr [rsi+20],0
       jne       near ptr M10_L13
       lea       rcx,[rsi+20]
       test      rcx,rcx
       je        near ptr M10_L12
       mov       rdx,rbx
       xor       r8d,r8d
       call      00007FFCE92D57D0
       test      rax,rax
       jne       near ptr M10_L13
M10_L01:
       mov       eax,1
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M10_L02:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFC895F4000
       call      qword ptr [7FFC898D7798]
       mov       rsi,rax
       call      qword ptr [7FFC89D0F720]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFC898DDB60]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M10_L03:
       mov       ecx,[rbx+1C]
       add       ecx,[rbx+18]
       mov       r8d,ecx
       neg       r8d
       test      r8d,r8d
       jle       short M10_L04
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFC89D0F738]
       jmp       near ptr M10_L00
M10_L04:
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFC89D0F750]
       mov       rdi,rax
       cmp       rdi,rbx
       je        near ptr M10_L09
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
       jge       short M10_L07
       cmp       ecx,400
       jge       short M10_L05
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       jmp       short M10_L06
M10_L05:
       xor       edx,edx
       call      qword ptr [7FFC89C87558]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rbp,rax
M10_L06:
       mov       rcx,[rdi+8]
       mov       r8d,[rdi+18]
       mov       rdx,rbp
       call      qword ptr [7FFC89825050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[rbx+8]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M10_L08
M10_L07:
       mov       rdx,[rdi+8]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
M10_L08:
       mov       rdx,[rdi+10]
       lea       rcx,[rbx+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rdi+1C]
       mov       [rbx+1C],ecx
M10_L09:
       mov       ecx,[rdi+1C]
       neg       ecx
       mov       [rbx+18],ecx
       jmp       near ptr M10_L00
M10_L10:
       mov       rdx,rbx
       mov       rcx,[rdi+8]
       call      qword ptr [rdi+18]
       test      eax,eax
       jne       near ptr M10_L00
M10_L11:
       xor       eax,eax
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M10_L12:
       call      qword ptr [7FFC89D0F780]
       int       3
M10_L13:
       lea       rcx,[rsi+2C]
       mov       edx,1
       lock xadd [rcx],edx
       inc       edx
       cmp       edx,[rsi+28]
       jg        short M10_L14
       mov       rcx,[rsi+18]
       mov       rdx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFC89C8DC50]
       jmp       near ptr M10_L01
M10_L14:
       add       rsi,2C
       lock dec  dword ptr [rsi]
       jmp       short M10_L11
; Total bytes of code 543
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
; System.Collections.Concurrent.ConcurrentQueue`1[[System.__Canon, System.Private.CoreLib]].TryDequeue(System.__Canon ByRef)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rsi,rcx
       mov       rbx,rdx
       mov       rdi,[rsi+18]
       mov       rcx,rdi
       mov       rdx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFC82DAEA60]
       test      eax,eax
       jne       short M12_L01
       cmp       qword ptr [rdi+10],0
       je        short M12_L00
       mov       rcx,rsi
       mov       rdx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       jmp       qword ptr [rax]
M12_L00:
       xor       eax,eax
       mov       [rbx],rax
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M12_L01:
       mov       eax,1
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 91
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateKey()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,168
       vzeroupper
       vmovaps   [rsp+150],xmm6
       vmovaps   [rsp+140],xmm7
       vmovaps   [rsp+130],xmm8
       lea       rbp,[rsp+1A0]
       xor       eax,eax
       mov       [rbp-138],rax
       vxorps    xmm4,xmm4,xmm4
       mov       rax,0FFFFFFFFFFFFFF40
M00_L00:
       vmovdqa   xmmword ptr [rbp+rax-70],xmm4
       vmovdqa   xmmword ptr [rbp+rax-60],xmm4
       vmovdqa   xmmword ptr [rbp+rax-50],xmm4
       add       rax,30
       jne       short M00_L00
       mov       [rbp+10],rcx
       lea       rcx,[rbp-170]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rcx,rsp
       mov       [rbp-158],rcx
       mov       rcx,rbp
       mov       [rbp-148],rcx
       lea       rcx,[rbp-90]
       mov       rax,7FFC899E1FF0
       mov       [rbp-160],rax
       lea       rax,[M00_L01]
       mov       [rbp-150],rax
       lea       rax,[rbp-170]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFD85198980
       call      rax
M00_L01:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M00_L02
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M00_L02:
       mov       rcx,[rbp-168]
       mov       [rsi+8],rcx
       test      eax,eax
       jne       near ptr M00_L04
       vmovups   xmm0,[rbp-90]
       vmovups   [rbp-80],xmm0
       mov       rcx,offset MT_System.String
       mov       edx,20
       call      00007FFCE9334D30
       mov       rbx,rax
       lea       rsi,[rbx+0C]
       mov       r8d,[rbx+8]
       cmp       r8d,20
       jl        near ptr M00_L05
       mov       dword ptr [rbp-98],20
       mov       [rbp-0A0],rsi
       vmovups   xmm0,[rbp-80]
       vmovups   xmm1,[7FFC89E121F0]
       vpsrlq    xmm2,xmm0,4
       vpunpcklbw xmm3,xmm2,xmm0
       vpunpckhbw xmm0,xmm2,xmm0
       vbroadcastss xmm2,dword ptr [7FFC89E12200]
       vpand     xmm3,xmm2,xmm3
       vpshufb   xmm3,xmm1,xmm3
       vpand     xmm0,xmm2,xmm0
       vpshufb   xmm0,xmm1,xmm0
       vmovaps   [rbp-0F0],xmm3
       vpshufb   xmm1,xmm3,[7FFC89E12210]
       vmovaps   [rbp-0F0],xmm1
       vxorps    xmm1,xmm1,xmm1
       vmovaps   [rbp-100],xmm1
       vxorps    ymm1,ymm1,ymm1
       vmovdqu   ymmword ptr [rbp-130],ymm1
       vmovdqu   xmmword ptr [rbp-110],xmm1
       vmovaps   [rbp-180],xmm0
       lea       r8,[rbp-180]
       lea       rdx,[rbp-0F0]
       lea       rcx,[rbp-130]
       lea       r9,[rbp-100]
       call      qword ptr [7FFC896B7798]; System.ValueTuple`3[[System.Runtime.Intrinsics.Vector128`1[[System.Byte, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Byte, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]]..ctor(System.Runtime.Intrinsics.Vector128`1<Byte>, System.Runtime.Intrinsics.Vector128`1<Byte>, System.Runtime.Intrinsics.Vector128`1<Byte>)
       vmovaps   xmm0,[rbp-130]
       vmovaps   xmm6,[rbp-120]
       vmovaps   [rbp-180],xmm0
       lea       rdx,[rbp-180]
       lea       rcx,[rbp-0C0]
       call      qword ptr [7FFC89DA70D8]; System.Runtime.Intrinsics.Vector128.Widen(System.Runtime.Intrinsics.Vector128`1<Byte>)
       vmovups   xmm7,[rbp-0C0]
       vmovups   xmm8,[rbp-0B0]
       vmovaps   [rbp-180],xmm6
       lea       rdx,[rbp-180]
       lea       rcx,[rbp-0E0]
       call      qword ptr [7FFC89DA70D8]; System.Runtime.Intrinsics.Vector128.Widen(System.Runtime.Intrinsics.Vector128`1<Byte>)
       vmovups   xmm0,[rbp-0E0]
       vmovups   xmm1,[rbp-0D0]
       vmovups   [rsi],xmm7
       vmovups   [rsi+10],xmm8
       vmovups   [rsi+20],xmm0
       vmovups   [rsi+30],xmm1
       xor       ecx,ecx
       mov       [rbp-0A0],rcx
M00_L03:
       xor       ecx,ecx
       mov       [rbp-0A0],rcx
       mov       [rbp-138],rbx
       mov       rbx,[rbp+10]
       mov       rcx,[rbx+90]
       lea       r8,[rbp-138]
       mov       rdx,7FFC89D951E8
       cmp       [rcx],ecx
       call      qword ptr [7FFC89D2ECE8]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       vmovaps   xmm6,[rsp+150]
       vmovaps   xmm7,[rsp+140]
       vmovaps   xmm8,[rsp+130]
       add       rsp,168
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L04:
       mov       ecx,eax
       call      qword ptr [7FFC89DA62B0]
       int       3
M00_L05:
       xor       ecx,ecx
       mov       [rbp-98],ecx
       jmp       short M00_L03
; Total bytes of code 720
```
```assembly
; System.ValueTuple`3[[System.Runtime.Intrinsics.Vector128`1[[System.Byte, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Byte, System.Private.CoreLib]], System.Private.CoreLib],[System.Runtime.Intrinsics.Vector128`1[[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]]..ctor(System.Runtime.Intrinsics.Vector128`1<Byte>, System.Runtime.Intrinsics.Vector128`1<Byte>, System.Runtime.Intrinsics.Vector128`1<Byte>)
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       vmovups   xmm0,[r8]
       vmovups   [rcx+10],xmm0
       vmovups   xmm0,[r9]
       vmovups   [rcx+20],xmm0
       ret
; Total bytes of code 29
```
```assembly
; System.Runtime.Intrinsics.Vector128.Widen(System.Runtime.Intrinsics.Vector128`1<Byte>)
       vmovups   xmm0,[rdx]
       vpmovzxbw xmm1,xmm0
       vpsrldq   xmm0,xmm0,8
       vpmovzxbw xmm0,xmm0
       vmovups   [rcx],xmm1
       vmovups   [rcx+10],xmm0
       mov       rax,rcx
       ret
; Total bytes of code 32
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

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateLastName()
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       rcx,14C18C01318
       mov       rcx,[rcx]
       cmp       qword ptr [rcx+8],0
       jne       short M00_L01
       mov       rsi,[rcx+18]
M00_L00:
       mov       edi,[rsi+8]
       mov       edx,edi
       mov       ecx,1
       test      edx,edx
       cmovle    edx,ecx
       xor       ecx,ecx
       call      qword ptr [7FFC89D24690]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       cmp       eax,edi
       jae       short M00_L02
       mov       ecx,eax
       mov       rcx,[rsi+rcx*8+10]
       mov       [rsp+28],rcx
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+28]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L01:
       call      qword ptr [7FFC89A441B0]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       mov       rsi,rax
       jmp       short M00_L00
M00_L02:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 132
```
```assembly
; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-48],rax
       mov       ebx,ecx
       mov       esi,edx
       lea       rcx,[rbp-80]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rdx,rsp
       mov       [rbp-68],rdx
       mov       rdx,rbp
       mov       [rbp-58],rdx
       cmp       ebx,esi
       jge       near ptr M01_L04
       sub       esi,ebx
       dec       esi
       je        near ptr M01_L05
       mov       r14d,esi
       shr       r14d,1
       or        r14d,esi
       mov       edx,r14d
       shr       edx,2
       or        r14d,edx
       mov       edx,r14d
       shr       edx,4
       or        r14d,edx
       mov       edx,r14d
       shr       edx,8
       or        r14d,edx
       mov       edx,r14d
       shr       edx,10
       or        r14d,edx
       xor       edx,edx
       mov       [rbp-3C],edx
M01_L00:
       lea       rdx,[rbp-3C]
       mov       [rbp-48],rdx
       lea       rdx,[rbp-3C]
       mov       r8d,4
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89B032E8
       mov       [rbp-70],rax
       lea       rax,[M01_L01]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFD83793670
       call      rax
M01_L01:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M01_L02
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M01_L02:
       mov       rcx,[rbp-78]
       mov       [rdi+8],rcx
       test      eax,eax
       jne       short M01_L06
       xor       eax,eax
       mov       [rbp-48],rax
       mov       [rbp-48],rax
       mov       eax,r14d
       and       eax,[rbp-3C]
       cmp       eax,esi
       ja        short M01_L00
       add       eax,ebx
M01_L03:
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L04:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFC89DA60B8]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC89A44498]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M01_L05:
       mov       eax,ebx
       jmp       short M01_L03
M01_L06:
       mov       ecx,eax
       call      qword ptr [7FFC89DA56C8]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 342
```
```assembly
; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
M02_L00:
       mov       rsi,[rbx+8]
       test      rsi,rsi
       je        short M02_L01
       mov       ecx,[rsi+10]
       cmp       ecx,8
       jne       short M02_L03
       mov       rcx,rbx
       mov       rdx,rsi
       xor       r8d,r8d
       call      qword ptr [7FFC82DAE1B0]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ExecutionAndPublication(System.LazyHelper, Boolean)
M02_L01:
       cmp       qword ptr [rbx+8],0
       jne       short M02_L02
       mov       rax,[rbx+18]
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M02_L02:
       mov       rcx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [rax]
M02_L03:
       cmp       ecx,8
       ja        short M02_L04
       mov       ecx,ecx
       lea       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       edx,[rdx+rcx*4]
       lea       r8,[M02_L00]
       add       rdx,r8
       jmp       rdx
M02_L04:
       mov       rcx,[rsi+8]
       cmp       [rcx],ecx
       call      qword ptr [7FFC82DA4C80]
       int       3
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1A0]
       jmp       short M02_L01
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFC82DAE1A8]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ViaFactory(System.Threading.LazyThreadSafetyMode)
       jmp       short M02_L01
       mov       rcx,[rbx]
       call      qword ptr [7FFC82D8B838]
       mov       rcx,rax
       call      qword ptr [7FFC82D92EA0]
       mov       rcx,rax
       call      qword ptr [7FFC82DB4010]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1B8]
       jmp       near ptr M02_L01
       mov       rax,[rbx+10]
       test      rax,rax
       je        short M02_L05
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1B8]
       jmp       near ptr M02_L01
M02_L05:
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1C8]
       jmp       near ptr M02_L01
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8d,1
       call      qword ptr [7FFC82DAE1B0]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ExecutionAndPublication(System.LazyHelper, Boolean)
       jmp       near ptr M02_L01
; Total bytes of code 269
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateParagraph()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,138
       vzeroupper
       lea       rbp,[rsp+170]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-120],xmm4
       vmovdqa   xmmword ptr [rbp-110],xmm4
       mov       rax,0FFFFFFFFFFFFFF40
M00_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M00_L00
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       lea       rcx,[rbp-0F0]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rcx,rsp
       mov       [rbp-0D8],rcx
       mov       rcx,rbp
       mov       [rbp-0C8],rcx
       mov       byte ptr [rbp-40],1
       mov       dword ptr [rbp-3C],5
       mov       byte ptr [rbp-40],1
       mov       dword ptr [rbp-3C],0A
       mov       rcx,16E72401340
       mov       rdi,[rcx]
       mov       rcx,[rdi+20]
       mov       [rbp-48],rcx
       cmp       qword ptr [rbp-48],0
       je        near ptr M00_L47
       lea       rcx,[rdi+20]
       mov       r8,[rbp-48]
       test      rcx,rcx
       je        near ptr M00_L49
       xor       edx,edx
       call      00007FFCE92D57D0
       cmp       rax,[rbp-48]
       jne       near ptr M00_L47
M00_L01:
       mov       rdi,[rbp-48]
M00_L02:
       xor       ecx,ecx
       mov       [rbp-48],rcx
       mov       [rbp-130],rdi
       xor       edi,edi
       cmp       edi,5
       jl        near ptr M00_L08
M00_L03:
       mov       rcx,[rbp-130]
       cmp       [rcx],ecx
       call      qword ptr [7FFC89872200]; System.Text.StringBuilder.ToString()
       mov       rsi,rax
       jmp       near ptr M00_L46
M00_L04:
       mov       r15,[r14+18]
       mov       r13,[r15+18]
       mov       r12,[r13+8]
       xor       eax,eax
       mov       [rbp-68],eax
M00_L05:
       mov       eax,[r13+60]
       mov       ecx,eax
       and       ecx,[r13+18]
       mov       r8d,[r12+8]
       cmp       ecx,r8d
       jae       near ptr M00_L45
       mov       r10d,ecx
       shl       r10,4
       lea       r9,[r12+r10+10]
       mov       ecx,[r9+8]
       lea       edx,[rax+1]
       sub       ecx,edx
       jne       near ptr M00_L38
       lea       rcx,[r13+60]
       lea       edx,[rax+1]
       mov       [rbp-6C],eax
       lock cmpxchg [rcx],edx
       mov       r11d,[rbp-6C]
       cmp       eax,r11d
       jne       short M00_L05
       mov       eax,r11d
       mov       rdx,[r12+r10+10]
       mov       [rbp-60],rdx
       cmp       byte ptr [r13+1C],0
       jne       short M00_L06
       xor       edx,edx
       mov       [r12+r10+10],rdx
       add       eax,r8d
       mov       [r9+8],eax
M00_L06:
       add       r14,2C
       lock dec  dword ptr [r14]
       jmp       near ptr M00_L10
M00_L07:
       mov       rcx,[rbp-138]
       xor       edx,edx
       call      qword ptr [7FFC89CC4F60]; System.Text.StringBuilder.set_Length(Int32)
       mov       rcx,16E72401340
       mov       rcx,[rcx]
       mov       rdx,[rbp-138]
       call      qword ptr [7FFC89CC4F78]; Microsoft.Extensions.ObjectPool.DefaultObjectPool`1[[System.__Canon, System.Private.CoreLib]].ReturnCore(System.__Canon)
       mov       rcx,[rbp-130]
       mov       rdx,r14
       cmp       [rcx],ecx
       call      qword ptr [7FFC897FF228]; System.Text.StringBuilder.Append(System.String)
       add       edi,1
       jo        near ptr M00_L44
       cmp       edi,5
       jge       near ptr M00_L03
M00_L08:
       test      edi,edi
       jle       short M00_L09
       mov       rax,[rbp-130]
       mov       ecx,[rax+18]
       mov       edx,ecx
       mov       r8,[rax+8]
       cmp       [r8+8],edx
       jbe       near ptr M00_L37
       mov       word ptr [r8+rdx*2+10],20
       inc       ecx
       mov       [rax+18],ecx
M00_L09:
       mov       rcx,16E72401340
       mov       r14,[rcx]
       xor       ecx,ecx
       mov       [rbp-60],rcx
       mov       rcx,[r14+20]
       mov       [rbp-60],rcx
       cmp       qword ptr [rbp-60],0
       je        near ptr M00_L04
       lea       rcx,[r14+20]
       mov       r8,[rbp-60]
       test      rcx,rcx
       je        near ptr M00_L43
       xor       edx,edx
       call      00007FFCE92D57D0
       cmp       rax,[rbp-60]
       jne       near ptr M00_L04
M00_L10:
       mov       r14,[rbp-60]
M00_L11:
       xor       ecx,ecx
       mov       [rbp-60],rcx
       mov       [rbp-138],r14
       xor       r14d,r14d
       cmp       r14d,0A
       jge       near ptr M00_L24
M00_L12:
       mov       ecx,3
       mov       edx,0A
       call      qword ptr [7FFC89C5FD20]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       mov       r15d,eax
       test      r15d,r15d
       jle       near ptr M00_L28
       mov       ecx,1
M00_L13:
       test      ecx,ecx
       je        near ptr M00_L29
M00_L14:
       mov       rcx,16E72401390
       mov       r13,[rcx]
       test      r13,r13
       je        near ptr M00_L30
M00_L15:
       test      r15d,r15d
       jle       near ptr M00_L31
       mov       edx,r15d
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       r12,rax
       mov       [rbp-140],r12
       cmp       [r12],r12b
       lea       rax,[r12+0C]
       mov       rdx,offset DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateWord>b__83_0(System.Span`1<Char>, System.ValueTuple`2<Char,Char>)
       cmp       [r13+18],rdx
       jne       near ptr M00_L32
       mov       [rbp-80],rax
       mov       [rbp-78],r15d
       mov       rdx,[rbp-80]
       mov       r8d,[rbp-78]
       imul      r8d,2
       jo        near ptr M00_L36
       test      r8d,r8d
       jle       short M00_L18
       mov       [rbp-88],rdx
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89AD32E8
       mov       [rbp-0E0],rax
       lea       rax,[M00_L16]
       mov       [rbp-0D0],rax
       lea       rax,[rbp-0F0]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFD83793670
       call      rax
M00_L16:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M00_L17
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M00_L17:
       mov       rcx,[rbp-0E8]
       mov       [rsi+8],rcx
       test      eax,eax
       jne       near ptr M00_L34
       xor       ecx,ecx
       mov       [rbp-88],rcx
M00_L18:
       xor       ecx,ecx
       mov       [rbp-88],rcx
       mov       r15,[rbp-80]
       mov       r13d,[rbp-78]
       test      r13d,r13d
       jle       short M00_L21
       xor       eax,eax
M00_L19:
       mov       [rbp-128],rax
       lea       r8,[r15+rax]
       mov       [rbp-148],r8
       movzx     r10d,word ptr [r8]
       cmp       r10d,0FFF0
       jge       near ptr M00_L25
       mov       ecx,r10d
       imul      rcx,4EC4EC4F
       shr       rcx,23
       imul      ecx,1A
       sub       r10d,ecx
M00_L20:
       add       r10d,61
       jo        near ptr M00_L36
       cmp       r10d,0FFFF
       ja        near ptr M00_L36
       mov       edx,r10d
       mov       r8,[rbp-148]
       mov       [r8],dx
       mov       rax,[rbp-128]
       add       rax,2
       dec       r13d
       jne       short M00_L19
M00_L21:
       mov       r12,[rbp-140]
M00_L22:
       test      r14d,r14d
       je        near ptr M00_L27
       mov       rcx,[rbp-138]
       mov       edx,20
       cmp       [rcx],ecx
       call      qword ptr [7FFC897FF180]; System.Text.StringBuilder.Append(Char)
       mov       rcx,[rbp-138]
       mov       rdx,r12
       call      qword ptr [7FFC897FF228]; System.Text.StringBuilder.Append(System.String)
M00_L23:
       add       r14d,1
       jo        near ptr M00_L36
       cmp       r14d,0A
       jl        near ptr M00_L12
M00_L24:
       mov       rcx,[rbp-138]
       mov       edx,2E
       cmp       [rcx],ecx
       call      qword ptr [7FFC897FF180]; System.Text.StringBuilder.Append(Char)
       mov       rcx,[rbp-138]
       call      qword ptr [7FFC89872200]; System.Text.StringBuilder.ToString()
       mov       r14,rax
       jmp       near ptr M00_L07
M00_L25:
       xor       ecx,ecx
       mov       [rbp-90],ecx
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-0A0],xmm0
       lea       rcx,[rbp-0A0]
       lea       rdx,[rbp-90]
       call      qword ptr [7FFC89C5FD38]; System.Span`1[[System.UInt32, System.Private.CoreLib]]..ctor(UInt32 ByRef)
       vmovdqu   xmm0,xmmword ptr [rbp-0A0]
       vmovdqu   xmmword ptr [rbp-110],xmm0
       lea       rdx,[rbp-110]
       lea       rcx,[rbp-0B0]
       call      qword ptr [7FFC89C5FD50]; System.Runtime.InteropServices.MemoryMarshal.AsBytes[[System.UInt32, System.Private.CoreLib]](System.Span`1<UInt32>)
M00_L26:
       vmovdqu   xmm0,xmmword ptr [rbp-0B0]
       vmovdqu   xmmword ptr [rbp-120],xmm0
       lea       rcx,[rbp-120]
       call      qword ptr [7FFC89AC5050]; System.Security.Cryptography.RandomNumberGeneratorImplementation.FillSpan(System.Span`1<Byte>)
       mov       r10d,[rbp-90]
       and       r10d,1F
       cmp       r10d,19
       ja        short M00_L26
       jmp       near ptr M00_L20
M00_L27:
       cmp       dword ptr [r12+8],0
       jbe       near ptr M00_L35
       movzx     ecx,word ptr [r12+0C]
       call      qword ptr [7FFC89D75EC0]; System.Globalization.TextInfo.ToUpperInvariant(Char)
       mov       edx,eax
       mov       rcx,[rbp-138]
       cmp       [rcx],ecx
       call      qword ptr [7FFC897FF180]; System.Text.StringBuilder.Append(Char)
       lea       rcx,[rbp-58]
       mov       rdx,r12
       mov       r8d,1
       call      qword ptr [7FFC89CC60B8]; System.MemoryExtensions.AsSpan(System.String, Int32)
       lea       rdx,[rbp-58]
       mov       rcx,[rbp-138]
       call      qword ptr [7FFC89CC68B0]; System.Text.StringBuilder.Append(System.ReadOnlySpan`1<Char>)
       jmp       near ptr M00_L23
M00_L28:
       xor       ecx,ecx
       jmp       near ptr M00_L13
M00_L29:
       mov       r15d,1
       jmp       near ptr M00_L14
M00_L30:
       mov       rcx,offset MT_System.Buffers.SpanAction<System.Char, System.ValueTuple<System.Char, System.Char>>
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       rcx,16E72401378
       mov       rdx,[rcx]
       lea       rcx,[r13+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,offset DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateWord>b__83_0(System.Span`1<Char>, System.ValueTuple`2<Char,Char>)
       mov       [r13+18],rcx
       mov       rcx,16E72401390
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L15
M00_L31:
       test      r15d,r15d
       jne       short M00_L33
       mov       r12,1AF073F0008
       jmp       near ptr M00_L22
M00_L32:
       mov       [rbp-100],rax
       mov       [rbp-0F8],r15d
       lea       rdx,[rbp-100]
       mov       r8d,7A0061
       mov       rcx,[r13+8]
       call      qword ptr [r13+18]
       jmp       near ptr M00_L21
M00_L33:
       mov       ecx,28
       call      qword ptr [7FFC898A78D0]
       int       3
M00_L34:
       mov       ecx,eax
       call      qword ptr [7FFC89D74F30]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M00_L35:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L36:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L37:
       mov       rcx,rax
       mov       edx,20
       call      qword ptr [7FFC897FF3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       jmp       near ptr M00_L09
M00_L38:
       test      ecx,ecx
       jge       near ptr M00_L05
       movzx     ecx,byte ptr [r13+1D]
       mov       edx,[r13+0A0]
       mov       r8d,edx
       sub       r8d,eax
       test      r8d,r8d
       jle       short M00_L40
       test      ecx,ecx
       je        short M00_L39
       mov       rcx,[r13+8]
       mov       ecx,[rcx+8]
       add       ecx,ecx
       sub       edx,ecx
       sub       edx,eax
       test      edx,edx
       jle       short M00_L40
M00_L39:
       lea       rcx,[rbp-68]
       mov       edx,0FFFFFFFF
       call      qword ptr [7FFC89D75B00]
       jmp       near ptr M00_L05
M00_L40:
       xor       edx,edx
       mov       [rbp-60],rdx
       cmp       qword ptr [r13+10],0
       jne       short M00_L41
       xor       edx,edx
       mov       [rbp-60],rdx
       jmp       short M00_L42
M00_L41:
       lea       rdx,[rbp-60]
       mov       rcx,r15
       call      qword ptr [7FFC89D75A28]
       test      eax,eax
       jne       near ptr M00_L06
M00_L42:
       mov       rax,[r14+8]
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       r14,rax
       jmp       near ptr M00_L11
M00_L43:
       call      qword ptr [7FFC89D75428]
       int       3
M00_L44:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L45:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L46:
       mov       rcx,[rbp-130]
       xor       edx,edx
       call      qword ptr [7FFC89CC4F60]; System.Text.StringBuilder.set_Length(Int32)
       mov       rcx,16E72401340
       mov       rcx,[rcx]
       mov       rdx,[rbp-130]
       call      qword ptr [7FFC89CC4F78]; Microsoft.Extensions.ObjectPool.DefaultObjectPool`1[[System.__Canon, System.Private.CoreLib]].ReturnCore(System.__Canon)
       mov       [rbp-0B8],rsi
       mov       rbx,[rbp+10]
       mov       rcx,[rbx+90]
       lea       r8,[rbp-0B8]
       mov       rdx,7FFC89D3EE00
       cmp       [rcx],ecx
       call      qword ptr [7FFC89CCE3B8]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,138
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L47:
       mov       r14,[rdi+18]
       mov       r15,[r14+18]
       lea       rdx,[rbp-48]
       mov       rcx,r15
       cmp       [rcx],ecx
       call      qword ptr [7FFC89CC4E40]; System.Collections.Concurrent.ConcurrentQueueSegment`1[[System.__Canon, System.Private.CoreLib]].TryDequeue(System.__Canon ByRef)
       test      eax,eax
       je        short M00_L50
M00_L48:
       add       rdi,2C
       lock dec  dword ptr [rdi]
       jmp       near ptr M00_L01
M00_L49:
       call      qword ptr [7FFC89D75428]
       int       3
M00_L50:
       cmp       qword ptr [r15+10],0
       jne       short M00_L51
       xor       edx,edx
       mov       [rbp-48],rdx
       jmp       short M00_L52
M00_L51:
       lea       rdx,[rbp-48]
       mov       rcx,r14
       call      qword ptr [7FFC89D75A28]
       test      eax,eax
       jne       short M00_L48
M00_L52:
       mov       rax,[rdi+8]
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       rdi,rax
       jmp       near ptr M00_L02
       sub       rsp,28
       vzeroupper
       mov       rcx,[rbp-138]
       cmp       [rcx],cl
       mov       rcx,[rbp-138]
       xor       edx,edx
       call      qword ptr [7FFC89CC4F60]; System.Text.StringBuilder.set_Length(Int32)
       mov       rcx,16E72401340
       mov       rcx,[rcx]
       mov       rdx,[rbp-138]
       call      qword ptr [7FFC89CC4F78]; Microsoft.Extensions.ObjectPool.DefaultObjectPool`1[[System.__Canon, System.Private.CoreLib]].ReturnCore(System.__Canon)
       nop
       add       rsp,28
       ret
       sub       rsp,28
       vzeroupper
       mov       rax,[rbp-130]
       cmp       [rax],al
       mov       rcx,rax
       xor       edx,edx
       call      qword ptr [7FFC89CC4F60]; System.Text.StringBuilder.set_Length(Int32)
       mov       rcx,16E72401340
       mov       rcx,[rcx]
       mov       rdx,[rbp-130]
       call      qword ptr [7FFC89CC4F78]; Microsoft.Extensions.ObjectPool.DefaultObjectPool`1[[System.__Canon, System.Private.CoreLib]].ReturnCore(System.__Canon)
       nop
       add       rsp,28
       ret
; Total bytes of code 2050
```
```assembly
; System.Text.StringBuilder.ToString()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       edx,[rbx+1C]
       add       edx,[rbx+18]
       je        short M01_L02
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       rsi,rax
M01_L00:
       mov       r8d,[rbx+18]
       test      r8d,r8d
       jle       short M01_L01
       mov       rdx,[rbx+8]
       mov       ecx,[rbx+1C]
       lea       eax,[r8+rcx]
       cmp       eax,[rsi+8]
       ja        short M01_L03
       cmp       [rdx+8],r8d
       jb        short M01_L03
       movsxd    rcx,ecx
       lea       rcx,[rsi+rcx*2+0C]
       movsxd    r8,r8d
       add       r8,r8
       add       rdx,10
       call      qword ptr [7FFC89685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M01_L01:
       mov       rbx,[rbx+10]
       test      rbx,rbx
       jne       short M01_L00
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M01_L02:
       mov       rax,1AF073F0008
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M01_L03:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       ecx,19655
       mov       rdx,7FFC895C4000
       call      qword ptr [7FFC898A7798]
       mov       rbx,rax
       call      qword ptr [7FFC89D75638]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFC898ADB60]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 201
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
       jl        short M02_L01
       cmp       esi,[rbx+20]
       jg        short M02_L02
       test      esi,esi
       jne       near ptr M02_L03
       cmp       qword ptr [rbx+10],0
       jne       short M02_L03
       xor       ecx,ecx
       mov       [rbx+18],rcx
M02_L00:
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M02_L01:
       mov       ecx,3AD
       mov       rdx,7FFC895C4000
       call      qword ptr [7FFC898A7798]
       mov       rdx,rax
       mov       ecx,esi
       call      qword ptr [7FFC89D74D08]
       int       3
M02_L02:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFC895C4000
       call      qword ptr [7FFC898A7798]
       mov       rsi,rax
       call      qword ptr [7FFC89D75770]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFC898ADB60]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M02_L03:
       mov       ecx,[rbx+1C]
       add       ecx,[rbx+18]
       mov       r8d,esi
       sub       r8d,ecx
       test      r8d,r8d
       jle       short M02_L04
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFC89D759C8]
       jmp       near ptr M02_L00
M02_L04:
       mov       rcx,rbx
       mov       edx,esi
       call      qword ptr [7FFC89D759E0]; System.Text.StringBuilder.FindChunkForIndex(Int32)
       mov       rdi,rax
       cmp       rdi,rbx
       je        near ptr M02_L09
       mov       rcx,[rbx+8]
       mov       r8d,[rcx+8]
       mov       eax,[rbx+1C]
       add       r8d,eax
       add       eax,[rbx+18]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       r10d,66666667
       mov       eax,r10d
       imul      edx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       edx,eax
       mov       ecx,[rcx+8]
       cmp       edx,ecx
       cmovl     edx,ecx
       cmp       r8d,edx
       cmovg     r8d,edx
       mov       ecx,r8d
       sub       ecx,[rdi+1C]
       mov       rdx,[rdi+8]
       cmp       [rdx+8],ecx
       jge       short M02_L07
       cmp       ecx,400
       jge       short M02_L05
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       jmp       short M02_L06
M02_L05:
       xor       edx,edx
       call      qword ptr [7FFC89C5E910]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rbp,rax
M02_L06:
       mov       rcx,[rdi+8]
       mov       r8d,[rdi+18]
       mov       rdx,rbp
       call      qword ptr [7FFC897F5050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[rbx+8]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M02_L08
M02_L07:
       mov       rdx,[rdi+8]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
M02_L08:
       mov       rdx,[rdi+10]
       lea       rcx,[rbx+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rdi+1C]
       mov       [rbx+1C],ecx
M02_L09:
       sub       esi,[rdi+1C]
       mov       [rbx+18],esi
       jmp       near ptr M02_L00
; Total bytes of code 401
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
       mov       rax,offset Microsoft.Extensions.ObjectPool.StringBuilderPooledObjectPolicy.Return(System.Text.StringBuilder)
       cmp       [rdi+18],rax
       jne       near ptr M03_L14
       mov       rbp,[rbx+8]
       mov       eax,[rbp+8]
       mov       ecx,[rbx+1C]
       add       eax,ecx
       mov       rdx,[rdi+8]
       cmp       eax,[rdx+0C]
       jg        near ptr M03_L15
       cmp       dword ptr [rbx+20],0
       jl        near ptr M03_L12
       cmp       qword ptr [rbx+10],0
       je        near ptr M03_L08
       mov       eax,ecx
       add       eax,[rbx+18]
       mov       edi,eax
       neg       edi
       test      edi,edi
       jg        near ptr M03_L07
       mov       rdi,rbx
       test      ecx,ecx
       jle       short M03_L01
M03_L00:
       mov       rdi,[rdi+10]
       cmp       dword ptr [rdi+1C],0
       jg        short M03_L00
M03_L01:
       cmp       rdi,rbx
       je        near ptr M03_L06
       add       ecx,[rbp+8]
       lea       edx,[rax+rax*2]
       add       edx,edx
       mov       r8d,66666667
       mov       eax,r8d
       imul      edx
       mov       eax,edx
       shr       eax,1F
       sar       edx,1
       add       edx,eax
       mov       eax,[rbp+8]
       cmp       edx,eax
       cmovl     edx,eax
       cmp       ecx,edx
       cmovg     ecx,edx
       sub       ecx,[rdi+1C]
       mov       rdx,[rdi+8]
       cmp       [rdx+8],ecx
       jge       short M03_L02
       cmp       ecx,400
       jge       short M03_L03
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       jmp       short M03_L04
M03_L02:
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M03_L05
M03_L03:
       xor       edx,edx
       call      qword ptr [7FFC89C5E910]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rbp,rax
M03_L04:
       mov       rcx,[rdi+8]
       mov       r8d,[rdi+18]
       mov       rdx,rbp
       call      qword ptr [7FFC897F5050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[rbx+8]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
M03_L05:
       mov       rdx,[rdi+10]
       lea       rcx,[rbx+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       edx,[rdi+1C]
       mov       [rbx+1C],edx
M03_L06:
       mov       edx,[rdi+1C]
       neg       edx
       mov       [rbx+18],edx
       jmp       short M03_L09
M03_L07:
       mov       edx,[rbx+18]
       mov       ecx,edx
       mov       r8d,edi
       add       rcx,r8
       mov       r8d,[rbp+8]
       cmp       rcx,r8
       ja        near ptr M03_L13
       mov       edx,edx
       lea       rcx,[rbp+rdx*2+10]
       mov       edx,edi
       xor       r8d,r8d
       call      qword ptr [7FFC89ACC1B0]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       add       [rbx+18],edi
       jmp       short M03_L09
M03_L08:
       xor       ecx,ecx
       mov       [rbx+18],rcx
M03_L09:
       cmp       qword ptr [rsi+20],0
       jne       short M03_L11
       lea       rcx,[rsi+20]
       test      rcx,rcx
       je        near ptr M03_L16
       mov       rdx,rbx
       xor       r8d,r8d
       call      00007FFCE92D57D0
       test      rax,rax
       jne       short M03_L11
M03_L10:
       mov       eax,1
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M03_L11:
       lea       rcx,[rsi+2C]
       mov       edx,1
       lock xadd [rcx],edx
       inc       edx
       cmp       edx,[rsi+28]
       jg        near ptr M03_L18
       mov       rsi,[rsi+18]
       mov       rcx,[rsi+10]
       mov       rdx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFC89CCE3A0]; System.Collections.Concurrent.ConcurrentQueueSegment`1[[System.__Canon, System.Private.CoreLib]].TryEnqueue(System.__Canon)
       test      eax,eax
       jne       short M03_L10
       jmp       near ptr M03_L17
M03_L12:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFC895C4000
       call      qword ptr [7FFC898A7798]
       mov       rsi,rax
       call      qword ptr [7FFC89D75770]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFC898ADB60]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M03_L13:
       mov       rcx,rbx
       mov       r8d,edi
       xor       edx,edx
       call      qword ptr [7FFC89D75E78]
       jmp       near ptr M03_L09
M03_L14:
       mov       rdx,rbx
       mov       rcx,[rdi+8]
       call      qword ptr [rdi+18]
       test      eax,eax
       jne       near ptr M03_L09
M03_L15:
       xor       eax,eax
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M03_L16:
       call      qword ptr [7FFC89D75428]
       int       3
M03_L17:
       mov       rcx,rsi
       mov       rdx,rbx
       call      qword ptr [7FFC89D75B18]
       jmp       near ptr M03_L10
M03_L18:
       add       rsi,2C
       lock dec  dword ptr [rsi]
       jmp       short M03_L15
; Total bytes of code 599
```
```assembly
; System.Text.StringBuilder.Append(System.String)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       test      rdx,rdx
       je        short M04_L01
       lea       rax,[rdx+0C]
       mov       r8d,[rdx+8]
       test      r8d,r8d
       je        short M04_L01
       mov       rcx,[rbx+8]
       mov       edx,[rbx+18]
       lea       esi,[rdx+r8]
       cmp       esi,[rcx+8]
       ja        short M04_L03
       movsxd    rdx,edx
       lea       rcx,[rcx+rdx*2+10]
       cmp       r8d,2
       jle       short M04_L02
       mov       r8d,r8d
       add       r8,r8
       mov       rdx,rax
       call      qword ptr [7FFC89685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M04_L00:
       mov       [rbx+18],esi
M04_L01:
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M04_L02:
       movzx     edx,word ptr [rax]
       mov       [rcx],dx
       cmp       r8d,2
       jne       short M04_L00
       movzx     eax,word ptr [rax+2]
       mov       [rcx+2],ax
       jmp       short M04_L00
M04_L03:
       mov       rcx,rbx
       mov       rdx,rax
       call      qword ptr [7FFC897FF1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       jmp       short M04_L01
; Total bytes of code 121
```
```assembly
; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-48],rax
       mov       ebx,ecx
       mov       esi,edx
       lea       rcx,[rbp-80]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rdx,rsp
       mov       [rbp-68],rdx
       mov       rdx,rbp
       mov       [rbp-58],rdx
       cmp       ebx,esi
       jge       near ptr M05_L04
       sub       esi,ebx
       dec       esi
       je        near ptr M05_L05
       mov       r14d,esi
       shr       r14d,1
       or        r14d,esi
       mov       edx,r14d
       shr       edx,2
       or        r14d,edx
       mov       edx,r14d
       shr       edx,4
       or        r14d,edx
       mov       edx,r14d
       shr       edx,8
       or        r14d,edx
       mov       edx,r14d
       shr       edx,10
       or        r14d,edx
       xor       edx,edx
       mov       [rbp-3C],edx
M05_L00:
       lea       rdx,[rbp-3C]
       mov       [rbp-48],rdx
       lea       rdx,[rbp-3C]
       mov       r8d,4
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89AD32E8
       mov       [rbp-70],rax
       lea       rax,[M05_L01]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFD83793670
       call      rax
M05_L01:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M05_L02
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M05_L02:
       mov       rcx,[rbp-78]
       mov       [rdi+8],rcx
       test      eax,eax
       jne       short M05_L06
       xor       eax,eax
       mov       [rbp-48],rax
       mov       [rbp-48],rax
       mov       eax,r14d
       and       eax,[rbp-3C]
       cmp       eax,esi
       ja        short M05_L00
       add       eax,ebx
M05_L03:
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M05_L04:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFC89D75980]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC89A14498]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M05_L05:
       mov       eax,ebx
       jmp       short M05_L03
M05_L06:
       mov       ecx,eax
       call      qword ptr [7FFC89D74F30]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 342
```
```assembly
; DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateWord>b__83_0(System.Span`1<Char>, System.ValueTuple`2<Char,Char>)
; 			FillWordChars(destination, bounds.minCharacter, bounds.maxCharacter));
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,78
       vzeroupper
       lea       rbp,[rsp+0B0]
       xor       eax,eax
       mov       [rbp-88],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       mov       [rbp-40],rax
       mov       [rbp+20],r8d
       mov       rsi,rdx
       mov       ebx,r8d
       movzx     ebx,bx
       lea       rcx,[rbp-78]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rdx,rsp
       mov       [rbp-60],rdx
       mov       rdx,rbp
       mov       [rbp-50],rdx
       mov       r14,[rsi]
       mov       esi,[rsi+8]
       movzx     r8d,word ptr [rbp+22]
       cmp       ebx,r8d
       je        near ptr M06_L07
       cmp       ebx,61
       jne       near ptr M06_L09
       cmp       r8d,7A
       jne       near ptr M06_L09
       imul      r8d,esi,2
       jo        near ptr M06_L17
       test      r8d,r8d
       jle       short M06_L02
       mov       [rbp-90],r14
       mov       rdx,r14
       mov       [rbp-40],rdx
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89AD32E8
       mov       [rbp-68],rax
       lea       rax,[M06_L00]
       mov       [rbp-58],rax
       lea       rax,[rbp-78]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFD83793670
       call      rax
M06_L00:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M06_L01
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M06_L01:
       mov       rcx,[rbp-70]
       mov       [rdi+8],rcx
       test      eax,eax
       jne       near ptr M06_L08
       xor       eax,eax
       mov       [rbp-40],rax
       mov       r14,[rbp-90]
M06_L02:
       xor       ecx,ecx
       mov       [rbp-40],rcx
       test      esi,esi
       jle       short M06_L05
       xor       ebx,ebx
M06_L03:
       lea       rdi,[r14+rbx]
       movzx     eax,word ptr [rdi]
       cmp       eax,0FFF0
       jge       short M06_L06
       mov       ecx,eax
       imul      rcx,4EC4EC4F
       shr       rcx,23
       imul      ecx,1A
       sub       eax,ecx
M06_L04:
       add       eax,61
       jo        near ptr M06_L17
       cmp       eax,0FFFF
       ja        near ptr M06_L17
       mov       [rdi],ax
       add       rbx,2
       dec       esi
       jne       short M06_L03
M06_L05:
       add       rsp,78
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M06_L06:
       xor       ecx,ecx
       mov       edx,1A
       call      qword ptr [7FFC89C5FD20]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       jmp       short M06_L04
M06_L07:
       mov       edx,esi
       mov       rcx,r14
       call      qword ptr [7FFC89ACC1B0]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       jmp       short M06_L05
M06_L08:
       mov       ecx,eax
       call      qword ptr [7FFC89D74F30]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M06_L09:
       sub       r8d,ebx
       jo        near ptr M06_L17
       mov       edi,r8d
       add       edi,1
       jo        near ptr M06_L17
       cmp       edi,10000
       jne       short M06_L10
       imul      ecx,esi,2
       jo        near ptr M06_L17
       mov       [rbp-88],r14
       mov       [rbp-80],ecx
       lea       rcx,[rbp-88]
       call      qword ptr [7FFC89AC5050]; System.Security.Cryptography.RandomNumberGeneratorImplementation.FillSpan(System.Span`1<Byte>)
       jmp       short M06_L05
M06_L10:
       mov       eax,10000
       xor       edx,edx
       idiv      edi
       mov       r15d,10000
       sub       r15d,edx
       jo        near ptr M06_L17
       test      esi,esi
       je        near ptr M06_L05
M06_L11:
       imul      ecx,esi,2
       jo        near ptr M06_L17
       mov       [rbp-88],r14
       mov       [rbp-80],ecx
       lea       rcx,[rbp-88]
       call      qword ptr [7FFC89AC5050]; System.Security.Cryptography.RandomNumberGeneratorImplementation.FillSpan(System.Span`1<Byte>)
       xor       ecx,ecx
       mov       r8,r14
       mov       r10d,esi
       xor       r9d,r9d
       cmp       r9d,esi
       jge       short M06_L14
M06_L12:
       mov       eax,r9d
       movzx     eax,word ptr [r14+rax*2]
       cmp       eax,r15d
       jge       short M06_L13
       mov       edx,ecx
       add       edx,1
       jo        short M06_L17
       mov       r11d,edx
       cmp       ecx,r10d
       jae       short M06_L16
       mov       ecx,ecx
       cdq
       idiv      edi
       add       edx,ebx
       jo        short M06_L17
       cmp       edx,0FFFF
       ja        short M06_L17
       mov       eax,edx
       mov       [r8+rcx*2],ax
       mov       ecx,r11d
M06_L13:
       inc       r9d
       cmp       r9d,esi
       jl        short M06_L12
M06_L14:
       cmp       ecx,esi
       ja        short M06_L15
       mov       eax,ecx
       lea       r14,[r14+rax*2]
       sub       esi,ecx
       jne       short M06_L11
       jmp       near ptr M06_L05
M06_L15:
       call      qword ptr [7FFC897F7198]
       int       3
M06_L16:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M06_L17:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 647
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
       jbe       short M07_L01
       mov       [r8+rax*2+10],dx
       inc       ecx
       mov       [rbx+18],ecx
M07_L00:
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
M07_L01:
       movzx     edx,dx
       mov       rcx,rbx
       call      qword ptr [7FFC897FF3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       jmp       short M07_L00
; Total bytes of code 60
```
```assembly
; System.Span`1[[System.UInt32, System.Private.CoreLib]]..ctor(UInt32 ByRef)
       mov       [rcx],rdx
       mov       dword ptr [rcx+8],1
       ret
; Total bytes of code 11
```
```assembly
; System.Runtime.InteropServices.MemoryMarshal.AsBytes[[System.UInt32, System.Private.CoreLib]](System.Span`1<UInt32>)
       sub       rsp,28
       mov       rax,[rdx]
       imul      edx,[rdx+8],4
       jo        short M09_L00
       mov       [rcx],rax
       mov       [rcx+8],edx
       mov       rax,rcx
       add       rsp,28
       ret
M09_L00:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 33
```
```assembly
; System.Security.Cryptography.RandomNumberGeneratorImplementation.FillSpan(System.Span`1<Byte>)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-40],rax
       mov       rbx,rcx
       lea       rcx,[rbp-78]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rdx,rsp
       mov       [rbp-60],rdx
       mov       rdx,rbp
       mov       [rbp-50],rdx
       mov       rdx,[rbx]
       mov       r8d,[rbx+8]
       test      r8d,r8d
       jle       short M10_L02
       mov       [rbp-40],rdx
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89AD32E8
       mov       [rbp-68],rax
       lea       rax,[M10_L00]
       mov       [rbp-58],rax
       lea       rax,[rbp-78]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFD83793670
       call      rax
M10_L00:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M10_L01
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M10_L01:
       mov       rcx,[rbp-70]
       mov       [rsi+8],rcx
       test      eax,eax
       jne       short M10_L03
       xor       eax,eax
       mov       [rbp-40],rax
M10_L02:
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M10_L03:
       mov       ecx,eax
       call      qword ptr [7FFC89D74F30]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 206
```
```assembly
; System.Globalization.TextInfo.ToUpperInvariant(Char)
       movzx     eax,cx
       cmp       eax,7F
       jg        short M11_L00
       lea       ecx,[rax-61]
       mov       edx,eax
       and       edx,5F
       cmp       ecx,19
       cmovbe    eax,edx
       ret
M11_L00:
       mov       rcx,16E884000E8
       mov       rcx,[rcx]
       mov       edx,eax
       mov       r8d,1
       jmp       qword ptr [7FFC89D75A10]
; Total bytes of code 50
```
```assembly
; System.MemoryExtensions.AsSpan(System.String, Int32)
       sub       rsp,28
       test      rdx,rdx
       je        short M12_L01
       mov       eax,[rdx+8]
       cmp       eax,r8d
       jb        short M12_L02
       mov       r10d,r8d
       lea       rdx,[rdx+r10*2+0C]
       sub       eax,r8d
       mov       [rcx],rdx
       mov       [rcx+8],eax
M12_L00:
       mov       rax,rcx
       add       rsp,28
       ret
M12_L01:
       test      r8d,r8d
       jne       short M12_L02
       xor       eax,eax
       mov       [rcx],rax
       mov       [rcx+8],rax
       jmp       short M12_L00
M12_L02:
       mov       ecx,21
       call      qword ptr [7FFC898A78D0]
       int       3
; Total bytes of code 70
```
```assembly
; System.Text.StringBuilder.Append(System.ReadOnlySpan`1<Char>)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rax,[rdx]
       mov       r8d,[rdx+8]
       test      r8d,r8d
       je        short M13_L01
       mov       rcx,[rbx+8]
       mov       edx,[rbx+18]
       lea       esi,[rdx+r8]
       cmp       esi,[rcx+8]
       ja        short M13_L03
       movsxd    rdx,edx
       lea       rcx,[rcx+rdx*2+10]
       cmp       r8d,2
       jle       short M13_L02
       mov       r8d,r8d
       add       r8,r8
       mov       rdx,rax
       call      qword ptr [7FFC89685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M13_L00:
       mov       [rbx+18],esi
M13_L01:
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M13_L02:
       movzx     edx,word ptr [rax]
       mov       [rcx],dx
       cmp       r8d,2
       jne       short M13_L00
       movzx     eax,word ptr [rax+2]
       mov       [rcx+2],ax
       jmp       short M13_L00
M13_L03:
       mov       rcx,rbx
       mov       rdx,rax
       call      qword ptr [7FFC897FF1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       jmp       short M13_L01
; Total bytes of code 115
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
       call      qword ptr [7FFC82DA37E0]; Precode of System.Text.StringBuilder.ExpandByABlock(Int32)
       mov       rax,[rbx+8]
       cmp       dword ptr [rax+8],0
       jbe       short M14_L00
       mov       [rax+10],si
       inc       dword ptr [rbx+18]
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M14_L00:
       call      qword ptr [7FFC82D88FD8]
       int       3
; Total bytes of code 56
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
M16_L00:
       mov       ebp,[rbx+60]
       mov       eax,ebp
       and       eax,[rbx+18]
       mov       r14d,[rdi+8]
       cmp       eax,r14d
       jae       near ptr M16_L05
       mov       r15d,eax
       shl       r15,4
       lea       r13,[rdi+r15+10]
       mov       ecx,[r13+8]
       lea       edx,[rbp+1]
       sub       ecx,edx
       jne       short M16_L02
       lea       rcx,[rbx+60]
       mov       eax,ebp
       lock cmpxchg [rcx],edx
       cmp       eax,ebp
       jne       short M16_L00
       mov       rdx,[rdi+r15+10]
       mov       rcx,rsi
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       cmp       byte ptr [rbx+1C],0
       jne       short M16_L01
       xor       eax,eax
       mov       [rdi+r15+10],rax
       add       ebp,r14d
       mov       [r13+8],ebp
M16_L01:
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
M16_L02:
       test      ecx,ecx
       jge       short M16_L00
       movzx     ecx,byte ptr [rbx+1D]
       mov       edx,[rbx+0A0]
       mov       eax,edx
       sub       eax,ebp
       test      eax,eax
       jle       short M16_L04
       test      ecx,ecx
       je        short M16_L03
       mov       rcx,[rbx+8]
       mov       ecx,[rcx+8]
       add       ecx,ecx
       sub       edx,ecx
       sub       edx,ebp
       test      edx,edx
       jle       short M16_L04
M16_L03:
       lea       rcx,[rsp+28]
       mov       edx,0FFFFFFFF
       call      qword ptr [7FFC89D75B00]
       jmp       near ptr M16_L00
M16_L04:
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
M16_L05:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 231
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateRandomFileName()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,58
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+20],ymm4
       vmovdqa   xmmword ptr [rsp+40],xmm4
       xor       eax,eax
       mov       [rsp+50],rax
       mov       rbx,rcx
       mov       ecx,0A
       call      qword ptr [7FFC89D1ECB8]; DotNetTips.Spargine.Tester.RandomData.GenerateFileNameWord(Int32)
       mov       rsi,rax
       mov       rcx,offset MT_System.String
       mov       edx,1
       call      00007FFCE9334D30
       mov       rdi,rax
       mov       word ptr [rdi+0C],2E
       test      rsi,rsi
       je        near ptr M00_L07
       mov       ebp,[rsi+8]
       test      ebp,ebp
       je        near ptr M00_L07
       mov       r14d,[rdi+8]
       test      r14d,r14d
       je        near ptr M00_L08
       mov       r15d,ebp
       mov       edx,r14d
       lea       rdx,[r15+rdx+0F]
       cmp       rdx,7FFFFFFF
       jg        near ptr M00_L09
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       r13,rax
       cmp       [r13],r13b
       lea       r12,[r13+0C]
       mov       rcx,r12
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFC896B5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       lea       rcx,[r12+r15*2]
       mov       r8d,r14d
       add       r8,r8
       lea       rdx,[rdi+0C]
       call      qword ptr [7FFC896B5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       add       ebp,r14d
       movsxd    rax,ebp
       lea       rax,[r12+rax*2]
       vmovups   xmm0,[7FFC8976AD20]
       vmovups   [rax],xmm0
       mov       rcx,74002E00730070
       mov       [rax+10],rcx
       mov       dword ptr [rax+18],6D0065
       mov       word ptr [rax+1C],70
M00_L00:
       mov       rcx,1F37F401348
       mov       rsi,[rcx]
       test      r13,r13
       je        near ptr M00_L10
       cmp       dword ptr [r13+8],0
       je        near ptr M00_L05
       lea       rcx,[r13+0C]
       mov       eax,[r13+8]
       mov       [rsp+40],rcx
       mov       [rsp+48],eax
       lea       rcx,[rsp+40]
       call      qword ptr [7FFC898DD878]; System.IO.Path.IsPathRooted(System.ReadOnlySpan`1<Char>)
       test      eax,eax
       je        short M00_L01
       jmp       near ptr M00_L06
M00_L01:
       add       rsi,0C
       lea       rdi,[r13+0C]
       mov       ebp,[r13+8]
       movzx     ecx,word ptr [rsi+42]
       cmp       ecx,5C
       je        short M00_L03
       cmp       ecx,2F
       je        short M00_L03
       movzx     ecx,word ptr [rdi]
       cmp       ecx,5C
       je        near ptr M00_L11
       cmp       ecx,2F
       sete      cl
       movzx     ecx,cl
M00_L02:
       test      ecx,ecx
       jne       short M00_L03
       mov       rcx,23414267394
       mov       [rsp+40],rsi
       mov       dword ptr [rsp+48],22
       mov       [rsp+30],rcx
       mov       dword ptr [rsp+38],1
       mov       [rsp+20],rdi
       mov       [rsp+28],ebp
       lea       rcx,[rsp+40]
       lea       rdx,[rsp+30]
       lea       r8,[rsp+20]
       call      qword ptr [7FFC898DD8A8]; System.String.Concat(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>)
       mov       r13,rax
       jmp       short M00_L04
M00_L03:
       mov       [rsp+40],rsi
       mov       dword ptr [rsp+48],22
       mov       [rsp+30],rdi
       mov       [rsp+38],ebp
       lea       rcx,[rsp+40]
       lea       rdx,[rsp+30]
       call      qword ptr [7FFC89A4DB00]; System.String.Concat(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>)
       mov       r13,rax
M00_L04:
       jmp       short M00_L06
M00_L05:
       mov       r13,rsi
M00_L06:
       mov       [rsp+50],r13
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+50]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rbx+8],rcx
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
M00_L07:
       mov       rcx,rdi
       mov       rdx,234142716E8
       call      qword ptr [7FFC896B7840]; System.String.Concat(System.String, System.String)
       mov       r13,rax
       jmp       near ptr M00_L00
M00_L08:
       mov       rcx,rsi
       mov       rdx,234142716E8
       call      qword ptr [7FFC896B7840]; System.String.Concat(System.String, System.String)
       mov       r13,rax
       jmp       near ptr M00_L00
M00_L09:
       call      qword ptr [7FFC89DA57D0]
       int       3
M00_L10:
       mov       ecx,1C48A
       mov       rdx,7FFC895F4000
       call      qword ptr [7FFC898D7798]
       mov       rcx,rax
       call      qword ptr [7FFC89DA4F00]
       int       3
M00_L11:
       mov       ecx,1
       jmp       near ptr M00_L02
; Total bytes of code 648
```
```assembly
; DotNetTips.Spargine.Tester.RandomData.GenerateFileNameWord(Int32)
       push      rbp
       push      r14
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,40
       lea       rbp,[rsp+20]
       xor       eax,eax
       mov       [rbp+18],rax
       mov       rax,0B22952DC360F
       mov       [rbp+8],rax
       mov       ebx,ecx
; 		Span<byte> randomBytes = stackalloc byte[length];
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       ecx,ebx
       mov       rsi,rcx
       test      rsi,rsi
       je        short M01_L01
       add       rsi,0F
       shr       rsi,4
       add       rsp,20
M01_L00:
       push      0
       push      0
       dec       rsi
       jne       short M01_L00
       sub       rsp,20
       lea       rsi,[rsp+20]
M01_L01:
       test      ebx,ebx
       jl        near ptr M01_L10
       mov       edi,ebx
; 		RandomNumberGenerator.Fill(randomBytes);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       test      edi,edi
       jle       short M01_L02
       mov       rcx,rsi
       mov       [rbp+18],rcx
       mov       edx,edi
       call      qword ptr [7FFC89AF5080]; System.Security.Cryptography.RandomNumberGeneratorImplementation.GetBytes(Byte*, Int32)
       xor       ecx,ecx
       mov       [rbp+18],rcx
M01_L02:
       xor       ecx,ecx
       mov       [rbp+18],rcx
; 		var charBuffer = ArrayPool<char>.Shared.Rent(length);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rcx,1F37F400C88
       mov       r14,[rcx]
       mov       rcx,r14
       mov       edx,edi
       call      qword ptr [7FFC8997FB48]; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Rent(Int32)
       mov       rdx,rax
       mov       [rbp+10],rdx
; 			for (var wordIndex = 0; wordIndex < length; wordIndex++)
; 			     ^^^^^^^^^^^^^^^^^
       xor       ecx,ecx
       test      edi,edi
       jle       short M01_L04
       test      rdx,rdx
       je        short M01_L05
       cmp       [rdx+8],edi
       jl        short M01_L05
; 				charBuffer[wordIndex] = (char)(DefaultMinCharacterRandomFile + (randomBytes[wordIndex] % range));
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
M01_L03:
       mov       r8d,ecx
       movzx     eax,byte ptr [rsi+r8]
       mov       r10d,eax
       imul      r10,4EC4EC4F
       shr       r10,23
       imul      r10d,1A
       sub       eax,r10d
       add       eax,41
       jo        short M01_L07
       cmp       eax,0FFFF
       ja        short M01_L07
       mov       [rdx+r8*2+10],ax
       add       ecx,1
       jo        short M01_L07
       cmp       ecx,ebx
       jl        short M01_L03
; 			return new string(charBuffer, 0, length);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
M01_L04:
       mov       rcx,rdx
       mov       r8d,ebx
       xor       edx,edx
       call      System.String.Ctor(Char[], Int32, Int32)
       mov       rbx,rax
       jmp       short M01_L08
M01_L05:
       mov       eax,ecx
       movzx     r8d,byte ptr [rsi+rax]
       mov       eax,r8d
       imul      rax,4EC4EC4F
       shr       rax,23
       imul      eax,1A
       sub       r8d,eax
       add       r8d,41
       jo        short M01_L07
       cmp       r8d,0FFFF
       ja        short M01_L07
       mov       eax,r8d
       cmp       ecx,[rdx+8]
       jae       short M01_L06
       mov       r8d,ecx
       mov       [rdx+r8*2+10],ax
       add       ecx,1
       jo        short M01_L07
       cmp       ecx,edi
       jl        short M01_L05
       jmp       short M01_L04
M01_L06:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L07:
       call      CORINFO_HELP_OVERFLOW
       int       3
; 			ArrayPool<char>.Shared.Return(charBuffer);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
M01_L08:
       mov       rcx,r14
       mov       rdx,[rbp+10]
       xor       r8d,r8d
       call      qword ptr [7FFC8997FB50]; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
; 	}
; 	^
       mov       rax,rbx
       mov       r8,0B22952DC360F
       cmp       [rbp+8],r8
       je        short M01_L09
       call      CORINFO_HELP_FAIL_FAST
M01_L09:
       nop
       lea       rsp,[rbp+20]
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r14
       pop       rbp
       ret
M01_L10:
       call      qword ptr [7FFC89827198]
       int       3
       sub       rsp,28
       mov       rcx,1F37F400C88
       mov       r14,[rcx]
       mov       rcx,r14
       mov       rdx,[rbp+10]
       xor       r8d,r8d
       call      qword ptr [7FFC8997FB50]; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
; 		}
; 		^
       nop
       add       rsp,28
       ret
; Total bytes of code 419
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M02_L11
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M02_L11
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       jbe       near ptr M02_L07
       cmp       r8,40
       ja        short M02_L03
M02_L00:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        short M02_L06
M02_L01:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
M02_L02:
       vzeroupper
       ret
M02_L03:
       cmp       r8,800
       ja        near ptr M02_L12
       cmp       r8,100
       jae       near ptr M02_L10
M02_L04:
       mov       r9,r8
       shr       r9,6
M02_L05:
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M02_L05
       and       r8,3F
       cmp       r8,10
       ja        short M02_L00
       jmp       short M02_L01
M02_L06:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M02_L01
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M02_L01
M02_L07:
       test      r8b,18
       jne       short M02_L08
       test      r8b,4
       jne       short M02_L09
       test      r8,r8
       je        short M02_L02
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        near ptr M02_L02
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       near ptr M02_L02
M02_L08:
       mov       rdx,[rdx]
       mov       [rcx],rdx
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       near ptr M02_L02
M02_L09:
       mov       edx,[rdx]
       mov       [rcx],edx
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       near ptr M02_L02
M02_L10:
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
       jmp       near ptr M02_L04
M02_L11:
       cmp       rcx,rdx
       jne       short M02_L12
       cmp       [rdx],dl
       jmp       near ptr M02_L02
M02_L12:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFC896B66E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 340
```
```assembly
; System.IO.Path.IsPathRooted(System.ReadOnlySpan`1<Char>)
       mov       rdx,[rcx]
       mov       ecx,[rcx+8]
       test      ecx,ecx
       jle       short M03_L00
       movzx     eax,word ptr [rdx]
       cmp       eax,5C
       je        short M03_L01
       cmp       eax,2F
       je        short M03_L01
M03_L00:
       cmp       ecx,2
       jl        short M03_L02
       movzx     eax,word ptr [rdx]
       or        eax,20
       add       eax,0FFFFFF9F
       cmp       eax,19
       ja        short M03_L02
       cmp       word ptr [rdx+2],3A
       sete      al
       movzx     eax,al
       ret
M03_L01:
       mov       eax,1
       ret
M03_L02:
       xor       eax,eax
       ret
; Total bytes of code 63
```
```assembly
; System.String.Concat(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,38
       mov       rbx,[r8]
       mov       esi,[r8+8]
       mov       rdi,[rdx]
       mov       ebp,[rdx+8]
       mov       r14,[rcx]
       mov       r15d,[rcx+8]
       mov       ecx,r15d
       add       ecx,ebp
       jo        near ptr M04_L02
       add       ecx,esi
       jo        near ptr M04_L02
       test      ecx,ecx
       je        near ptr M04_L00
       movsxd    rcx,ecx
       call      qword ptr [7FFC82D9B9F0]; Precode of System.String.FastAllocateString(IntPtr)
       mov       r13,rax
       lea       r12,[r13+0C]
       mov       eax,[r13+8]
       mov       [rsp+34],eax
       cmp       r15d,eax
       ja        near ptr M04_L01
       mov       r10d,r15d
       add       r10,r10
       mov       [rsp+28],r10
       mov       r8,r10
       mov       rcx,r12
       mov       rdx,r14
       call      qword ptr [7FFC82D9D930]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       r14,[rsp+28]
       add       r14,r12
       mov       r12d,[rsp+34]
       sub       r12d,r15d
       cmp       ebp,r12d
       ja        short M04_L01
       mov       r15d,ebp
       add       r15,r15
       mov       r8,r15
       mov       rcx,r14
       mov       rdx,rdi
       call      qword ptr [7FFC82D9D930]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       lea       rcx,[r14+r15]
       sub       r12d,ebp
       cmp       esi,r12d
       ja        short M04_L01
       mov       r8d,esi
       add       r8,r8
       mov       rdx,rbx
       call      qword ptr [7FFC82D9D930]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,r13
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
M04_L00:
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rax,[rax]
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
M04_L01:
       call      qword ptr [7FFC82D9F2C8]
       int       3
M04_L02:
       call      qword ptr [7FFC82D88FD0]
       int       3
; Total bytes of code 252
```
```assembly
; System.String.Concat(System.ReadOnlySpan`1<Char>, System.ReadOnlySpan`1<Char>)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rbx,[rdx]
       mov       esi,[rdx+8]
       mov       rdi,[rcx]
       mov       ebp,[rcx+8]
       mov       edx,ebp
       add       edx,esi
       jo        near ptr M05_L02
       test      edx,edx
       je        short M05_L00
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       r14,rax
       lea       r15,[r14+0C]
       mov       r13d,[r14+8]
       cmp       ebp,r13d
       ja        short M05_L01
       mov       r12d,ebp
       add       r12,r12
       mov       r8,r12
       mov       rcx,r15
       mov       rdx,rdi
       call      qword ptr [7FFC896B5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       lea       rcx,[r15+r12]
       sub       r13d,ebp
       cmp       esi,r13d
       ja        short M05_L01
       mov       r8d,esi
       add       r8,r8
       mov       rdx,rbx
       call      qword ptr [7FFC896B5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,r14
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
M05_L00:
       mov       rax,23414260008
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
M05_L01:
       call      qword ptr [7FFC89AFD1E8]
       int       3
M05_L02:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 184
```
```assembly
; System.String.Concat(System.String, System.String)
       push      r15
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rsi,rcx
       mov       rbx,rdx
       test      rsi,rsi
       je        near ptr M06_L00
       mov       edi,[rsi+8]
       test      edi,edi
       je        short M06_L00
       test      rbx,rbx
       je        near ptr M06_L03
       mov       ebp,[rbx+8]
       test      ebp,ebp
       je        near ptr M06_L03
       mov       r14d,edi
       lea       edx,[r14+rbp]
       test      edx,edx
       jl        near ptr M06_L04
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       rcx,[r15+0C]
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFC896B5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r15+rcx*2+0C]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFC896B5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,r15
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L00:
       test      rbx,rbx
       je        short M06_L01
       mov       ebp,[rbx+8]
       test      ebp,ebp
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M06_L02
M06_L01:
       mov       rax,23414260008
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L02:
       mov       rax,rbx
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L03:
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M06_L04:
       call      qword ptr [7FFC89DA57D0]
       int       3
; Total bytes of code 235
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateRandomLocationData()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,58
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+20],ymm4
       vmovdqa   xmmword ptr [rsp+40],xmm4
       xor       eax,eax
       mov       [rsp+50],rax
       mov       rbx,rcx
       mov       rdx,162B4801320
       mov       rcx,[rdx]
       cmp       qword ptr [rcx+8],0
       jne       near ptr M00_L09
       add       rcx,18
       mov       rsi,[rcx]
       mov       rdi,[rcx+8]
       mov       rbp,[rcx+10]
M00_L00:
       mov       r14d,[rsi+8]
       mov       rcx,gs:[58]
       mov       rcx,[rcx+38]
       cmp       dword ptr [rcx+238],8
       jle       near ptr M00_L10
       mov       rcx,[rcx+240]
       mov       r15,[rcx+40]
       test      r15,r15
       je        near ptr M00_L10
M00_L01:
       mov       rcx,[r15+10]
       test      rcx,rcx
       jne       short M00_L02
       call      qword ptr [7FFC89D144F8]; System.Random+ThreadSafeRandom.Create()
       mov       rcx,rax
M00_L02:
       mov       rax,[rcx+8]
       mov       rdx,[rcx+10]
       mov       r8,[rcx+18]
       mov       r10,[rcx+20]
       mov       r9,rdx
       shl       r9,11
       xor       r8,rax
       xor       r10,rdx
       lea       r11,[rdx+rdx*4]
       rol       r11,7
       lea       r11,[r11+r11*8]
       xor       rdx,r8
       xor       rax,r10
       xor       r8,r9
       rol       r10,2D
       mov       [rcx+8],rax
       mov       [rcx+10],rdx
       mov       [rcx+18],r8
       mov       [rcx+20],r10
       mov       r13d,r14d
       shr       r11,20
       mov       r12d,r11d
       imul      r13,r12
       mov       r8d,r13d
       cmp       r8d,r14d
       jb        near ptr M00_L11
M00_L03:
       shr       r13,20
       xor       r14d,r14d
       xor       r12d,r12d
       cmp       r13d,[rsi+8]
       jae       near ptr M00_L20
       mov       eax,r13d
       mov       rsi,[rsi+rax*8+10]
       cmp       r13d,[rdi+8]
       jae       near ptr M00_L20
       mov       eax,r13d
       mov       rdi,[rdi+rax*8+10]
       cmp       dword ptr [rdi+8],0
       je        near ptr M00_L08
       mov       r14d,[rdi+8]
       mov       rcx,[r15+10]
       test      rcx,rcx
       jne       short M00_L04
       call      qword ptr [7FFC89D144F8]; System.Random+ThreadSafeRandom.Create()
       mov       rcx,rax
M00_L04:
       mov       rax,[rcx+8]
       mov       rdx,[rcx+10]
       mov       r8,[rcx+18]
       mov       r10,[rcx+20]
       mov       r9,rdx
       shl       r9,11
       xor       r8,rax
       xor       r10,rdx
       lea       r11,[rdx+rdx*4]
       rol       r11,7
       lea       r11,[r11+r11*8]
       xor       rdx,r8
       xor       rax,r10
       xor       r8,r9
       rol       r10,2D
       mov       [rcx+8],rax
       mov       [rcx+10],rdx
       mov       [rcx+18],r8
       mov       [rcx+20],r10
       mov       r8d,r14d
       shr       r11,20
       mov       r10d,r11d
       imul      r8,r10
       mov       r10d,r8d
       cmp       r10d,r14d
       jb        near ptr M00_L14
M00_L05:
       shr       r8,20
       cmp       r8d,[rdi+8]
       jae       near ptr M00_L20
       mov       eax,r8d
       mov       r14,[rdi+rax*8+10]
       cmp       r13d,[rbp+8]
       jae       near ptr M00_L20
       mov       eax,r13d
       mov       rax,[rbp+rax*8+10]
       cmp       r8d,[rax+8]
       jae       near ptr M00_L20
       mov       ecx,r8d
       mov       rdi,[rax+rcx*8+10]
       cmp       dword ptr [rdi+8],0
       je        near ptr M00_L08
       mov       r12d,[rdi+8]
       mov       rcx,[r15+10]
       test      rcx,rcx
       jne       short M00_L06
       call      qword ptr [7FFC89D144F8]; System.Random+ThreadSafeRandom.Create()
       mov       rcx,rax
M00_L06:
       mov       rax,[rcx+8]
       mov       rdx,[rcx+10]
       mov       r8,[rcx+18]
       mov       r10,[rcx+20]
       mov       r9,rdx
       shl       r9,11
       xor       r8,rax
       xor       r10,rdx
       lea       r11,[rdx+rdx*4]
       rol       r11,7
       lea       r11,[r11+r11*8]
       xor       rdx,r8
       xor       rax,r10
       xor       r8,r9
       rol       r10,2D
       mov       [rcx+8],rax
       mov       [rcx+10],rdx
       mov       [rcx+18],r8
       mov       [rcx+20],r10
       mov       r8d,r12d
       shr       r11,20
       mov       r10d,r11d
       imul      r8,r10
       mov       r10d,r8d
       cmp       r10d,r12d
       jb        near ptr M00_L17
M00_L07:
       shr       r8,20
       cmp       r8d,[rdi+8]
       jae       near ptr M00_L20
       mov       edx,r8d
       mov       r12,[rdi+rdx*8+10]
M00_L08:
       mov       [rsp+20],rsi
       mov       [rsp+28],r14
       mov       [rsp+30],r12
       mov       rdx,[rbx+90]
       cmp       [rdx],dl
       lea       rdx,[rsp+20]
       mov       rcx,7FFC89D85608
       call      qword ptr [7FFC89D1EE50]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`3[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`3<System.__Canon,System.__Canon,System.__Canon> ByRef)
       nop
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
M00_L09:
       lea       rdx,[rsp+40]
       call      qword ptr [7FFC89D141C8]; System.Lazy`1[[System.ValueTuple`3[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Private.CoreLib]].CreateValue()
       mov       rsi,[rsp+40]
       mov       rdi,[rsp+48]
       mov       rbp,[rsp+50]
       jmp       near ptr M00_L00
M00_L10:
       mov       ecx,8
       call      qword ptr [7FFC89D95830]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       mov       r15,rax
       jmp       near ptr M00_L01
M00_L11:
       mov       eax,r14d
       neg       eax
       xor       edx,edx
       div       r14d
       jmp       short M00_L13
M00_L12:
       mov       r8,[rcx+8]
       mov       rax,[rcx+10]
       mov       r10,[rcx+18]
       mov       r9,[rcx+20]
       mov       r11,rax
       shl       r11,11
       xor       r10,r8
       xor       r9,rax
       lea       r13,[rax+rax*4]
       rol       r13,7
       lea       r13,[r13+r13*8]
       xor       rax,r10
       xor       r8,r9
       xor       r10,r11
       rol       r9,2D
       mov       [rcx+8],r8
       mov       [rcx+10],rax
       mov       [rcx+18],r10
       mov       [rcx+20],r9
       mov       eax,r14d
       shr       r13,20
       mov       r13d,r13d
       imul      r13,rax
       mov       r8d,r13d
M00_L13:
       cmp       r8d,edx
       jb        short M00_L12
       jmp       near ptr M00_L03
M00_L14:
       mov       eax,r14d
       neg       eax
       xor       edx,edx
       div       r14d
       mov       [rsp+3C],edx
       jmp       short M00_L16
M00_L15:
       mov       r8,[rcx+8]
       mov       r10,[rcx+10]
       mov       rax,[rcx+18]
       mov       r9,[rcx+20]
       mov       r11,r10
       shl       r11,11
       xor       rax,r8
       xor       r9,r10
       lea       rdx,[r10+r10*4]
       rol       rdx,7
       lea       rdx,[rdx+rdx*8]
       xor       r10,rax
       xor       r8,r9
       xor       rax,r11
       rol       r9,2D
       mov       [rcx+8],r8
       mov       [rcx+10],r10
       mov       [rcx+18],rax
       mov       [rcx+20],r9
       mov       r8d,r14d
       shr       rdx,20
       mov       eax,edx
       imul      r8,rax
       mov       r10d,r8d
       mov       edx,[rsp+3C]
M00_L16:
       cmp       r10d,edx
       jb        short M00_L15
       jmp       near ptr M00_L05
M00_L17:
       mov       eax,r12d
       neg       eax
       xor       edx,edx
       div       r12d
       jmp       short M00_L19
M00_L18:
       mov       r8,[rcx+8]
       mov       r10,[rcx+10]
       mov       rax,[rcx+18]
       mov       r9,[rcx+20]
       mov       r11,r10
       shl       r11,11
       xor       rax,r8
       xor       r9,r10
       lea       rbp,[r10+r10*4]
       rol       rbp,7
       lea       rbp,[rbp+rbp*8]
       xor       r10,rax
       xor       r8,r9
       xor       rax,r11
       rol       r9,2D
       mov       [rcx+8],r8
       mov       [rcx+10],r10
       mov       [rcx+18],rax
       mov       [rcx+20],r9
       mov       r8d,r12d
       shr       rbp,20
       mov       eax,ebp
       imul      r8,rax
       mov       r10d,r8d
M00_L19:
       cmp       r10d,edx
       jb        short M00_L18
       jmp       near ptr M00_L07
M00_L20:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1081
```
```assembly
; System.Random+ThreadSafeRandom.Create()
       push      rbx
       sub       rsp,20
       call      qword ptr [7FFC82D93778]
       mov       rbx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC82D9D780]
       call      qword ptr [7FFC82D8AEA8]
       lea       rcx,[rax+10]
       mov       rdx,rbx
       call      qword ptr [7FFC82D88FE8]; CORINFO_HELP_ASSIGN_REF
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
; Total bytes of code 51
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`3[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`3<System.__Canon,System.__Canon,System.__Canon> ByRef)
       ret
; Total bytes of code 1
```
```assembly
; System.Lazy`1[[System.ValueTuple`3[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Private.CoreLib]].CreateValue()
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
M03_L00:
       mov       rax,[rbp+10]
       mov       rax,[rax+8]
       mov       [rbp-8],rax
       cmp       qword ptr [rbp-8],0
       je        near ptr M03_L03
       mov       rcx,[rbp-8]
       cmp       [rcx],ecx
       call      qword ptr [7FFC89D141E0]; System.LazyHelper.get_State()
       mov       [rbp-0C],eax
       cmp       dword ptr [rbp-0C],8
       ja        short M03_L01
       mov       eax,[rbp-0C]
       lea       rcx,[7FFC897263F8]
       mov       ecx,[rcx+rax*4]
       lea       rdx,[M03_L00]
       add       rcx,rdx
       jmp       rcx
M03_L01:
       jmp       short M03_L02
       mov       rcx,[rbp+10]
       call      qword ptr [7FFC89D141F8]
       jmp       short M03_L03
       mov       rcx,[rbp+10]
       xor       edx,edx
       call      qword ptr [7FFC89D14210]; System.Lazy`1[[System.ValueTuple`3[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Private.CoreLib]].ViaFactory(System.Threading.LazyThreadSafetyMode)
       jmp       short M03_L03
       mov       rcx,[rbp+10]
       mov       rdx,[rbp-8]
       call      qword ptr [7FFC89D14228]
       jmp       short M03_L03
       mov       rcx,[rbp+10]
       mov       rdx,[rbp-8]
       call      qword ptr [7FFC89D14240]
       jmp       short M03_L03
       mov       rcx,[rbp+10]
       call      qword ptr [7FFC89D14258]
       jmp       short M03_L03
       mov       rcx,[rbp+10]
       mov       rdx,[rbp-8]
       mov       r8d,1
       call      qword ptr [7FFC89D14270]; System.Lazy`1[[System.ValueTuple`3[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Private.CoreLib]].ExecutionAndPublication(System.LazyHelper, Boolean)
       jmp       short M03_L03
       mov       rcx,[rbp+10]
       mov       rdx,[rbp-8]
       xor       r8d,r8d
       call      qword ptr [7FFC89D14270]; System.Lazy`1[[System.ValueTuple`3[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Private.CoreLib]].ExecutionAndPublication(System.LazyHelper, Boolean)
       jmp       short M03_L03
M03_L02:
       mov       rcx,[rbp-8]
       cmp       [rcx],ecx
       call      qword ptr [7FFC89D14288]
M03_L03:
       mov       rcx,[rbp+10]
       mov       rdx,[rbp+18]
       call      qword ptr [7FFC89D14198]; System.Lazy`1[[System.ValueTuple`3[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Private.CoreLib]].get_Value()
       mov       rax,[rbp+18]
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 242
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       push      rbx
       sub       rsp,20
       mov       ebx,ecx
       call      qword ptr [7FFC82DA1D20]; Precode of System.Threading.Thread.GetThreadStaticsBase()
       mov       ecx,ebx
       and       ecx,0FFFFFF
       mov       edx,ecx
       mov       r8d,ebx
       sar       r8d,18
       jne       short M04_L01
       cmp       [rax],ecx
       jle       short M04_L03
       mov       rax,[rax+8]
       cmp       [rax],al
       add       edx,0FFFFFFFE
       movsxd    rcx,edx
       mov       rax,[rax+rcx*8+10]
       test      rax,rax
       je        short M04_L03
M04_L00:
       add       rsp,20
       pop       rbx
       ret
M04_L01:
       mov       ecx,ebx
       sar       ecx,18
       cmp       ecx,2
       jne       short M04_L02
       movsxd    rcx,edx
       add       rax,rcx
       jmp       short M04_L00
M04_L02:
       cmp       [rax+4],edx
       jle       short M04_L03
       mov       rcx,[rax+10]
       movsxd    rax,edx
       mov       rcx,[rcx+rax*8]
       test      rcx,rcx
       je        short M04_L03
       mov       rax,[rcx]
       test      rax,rax
       je        short M04_L03
       jmp       short M04_L00
M04_L03:
       mov       ecx,ebx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateRandomPersonData()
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
       mov       [rsp+58],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+60],ymm4
       vmovdqu   ymmword ptr [rsp+80],ymm4
       vmovdqa   xmmword ptr [rsp+0A0],xmm4
       mov       [rsp+0B0],rax
       mov       [rsp+100],rcx
       mov       rdx,298AE801320
       mov       rcx,[rdx]
       cmp       qword ptr [rcx+8],0
       jne       near ptr M00_L13
       add       rcx,18
       mov       rsi,[rcx]
       mov       rdi,[rcx+8]
       mov       rbp,[rcx+10]
M00_L00:
       mov       r14d,[rsi+8]
       mov       rcx,gs:[58]
       mov       rcx,[rcx+40]
       cmp       dword ptr [rcx+238],8
       jle       near ptr M00_L14
       mov       rcx,[rcx+240]
       mov       r15,[rcx+40]
       test      r15,r15
       je        near ptr M00_L14
M00_L01:
       mov       rcx,[r15+10]
       test      rcx,rcx
       jne       short M00_L02
       call      qword ptr [7FFC89C7FF48]; System.Random+ThreadSafeRandom.Create()
       mov       rcx,rax
M00_L02:
       mov       rax,[rcx+8]
       mov       rdx,[rcx+10]
       mov       r8,[rcx+18]
       mov       r10,[rcx+20]
       mov       r9,rdx
       shl       r9,11
       xor       r8,rax
       xor       r10,rdx
       lea       r11,[rdx+rdx*4]
       rol       r11,7
       lea       r11,[r11+r11*8]
       xor       rdx,r8
       xor       rax,r10
       xor       r8,r9
       rol       r10,2D
       mov       [rcx+8],rax
       mov       [rcx+10],rdx
       mov       [rcx+18],r8
       mov       [rcx+20],r10
       mov       r13d,r14d
       shr       r11,20
       mov       r12d,r11d
       imul      r13,r12
       mov       r8d,r13d
       cmp       r8d,r14d
       jb        near ptr M00_L15
M00_L03:
       shr       r13,20
       cmp       r13d,[rsi+8]
       jae       near ptr M00_L29
       mov       eax,r13d
       mov       rsi,[rsi+rax*8+10]
       cmp       r13d,[rdi+8]
       jae       near ptr M00_L29
       mov       eax,r13d
       mov       rdi,[rdi+rax*8+10]
       mov       [rsp+48],rsi
       cmp       dword ptr [rdi+8],0
       je        near ptr M00_L08
       mov       r14d,[rdi+8]
       mov       rcx,[r15+10]
       test      rcx,rcx
       jne       short M00_L04
       call      qword ptr [7FFC89C7FF48]; System.Random+ThreadSafeRandom.Create()
       mov       rcx,rax
M00_L04:
       mov       rax,[rcx+8]
       mov       rdx,[rcx+10]
       mov       r8,[rcx+18]
       mov       r10,[rcx+20]
       mov       r9,rdx
       shl       r9,11
       xor       r8,rax
       xor       r10,rdx
       lea       r11,[rdx+rdx*4]
       rol       r11,7
       lea       r11,[r11+r11*8]
       xor       rdx,r8
       xor       rax,r10
       xor       r8,r9
       rol       r10,2D
       mov       [rcx+8],rax
       mov       [rcx+10],rdx
       mov       [rcx+18],r8
       mov       [rcx+20],r10
       mov       r8d,r14d
       shr       r11,20
       mov       r10d,r11d
       imul      r8,r10
       mov       r10d,r8d
       cmp       r10d,r14d
       jb        near ptr M00_L18
M00_L05:
       shr       r8,20
       cmp       r8d,[rdi+8]
       jae       near ptr M00_L29
       cmp       r13d,[rbp+8]
       jae       near ptr M00_L29
       mov       eax,r13d
       mov       rax,[rbp+rax*8+10]
       cmp       r8d,[rax+8]
       jae       near ptr M00_L29
       mov       ecx,r8d
       mov       rdi,[rax+rcx*8+10]
       cmp       dword ptr [rdi+8],0
       je        near ptr M00_L08
       mov       ebp,[rdi+8]
       mov       rcx,[r15+10]
       test      rcx,rcx
       jne       short M00_L06
       call      qword ptr [7FFC89C7FF48]; System.Random+ThreadSafeRandom.Create()
       mov       rcx,rax
M00_L06:
       mov       rax,[rcx+8]
       mov       rdx,[rcx+10]
       mov       r8,[rcx+18]
       mov       r10,[rcx+20]
       mov       r9,rdx
       shl       r9,11
       xor       r8,rax
       xor       r10,rdx
       lea       r11,[rdx+rdx*4]
       rol       r11,7
       lea       r11,[r11+r11*8]
       xor       rdx,r8
       xor       rax,r10
       xor       r8,r9
       rol       r10,2D
       mov       [rcx+8],rax
       mov       [rcx+10],rdx
       mov       [rcx+18],r8
       mov       [rcx+20],r10
       mov       r8d,ebp
       shr       r11,20
       mov       r10d,r11d
       imul      r8,r10
       mov       r10d,r8d
       cmp       r10d,ebp
       jb        near ptr M00_L21
M00_L07:
       shr       r8,20
       cmp       r8d,[rdi+8]
       jae       near ptr M00_L29
M00_L08:
       mov       rcx,298AE801310
       mov       rcx,[rcx]
       cmp       qword ptr [rcx+8],0
       jne       near ptr M00_L24
       mov       rdi,[rcx+18]
M00_L09:
       mov       edx,[rdi+8]
       mov       ecx,1
       test      edx,edx
       cmovle    edx,ecx
       xor       ecx,ecx
       call      qword ptr [7FFC89CF40F0]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       cmp       eax,[rdi+8]
       jae       near ptr M00_L29
       mov       ecx,eax
       mov       rdi,[rdi+rcx*8+10]
       mov       [rsp+40],rdi
       mov       rcx,298AE801318
       mov       rcx,[rcx]
       cmp       qword ptr [rcx+8],0
       jne       near ptr M00_L25
       mov       rbp,[rcx+18]
M00_L10:
       mov       edx,[rbp+8]
       mov       ecx,1
       test      edx,edx
       cmovle    edx,ecx
       xor       ecx,ecx
       call      qword ptr [7FFC89CF40F0]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       cmp       eax,[rbp+8]
       jae       near ptr M00_L29
       mov       ecx,eax
       mov       rbp,[rbp+rcx*8+10]
       mov       [rsp+38],rbp
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.PersonData
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       [rsp+50],r14
       mov       rcx,2D943940008
       mov       [r14+8],rcx
       mov       [r14+18],rcx
       mov       [r14+20],rcx
       mov       [r14+28],rcx
       mov       [r14+30],rcx
       lea       rcx,[rsp+68]
       mov       rax,7FFD85725640
       call      rax
       mov       rbx,[rsp+68]
       mov       rax,298AE801B20
       mov       rsi,[rax]
       sub       rbx,[rsi+8]
       cmp       dword ptr [7FFCE95F3B10],0
       jne       near ptr M00_L26
M00_L11:
       mov       eax,0B2D05E00
       cmp       rbx,rax
       jae       near ptr M00_L27
       add       rbx,[rsi+10]
M00_L12:
       mov       [rsp+60],rbx
       mov       rcx,298AE801E38
       mov       rsi,[rcx]
       mov       rcx,rsi
       cmp       [rcx],ecx
       call      qword ptr [7FFC89D96D48]; System.TimeZoneInfo+CachedData.get_Local()
       mov       rcx,rax
       mov       rdx,rbx
       mov       r9,rsi
       mov       r8d,2
       cmp       [rcx],ecx
       call      qword ptr [7FFC89CF46D8]; System.TimeZoneInfo.GetUtcOffset(System.DateTime, System.TimeZoneInfoOptions, CachedData)
       mov       rbx,rax
       lea       rcx,[rsp+60]
       call      qword ptr [7FFC89BF6DF0]; System.DateTime.get_Ticks()
       lea       rdx,[rax+rbx]
       mov       rcx,2BCA2875F4373FFF
       cmp       rdx,rcx
       ja        near ptr M00_L28
       lea       rcx,[rsp+0A8]
       mov       r8,rbx
       call      qword ptr [7FFC89D96D60]; System.DateTimeOffset.CreateValidateOffset(System.DateTime, System.TimeSpan)
       mov       dword ptr [rsp+0A0],1
       xor       ecx,ecx
       mov       [rsp+98],rcx
       lea       rcx,[rsp+0A0]
       mov       edx,5A
       call      qword ptr [7FFC89C7FAB0]; DotNetTips.Spargine.Tester.RandomData.GenerateInteger(Int32 ByRef, Int32)
       imul      edx,eax,16D
       jo        near ptr M00_L30
       xor       ecx,ecx
       mov       [rsp+20],ecx
       mov       [rsp+28],ecx
       lea       rcx,[rsp+98]
       xor       r8d,r8d
       xor       r9d,r9d
       call      qword ptr [7FFC89D96D78]; System.TimeSpan..ctor(Int32, Int32, Int32, Int32, Int32)
       lea       rcx,[rsp+0A8]
       lea       rdx,[rsp+88]
       mov       r8,[rsp+98]
       call      qword ptr [7FFC89C7FAE0]; System.DateTimeOffset.Subtract(System.TimeSpan)
       vmovups   xmm0,[rsp+88]
       mov       r14,[rsp+50]
       vmovups   [r14+38],xmm0
       mov       rsi,[rsp+48]
       mov       ecx,[rsi+0B8]
       call      qword ptr [7FFC89C7FB28]; DotNetTips.Spargine.Tester.RandomData.GenerateNumber(Int32)
       lea       rcx,[r14+8]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rsp+40]
       mov       rdx,[rsp+38]
       call      qword ptr [7FFC89C7FB70]; DotNetTips.Spargine.Tester.RandomData.GenerateEmailAddressWithName(System.String, System.String)
       lea       rcx,[r14+18]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r14+20]
       mov       rdx,[rsp+40]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rcx,[r14+28]
       mov       rdx,[rsp+38]
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rsi+0B8]
       call      qword ptr [7FFC89C7FB28]; DotNetTips.Spargine.Tester.RandomData.GenerateNumber(Int32)
       lea       rcx,[r14+30]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rsp+58],r14
       mov       rbx,[rsp+100]
       mov       rcx,[rbx+90]
       lea       r8,[rsp+58]
       mov       rdx,7FFC89D63870
       cmp       [rcx],ecx
       call      qword ptr [7FFC89CFE820]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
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
       lea       rdx,[rsp+70]
       call      qword ptr [7FFC89C7FC18]; System.Lazy`1[[System.ValueTuple`3[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Private.CoreLib]].CreateValue()
       mov       rsi,[rsp+70]
       mov       rdi,[rsp+78]
       mov       rbp,[rsp+80]
       jmp       near ptr M00_L00
M00_L14:
       mov       ecx,8
       call      qword ptr [7FFC89D951B8]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       mov       r15,rax
       jmp       near ptr M00_L01
M00_L15:
       mov       eax,r14d
       neg       eax
       xor       edx,edx
       div       r14d
       jmp       short M00_L17
M00_L16:
       mov       r8,[rcx+8]
       mov       rax,[rcx+10]
       mov       r10,[rcx+18]
       mov       r9,[rcx+20]
       mov       r11,rax
       shl       r11,11
       xor       r10,r8
       xor       r9,rax
       lea       r13,[rax+rax*4]
       rol       r13,7
       lea       r13,[r13+r13*8]
       xor       rax,r10
       xor       r8,r9
       xor       r10,r11
       rol       r9,2D
       mov       [rcx+8],r8
       mov       [rcx+10],rax
       mov       [rcx+18],r10
       mov       [rcx+20],r9
       mov       eax,r14d
       shr       r13,20
       mov       r13d,r13d
       imul      r13,rax
       mov       r8d,r13d
M00_L17:
       cmp       r8d,edx
       jb        short M00_L16
       jmp       near ptr M00_L03
M00_L18:
       mov       eax,r14d
       neg       eax
       xor       edx,edx
       div       r14d
       jmp       short M00_L20
M00_L19:
       mov       r8,[rcx+8]
       mov       r10,[rcx+10]
       mov       rax,[rcx+18]
       mov       r9,[rcx+20]
       mov       r11,r10
       shl       r11,11
       xor       rax,r8
       xor       r9,r10
       lea       r12,[r10+r10*4]
       rol       r12,7
       lea       r12,[r12+r12*8]
       xor       r10,rax
       xor       r8,r9
       xor       rax,r11
       rol       r9,2D
       mov       [rcx+8],r8
       mov       [rcx+10],r10
       mov       [rcx+18],rax
       mov       [rcx+20],r9
       mov       r8d,r14d
       shr       r12,20
       mov       eax,r12d
       imul      r8,rax
       mov       r10d,r8d
M00_L20:
       cmp       r10d,edx
       jb        short M00_L19
       jmp       near ptr M00_L05
M00_L21:
       mov       eax,ebp
       neg       eax
       xor       edx,edx
       div       ebp
       jmp       short M00_L23
M00_L22:
       mov       r8,[rcx+8]
       mov       r10,[rcx+10]
       mov       rax,[rcx+18]
       mov       r9,[rcx+20]
       mov       r11,r10
       shl       r11,11
       xor       rax,r8
       xor       r9,r10
       lea       r14,[r10+r10*4]
       rol       r14,7
       lea       r14,[r14+r14*8]
       xor       r10,rax
       xor       r8,r9
       xor       rax,r11
       rol       r9,2D
       mov       [rcx+8],r8
       mov       [rcx+10],r10
       mov       [rcx+18],rax
       mov       [rcx+20],r9
       mov       r8d,ebp
       shr       r14,20
       mov       eax,r14d
       imul      r8,rax
       mov       r10d,r8d
M00_L23:
       cmp       r10d,edx
       jb        short M00_L22
       jmp       near ptr M00_L07
M00_L24:
       call      qword ptr [7FFC89A341B0]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       mov       rdi,rax
       jmp       near ptr M00_L09
M00_L25:
       call      qword ptr [7FFC89A341B0]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       mov       rbp,rax
       jmp       near ptr M00_L10
M00_L26:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M00_L11
M00_L27:
       call      qword ptr [7FFC89BF6FA0]; System.DateTime.UpdateLeapSecondCacheAndReturnUtcNow()
       mov       rbx,rax
       jmp       near ptr M00_L12
M00_L28:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFC89D95DD0]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC89A34498]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M00_L29:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L30:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1811
```
```assembly
; System.Random+ThreadSafeRandom.Create()
       push      rbx
       sub       rsp,20
       call      qword ptr [7FFC82D93778]
       mov       rbx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC82D9D780]
       call      qword ptr [7FFC82D8AEA8]
       lea       rcx,[rax+10]
       mov       rdx,rbx
       call      qword ptr [7FFC82D88FE8]; CORINFO_HELP_ASSIGN_REF
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
; Total bytes of code 51
```
```assembly
; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-48],rax
       mov       ebx,ecx
       mov       esi,edx
       lea       rcx,[rbp-80]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rdx,rsp
       mov       [rbp-68],rdx
       mov       rdx,rbp
       mov       [rbp-58],rdx
       cmp       ebx,esi
       jge       near ptr M02_L04
       sub       esi,ebx
       dec       esi
       je        near ptr M02_L05
       mov       r14d,esi
       shr       r14d,1
       or        r14d,esi
       mov       edx,r14d
       shr       edx,2
       or        r14d,edx
       mov       edx,r14d
       shr       edx,4
       or        r14d,edx
       mov       edx,r14d
       shr       edx,8
       or        r14d,edx
       mov       edx,r14d
       shr       edx,10
       or        r14d,edx
       xor       edx,edx
       mov       [rbp-3C],edx
M02_L00:
       lea       rdx,[rbp-3C]
       mov       [rbp-48],rdx
       lea       rdx,[rbp-3C]
       mov       r8d,4
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89AF32E8
       mov       [rbp-70],rax
       lea       rax,[M02_L01]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFD83793670
       call      rax
M02_L01:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M02_L02
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M02_L02:
       mov       rcx,[rbp-78]
       mov       [rdi+8],rcx
       test      eax,eax
       jne       short M02_L06
       xor       eax,eax
       mov       [rbp-48],rax
       mov       [rbp-48],rax
       mov       eax,r14d
       and       eax,[rbp-3C]
       cmp       eax,esi
       ja        short M02_L00
       add       eax,ebx
M02_L03:
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M02_L04:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFC89D95C80]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC89A34498]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M02_L05:
       mov       eax,ebx
       jmp       short M02_L03
M02_L06:
       mov       ecx,eax
       call      qword ptr [7FFC89D95098]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 342
```
```assembly
; System.TimeZoneInfo+CachedData.get_Local()
       mov       rax,[rcx+8]
       test      rax,rax
       je        short M03_L00
       ret
M03_L00:
       jmp       qword ptr [7FFC89CF42B8]; System.TimeZoneInfo+CachedData.CreateLocal()
; Total bytes of code 16
```
```assembly
; System.TimeZoneInfo.GetUtcOffset(System.DateTime, System.TimeZoneInfoOptions, CachedData)
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,48
       mov       rbx,rcx
       mov       rdi,rdx
       mov       ebp,r8d
       mov       rsi,r9
       mov       rax,rdi
       shr       rax,3E
       mov       r8d,eax
       shr       r8d,1
       andn      eax,r8d,eax
       cmp       eax,2
       je        short M04_L01
       cmp       eax,1
       jne       near ptr M04_L02
       cmp       [rsi],sil
       mov       rax,298AE801E30
       cmp       rbx,[rax]
       jne       short M04_L00
       mov       rax,[rbx+40]
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M04_L00:
       lea       r8,[rsp+30]
       lea       r9,[rsp+28]
       mov       rcx,rdi
       mov       rdx,rbx
       call      qword ptr [7FFC89CF4708]; System.TimeZoneInfo.GetUtcOffsetFromUtc(System.DateTime, System.TimeZoneInfo, Boolean ByRef, Boolean ByRef)
       nop
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M04_L01:
       mov       rcx,rsi
       mov       rdx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFC89CF46F0]; System.TimeZoneInfo+CachedData.GetCorrespondingKind(System.TimeZoneInfo)
       cmp       eax,2
       je        short M04_L02
       mov       rcx,rsi
       call      qword ptr [7FFC89D96D48]; System.TimeZoneInfo+CachedData.get_Local()
       mov       rdx,rax
       mov       r8,298AE801E38
       mov       r8,[r8]
       mov       [rsp+20],r8
       mov       r8,298AE801E30
       mov       r8,[r8]
       mov       rcx,rdi
       mov       r9d,ebp
       call      qword ptr [7FFC89D95DB8]
       mov       rcx,rax
       lea       r8,[rsp+40]
       lea       r9,[rsp+38]
       mov       rdx,rbx
       call      qword ptr [7FFC89CF4708]; System.TimeZoneInfo.GetUtcOffsetFromUtc(System.DateTime, System.TimeZoneInfo, Boolean ByRef, Boolean ByRef)
       nop
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M04_L02:
       mov       rcx,rdi
       mov       rdx,rbx
       call      qword ptr [7FFC89D95DA0]
       nop
       add       rsp,48
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 243
```
```assembly
; System.DateTime.get_Ticks()
       mov       rax,3FFFFFFFFFFFFFFF
       and       rax,[rcx]
       ret
; Total bytes of code 14
```
```assembly
; System.DateTimeOffset.CreateValidateOffset(System.DateTime, System.TimeSpan)
       sub       rsp,28
       mov       r10,rdx
       mov       rdx,1CA213D840BAF7D5
       mov       rax,rdx
       imul      r8
       mov       rax,rdx
       shr       rax,3F
       sar       rdx,1A
       add       rax,rdx
       imul      rdx,rax,23C34600
       cmp       r8,rdx
       jne       short M06_L00
       cmp       rax,0FFFFFFFFFFFFFCB8
       jl        short M06_L01
       cmp       rax,348
       jg        short M06_L01
       mov       rdx,3FFFFFFFFFFFFFFF
       and       rdx,r10
       sub       rdx,r8
       mov       r8,2BCA2875F4373FFF
       cmp       rdx,r8
       ja        short M06_L02
       mov       [rcx],eax
       mov       [rcx+8],rdx
       mov       rax,rcx
       add       rsp,28
       ret
M06_L00:
       call      qword ptr [7FFC89D95DE8]
       int       3
M06_L01:
       call      qword ptr [7FFC89D95E00]
       int       3
M06_L02:
       call      qword ptr [7FFC89D95E18]
       int       3
; Total bytes of code 131
```
```assembly
; DotNetTips.Spargine.Tester.RandomData.GenerateInteger(Int32 ByRef, Int32)
; 		max = max.EnsureMinimum(min + 1);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		return RandomNumberGenerator.GetInt32(min, max);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       sub       rsp,28
       mov       ecx,[rcx]
       mov       eax,ecx
       add       eax,1
       jo        short M07_L00
       cmp       edx,eax
       cmovl     edx,eax
       add       rsp,28
       jmp       qword ptr [7FFC89CF40F0]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
M07_L00:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 34
```
```assembly
; System.TimeSpan..ctor(Int32, Int32, Int32, Int32, Int32)
       sub       rsp,28
       movsxd    rax,edx
       mov       rdx,141DD76000
       imul      rax,rdx
       movsxd    rdx,r8d
       mov       r8d,0D693A400
       imul      rdx,r8
       add       rax,rdx
       movsxd    rdx,r9d
       imul      rdx,3938700
       add       rax,rdx
       movsxd    rdx,dword ptr [rsp+50]
       imul      rdx,0F4240
       add       rax,rdx
       movsxd    rdx,dword ptr [rsp+58]
       imul      rdx,3E8
       add       rax,rdx
       mov       rdx,0CCCCCCCCCCCCCCC
       cmp       rax,rdx
       jg        short M08_L00
       mov       rdx,0F333333333333334
       cmp       rax,rdx
       jl        short M08_L00
       lea       rax,[rax+rax*4]
       add       rax,rax
       mov       [rcx],rax
       add       rsp,28
       ret
M08_L00:
       call      qword ptr [7FFC89D95E90]
       int       3
; Total bytes of code 132
```
```assembly
; System.DateTimeOffset.Subtract(System.TimeSpan)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rax,[rcx+8]
       mov       ecx,[rcx]
       movsxd    r10,ecx
       imul      r10,23C34600
       add       rax,r10
       mov       r9,3FFFFFFFFFFFFFFF
       and       r9,rax
       sub       r9,r8
       mov       r8,2BCA2875F4373FFF
       cmp       r9,r8
       ja        short M09_L00
       mov       r8,0C000000000000000
       and       rax,r8
       or        rax,r9
       mov       r8,3FFFFFFFFFFFFFFF
       and       rax,r8
       sub       rax,r10
       mov       r8,2BCA2875F4373FFF
       cmp       rax,r8
       ja        short M09_L01
       mov       [rdx],ecx
       mov       [rdx+8],rax
       mov       rax,rdx
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M09_L00:
       mov       ecx,3AD
       mov       rdx,7FFC895E4000
       call      qword ptr [7FFC898C7798]
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFC89D96CE8]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFC898CDB60]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M09_L01:
       call      qword ptr [7FFC89D95E18]
       int       3
; Total bytes of code 198
```
```assembly
; DotNetTips.Spargine.Tester.RandomData.GenerateNumber(Int32)
; 		length = length.ArgumentInRange(min: 1, defaultValue: 1);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		return string.Create(length, 0, static (digits, _) =>
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		{
; 		 
; 			const int range = 10;
; 			                     
; 			const int domain = char.MaxValue + 1;
; 			                                     
; 			const int limit = domain - (domain % range);
; 			                                            
; 
; 
; 			RandomNumberGenerator.Fill(MemoryMarshal.AsBytes(digits));
; 			                                                          
; 			foreach (ref var sample in digits)
; 			                                  
; 			{
; 			 
; 				var digit = sample < limit ? sample % range : RandomNumberGenerator.GetInt32(range);
; 				                                                                                    
; 				sample = (char)('0' + digit);
; 				                             
; 			}
; 			 
; 		});
; 		   
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,88
       vzeroupper
       lea       rbp,[rsp+0C0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-90],ymm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       xor       eax,eax
       mov       [rbp-40],rax
       mov       ebx,ecx
       lea       rcx,[rbp-80]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rcx,rsp
       mov       [rbp-68],rcx
       mov       rcx,rbp
       mov       [rbp-58],rcx
       mov       byte ptr [rbp-40],1
       mov       dword ptr [rbp-3C],1
       test      ebx,ebx
       setg      cl
       movzx     ecx,cl
       test      ecx,ecx
       je        near ptr M10_L09
M10_L00:
       mov       rcx,298AE801388
       mov       rdi,[rcx]
       test      rdi,rdi
       je        near ptr M10_L12
M10_L01:
       test      ebx,ebx
       jle       near ptr M10_L13
       movsxd    rdx,ebx
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       r14,rax
       mov       [rbp-98],r14
       cmp       [r14],r14b
       lea       r15,[r14+0C]
       mov       [rbp-0A0],r15
       mov       rdx,offset DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateNumber>b__56_0(System.Span`1<Char>, Int32)
       cmp       [rdi+18],rdx
       jne       near ptr M10_L17
       imul      r8d,ebx,2
       jo        near ptr M10_L18
       test      r8d,r8d
       jle       short M10_L04
       mov       rdx,r15
       mov       [rbp-48],rdx
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89AF32E8
       mov       [rbp-70],rax
       lea       rax,[M10_L02]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFD83793670
       call      rax
M10_L02:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M10_L03
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M10_L03:
       mov       rcx,[rbp-78]
       mov       [rsi+8],rcx
       test      eax,eax
       jne       near ptr M10_L15
       xor       eax,eax
       mov       [rbp-48],rax
       mov       r15,[rbp-0A0]
M10_L04:
       xor       ecx,ecx
       mov       [rbp-48],rcx
       xor       edi,edi
M10_L05:
       lea       rsi,[r15+rdi]
       movzx     eax,word ptr [rsi]
       cmp       eax,0FFFA
       jge       near ptr M10_L16
       mov       ecx,0CCCCCCCD
       mov       edx,eax
       imul      rcx,rdx
       shr       rcx,23
       imul      ecx,0A
       sub       eax,ecx
M10_L06:
       add       eax,30
       jo        near ptr M10_L18
       cmp       eax,0FFFF
       ja        near ptr M10_L18
       mov       edx,eax
       mov       [rsi],dx
       add       rdi,2
       dec       ebx
       jne       short M10_L05
M10_L07:
       mov       r14,[rbp-98]
M10_L08:
       mov       rax,r14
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
M10_L09:
       movzx     ecx,byte ptr [rbp-40]
       test      cl,cl
       je        short M10_L10
       lea       rcx,[rbp-40]
       call      qword ptr [7FFC89C7FA08]
       mov       ebx,eax
       jmp       near ptr M10_L00
M10_L10:
       call      qword ptr [7FFC89C7FA20]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M10_L11
       call      qword ptr [7FFC89D96C88]
       mov       rbx,rax
M10_L11:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2D943942288
       call      qword ptr [7FFC898CDB60]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M10_L12:
       mov       rcx,offset MT_System.Buffers.SpanAction<System.Char, System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       rdx,298AE801378
       mov       rdx,[rdx]
       mov       rcx,rdi
       mov       r8,offset DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateNumber>b__56_0(System.Span`1<Char>, Int32)
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,298AE801388
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M10_L01
M10_L13:
       test      ebx,ebx
       jne       short M10_L14
       mov       r14,2D943940008
       jmp       near ptr M10_L08
M10_L14:
       mov       ecx,28
       call      qword ptr [7FFC898C78D0]
       int       3
M10_L15:
       mov       ecx,eax
       call      qword ptr [7FFC89D95098]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M10_L16:
       mov       ecx,0A
       call      qword ptr [7FFC89CF4948]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32)
       jmp       near ptr M10_L06
M10_L17:
       mov       [rbp-90],r15
       mov       [rbp-88],ebx
       lea       rdx,[rbp-90]
       xor       r8d,r8d
       mov       rcx,[rdi+8]
       call      qword ptr [rdi+18]
       jmp       near ptr M10_L07
M10_L18:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 716
```
```assembly
; DotNetTips.Spargine.Tester.RandomData.GenerateEmailAddressWithName(System.String, System.String)
; 		return $"{firstName.DefaultIfNullOrEmpty("FIRSTNAME")}.{lastName.DefaultIfNullOrEmpty("LASTNAME")}@{GenerateWord(5, 15, 'a', 'z')}.{GenerateDomainExtension()}";
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rsi
       push      rbx
       sub       rsp,58
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+20],ymm4
       vmovdqa   xmmword ptr [rsp+40],xmm4
       xor       eax,eax
       mov       [rsp+50],rax
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rcx,298AE800C88
       mov       rcx,[rcx]
       mov       edx,100
       call      qword ptr [7FFC8996FB48]; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Rent(Int32)
       mov       [rsp+38],rax
       test      rax,rax
       je        near ptr M11_L13
       lea       rdx,[rax+10]
       mov       r8d,[rax+8]
M11_L00:
       mov       [rsp+48],rdx
       mov       [rsp+50],r8d
       xor       edx,edx
       mov       [rsp+40],edx
       mov       byte ptr [rsp+44],0
       test      rbx,rbx
       je        near ptr M11_L14
       cmp       dword ptr [rbx+8],0
       je        near ptr M11_L14
M11_L01:
       cmp       byte ptr [rsp+44],0
       jne       near ptr M11_L15
       mov       edx,[rsp+40]
       cmp       edx,[rsp+50]
       ja        near ptr M11_L27
       mov       r8,[rsp+48]
       mov       ecx,edx
       lea       rcx,[r8+rcx*2]
       mov       r8d,[rsp+50]
       sub       r8d,edx
       cmp       [rbx+8],r8d
       ja        near ptr M11_L15
       lea       rdx,[rbx+0C]
       mov       r8d,[rbx+8]
       add       r8,r8
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,[rsp+40]
       add       ecx,[rbx+8]
       mov       [rsp+40],ecx
M11_L02:
       mov       ecx,[rsp+40]
       cmp       ecx,[rsp+50]
       ja        near ptr M11_L27
       mov       rdx,[rsp+48]
       mov       eax,ecx
       lea       rdx,[rdx+rax*2]
       mov       eax,[rsp+50]
       sub       eax,ecx
       je        near ptr M11_L16
       mov       word ptr [rdx],2E
       mov       ecx,[rsp+40]
       inc       ecx
       mov       [rsp+40],ecx
M11_L03:
       test      rsi,rsi
       je        near ptr M11_L17
       cmp       dword ptr [rsi+8],0
       je        near ptr M11_L17
M11_L04:
       cmp       byte ptr [rsp+44],0
       jne       near ptr M11_L18
       mov       edx,[rsp+40]
       cmp       edx,[rsp+50]
       ja        near ptr M11_L27
       mov       r8,[rsp+48]
       mov       ecx,edx
       lea       rcx,[r8+rcx*2]
       mov       r8d,[rsp+50]
       sub       r8d,edx
       cmp       [rsi+8],r8d
       ja        near ptr M11_L18
       lea       rdx,[rsi+0C]
       mov       r8d,[rsi+8]
       add       r8,r8
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,[rsp+40]
       add       ecx,[rsi+8]
       mov       [rsp+40],ecx
M11_L05:
       mov       ecx,[rsp+40]
       cmp       ecx,[rsp+50]
       ja        near ptr M11_L27
       mov       rdx,[rsp+48]
       mov       eax,ecx
       lea       rdx,[rdx+rax*2]
       mov       eax,[rsp+50]
       sub       eax,ecx
       je        near ptr M11_L19
       mov       word ptr [rdx],40
       mov       ecx,[rsp+40]
       inc       ecx
       mov       [rsp+40],ecx
M11_L06:
       mov       byte ptr [rsp+28],1
       mov       dword ptr [rsp+2C],1
       mov       byte ptr [rsp+28],1
       mov       dword ptr [rsp+2C],1
       mov       ecx,5
       mov       edx,0F
       call      qword ptr [7FFC89CF40F0]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       mov       ebx,eax
       mov       byte ptr [rsp+20],1
       mov       dword ptr [rsp+24],1
       test      ebx,ebx
       setg      cl
       movzx     ecx,cl
       test      ecx,ecx
       je        near ptr M11_L20
M11_L07:
       mov       rcx,298AE801390
       mov       r8,[rcx]
       test      r8,r8
       je        near ptr M11_L23
M11_L08:
       mov       edx,7A0061
       mov       ecx,ebx
       call      qword ptr [7FFC89CF4A20]; System.String.Create[[System.ValueTuple`2[[System.Char, System.Private.CoreLib],[System.Char, System.Private.CoreLib]], System.Private.CoreLib]](Int32, System.ValueTuple`2<Char,Char>, System.Buffers.SpanAction`2<Char,System.ValueTuple`2<Char,Char>>)
       mov       rbx,rax
       cmp       byte ptr [rsp+44],0
       jne       near ptr M11_L24
       test      rbx,rbx
       je        near ptr M11_L24
       mov       r8d,[rsp+40]
       cmp       r8d,[rsp+50]
       ja        near ptr M11_L27
       mov       rdx,[rsp+48]
       mov       ecx,r8d
       lea       rcx,[rdx+rcx*2]
       mov       edx,[rsp+50]
       sub       edx,r8d
       cmp       [rbx+8],edx
       ja        near ptr M11_L24
       mov       r8d,[rbx+8]
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,[rsp+40]
       add       ecx,[rbx+8]
       mov       [rsp+40],ecx
M11_L09:
       mov       ecx,[rsp+40]
       cmp       ecx,[rsp+50]
       ja        near ptr M11_L27
       mov       rdx,[rsp+48]
       mov       eax,ecx
       lea       rdx,[rdx+rax*2]
       mov       eax,[rsp+50]
       sub       eax,ecx
       je        near ptr M11_L25
       mov       word ptr [rdx],2E
       mov       ecx,[rsp+40]
       inc       ecx
       mov       [rsp+40],ecx
M11_L10:
       mov       rcx,298AE8012F8
       mov       rcx,[rcx]
       cmp       qword ptr [rcx+8],0
       jne       near ptr M11_L26
       mov       rbx,[rcx+18]
M11_L11:
       mov       edx,[rbx+8]
       mov       ecx,1
       test      edx,edx
       cmovle    edx,ecx
       xor       ecx,ecx
       call      qword ptr [7FFC89CF40F0]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       cmp       eax,[rbx+8]
       jae       near ptr M11_L29
       mov       r8d,eax
       mov       rbx,[rbx+r8*8+10]
       cmp       byte ptr [rsp+44],0
       jne       near ptr M11_L28
       test      rbx,rbx
       je        near ptr M11_L28
       mov       r8d,[rsp+40]
       cmp       r8d,[rsp+50]
       ja        near ptr M11_L27
       mov       rdx,[rsp+48]
       mov       ecx,r8d
       lea       rcx,[rdx+rcx*2]
       mov       edx,[rsp+50]
       sub       edx,r8d
       cmp       [rbx+8],edx
       ja        near ptr M11_L28
       mov       r8d,[rbx+8]
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,[rsp+40]
       add       ecx,[rbx+8]
       mov       [rsp+40],ecx
M11_L12:
       lea       rcx,[rsp+30]
       call      qword ptr [7FFC898C4EA0]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.ToStringAndClear()
       nop
       add       rsp,58
       pop       rbx
       pop       rsi
       ret
M11_L13:
       xor       edx,edx
       xor       r8d,r8d
       jmp       near ptr M11_L00
M11_L14:
       mov       rbx,2D94394FEA0
       jmp       near ptr M11_L01
M11_L15:
       lea       rcx,[rsp+30]
       mov       rdx,rbx
       call      qword ptr [7FFC89D95758]
       jmp       near ptr M11_L02
M11_L16:
       lea       rcx,[rsp+30]
       mov       rdx,2D943940658
       call      qword ptr [7FFC89CFC228]
       jmp       near ptr M11_L03
M11_L17:
       mov       rsi,2D94394FEC8
       jmp       near ptr M11_L04
M11_L18:
       lea       rcx,[rsp+30]
       mov       rdx,rsi
       call      qword ptr [7FFC89D95758]
       jmp       near ptr M11_L05
M11_L19:
       lea       rcx,[rsp+30]
       mov       rdx,2D94394FEF0
       call      qword ptr [7FFC89CFC228]
       jmp       near ptr M11_L06
M11_L20:
       movzx     ecx,byte ptr [rsp+20]
       test      cl,cl
       je        short M11_L21
       lea       rcx,[rsp+20]
       call      qword ptr [7FFC89C7FA08]
       mov       ebx,eax
       jmp       near ptr M11_L07
M11_L21:
       call      qword ptr [7FFC89C7FA20]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M11_L22
       call      qword ptr [7FFC89D96C88]
       mov       rbx,rax
M11_L22:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,2D943942288
       call      qword ptr [7FFC898CDB60]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M11_L23:
       mov       rcx,offset MT_System.Buffers.SpanAction<System.Char, System.ValueTuple<System.Char, System.Char>>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,298AE801378
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateWord>b__83_0(System.Span`1<Char>, System.ValueTuple`2<Char,Char>)
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,298AE801390
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       r8,rsi
       jmp       near ptr M11_L08
M11_L24:
       lea       rcx,[rsp+30]
       mov       rdx,rbx
       call      qword ptr [7FFC89D95758]
       jmp       near ptr M11_L09
M11_L25:
       lea       rcx,[rsp+30]
       mov       rdx,2D943940658
       call      qword ptr [7FFC89CFC228]
       jmp       near ptr M11_L10
M11_L26:
       call      qword ptr [7FFC89A341B0]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       mov       rbx,rax
       jmp       near ptr M11_L11
M11_L27:
       call      qword ptr [7FFC89817198]
       int       3
M11_L28:
       lea       rcx,[rsp+30]
       mov       rdx,rbx
       call      qword ptr [7FFC89D95758]
       jmp       near ptr M11_L12
M11_L29:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1236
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
; System.Lazy`1[[System.ValueTuple`3[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Private.CoreLib]].CreateValue()
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
M13_L00:
       mov       rax,[rbp+10]
       mov       rax,[rax+8]
       mov       [rbp-8],rax
       cmp       qword ptr [rbp-8],0
       je        near ptr M13_L03
       mov       rcx,[rbp-8]
       cmp       [rcx],ecx
       call      qword ptr [7FFC89C7FC30]; System.LazyHelper.get_State()
       mov       [rbp-0C],eax
       cmp       dword ptr [rbp-0C],8
       ja        short M13_L01
       mov       eax,[rbp-0C]
       lea       rcx,[7FFC897235E8]
       mov       ecx,[rcx+rax*4]
       lea       rdx,[M13_L00]
       add       rcx,rdx
       jmp       rcx
M13_L01:
       jmp       short M13_L02
       mov       rcx,[rbp+10]
       call      qword ptr [7FFC89C7FC48]
       jmp       short M13_L03
       mov       rcx,[rbp+10]
       xor       edx,edx
       call      qword ptr [7FFC89C7FC60]; System.Lazy`1[[System.ValueTuple`3[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Private.CoreLib]].ViaFactory(System.Threading.LazyThreadSafetyMode)
       jmp       short M13_L03
       mov       rcx,[rbp+10]
       mov       rdx,[rbp-8]
       call      qword ptr [7FFC89C7FC78]
       jmp       short M13_L03
       mov       rcx,[rbp+10]
       mov       rdx,[rbp-8]
       call      qword ptr [7FFC89C7FC90]
       jmp       short M13_L03
       mov       rcx,[rbp+10]
       call      qword ptr [7FFC89C7FCA8]
       jmp       short M13_L03
       mov       rcx,[rbp+10]
       mov       rdx,[rbp-8]
       mov       r8d,1
       call      qword ptr [7FFC89C7FCC0]; System.Lazy`1[[System.ValueTuple`3[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Private.CoreLib]].ExecutionAndPublication(System.LazyHelper, Boolean)
       jmp       short M13_L03
       mov       rcx,[rbp+10]
       mov       rdx,[rbp-8]
       xor       r8d,r8d
       call      qword ptr [7FFC89C7FCC0]; System.Lazy`1[[System.ValueTuple`3[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Private.CoreLib]].ExecutionAndPublication(System.LazyHelper, Boolean)
       jmp       short M13_L03
M13_L02:
       mov       rcx,[rbp-8]
       cmp       [rcx],ecx
       call      qword ptr [7FFC89C7FCD8]
M13_L03:
       mov       rcx,[rbp+10]
       mov       rdx,[rbp+18]
       call      qword ptr [7FFC89C7FBE8]; System.Lazy`1[[System.ValueTuple`3[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Private.CoreLib]].get_Value()
       mov       rax,[rbp+18]
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 242
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       push      rbx
       sub       rsp,20
       mov       ebx,ecx
       call      qword ptr [7FFC82DA1D20]; Precode of System.Threading.Thread.GetThreadStaticsBase()
       mov       ecx,ebx
       and       ecx,0FFFFFF
       mov       edx,ecx
       mov       r8d,ebx
       sar       r8d,18
       jne       short M14_L01
       cmp       [rax],ecx
       jle       short M14_L03
       mov       rax,[rax+8]
       cmp       [rax],al
       add       edx,0FFFFFFFE
       movsxd    rcx,edx
       mov       rax,[rax+rcx*8+10]
       test      rax,rax
       je        short M14_L03
M14_L00:
       add       rsp,20
       pop       rbx
       ret
M14_L01:
       mov       ecx,ebx
       sar       ecx,18
       cmp       ecx,2
       jne       short M14_L02
       movsxd    rcx,edx
       add       rax,rcx
       jmp       short M14_L00
M14_L02:
       cmp       [rax+4],edx
       jle       short M14_L03
       mov       rcx,[rax+10]
       movsxd    rax,edx
       mov       rcx,[rcx+rax*8]
       test      rcx,rcx
       je        short M14_L03
       mov       rax,[rcx]
       test      rax,rax
       je        short M14_L03
       jmp       short M14_L00
M14_L03:
       mov       ecx,ebx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
; Total bytes of code 130
```
```assembly
; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
M15_L00:
       mov       rsi,[rbx+8]
       test      rsi,rsi
       je        short M15_L01
       mov       ecx,[rsi+10]
       cmp       ecx,8
       jne       short M15_L03
       mov       rcx,rbx
       mov       rdx,rsi
       xor       r8d,r8d
       call      qword ptr [7FFC82DAE1B0]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ExecutionAndPublication(System.LazyHelper, Boolean)
M15_L01:
       cmp       qword ptr [rbx+8],0
       jne       short M15_L02
       mov       rax,[rbx+18]
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M15_L02:
       mov       rcx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [rax]
M15_L03:
       cmp       ecx,8
       ja        short M15_L04
       mov       ecx,ecx
       lea       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       edx,[rdx+rcx*4]
       lea       r8,[M15_L00]
       add       rdx,r8
       jmp       rdx
M15_L04:
       mov       rcx,[rsi+8]
       cmp       [rcx],ecx
       call      qword ptr [7FFC82DA4C80]
       int       3
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1A0]
       jmp       short M15_L01
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFC82DAE1A8]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ViaFactory(System.Threading.LazyThreadSafetyMode)
       jmp       short M15_L01
       mov       rcx,[rbx]
       call      qword ptr [7FFC82D8B838]
       mov       rcx,rax
       call      qword ptr [7FFC82D92EA0]
       mov       rcx,rax
       call      qword ptr [7FFC82DB4010]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1B8]
       jmp       near ptr M15_L01
       mov       rax,[rbx+10]
       test      rax,rax
       je        short M15_L05
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1B8]
       jmp       near ptr M15_L01
M15_L05:
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1C8]
       jmp       near ptr M15_L01
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8d,1
       call      qword ptr [7FFC82DAE1B0]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ExecutionAndPublication(System.LazyHelper, Boolean)
       jmp       near ptr M15_L01
; Total bytes of code 269
```
```assembly
; System.DateTime.UpdateLeapSecondCacheAndReturnUtcNow()
       push      rbp
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       lea       rbp,[rsp+80]
       call      qword ptr [7FFC82D89430]
       mov       rax,[rax]
       lea       rcx,[rbp-20]
       call      rax
       mov       rdx,346DC5D63886594B
       mov       rax,rdx
       mul       qword ptr [rbp-20]
       shr       rdx,0B
       imul      rax,rdx,2710
       mov       rbx,[rbp-20]
       sub       rbx,rax
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       jne       near ptr M16_L04
M16_L00:
       lea       rcx,[rbp-20]
       lea       rdx,[rbp-30]
       call      qword ptr [7FFC82DB6598]
       test      eax,eax
       je        near ptr M16_L05
       cmp       word ptr [rbp-24],3C
       jae       near ptr M16_L06
       mov       eax,0B2D05E00
       add       rax,[rbp-20]
       mov       [rbp-38],rax
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       cmp       dword ptr [rax],0
       jne       near ptr M16_L07
M16_L01:
       lea       rcx,[rbp-38]
       lea       rdx,[rbp-48]
       call      qword ptr [7FFC82DB6598]
       test      eax,eax
       je        short M16_L05
       movzx     ecx,word ptr [rbp-3C]
       cmp       cx,[rbp-24]
       jne       short M16_L08
       mov       rsi,[rbp-20]
       lea       rcx,[rbp-30]
       mov       rdx,rbx
       call      qword ptr [7FFC82D9C8B8]
       mov       rbx,rax
M16_L02:
       call      qword ptr [7FFC82D935D8]
       mov       rdi,rax
       call      qword ptr [7FFC82D896B8]
       mov       [rdi+8],rsi
       mov       [rdi+10],rbx
       mov       rcx,rax
       mov       rdx,rdi
       call      qword ptr [7FFC82D88FF0]; CORINFO_HELP_CHECKED_ASSIGN_REF
       add       rbx,[rbp-20]
       sub       rbx,rsi
       mov       rax,rbx
M16_L03:
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       rbp
       ret
M16_L04:
       call      qword ptr [7FFC82D89040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M16_L00
M16_L05:
       call      qword ptr [7FFC82D9C8D8]
       jmp       short M16_L03
M16_L06:
       lea       rcx,[rbp-30]
       mov       rdx,rbx
       call      qword ptr [7FFC82D9C8B8]
       jmp       short M16_L03
M16_L07:
       call      qword ptr [7FFC82D89040]; CORINFO_HELP_POLL_GC
       jmp       near ptr M16_L01
M16_L08:
       movups    xmm0,[rbp-30]
       movups    [rbp-58],xmm0
       mov       word ptr [rbp-50],0
       mov       word ptr [rbp-4E],0
       mov       word ptr [rbp-4C],0
       mov       word ptr [rbp-4A],0
       lea       rcx,[rbp-58]
       lea       rdx,[rbp-60]
       call      qword ptr [7FFC82D99F40]
       test      eax,eax
       je        short M16_L05
       mov       rsi,0C87700CB80
       add       rsi,[rbp-60]
       mov       rcx,[rbp-20]
       sub       rcx,rsi
       mov       edx,0B2D05E00
       cmp       rcx,rdx
       jae       short M16_L06
       lea       rcx,[rbp-58]
       xor       edx,edx
       call      qword ptr [7FFC82D9C8B8]
       mov       rbx,0C87700CB80
       add       rbx,rax
       jmp       near ptr M16_L02
; Total bytes of code 402
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateRandomPersonName()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,38
       xor       eax,eax
       mov       [rsp+28],rax
       mov       [rsp+30],rax
       mov       rbx,rcx
       mov       rcx,1FFEB801310
       mov       rcx,[rcx]
       cmp       qword ptr [rcx+8],0
       jne       near ptr M00_L02
       mov       rsi,[rcx+18]
M00_L00:
       mov       edi,[rsi+8]
       mov       edx,edi
       mov       ecx,1
       test      edx,edx
       cmovle    edx,ecx
       xor       ecx,ecx
       call      qword ptr [7FFC89D34630]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       cmp       eax,edi
       jae       near ptr M00_L04
       mov       ecx,eax
       mov       rsi,[rsi+rcx*8+10]
       mov       rcx,1FFEB801318
       mov       rcx,[rcx]
       cmp       qword ptr [rcx+8],0
       jne       short M00_L03
       mov       rdi,[rcx+18]
M00_L01:
       mov       ebp,[rdi+8]
       mov       edx,ebp
       mov       ecx,1
       test      edx,edx
       cmovle    edx,ecx
       xor       ecx,ecx
       call      qword ptr [7FFC89D34630]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       cmp       eax,ebp
       jae       short M00_L04
       mov       edx,eax
       mov       rdx,[rdi+rdx*8+10]
       mov       [rsp+28],rsi
       mov       [rsp+30],rdx
       mov       rdx,[rbx+90]
       cmp       [rdx],dl
       lea       rdx,[rsp+28]
       mov       rcx,7FFC89DA53F0
       call      qword ptr [7FFC89D3EDC0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<System.__Canon,System.__Canon> ByRef)
       nop
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M00_L02:
       call      qword ptr [7FFC89A541B0]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       mov       rsi,rax
       jmp       near ptr M00_L00
M00_L03:
       call      qword ptr [7FFC89A541B0]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       mov       rdi,rax
       jmp       short M00_L01
M00_L04:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 228
```
```assembly
; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-48],rax
       mov       ebx,ecx
       mov       esi,edx
       lea       rcx,[rbp-80]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rdx,rsp
       mov       [rbp-68],rdx
       mov       rdx,rbp
       mov       [rbp-58],rdx
       cmp       ebx,esi
       jge       near ptr M01_L04
       sub       esi,ebx
       dec       esi
       je        near ptr M01_L05
       mov       r14d,esi
       shr       r14d,1
       or        r14d,esi
       mov       edx,r14d
       shr       edx,2
       or        r14d,edx
       mov       edx,r14d
       shr       edx,4
       or        r14d,edx
       mov       edx,r14d
       shr       edx,8
       or        r14d,edx
       mov       edx,r14d
       shr       edx,10
       or        r14d,edx
       xor       edx,edx
       mov       [rbp-3C],edx
M01_L00:
       lea       rdx,[rbp-3C]
       mov       [rbp-48],rdx
       lea       rdx,[rbp-3C]
       mov       r8d,4
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89B132E8
       mov       [rbp-70],rax
       lea       rax,[M01_L01]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFD83793670
       call      rax
M01_L01:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M01_L02
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M01_L02:
       mov       rcx,[rbp-78]
       mov       [rdi+8],rcx
       test      eax,eax
       jne       short M01_L06
       xor       eax,eax
       mov       [rbp-48],rax
       mov       [rbp-48],rax
       mov       eax,r14d
       and       eax,[rbp-3C]
       cmp       eax,esi
       ja        short M01_L00
       add       eax,ebx
M01_L03:
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L04:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFC89DB5BD8]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC89A54498]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M01_L05:
       mov       eax,ebx
       jmp       short M01_L03
M01_L06:
       mov       ecx,eax
       call      qword ptr [7FFC89DB51D0]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 342
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.ValueTuple`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]], System.Private.CoreLib]](System.ValueTuple`2<System.__Canon,System.__Canon> ByRef)
       ret
; Total bytes of code 1
```
```assembly
; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
M03_L00:
       mov       rsi,[rbx+8]
       test      rsi,rsi
       je        short M03_L01
       mov       ecx,[rsi+10]
       cmp       ecx,8
       jne       short M03_L03
       mov       rcx,rbx
       mov       rdx,rsi
       xor       r8d,r8d
       call      qword ptr [7FFC82DAE1B0]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ExecutionAndPublication(System.LazyHelper, Boolean)
M03_L01:
       cmp       qword ptr [rbx+8],0
       jne       short M03_L02
       mov       rax,[rbx+18]
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M03_L02:
       mov       rcx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [rax]
M03_L03:
       cmp       ecx,8
       ja        short M03_L04
       mov       ecx,ecx
       lea       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       edx,[rdx+rcx*4]
       lea       r8,[M03_L00]
       add       rdx,r8
       jmp       rdx
M03_L04:
       mov       rcx,[rsi+8]
       cmp       [rcx],ecx
       call      qword ptr [7FFC82DA4C80]
       int       3
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1A0]
       jmp       short M03_L01
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFC82DAE1A8]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ViaFactory(System.Threading.LazyThreadSafetyMode)
       jmp       short M03_L01
       mov       rcx,[rbx]
       call      qword ptr [7FFC82D8B838]
       mov       rcx,rax
       call      qword ptr [7FFC82D92EA0]
       mov       rcx,rax
       call      qword ptr [7FFC82DB4010]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1B8]
       jmp       near ptr M03_L01
       mov       rax,[rbx+10]
       test      rax,rax
       je        short M03_L05
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1B8]
       jmp       near ptr M03_L01
M03_L05:
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1C8]
       jmp       near ptr M03_L01
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8d,1
       call      qword ptr [7FFC82DAE1B0]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ExecutionAndPublication(System.LazyHelper, Boolean)
       jmp       near ptr M03_L01
; Total bytes of code 269
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateRelativeUrl()
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       call      qword ptr [7FFC89CF70D8]; DotNetTips.Spargine.Tester.RandomData.GenerateRelativeUrl()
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
; Total bytes of code 59
```
```assembly
; DotNetTips.Spargine.Tester.RandomData.GenerateRelativeUrl()
; 		var sb = _stringBuilderPool.Get();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			var segmentCount = Random.Shared.Next(1, 10);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			for (var segmentIndex = 0; segmentIndex < segmentCount; segmentIndex++)
; 			     ^^^^^^^^^^^^^^^^^^^^
; 				var segmentLength = Random.Shared.Next(1, 26);
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				_ = sb.Append('/');
; 				^^^^^^^^^^^^^^^^^^^
; 				for (var charIndex = 0; charIndex < segmentLength; charIndex++)
; 				     ^^^^^^^^^^^^^^^^^
; 					_ = sb.Append((char)('a' + Random.Shared.Next(26)));
; 					^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			_ = sb.Append('/');
; 			^^^^^^^^^^^^^^^^^^^
; 			return sb.ToString();
; 			^^^^^^^^^^^^^^^^^^^^^
; 	}
; 	^
; 			_stringBuilderPool.Return(sb.Clear());
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		}
; 		^
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,40
       lea       rbp,[rsp+70]
       xor       eax,eax
       mov       [rbp-48],rax
       mov       [rbp-38],rax
       mov       rcx,1412C801340
       mov       rbx,[rcx]
       mov       rcx,[rbx+20]
       mov       [rbp-38],rcx
       cmp       qword ptr [rbp-38],0
       je        near ptr M01_L30
       lea       rcx,[rbx+20]
       mov       r8,[rbp-38]
       test      rcx,rcx
       je        near ptr M01_L29
       xor       edx,edx
       call      00007FFCE92D57D0
       cmp       rax,[rbp-38]
       jne       near ptr M01_L30
M01_L00:
       mov       rdx,[rbp-38]
M01_L01:
       xor       ecx,ecx
       mov       [rbp-38],rcx
       mov       [rbp-40],rdx
       mov       rcx,gs:[58]
       mov       rcx,[rcx+30]
       cmp       dword ptr [rcx+238],8
       jle       near ptr M01_L17
       mov       rcx,[rcx+240]
       mov       rbx,[rcx+40]
       test      rbx,rbx
       je        near ptr M01_L17
M01_L02:
       mov       rax,[rbx+10]
       test      rax,rax
       jne       short M01_L03
       call      qword ptr [7FFC89C7C7E0]; System.Random+ThreadSafeRandom.Create()
M01_L03:
       mov       rcx,[rax+8]
       mov       rdx,[rax+10]
       mov       r8,[rax+18]
       mov       r10,[rax+20]
       mov       r9,rdx
       shl       r9,11
       xor       r8,rcx
       xor       r10,rdx
       lea       r11,[rdx+rdx*4]
       rol       r11,7
       lea       r11,[r11+r11*8]
       xor       rdx,r8
       xor       rcx,r10
       xor       r8,r9
       rol       r10,2D
       mov       [rax+8],rcx
       mov       [rax+10],rdx
       mov       [rax+18],r8
       mov       [rax+20],r10
       shr       r11,20
       mov       ecx,r11d
       lea       rsi,[rcx+rcx*8]
       mov       ecx,esi
       cmp       ecx,9
       jb        near ptr M01_L18
M01_L04:
       shr       rsi,20
       inc       esi
       xor       edi,edi
       cmp       edi,esi
       jl        short M01_L08
M01_L05:
       mov       rdx,[rbp-40]
       mov       ecx,[rdx+18]
       mov       eax,ecx
       mov       r8,[rdx+8]
       cmp       [r8+8],eax
       jbe       near ptr M01_L27
       mov       word ptr [r8+rax*2+10],2F
       inc       ecx
       mov       [rdx+18],ecx
M01_L06:
       mov       rcx,rdx
       call      qword ptr [7FFC89892200]; System.Text.StringBuilder.ToString()
       mov       [rbp-48],rax
       jmp       near ptr M01_L28
M01_L07:
       add       edi,1
       jo        near ptr M01_L24
       cmp       edi,esi
       jge       short M01_L05
M01_L08:
       mov       rax,[rbx+10]
       test      rax,rax
       jne       short M01_L09
       call      qword ptr [7FFC89C7C7E0]; System.Random+ThreadSafeRandom.Create()
M01_L09:
       mov       rcx,[rax+8]
       mov       rdx,[rax+10]
       mov       r8,[rax+18]
       mov       r10,[rax+20]
       mov       r9,rdx
       shl       r9,11
       xor       r8,rcx
       xor       r10,rdx
       lea       r11,[rdx+rdx*4]
       rol       r11,7
       lea       r11,[r11+r11*8]
       xor       rdx,r8
       xor       rcx,r10
       xor       r8,r9
       rol       r10,2D
       mov       [rax+8],rcx
       mov       [rax+10],rdx
       mov       [rax+18],r8
       mov       [rax+20],r10
       shr       r11,20
       mov       ecx,r11d
       imul      r14,rcx,19
       mov       ecx,r14d
       cmp       ecx,19
       jb        near ptr M01_L20
M01_L10:
       shr       r14,20
       inc       r14d
       mov       rdx,[rbp-40]
       mov       ecx,[rdx+18]
       mov       eax,ecx
       mov       r8,[rdx+8]
       mov       r10d,[r8+8]
       cmp       r10d,eax
       jbe       near ptr M01_L22
       mov       word ptr [r8+rax*2+10],2F
       inc       ecx
       mov       [rdx+18],ecx
M01_L11:
       xor       r15d,r15d
       cmp       r15d,r14d
       jl        near ptr M01_L16
       jmp       near ptr M01_L07
M01_L12:
       call      qword ptr [7FFC89C7C7E0]; System.Random+ThreadSafeRandom.Create()
       mov       rdx,[rbp-40]
M01_L13:
       mov       rcx,[rax+8]
       mov       r8,[rax+10]
       mov       r10,[rax+18]
       mov       r9,[rax+20]
       mov       r11,r8
       shl       r11,11
       xor       r10,rcx
       xor       r9,r8
       lea       r13,[r8+r8*4]
       rol       r13,7
       lea       r13,[r13+r13*8]
       xor       r8,r10
       xor       rcx,r9
       xor       r10,r11
       rol       r9,2D
       mov       [rax+8],rcx
       mov       [rax+10],r8
       mov       [rax+18],r10
       mov       [rax+20],r9
       shr       r13,20
       mov       ecx,r13d
       imul      rcx,1A
       mov       r8d,ecx
       cmp       r8d,1A
       jb        near ptr M01_L23
M01_L14:
       shr       rcx,20
       add       ecx,61
       jo        near ptr M01_L24
       cmp       ecx,0FFFF
       ja        near ptr M01_L24
       mov       eax,ecx
       mov       ecx,[rdx+18]
       mov       r8d,ecx
       mov       r10,[rdx+8]
       mov       r9d,[r10+8]
       cmp       r9d,r8d
       jbe       near ptr M01_L26
       mov       [r10+r8*2+10],ax
       inc       ecx
       mov       [rdx+18],ecx
M01_L15:
       add       r15d,1
       jo        near ptr M01_L24
       cmp       r15d,r14d
       jge       near ptr M01_L07
M01_L16:
       mov       rax,[rbx+10]
       test      rax,rax
       jne       near ptr M01_L13
       jmp       near ptr M01_L12
M01_L17:
       mov       ecx,8
       call      qword ptr [7FFC89CFF528]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       mov       rbx,rax
       jmp       near ptr M01_L02
M01_L18:
       cmp       ecx,4
       jae       near ptr M01_L04
M01_L19:
       mov       rcx,[rax+8]
       mov       rdx,[rax+10]
       mov       r8,[rax+18]
       mov       r10,[rax+20]
       mov       r9,rdx
       shl       r9,11
       xor       r8,rcx
       xor       r10,rdx
       lea       r11,[rdx+rdx*4]
       rol       r11,7
       lea       r11,[r11+r11*8]
       xor       rdx,r8
       xor       rcx,r10
       xor       r8,r9
       rol       r10,2D
       mov       [rax+8],rcx
       mov       [rax+10],rdx
       mov       [rax+18],r8
       mov       [rax+20],r10
       shr       r11,20
       mov       ecx,r11d
       lea       rsi,[rcx+rcx*8]
       mov       ecx,esi
       cmp       ecx,4
       jb        short M01_L19
       jmp       near ptr M01_L04
M01_L20:
       cmp       ecx,15
       jae       near ptr M01_L10
M01_L21:
       mov       rcx,[rax+8]
       mov       rdx,[rax+10]
       mov       r8,[rax+18]
       mov       r10,[rax+20]
       mov       r9,rdx
       shl       r9,11
       xor       r8,rcx
       xor       r10,rdx
       lea       r11,[rdx+rdx*4]
       rol       r11,7
       lea       r11,[r11+r11*8]
       xor       rdx,r8
       xor       rcx,r10
       xor       r8,r9
       rol       r10,2D
       mov       [rax+8],rcx
       mov       [rax+10],rdx
       mov       [rax+18],r8
       mov       [rax+20],r10
       shr       r11,20
       mov       ecx,r11d
       imul      r14,rcx,19
       mov       ecx,r14d
       cmp       ecx,15
       jb        short M01_L21
       jmp       near ptr M01_L10
M01_L22:
       mov       rcx,rdx
       mov       edx,2F
       call      qword ptr [7FFC8981F3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       mov       rdx,[rbp-40]
       jmp       near ptr M01_L11
M01_L23:
       cmp       r8d,16
       jb        short M01_L25
       jmp       near ptr M01_L14
M01_L24:
       call      CORINFO_HELP_OVERFLOW
       int       3
M01_L25:
       mov       rcx,[rax+8]
       mov       r8,[rax+10]
       mov       r10,[rax+18]
       mov       r9,[rax+20]
       mov       r11,r8
       shl       r11,11
       xor       r10,rcx
       xor       r9,r8
       lea       r13,[r8+r8*4]
       rol       r13,7
       lea       r13,[r13+r13*8]
       xor       r8,r10
       xor       rcx,r9
       xor       r10,r11
       rol       r9,2D
       mov       [rax+8],rcx
       mov       [rax+10],r8
       mov       [rax+18],r10
       mov       [rax+20],r9
       shr       r13,20
       mov       ecx,r13d
       imul      rcx,1A
       mov       r8d,ecx
       jmp       short M01_L23
M01_L26:
       mov       rcx,rdx
       mov       edx,eax
       call      qword ptr [7FFC8981F3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       mov       rdx,[rbp-40]
       jmp       near ptr M01_L15
M01_L27:
       mov       rcx,rdx
       mov       edx,2F
       call      qword ptr [7FFC8981F3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       mov       rdx,[rbp-40]
       jmp       near ptr M01_L06
M01_L28:
       call      M01_L32
       nop
       mov       rax,[rbp-48]
       add       rsp,40
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L29:
       call      qword ptr [7FFC89CFF648]
       int       3
M01_L30:
       mov       rcx,[rbx+18]
       lea       rdx,[rbp-38]
       cmp       [rcx],ecx
       call      qword ptr [7FFC89C7DA88]; System.Collections.Concurrent.ConcurrentQueue`1[[System.__Canon, System.Private.CoreLib]].TryDequeue(System.__Canon ByRef)
       test      eax,eax
       je        short M01_L31
       add       rbx,2C
       lock dec  dword ptr [rbx]
       jmp       near ptr M01_L00
M01_L31:
       mov       rax,[rbx+8]
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       rdx,rax
       jmp       near ptr M01_L01
M01_L32:
       sub       rsp,28
       mov       rcx,[rbp-40]
       cmp       dword ptr [rcx+20],0
       jge       short M01_L33
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFC895E4000
       call      qword ptr [7FFC898C7798]
       mov       rsi,rax
       call      qword ptr [7FFC89CFF5E8]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFC898CDB60]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M01_L33:
       cmp       qword ptr [rcx+10],0
       jne       short M01_L34
       xor       eax,eax
       mov       [rcx+18],rax
       jmp       near ptr M01_L44
M01_L34:
       mov       eax,[rcx+1C]
       add       eax,[rcx+18]
       mov       ebx,eax
       neg       ebx
       test      ebx,ebx
       jle       short M01_L36
       mov       rdx,[rcx+8]
       mov       r8d,[rcx+18]
       mov       eax,r8d
       mov       r10d,ebx
       add       rax,r10
       mov       r10d,[rdx+8]
       cmp       rax,r10
       ja        short M01_L35
       mov       r8d,r8d
       lea       r8,[rdx+r8*2+10]
       mov       edx,ebx
       mov       rcx,r8
       xor       r8d,r8d
       call      qword ptr [7FFC89AEC1B0]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       mov       rcx,[rbp-40]
       add       [rcx+18],ebx
       jmp       near ptr M01_L44
M01_L35:
       mov       rcx,[rbp-40]
       mov       r8d,ebx
       xor       edx,edx
       call      qword ptr [7FFC89CFFE88]
       mov       rcx,[rbp-40]
       jmp       near ptr M01_L44
M01_L36:
       mov       rbx,rcx
       cmp       dword ptr [rcx+1C],0
       jle       short M01_L38
M01_L37:
       mov       rbx,[rbx+10]
       cmp       dword ptr [rbx+1C],0
       jg        short M01_L37
M01_L38:
       cmp       rbx,rcx
       je        near ptr M01_L43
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
       jge       short M01_L41
       cmp       r8d,400
       jge       short M01_L39
       movsxd    rdx,r8d
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rsi,rax
       jmp       short M01_L40
M01_L39:
       mov       ecx,r8d
       xor       edx,edx
       call      qword ptr [7FFC89C77558]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rsi,rax
M01_L40:
       mov       rcx,[rbx+8]
       mov       r8d,[rbx+18]
       mov       rdx,rsi
       call      qword ptr [7FFC89815050]; System.Array.Copy(System.Array, System.Array, Int32)
       mov       rcx,[rbp-40]
       lea       rcx,[rcx+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M01_L42
M01_L41:
       lea       rcx,[rcx+8]
       call      CORINFO_HELP_ASSIGN_REF
M01_L42:
       mov       rdx,[rbx+10]
       mov       rcx,[rbp-40]
       lea       rcx,[rcx+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       edx,[rbx+1C]
       mov       rcx,[rbp-40]
       mov       [rcx+1C],edx
M01_L43:
       mov       edx,[rbx+1C]
       neg       edx
       mov       [rcx+18],edx
M01_L44:
       mov       rax,1412C801340
       mov       rbx,[rax]
       mov       rsi,[rbx+10]
       mov       rax,offset Microsoft.Extensions.ObjectPool.StringBuilderPooledObjectPolicy.Return(System.Text.StringBuilder)
       cmp       [rsi+18],rax
       jne       near ptr M01_L56
       mov       rax,[rcx+8]
       mov       eax,[rax+8]
       add       eax,[rcx+1C]
       mov       rdx,[rsi+8]
       cmp       eax,[rdx+0C]
       jg        near ptr M01_L61
       cmp       dword ptr [rcx+20],0
       jge       short M01_L45
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFC895E4000
       call      qword ptr [7FFC898C7798]
       mov       rsi,rax
       call      qword ptr [7FFC89CFF5E8]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFC898CDB60]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M01_L45:
       cmp       qword ptr [rcx+10],0
       jne       short M01_L46
       xor       eax,eax
       mov       [rcx+18],rax
       jmp       near ptr M01_L57
M01_L46:
       mov       eax,[rcx+1C]
       add       eax,[rcx+18]
       mov       esi,eax
       neg       esi
       test      esi,esi
       jle       short M01_L48
       mov       rdx,[rcx+8]
       mov       r8d,[rcx+18]
       mov       eax,r8d
       mov       r10d,esi
       add       rax,r10
       mov       r10d,[rdx+8]
       cmp       rax,r10
       ja        short M01_L47
       mov       r8d,r8d
       lea       r8,[rdx+r8*2+10]
       mov       edx,esi
       mov       rcx,r8
       xor       r8d,r8d
       call      qword ptr [7FFC89AEC1B0]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       mov       rcx,[rbp-40]
       add       [rcx+18],esi
       jmp       near ptr M01_L57
M01_L47:
       mov       rcx,[rbp-40]
       mov       r8d,esi
       xor       edx,edx
       call      qword ptr [7FFC89CFFE88]
       mov       rcx,[rbp-40]
       jmp       near ptr M01_L57
M01_L48:
       mov       rsi,rcx
       cmp       dword ptr [rcx+1C],0
       jle       short M01_L50
M01_L49:
       mov       rsi,[rsi+10]
       cmp       dword ptr [rsi+1C],0
       jg        short M01_L49
M01_L50:
       cmp       rsi,rcx
       je        near ptr M01_L55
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
       sub       r8d,[rsi+1C]
       mov       rdx,[rsi+8]
       cmp       [rdx+8],r8d
       jge       short M01_L53
       cmp       r8d,400
       jge       short M01_L51
       movsxd    rdx,r8d
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rdi,rax
       jmp       short M01_L52
M01_L51:
       mov       ecx,r8d
       xor       edx,edx
       call      qword ptr [7FFC89C77558]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rdi,rax
M01_L52:
       mov       rcx,[rsi+8]
       mov       r8d,[rsi+18]
       mov       rdx,rdi
       call      qword ptr [7FFC89815050]; System.Array.Copy(System.Array, System.Array, Int32)
       mov       rcx,[rbp-40]
       lea       rcx,[rcx+8]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M01_L54
M01_L53:
       lea       rcx,[rcx+8]
       call      CORINFO_HELP_ASSIGN_REF
M01_L54:
       mov       rdx,[rsi+10]
       mov       rcx,[rbp-40]
       lea       rcx,[rcx+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       edx,[rsi+1C]
       mov       rcx,[rbp-40]
       mov       [rcx+1C],edx
M01_L55:
       mov       edx,[rsi+1C]
       neg       edx
       mov       [rcx+18],edx
       jmp       short M01_L57
M01_L56:
       mov       rdx,rcx
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       test      eax,eax
       mov       rcx,[rbp-40]
       je        short M01_L61
M01_L57:
       cmp       qword ptr [rbx+20],0
       jne       short M01_L59
       lea       rdx,[rbx+20]
       test      rdx,rdx
       jne       short M01_L58
       call      qword ptr [7FFC89CFF648]
       int       3
M01_L58:
       mov       rcx,rdx
       mov       rdx,[rbp-40]
       xor       r8d,r8d
       call      00007FFCE92D57D0
       test      rax,rax
       mov       rcx,[rbp-40]
       je        short M01_L61
M01_L59:
       lea       rdx,[rbx+2C]
       mov       eax,1
       lock xadd [rdx],eax
       inc       eax
       cmp       eax,[rbx+28]
       jg        short M01_L60
       mov       rcx,[rbx+18]
       mov       rdx,[rbp-40]
       cmp       [rcx],ecx
       call      qword ptr [7FFC89C7DC50]
       jmp       short M01_L61
M01_L60:
       add       rbx,2C
       lock dec  dword ptr [rbx]
M01_L61:
       add       rsp,28
       ret
; Total bytes of code 2211
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateSentence()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,0B8
       vzeroupper
       lea       rbp,[rsp+0F0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-0A0],ymm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       xor       eax,eax
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       lea       rcx,[rbp-90]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rcx,rsp
       mov       [rbp-78],rcx
       mov       rcx,rbp
       mov       [rbp-68],rcx
       mov       byte ptr [rbp-40],1
       mov       dword ptr [rbp-3C],0A
       mov       rcx,1D71B801340
       mov       rdi,[rcx]
       mov       [rbp-0D0],rdi
       mov       r14,rdi
       mov       rcx,[r14+20]
       mov       [rbp-48],rcx
       cmp       qword ptr [rbp-48],0
       je        near ptr M00_L38
       lea       rcx,[r14+20]
       mov       r8,[rbp-48]
       test      rcx,rcx
       je        near ptr M00_L37
       xor       edx,edx
       call      00007FFCE92D57D0
       cmp       rax,[rbp-48]
       jne       near ptr M00_L38
M00_L00:
       mov       r14,[rbp-48]
M00_L01:
       xor       ecx,ecx
       mov       [rbp-48],rcx
       mov       [rbp-0B0],r14
       xor       r14d,r14d
       cmp       r14d,0A
       jge       near ptr M00_L15
M00_L02:
       mov       ecx,3
       mov       edx,0A
       call      qword ptr [7FFC89D14690]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       mov       r15d,eax
       test      r15d,r15d
       jle       near ptr M00_L22
       mov       ecx,1
M00_L03:
       test      ecx,ecx
       je        near ptr M00_L23
M00_L04:
       mov       rcx,1D71B801390
       mov       r13,[rcx]
       test      r13,r13
       je        near ptr M00_L24
M00_L05:
       test      r15d,r15d
       jle       near ptr M00_L25
       movsxd    rdx,r15d
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       r12,rax
       mov       [rbp-0B8],r12
       cmp       [r12],r12b
       lea       rax,[r12+0C]
       mov       [rbp-0C8],rax
       mov       rdx,offset DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateWord>b__83_0(System.Span`1<Char>, System.ValueTuple`2<Char,Char>)
       cmp       [r13+18],rdx
       jne       near ptr M00_L26
       imul      r8d,r15d,2
       jo        near ptr M00_L35
       test      r8d,r8d
       jle       short M00_L08
       mov       rdx,rax
       mov       [rbp-50],rdx
       xor       ecx,ecx
       mov       r9d,2
       mov       r10,7FFC89AF32E8
       mov       [rbp-80],r10
       lea       r10,[M00_L06]
       mov       [rbp-70],r10
       lea       r10,[rbp-90]
       mov       [rsi+8],r10
       mov       byte ptr [rsi+4],0
       mov       rax,7FFD83793670
       call      rax
M00_L06:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M00_L07
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M00_L07:
       mov       rcx,[rbp-88]
       mov       [rsi+8],rcx
       test      eax,eax
       jne       near ptr M00_L33
       xor       ecx,ecx
       mov       [rbp-50],rcx
       mov       rax,[rbp-0C8]
M00_L08:
       xor       ecx,ecx
       mov       [rbp-50],rcx
       mov       r13,rax
       xor       eax,eax
M00_L09:
       mov       [rbp-0A8],rax
       lea       r8,[rax+r13]
       mov       [rbp-0C0],r8
       movzx     r10d,word ptr [r8]
       cmp       r10d,0FFF0
       jge       near ptr M00_L16
       mov       ecx,r10d
       imul      rcx,4EC4EC4F
       shr       rcx,23
       imul      ecx,1A
       sub       r10d,ecx
M00_L10:
       add       r10d,61
       jo        near ptr M00_L35
       cmp       r10d,0FFFF
       ja        near ptr M00_L35
       mov       edx,r10d
       mov       r8,[rbp-0C0]
       mov       [r8],dx
       mov       rax,[rbp-0A8]
       add       rax,2
       dec       r15d
       jne       short M00_L09
M00_L11:
       mov       r12,[rbp-0B8]
M00_L12:
       test      r14d,r14d
       je        near ptr M00_L17
       mov       rax,[rbp-0B0]
       mov       ecx,[rax+18]
       mov       edx,ecx
       mov       r8,[rax+8]
       mov       r10d,[r8+8]
       cmp       r10d,edx
       jbe       near ptr M00_L31
       cmp       edx,r10d
       jae       near ptr M00_L34
       mov       word ptr [r8+rdx*2+10],20
       inc       ecx
       mov       [rax+18],ecx
M00_L13:
       mov       r8d,[r12+8]
       lea       rdx,[r12+0C]
       mov       rcx,rax
       call      qword ptr [7FFC8981F150]; System.Text.StringBuilder.Append(Char ByRef, Int32)
M00_L14:
       add       r14d,1
       jo        near ptr M00_L35
       cmp       r14d,0A
       jl        near ptr M00_L02
M00_L15:
       mov       rcx,[rbp-0B0]
       mov       edx,2E
       cmp       [rcx],ecx
       call      qword ptr [7FFC8981F180]; System.Text.StringBuilder.Append(Char)
       mov       rcx,[rbp-0B0]
       call      qword ptr [7FFC89892200]; System.Text.StringBuilder.ToString()
       mov       rsi,rax
       jmp       near ptr M00_L36
M00_L16:
       xor       ecx,ecx
       mov       edx,1A
       call      qword ptr [7FFC89D14690]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       mov       r10d,eax
       jmp       near ptr M00_L10
M00_L17:
       cmp       dword ptr [r12+8],0
       jbe       near ptr M00_L34
       movzx     edx,word ptr [r12+0C]
       cmp       edx,7F
       jg        near ptr M00_L28
       mov       eax,edx
       lea       ecx,[rax-61]
       cmp       ecx,19
       jbe       near ptr M00_L27
M00_L18:
       mov       rcx,[rbp-0B0]
       mov       edx,[rcx+18]
       mov       r8d,edx
       mov       r10,[rcx+8]
       cmp       [r10+8],r8d
       jbe       near ptr M00_L29
       mov       [r10+r8*2+10],ax
       inc       edx
       mov       [rcx+18],edx
M00_L19:
       mov       r8d,[r12+8]
       lea       rdx,[r12+0E]
       mov       r15d,[r12+8]
       dec       r15d
       je        near ptr M00_L14
       mov       r8,[rcx+8]
       mov       r13d,[rcx+18]
       lea       eax,[r15+r13]
       cmp       eax,[r8+8]
       ja        near ptr M00_L30
       movsxd    rax,r13d
       lea       rax,[r8+rax*2+10]
       cmp       r15d,2
       jle       short M00_L21
       movsxd    r8,r15d
       add       r8,r8
       mov       rcx,rax
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M00_L20:
       add       r15d,r13d
       mov       rcx,[rbp-0B0]
       mov       [rcx+18],r15d
       jmp       near ptr M00_L14
M00_L21:
       movzx     r8d,word ptr [rdx]
       mov       [rax],r8w
       cmp       r15d,2
       jne       short M00_L20
       movzx     edx,word ptr [rdx+2]
       mov       [rax+2],dx
       jmp       short M00_L20
M00_L22:
       xor       ecx,ecx
       jmp       near ptr M00_L03
M00_L23:
       mov       r15d,1
       jmp       near ptr M00_L04
M00_L24:
       mov       rcx,offset MT_System.Buffers.SpanAction<System.Char, System.ValueTuple<System.Char, System.Char>>
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       rcx,1D71B801378
       mov       rdx,[rcx]
       lea       rcx,[r13+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,offset DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateWord>b__83_0(System.Span`1<Char>, System.ValueTuple`2<Char,Char>)
       mov       [r13+18],rcx
       mov       rcx,1D71B801390
       mov       rdx,r13
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L05
M00_L25:
       test      r15d,r15d
       jne       near ptr M00_L32
       mov       r12,217B09A0008
       jmp       near ptr M00_L12
M00_L26:
       mov       [rbp-0A0],rax
       mov       [rbp-98],r15d
       lea       rdx,[rbp-0A0]
       mov       r8d,7A0061
       mov       rcx,[r13+8]
       call      qword ptr [r13+18]
       jmp       near ptr M00_L11
M00_L27:
       mov       eax,edx
       and       eax,5F
       jmp       near ptr M00_L18
M00_L28:
       mov       rcx,1D731800110
       mov       rcx,[rcx]
       mov       r8d,1
       call      qword ptr [7FFC89D961C0]
       jmp       near ptr M00_L18
M00_L29:
       mov       edx,eax
       call      qword ptr [7FFC8981F3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       mov       rcx,[rbp-0B0]
       jmp       near ptr M00_L19
M00_L30:
       mov       rcx,[rbp-0B0]
       mov       r8d,r15d
       call      qword ptr [7FFC8981F1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
       jmp       near ptr M00_L14
M00_L31:
       mov       rcx,rax
       mov       edx,20
       call      qword ptr [7FFC8981F3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       mov       rax,[rbp-0B0]
       jmp       near ptr M00_L13
M00_L32:
       mov       ecx,28
       call      qword ptr [7FFC898C78D0]
       int       3
M00_L33:
       mov       ecx,eax
       call      qword ptr [7FFC89D956F8]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M00_L34:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L35:
       call      CORINFO_HELP_OVERFLOW
       int       3
M00_L36:
       mov       rdi,[rbp-0D0]
       mov       rcx,[rbp-0B0]
       xor       edx,edx
       call      qword ptr [7FFC89D15920]; System.Text.StringBuilder.set_Length(Int32)
       mov       rcx,rdi
       mov       rdx,[rbp-0B0]
       call      qword ptr [7FFC89D15938]; Microsoft.Extensions.ObjectPool.DefaultObjectPool`1[[System.__Canon, System.Private.CoreLib]].ReturnCore(System.__Canon)
       mov       [rbp-58],rsi
       mov       rbx,[rbp+10]
       mov       rcx,[rbx+90]
       lea       r8,[rbp-58]
       mov       rdx,7FFC89D85410
       cmp       [rcx],ecx
       call      qword ptr [7FFC89D1EDF0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,0B8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L37:
       call      qword ptr [7FFC89D95DE8]
       int       3
M00_L38:
       mov       rcx,[r14+18]
       lea       rdx,[rbp-48]
       cmp       [rcx],ecx
       call      qword ptr [7FFC89D157A0]; System.Collections.Concurrent.ConcurrentQueue`1[[System.__Canon, System.Private.CoreLib]].TryDequeue(System.__Canon ByRef)
       test      eax,eax
       je        short M00_L39
       add       r14,2C
       lock dec  dword ptr [r14]
       jmp       near ptr M00_L00
M00_L39:
       mov       rax,[r14+8]
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       r14,rax
       jmp       near ptr M00_L01
       sub       rsp,28
       vzeroupper
       mov       rcx,[rbp-0B0]
       cmp       [rcx],cl
       xor       edx,edx
       call      qword ptr [7FFC89D15920]; System.Text.StringBuilder.set_Length(Int32)
       mov       rcx,1D71B801340
       mov       rdi,[rcx]
       mov       rcx,rdi
       mov       rdx,[rbp-0B0]
       call      qword ptr [7FFC89D15938]; Microsoft.Extensions.ObjectPool.DefaultObjectPool`1[[System.__Canon, System.Private.CoreLib]].ReturnCore(System.__Canon)
       nop
       add       rsp,28
       ret
; Total bytes of code 1482
```
```assembly
; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-48],rax
       mov       ebx,ecx
       mov       esi,edx
       lea       rcx,[rbp-80]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rdx,rsp
       mov       [rbp-68],rdx
       mov       rdx,rbp
       mov       [rbp-58],rdx
       cmp       ebx,esi
       jge       near ptr M01_L04
       sub       esi,ebx
       dec       esi
       je        near ptr M01_L05
       mov       r14d,esi
       shr       r14d,1
       or        r14d,esi
       mov       edx,r14d
       shr       edx,2
       or        r14d,edx
       mov       edx,r14d
       shr       edx,4
       or        r14d,edx
       mov       edx,r14d
       shr       edx,8
       or        r14d,edx
       mov       edx,r14d
       shr       edx,10
       or        r14d,edx
       xor       edx,edx
       mov       [rbp-3C],edx
M01_L00:
       lea       rdx,[rbp-3C]
       mov       [rbp-48],rdx
       lea       rdx,[rbp-3C]
       mov       r8d,4
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89AF32E8
       mov       [rbp-70],rax
       lea       rax,[M01_L01]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFD83793670
       call      rax
M01_L01:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M01_L02
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M01_L02:
       mov       rcx,[rbp-78]
       mov       [rdi+8],rcx
       test      eax,eax
       jne       short M01_L06
       xor       eax,eax
       mov       [rbp-48],rax
       mov       [rbp-48],rax
       mov       eax,r14d
       and       eax,[rbp-3C]
       cmp       eax,esi
       ja        short M01_L00
       add       eax,ebx
M01_L03:
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L04:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFC89D96130]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC89A34498]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M01_L05:
       mov       eax,ebx
       jmp       short M01_L03
M01_L06:
       mov       ecx,eax
       call      qword ptr [7FFC89D956F8]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 342
```
```assembly
; DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateWord>b__83_0(System.Span`1<Char>, System.ValueTuple`2<Char,Char>)
; 			FillWordChars(destination, bounds.minCharacter, bounds.maxCharacter));
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,88
       vzeroupper
       lea       rbp,[rsp+0C0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-90],ymm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       mov       [rbp+20],r8d
       mov       rsi,rdx
       mov       ebx,r8d
       movzx     ebx,bx
       lea       rcx,[rbp-80]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rdx,rsp
       mov       [rbp-68],rdx
       mov       rdx,rbp
       mov       [rbp-58],rdx
       mov       r14,[rsi]
       mov       esi,[rsi+8]
       movzx     r8d,word ptr [rbp+22]
       cmp       ebx,r8d
       je        near ptr M02_L09
       cmp       ebx,61
       jne       near ptr M02_L12
       cmp       r8d,7A
       jne       near ptr M02_L12
       imul      r8d,esi,2
       jo        near ptr M02_L18
       test      r8d,r8d
       jle       short M02_L02
       mov       [rbp-98],r14
       mov       rdx,r14
       mov       [rbp-48],rdx
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89AF32E8
       mov       [rbp-70],rax
       lea       rax,[M02_L00]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFD83793670
       call      rax
M02_L00:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M02_L01
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M02_L01:
       mov       rcx,[rbp-78]
       mov       [rdi+8],rcx
       test      eax,eax
       jne       near ptr M02_L10
       xor       eax,eax
       mov       [rbp-48],rax
       mov       r14,[rbp-98]
M02_L02:
       xor       ecx,ecx
       mov       [rbp-48],rcx
       test      esi,esi
       jle       short M02_L05
       xor       ebx,ebx
M02_L03:
       lea       rdi,[r14+rbx]
       movzx     eax,word ptr [rdi]
       cmp       eax,0FFF0
       jge       near ptr M02_L11
       mov       ecx,eax
       imul      rcx,4EC4EC4F
       shr       rcx,23
       imul      ecx,1A
       sub       eax,ecx
M02_L04:
       add       eax,61
       jo        near ptr M02_L18
       cmp       eax,0FFFF
       ja        near ptr M02_L18
       mov       [rdi],ax
       add       rbx,2
       dec       esi
       jne       short M02_L03
M02_L05:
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
M02_L06:
       mov       edx,ecx
       add       edx,1
       jo        near ptr M02_L18
       mov       [rbp-3C],edx
       cmp       ecx,r10d
       jae       near ptr M02_L17
       mov       ecx,ecx
       cdq
       idiv      edi
       add       edx,ebx
       jo        near ptr M02_L18
       cmp       edx,0FFFF
       ja        near ptr M02_L18
       mov       eax,edx
       mov       [r8+rcx*2],ax
       mov       ecx,[rbp-3C]
M02_L07:
       add       r9,2
       dec       r11d
       je        near ptr M02_L15
M02_L08:
       movzx     eax,word ptr [r14+r9]
       cmp       eax,r15d
       jge       short M02_L07
       jmp       short M02_L06
M02_L09:
       mov       edx,esi
       mov       rcx,r14
       call      qword ptr [7FFC89AEC1B0]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       jmp       short M02_L05
M02_L10:
       mov       ecx,eax
       call      qword ptr [7FFC89D956F8]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M02_L11:
       mov       ecx,1A
       call      qword ptr [7FFC89D14EE8]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32)
       jmp       near ptr M02_L04
M02_L12:
       sub       r8d,ebx
       jo        near ptr M02_L18
       mov       edi,r8d
       add       edi,1
       jo        near ptr M02_L18
       cmp       edi,10000
       jne       short M02_L13
       imul      ecx,esi,2
       jo        near ptr M02_L18
       mov       [rbp-90],r14
       mov       [rbp-88],ecx
       lea       rcx,[rbp-90]
       call      qword ptr [7FFC89AE5050]; System.Security.Cryptography.RandomNumberGeneratorImplementation.FillSpan(System.Span`1<Byte>)
       jmp       near ptr M02_L05
M02_L13:
       mov       eax,10000
       xor       edx,edx
       idiv      edi
       mov       r15d,10000
       sub       r15d,edx
       jo        short M02_L18
       test      esi,esi
       je        near ptr M02_L05
M02_L14:
       imul      ecx,esi,2
       jo        short M02_L18
       mov       [rbp-90],r14
       mov       [rbp-88],ecx
       lea       rcx,[rbp-90]
       call      qword ptr [7FFC89AE5050]; System.Security.Cryptography.RandomNumberGeneratorImplementation.FillSpan(System.Span`1<Byte>)
       xor       ecx,ecx
       mov       r8,r14
       mov       r10d,esi
       test      esi,esi
       jle       short M02_L15
       xor       r9d,r9d
       mov       r11d,esi
       jmp       near ptr M02_L08
M02_L15:
       cmp       ecx,esi
       ja        short M02_L16
       mov       eax,ecx
       lea       r14,[r14+rax*2]
       sub       esi,ecx
       jne       short M02_L14
       jmp       near ptr M02_L05
M02_L16:
       call      qword ptr [7FFC89817198]
       int       3
M02_L17:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M02_L18:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 681
```
```assembly
; System.Text.StringBuilder.Append(Char ByRef, Int32)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       test      r8d,r8d
       je        short M03_L01
       mov       rcx,[rbx+8]
       mov       eax,[rbx+18]
       lea       esi,[rax+r8]
       cmp       esi,[rcx+8]
       ja        short M03_L03
       cdqe
       lea       rcx,[rcx+rax*2+10]
       cmp       r8d,2
       jle       short M03_L02
       mov       r8d,r8d
       add       r8,r8
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M03_L00:
       mov       [rbx+18],esi
M03_L01:
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M03_L02:
       movzx     eax,word ptr [rdx]
       mov       [rcx],ax
       cmp       r8d,2
       jne       short M03_L00
       movzx     edx,word ptr [rdx+2]
       mov       [rcx+2],dx
       jmp       short M03_L00
M03_L03:
       mov       rcx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFC8981F1E0]; System.Text.StringBuilder.AppendWithExpansion(Char ByRef, Int32)
; Total bytes of code 102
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
       jbe       short M04_L01
       mov       [r8+rax*2+10],dx
       inc       ecx
       mov       [rbx+18],ecx
M04_L00:
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       ret
M04_L01:
       movzx     edx,dx
       mov       rcx,rbx
       call      qword ptr [7FFC8981F3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       jmp       short M04_L00
; Total bytes of code 60
```
```assembly
; System.Text.StringBuilder.ToString()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       edx,[rbx+1C]
       add       edx,[rbx+18]
       je        short M05_L02
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       rsi,rax
M05_L00:
       mov       r8d,[rbx+18]
       test      r8d,r8d
       jle       short M05_L01
       mov       rdx,[rbx+8]
       mov       ecx,[rbx+1C]
       lea       eax,[r8+rcx]
       cmp       eax,[rsi+8]
       ja        short M05_L03
       cmp       [rdx+8],r8d
       jb        short M05_L03
       movsxd    rcx,ecx
       lea       rcx,[rsi+rcx*2+0C]
       movsxd    r8,r8d
       add       r8,r8
       add       rdx,10
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M05_L01:
       mov       rbx,[rbx+10]
       test      rbx,rbx
       jne       short M05_L00
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M05_L02:
       mov       rax,217B09A0008
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M05_L03:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       ecx,19655
       mov       rdx,7FFC895E4000
       call      qword ptr [7FFC898C7798]
       mov       rbx,rax
       call      qword ptr [7FFC89D95E00]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFC898CDB60]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 201
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M06_L10
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M06_L10
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       ja        short M06_L02
       test      r8b,18
       je        short M06_L01
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rdx,[rax-8]
       mov       [r10-8],rdx
M06_L00:
       vzeroupper
       ret
M06_L01:
       test      r8b,4
       je        near ptr M06_L08
       mov       r8d,[rdx]
       mov       [rcx],r8d
       mov       edx,[rax-4]
       mov       [r10-4],edx
       jmp       short M06_L00
M06_L02:
       cmp       r8,40
       jbe       short M06_L05
       cmp       r8,800
       ja        near ptr M06_L11
       cmp       r8,100
       jae       near ptr M06_L09
M06_L03:
       mov       r9,r8
       shr       r9,6
M06_L04:
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M06_L04
       and       r8,3F
       cmp       r8,10
       jbe       short M06_L06
M06_L05:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        short M06_L07
M06_L06:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
       jmp       near ptr M06_L00
M06_L07:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M06_L06
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M06_L06
M06_L08:
       test      r8,r8
       je        near ptr M06_L00
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        near ptr M06_L00
       movsx     r8,word ptr [rax-2]
       mov       [r10-2],r8w
       jmp       near ptr M06_L00
M06_L09:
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
       jmp       near ptr M06_L03
M06_L10:
       cmp       rcx,rdx
       jne       short M06_L11
       cmp       [rdx],dl
       jmp       near ptr M06_L00
M06_L11:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFC896A66E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 341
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
       call      qword ptr [7FFC82DA37E0]; Precode of System.Text.StringBuilder.ExpandByABlock(Int32)
       mov       rax,[rbx+8]
       cmp       dword ptr [rax+8],0
       jbe       short M07_L00
       mov       [rax+10],si
       inc       dword ptr [rbx+18]
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M07_L00:
       call      qword ptr [7FFC82D88FD8]
       int       3
; Total bytes of code 56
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
       jg        near ptr M08_L05
       cmp       eax,esi
       jl        near ptr M08_L05
       mov       rax,[rbx+8]
       mov       ebp,[rax+8]
       sub       ebp,ecx
       test      ebp,ebp
       jle       short M08_L01
       mov       rax,[rbx+8]
       test      rax,rax
       je        near ptr M08_L06
       mov       edx,[rax+8]
       cmp       edx,ecx
       jb        near ptr M08_L07
       mov       r8d,ecx
       lea       rax,[rax+r8*2+10]
       sub       edx,ecx
M08_L00:
       cmp       ebp,edx
       ja        near ptr M08_L11
       mov       r8d,ebp
       add       r8,r8
       mov       rcx,rax
       mov       rdx,rdi
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rcx,[rbx+8]
       mov       ecx,[rcx+8]
       mov       [rbx+18],ecx
M08_L01:
       sub       esi,ebp
       mov       ecx,[rbx+1C]
       lea       edx,[rsi+rcx]
       mov       eax,[rbx+18]
       add       edx,eax
       cmp       edx,[rbx+20]
       jg        near ptr M08_L08
       cmp       edx,esi
       jl        near ptr M08_L08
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
       jl        near ptr M08_L09
       cmp       eax,400
       jl        short M08_L02
       mov       ecx,eax
       xor       edx,edx
       call      qword ptr [7FFC89C7F270]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       r14,rax
       jmp       short M08_L03
M08_L02:
       movsxd    rdx,eax
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r14,rax
M08_L03:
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
       je        near ptr M08_L10
       lea       rcx,[r8+10]
       mov       r8d,[r8+8]
M08_L04:
       cmp       esi,r8d
       ja        near ptr M08_L11
       mov       r8d,esi
       add       r8,r8
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       [rbx+18],esi
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       pop       r15
       ret
M08_L05:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,19685
       mov       rdx,7FFC895E4000
       call      qword ptr [7FFC898C7798]
       mov       rsi,rax
       call      qword ptr [7FFC89D95EF0]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFC898CDB60]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M08_L06:
       test      ecx,ecx
       jne       short M08_L07
       xor       eax,eax
       xor       edx,edx
       jmp       near ptr M08_L00
M08_L07:
       call      qword ptr [7FFC89817198]
       int       3
M08_L08:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,1969B
       mov       rdx,7FFC895E4000
       call      qword ptr [7FFC898C7798]
       mov       rsi,rax
       call      qword ptr [7FFC89D95F38]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFC898CDB60]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M08_L09:
       mov       rcx,offset MT_System.OutOfMemoryException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC89D95F50]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M08_L10:
       xor       ecx,ecx
       xor       r8d,r8d
       jmp       near ptr M08_L04
M08_L11:
       call      qword ptr [7FFC89AED1E8]
       int       3
; Total bytes of code 621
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
       jl        short M09_L01
       cmp       esi,[rbx+20]
       jg        short M09_L02
       test      esi,esi
       jne       near ptr M09_L03
       cmp       qword ptr [rbx+10],0
       jne       short M09_L03
       xor       ecx,ecx
       mov       [rbx+18],rcx
M09_L00:
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M09_L01:
       mov       ecx,3AD
       mov       rdx,7FFC895E4000
       call      qword ptr [7FFC898C7798]
       mov       rdx,rax
       mov       ecx,esi
       call      qword ptr [7FFC89D954E8]
       int       3
M09_L02:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFC895E4000
       call      qword ptr [7FFC898C7798]
       mov       rsi,rax
       call      qword ptr [7FFC89D95F38]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFC898CDB60]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M09_L03:
       mov       ecx,[rbx+1C]
       add       ecx,[rbx+18]
       mov       r8d,esi
       sub       r8d,ecx
       test      r8d,r8d
       jle       short M09_L04
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFC89D96178]
       jmp       near ptr M09_L00
M09_L04:
       mov       rcx,rbx
       mov       edx,esi
       call      qword ptr [7FFC89D96190]
       mov       rdi,rax
       cmp       rdi,rbx
       je        near ptr M09_L09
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
       jge       short M09_L07
       cmp       ecx,400
       jge       short M09_L05
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       jmp       short M09_L06
M09_L05:
       xor       edx,edx
       call      qword ptr [7FFC89C7F270]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rbp,rax
M09_L06:
       mov       rcx,[rdi+8]
       mov       r8d,[rdi+18]
       mov       rdx,rbp
       call      qword ptr [7FFC89815050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[rbx+8]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M09_L08
M09_L07:
       mov       rdx,[rdi+8]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
M09_L08:
       mov       rdx,[rdi+10]
       lea       rcx,[rbx+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rdi+1C]
       mov       [rbx+1C],ecx
M09_L09:
       sub       esi,[rdi+1C]
       mov       [rbx+18],esi
       jmp       near ptr M09_L00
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
       jne       near ptr M10_L10
       mov       rcx,[rbx+8]
       mov       ecx,[rcx+8]
       add       ecx,[rbx+1C]
       mov       rdx,[rdi+8]
       cmp       ecx,[rdx+0C]
       jg        near ptr M10_L11
       cmp       dword ptr [rbx+20],0
       jl        short M10_L02
       cmp       qword ptr [rbx+10],0
       jne       near ptr M10_L03
       xor       ecx,ecx
       mov       [rbx+18],rcx
M10_L00:
       cmp       qword ptr [rsi+20],0
       jne       near ptr M10_L13
       lea       rcx,[rsi+20]
       test      rcx,rcx
       je        near ptr M10_L12
       mov       rdx,rbx
       xor       r8d,r8d
       call      00007FFCE92D57D0
       test      rax,rax
       jne       near ptr M10_L13
M10_L01:
       mov       eax,1
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M10_L02:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFC895E4000
       call      qword ptr [7FFC898C7798]
       mov       rsi,rax
       call      qword ptr [7FFC89D95F38]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFC898CDB60]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M10_L03:
       mov       ecx,[rbx+1C]
       add       ecx,[rbx+18]
       mov       r8d,ecx
       neg       r8d
       test      r8d,r8d
       jle       short M10_L04
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFC89D96178]
       jmp       near ptr M10_L00
M10_L04:
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFC89D96190]
       mov       rdi,rax
       cmp       rdi,rbx
       je        near ptr M10_L09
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
       jge       short M10_L07
       cmp       ecx,400
       jge       short M10_L05
       movsxd    rdx,ecx
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rbp,rax
       jmp       short M10_L06
M10_L05:
       xor       edx,edx
       call      qword ptr [7FFC89C7F270]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rbp,rax
M10_L06:
       mov       rcx,[rdi+8]
       mov       r8d,[rdi+18]
       mov       rdx,rbp
       call      qword ptr [7FFC89815050]; System.Array.Copy(System.Array, System.Array, Int32)
       lea       rcx,[rbx+8]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M10_L08
M10_L07:
       mov       rdx,[rdi+8]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
M10_L08:
       mov       rdx,[rdi+10]
       lea       rcx,[rbx+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rdi+1C]
       mov       [rbx+1C],ecx
M10_L09:
       mov       ecx,[rdi+1C]
       neg       ecx
       mov       [rbx+18],ecx
       jmp       near ptr M10_L00
M10_L10:
       mov       rdx,rbx
       mov       rcx,[rdi+8]
       call      qword ptr [rdi+18]
       test      eax,eax
       jne       near ptr M10_L00
M10_L11:
       xor       eax,eax
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M10_L12:
       call      qword ptr [7FFC89D95DE8]
       int       3
M10_L13:
       lea       rcx,[rsi+2C]
       mov       edx,1
       lock xadd [rcx],edx
       inc       edx
       cmp       edx,[rsi+28]
       jg        short M10_L14
       mov       rcx,[rsi+18]
       mov       rdx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFC89D15968]
       jmp       near ptr M10_L01
M10_L14:
       add       rsi,2C
       lock dec  dword ptr [rsi]
       jmp       short M10_L11
; Total bytes of code 543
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
; System.Collections.Concurrent.ConcurrentQueue`1[[System.__Canon, System.Private.CoreLib]].TryDequeue(System.__Canon ByRef)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rsi,rcx
       mov       rbx,rdx
       mov       rdi,[rsi+18]
       mov       rcx,rdi
       mov       rdx,rbx
       cmp       [rcx],ecx
       call      qword ptr [7FFC82DAEA60]
       test      eax,eax
       jne       short M12_L01
       cmp       qword ptr [rdi+10],0
       je        short M12_L00
       mov       rcx,rsi
       mov       rdx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       jmp       qword ptr [rax]
M12_L00:
       xor       eax,eax
       mov       [rbx],rax
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M12_L01:
       mov       eax,1
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 91
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateTimeOnly()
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
       xor       eax,eax
       mov       [rbp-48],rax
       mov       rax,0E6A6BC6187DA
       mov       [rbp-40],rax
       mov       rbx,rcx
       lea       rcx,[rbp-98]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rdx,rsp
       mov       [rbp-80],rdx
       mov       rdx,rbp
       mov       [rbp-70],rdx
       mov       [rbp-0A8],rbx
       lea       rdi,[rbp-48]
       mov       [rbp-0A0],rdi
       mov       [rbp-58],rdi
       mov       rdx,rdi
       xor       ecx,ecx
       mov       r8d,8
       mov       r9d,2
       mov       rax,7FFC89AF32E8
       mov       [rbp-88],rax
       lea       rax,[M00_L00]
       mov       [rbp-78],rax
       lea       rax,[rbp-98]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFD83793670
       call      rax
M00_L00:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M00_L01
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M00_L01:
       mov       rdx,[rbp-90]
       mov       [rsi+8],rdx
       mov       ecx,eax
       test      ecx,ecx
       jne       near ptr M00_L04
       xor       eax,eax
       mov       [rbp-58],rax
       mov       rdi,[rbp-0A0]
       mov       rcx,[rdi]
       test      rcx,rcx
       jge       short M00_L02
       neg       rcx
       js        near ptr M00_L05
M00_L02:
       mov       rdx,0A2E3FF1DE20581E3
       mov       rax,rdx
       imul      rcx
       add       rdx,rcx
       mov       rax,rdx
       shr       rax,3F
       sar       rdx,27
       add       rax,rdx
       mov       rdx,0C92A69C000
       imul      rax,rdx
       sub       rcx,rax
       mov       rdx,0A2E3FF1DE20581E3
       mov       rax,rdx
       imul      rcx
       add       rdx,rcx
       mov       rax,rdx
       shr       rax,3F
       sar       rdx,27
       add       rdx,rax
       mov       rax,0C92A69C000
       imul      rdx,rax
       sub       rcx,rdx
       add       rcx,rax
       mov       rdx,0A2E3FF1DE20581E3
       mulx      rax,rax,rcx
       shr       rax,27
       mov       rdx,0C92A69C000
       imul      rax,rdx
       sub       rcx,rax
       mov       [rbp-60],rcx
       mov       rbx,[rbp-0A8]
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rbp-60]
       call      qword ptr [7FFC89D1ED60]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.TimeOnly, System.Private.CoreLib]](System.TimeOnly ByRef)
       mov       r8,0E6A6BC6187DA
       cmp       [rbp-40],r8
       je        short M00_L03
       call      CORINFO_HELP_FAIL_FAST
M00_L03:
       nop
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
M00_L04:
       call      qword ptr [7FFC89D95020]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M00_L05:
       call      qword ptr [7FFC89D95B00]
       int       3
; Total bytes of code 479
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.TimeOnly, System.Private.CoreLib]](System.TimeOnly ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateTimeSpan()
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
       xor       eax,eax
       mov       [rbp-48],rax
       mov       rax,8565FE12FA8
       mov       [rbp-40],rax
       mov       rbx,rcx
       lea       rcx,[rbp-98]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rdx,rsp
       mov       [rbp-80],rdx
       mov       rdx,rbp
       mov       [rbp-70],rdx
       mov       [rbp-0A8],rbx
       lea       rdi,[rbp-48]
       mov       [rbp-0A0],rdi
       mov       [rbp-58],rdi
       mov       rdx,rdi
       xor       ecx,ecx
       mov       r8d,8
       mov       r9d,2
       mov       rax,7FFC89AF32E8
       mov       [rbp-88],rax
       lea       rax,[M00_L00]
       mov       [rbp-78],rax
       lea       rax,[rbp-98]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFD83793670
       call      rax
M00_L00:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M00_L01
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M00_L01:
       mov       rcx,[rbp-90]
       mov       [rsi+8],rcx
       test      eax,eax
       jne       near ptr M00_L04
       xor       eax,eax
       mov       [rbp-58],rax
       mov       rdi,[rbp-0A0]
       mov       rbx,[rdi]
       test      rbx,rbx
       jge       short M00_L02
       neg       rbx
       js        near ptr M00_L05
M00_L02:
       mov       rdx,391F8F7898343B17
       mov       rax,rdx
       imul      rbx
       mov       rcx,rdx
       shr       rcx,3F
       sar       rdx,2E
       add       rcx,rdx
       mov       rax,11ED178C6C001
       imul      rcx,rax
       sub       rbx,rcx
       mov       [rbp-60],rbx
       mov       rbx,[rbp-0A8]
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rbp-60]
       call      qword ptr [7FFC89D0E7F0]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.TimeSpan, System.Private.CoreLib]](System.TimeSpan ByRef)
       mov       r8,8565FE12FA8
       cmp       [rbp-40],r8
       je        short M00_L03
       call      CORINFO_HELP_FAIL_FAST
M00_L03:
       nop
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
M00_L04:
       mov       ecx,eax
       call      qword ptr [7FFC89D94FF0]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M00_L05:
       call      qword ptr [7FFC89D959B0]
       int       3
; Total bytes of code 387
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.TimeSpan, System.Private.CoreLib]](System.TimeSpan ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateUrl()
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
       vmovdqu   ymmword ptr [rbp-0A0],ymm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       xor       eax,eax
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       lea       rcx,[rbp-90]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rcx,rsp
       mov       [rbp-78],rcx
       mov       rcx,rbp
       mov       [rbp-68],rcx
       mov       byte ptr [rbp-40],1
       mov       dword ptr [rbp-3C],1
       mov       byte ptr [rbp-40],1
       mov       dword ptr [rbp-3C],1
       mov       ecx,1
       mov       edx,19
       call      qword ptr [7FFC89D14690]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       mov       edi,eax
       mov       byte ptr [rbp-48],1
       mov       dword ptr [rbp-44],1
       test      edi,edi
       setg      cl
       movzx     ecx,cl
       test      ecx,ecx
       je        near ptr M00_L12
M00_L00:
       mov       rcx,20358401390
       mov       r14,[rcx]
       test      r14,r14
       je        near ptr M00_L15
M00_L01:
       test      edi,edi
       jle       near ptr M00_L16
       movsxd    rdx,edi
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       r15,rax
       mov       [rbp-0A8],r15
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       [rbp-0B0],r13
       mov       rdx,offset DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateWord>b__83_0(System.Span`1<Char>, System.ValueTuple`2<Char,Char>)
       cmp       [r14+18],rdx
       jne       near ptr M00_L19
       imul      r8d,edi,2
       jo        near ptr M00_L25
       test      r8d,r8d
       jle       short M00_L04
       mov       rdx,r13
       mov       [rbp-50],rdx
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89AF32E8
       mov       [rbp-80],rax
       lea       rax,[M00_L02]
       mov       [rbp-70],rax
       lea       rax,[rbp-90]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFD83793670
       call      rax
M00_L02:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M00_L03
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M00_L03:
       mov       rcx,[rbp-88]
       mov       [rsi+8],rcx
       test      eax,eax
       jne       near ptr M00_L18
       xor       eax,eax
       mov       [rbp-50],rax
       mov       r13,[rbp-0B0]
M00_L04:
       xor       ecx,ecx
       mov       [rbp-50],rcx
       xor       r14d,r14d
M00_L05:
       lea       rsi,[r14+r13]
       movzx     eax,word ptr [rsi]
       cmp       eax,0FFF0
       jge       near ptr M00_L11
       mov       ecx,eax
       imul      rcx,4EC4EC4F
       shr       rcx,23
       imul      ecx,1A
       sub       eax,ecx
M00_L06:
       add       eax,61
       jo        near ptr M00_L25
       cmp       eax,0FFFF
       ja        near ptr M00_L25
       mov       edx,eax
       mov       [rsi],dx
       add       r14,2
       dec       edi
       jne       short M00_L05
M00_L07:
       mov       r15,[rbp-0A8]
M00_L08:
       mov       rcx,203584012F8
       mov       rcx,[rcx]
       cmp       qword ptr [rcx+8],0
       jne       near ptr M00_L20
       mov       rsi,[rcx+18]
M00_L09:
       mov       edx,[rsi+8]
       mov       ecx,1
       test      edx,edx
       cmovle    edx,ecx
       xor       ecx,ecx
       call      qword ptr [7FFC89D14690]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       cmp       eax,[rsi+8]
       jae       near ptr M00_L24
       mov       r9d,eax
       mov       r9,[rsi+r9*8+10]
       mov       rdx,r15
       mov       rcx,243ED5F16E0
       mov       r8,243ED5E0658
       call      qword ptr [7FFC89A34090]; System.String.Concat(System.String, System.String, System.String, System.String)
       mov       rsi,rax
       mov       rcx,243ED5F16B8
       call      qword ptr [7FFC898CE5E0]; System.String.IsNullOrEmpty(System.String)
       test      eax,eax
       jne       near ptr M00_L21
       mov       rcx,rsi
       call      qword ptr [7FFC898CE5E0]; System.String.IsNullOrEmpty(System.String)
       test      eax,eax
       jne       near ptr M00_L22
       mov       ecx,[rsi+8]
       add       ecx,8
       js        near ptr M00_L23
       movsxd    rcx,ecx
       call      qword ptr [7FFC896A6670]; System.String.FastAllocateString(IntPtr)
       mov       rdi,rax
       mov       rcx,rdi
       xor       edx,edx
       mov       r8,243ED5F16B8
       call      qword ptr [7FFC89D97318]; System.String.CopyStringContent(System.String, Int32, System.String)
       mov       rcx,rdi
       mov       r8,rsi
       mov       edx,8
       call      qword ptr [7FFC89D97318]; System.String.CopyStringContent(System.String, Int32, System.String)
M00_L10:
       call      qword ptr [7FFC89D1EDD8]; DotNetTips.Spargine.Tester.RandomData.GenerateRelativeUrl()
       mov       rdx,rax
       mov       rcx,rdi
       call      qword ptr [7FFC896A7840]; System.String.Concat(System.String, System.String)
       mov       [rbp-58],rax
       mov       rbx,[rbp+10]
       mov       rcx,[rbx+90]
       lea       r8,[rbp-58]
       mov       rdx,7FFC89D85B68
       cmp       [rcx],ecx
       call      qword ptr [7FFC89D1EE38]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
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
M00_L11:
       mov       ecx,1A
       call      qword ptr [7FFC89D14EE8]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32)
       jmp       near ptr M00_L06
M00_L12:
       movzx     ecx,byte ptr [rbp-48]
       test      cl,cl
       je        short M00_L13
       lea       rcx,[rbp-48]
       call      qword ptr [7FFC89C7FFA8]
       mov       edi,eax
       jmp       near ptr M00_L00
M00_L13:
       call      qword ptr [7FFC89C7FFC0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L14
       call      qword ptr [7FFC89D97060]
       mov       rbx,rax
M00_L14:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,243ED5E2288
       call      qword ptr [7FFC898CDB60]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L15:
       mov       rcx,offset MT_System.Buffers.SpanAction<System.Char, System.ValueTuple<System.Char, System.Char>>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rdx,20358401378
       mov       rdx,[rdx]
       mov       rcx,r14
       mov       r8,offset DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateWord>b__83_0(System.Span`1<Char>, System.ValueTuple`2<Char,Char>)
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,20358401390
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L01
M00_L16:
       test      edi,edi
       jne       short M00_L17
       mov       r15,243ED5E0008
       jmp       near ptr M00_L08
M00_L17:
       mov       ecx,28
       call      qword ptr [7FFC898C78D0]
       int       3
M00_L18:
       mov       ecx,eax
       call      qword ptr [7FFC89D95758]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M00_L19:
       mov       [rbp-0A0],r13
       mov       [rbp-98],edi
       lea       rdx,[rbp-0A0]
       mov       r8d,7A0061
       mov       rcx,[r14+8]
       call      qword ptr [r14+18]
       jmp       near ptr M00_L07
M00_L20:
       call      qword ptr [7FFC89A341B0]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       mov       rsi,rax
       jmp       near ptr M00_L09
M00_L21:
       mov       rcx,rsi
       call      qword ptr [7FFC898CE5E0]; System.String.IsNullOrEmpty(System.String)
       mov       rcx,243ED5E0008
       test      eax,eax
       mov       rdi,rcx
       cmove     rdi,rsi
       jmp       near ptr M00_L10
M00_L22:
       mov       rdi,243ED5F16B8
       jmp       near ptr M00_L10
M00_L23:
       call      qword ptr [7FFC89D95E60]
       int       3
M00_L24:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L25:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1099
```
```assembly
; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-48],rax
       mov       ebx,ecx
       mov       esi,edx
       lea       rcx,[rbp-80]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rdx,rsp
       mov       [rbp-68],rdx
       mov       rdx,rbp
       mov       [rbp-58],rdx
       cmp       ebx,esi
       jge       near ptr M01_L04
       sub       esi,ebx
       dec       esi
       je        near ptr M01_L05
       mov       r14d,esi
       shr       r14d,1
       or        r14d,esi
       mov       edx,r14d
       shr       edx,2
       or        r14d,edx
       mov       edx,r14d
       shr       edx,4
       or        r14d,edx
       mov       edx,r14d
       shr       edx,8
       or        r14d,edx
       mov       edx,r14d
       shr       edx,10
       or        r14d,edx
       xor       edx,edx
       mov       [rbp-3C],edx
M01_L00:
       lea       rdx,[rbp-3C]
       mov       [rbp-48],rdx
       lea       rdx,[rbp-3C]
       mov       r8d,4
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89AF32E8
       mov       [rbp-70],rax
       lea       rax,[M01_L01]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFD83793670
       call      rax
M01_L01:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M01_L02
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M01_L02:
       mov       rcx,[rbp-78]
       mov       [rdi+8],rcx
       test      eax,eax
       jne       short M01_L06
       xor       eax,eax
       mov       [rbp-48],rax
       mov       [rbp-48],rax
       mov       eax,r14d
       and       eax,[rbp-3C]
       cmp       eax,esi
       ja        short M01_L00
       add       eax,ebx
M01_L03:
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L04:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFC89D961F0]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC89A34498]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M01_L05:
       mov       eax,ebx
       jmp       short M01_L03
M01_L06:
       mov       ecx,eax
       call      qword ptr [7FFC89D95758]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 342
```
```assembly
; DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateWord>b__83_0(System.Span`1<Char>, System.ValueTuple`2<Char,Char>)
; 			FillWordChars(destination, bounds.minCharacter, bounds.maxCharacter));
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,88
       vzeroupper
       lea       rbp,[rsp+0C0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-90],ymm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       mov       [rbp+20],r8d
       mov       rsi,rdx
       mov       ebx,r8d
       movzx     ebx,bx
       lea       rcx,[rbp-80]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rdx,rsp
       mov       [rbp-68],rdx
       mov       rdx,rbp
       mov       [rbp-58],rdx
       mov       r14,[rsi]
       mov       esi,[rsi+8]
       movzx     r8d,word ptr [rbp+22]
       cmp       ebx,r8d
       je        near ptr M02_L10
       cmp       ebx,61
       jne       near ptr M02_L12
       cmp       r8d,7A
       jne       near ptr M02_L12
       imul      r8d,esi,2
       jo        near ptr M02_L18
       test      r8d,r8d
       jle       short M02_L02
       mov       [rbp-98],r14
       mov       rdx,r14
       mov       [rbp-48],rdx
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89AF32E8
       mov       [rbp-70],rax
       lea       rax,[M02_L00]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFD83793670
       call      rax
M02_L00:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M02_L01
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M02_L01:
       mov       rcx,[rbp-78]
       mov       [rdi+8],rcx
       test      eax,eax
       jne       near ptr M02_L11
       xor       eax,eax
       mov       [rbp-48],rax
       mov       r14,[rbp-98]
M02_L02:
       xor       ecx,ecx
       mov       [rbp-48],rcx
       test      esi,esi
       jle       short M02_L05
       xor       ebx,ebx
M02_L03:
       lea       rdi,[r14+rbx]
       movzx     eax,word ptr [rdi]
       cmp       eax,0FFF0
       jge       short M02_L06
       mov       ecx,eax
       imul      rcx,4EC4EC4F
       shr       rcx,23
       imul      ecx,1A
       sub       eax,ecx
M02_L04:
       add       eax,61
       jo        near ptr M02_L18
       cmp       eax,0FFFF
       ja        near ptr M02_L18
       mov       [rdi],ax
       add       rbx,2
       dec       esi
       jne       short M02_L03
M02_L05:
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
M02_L06:
       mov       ecx,1A
       call      qword ptr [7FFC89D14EE8]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32)
       jmp       short M02_L04
M02_L07:
       mov       edx,ecx
       add       edx,1
       jo        near ptr M02_L18
       mov       [rbp-3C],edx
       cmp       ecx,r10d
       jae       near ptr M02_L17
       mov       ecx,ecx
       cdq
       idiv      edi
       add       edx,ebx
       jo        near ptr M02_L18
       cmp       edx,0FFFF
       ja        near ptr M02_L18
       mov       eax,edx
       mov       [r8+rcx*2],ax
       mov       ecx,[rbp-3C]
M02_L08:
       add       r9,2
       dec       r11d
       je        near ptr M02_L15
M02_L09:
       movzx     eax,word ptr [r14+r9]
       cmp       eax,r15d
       jge       short M02_L08
       jmp       short M02_L07
M02_L10:
       mov       edx,esi
       mov       rcx,r14
       call      qword ptr [7FFC89AEC1B0]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       jmp       near ptr M02_L05
M02_L11:
       mov       ecx,eax
       call      qword ptr [7FFC89D95758]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M02_L12:
       sub       r8d,ebx
       jo        near ptr M02_L18
       mov       edi,r8d
       add       edi,1
       jo        near ptr M02_L18
       cmp       edi,10000
       jne       short M02_L13
       imul      ecx,esi,2
       jo        near ptr M02_L18
       mov       [rbp-90],r14
       mov       [rbp-88],ecx
       lea       rcx,[rbp-90]
       call      qword ptr [7FFC89AE5050]; System.Security.Cryptography.RandomNumberGeneratorImplementation.FillSpan(System.Span`1<Byte>)
       jmp       near ptr M02_L05
M02_L13:
       mov       eax,10000
       xor       edx,edx
       idiv      edi
       mov       r15d,10000
       sub       r15d,edx
       jo        short M02_L18
       test      esi,esi
       je        near ptr M02_L05
M02_L14:
       imul      ecx,esi,2
       jo        short M02_L18
       mov       [rbp-90],r14
       mov       [rbp-88],ecx
       lea       rcx,[rbp-90]
       call      qword ptr [7FFC89AE5050]; System.Security.Cryptography.RandomNumberGeneratorImplementation.FillSpan(System.Span`1<Byte>)
       xor       ecx,ecx
       mov       r8,r14
       mov       r10d,esi
       test      esi,esi
       jle       short M02_L15
       xor       r9d,r9d
       mov       r11d,esi
       jmp       near ptr M02_L09
M02_L15:
       cmp       ecx,esi
       ja        short M02_L16
       mov       eax,ecx
       lea       r14,[r14+rax*2]
       sub       esi,ecx
       jne       short M02_L14
       jmp       near ptr M02_L05
M02_L16:
       call      qword ptr [7FFC89817198]
       int       3
M02_L17:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M02_L18:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 677
```
```assembly
; System.String.Concat(System.String, System.String, System.String, System.String)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,38
       mov       rbx,rcx
       mov       rsi,rdx
       mov       rbp,r8
       mov       rdi,r9
       test      rbx,rbx
       je        near ptr M03_L03
       mov       r14d,[rbx+8]
       test      r14d,r14d
       je        near ptr M03_L03
       test      rsi,rsi
       je        near ptr M03_L02
       mov       r15d,[rsi+8]
       test      r15d,r15d
       je        near ptr M03_L02
       test      rbp,rbp
       je        near ptr M03_L01
       mov       r13d,[rbp+8]
       test      r13d,r13d
       je        near ptr M03_L01
       test      rdi,rdi
       je        near ptr M03_L00
       cmp       dword ptr [rdi+8],0
       je        near ptr M03_L00
       mov       r12d,r14d
       mov       edx,r15d
       add       rdx,r12
       mov       ecx,r13d
       add       rdx,rcx
       mov       ecx,[rdi+8]
       add       rdx,rcx
       cmp       rdx,7FFFFFFF
       jg        near ptr M03_L04
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       [rsp+30],rax
       cmp       [rax],al
       lea       r10,[rax+0C]
       mov       [rsp+28],r10
       mov       rcx,r10
       mov       r8d,r14d
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rbx,[rsp+28]
       lea       rcx,[rbx+r12*2]
       mov       r8d,r15d
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       add       r14d,r15d
       movsxd    rcx,r14d
       lea       rcx,[rbx+rcx*2]
       mov       r8d,r13d
       add       r8,r8
       lea       rdx,[rbp+0C]
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       add       r14d,r13d
       movsxd    rcx,r14d
       lea       rcx,[rbx+rcx*2]
       mov       r8d,[rdi+8]
       add       r8,r8
       lea       rdx,[rdi+0C]
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rsi,[rsp+30]
       mov       rax,rsi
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
M03_L00:
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rbp
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC896A7828]; System.String.Concat(System.String, System.String, System.String)
M03_L01:
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8,rdi
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC896A7828]; System.String.Concat(System.String, System.String, System.String)
M03_L02:
       mov       rcx,rbx
       mov       rdx,rbp
       mov       r8,rdi
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC896A7828]; System.String.Concat(System.String, System.String, System.String)
M03_L03:
       mov       rcx,rsi
       mov       rdx,rbp
       mov       r8,rdi
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       jmp       qword ptr [7FFC896A7828]; System.String.Concat(System.String, System.String, System.String)
M03_L04:
       call      qword ptr [7FFC89D95E60]
       int       3
; Total bytes of code 434
```
```assembly
; System.String.IsNullOrEmpty(System.String)
       test      rcx,rcx
       je        short M04_L00
       cmp       dword ptr [rcx+8],0
       sete      al
       movzx     eax,al
       ret
M04_L00:
       mov       eax,1
       ret
; Total bytes of code 22
```
```assembly
; System.String.FastAllocateString(IntPtr)
       mov       rdx,rcx
       mov       rcx,offset MT_System.String
       jmp       near ptr 00007FFCE9334D30
; Total bytes of code 18
```
```assembly
; System.String.CopyStringContent(System.String, Int32, System.String)
       sub       rsp,28
       cmp       [rcx],cl
       movsxd    rdx,edx
       lea       rcx,[rcx+rdx*2+0C]
       lea       rdx,[r8+0C]
       mov       r8d,[r8+8]
       add       r8,r8
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       nop
       add       rsp,28
       ret
; Total bytes of code 37
```
```assembly
; DotNetTips.Spargine.Tester.RandomData.GenerateRelativeUrl()
; 		var sb = _stringBuilderPool.Get();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			var segmentCount = Random.Shared.Next(1, 10);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			for (var segmentIndex = 0; segmentIndex < segmentCount; segmentIndex++)
; 			     ^^^^^^^^^^^^^^^^^^^^
; 				var segmentLength = Random.Shared.Next(1, 26);
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				_ = sb.Append('/');
; 				^^^^^^^^^^^^^^^^^^^
; 				for (var charIndex = 0; charIndex < segmentLength; charIndex++)
; 				     ^^^^^^^^^^^^^^^^^
; 					_ = sb.Append((char)('a' + Random.Shared.Next(26)));
; 					^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			_ = sb.Append('/');
; 			^^^^^^^^^^^^^^^^^^^
; 			return sb.ToString();
; 			^^^^^^^^^^^^^^^^^^^^^
; 	}
; 	^
; 			_stringBuilderPool.Return(sb.Clear());
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		}
; 		^
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,40
       lea       rbp,[rsp+70]
       xor       eax,eax
       mov       [rbp-48],rax
       mov       [rbp-38],rax
       mov       rcx,20358401340
       mov       rbx,[rcx]
       mov       rcx,[rbx+20]
       mov       [rbp-38],rcx
       cmp       qword ptr [rbp-38],0
       je        near ptr M07_L30
       lea       rcx,[rbx+20]
       mov       r8,[rbp-38]
       test      rcx,rcx
       je        near ptr M07_L29
       xor       edx,edx
       call      00007FFCE92D57D0
       cmp       rax,[rbp-38]
       jne       near ptr M07_L30
M07_L00:
       mov       rdx,[rbp-38]
M07_L01:
       xor       ecx,ecx
       mov       [rbp-38],rcx
       mov       [rbp-40],rdx
       mov       rcx,gs:[58]
       mov       rcx,[rcx+30]
       cmp       dword ptr [rcx+238],8
       jle       near ptr M07_L17
       mov       rcx,[rcx+240]
       mov       rbx,[rcx+40]
       test      rbx,rbx
       je        near ptr M07_L17
M07_L02:
       mov       rax,[rbx+10]
       test      rax,rax
       jne       short M07_L03
       call      qword ptr [7FFC89D144F8]; System.Random+ThreadSafeRandom.Create()
M07_L03:
       mov       rcx,[rax+8]
       mov       rdx,[rax+10]
       mov       r8,[rax+18]
       mov       r10,[rax+20]
       mov       r9,rdx
       shl       r9,11
       xor       r8,rcx
       xor       r10,rdx
       lea       r11,[rdx+rdx*4]
       rol       r11,7
       lea       r11,[r11+r11*8]
       xor       rdx,r8
       xor       rcx,r10
       xor       r8,r9
       rol       r10,2D
       mov       [rax+8],rcx
       mov       [rax+10],rdx
       mov       [rax+18],r8
       mov       [rax+20],r10
       shr       r11,20
       mov       ecx,r11d
       lea       rsi,[rcx+rcx*8]
       mov       ecx,esi
       cmp       ecx,9
       jb        near ptr M07_L18
M07_L04:
       shr       rsi,20
       inc       esi
       xor       edi,edi
       cmp       edi,esi
       jl        near ptr M07_L13
M07_L05:
       mov       rdx,[rbp-40]
       mov       ecx,[rdx+18]
       mov       eax,ecx
       mov       r8,[rdx+8]
       cmp       [r8+8],eax
       jbe       near ptr M07_L27
       mov       word ptr [r8+rax*2+10],2F
       inc       ecx
       mov       [rdx+18],ecx
M07_L06:
       mov       rcx,rdx
       call      qword ptr [7FFC89892200]; System.Text.StringBuilder.ToString()
       mov       [rbp-48],rax
       jmp       near ptr M07_L28
M07_L07:
       call      qword ptr [7FFC89D144F8]; System.Random+ThreadSafeRandom.Create()
       mov       rdx,[rbp-40]
M07_L08:
       mov       rcx,[rax+8]
       mov       r8,[rax+10]
       mov       r10,[rax+18]
       mov       r9,[rax+20]
       mov       r11,r8
       shl       r11,11
       xor       r10,rcx
       xor       r9,r8
       lea       r13,[r8+r8*4]
       rol       r13,7
       lea       r13,[r13+r13*8]
       xor       r8,r10
       xor       rcx,r9
       xor       r10,r11
       rol       r9,2D
       mov       [rax+8],rcx
       mov       [rax+10],r8
       mov       [rax+18],r10
       mov       [rax+20],r9
       shr       r13,20
       mov       ecx,r13d
       imul      rcx,1A
       mov       r8d,ecx
       cmp       r8d,1A
       jb        near ptr M07_L23
M07_L09:
       shr       rcx,20
       add       ecx,61
       jo        near ptr M07_L24
       cmp       ecx,0FFFF
       ja        near ptr M07_L24
       mov       eax,ecx
       mov       ecx,[rdx+18]
       mov       r8d,ecx
       mov       r10,[rdx+8]
       mov       r9d,[r10+8]
       cmp       r9d,r8d
       jbe       near ptr M07_L26
       mov       [r10+r8*2+10],ax
       inc       ecx
       mov       [rdx+18],ecx
M07_L10:
       add       r15d,1
       jo        near ptr M07_L24
       cmp       r15d,r14d
       jge       short M07_L12
M07_L11:
       mov       rax,[rbx+10]
       test      rax,rax
       jne       near ptr M07_L08
       jmp       near ptr M07_L07
M07_L12:
       add       edi,1
       jo        near ptr M07_L24
       cmp       edi,esi
       jge       near ptr M07_L05
M07_L13:
       mov       rax,[rbx+10]
       test      rax,rax
       jne       short M07_L14
       call      qword ptr [7FFC89D144F8]; System.Random+ThreadSafeRandom.Create()
M07_L14:
       mov       rcx,[rax+8]
       mov       rdx,[rax+10]
       mov       r8,[rax+18]
       mov       r10,[rax+20]
       mov       r9,rdx
       shl       r9,11
       xor       r8,rcx
       xor       r10,rdx
       lea       r11,[rdx+rdx*4]
       rol       r11,7
       lea       r11,[r11+r11*8]
       xor       rdx,r8
       xor       rcx,r10
       xor       r8,r9
       rol       r10,2D
       mov       [rax+8],rcx
       mov       [rax+10],rdx
       mov       [rax+18],r8
       mov       [rax+20],r10
       shr       r11,20
       mov       ecx,r11d
       imul      r14,rcx,19
       mov       ecx,r14d
       cmp       ecx,19
       jb        near ptr M07_L20
M07_L15:
       shr       r14,20
       inc       r14d
       mov       rdx,[rbp-40]
       mov       ecx,[rdx+18]
       mov       eax,ecx
       mov       r8,[rdx+8]
       mov       r10d,[r8+8]
       cmp       r10d,eax
       jbe       near ptr M07_L22
       mov       word ptr [r8+rax*2+10],2F
       inc       ecx
       mov       [rdx+18],ecx
M07_L16:
       xor       r15d,r15d
       cmp       r15d,r14d
       jl        near ptr M07_L11
       jmp       near ptr M07_L12
M07_L17:
       mov       ecx,8
       call      qword ptr [7FFC89D95890]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       mov       rbx,rax
       jmp       near ptr M07_L02
M07_L18:
       cmp       ecx,4
       jae       near ptr M07_L04
M07_L19:
       mov       rcx,[rax+8]
       mov       rdx,[rax+10]
       mov       r8,[rax+18]
       mov       r10,[rax+20]
       mov       r9,rdx
       shl       r9,11
       xor       r8,rcx
       xor       r10,rdx
       lea       r11,[rdx+rdx*4]
       rol       r11,7
       lea       r11,[r11+r11*8]
       xor       rdx,r8
       xor       rcx,r10
       xor       r8,r9
       rol       r10,2D
       mov       [rax+8],rcx
       mov       [rax+10],rdx
       mov       [rax+18],r8
       mov       [rax+20],r10
       shr       r11,20
       mov       ecx,r11d
       lea       rsi,[rcx+rcx*8]
       mov       ecx,esi
       cmp       ecx,4
       jb        short M07_L19
       jmp       near ptr M07_L04
M07_L20:
       cmp       ecx,15
       jae       near ptr M07_L15
M07_L21:
       mov       rcx,[rax+8]
       mov       rdx,[rax+10]
       mov       r8,[rax+18]
       mov       r10,[rax+20]
       mov       r9,rdx
       shl       r9,11
       xor       r8,rcx
       xor       r10,rdx
       lea       r11,[rdx+rdx*4]
       rol       r11,7
       lea       r11,[r11+r11*8]
       xor       rdx,r8
       xor       rcx,r10
       xor       r8,r9
       rol       r10,2D
       mov       [rax+8],rcx
       mov       [rax+10],rdx
       mov       [rax+18],r8
       mov       [rax+20],r10
       shr       r11,20
       mov       ecx,r11d
       imul      r14,rcx,19
       mov       ecx,r14d
       cmp       ecx,15
       jb        short M07_L21
       jmp       near ptr M07_L15
M07_L22:
       mov       rcx,rdx
       mov       edx,2F
       call      qword ptr [7FFC8981F3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       mov       rdx,[rbp-40]
       jmp       near ptr M07_L16
M07_L23:
       cmp       r8d,16
       jb        short M07_L25
       jmp       near ptr M07_L09
M07_L24:
       call      CORINFO_HELP_OVERFLOW
       int       3
M07_L25:
       mov       rcx,[rax+8]
       mov       r8,[rax+10]
       mov       r10,[rax+18]
       mov       r9,[rax+20]
       mov       r11,r8
       shl       r11,11
       xor       r10,rcx
       xor       r9,r8
       lea       r13,[r8+r8*4]
       rol       r13,7
       lea       r13,[r13+r13*8]
       xor       r8,r10
       xor       rcx,r9
       xor       r10,r11
       rol       r9,2D
       mov       [rax+8],rcx
       mov       [rax+10],r8
       mov       [rax+18],r10
       mov       [rax+20],r9
       shr       r13,20
       mov       ecx,r13d
       imul      rcx,1A
       mov       r8d,ecx
       jmp       short M07_L23
M07_L26:
       mov       rcx,rdx
       mov       edx,eax
       call      qword ptr [7FFC8981F3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       mov       rdx,[rbp-40]
       jmp       near ptr M07_L10
M07_L27:
       mov       rcx,rdx
       mov       edx,2F
       call      qword ptr [7FFC8981F3A8]; System.Text.StringBuilder.AppendWithExpansion(Char)
       mov       rdx,[rbp-40]
       jmp       near ptr M07_L06
M07_L28:
       call      M07_L32
       nop
       mov       rax,[rbp-48]
       add       rsp,40
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M07_L29:
       call      qword ptr [7FFC89D95E48]
       int       3
M07_L30:
       mov       rcx,[rbx+18]
       lea       rdx,[rbp-38]
       cmp       [rcx],ecx
       call      qword ptr [7FFC89D157A0]; System.Collections.Concurrent.ConcurrentQueue`1[[System.__Canon, System.Private.CoreLib]].TryDequeue(System.__Canon ByRef)
       test      eax,eax
       je        short M07_L31
       add       rbx,2C
       lock dec  dword ptr [rbx]
       jmp       near ptr M07_L00
M07_L31:
       mov       rax,[rbx+8]
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       rdx,rax
       jmp       near ptr M07_L01
M07_L32:
       sub       rsp,28
       mov       rcx,[rbp-40]
       cmp       dword ptr [rcx+20],0
       jge       short M07_L33
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFC895E4000
       call      qword ptr [7FFC898C7798]
       mov       rsi,rax
       call      qword ptr [7FFC89D95F08]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFC898CDB60]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M07_L33:
       cmp       qword ptr [rcx+10],0
       jne       short M07_L34
       xor       eax,eax
       mov       [rcx+18],rax
       jmp       near ptr M07_L44
M07_L34:
       mov       eax,[rcx+1C]
       add       eax,[rcx+18]
       mov       ebx,eax
       neg       ebx
       test      ebx,ebx
       jle       short M07_L36
       mov       rdx,[rcx+8]
       mov       r8d,[rcx+18]
       mov       eax,r8d
       mov       r10d,ebx
       add       rax,r10
       mov       r10d,[rdx+8]
       cmp       rax,r10
       ja        short M07_L35
       mov       r8d,r8d
       lea       r8,[rdx+r8*2+10]
       mov       edx,ebx
       mov       rcx,r8
       xor       r8d,r8d
       call      qword ptr [7FFC89AEC1B0]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       mov       rcx,[rbp-40]
       add       [rcx+18],ebx
       jmp       near ptr M07_L44
M07_L35:
       mov       rcx,[rbp-40]
       mov       r8d,ebx
       xor       edx,edx
       call      qword ptr [7FFC89D972E8]
       mov       rcx,[rbp-40]
       jmp       near ptr M07_L44
M07_L36:
       mov       rbx,rcx
       cmp       dword ptr [rcx+1C],0
       jle       short M07_L38
M07_L37:
       mov       rbx,[rbx+10]
       cmp       dword ptr [rbx+1C],0
       jg        short M07_L37
M07_L38:
       cmp       rbx,rcx
       je        near ptr M07_L43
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
       jge       short M07_L41
       cmp       r8d,400
       jge       short M07_L39
       movsxd    rdx,r8d
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rsi,rax
       jmp       short M07_L40
M07_L39:
       mov       ecx,r8d
       xor       edx,edx
       call      qword ptr [7FFC89C7F270]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rsi,rax
M07_L40:
       mov       rcx,[rbx+8]
       mov       r8d,[rbx+18]
       mov       rdx,rsi
       call      qword ptr [7FFC89815050]; System.Array.Copy(System.Array, System.Array, Int32)
       mov       rcx,[rbp-40]
       lea       rcx,[rcx+8]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M07_L42
M07_L41:
       lea       rcx,[rcx+8]
       call      CORINFO_HELP_ASSIGN_REF
M07_L42:
       mov       rdx,[rbx+10]
       mov       rcx,[rbp-40]
       lea       rcx,[rcx+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       edx,[rbx+1C]
       mov       rcx,[rbp-40]
       mov       [rcx+1C],edx
M07_L43:
       mov       edx,[rbx+1C]
       neg       edx
       mov       [rcx+18],edx
M07_L44:
       mov       rax,20358401340
       mov       rbx,[rax]
       mov       rsi,[rbx+10]
       mov       rax,offset Microsoft.Extensions.ObjectPool.StringBuilderPooledObjectPolicy.Return(System.Text.StringBuilder)
       cmp       [rsi+18],rax
       jne       near ptr M07_L56
       mov       rax,[rcx+8]
       mov       eax,[rax+8]
       add       eax,[rcx+1C]
       mov       rdx,[rsi+8]
       cmp       eax,[rdx+0C]
       jg        near ptr M07_L61
       cmp       dword ptr [rcx+20],0
       jge       short M07_L45
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,3AD
       mov       rdx,7FFC895E4000
       call      qword ptr [7FFC898C7798]
       mov       rsi,rax
       call      qword ptr [7FFC89D95F08]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFC898CDB60]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M07_L45:
       cmp       qword ptr [rcx+10],0
       jne       short M07_L46
       xor       eax,eax
       mov       [rcx+18],rax
       jmp       near ptr M07_L57
M07_L46:
       mov       eax,[rcx+1C]
       add       eax,[rcx+18]
       mov       esi,eax
       neg       esi
       test      esi,esi
       jle       short M07_L48
       mov       rdx,[rcx+8]
       mov       r8d,[rcx+18]
       mov       eax,r8d
       mov       r10d,esi
       add       rax,r10
       mov       r10d,[rdx+8]
       cmp       rax,r10
       ja        short M07_L47
       mov       r8d,r8d
       lea       r8,[rdx+r8*2+10]
       mov       edx,esi
       mov       rcx,r8
       xor       r8d,r8d
       call      qword ptr [7FFC89AEC1B0]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       mov       rcx,[rbp-40]
       add       [rcx+18],esi
       jmp       near ptr M07_L57
M07_L47:
       mov       rcx,[rbp-40]
       mov       r8d,esi
       xor       edx,edx
       call      qword ptr [7FFC89D972E8]
       mov       rcx,[rbp-40]
       jmp       near ptr M07_L57
M07_L48:
       mov       rsi,rcx
       cmp       dword ptr [rcx+1C],0
       jle       short M07_L50
M07_L49:
       mov       rsi,[rsi+10]
       cmp       dword ptr [rsi+1C],0
       jg        short M07_L49
M07_L50:
       cmp       rsi,rcx
       je        near ptr M07_L55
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
       sub       r8d,[rsi+1C]
       mov       rdx,[rsi+8]
       cmp       [rdx+8],r8d
       jge       short M07_L53
       cmp       r8d,400
       jge       short M07_L51
       movsxd    rdx,r8d
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       rdi,rax
       jmp       short M07_L52
M07_L51:
       mov       ecx,r8d
       xor       edx,edx
       call      qword ptr [7FFC89C7F270]; System.GC.<AllocateUninitializedArray>g__AllocateNewArrayWorker|77_0[[System.Char, System.Private.CoreLib]](Int32, Boolean)
       mov       rdi,rax
M07_L52:
       mov       rcx,[rsi+8]
       mov       r8d,[rsi+18]
       mov       rdx,rdi
       call      qword ptr [7FFC89815050]; System.Array.Copy(System.Array, System.Array, Int32)
       mov       rcx,[rbp-40]
       lea       rcx,[rcx+8]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M07_L54
M07_L53:
       lea       rcx,[rcx+8]
       call      CORINFO_HELP_ASSIGN_REF
M07_L54:
       mov       rdx,[rsi+10]
       mov       rcx,[rbp-40]
       lea       rcx,[rcx+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       edx,[rsi+1C]
       mov       rcx,[rbp-40]
       mov       [rcx+1C],edx
M07_L55:
       mov       edx,[rsi+1C]
       neg       edx
       mov       [rcx+18],edx
       jmp       short M07_L57
M07_L56:
       mov       rdx,rcx
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       test      eax,eax
       mov       rcx,[rbp-40]
       je        short M07_L61
M07_L57:
       cmp       qword ptr [rbx+20],0
       jne       short M07_L59
       lea       rdx,[rbx+20]
       test      rdx,rdx
       jne       short M07_L58
       call      qword ptr [7FFC89D95E48]
       int       3
M07_L58:
       mov       rcx,rdx
       mov       rdx,[rbp-40]
       xor       r8d,r8d
       call      00007FFCE92D57D0
       test      rax,rax
       mov       rcx,[rbp-40]
       je        short M07_L61
M07_L59:
       lea       rdx,[rbx+2C]
       mov       eax,1
       lock xadd [rdx],eax
       inc       eax
       cmp       eax,[rbx+28]
       jg        short M07_L60
       mov       rcx,[rbx+18]
       mov       rdx,[rbp-40]
       cmp       [rcx],ecx
       call      qword ptr [7FFC89D15968]
       jmp       short M07_L61
M07_L60:
       add       rbx,2C
       lock dec  dword ptr [rbx]
M07_L61:
       add       rsp,28
       ret
; Total bytes of code 2215
```
```assembly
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
       je        near ptr M08_L01
       mov       edi,[rbx+8]
       test      edi,edi
       je        near ptr M08_L01
       test      rsi,rsi
       je        short M08_L00
       mov       ebp,[rsi+8]
       test      ebp,ebp
       je        short M08_L00
       mov       r14d,edi
       lea       edx,[r14+rbp]
       test      edx,edx
       jl        near ptr M08_L04
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       r15,rax
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       rcx,r13
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       ecx,r14d
       lea       rcx,[r13+rcx*2]
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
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
M08_L00:
       mov       rax,rbx
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M08_L01:
       test      rsi,rsi
       je        short M08_L02
       mov       ebp,[rsi+8]
       test      ebp,ebp
       sete      al
       movzx     eax,al
       test      eax,eax
       je        short M08_L03
M08_L02:
       mov       rax,243ED5E0008
       add       rsp,20
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M08_L03:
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
M08_L04:
       call      qword ptr [7FFC89D95E60]
       int       3
; Total bytes of code 244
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
; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-48],rax
       mov       ebx,ecx
       lea       rcx,[rbp-80]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rdx,rsp
       mov       [rbp-68],rdx
       mov       rdx,rbp
       mov       [rbp-58],rdx
       test      ebx,ebx
       jle       near ptr M10_L04
       dec       ebx
       je        near ptr M10_L05
       mov       edi,ebx
       shr       edi,1
       or        edi,ebx
       mov       edx,edi
       shr       edx,2
       or        edi,edx
       mov       edx,edi
       shr       edx,4
       or        edi,edx
       mov       edx,edi
       shr       edx,8
       or        edi,edx
       mov       edx,edi
       shr       edx,10
       or        edi,edx
       xor       edx,edx
       mov       [rbp-3C],edx
M10_L00:
       lea       rdx,[rbp-3C]
       mov       [rbp-48],rdx
       lea       rdx,[rbp-3C]
       mov       r8d,4
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89AF32E8
       mov       [rbp-70],rax
       lea       rax,[M10_L01]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFD83793670
       call      rax
M10_L01:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M10_L02
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M10_L02:
       mov       rcx,[rbp-78]
       mov       [rsi+8],rcx
       test      eax,eax
       jne       short M10_L06
       xor       eax,eax
       mov       [rbp-48],rax
       mov       [rbp-48],rax
       mov       eax,edi
       and       eax,[rbp-3C]
       cmp       eax,ebx
       ja        short M10_L00
M10_L03:
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M10_L04:
       mov       ecx,9804
       mov       rdx,7FFC89AF2150
       call      qword ptr [7FFC898C7798]
       mov       rdx,rax
       mov       ecx,ebx
       call      qword ptr [7FFC89D96310]
       int       3
M10_L05:
       xor       eax,eax
       jmp       short M10_L03
M10_L06:
       mov       ecx,eax
       call      qword ptr [7FFC89D95758]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 312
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
       call      qword ptr [7FFC89D959E0]
       int       3
; Total bytes of code 44
```
```assembly
; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
M12_L00:
       mov       rsi,[rbx+8]
       test      rsi,rsi
       je        short M12_L01
       mov       ecx,[rsi+10]
       cmp       ecx,8
       jne       short M12_L03
       mov       rcx,rbx
       mov       rdx,rsi
       xor       r8d,r8d
       call      qword ptr [7FFC82DAE1B0]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ExecutionAndPublication(System.LazyHelper, Boolean)
M12_L01:
       cmp       qword ptr [rbx+8],0
       jne       short M12_L02
       mov       rax,[rbx+18]
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M12_L02:
       mov       rcx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [rax]
M12_L03:
       cmp       ecx,8
       ja        short M12_L04
       mov       ecx,ecx
       lea       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       edx,[rdx+rcx*4]
       lea       r8,[M12_L00]
       add       rdx,r8
       jmp       rdx
M12_L04:
       mov       rcx,[rsi+8]
       cmp       [rcx],ecx
       call      qword ptr [7FFC82DA4C80]
       int       3
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1A0]
       jmp       short M12_L01
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFC82DAE1A8]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ViaFactory(System.Threading.LazyThreadSafetyMode)
       jmp       short M12_L01
       mov       rcx,[rbx]
       call      qword ptr [7FFC82D8B838]
       mov       rcx,rax
       call      qword ptr [7FFC82D92EA0]
       mov       rcx,rax
       call      qword ptr [7FFC82DB4010]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1B8]
       jmp       near ptr M12_L01
       mov       rax,[rbx+10]
       test      rax,rax
       je        short M12_L05
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1B8]
       jmp       near ptr M12_L01
M12_L05:
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1C8]
       jmp       near ptr M12_L01
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8d,1
       call      qword ptr [7FFC82DAE1B0]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ExecutionAndPublication(System.LazyHelper, Boolean)
       jmp       near ptr M12_L01
; Total bytes of code 269
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateUrlFragment()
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
       vmovdqu   ymmword ptr [rbp-0A0],ymm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       xor       eax,eax
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       lea       rcx,[rbp-90]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rcx,rsp
       mov       [rbp-78],rcx
       mov       rcx,rbp
       mov       [rbp-68],rcx
       mov       byte ptr [rbp-40],1
       mov       dword ptr [rbp-3C],1
       mov       byte ptr [rbp-40],1
       mov       dword ptr [rbp-3C],1
       mov       ecx,1
       mov       edx,19
       call      qword ptr [7FFC89D14630]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       mov       edi,eax
       mov       byte ptr [rbp-48],1
       mov       dword ptr [rbp-44],1
       test      edi,edi
       setg      cl
       movzx     ecx,cl
       test      ecx,ecx
       je        near ptr M00_L11
M00_L00:
       mov       rcx,1790DC01390
       mov       r14,[rcx]
       test      r14,r14
       je        near ptr M00_L14
M00_L01:
       test      edi,edi
       jle       near ptr M00_L15
       movsxd    rdx,edi
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       r15,rax
       mov       [rbp-0A8],r15
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       [rbp-0B0],r13
       mov       rdx,offset DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateWord>b__83_0(System.Span`1<Char>, System.ValueTuple`2<Char,Char>)
       cmp       [r14+18],rdx
       jne       near ptr M00_L18
       imul      r8d,edi,2
       jo        near ptr M00_L21
       test      r8d,r8d
       jle       short M00_L04
       mov       rdx,r13
       mov       [rbp-50],rdx
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89AF32E8
       mov       [rbp-80],rax
       lea       rax,[M00_L02]
       mov       [rbp-70],rax
       lea       rax,[rbp-90]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFD83793670
       call      rax
M00_L02:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M00_L03
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M00_L03:
       mov       rcx,[rbp-88]
       mov       [rsi+8],rcx
       test      eax,eax
       jne       near ptr M00_L17
       xor       eax,eax
       mov       [rbp-50],rax
       mov       r13,[rbp-0B0]
M00_L04:
       xor       ecx,ecx
       mov       [rbp-50],rcx
       xor       r14d,r14d
M00_L05:
       lea       rsi,[r14+r13]
       movzx     eax,word ptr [rsi]
       cmp       eax,0FFF0
       jge       near ptr M00_L10
       mov       ecx,eax
       imul      rcx,4EC4EC4F
       shr       rcx,23
       imul      ecx,1A
       sub       eax,ecx
M00_L06:
       add       eax,61
       jo        near ptr M00_L21
       cmp       eax,0FFFF
       ja        near ptr M00_L21
       mov       edx,eax
       mov       [rsi],dx
       add       r14,2
       dec       edi
       jne       short M00_L05
M00_L07:
       mov       r15,[rbp-0A8]
M00_L08:
       mov       esi,[r15+8]
       test      esi,esi
       je        near ptr M00_L19
       lea       edx,[rsi+1]
       test      edx,edx
       jl        near ptr M00_L20
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       rdi,rax
       cmp       [rdi],dil
       lea       r8,[rdi+0C]
       mov       word ptr [r8],2F
       mov       r8d,esi
       add       r8,r8
       lea       rdx,[r15+0C]
       lea       rcx,[rdi+0E]
       call      qword ptr [7FFC896A5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M00_L09:
       mov       [rbp-58],rdi
       mov       rbx,[rbp+10]
       mov       rbx,[rbx+90]
       mov       rdx,[rbp-58]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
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
M00_L10:
       xor       ecx,ecx
       mov       edx,1A
       call      qword ptr [7FFC89D14630]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       jmp       near ptr M00_L06
M00_L11:
       movzx     ecx,byte ptr [rbp-48]
       test      cl,cl
       je        short M00_L12
       lea       rcx,[rbp-48]
       call      qword ptr [7FFC89C7FF48]
       mov       edi,eax
       jmp       near ptr M00_L00
M00_L12:
       call      qword ptr [7FFC89C7FF60]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L13
       call      qword ptr [7FFC89D96A90]
       mov       rbx,rax
M00_L13:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1B9A2BD2288
       call      qword ptr [7FFC898CDB60]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L14:
       mov       rcx,offset MT_System.Buffers.SpanAction<System.Char, System.ValueTuple<System.Char, System.Char>>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rdx,1790DC01378
       mov       rdx,[rdx]
       mov       rcx,r14
       mov       r8,offset DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateWord>b__83_0(System.Span`1<Char>, System.ValueTuple`2<Char,Char>)
       call      qword ptr [7FFC896A6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1790DC01390
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L01
M00_L15:
       test      edi,edi
       jne       short M00_L16
       mov       r15,1B9A2BD0008
       jmp       near ptr M00_L08
M00_L16:
       mov       ecx,28
       call      qword ptr [7FFC898C78D0]
       int       3
M00_L17:
       mov       ecx,eax
       call      qword ptr [7FFC89D950E0]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M00_L18:
       mov       [rbp-0A0],r13
       mov       [rbp-98],edi
       lea       rdx,[rbp-0A0]
       mov       r8d,7A0061
       mov       rcx,[r14+8]
       call      qword ptr [r14+18]
       jmp       near ptr M00_L07
M00_L19:
       mov       rdi,1B9A2BD5540
       jmp       near ptr M00_L09
M00_L20:
       call      qword ptr [7FFC89D957D0]
       int       3
M00_L21:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 902
```
```assembly
; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-48],rax
       mov       ebx,ecx
       mov       esi,edx
       lea       rcx,[rbp-80]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rdx,rsp
       mov       [rbp-68],rdx
       mov       rdx,rbp
       mov       [rbp-58],rdx
       cmp       ebx,esi
       jge       near ptr M01_L04
       sub       esi,ebx
       dec       esi
       je        near ptr M01_L05
       mov       r14d,esi
       shr       r14d,1
       or        r14d,esi
       mov       edx,r14d
       shr       edx,2
       or        r14d,edx
       mov       edx,r14d
       shr       edx,4
       or        r14d,edx
       mov       edx,r14d
       shr       edx,8
       or        r14d,edx
       mov       edx,r14d
       shr       edx,10
       or        r14d,edx
       xor       edx,edx
       mov       [rbp-3C],edx
M01_L00:
       lea       rdx,[rbp-3C]
       mov       [rbp-48],rdx
       lea       rdx,[rbp-3C]
       mov       r8d,4
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89AF32E8
       mov       [rbp-70],rax
       lea       rax,[M01_L01]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFD83793670
       call      rax
M01_L01:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M01_L02
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M01_L02:
       mov       rcx,[rbp-78]
       mov       [rdi+8],rcx
       test      eax,eax
       jne       short M01_L06
       xor       eax,eax
       mov       [rbp-48],rax
       mov       [rbp-48],rax
       mov       eax,r14d
       and       eax,[rbp-3C]
       cmp       eax,esi
       ja        short M01_L00
       add       eax,ebx
M01_L03:
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L04:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFC89D95C50]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC89A34498]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M01_L05:
       mov       eax,ebx
       jmp       short M01_L03
M01_L06:
       mov       ecx,eax
       call      qword ptr [7FFC89D950E0]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 342
```
```assembly
; DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateWord>b__83_0(System.Span`1<Char>, System.ValueTuple`2<Char,Char>)
; 			FillWordChars(destination, bounds.minCharacter, bounds.maxCharacter));
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,78
       vzeroupper
       lea       rbp,[rsp+0B0]
       xor       eax,eax
       mov       [rbp-88],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       mov       [rbp-40],rax
       mov       [rbp+20],r8d
       mov       rsi,rdx
       mov       ebx,r8d
       movzx     ebx,bx
       lea       rcx,[rbp-78]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rdx,rsp
       mov       [rbp-60],rdx
       mov       rdx,rbp
       mov       [rbp-50],rdx
       mov       r14,[rsi]
       mov       esi,[rsi+8]
       movzx     r8d,word ptr [rbp+22]
       cmp       ebx,r8d
       je        near ptr M02_L07
       cmp       ebx,61
       jne       near ptr M02_L09
       cmp       r8d,7A
       jne       near ptr M02_L09
       imul      r8d,esi,2
       jo        near ptr M02_L17
       test      r8d,r8d
       jle       short M02_L02
       mov       [rbp-90],r14
       mov       rdx,r14
       mov       [rbp-40],rdx
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89AF32E8
       mov       [rbp-68],rax
       lea       rax,[M02_L00]
       mov       [rbp-58],rax
       lea       rax,[rbp-78]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFD83793670
       call      rax
M02_L00:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M02_L01
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M02_L01:
       mov       rcx,[rbp-70]
       mov       [rdi+8],rcx
       test      eax,eax
       jne       near ptr M02_L08
       xor       eax,eax
       mov       [rbp-40],rax
       mov       r14,[rbp-90]
M02_L02:
       xor       ecx,ecx
       mov       [rbp-40],rcx
       test      esi,esi
       jle       short M02_L05
       xor       ebx,ebx
M02_L03:
       lea       rdi,[r14+rbx]
       movzx     eax,word ptr [rdi]
       cmp       eax,0FFF0
       jge       short M02_L06
       mov       ecx,eax
       imul      rcx,4EC4EC4F
       shr       rcx,23
       imul      ecx,1A
       sub       eax,ecx
M02_L04:
       add       eax,61
       jo        near ptr M02_L17
       cmp       eax,0FFFF
       ja        near ptr M02_L17
       mov       [rdi],ax
       add       rbx,2
       dec       esi
       jne       short M02_L03
M02_L05:
       add       rsp,78
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M02_L06:
       xor       ecx,ecx
       mov       edx,1A
       call      qword ptr [7FFC89D14630]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       jmp       short M02_L04
M02_L07:
       mov       edx,esi
       mov       rcx,r14
       call      qword ptr [7FFC89AEC1B0]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       jmp       short M02_L05
M02_L08:
       mov       ecx,eax
       call      qword ptr [7FFC89D950E0]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M02_L09:
       sub       r8d,ebx
       jo        near ptr M02_L17
       mov       edi,r8d
       add       edi,1
       jo        near ptr M02_L17
       cmp       edi,10000
       jne       short M02_L10
       imul      ecx,esi,2
       jo        near ptr M02_L17
       mov       [rbp-88],r14
       mov       [rbp-80],ecx
       lea       rcx,[rbp-88]
       call      qword ptr [7FFC89AE5050]; System.Security.Cryptography.RandomNumberGeneratorImplementation.FillSpan(System.Span`1<Byte>)
       jmp       short M02_L05
M02_L10:
       mov       eax,10000
       xor       edx,edx
       idiv      edi
       mov       r15d,10000
       sub       r15d,edx
       jo        near ptr M02_L17
       test      esi,esi
       je        near ptr M02_L05
M02_L11:
       imul      ecx,esi,2
       jo        near ptr M02_L17
       mov       [rbp-88],r14
       mov       [rbp-80],ecx
       lea       rcx,[rbp-88]
       call      qword ptr [7FFC89AE5050]; System.Security.Cryptography.RandomNumberGeneratorImplementation.FillSpan(System.Span`1<Byte>)
       xor       ecx,ecx
       mov       r8,r14
       mov       r10d,esi
       xor       r9d,r9d
       cmp       r9d,esi
       jge       short M02_L14
M02_L12:
       mov       eax,r9d
       movzx     eax,word ptr [r14+rax*2]
       cmp       eax,r15d
       jge       short M02_L13
       mov       edx,ecx
       add       edx,1
       jo        short M02_L17
       mov       r11d,edx
       cmp       ecx,r10d
       jae       short M02_L16
       mov       ecx,ecx
       cdq
       idiv      edi
       add       edx,ebx
       jo        short M02_L17
       cmp       edx,0FFFF
       ja        short M02_L17
       mov       eax,edx
       mov       [r8+rcx*2],ax
       mov       ecx,r11d
M02_L13:
       inc       r9d
       cmp       r9d,esi
       jl        short M02_L12
M02_L14:
       cmp       ecx,esi
       ja        short M02_L15
       mov       eax,ecx
       lea       r14,[r14+rax*2]
       sub       esi,ecx
       jne       short M02_L11
       jmp       near ptr M02_L05
M02_L15:
       call      qword ptr [7FFC89817198]
       int       3
M02_L16:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M02_L17:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 647
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M03_L10
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M03_L10
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       ja        short M03_L03
       test      r8b,18
       jne       short M03_L02
       test      r8b,4
       jne       short M03_L01
       test      r8,r8
       je        short M03_L00
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M03_L00
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
M03_L00:
       vzeroupper
       ret
M03_L01:
       mov       edx,[rdx]
       mov       [rcx],edx
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       short M03_L00
M03_L02:
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rcx,[rax-8]
       mov       [r10-8],rcx
       jmp       short M03_L00
M03_L03:
       cmp       r8,40
       ja        short M03_L07
M03_L04:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       jbe       short M03_L05
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       ja        short M03_L06
M03_L05:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
       jmp       short M03_L00
M03_L06:
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M03_L05
M03_L07:
       cmp       r8,800
       ja        short M03_L11
       cmp       r8,100
       jb        short M03_L08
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
M03_L08:
       mov       r9,r8
       shr       r9,6
M03_L09:
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M03_L09
       and       r8,3F
       cmp       r8,10
       ja        near ptr M03_L04
       jmp       near ptr M03_L05
M03_L10:
       cmp       rcx,rdx
       jne       short M03_L11
       cmp       [rdx],dl
       jmp       near ptr M03_L00
M03_L11:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFC896A66E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 317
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
       call      qword ptr [7FFC89D95350]
       int       3
; Total bytes of code 44
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateUrlHostName()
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
       vmovdqu   ymmword ptr [rbp-0A0],ymm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       xor       eax,eax
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       lea       rcx,[rbp-90]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rcx,rsp
       mov       [rbp-78],rcx
       mov       rcx,rbp
       mov       [rbp-68],rcx
       mov       byte ptr [rbp-40],1
       mov       dword ptr [rbp-3C],1
       mov       byte ptr [rbp-40],1
       mov       dword ptr [rbp-3C],1
       mov       ecx,1
       mov       edx,19
       call      qword ptr [7FFC89D34690]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       mov       edi,eax
       mov       byte ptr [rbp-48],1
       mov       dword ptr [rbp-44],1
       test      edi,edi
       setg      cl
       movzx     ecx,cl
       test      ecx,ecx
       je        near ptr M00_L14
M00_L00:
       mov       rcx,16AF4C01390
       mov       r14,[rcx]
       test      r14,r14
       je        near ptr M00_L17
M00_L01:
       test      edi,edi
       jle       near ptr M00_L18
       movsxd    rdx,edi
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       r15,rax
       mov       [rbp-0A8],r15
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       [rbp-0B0],r13
       mov       rdx,offset DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateWord>b__83_0(System.Span`1<Char>, System.ValueTuple`2<Char,Char>)
       cmp       [r14+18],rdx
       jne       near ptr M00_L21
       imul      r8d,edi,2
       jo        near ptr M00_L28
       test      r8d,r8d
       jle       short M00_L04
       mov       rdx,r13
       mov       [rbp-50],rdx
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89B132E8
       mov       [rbp-80],rax
       lea       rax,[M00_L02]
       mov       [rbp-70],rax
       lea       rax,[rbp-90]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFD83793670
       call      rax
M00_L02:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M00_L03
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M00_L03:
       mov       rcx,[rbp-88]
       mov       [rsi+8],rcx
       test      eax,eax
       jne       near ptr M00_L20
       xor       eax,eax
       mov       [rbp-50],rax
       mov       r13,[rbp-0B0]
M00_L04:
       xor       ecx,ecx
       mov       [rbp-50],rcx
       xor       r14d,r14d
M00_L05:
       lea       rsi,[r14+r13]
       movzx     eax,word ptr [rsi]
       cmp       eax,0FFF0
       jge       near ptr M00_L10
       mov       ecx,eax
       imul      rcx,4EC4EC4F
       shr       rcx,23
       imul      ecx,1A
       sub       eax,ecx
M00_L06:
       add       eax,61
       jo        near ptr M00_L28
       cmp       eax,0FFFF
       ja        near ptr M00_L28
       mov       edx,eax
       mov       [rsi],dx
       add       r14,2
       dec       edi
       jne       short M00_L05
M00_L07:
       mov       r15,[rbp-0A8]
M00_L08:
       mov       rcx,16AF4C012F8
       mov       rcx,[rcx]
       cmp       qword ptr [rcx+8],0
       jne       near ptr M00_L22
       mov       rsi,[rcx+18]
M00_L09:
       mov       edx,[rsi+8]
       mov       ecx,1
       test      edx,edx
       cmovle    edx,ecx
       xor       ecx,ecx
       call      qword ptr [7FFC89D34690]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       cmp       eax,[rsi+8]
       jae       near ptr M00_L27
       mov       edx,eax
       mov       rsi,[rsi+rdx*8+10]
       mov       edi,[r15+8]
       test      edi,edi
       je        near ptr M00_L23
       test      rsi,rsi
       je        near ptr M00_L11
       cmp       dword ptr [rsi+8],0
       je        near ptr M00_L11
       mov       edx,edi
       mov       ecx,[rsi+8]
       lea       rdx,[rdx+rcx+5]
       cmp       rdx,7FFFFFFF
       jg        near ptr M00_L26
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       r14,rax
       cmp       [r14],r14b
       lea       r13,[r14+0C]
       mov       r8,r13
       mov       rdx,2E007700770077
       mov       [r8],rdx
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[r15+0C]
       lea       rcx,[r14+14]
       call      qword ptr [7FFC896C5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       lea       ecx,[rdi+4]
       movsxd    rcx,ecx
       lea       rcx,[r13+rcx*2]
       mov       word ptr [rcx],2E
       add       edi,5
       movsxd    rcx,edi
       lea       rcx,[r13+rcx*2]
       mov       r8d,[rsi+8]
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFC896C5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       short M00_L12
M00_L10:
       xor       ecx,ecx
       mov       edx,1A
       call      qword ptr [7FFC89D34690]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       jmp       near ptr M00_L06
M00_L11:
       mov       rdx,r15
       mov       rcx,1AB89B71710
       mov       r8,1AB89B60658
       call      qword ptr [7FFC896C7828]; System.String.Concat(System.String, System.String, System.String)
       mov       r14,rax
M00_L12:
       mov       rcx,1AB89B716E8
       call      qword ptr [7FFC898EE5E0]; System.String.IsNullOrEmpty(System.String)
       test      eax,eax
       jne       near ptr M00_L24
       mov       rcx,r14
       call      qword ptr [7FFC898EE5E0]; System.String.IsNullOrEmpty(System.String)
       test      eax,eax
       jne       near ptr M00_L25
       mov       ecx,[r14+8]
       add       ecx,8
       js        near ptr M00_L26
       movsxd    rcx,ecx
       call      qword ptr [7FFC896C6670]; System.String.FastAllocateString(IntPtr)
       mov       rsi,rax
       mov       rcx,rsi
       xor       edx,edx
       mov       r8,1AB89B716E8
       call      qword ptr [7FFC89DB72E8]; System.String.CopyStringContent(System.String, Int32, System.String)
       mov       rcx,rsi
       mov       r8,r14
       mov       edx,8
       call      qword ptr [7FFC89DB72E8]; System.String.CopyStringContent(System.String, Int32, System.String)
M00_L13:
       mov       [rbp-58],rsi
       mov       rbx,[rbp+10]
       mov       rcx,[rbx+90]
       lea       r8,[rbp-58]
       mov       rdx,7FFC89DA5440
       cmp       [rcx],ecx
       call      qword ptr [7FFC89D3EDF0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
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
M00_L14:
       movzx     ecx,byte ptr [rbp-48]
       test      cl,cl
       je        short M00_L15
       lea       rcx,[rbp-48]
       call      qword ptr [7FFC89C9FFA8]
       mov       edi,eax
       jmp       near ptr M00_L00
M00_L15:
       call      qword ptr [7FFC89C9FFC0]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L16
       call      qword ptr [7FFC89DB7090]
       mov       rbx,rax
M00_L16:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,1AB89B62288
       call      qword ptr [7FFC898EDB60]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L17:
       mov       rcx,offset MT_System.Buffers.SpanAction<System.Char, System.ValueTuple<System.Char, System.Char>>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rdx,16AF4C01378
       mov       rdx,[rdx]
       mov       rcx,r14
       mov       r8,offset DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateWord>b__83_0(System.Span`1<Char>, System.ValueTuple`2<Char,Char>)
       call      qword ptr [7FFC896C6BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,16AF4C01390
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L01
M00_L18:
       test      edi,edi
       jne       short M00_L19
       mov       r15,1AB89B60008
       jmp       near ptr M00_L08
M00_L19:
       mov       ecx,28
       call      qword ptr [7FFC898E78D0]
       int       3
M00_L20:
       mov       ecx,eax
       call      qword ptr [7FFC89DB56F8]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M00_L21:
       mov       [rbp-0A0],r13
       mov       [rbp-98],edi
       lea       rdx,[rbp-0A0]
       mov       r8d,7A0061
       mov       rcx,[r14+8]
       call      qword ptr [r14+18]
       jmp       near ptr M00_L07
M00_L22:
       call      qword ptr [7FFC89A541B0]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       mov       rsi,rax
       jmp       near ptr M00_L09
M00_L23:
       mov       r8,rsi
       mov       rcx,1AB89B71710
       mov       rdx,1AB89B60658
       call      qword ptr [7FFC896C7828]; System.String.Concat(System.String, System.String, System.String)
       mov       r14,rax
       jmp       near ptr M00_L12
M00_L24:
       mov       rcx,r14
       call      qword ptr [7FFC898EE5E0]; System.String.IsNullOrEmpty(System.String)
       mov       rcx,1AB89B60008
       test      eax,eax
       mov       rsi,rcx
       cmove     rsi,r14
       jmp       near ptr M00_L13
M00_L25:
       mov       rsi,1AB89B716E8
       jmp       near ptr M00_L13
M00_L26:
       call      qword ptr [7FFC89DB5E00]
       int       3
M00_L27:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L28:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1284
```
```assembly
; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-48],rax
       mov       ebx,ecx
       mov       esi,edx
       lea       rcx,[rbp-80]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rdx,rsp
       mov       [rbp-68],rdx
       mov       rdx,rbp
       mov       [rbp-58],rdx
       cmp       ebx,esi
       jge       near ptr M01_L04
       sub       esi,ebx
       dec       esi
       je        near ptr M01_L05
       mov       r14d,esi
       shr       r14d,1
       or        r14d,esi
       mov       edx,r14d
       shr       edx,2
       or        r14d,edx
       mov       edx,r14d
       shr       edx,4
       or        r14d,edx
       mov       edx,r14d
       shr       edx,8
       or        r14d,edx
       mov       edx,r14d
       shr       edx,10
       or        r14d,edx
       xor       edx,edx
       mov       [rbp-3C],edx
M01_L00:
       lea       rdx,[rbp-3C]
       mov       [rbp-48],rdx
       lea       rdx,[rbp-3C]
       mov       r8d,4
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89B132E8
       mov       [rbp-70],rax
       lea       rax,[M01_L01]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFD83793670
       call      rax
M01_L01:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M01_L02
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M01_L02:
       mov       rcx,[rbp-78]
       mov       [rdi+8],rcx
       test      eax,eax
       jne       short M01_L06
       xor       eax,eax
       mov       [rbp-48],rax
       mov       [rbp-48],rax
       mov       eax,r14d
       and       eax,[rbp-3C]
       cmp       eax,esi
       ja        short M01_L00
       add       eax,ebx
M01_L03:
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L04:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFC89DB5EC0]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC89A54498]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M01_L05:
       mov       eax,ebx
       jmp       short M01_L03
M01_L06:
       mov       ecx,eax
       call      qword ptr [7FFC89DB56F8]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 342
```
```assembly
; DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateWord>b__83_0(System.Span`1<Char>, System.ValueTuple`2<Char,Char>)
; 			FillWordChars(destination, bounds.minCharacter, bounds.maxCharacter));
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,78
       vzeroupper
       lea       rbp,[rsp+0B0]
       xor       eax,eax
       mov       [rbp-88],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       mov       [rbp-40],rax
       mov       [rbp+20],r8d
       mov       rsi,rdx
       mov       ebx,r8d
       movzx     ebx,bx
       lea       rcx,[rbp-78]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rdx,rsp
       mov       [rbp-60],rdx
       mov       rdx,rbp
       mov       [rbp-50],rdx
       mov       r14,[rsi]
       mov       esi,[rsi+8]
       movzx     r8d,word ptr [rbp+22]
       cmp       ebx,r8d
       je        near ptr M02_L07
       cmp       ebx,61
       jne       near ptr M02_L09
       cmp       r8d,7A
       jne       near ptr M02_L09
       imul      r8d,esi,2
       jo        near ptr M02_L17
       test      r8d,r8d
       jle       short M02_L02
       mov       [rbp-90],r14
       mov       rdx,r14
       mov       [rbp-40],rdx
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89B132E8
       mov       [rbp-68],rax
       lea       rax,[M02_L00]
       mov       [rbp-58],rax
       lea       rax,[rbp-78]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFD83793670
       call      rax
M02_L00:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M02_L01
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M02_L01:
       mov       rcx,[rbp-70]
       mov       [rdi+8],rcx
       test      eax,eax
       jne       near ptr M02_L08
       xor       eax,eax
       mov       [rbp-40],rax
       mov       r14,[rbp-90]
M02_L02:
       xor       ecx,ecx
       mov       [rbp-40],rcx
       test      esi,esi
       jle       short M02_L05
       xor       ebx,ebx
M02_L03:
       lea       rdi,[r14+rbx]
       movzx     eax,word ptr [rdi]
       cmp       eax,0FFF0
       jge       short M02_L06
       mov       ecx,eax
       imul      rcx,4EC4EC4F
       shr       rcx,23
       imul      ecx,1A
       sub       eax,ecx
M02_L04:
       add       eax,61
       jo        near ptr M02_L17
       cmp       eax,0FFFF
       ja        near ptr M02_L17
       mov       [rdi],ax
       add       rbx,2
       dec       esi
       jne       short M02_L03
M02_L05:
       add       rsp,78
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M02_L06:
       xor       ecx,ecx
       mov       edx,1A
       call      qword ptr [7FFC89D34690]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       jmp       short M02_L04
M02_L07:
       mov       edx,esi
       mov       rcx,r14
       call      qword ptr [7FFC89B0C1B0]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       jmp       short M02_L05
M02_L08:
       mov       ecx,eax
       call      qword ptr [7FFC89DB56F8]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M02_L09:
       sub       r8d,ebx
       jo        near ptr M02_L17
       mov       edi,r8d
       add       edi,1
       jo        near ptr M02_L17
       cmp       edi,10000
       jne       short M02_L10
       imul      ecx,esi,2
       jo        near ptr M02_L17
       mov       [rbp-88],r14
       mov       [rbp-80],ecx
       lea       rcx,[rbp-88]
       call      qword ptr [7FFC89B05050]; System.Security.Cryptography.RandomNumberGeneratorImplementation.FillSpan(System.Span`1<Byte>)
       jmp       short M02_L05
M02_L10:
       mov       eax,10000
       xor       edx,edx
       idiv      edi
       mov       r15d,10000
       sub       r15d,edx
       jo        near ptr M02_L17
       test      esi,esi
       je        near ptr M02_L05
M02_L11:
       imul      ecx,esi,2
       jo        near ptr M02_L17
       mov       [rbp-88],r14
       mov       [rbp-80],ecx
       lea       rcx,[rbp-88]
       call      qword ptr [7FFC89B05050]; System.Security.Cryptography.RandomNumberGeneratorImplementation.FillSpan(System.Span`1<Byte>)
       xor       ecx,ecx
       mov       r8,r14
       mov       r10d,esi
       xor       r9d,r9d
       cmp       r9d,esi
       jge       short M02_L14
M02_L12:
       mov       eax,r9d
       movzx     eax,word ptr [r14+rax*2]
       cmp       eax,r15d
       jge       short M02_L13
       mov       edx,ecx
       add       edx,1
       jo        short M02_L17
       mov       r11d,edx
       cmp       ecx,r10d
       jae       short M02_L16
       mov       ecx,ecx
       cdq
       idiv      edi
       add       edx,ebx
       jo        short M02_L17
       cmp       edx,0FFFF
       ja        short M02_L17
       mov       eax,edx
       mov       [r8+rcx*2],ax
       mov       ecx,r11d
M02_L13:
       inc       r9d
       cmp       r9d,esi
       jl        short M02_L12
M02_L14:
       cmp       ecx,esi
       ja        short M02_L15
       mov       eax,ecx
       lea       r14,[r14+rax*2]
       sub       esi,ecx
       jne       short M02_L11
       jmp       near ptr M02_L05
M02_L15:
       call      qword ptr [7FFC89837198]
       int       3
M02_L16:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M02_L17:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 647
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M03_L11
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M03_L11
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       ja        short M03_L03
       test      r8b,18
       je        short M03_L01
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rdx,[rax-8]
       mov       [r10-8],rdx
M03_L00:
       vzeroupper
       ret
M03_L01:
       test      r8b,4
       jne       short M03_L02
       test      r8,r8
       je        short M03_L00
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M03_L00
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M03_L00
M03_L02:
       mov       r8d,[rdx]
       mov       [rcx],r8d
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       short M03_L00
M03_L03:
       cmp       r8,40
       ja        short M03_L06
M03_L04:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       jbe       short M03_L05
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       ja        short M03_L09
M03_L05:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
       jmp       short M03_L00
M03_L06:
       cmp       r8,800
       ja        near ptr M03_L12
       cmp       r8,100
       jae       short M03_L10
M03_L07:
       mov       r9,r8
       shr       r9,6
M03_L08:
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M03_L08
       and       r8,3F
       cmp       r8,10
       ja        short M03_L04
       jmp       short M03_L05
M03_L09:
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M03_L05
M03_L10:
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
       jmp       short M03_L07
M03_L11:
       cmp       rcx,rdx
       jne       short M03_L12
       cmp       [rdx],dl
       jmp       near ptr M03_L00
M03_L12:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFC896C66E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 318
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
       je        near ptr M04_L02
       mov       ebp,[rbx+8]
       test      ebp,ebp
       je        near ptr M04_L02
       test      rdi,rdi
       je        near ptr M04_L01
       mov       r14d,[rdi+8]
       test      r14d,r14d
       je        near ptr M04_L01
       test      rsi,rsi
       je        near ptr M04_L00
       cmp       dword ptr [rsi+8],0
       je        near ptr M04_L00
       mov       r15d,ebp
       mov       ecx,r14d
       add       rcx,r15
       mov       eax,[rsi+8]
       add       rcx,rax
       cmp       rcx,7FFFFFFF
       jg        near ptr M04_L03
       movsxd    rcx,ecx
       call      qword ptr [7FFC82D9B9F0]; Precode of System.String.FastAllocateString(IntPtr)
       mov       r13,rax
       cmp       [r13],r13b
       lea       r12,[r13+0C]
       mov       rcx,r12
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFC82D9D930]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       lea       rcx,[r12+r15*2]
       mov       r8d,r14d
       add       r8,r8
       lea       rdx,[rdi+0C]
       call      qword ptr [7FFC82D9D930]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       add       ebp,r14d
       movsxd    rcx,ebp
       lea       rcx,[r12+rcx*2]
       mov       r8d,[rsi+8]
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFC82D9D930]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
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
M04_L00:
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
M04_L01:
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
M04_L02:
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
M04_L03:
       call      qword ptr [7FFC82D9F490]
       int       3
; Total bytes of code 323
```
```assembly
; System.String.IsNullOrEmpty(System.String)
       test      rcx,rcx
       je        short M05_L00
       cmp       dword ptr [rcx+8],0
       sete      al
       movzx     eax,al
       ret
M05_L00:
       mov       eax,1
       ret
; Total bytes of code 22
```
```assembly
; System.String.FastAllocateString(IntPtr)
       mov       rdx,rcx
       mov       rcx,offset MT_System.String
       jmp       near ptr 00007FFCE9334D30
; Total bytes of code 18
```
```assembly
; System.String.CopyStringContent(System.String, Int32, System.String)
       sub       rsp,28
       cmp       [rcx],cl
       movsxd    rdx,edx
       lea       rcx,[rcx+rdx*2+0C]
       lea       rdx,[r8+0C]
       mov       r8d,[r8+8]
       add       r8,r8
       call      qword ptr [7FFC896C5818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       nop
       add       rsp,28
       ret
; Total bytes of code 37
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
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M09_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M09_L00:
       call      qword ptr [7FFC89DB5980]
       int       3
; Total bytes of code 44
```
```assembly
; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
M10_L00:
       mov       rsi,[rbx+8]
       test      rsi,rsi
       je        short M10_L01
       mov       ecx,[rsi+10]
       cmp       ecx,8
       jne       short M10_L03
       mov       rcx,rbx
       mov       rdx,rsi
       xor       r8d,r8d
       call      qword ptr [7FFC82DAE1B0]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ExecutionAndPublication(System.LazyHelper, Boolean)
M10_L01:
       cmp       qword ptr [rbx+8],0
       jne       short M10_L02
       mov       rax,[rbx+18]
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M10_L02:
       mov       rcx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [rax]
M10_L03:
       cmp       ecx,8
       ja        short M10_L04
       mov       ecx,ecx
       lea       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       edx,[rdx+rcx*4]
       lea       r8,[M10_L00]
       add       rdx,r8
       jmp       rdx
M10_L04:
       mov       rcx,[rsi+8]
       cmp       [rcx],ecx
       call      qword ptr [7FFC82DA4C80]
       int       3
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1A0]
       jmp       short M10_L01
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFC82DAE1A8]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ViaFactory(System.Threading.LazyThreadSafetyMode)
       jmp       short M10_L01
       mov       rcx,[rbx]
       call      qword ptr [7FFC82D8B838]
       mov       rcx,rax
       call      qword ptr [7FFC82D92EA0]
       mov       rcx,rax
       call      qword ptr [7FFC82DB4010]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1B8]
       jmp       near ptr M10_L01
       mov       rax,[rbx+10]
       test      rax,rax
       je        short M10_L05
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1B8]
       jmp       near ptr M10_L01
M10_L05:
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1C8]
       jmp       near ptr M10_L01
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8d,1
       call      qword ptr [7FFC82DAE1B0]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ExecutionAndPublication(System.LazyHelper, Boolean)
       jmp       near ptr M10_L01
; Total bytes of code 269
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateUrlHostNameNoProtocol()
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
       vmovdqu   ymmword ptr [rbp-0A0],ymm4
       vmovdqu   ymmword ptr [rbp-80],ymm4
       vmovdqu   ymmword ptr [rbp-60],ymm4
       xor       eax,eax
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       lea       rcx,[rbp-90]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rcx,rsp
       mov       [rbp-78],rcx
       mov       rcx,rbp
       mov       [rbp-68],rcx
       mov       byte ptr [rbp-40],1
       mov       dword ptr [rbp-3C],1
       mov       byte ptr [rbp-40],1
       mov       dword ptr [rbp-3C],1
       mov       ecx,1
       mov       edx,19
       call      qword ptr [7FFC89CD40F0]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       mov       edi,eax
       mov       byte ptr [rbp-48],1
       mov       dword ptr [rbp-44],1
       test      edi,edi
       setg      cl
       movzx     ecx,cl
       test      ecx,ecx
       je        near ptr M00_L13
M00_L00:
       mov       rcx,1F0CB401390
       mov       r14,[rcx]
       test      r14,r14
       je        near ptr M00_L16
M00_L01:
       test      edi,edi
       jle       near ptr M00_L17
       movsxd    rdx,edi
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       r15,rax
       mov       [rbp-0A8],r15
       cmp       [r15],r15b
       lea       r13,[r15+0C]
       mov       [rbp-0B0],r13
       mov       rdx,offset DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateWord>b__83_0(System.Span`1<Char>, System.ValueTuple`2<Char,Char>)
       cmp       [r14+18],rdx
       jne       near ptr M00_L20
       imul      r8d,edi,2
       jo        near ptr M00_L25
       test      r8d,r8d
       jle       short M00_L04
       mov       rdx,r13
       mov       [rbp-50],rdx
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89AD32E8
       mov       [rbp-80],rax
       lea       rax,[M00_L02]
       mov       [rbp-70],rax
       lea       rax,[rbp-90]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFD83793670
       call      rax
M00_L02:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M00_L03
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M00_L03:
       mov       rcx,[rbp-88]
       mov       [rsi+8],rcx
       test      eax,eax
       jne       near ptr M00_L19
       xor       eax,eax
       mov       [rbp-50],rax
       mov       r13,[rbp-0B0]
M00_L04:
       xor       ecx,ecx
       mov       [rbp-50],rcx
       xor       r14d,r14d
M00_L05:
       lea       rsi,[r14+r13]
       movzx     eax,word ptr [rsi]
       cmp       eax,0FFF0
       jge       near ptr M00_L10
       mov       ecx,eax
       imul      rcx,4EC4EC4F
       shr       rcx,23
       imul      ecx,1A
       sub       eax,ecx
M00_L06:
       add       eax,61
       jo        near ptr M00_L25
       cmp       eax,0FFFF
       ja        near ptr M00_L25
       mov       edx,eax
       mov       [rsi],dx
       add       r14,2
       dec       edi
       jne       short M00_L05
M00_L07:
       mov       r15,[rbp-0A8]
M00_L08:
       mov       rcx,1F0CB4012F8
       mov       rcx,[rcx]
       cmp       qword ptr [rcx+8],0
       jne       near ptr M00_L21
       mov       rsi,[rcx+18]
M00_L09:
       mov       edx,[rsi+8]
       mov       ecx,1
       test      edx,edx
       cmovle    edx,ecx
       xor       ecx,ecx
       call      qword ptr [7FFC89CD40F0]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       cmp       eax,[rsi+8]
       jae       near ptr M00_L24
       mov       edx,eax
       mov       rsi,[rsi+rdx*8+10]
       mov       edi,[r15+8]
       test      edi,edi
       je        near ptr M00_L22
       test      rsi,rsi
       je        near ptr M00_L11
       cmp       dword ptr [rsi+8],0
       je        near ptr M00_L11
       mov       edx,edi
       mov       ecx,[rsi+8]
       lea       rdx,[rdx+rcx+5]
       cmp       rdx,7FFFFFFF
       jg        near ptr M00_L23
       movsxd    rdx,edx
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       r14,rax
       cmp       [r14],r14b
       lea       r13,[r14+0C]
       mov       r8,r13
       mov       rdx,2E007700770077
       mov       [r8],rdx
       mov       r8d,edi
       add       r8,r8
       lea       rdx,[r15+0C]
       lea       rcx,[r14+14]
       call      qword ptr [7FFC89685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       lea       ecx,[rdi+4]
       movsxd    rcx,ecx
       lea       rcx,[r13+rcx*2]
       mov       word ptr [rcx],2E
       add       edi,5
       movsxd    rcx,edi
       lea       rcx,[r13+rcx*2]
       mov       r8d,[rsi+8]
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFC89685818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       short M00_L12
M00_L10:
       mov       ecx,1A
       call      qword ptr [7FFC89CD4948]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32)
       jmp       near ptr M00_L06
M00_L11:
       mov       rdx,r15
       mov       rcx,231604E16B8
       mov       r8,231604D0658
       call      qword ptr [7FFC89687828]; System.String.Concat(System.String, System.String, System.String)
       mov       r14,rax
M00_L12:
       mov       [rbp-58],r14
       mov       rbx,[rbp+10]
       mov       rcx,[rbx+90]
       lea       r8,[rbp-58]
       mov       rdx,7FFC89D43050
       cmp       [rcx],ecx
       call      qword ptr [7FFC89CDE760]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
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
M00_L13:
       movzx     ecx,byte ptr [rbp-48]
       test      cl,cl
       je        short M00_L14
       lea       rcx,[rbp-48]
       call      qword ptr [7FFC89C5FA08]
       mov       edi,eax
       jmp       near ptr M00_L00
M00_L14:
       call      qword ptr [7FFC89C5FA20]
       mov       rbx,rax
       test      rbx,rbx
       jne       short M00_L15
       call      qword ptr [7FFC89D76A60]
       mov       rbx,rax
M00_L15:
       mov       rcx,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rcx,rsi
       mov       r8,rbx
       mov       rdx,231604D2288
       call      qword ptr [7FFC898ADB60]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M00_L16:
       mov       rcx,offset MT_System.Buffers.SpanAction<System.Char, System.ValueTuple<System.Char, System.Char>>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rdx,1F0CB401378
       mov       rdx,[rdx]
       mov       rcx,r14
       mov       r8,offset DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateWord>b__83_0(System.Span`1<Char>, System.ValueTuple`2<Char,Char>)
       call      qword ptr [7FFC89686BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1F0CB401390
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L01
M00_L17:
       test      edi,edi
       jne       short M00_L18
       mov       r15,231604D0008
       jmp       near ptr M00_L08
M00_L18:
       mov       ecx,28
       call      qword ptr [7FFC898A78D0]
       int       3
M00_L19:
       mov       ecx,eax
       call      qword ptr [7FFC89D750C8]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M00_L20:
       mov       [rbp-0A0],r13
       mov       [rbp-98],edi
       lea       rdx,[rbp-0A0]
       mov       r8d,7A0061
       mov       rcx,[r14+8]
       call      qword ptr [r14+18]
       jmp       near ptr M00_L07
M00_L21:
       call      qword ptr [7FFC89A141B0]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       mov       rsi,rax
       jmp       near ptr M00_L09
M00_L22:
       mov       r8,rsi
       mov       rcx,231604E16B8
       mov       rdx,231604D0658
       call      qword ptr [7FFC89687828]; System.String.Concat(System.String, System.String, System.String)
       mov       r14,rax
       jmp       near ptr M00_L12
M00_L23:
       call      qword ptr [7FFC89D757D0]
       int       3
M00_L24:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L25:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 1130
```
```assembly
; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-48],rax
       mov       ebx,ecx
       mov       esi,edx
       lea       rcx,[rbp-80]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rdx,rsp
       mov       [rbp-68],rdx
       mov       rdx,rbp
       mov       [rbp-58],rdx
       cmp       ebx,esi
       jge       near ptr M01_L04
       sub       esi,ebx
       dec       esi
       je        near ptr M01_L05
       mov       r14d,esi
       shr       r14d,1
       or        r14d,esi
       mov       edx,r14d
       shr       edx,2
       or        r14d,edx
       mov       edx,r14d
       shr       edx,4
       or        r14d,edx
       mov       edx,r14d
       shr       edx,8
       or        r14d,edx
       mov       edx,r14d
       shr       edx,10
       or        r14d,edx
       xor       edx,edx
       mov       [rbp-3C],edx
M01_L00:
       lea       rdx,[rbp-3C]
       mov       [rbp-48],rdx
       lea       rdx,[rbp-3C]
       mov       r8d,4
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89AD32E8
       mov       [rbp-70],rax
       lea       rax,[M01_L01]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFD83793670
       call      rax
M01_L01:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M01_L02
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M01_L02:
       mov       rcx,[rbp-78]
       mov       [rdi+8],rcx
       test      eax,eax
       jne       short M01_L06
       xor       eax,eax
       mov       [rbp-48],rax
       mov       [rbp-48],rax
       mov       eax,r14d
       and       eax,[rbp-3C]
       cmp       eax,esi
       ja        short M01_L00
       add       eax,ebx
M01_L03:
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L04:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFC89D75B00]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC89A14498]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M01_L05:
       mov       eax,ebx
       jmp       short M01_L03
M01_L06:
       mov       ecx,eax
       call      qword ptr [7FFC89D750C8]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 342
```
```assembly
; DotNetTips.Spargine.Tester.RandomData+<>c.<GenerateWord>b__83_0(System.Span`1<Char>, System.ValueTuple`2<Char,Char>)
; 			FillWordChars(destination, bounds.minCharacter, bounds.maxCharacter));
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,88
       vzeroupper
       lea       rbp,[rsp+0C0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-90],ymm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       mov       [rbp+20],r8d
       mov       rsi,rdx
       mov       ebx,r8d
       movzx     ebx,bx
       lea       rcx,[rbp-80]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rdx,rsp
       mov       [rbp-68],rdx
       mov       rdx,rbp
       mov       [rbp-58],rdx
       mov       r14,[rsi]
       mov       esi,[rsi+8]
       movzx     r8d,word ptr [rbp+22]
       cmp       ebx,r8d
       je        near ptr M02_L10
       cmp       ebx,61
       jne       near ptr M02_L12
       cmp       r8d,7A
       jne       near ptr M02_L12
       imul      r8d,esi,2
       jo        near ptr M02_L18
       test      r8d,r8d
       jle       short M02_L02
       mov       [rbp-98],r14
       mov       rdx,r14
       mov       [rbp-48],rdx
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89AD32E8
       mov       [rbp-70],rax
       lea       rax,[M02_L00]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFD83793670
       call      rax
M02_L00:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M02_L01
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M02_L01:
       mov       rcx,[rbp-78]
       mov       [rdi+8],rcx
       test      eax,eax
       jne       near ptr M02_L11
       xor       eax,eax
       mov       [rbp-48],rax
       mov       r14,[rbp-98]
M02_L02:
       xor       ecx,ecx
       mov       [rbp-48],rcx
       test      esi,esi
       jle       short M02_L05
       xor       ebx,ebx
M02_L03:
       lea       rdi,[r14+rbx]
       movzx     eax,word ptr [rdi]
       cmp       eax,0FFF0
       jge       short M02_L06
       mov       ecx,eax
       imul      rcx,4EC4EC4F
       shr       rcx,23
       imul      ecx,1A
       sub       eax,ecx
M02_L04:
       add       eax,61
       jo        near ptr M02_L18
       cmp       eax,0FFFF
       ja        near ptr M02_L18
       mov       [rdi],ax
       add       rbx,2
       dec       esi
       jne       short M02_L03
M02_L05:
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
M02_L06:
       mov       ecx,1A
       call      qword ptr [7FFC89CD4948]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32)
       jmp       short M02_L04
M02_L07:
       mov       edx,ecx
       add       edx,1
       jo        near ptr M02_L18
       mov       [rbp-3C],edx
       cmp       ecx,r10d
       jae       near ptr M02_L17
       mov       ecx,ecx
       cdq
       idiv      edi
       add       edx,ebx
       jo        near ptr M02_L18
       cmp       edx,0FFFF
       ja        near ptr M02_L18
       mov       eax,edx
       mov       [r8+rcx*2],ax
       mov       ecx,[rbp-3C]
M02_L08:
       add       r9,2
       dec       r11d
       je        near ptr M02_L15
M02_L09:
       movzx     eax,word ptr [r14+r9]
       cmp       eax,r15d
       jge       short M02_L08
       jmp       short M02_L07
M02_L10:
       mov       edx,esi
       mov       rcx,r14
       call      qword ptr [7FFC89ACC1B0]; System.SpanHelpers.Fill[[System.Char, System.Private.CoreLib]](Char ByRef, UIntPtr, Char)
       jmp       near ptr M02_L05
M02_L11:
       mov       ecx,eax
       call      qword ptr [7FFC89D750C8]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M02_L12:
       sub       r8d,ebx
       jo        near ptr M02_L18
       mov       edi,r8d
       add       edi,1
       jo        near ptr M02_L18
       cmp       edi,10000
       jne       short M02_L13
       imul      ecx,esi,2
       jo        near ptr M02_L18
       mov       [rbp-90],r14
       mov       [rbp-88],ecx
       lea       rcx,[rbp-90]
       call      qword ptr [7FFC89AC5050]; System.Security.Cryptography.RandomNumberGeneratorImplementation.FillSpan(System.Span`1<Byte>)
       jmp       near ptr M02_L05
M02_L13:
       mov       eax,10000
       xor       edx,edx
       idiv      edi
       mov       r15d,10000
       sub       r15d,edx
       jo        short M02_L18
       test      esi,esi
       je        near ptr M02_L05
M02_L14:
       imul      ecx,esi,2
       jo        short M02_L18
       mov       [rbp-90],r14
       mov       [rbp-88],ecx
       lea       rcx,[rbp-90]
       call      qword ptr [7FFC89AC5050]; System.Security.Cryptography.RandomNumberGeneratorImplementation.FillSpan(System.Span`1<Byte>)
       xor       ecx,ecx
       mov       r8,r14
       mov       r10d,esi
       test      esi,esi
       jle       short M02_L15
       xor       r9d,r9d
       mov       r11d,esi
       jmp       near ptr M02_L09
M02_L15:
       cmp       ecx,esi
       ja        short M02_L16
       mov       eax,ecx
       lea       r14,[r14+rax*2]
       sub       esi,ecx
       jne       short M02_L14
       jmp       near ptr M02_L05
M02_L16:
       call      qword ptr [7FFC897F7198]
       int       3
M02_L17:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M02_L18:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 677
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M03_L10
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M03_L10
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       ja        short M03_L03
       test      r8b,18
       je        short M03_L01
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rdx,[rax-8]
       mov       [r10-8],rdx
M03_L00:
       vzeroupper
       ret
M03_L01:
       test      r8b,4
       jne       short M03_L02
       test      r8,r8
       je        short M03_L00
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M03_L00
       movsx     rcx,word ptr [rax-2]
       mov       [r10-2],cx
       jmp       short M03_L00
M03_L02:
       mov       r8d,[rdx]
       mov       [rcx],r8d
       mov       ecx,[rax-4]
       mov       [r10-4],ecx
       jmp       short M03_L00
M03_L03:
       cmp       r8,40
       ja        short M03_L07
M03_L04:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       jbe       short M03_L05
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       ja        short M03_L06
M03_L05:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
       jmp       short M03_L00
M03_L06:
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M03_L05
M03_L07:
       cmp       r8,800
       ja        short M03_L11
       cmp       r8,100
       jb        short M03_L08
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
M03_L08:
       mov       r9,r8
       shr       r9,6
M03_L09:
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M03_L09
       and       r8,3F
       cmp       r8,10
       ja        near ptr M03_L04
       jmp       near ptr M03_L05
M03_L10:
       cmp       rcx,rdx
       jne       short M03_L11
       cmp       [rdx],dl
       jmp       near ptr M03_L00
M03_L11:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFC896866E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 319
```
```assembly
; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-48],rax
       mov       ebx,ecx
       lea       rcx,[rbp-80]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rsi,rax
       mov       rdx,rsp
       mov       [rbp-68],rdx
       mov       rdx,rbp
       mov       [rbp-58],rdx
       test      ebx,ebx
       jle       near ptr M04_L04
       dec       ebx
       je        near ptr M04_L05
       mov       edi,ebx
       shr       edi,1
       or        edi,ebx
       mov       edx,edi
       shr       edx,2
       or        edi,edx
       mov       edx,edi
       shr       edx,4
       or        edi,edx
       mov       edx,edi
       shr       edx,8
       or        edi,edx
       mov       edx,edi
       shr       edx,10
       or        edi,edx
       xor       edx,edx
       mov       [rbp-3C],edx
M04_L00:
       lea       rdx,[rbp-3C]
       mov       [rbp-48],rdx
       lea       rdx,[rbp-3C]
       mov       r8d,4
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89AD32E8
       mov       [rbp-70],rax
       lea       rax,[M04_L01]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [rsi+8],rax
       mov       byte ptr [rsi+4],0
       mov       rax,7FFD83793670
       call      rax
M04_L01:
       mov       byte ptr [rsi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M04_L02
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M04_L02:
       mov       rcx,[rbp-78]
       mov       [rsi+8],rcx
       test      eax,eax
       jne       short M04_L06
       xor       eax,eax
       mov       [rbp-48],rax
       mov       [rbp-48],rax
       mov       eax,edi
       and       eax,[rbp-3C]
       cmp       eax,ebx
       ja        short M04_L00
M04_L03:
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M04_L04:
       mov       ecx,9804
       mov       rdx,7FFC89AD2150
       call      qword ptr [7FFC898A7798]
       mov       rdx,rax
       mov       ecx,ebx
       call      qword ptr [7FFC89D75B30]
       int       3
M04_L05:
       xor       eax,eax
       jmp       short M04_L03
M04_L06:
       mov       ecx,eax
       call      qword ptr [7FFC89D750C8]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 312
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
       je        near ptr M05_L02
       mov       ebp,[rbx+8]
       test      ebp,ebp
       je        near ptr M05_L02
       test      rdi,rdi
       je        near ptr M05_L01
       mov       r14d,[rdi+8]
       test      r14d,r14d
       je        near ptr M05_L01
       test      rsi,rsi
       je        near ptr M05_L00
       cmp       dword ptr [rsi+8],0
       je        near ptr M05_L00
       mov       r15d,ebp
       mov       ecx,r14d
       add       rcx,r15
       mov       eax,[rsi+8]
       add       rcx,rax
       cmp       rcx,7FFFFFFF
       jg        near ptr M05_L03
       movsxd    rcx,ecx
       call      qword ptr [7FFC82D9B9F0]; Precode of System.String.FastAllocateString(IntPtr)
       mov       r13,rax
       cmp       [r13],r13b
       lea       r12,[r13+0C]
       mov       rcx,r12
       mov       r8d,ebp
       add       r8,r8
       lea       rdx,[rbx+0C]
       call      qword ptr [7FFC82D9D930]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       lea       rcx,[r12+r15*2]
       mov       r8d,r14d
       add       r8,r8
       lea       rdx,[rdi+0C]
       call      qword ptr [7FFC82D9D930]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       add       ebp,r14d
       movsxd    rcx,ebp
       lea       rcx,[r12+rcx*2]
       mov       r8d,[rsi+8]
       add       r8,r8
       lea       rdx,[rsi+0C]
       call      qword ptr [7FFC82D9D930]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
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
M05_L00:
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
M05_L01:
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
M05_L02:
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
M05_L03:
       call      qword ptr [7FFC82D9F490]
       int       3
; Total bytes of code 323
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
       call      qword ptr [7FFC89D75338]
       int       3
; Total bytes of code 44
```
```assembly
; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
M08_L00:
       mov       rsi,[rbx+8]
       test      rsi,rsi
       je        short M08_L01
       mov       ecx,[rsi+10]
       cmp       ecx,8
       jne       short M08_L03
       mov       rcx,rbx
       mov       rdx,rsi
       xor       r8d,r8d
       call      qword ptr [7FFC82DAE1B0]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ExecutionAndPublication(System.LazyHelper, Boolean)
M08_L01:
       cmp       qword ptr [rbx+8],0
       jne       short M08_L02
       mov       rax,[rbx+18]
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M08_L02:
       mov       rcx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [rax]
M08_L03:
       cmp       ecx,8
       ja        short M08_L04
       mov       ecx,ecx
       lea       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       edx,[rdx+rcx*4]
       lea       r8,[M08_L00]
       add       rdx,r8
       jmp       rdx
M08_L04:
       mov       rcx,[rsi+8]
       cmp       [rcx],ecx
       call      qword ptr [7FFC82DA4C80]
       int       3
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1A0]
       jmp       short M08_L01
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFC82DAE1A8]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ViaFactory(System.Threading.LazyThreadSafetyMode)
       jmp       short M08_L01
       mov       rcx,[rbx]
       call      qword ptr [7FFC82D8B838]
       mov       rcx,rax
       call      qword ptr [7FFC82D92EA0]
       mov       rcx,rax
       call      qword ptr [7FFC82DB4010]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1B8]
       jmp       near ptr M08_L01
       mov       rax,[rbx+10]
       test      rax,rax
       je        short M08_L05
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1B8]
       jmp       near ptr M08_L01
M08_L05:
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1C8]
       jmp       near ptr M08_L01
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8d,1
       call      qword ptr [7FFC82DAE1B0]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ExecutionAndPublication(System.LazyHelper, Boolean)
       jmp       near ptr M08_L01
; Total bytes of code 269
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.GenerateUrlHostNameNoSubDomain()
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       rcx,25E034012F8
       mov       rcx,[rcx]
       cmp       qword ptr [rcx+8],0
       jne       short M00_L01
       mov       rsi,[rcx+18]
M00_L00:
       mov       edi,[rsi+8]
       mov       edx,edi
       mov       ecx,1
       test      edx,edx
       cmovle    edx,ecx
       xor       ecx,ecx
       call      qword ptr [7FFC89C6C978]; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       cmp       eax,edi
       jae       short M00_L02
       mov       ecx,eax
       mov       rcx,[rsi+rcx*8+10]
       mov       [rsp+28],rcx
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+28]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M00_L01:
       call      qword ptr [7FFC89A241B0]; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       mov       rsi,rax
       jmp       short M00_L00
M00_L02:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 132
```
```assembly
; System.Security.Cryptography.RandomNumberGenerator.GetInt32(Int32, Int32)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,68
       vzeroupper
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-48],rax
       mov       ebx,ecx
       mov       esi,edx
       lea       rcx,[rbp-80]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rdx,rsp
       mov       [rbp-68],rdx
       mov       rdx,rbp
       mov       [rbp-58],rdx
       cmp       ebx,esi
       jge       near ptr M01_L04
       sub       esi,ebx
       dec       esi
       je        near ptr M01_L05
       mov       r14d,esi
       shr       r14d,1
       or        r14d,esi
       mov       edx,r14d
       shr       edx,2
       or        r14d,edx
       mov       edx,r14d
       shr       edx,4
       or        r14d,edx
       mov       edx,r14d
       shr       edx,8
       or        r14d,edx
       mov       edx,r14d
       shr       edx,10
       or        r14d,edx
       xor       edx,edx
       mov       [rbp-3C],edx
M01_L00:
       lea       rdx,[rbp-3C]
       mov       [rbp-48],rdx
       lea       rdx,[rbp-3C]
       mov       r8d,4
       xor       ecx,ecx
       mov       r9d,2
       mov       rax,7FFC89AE32E8
       mov       [rbp-70],rax
       lea       rax,[M01_L01]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFD83793670
       call      rax
M01_L01:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFCE95F3B10],0
       je        short M01_L02
       call      qword ptr [7FFCE95E2648]; CORINFO_HELP_STOP_FOR_GC
M01_L02:
       mov       rcx,[rbp-78]
       mov       [rdi+8],rcx
       test      eax,eax
       jne       short M01_L06
       xor       eax,eax
       mov       [rbp-48],rax
       mov       [rbp-48],rax
       mov       eax,r14d
       and       eax,[rbp-3C]
       cmp       eax,esi
       ja        short M01_L00
       add       eax,ebx
M01_L03:
       add       rsp,68
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L04:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFC89CEF4C8]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFC89A24498]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M01_L05:
       mov       eax,ebx
       jmp       short M01_L03
M01_L06:
       mov       ecx,eax
       call      qword ptr [7FFC89CEF3C0]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 342
```
```assembly
; System.Lazy`1[[System.__Canon, System.Private.CoreLib]].CreateValue()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
M02_L00:
       mov       rsi,[rbx+8]
       test      rsi,rsi
       je        short M02_L01
       mov       ecx,[rsi+10]
       cmp       ecx,8
       jne       short M02_L03
       mov       rcx,rbx
       mov       rdx,rsi
       xor       r8d,r8d
       call      qword ptr [7FFC82DAE1B0]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ExecutionAndPublication(System.LazyHelper, Boolean)
M02_L01:
       cmp       qword ptr [rbx+8],0
       jne       short M02_L02
       mov       rax,[rbx+18]
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M02_L02:
       mov       rcx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [rax]
M02_L03:
       cmp       ecx,8
       ja        short M02_L04
       mov       ecx,ecx
       lea       rdx,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       edx,[rdx+rcx*4]
       lea       r8,[M02_L00]
       add       rdx,r8
       jmp       rdx
M02_L04:
       mov       rcx,[rsi+8]
       cmp       [rcx],ecx
       call      qword ptr [7FFC82DA4C80]
       int       3
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1A0]
       jmp       short M02_L01
       mov       rcx,rbx
       xor       edx,edx
       call      qword ptr [7FFC82DAE1A8]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ViaFactory(System.Threading.LazyThreadSafetyMode)
       jmp       short M02_L01
       mov       rcx,[rbx]
       call      qword ptr [7FFC82D8B838]
       mov       rcx,rax
       call      qword ptr [7FFC82D92EA0]
       mov       rcx,rax
       call      qword ptr [7FFC82DB4010]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1B8]
       jmp       near ptr M02_L01
       mov       rax,[rbx+10]
       test      rax,rax
       je        short M02_L05
       mov       rcx,[rax+8]
       call      qword ptr [rax+18]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1B8]
       jmp       near ptr M02_L01
M02_L05:
       mov       rcx,rbx
       call      qword ptr [7FFC82DAE1C8]
       jmp       near ptr M02_L01
       mov       rcx,rbx
       mov       rdx,rsi
       mov       r8d,1
       call      qword ptr [7FFC82DAE1B0]; Precode of System.Lazy`1[[System.__Canon, System.Private.CoreLib]].ExecutionAndPublication(System.LazyHelper, Boolean)
       jmp       near ptr M02_L01
; Total bytes of code 269
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.PersonGetAge()
       push      rbx
       sub       rsp,30
       mov       rbx,rcx
       mov       rdx,[rbx+50]
       mov       rcx,7FFC89D850C8
       call      qword ptr [7FFC89D1ECA0]; DotNetTips.Spargine.Tester.Extensions.PersonExtensions.get_Age[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]](DotNetTips.Spargine.Tester.Models.Common.IPerson`2<System.__Canon,System.__Canon>)
       mov       [rsp+28],rax
       mov       rcx,[rbx+90]
       cmp       [rcx],cl
       lea       rcx,[rsp+28]
       call      qword ptr [7FFC89D1ED78]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.TimeSpan, System.Private.CoreLib]](System.TimeSpan ByRef)
       nop
       add       rsp,30
       pop       rbx
       ret
; Total bytes of code 60
```
```assembly
; DotNetTips.Spargine.Tester.Extensions.PersonExtensions.get_Age[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]](DotNetTips.Spargine.Tester.Models.Common.IPerson`2<System.__Canon,System.__Canon>)
; 				return person.BornOn is { } bornOn ? DateTimeOffset.UtcNow - bornOn : TimeSpan.Zero;
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,50
       xor       eax,eax
       mov       [rsp+28],rax
       mov       [rsp+48],rcx
       mov       rbx,rdx
       mov       rdx,[rcx+18]
       mov       r11,[rdx+18]
       test      r11,r11
       je        near ptr M01_L04
M01_L00:
       mov       rdx,offset MT_DotNetTips.Spargine.Tester.Models.RefTypes.Person
       cmp       [rbx],rdx
       jne       near ptr M01_L05
       add       rbx,40
       movzx     esi,byte ptr [rbx]
       mov       rbx,[rbx+10]
M01_L01:
       test      esi,esi
       je        near ptr M01_L07
       lea       rcx,[rsp+28]
       mov       rax,7FFD85725640
       call      rax
       mov       rsi,[rsp+28]
       mov       rax,28DE9C01B20
       mov       rdi,[rax]
       sub       rsi,[rdi+8]
       cmp       dword ptr [7FFCE95F3B10],0
       jne       short M01_L06
M01_L02:
       mov       eax,0B2D05E00
       cmp       rsi,rax
       jae       short M01_L08
       add       rsi,[rdi+10]
M01_L03:
       mov       rax,3FFFFFFFFFFFFFFF
       and       rax,rsi
       sub       rax,rbx
       add       rsp,50
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M01_L04:
       mov       rdx,7FFC89D66960
       call      qword ptr [7FFC898C7B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M01_L00
M01_L05:
       lea       rdx,[rsp+30]
       mov       rcx,rbx
       call      qword ptr [r11]
       movzx     esi,byte ptr [rsp+30]
       mov       rbx,[rsp+40]
       jmp       near ptr M01_L01
M01_L06:
       call      CORINFO_HELP_POLL_GC
       jmp       short M01_L02
M01_L07:
       xor       eax,eax
       add       rsp,50
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M01_L08:
       call      qword ptr [7FFC89BF6FA0]; System.DateTime.UpdateLeapSecondCacheAndReturnUtcNow()
       mov       rsi,rax
       jmp       short M01_L03
; Total bytes of code 243
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[System.TimeSpan, System.Private.CoreLib]](System.TimeSpan ByRef)
       ret
; Total bytes of code 1
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Tester.BenchmarkTests.RandomDataBenchmark.PersonGetFullName()
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,78
       xor       eax,eax
       mov       [rsp+38],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+40],ymm4
       vmovdqa   xmmword ptr [rsp+60],xmm4
       mov       [rsp+70],rax
       mov       rbx,rcx
       mov       rsi,[rbx+50]
       mov       rcx,27713000C88
       mov       rdi,[rcx]
       mov       rcx,27713000C90
       mov       rbp,[rcx]
       mov       rcx,gs:[58]
       mov       rcx,[rcx+40]
       cmp       dword ptr [rcx+238],3
       jle       near ptr M00_L05
       mov       rcx,[rcx+240]
       mov       rax,[rcx+18]
       test      rax,rax
       je        near ptr M00_L05
M00_L00:
       mov       rcx,[rax+10]
       test      rcx,rcx
       je        near ptr M00_L07
       mov       eax,[rcx+8]
       cmp       eax,4
       jle       near ptr M00_L07
       mov       r14,[rcx+50]
       test      r14,r14
       je        near ptr M00_L07
       xor       eax,eax
       mov       [rcx+50],rax
       cmp       byte ptr [rbp+9D],0
       jne       near ptr M00_L06
M00_L01:
       mov       [rsp+58],r14
       lea       r8,[r14+10]
       mov       edx,[r14+8]
       mov       [rsp+68],r8
       mov       [rsp+70],edx
       xor       r8d,r8d
       mov       [rsp+60],r8d
       mov       byte ptr [rsp+64],0
       mov       rdx,[rsi+20]
       cmp       byte ptr [rsp+64],0
       jne       near ptr M00_L21
       test      rdx,rdx
       je        near ptr M00_L21
       mov       r8d,[rsp+60]
       mov       ecx,[rsp+70]
       cmp       r8d,ecx
       ja        near ptr M00_L23
       mov       rax,[rsp+68]
       mov       r10d,r8d
       lea       rax,[rax+r10*2]
       sub       ecx,r8d
       mov       edi,[rdx+8]
       cmp       edi,ecx
       ja        near ptr M00_L21
       mov       r8d,edi
       add       r8,r8
       add       rdx,0C
       mov       rcx,rax
       call      qword ptr [7FFC89695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       add       edi,[rsp+60]
       mov       [rsp+60],edi
M00_L02:
       lea       rcx,[rsp+50]
       mov       edx,20
       call      qword ptr [7FFC89D069E8]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.Char, System.Private.CoreLib]](Char)
       mov       rdx,[rsi+30]
       cmp       byte ptr [rsp+64],0
       jne       near ptr M00_L22
       test      rdx,rdx
       je        near ptr M00_L22
       mov       r8d,[rsp+60]
       mov       ecx,[rsp+70]
       cmp       r8d,ecx
       ja        near ptr M00_L23
       mov       rax,[rsp+68]
       mov       r10d,r8d
       lea       rax,[rax+r10*2]
       sub       ecx,r8d
       mov       esi,[rdx+8]
       cmp       esi,ecx
       ja        near ptr M00_L22
       mov       r8d,esi
       add       r8,r8
       add       rdx,0C
       mov       rcx,rax
       call      qword ptr [7FFC89695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       add       esi,[rsp+60]
       mov       [rsp+60],esi
M00_L03:
       mov       ecx,[rsp+60]
       cmp       ecx,[rsp+70]
       ja        near ptr M00_L23
       mov       rax,[rsp+68]
       mov       [rsp+38],rax
       mov       [rsp+40],ecx
       lea       rcx,[rsp+38]
       call      System.String.Ctor(System.ReadOnlySpan`1<Char>)
       mov       rsi,rax
       mov       rdx,[rsp+58]
       xor       ecx,ecx
       mov       [rsp+58],rcx
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rsp+68],xmm0
       mov       [rsp+60],ecx
       test      rdx,rdx
       je        short M00_L04
       mov       rcx,27713000C88
       mov       rcx,[rcx]
       xor       r8d,r8d
       call      qword ptr [7FFC8995FB50]; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
M00_L04:
       mov       [rsp+48],rsi
       mov       rbx,[rbx+90]
       mov       rdx,[rsp+48]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
       add       rsp,78
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       ret
M00_L05:
       mov       ecx,3
       call      qword ptr [7FFC89D858D8]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       near ptr M00_L00
M00_L06:
       mov       rcx,r14
       call      qword ptr [7FFC89ADD890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r15d,eax
       mov       r13d,[r14+8]
       mov       rcx,rdi
       call      qword ptr [7FFC89ADD890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       dword ptr [rsp+20],4
       mov       edx,r15d
       mov       r8d,r13d
       mov       rcx,rbp
       call      qword ptr [7FFC89D85F80]
       jmp       near ptr M00_L01
M00_L07:
       mov       rcx,[rdi+10]
       cmp       dword ptr [rcx+8],4
       jle       near ptr M00_L19
       mov       rcx,[rcx+30]
       test      rcx,rcx
       je        near ptr M00_L18
       mov       r14,[rcx+8]
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      qword ptr [7FFC89695740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       cmp       byte ptr [7FFC895DB184],0
       je        short M00_L08
       call      qword ptr [7FFC89D85F98]
       mov       r15d,eax
       jmp       short M00_L10
M00_L08:
       mov       ecx,9
       call      qword ptr [7FFC89D85FB0]
       mov       r15d,[rax+10]
       mov       ecx,9
       call      qword ptr [7FFC89D85FB0]
       lea       ecx,[r15-1]
       mov       [rax+10],ecx
       movzx     eax,r15w
       test      eax,eax
       jne       short M00_L09
       call      qword ptr [7FFC89D85FC8]
       mov       r15d,eax
       jmp       short M00_L10
M00_L09:
       sar       r15d,10
M00_L10:
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      qword ptr [7FFC89695740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       eax,r15d
       xor       edx,edx
       div       dword ptr [7FFC895DB178]
       mov       r15d,edx
       xor       r13d,r13d
       jmp       short M00_L14
M00_L11:
       cmp       r15d,[r14+8]
       jae       near ptr M00_L24
       mov       ecx,r15d
       mov       r12,[r14+rcx*8+10]
       cmp       [r12],r12b
       xor       eax,eax
       mov       [rsp+30],rax
       mov       rcx,r12
       call      qword ptr [7FFC89BEE448]; System.Threading.Monitor.Enter(System.Object)
       mov       rcx,[r12+8]
       mov       eax,[r12+10]
       dec       eax
       cmp       [rcx+8],eax
       jbe       short M00_L12
       mov       edx,eax
       mov       rdx,[rcx+rdx*8+10]
       mov       [rsp+30],rdx
       mov       r8d,eax
       xor       r10d,r10d
       mov       [rcx+r8*8+10],r10
       mov       [r12+10],eax
M00_L12:
       mov       rcx,r12
       call      qword ptr [7FFC89696820]; System.Threading.Monitor.Exit(System.Object)
       mov       r12,[rsp+30]
       test      r12,r12
       jne       short M00_L15
       inc       r15d
       cmp       [r14+8],r15d
       jne       short M00_L13
       xor       r15d,r15d
M00_L13:
       inc       r13d
M00_L14:
       cmp       [r14+8],r13d
       jg        short M00_L11
       jmp       short M00_L16
M00_L15:
       mov       r14,r12
       jmp       short M00_L17
M00_L16:
       xor       r14d,r14d
M00_L17:
       test      r14,r14
       je        short M00_L18
       cmp       byte ptr [rbp+9D],0
       je        near ptr M00_L01
       mov       rcx,r14
       call      qword ptr [7FFC89ADD890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r15d,eax
       mov       r13d,[r14+8]
       mov       rcx,rdi
       call      qword ptr [7FFC89ADD890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       dword ptr [rsp+20],4
       mov       edx,r15d
       mov       r8d,r13d
       mov       rcx,rbp
       call      qword ptr [7FFC89D85F80]
       jmp       near ptr M00_L01
M00_L18:
       mov       edx,100
       mov       rcx,offset MT_System.Char[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r14,rax
       cmp       byte ptr [rbp+9D],0
       je        near ptr M00_L01
       jmp       short M00_L20
M00_L19:
       mov       ecx,100
       mov       rdx,2B7A7E96F28
       call      qword ptr [7FFC898BDB30]; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
       jmp       short M00_L18
M00_L20:
       mov       rcx,r14
       call      qword ptr [7FFC89ADD890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r15d,eax
       mov       rcx,rdi
       call      qword ptr [7FFC89ADD890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       edx,r15d
       mov       r8d,100
       mov       rcx,rbp
       call      qword ptr [7FFC89D85F80]
       mov       rcx,rdi
       call      qword ptr [7FFC89ADD890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       mov       rcx,[rdi+10]
       mov       edx,1
       mov       r8d,2
       cmp       dword ptr [rcx+8],4
       cmovg     edx,r8d
       mov       dword ptr [rsp+20],0FFFFFFFF
       mov       [rsp+28],edx
       mov       rcx,rbp
       mov       edx,r15d
       mov       r8d,100
       call      qword ptr [7FFC89D85FE0]
       jmp       near ptr M00_L01
M00_L21:
       lea       rcx,[rsp+50]
       call      qword ptr [7FFC89D85E78]
       jmp       near ptr M00_L02
M00_L22:
       lea       rcx,[rsp+50]
       call      qword ptr [7FFC89D85E78]
       jmp       near ptr M00_L03
M00_L23:
       call      qword ptr [7FFC89807198]
       int       3
M00_L24:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1227
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rcx
       sub       rax,rdx
       cmp       rax,r8
       jb        near ptr M01_L10
       mov       rax,rdx
       sub       rax,rcx
       cmp       rax,r8
       jb        near ptr M01_L10
       lea       rax,[rdx+r8]
       lea       r10,[rcx+r8]
       cmp       r8,10
       ja        short M01_L01
       test      r8b,18
       je        short M01_L05
       mov       r8,[rdx]
       mov       [rcx],r8
       mov       rdx,[rax-8]
       mov       [r10-8],rdx
M01_L00:
       vzeroupper
       ret
M01_L01:
       cmp       r8,40
       ja        short M01_L07
M01_L02:
       vmovups   xmm0,[rdx]
       vmovups   [rcx],xmm0
       cmp       r8,20
       ja        short M01_L04
M01_L03:
       vmovups   xmm0,[rax-10]
       vmovups   [r10-10],xmm0
       jmp       short M01_L00
M01_L04:
       vmovups   xmm0,[rdx+10]
       vmovups   [rcx+10],xmm0
       cmp       r8,30
       jbe       short M01_L03
       vmovups   xmm0,[rdx+20]
       vmovups   [rcx+20],xmm0
       jmp       short M01_L03
M01_L05:
       test      r8b,4
       je        short M01_L06
       mov       r8d,[rdx]
       mov       [rcx],r8d
       mov       edx,[rax-4]
       mov       [r10-4],edx
       jmp       short M01_L00
M01_L06:
       test      r8,r8
       je        short M01_L00
       movzx     edx,byte ptr [rdx]
       mov       [rcx],dl
       test      r8b,2
       je        short M01_L00
       movsx     r8,word ptr [rax-2]
       mov       [r10-2],r8w
       jmp       short M01_L00
M01_L07:
       cmp       r8,800
       ja        short M01_L11
       cmp       r8,100
       jb        short M01_L08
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
M01_L08:
       mov       r9,r8
       shr       r9,6
M01_L09:
       vmovdqu   ymm0,ymmword ptr [rdx]
       vmovdqu   ymmword ptr [rcx],ymm0
       vmovdqu   ymm0,ymmword ptr [rdx+20]
       vmovdqu   ymmword ptr [rcx+20],ymm0
       add       rcx,40
       add       rdx,40
       dec       r9
       jne       short M01_L09
       and       r8,3F
       cmp       r8,10
       ja        near ptr M01_L02
       jmp       near ptr M01_L03
M01_L10:
       cmp       rcx,rdx
       jne       short M01_L11
       cmp       [rdx],dl
       jmp       near ptr M01_L00
M01_L11:
       cmp       [rcx],cl
       cmp       [rdx],dl
       vzeroupper
       jmp       qword ptr [7FFC896966E8]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 319
```
```assembly
; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.Char, System.Private.CoreLib]](Char)
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       esi,edx
       cmp       byte ptr [rbx+14],0
       jne       short M02_L01
M02_L00:
       movzx     edi,si
       lea       rcx,[rbx+18]
       mov       eax,[rbx+10]
       mov       edx,[rcx+8]
       cmp       eax,edx
       ja        short M02_L03
       mov       rcx,[rcx]
       mov       r8d,eax
       lea       rbp,[rcx+r8*2]
       sub       edx,eax
       je        short M02_L02
       mov       [rbp],di
       inc       dword ptr [rbx+10]
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M02_L01:
       movzx     edx,si
       mov       rcx,rbx
       xor       r8d,r8d
       add       rsp,28
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       jmp       qword ptr [7FFC89D862F8]
M02_L02:
       mov       rcx,rbx
       call      qword ptr [7FFC89D07168]
       jmp       short M02_L00
M02_L03:
       call      qword ptr [7FFC89807198]
       int       3
; Total bytes of code 107
```
```assembly
; System.String.Ctor(System.ReadOnlySpan`1<Char>)
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,[rcx]
       mov       esi,[rcx+8]
       test      esi,esi
       je        short M03_L00
       mov       edx,esi
       mov       rcx,offset MT_System.String
       call      00007FFCE9334D30
       mov       rdi,rax
       cmp       [rdi],dil
       lea       rcx,[rdi+0C]
       mov       r8d,esi
       add       r8,r8
       mov       rdx,rbx
       call      qword ptr [7FFC89695818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       mov       rax,rdi
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M03_L00:
       mov       rax,2B7A7E90008
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
; Total bytes of code 88
```
```assembly
; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].Return(Char[], Boolean)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,48
       mov       rdi,rcx
       mov       rbx,rdx
       mov       esi,r8d
       test      rbx,rbx
       je        near ptr M04_L05
       mov       ebp,[rbx+8]
       lea       ecx,[rbp-1]
       or        ecx,0F
       xor       r14d,r14d
       lzcnt     r14d,ecx
       xor       r14d,1F
       add       r14d,0FFFFFFFD
       mov       rcx,gs:[58]
       mov       rcx,[rcx+40]
       cmp       dword ptr [rcx+238],3
       jle       near ptr M04_L06
       mov       rcx,[rcx+240]
       mov       rax,[rcx+18]
       test      rax,rax
       je        near ptr M04_L06
M04_L00:
       mov       r15,[rax+10]
       test      r15,r15
       je        near ptr M04_L07
M04_L01:
       xor       r13d,r13d
       mov       r12d,1
       cmp       [r15+8],r14d
       jbe       short M04_L03
       mov       r13d,1
       test      sil,sil
       jne       near ptr M04_L08
M04_L02:
       mov       ecx,10
       shlx      ecx,ecx,r14d
       cmp       ebp,ecx
       jne       near ptr M04_L09
       mov       ecx,r14d
       shl       rcx,4
       lea       rsi,[r15+rcx+10]
       mov       r15,[rsi]
       mov       rcx,rsi
       mov       rdx,rbx
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rsi+8],ecx
       test      r15,r15
       jne       near ptr M04_L10
M04_L03:
       mov       rcx,27713000C90
       mov       rsi,[rcx]
       cmp       byte ptr [rsi+9D],0
       jne       near ptr M04_L25
M04_L04:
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
M04_L05:
       mov       ecx,2
       call      qword ptr [7FFC898BC228]
       int       3
M04_L06:
       mov       ecx,3
       call      qword ptr [7FFC89D858D8]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       near ptr M04_L00
M04_L07:
       mov       rcx,rdi
       call      qword ptr [7FFC898BCE88]; System.Buffers.SharedArrayPool`1[[System.Char, System.Private.CoreLib]].InitializeTlsBucketsAndTrimming()
       mov       r15,rax
       jmp       near ptr M04_L01
M04_L08:
       mov       rcx,rbx
       call      qword ptr [7FFC89D86058]
       jmp       near ptr M04_L02
M04_L09:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       call      qword ptr [7FFC89D86070]
       mov       rbx,rax
       mov       ecx,29B
       mov       rdx,7FFC895D4000
       call      qword ptr [7FFC898B7798]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rbp
       call      qword ptr [7FFC89A26388]
       mov       rcx,rbp
       call      CORINFO_HELP_THROW
       int       3
M04_L10:
       mov       rcx,[rdi+10]
       cmp       r14d,[rcx+8]
       jae       near ptr M04_L28
       mov       edx,r14d
       mov       rax,[rcx+rdx*8+10]
       test      rax,rax
       jne       short M04_L11
       mov       rcx,rdi
       mov       edx,r14d
       call      qword ptr [7FFC89D86088]
M04_L11:
       mov       r12,[rax+8]
       mov       rcx,offset MT_System.Threading.ProcessorIdCache
       call      qword ptr [7FFC89695740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       cmp       byte ptr [7FFC895DB184],0
       je        short M04_L12
       call      qword ptr [7FFC89D85F98]
       mov       esi,eax
       jmp       short M04_L14
M04_L12:
       mov       ecx,9
       call      qword ptr [7FFC89D85FB0]
       mov       esi,[rax+10]
       mov       ecx,9
       call      qword ptr [7FFC89D85FB0]
       lea       ecx,[rsi-1]
       mov       [rax+10],ecx
       movzx     eax,si
       test      eax,eax
       jne       short M04_L13
       call      qword ptr [7FFC89D85FC8]
       mov       esi,eax
       jmp       short M04_L14
M04_L13:
       sar       esi,10
M04_L14:
       mov       rcx,offset MT_System.Buffers.SharedArrayPoolStatics
       call      qword ptr [7FFC89695740]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       eax,esi
       xor       edx,edx
       div       dword ptr [7FFC895DB178]
       mov       esi,edx
       xor       eax,eax
       jmp       near ptr M04_L21
M04_L15:
       cmp       esi,[r12+8]
       jae       near ptr M04_L28
       mov       ecx,esi
       mov       rdx,[r12+rcx*8+10]
       mov       [rsp+30],rdx
       cmp       [rdx],dl
       xor       r8d,r8d
       mov       [rsp+3C],r8d
       mov       rcx,rdx
       call      qword ptr [7FFC89BEE448]; System.Threading.Monitor.Enter(System.Object)
       mov       rax,[rsp+30]
       mov       rcx,[rax+8]
       mov       r8d,[rax+10]
       mov       [rsp+38],r8d
       cmp       [rcx+8],r8d
       jbe       short M04_L17
       test      r8d,r8d
       jne       short M04_L18
       xor       edx,edx
       mov       [rax+14],edx
M04_L16:
       mov       edx,r8d
       lea       rcx,[rcx+rdx*8+10]
       mov       rdx,r15
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[rsp+38]
       inc       ecx
       mov       rax,[rsp+30]
       mov       [rax+10],ecx
       mov       dword ptr [rsp+3C],1
M04_L17:
       mov       rcx,rax
       call      qword ptr [7FFC89696820]; System.Threading.Monitor.Exit(System.Object)
       cmp       dword ptr [rsp+3C],0
       je        short M04_L19
       jmp       short M04_L22
M04_L18:
       jmp       short M04_L16
M04_L19:
       inc       esi
       cmp       [r12+8],esi
       jne       short M04_L20
       xor       esi,esi
M04_L20:
       mov       eax,[rsp+40]
       inc       eax
M04_L21:
       mov       [rsp+40],eax
       cmp       [r12+8],eax
       jg        near ptr M04_L15
       jmp       short M04_L23
M04_L22:
       mov       r12d,1
       jmp       short M04_L24
M04_L23:
       xor       r12d,r12d
M04_L24:
       jmp       near ptr M04_L03
M04_L25:
       test      ebp,ebp
       je        near ptr M04_L04
       mov       rcx,rbx
       call      qword ptr [7FFC89ADD890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r15d,eax
       mov       [rsp+44],ebp
       cmp       [rdi],dil
       mov       rcx,rdi
       call      qword ptr [7FFC89ADD890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       [rsp+20],eax
       mov       rcx,rsi
       mov       r8d,r15d
       mov       r9d,[rsp+44]
       mov       edx,3
       call      qword ptr [7FFC89D860A0]
       test      r12d,r13d
       jne       near ptr M04_L04
       mov       rcx,rbx
       call      qword ptr [7FFC89ADD890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       ebx,eax
       mov       rcx,rdi
       call      qword ptr [7FFC89ADD890]; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       mov       r9d,eax
       test      r13d,r13d
       jne       short M04_L26
       mov       ecx,0FFFFFFFF
       mov       edx,1
       jmp       short M04_L27
M04_L26:
       mov       ecx,r14d
       xor       edx,edx
M04_L27:
       mov       [rsp+20],ecx
       mov       [rsp+28],edx
       mov       rcx,rsi
       mov       edx,ebx
       mov       r8d,ebp
       call      qword ptr [7FFC89D860B8]
       jmp       near ptr M04_L04
M04_L28:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 877
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       push      rbx
       sub       rsp,20
       mov       ebx,ecx
       call      qword ptr [7FFC82DA1D20]; Precode of System.Threading.Thread.GetThreadStaticsBase()
       mov       ecx,ebx
       and       ecx,0FFFFFF
       mov       edx,ecx
       mov       r8d,ebx
       sar       r8d,18
       jne       short M05_L01
       cmp       [rax],ecx
       jle       short M05_L03
       mov       rax,[rax+8]
       cmp       [rax],al
       add       edx,0FFFFFFFE
       movsxd    rcx,edx
       mov       rax,[rax+rcx*8+10]
       test      rax,rax
       je        short M05_L03
M05_L00:
       add       rsp,20
       pop       rbx
       ret
M05_L01:
       mov       ecx,ebx
       sar       ecx,18
       cmp       ecx,2
       jne       short M05_L02
       movsxd    rcx,edx
       add       rax,rcx
       jmp       short M05_L00
M05_L02:
       cmp       [rax+4],edx
       jle       short M05_L03
       mov       rcx,[rax+10]
       movsxd    rax,edx
       mov       rcx,[rcx+rax*8]
       test      rcx,rcx
       je        short M05_L03
       mov       rax,[rcx]
       test      rax,rax
       je        short M05_L03
       jmp       short M05_L00
M05_L03:
       mov       ecx,ebx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
; Total bytes of code 130
```
```assembly
; System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(System.Object)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       mov       rcx,rbx
       call      qword ptr [7FFC82DA4DD0]
       test      eax,eax
       je        short M06_L00
       add       rsp,20
       pop       rbx
       ret
M06_L00:
       mov       rcx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
; Total bytes of code 45
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-10]
       mov       rdx,rax
       test      dl,1
       jne       short M07_L00
       ret
M07_L00:
       jmp       qword ptr [7FFC898BE2B0]; System.Runtime.CompilerServices.StaticsHelpers.GetNonGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; System.Threading.Monitor.Enter(System.Object)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       test      rbx,rbx
       je        short M08_L01
       mov       rcx,rbx
       call      qword ptr [7FFC82DA1BE0]
       test      eax,eax
       je        short M08_L00
       add       rsp,20
       pop       rbx
       ret
M08_L00:
       mov       rcx,rbx
       lea       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       add       rsp,20
       pop       rbx
       jmp       qword ptr [rax]
M08_L01:
       xor       ecx,ecx
       call      qword ptr [7FFC82D9C210]
       int       3
; Total bytes of code 59
```
```assembly
; System.Threading.Monitor.Exit(System.Object)
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
       test      rbx,rbx
       je        short M09_L00
       mov       rcx,rbx
       call      00007FFCE933DAD0
       test      eax,eax
       jne       short M09_L01
       add       rsp,20
       pop       rbx
       ret
M09_L00:
       xor       ecx,ecx
       call      qword ptr [7FFC89D855C0]
       int       3
M09_L01:
       mov       ecx,eax
       mov       rdx,rbx
       add       rsp,20
       pop       rbx
       jmp       qword ptr [7FFC89D856E0]
; Total bytes of code 56
```
```assembly
; System.ArgumentOutOfRangeException.ThrowIfNegative[[System.Int32, System.Private.CoreLib]](Int32, System.String)
       sub       rsp,28
       test      ecx,ecx
       jl        short M10_L00
       add       rsp,28
       ret
M10_L00:
       call      qword ptr [7FFC82DB1910]
       int       3
; Total bytes of code 20
```

