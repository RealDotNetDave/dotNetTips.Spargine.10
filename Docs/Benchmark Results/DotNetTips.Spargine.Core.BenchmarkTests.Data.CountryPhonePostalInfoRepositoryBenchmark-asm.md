## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Data.CountryPhonePostalInfoRepositoryBenchmark.ValidatePostalCode()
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
       mov       [rbp-58],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-50],ymm4
       mov       [rbp+10],rcx
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Data.CountryPhonePostalInfoRepository+<>c__DisplayClass2_0
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,1CFB64F13F0
       mov       [rbx+8],rcx
       mov       rdx,[rbx+8]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       call      qword ptr [7FFE190570D8]; DotNetTips.Spargine.Core.Data.CountryPhonePostalInfoRepository.GetCountryPhonePostalInfo()
       mov       rsi,rax
       mov       rcx,[rbx+8]
       mov       ecx,[rcx+8]
       cmp       ecx,2
       je        near ptr M00_L42
       cmp       ecx,3
       je        near ptr M00_L43
       test      rsi,rsi
       je        near ptr M00_L44
       mov       rdi,offset MT_DotNetTips.Spargine.Core.Data.Models.CountryPhonePostalInfo[]
       cmp       [rsi],rdi
       je        near ptr M00_L36
       mov       rcx,offset MT_System.Collections.Generic.List<DotNetTips.Spargine.Core.Data.Models.CountryPhonePostalInfo>
       cmp       [rsi],rcx
       je        near ptr M00_L35
       mov       rcx,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Core.Data.Models.CountryPhonePostalInfo>
       cmp       [rsi],rcx
       jne       near ptr M00_L50
       mov       rcx,[rsi+8]
       cmp       [rcx],rdi
       jne       near ptr M00_L46
       mov       r14d,[rcx+8]
       test      r14d,r14d
       je        near ptr M00_L49
M00_L00:
       mov       rsi,[rsi+8]
       cmp       [rsi],rdi
       jne       near ptr M00_L48
       mov       edi,[rsi+8]
       test      edi,edi
       jne       near ptr M00_L41
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Core.Data.Models.CountryPhonePostalInfo>
       test      byte ptr [7FFE190A6AD8],1
       je        near ptr M00_L47
M00_L01:
       mov       rcx,18F37400448
       mov       r14,[rcx]
M00_L02:
       mov       [rbp-60],r14
       cmp       qword ptr [rbp-60],0
       je        near ptr M00_L11
       mov       r14,[rbp-60]
       mov       rsi,[r14]
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Core.Data.Models.CountryPhonePostalInfo>
       cmp       rsi,rcx
       jne       near ptr M00_L11
       jmp       short M00_L05
M00_L03:
       xor       eax,eax
M00_L04:
       test      eax,eax
       jne       near ptr M00_L23
M00_L05:
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       near ptr M00_L16
       mov       [r14+8],eax
       mov       r10d,[r14+8]
       cmp       r10d,[r14+0C]
       jae       near ptr M00_L21
       mov       rdi,[r14+10]
       cmp       r10d,[rdi+8]
       jae       near ptr M00_L22
       mov       ecx,r10d
       mov       r15,[rdi+rcx*8+10]
       mov       rcx,[r15+18]
       mov       r13,[rbx+8]
       cmp       rcx,r13
       je        near ptr M00_L15
       test      rcx,rcx
       je        short M00_L03
       test      r13,r13
       je        short M00_L03
       mov       edx,[rcx+8]
       cmp       edx,[r13+8]
       jne       short M00_L03
       add       rcx,0C
       lea       rdx,[r13+0C]
       mov       r8d,[r13+8]
       cmp       r8d,8
       jl        short M00_L07
       cmp       r8d,10
       jl        short M00_L06
       call      qword ptr [7FFE190E7348]
       jmp       short M00_L08
M00_L06:
       call      qword ptr [7FFE1905D710]; System.Globalization.Ordinal.EqualsIgnoreCase_Vector[[System.Runtime.Intrinsics.Vector128`1[[System.UInt16, System.Private.CoreLib]], System.Private.CoreLib]](Char ByRef, Char ByRef, Int32)
       jmp       short M00_L08
M00_L07:
       call      qword ptr [7FFE190E7360]
M00_L08:
       jmp       near ptr M00_L04
M00_L09:
       xor       eax,eax
M00_L10:
       test      eax,eax
       jne       near ptr M00_L23
M00_L11:
       mov       r14,[rbp-60]
       mov       rsi,[r14]
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Core.Data.Models.CountryPhonePostalInfo>
       cmp       rsi,rcx
       jne       near ptr M00_L17
       mov       eax,[r14+8]
       inc       eax
       cmp       eax,[r14+0C]
       jae       near ptr M00_L18
       mov       [r14+8],eax
       mov       ecx,[r14+8]
       cmp       ecx,[r14+0C]
       jae       near ptr M00_L21
       mov       rdi,[r14+10]
       mov       r10d,[r14+8]
       cmp       r10d,[rdi+8]
       jae       near ptr M00_L22
       mov       ecx,r10d
       mov       r15,[rdi+rcx*8+10]
       mov       rcx,[r15+18]
       mov       r13,[rbx+8]
       cmp       rcx,r13
       je        near ptr M00_L20
       test      rcx,rcx
       je        short M00_L09
       test      r13,r13
       je        short M00_L09
       mov       edx,[rcx+8]
       cmp       edx,[r13+8]
       jne       near ptr M00_L09
       add       rcx,0C
       lea       rdx,[r13+0C]
       mov       r8d,[r13+8]
       cmp       r8d,8
       jl        short M00_L13
       cmp       r8d,10
       jl        short M00_L12
       call      qword ptr [7FFE190E7348]
       jmp       short M00_L14
M00_L12:
       call      qword ptr [7FFE1905D710]; System.Globalization.Ordinal.EqualsIgnoreCase_Vector[[System.Runtime.Intrinsics.Vector128`1[[System.UInt16, System.Private.CoreLib]], System.Private.CoreLib]](Char ByRef, Char ByRef, Int32)
       jmp       short M00_L14
M00_L13:
       call      qword ptr [7FFE190E7360]
M00_L14:
       jmp       near ptr M00_L10
M00_L15:
       mov       eax,1
       jmp       near ptr M00_L04
M00_L16:
       mov       ecx,[r14+0C]
       mov       [r14+8],ecx
       jmp       near ptr M00_L51
M00_L17:
       mov       rcx,r14
       mov       r11,7FFE18980940
       call      qword ptr [r11]
       test      eax,eax
       jne       short M00_L19
       jmp       near ptr M00_L51
M00_L18:
       mov       ecx,[r14+0C]
       mov       [r14+8],ecx
       jmp       near ptr M00_L51
M00_L19:
       mov       rcx,r14
       mov       r11,7FFE18980948
       call      qword ptr [r11]
       mov       r15,rax
       mov       rcx,rbx
       mov       rdx,r15
       mov       rax,offset DotNetTips.Spargine.Core.Data.CountryPhonePostalInfoRepository+<>c__DisplayClass2_0.<GetCountryPhonePostalInfo>b__2(DotNetTips.Spargine.Core.Data.Models.CountryPhonePostalInfo)
       call      rax
       jmp       near ptr M00_L10
M00_L20:
       mov       eax,1
       jmp       near ptr M00_L10
M00_L21:
       mov       ecx,[r14+8]
       call      qword ptr [7FFE190E72A0]
       int       3
M00_L22:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L23:
       mov       rsi,[r14]
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Core.Data.Models.CountryPhonePostalInfo>
       cmp       rsi,rcx
       jne       near ptr M00_L52
M00_L24:
       test      r15,r15
       je        near ptr M00_L53
       mov       rbx,[r15+30]
M00_L25:
       test      rbx,rbx
       je        near ptr M00_L54
       cmp       dword ptr [rbx+8],0
       je        near ptr M00_L54
       mov       rsi,1CFB64F1420
       xor       edi,edi
M00_L26:
       cmp       edi,0A
       jae       near ptr M00_L60
       movzx     ecx,word ptr [rsi+rdi*2+0C]
       cmp       ecx,100
       jge       near ptr M00_L55
       mov       rax,7FFE69FD6C20
       test      byte ptr [rax+rcx],80
       jne       near ptr M00_L56
M00_L27:
       mov       rcx,rbx
       call      qword ptr [7FFE1905D728]; System.Text.RegularExpressions.RegexCache.GetOrAdd(System.String)
       mov       rbx,rax
       mov       edi,0A
       xor       ecx,ecx
       test      byte ptr [rbx+40],40
       cmove     edi,ecx
       mov       [rbp-68],rbx
       cmp       edi,0A
       ja        near ptr M00_L58
       lea       rcx,[rbx+30]
       xor       eax,eax
       mov       r14,rax
       xchg      r14,[rcx]
       test      r14,r14
       je        near ptr M00_L59
M00_L28:
       mov       [rbp-70],r14
       mov       rdx,[rbx+48]
       mov       rcx,r14
       cmp       [rcx],ecx
       call      qword ptr [7FFE18FDE130]; System.Text.RegularExpressions.RegexRunner.InitializeTimeout(System.TimeSpan)
       mov       [r14+8],rsi
       add       rsi,0C
       mov       [rbp-58],rsi
       mov       dword ptr [rbp-50],0A
       xor       r8d,r8d
       mov       [rsp+20],r8d
       lea       r8,[rbp-58]
       mov       rdx,rbx
       mov       rcx,r14
       mov       r9d,edi
       cmp       [rcx],ecx
       call      qword ptr [7FFE18FDE148]; System.Text.RegularExpressions.RegexRunner.InitializeForScan(System.Text.RegularExpressions.Regex, System.ReadOnlySpan`1<Char>, Int32, System.Text.RegularExpressions.RegexRunnerMode)
       mov       [rbp-58],rsi
       mov       dword ptr [rbp-50],0A
       lea       rdx,[rbp-58]
       mov       rcx,r14
       mov       rax,[r14]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       mov       rsi,[r14+28]
       mov       rcx,[rsi+50]
       cmp       dword ptr [rcx+8],0
       jbe       short M00_L31
       cmp       dword ptr [rcx+10],0
       jg        short M00_L30
       xor       ecx,ecx
       mov       [rsi+8],rcx
       test      byte ptr [7FFE19027F18],1
       je        short M00_L32
M00_L29:
       mov       rcx,18F37400430
       mov       rdi,[rcx]
       jmp       short M00_L33
M00_L30:
       xor       ecx,ecx
       mov       [rsi+8],rcx
       xor       edi,edi
       jmp       short M00_L33
M00_L31:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L32:
       mov       rcx,offset MT_System.Text.RegularExpressions.Match
       call      qword ptr [7FFE18A35728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       short M00_L29
M00_L33:
       xor       ecx,ecx
       mov       [r14+8],rcx
       lea       rcx,[rbx+30]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       test      rdi,rdi
       jne       near ptr M00_L57
       mov       ebx,2
M00_L34:
       mov       [rbp-48],ebx
       mov       rcx,[rbp+10]
       mov       rcx,[rcx+90]
       cmp       [rcx],cl
       lea       rcx,[rbp-48]
       call      qword ptr [7FFE1905EC58]; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[DotNetTips.Spargine.Core.Data.PostalCodeState, DotNetTips.Spargine.10.Core]](DotNetTips.Spargine.Core.Data.PostalCodeState ByRef)
       nop
       add       rsp,70
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L35:
       mov       r15d,[rsi+10]
       mov       r14,[rsi+8]
       cmp       [r14+8],r15d
       jb        near ptr M00_L45
       add       r14,10
       jmp       short M00_L37
M00_L36:
       lea       r14,[rsi+10]
       mov       r15d,[rsi+8]
M00_L37:
       xor       esi,esi
       cmp       esi,r15d
       jge       short M00_L39
M00_L38:
       mov       rdi,[r14+rsi*8]
       mov       rcx,rbx
       mov       rdx,rdi
       mov       rax,offset DotNetTips.Spargine.Core.Data.CountryPhonePostalInfoRepository+<>c__DisplayClass2_0.<GetCountryPhonePostalInfo>b__2(DotNetTips.Spargine.Core.Data.Models.CountryPhonePostalInfo)
       call      rax
       test      eax,eax
       jne       short M00_L40
       inc       esi
       cmp       esi,r15d
       jl        short M00_L38
M00_L39:
       xor       r15d,r15d
       jmp       near ptr M00_L24
M00_L40:
       mov       r15,rdi
       jmp       near ptr M00_L24
M00_L41:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Core.Data.Models.CountryPhonePostalInfo>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       dword ptr [r14+8],0FFFFFFFF
       mov       [r14+0C],edi
       lea       rcx,[r14+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L02
M00_L42:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Core.Data.Models.CountryPhonePostalInfo, System.Boolean>
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       rcx,r15
       mov       rdx,rbx
       mov       r8,7FFE19053078
       call      qword ptr [7FFE18A36BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       lea       r9,[rbp-38]
       mov       rdx,rsi
       mov       r8,r15
       mov       rcx,7FFE190A68A8
       call      qword ptr [7FFE19054018]; System.Linq.Enumerable.TryGetFirst[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,Boolean>, Boolean ByRef)
       mov       r15,rax
       jmp       near ptr M00_L24
M00_L43:
       mov       rcx,offset MT_System.Func<DotNetTips.Spargine.Core.Data.Models.CountryPhonePostalInfo, System.Boolean>
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       rcx,r15
       mov       rdx,rbx
       mov       r8,7FFE19053090
       call      qword ptr [7FFE18A36BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       lea       r9,[rbp-40]
       mov       rdx,rsi
       mov       r8,r15
       mov       rcx,7FFE190A68A8
       call      qword ptr [7FFE19054018]; System.Linq.Enumerable.TryGetFirst[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,Boolean>, Boolean ByRef)
       mov       r15,rax
       jmp       near ptr M00_L24
M00_L44:
       mov       ecx,11
       call      qword ptr [7FFE18C57E88]
       int       3
M00_L45:
       call      qword ptr [7FFE18C57A38]
       int       3
M00_L46:
       mov       r11,7FFE18980958
       call      qword ptr [r11]
       mov       r14d,eax
       test      r14d,r14d
       je        short M00_L49
       jmp       near ptr M00_L00
M00_L47:
       call      qword ptr [7FFE18A35728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M00_L01
M00_L48:
       mov       rcx,rsi
       mov       r11,7FFE18980960
       call      qword ptr [r11]
       mov       r14,rax
       jmp       near ptr M00_L02
M00_L49:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Core.Data.Models.CountryPhonePostalInfo>
       call      qword ptr [7FFE18A35728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,18F37400448
       mov       r14,[rcx]
       jmp       near ptr M00_L02
M00_L50:
       mov       rcx,rsi
       mov       r11,7FFE18980938
       call      qword ptr [r11]
       mov       r14,rax
       jmp       near ptr M00_L02
M00_L51:
       call      M00_L61
       jmp       near ptr M00_L39
M00_L52:
       mov       rcx,r14
       mov       r11,7FFE18980950
       call      qword ptr [r11]
       jmp       near ptr M00_L24
M00_L53:
       xor       ebx,ebx
       jmp       near ptr M00_L25
M00_L54:
       mov       ebx,1
       jmp       near ptr M00_L34
M00_L55:
       call      qword ptr [7FFE190E78D0]
       test      eax,eax
       je        near ptr M00_L27
M00_L56:
       inc       edi
       cmp       edi,0A
       jl        near ptr M00_L26
M00_L57:
       xor       ebx,ebx
       jmp       near ptr M00_L34
M00_L58:
       mov       ecx,0E
       xor       edx,edx
       call      qword ptr [7FFE190E7960]
       int       3
M00_L59:
       mov       rcx,[rbx+10]
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       mov       r14,rax
       jmp       near ptr M00_L28
M00_L60:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M00_L61:
       sub       rsp,28
       cmp       qword ptr [rbp-60],0
       je        short M00_L62
       mov       r14,[rbp-60]
       mov       rsi,[r14]
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Core.Data.Models.CountryPhonePostalInfo>
       cmp       rsi,rcx
       je        short M00_L62
       mov       rcx,r14
       mov       r11,7FFE18980950
       call      qword ptr [r11]
M00_L62:
       nop
       add       rsp,28
       ret
       sub       rsp,28
       xor       ecx,ecx
       mov       rdx,[rbp-70]
       mov       [rdx+8],rcx
       mov       rax,[rbp-68]
       lea       rcx,[rax+30]
       call      CORINFO_HELP_ASSIGN_REF
       nop
       add       rsp,28
       ret
; Total bytes of code 1841
```
```assembly
; DotNetTips.Spargine.Core.Data.CountryPhonePostalInfoRepository.GetCountryPhonePostalInfo()
; 		_countries ??= DeserializeCountryPhonePostalInfo();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		return _countries;
; 		^^^^^^^^^^^^^^^^^^
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,30
       lea       rbp,[rsp+40]
       xor       edx,edx
       mov       [rbp-18],rdx
       lea       rdx,[rbp-18]
       mov       rbx,1CFB64F1488
       mov       rcx,rbx
       call      qword ptr [7FFE18A35998]; System.Threading.Monitor.Enter(System.Object, Boolean ByRef)
       mov       rsi,18F37400220
       cmp       qword ptr [rsi],0
       je        short M01_L01
M01_L00:
       mov       rsi,[rsi]
       lea       rdx,[rbp-18]
       mov       rcx,rbx
       call      qword ptr [7FFE18A359B0]; System.Threading.Monitor.ExitIfLockTaken(System.Object, Boolean ByRef)
       jmp       short M01_L02
M01_L01:
       call      qword ptr [7FFE190570F0]; DotNetTips.Spargine.Core.Data.CountryPhonePostalInfoRepository.DeserializeCountryPhonePostalInfo()
       mov       rdx,rax
       mov       rcx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M01_L00
M01_L02:
       mov       rax,rsi
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       sub       rsp,28
       lea       rdx,[rbp-18]
       mov       rbx,1CFB64F1488
       mov       rcx,rbx
       call      qword ptr [7FFE18A359B0]; System.Threading.Monitor.ExitIfLockTaken(System.Object, Boolean ByRef)
       nop
       add       rsp,28
       ret
; Total bytes of code 138
```
```assembly
; System.Globalization.Ordinal.EqualsIgnoreCase_Vector[[System.Runtime.Intrinsics.Vector128`1[[System.UInt16, System.Private.CoreLib]], System.Private.CoreLib]](Char ByRef, Char ByRef, Int32)
       push      rsi
       push      rbx
       sub       rsp,178
       vmovaps   [rsp+160],xmm6
       movsxd    r9,r8d
       lea       rax,[r9-8]
       xor       r10d,r10d
       vbroadcastss xmm0,dword ptr [7FFE18ADEED0]
       vbroadcastss xmm1,dword ptr [7FFE18ADEED4]
       vbroadcastss xmm2,dword ptr [7FFE18ADEED8]
M02_L00:
       vmovups   xmm3,[rcx+r10*2]
       vmovups   xmm4,[rdx+r10*2]
       vpor      xmm5,xmm3,xmm4
       vpand     xmm5,xmm5,xmm2
       vmovaps   [rsp+150],xmm5
       vxorps    xmm5,xmm5,xmm5
       vmovaps   [rsp+140],xmm5
       mov       r8,[rsp+150]
       mov       [rsp+128],r8
       mov       r8,[rsp+140]
       mov       [rsp+120],r8
       xor       r8d,r8d
       movzx     r11d,word ptr [rsp+128]
       cmp       r11w,[rsp+120]
       jne       short M02_L02
M02_L01:
       inc       r8d
       cmp       r8d,4
       jge       near ptr M02_L07
       lea       r11,[rsp+128]
       movsxd    rbx,r8d
       movzx     r11d,word ptr [r11+rbx*2]
       lea       rsi,[rsp+120]
       cmp       r11w,[rsi+rbx*2]
       je        short M02_L01
M02_L02:
       vpand     xmm2,xmm2,xmm3
       vmovaps   [rsp+0B0],xmm2
       vxorps    xmm0,xmm0,xmm0
       vmovaps   [rsp+0A0],xmm0
       mov       rax,[rsp+0B0]
       mov       [rsp+88],rax
       mov       rax,[rsp+0A0]
       mov       [rsp+80],rax
       xor       eax,eax
       movzx     r8d,word ptr [rsp+88]
       cmp       r8w,[rsp+80]
       jne       short M02_L04
M02_L03:
       inc       eax
       cmp       eax,4
       jge       near ptr M02_L20
       lea       r8,[rsp+88]
       movsxd    r11,eax
       movzx     r8d,word ptr [r8+r11*2]
       lea       rbx,[rsp+80]
       cmp       r8w,[rbx+r11*2]
       je        short M02_L03
M02_L04:
       vbroadcastss xmm2,dword ptr [7FFE18ADEED8]
       vpand     xmm0,xmm2,xmm4
       vmovaps   [rsp+60],xmm0
       vxorps    xmm0,xmm0,xmm0
       vmovaps   [rsp+50],xmm0
       mov       rax,[rsp+60]
       mov       [rsp+38],rax
       mov       rax,[rsp+50]
       mov       [rsp+30],rax
       movzx     eax,word ptr [rsp+38]
       cmp       ax,[rsp+30]
       jne       near ptr M02_L24
       movzx     eax,word ptr [rsp+3A]
       cmp       ax,[rsp+32]
       jne       near ptr M02_L24
       movzx     eax,word ptr [rsp+3C]
       cmp       ax,[rsp+34]
       jne       near ptr M02_L24
       movzx     eax,word ptr [rsp+3E]
       cmp       ax,[rsp+36]
       jne       near ptr M02_L24
       vxorps    xmm0,xmm0,xmm0
       vmovaps   [rsp+40],xmm0
       mov       rax,[rsp+68]
       mov       [rsp+28],rax
       mov       rax,[rsp+48]
       mov       [rsp+20],rax
       movzx     eax,word ptr [rsp+28]
       cmp       ax,[rsp+20]
       jne       near ptr M02_L23
       movzx     eax,word ptr [rsp+2A]
       cmp       ax,[rsp+22]
       jne       near ptr M02_L23
       movzx     eax,word ptr [rsp+2C]
       cmp       ax,[rsp+24]
       jne       near ptr M02_L23
       movzx     eax,word ptr [rsp+2E]
       cmp       ax,[rsp+26]
       jne       near ptr M02_L23
       mov       eax,1
M02_L05:
       test      eax,eax
       je        near ptr M02_L24
M02_L06:
       xor       eax,eax
       vmovaps   xmm6,[rsp+160]
       add       rsp,178
       pop       rbx
       pop       rsi
       ret
M02_L07:
       vxorps    xmm5,xmm5,xmm5
       vmovaps   [rsp+130],xmm5
       mov       r8,[rsp+158]
       mov       [rsp+118],r8
       mov       r8,[rsp+138]
       mov       [rsp+110],r8
       xor       r8d,r8d
       movzx     r11d,word ptr [rsp+118]
       cmp       r11w,[rsp+110]
       jne       short M02_L09
M02_L08:
       inc       r8d
       cmp       r8d,4
       jge       near ptr M02_L13
       lea       r11,[rsp+118]
       movsxd    rbx,r8d
       movzx     r11d,word ptr [r11+rbx*2]
       lea       rsi,[rsp+110]
       cmp       r11w,[rsi+rbx*2]
       je        short M02_L08
M02_L09:
       xor       r8d,r8d
M02_L10:
       test      r8d,r8d
       je        near ptr M02_L02
       vpcmpeqw  xmm5,xmm3,xmm4
       vpcmpeqd  xmm6,xmm6,xmm6
       vpxor     xmm5,xmm6,xmm5
       vptest    xmm5,xmm5
       je        short M02_L11
       vpor      xmm3,xmm3,xmm0
       vpor      xmm4,xmm4,xmm0
       vpsubw    xmm6,xmm3,xmm1
       vpand     xmm5,xmm6,xmm5
       vbroadcastss xmm6,dword ptr [7FFE18ADEEDC]
       vpaddw    xmm5,xmm5,xmm6
       vpcmpgtw  xmm5,xmm5,[7FFE18ADEEE0]
       vptest    xmm5,xmm5
       jne       near ptr M02_L06
       vpcmpeqw  xmm3,xmm3,xmm4
       vpmovmskb r8d,xmm3
       cmp       r8d,0FFFF
       jne       near ptr M02_L06
M02_L11:
       add       r10,8
       cmp       r10,rax
       jbe       near ptr M02_L00
       cmp       r10,r9
       je        near ptr M02_L18
       lea       r10,[r9-8]
       vmovups   xmm3,[rcx+r10*2]
       vmovups   xmm4,[rdx+r10*2]
       vpor      xmm5,xmm3,xmm4
       vpand     xmm5,xmm5,xmm2
       vmovaps   [rsp+100],xmm5
       vxorps    xmm5,xmm5,xmm5
       vmovaps   [rsp+0F0],xmm5
       mov       rax,[rsp+100]
       mov       [rsp+0D8],rax
       mov       rax,[rsp+0F0]
       mov       [rsp+0D0],rax
       xor       eax,eax
       movzx     r8d,word ptr [rsp+0D8]
       cmp       r8w,[rsp+0D0]
       jne       near ptr M02_L02
M02_L12:
       inc       eax
       cmp       eax,4
       jge       short M02_L14
       lea       r8,[rsp+0D8]
       movsxd    r11,eax
       movzx     r8d,word ptr [r8+r11*2]
       lea       rbx,[rsp+0D0]
       cmp       r8w,[rbx+r11*2]
       je        short M02_L12
       jmp       near ptr M02_L02
M02_L13:
       mov       r8d,1
       jmp       near ptr M02_L10
M02_L14:
       vxorps    xmm5,xmm5,xmm5
       vmovaps   [rsp+0E0],xmm5
       mov       rax,[rsp+108]
       mov       [rsp+0C8],rax
       mov       rax,[rsp+0E8]
       mov       [rsp+0C0],rax
       xor       eax,eax
       movzx     r8d,word ptr [rsp+0C8]
       cmp       r8w,[rsp+0C0]
       jne       short M02_L16
M02_L15:
       inc       eax
       cmp       eax,4
       jge       short M02_L19
       lea       r8,[rsp+0C8]
       movsxd    r11,eax
       movzx     r8d,word ptr [r8+r11*2]
       lea       rbx,[rsp+0C0]
       cmp       r8w,[rbx+r11*2]
       je        short M02_L15
M02_L16:
       xor       eax,eax
M02_L17:
       test      eax,eax
       je        near ptr M02_L02
       vpcmpeqw  xmm2,xmm3,xmm4
       vpcmpeqd  xmm5,xmm5,xmm5
       vpxor     xmm2,xmm5,xmm2
       vptest    xmm2,xmm2
       jne       near ptr M02_L25
M02_L18:
       mov       eax,1
       vmovaps   xmm6,[rsp+160]
       add       rsp,178
       pop       rbx
       pop       rsi
       ret
M02_L19:
       mov       eax,1
       jmp       short M02_L17
M02_L20:
       vxorps    xmm0,xmm0,xmm0
       vmovaps   [rsp+90],xmm0
       mov       rax,[rsp+0B8]
       mov       [rsp+78],rax
       mov       rax,[rsp+98]
       mov       [rsp+70],rax
       movzx     eax,word ptr [rsp+78]
       cmp       ax,[rsp+70]
       jne       short M02_L22
       movzx     eax,word ptr [rsp+7A]
       cmp       ax,[rsp+72]
       jne       short M02_L22
       movzx     eax,word ptr [rsp+7C]
       cmp       ax,[rsp+74]
       jne       short M02_L22
       movzx     eax,word ptr [rsp+7E]
       cmp       ax,[rsp+76]
       jne       short M02_L22
       mov       eax,1
M02_L21:
       test      eax,eax
       jne       near ptr M02_L06
       jmp       near ptr M02_L04
M02_L22:
       xor       eax,eax
       jmp       short M02_L21
M02_L23:
       xor       eax,eax
       jmp       near ptr M02_L05
M02_L24:
       lea       r8,[r10+r10]
       add       rcx,r8
       add       r8,rdx
       sub       r9d,r10d
       mov       edx,r9d
       call      qword ptr [7FFE190E74E0]
       test      eax,eax
       sete      al
       movzx     eax,al
       vmovaps   xmm6,[rsp+160]
       add       rsp,178
       pop       rbx
       pop       rsi
       ret
M02_L25:
       vpor      xmm3,xmm3,xmm0
       vpor      xmm4,xmm4,xmm0
       vpsubw    xmm0,xmm3,xmm1
       vpand     xmm0,xmm0,xmm2
       vbroadcastss xmm6,dword ptr [7FFE18ADEEDC]
       vpaddw    xmm0,xmm0,xmm6
       vpcmpgtw  xmm0,xmm0,[7FFE18ADEEE0]
       vptest    xmm0,xmm0
       jne       near ptr M02_L06
       vpcmpeqw  xmm3,xmm3,xmm4
       vpmovmskb eax,xmm3
       cmp       eax,0FFFF
       jne       near ptr M02_L06
       jmp       near ptr M02_L18
; Total bytes of code 1357
```
```assembly
; DotNetTips.Spargine.Core.Data.CountryPhonePostalInfoRepository+<>c__DisplayClass2_0.<GetCountryPhonePostalInfo>b__2(DotNetTips.Spargine.Core.Data.Models.CountryPhonePostalInfo)
; 			_ => countryData.FirstOrDefault(p => string.Equals(p.Name, countryNameOrIso, StringComparison.OrdinalIgnoreCase))
; 			                                     ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rdx,[rdx+18]
       mov       rax,[rcx+8]
       cmp       rdx,rax
       je        short M03_L03
       test      rdx,rdx
       je        short M03_L00
       test      rax,rax
       je        short M03_L00
       mov       ecx,[rdx+8]
       cmp       ecx,[rax+8]
       je        short M03_L02
M03_L00:
       xor       eax,eax
M03_L01:
       ret
M03_L02:
       mov       rcx,rdx
       mov       rdx,rax
       jmp       qword ptr [7FFE1905D6F8]; System.String.EqualsOrdinalIgnoreCaseNoLengthCheck(System.String, System.String)
M03_L03:
       mov       eax,1
       jmp       short M03_L01
; Total bytes of code 53
```
```assembly
; System.Text.RegularExpressions.RegexCache.GetOrAdd(System.String)
       push      r15
       push      r14
       push      r13
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,50
       xor       eax,eax
       mov       [rsp+28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+30],ymm4
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M04_L07
       mov       rcx,gs:[58]
       mov       rcx,[rcx+30]
       cmp       dword ptr [rcx+238],2
       jle       near ptr M04_L08
       mov       rcx,[rcx+240]
       mov       rax,[rcx+10]
       test      rax,rax
       je        near ptr M04_L08
M04_L00:
       mov       rsi,[rax+10]
       test      rsi,rsi
       jne       short M04_L01
       mov       rax,18F21400110
       mov       rsi,[rax]
       test      rsi,rsi
       jne       short M04_L01
       mov       rax,18F214000F0
       mov       rsi,[rax]
       test      rsi,rsi
       je        near ptr M04_L09
M04_L01:
       mov       rcx,offset MT_System.Globalization.CultureInfo
       cmp       [rsi],rcx
       jne       near ptr M04_L10
       mov       rdi,[rsi+40]
M04_L02:
       xor       ebp,ebp
       mov       r8,18F37400398
       mov       r14,[r8]
       test      r14,r14
       je        near ptr M04_L14
       mov       rdx,[r14+18]
       mov       rbp,[r14+20]
       mov       r15d,[r14+28]
       mov       r13,[r14+30]
       cmp       rbx,rdx
       jne       near ptr M04_L11
M04_L03:
       cmp       [rdi],dil
       cmp       rdi,rbp
       jne       near ptr M04_L12
M04_L04:
       test      r15d,r15d
       jne       near ptr M04_L13
       cmp       r13,0FFFFFFFFFFFFD8F0
       jne       near ptr M04_L13
       mov       rbp,[r14+8]
M04_L05:
       xor       ecx,ecx
       mov       [rsp+48],rcx
       test      rbp,rbp
       je        near ptr M04_L16
M04_L06:
       mov       rax,rbp
       add       rsp,50
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r13
       pop       r14
       pop       r15
       ret
M04_L07:
       mov       ecx,0C
       call      qword ptr [7FFE190E78E8]
       int       3
M04_L08:
       mov       ecx,2
       call      qword ptr [7FFE190E7918]; System.Runtime.CompilerServices.StaticsHelpers.GetOptimizedGCThreadStaticBase(Int32)
       jmp       near ptr M04_L00
M04_L09:
       call      qword ptr [7FFE18C55E30]; System.Globalization.CultureInfo.InitializeUserDefaultCulture()
       mov       rsi,rax
       jmp       near ptr M04_L01
M04_L10:
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+40]
       call      qword ptr [rax+8]
       mov       rdi,rax
       jmp       near ptr M04_L02
M04_L11:
       test      rdx,rdx
       je        short M04_L13
       mov       r8d,[rbx+8]
       cmp       r8d,[rdx+8]
       jne       short M04_L13
       lea       rcx,[rbx+0C]
       mov       r8d,[rbx+8]
       add       r8d,r8d
       add       rdx,0C
       call      qword ptr [7FFE18A3FC00]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       test      eax,eax
       je        short M04_L13
       jmp       near ptr M04_L03
M04_L12:
       test      rbp,rbp
       je        short M04_L13
       mov       r8d,[rdi+8]
       cmp       r8d,[rbp+8]
       jne       short M04_L13
       lea       rcx,[rdi+0C]
       mov       r8d,[rdi+8]
       add       r8d,r8d
       lea       rdx,[rbp+0C]
       call      qword ptr [7FFE18A3FC00]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       test      eax,eax
       jne       near ptr M04_L04
M04_L13:
       mov       rbp,[r14+10]
M04_L14:
       cmp       dword ptr [7FFE1897B170],0
       je        short M04_L15
       mov       [rsp+28],rbx
       mov       [rsp+30],rdi
       xor       edx,edx
       mov       [rsp+38],edx
       mov       qword ptr [rsp+40],0FFFFFFFFFFFFD8F0
       lea       rdx,[rsp+28]
       mov       rcx,18F374003A0
       mov       rcx,[rcx]
       lea       r8,[rsp+48]
       call      qword ptr [7FFE190A7ED8]; Precode of System.Collections.Concurrent.ConcurrentDictionary`2[[System.Text.RegularExpressions.RegexCache+Key, System.Text.RegularExpressions],[System.__Canon, System.Private.CoreLib]].TryGetValue(Key, System.__Canon ByRef)
       test      eax,eax
       je        short M04_L15
       mov       rcx,[rsp+48]
       inc       rbp
       mov       [rcx+10],rbp
       mov       rdx,[rsp+48]
       mov       rcx,18F37400398
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rsp+48]
       mov       rbp,[rcx+8]
       jmp       near ptr M04_L05
M04_L15:
       xor       ebp,ebp
       jmp       near ptr M04_L05
M04_L16:
       mov       rcx,offset MT_System.Text.RegularExpressions.Regex
       call      CORINFO_HELP_NEWSFAST
       mov       rbp,rax
       mov       rcx,rbp
       mov       rdx,rbx
       mov       r8,rsi
       call      qword ptr [7FFE1905D980]; System.Text.RegularExpressions.Regex..ctor(System.String, System.Globalization.CultureInfo)
       mov       [rsp+28],rbx
       mov       [rsp+30],rdi
       xor       ecx,ecx
       mov       [rsp+38],ecx
       mov       qword ptr [rsp+40],0FFFFFFFFFFFFD8F0
       lea       rcx,[rsp+28]
       mov       rdx,rbp
       call      qword ptr [7FFE1905EA00]; System.Text.RegularExpressions.RegexCache.Add(Key, System.Text.RegularExpressions.Regex)
       jmp       near ptr M04_L06
; Total bytes of code 635
```
```assembly
; System.Text.RegularExpressions.RegexRunner.InitializeTimeout(System.TimeSpan)
       mov       byte ptr [rcx+68],0
       cmp       rdx,0FFFFFFFFFFFFD8F0
       jne       short M05_L00
       ret
M05_L00:
       jmp       qword ptr [7FFE190E7990]
; Total bytes of code 20
```
```assembly
; System.Text.RegularExpressions.RegexRunner.InitializeForScan(System.Text.RegularExpressions.Regex, System.ReadOnlySpan`1<Char>, Int32, System.Text.RegularExpressions.RegexRunnerMode)
       push      r14
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,30
       mov       rbx,rcx
       mov       esi,r9d
       mov       edi,[r8+8]
       mov       ecx,[rsp+80]
       mov       [rbx+60],ecx
       lea       rcx,[rbx+30]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+48],esi
       xor       ecx,ecx
       mov       [rbx+40],ecx
       mov       [rbx+44],edi
       mov       [rbx+4C],esi
       mov       rsi,[rbx+28]
       test      rsi,rsi
       je        short M06_L04
       mov       rdx,[rbx+8]
       lea       rcx,[rsi+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       ecx,ecx
       mov       [rsi+34],ecx
       mov       [rsi+5C],edi
       mov       rcx,[rsi+50]
       mov       eax,[rcx+8]
       test      eax,eax
       jle       short M06_L01
       add       rcx,10
M06_L00:
       xor       edx,edx
       mov       [rcx],edx
       add       rcx,4
       dec       eax
       jne       short M06_L00
M06_L01:
       mov       byte ptr [rsi+60],0
       mov       rcx,[rsi+38]
       test      rcx,rcx
       je        short M06_L02
       xor       eax,eax
       mov       [rcx+18],rax
M06_L02:
       mov       rcx,[rbx+20]
       test      rcx,rcx
       je        near ptr M06_L07
       mov       rax,[rbx+10]
       mov       eax,[rax+8]
       mov       [rbx+50],eax
       mov       rax,[rbx+18]
       mov       eax,[rax+8]
       mov       [rbx+54],eax
       mov       ecx,[rcx+8]
       mov       [rbx+58],ecx
M06_L03:
       add       rsp,30
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       pop       r14
       ret
M06_L04:
       mov       rsi,[rbx+30]
       mov       rbp,[rsi+18]
       test      rbp,rbp
       je        short M06_L06
       mov       rcx,offset MT_System.Text.RegularExpressions.MatchSparse
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rdx,rsi
       mov       [rsp+20],edi
       mov       r8d,[rsi+44]
       mov       r9,[rbx+8]
       mov       rcx,r14
       call      qword ptr [7FFE18FDE1A8]; System.Text.RegularExpressions.Match..ctor(System.Text.RegularExpressions.Regex, Int32, System.String, Int32)
       lea       rcx,[r14+68]
       mov       rdx,rbp
       call      CORINFO_HELP_ASSIGN_REF
M06_L05:
       lea       rcx,[rbx+28]
       mov       rdx,r14
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M06_L02
M06_L06:
       mov       rcx,offset MT_System.Text.RegularExpressions.Match
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       [rsp+20],edi
       mov       r8d,[rsi+44]
       mov       rdx,rsi
       mov       r9,[rbx+8]
       mov       rcx,r14
       call      qword ptr [7FFE18FDE1A8]; System.Text.RegularExpressions.Match..ctor(System.Text.RegularExpressions.Regex, Int32, System.String, Int32)
       jmp       short M06_L05
M06_L07:
       mov       rcx,rbx
       mov       rax,[rbx]
       mov       rax,[rax+40]
       call      qword ptr [rax+38]
       mov       esi,[rbx+5C]
       shl       esi,3
       mov       edi,esi
       mov       edx,20
       cmp       esi,20
       cmovl     edi,edx
       mov       edx,10
       cmp       esi,10
       cmovl     esi,edx
       movsxd    rdx,edi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       lea       rcx,[rbx+10]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+50],edi
       movsxd    rdx,esi
       mov       rcx,offset MT_System.Int32[]
       call      CORINFO_HELP_NEWARR_1_VC
       lea       rcx,[rbx+18]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+54],esi
       mov       rcx,offset MT_System.Int32[]
       mov       edx,20
       call      CORINFO_HELP_NEWARR_1_VC
       lea       rcx,[rbx+20]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
       mov       dword ptr [rbx+58],20
       jmp       near ptr M06_L03
; Total bytes of code 460
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rcx+20]
       mov       rax,[rax-18]
       mov       rdx,rax
       test      dl,1
       jne       short M07_L00
       ret
M07_L00:
       jmp       qword ptr [7FFE18A35C38]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; BenchmarkDotNet.Engines.DeadCodeEliminationHelper.KeepAliveWithoutBoxingReadonly[[DotNetTips.Spargine.Core.Data.PostalCodeState, DotNetTips.Spargine.10.Core]](DotNetTips.Spargine.Core.Data.PostalCodeState ByRef)
       ret
; Total bytes of code 1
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
       call      qword ptr [7FFE190E76A8]
       int       3
; Total bytes of code 44
```
```assembly
; System.Linq.Enumerable.TryGetFirst[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,Boolean>, Boolean ByRef)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,38
       lea       rbp,[rsp+70]
       mov       [rbp-40],rcx
       mov       [rbp+28],r9
       mov       rbx,rcx
       mov       rdi,rdx
       mov       rsi,r8
       test      rdi,rdi
       je        near ptr M10_L71
       test      rsi,rsi
       je        near ptr M10_L72
       mov       rcx,[rbx+18]
       mov       r14,[rcx+28]
       test      r14,r14
       je        near ptr M10_L66
M10_L00:
       mov       rcx,[r14+18]
       mov       rax,[rcx+28]
       test      rax,rax
       je        near ptr M10_L67
M10_L01:
       cmp       [rdi],rax
       je        near ptr M10_L61
       mov       rcx,[r14+18]
       cmp       qword ptr [rcx+8],30
       jle       near ptr M10_L68
       mov       rax,[rcx+30]
       test      rax,rax
       je        near ptr M10_L68
M10_L02:
       cmp       [rdi],rax
       je        near ptr M10_L60
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],30
       jle       near ptr M10_L69
       mov       r11,[rcx+30]
       test      r11,r11
       je        near ptr M10_L69
M10_L03:
       mov       rcx,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Core.Data.Models.CountryPhonePostalInfo>
       cmp       [rdi],rcx
       jne       near ptr M10_L78
       mov       rcx,[rdi+8]
       mov       r11,offset MT_DotNetTips.Spargine.Core.Data.Models.CountryPhonePostalInfo[]
       cmp       [rcx],r11
       jne       near ptr M10_L74
       mov       r14d,[rcx+8]
       test      r14d,r14d
       je        near ptr M10_L77
M10_L04:
       mov       rdi,[rdi+8]
       mov       rcx,offset MT_DotNetTips.Spargine.Core.Data.Models.CountryPhonePostalInfo[]
       cmp       [rdi],rcx
       jne       near ptr M10_L76
       mov       r14d,[rdi+8]
       test      r14d,r14d
       jne       near ptr M10_L70
       test      byte ptr [7FFE190A6AD8],1
       je        near ptr M10_L75
M10_L05:
       mov       rcx,18F37400448
       mov       r15,[rcx]
M10_L06:
       mov       [rbp-48],r15
       cmp       qword ptr [rbp-48],0
       je        near ptr M10_L27
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Core.Data.Models.CountryPhonePostalInfo>
       mov       r15,[rbp-48]
       cmp       [r15],rcx
       jne       near ptr M10_L27
       mov       rcx,offset DotNetTips.Spargine.Core.Data.CountryPhonePostalInfoRepository+<>c__DisplayClass2_0.<GetCountryPhonePostalInfo>b__2(DotNetTips.Spargine.Core.Data.Models.CountryPhonePostalInfo)
       cmp       [rsi+18],rcx
       jne       near ptr M10_L27
       jmp       short M10_L10
M10_L07:
       mov       r10d,[r15+8]
       cmp       r10d,[r15+0C]
       jae       near ptr M10_L56
       mov       rdi,[r15+10]
       cmp       r10d,[rdi+8]
       jae       near ptr M10_L57
       mov       ecx,r10d
       mov       r14,[rdi+rcx*8+10]
       mov       r13,[rsi+8]
       mov       rcx,[r14+18]
       mov       r12,[r13+8]
       cmp       rcx,r12
       je        near ptr M10_L39
       test      rcx,rcx
       je        short M10_L08
       test      r12,r12
       je        short M10_L08
       mov       edx,[rcx+8]
       cmp       edx,[r12+8]
       je        short M10_L12
M10_L08:
       xor       eax,eax
M10_L09:
       test      eax,eax
       jne       short M10_L11
M10_L10:
       mov       eax,[r15+8]
       inc       eax
       cmp       eax,[r15+0C]
       jae       near ptr M10_L43
       mov       [r15+8],eax
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],38
       jle       short M10_L07
       jmp       short M10_L07
M10_L11:
       mov       r9,[rbp+28]
       mov       byte ptr [r9],1
       jmp       near ptr M10_L58
M10_L12:
       add       rcx,0C
       lea       r8,[r12+0C]
       mov       r9d,[r12+8]
       cmp       r9d,8
       jl        short M10_L14
       cmp       r9d,10
       jl        short M10_L13
       mov       rdx,r8
       mov       r8d,r9d
       call      qword ptr [7FFE190E7348]
       jmp       near ptr M10_L20
M10_L13:
       mov       rdx,r8
       mov       r8d,r9d
       call      qword ptr [7FFE1905D710]; System.Globalization.Ordinal.EqualsIgnoreCase_Vector[[System.Runtime.Intrinsics.Vector128`1[[System.UInt16, System.Private.CoreLib]], System.Private.CoreLib]](Char ByRef, Char ByRef, Int32)
       jmp       near ptr M10_L20
M10_L14:
       xor       edx,edx
       cmp       r9d,4
       jb        short M10_L16
M10_L15:
       mov       rax,[rcx+rdx]
       mov       r10,[r8+rdx]
       mov       r11,rax
       or        r11,r10
       mov       rdi,r11
       shr       rdi,20
       or        edi,r11d
       test      edi,0FF80FF80
       jne       near ptr M10_L41
       xor       r10,rax
       shl       r10,2
       mov       r11,5000500050005
       add       rax,r11
       mov       r11,0A000A000A000A0
       or        rax,r11
       mov       r11,1A001A001A001A
       add       rax,r11
       mov       r11,0FF7FFF7FFF7FFF7F
       or        rax,r11
       test      rax,r10
       jne       near ptr M10_L23
       add       rdx,8
       add       r9d,0FFFFFFFC
       cmp       r9d,4
       jae       short M10_L15
M10_L16:
       cmp       r9d,2
       jae       short M10_L21
M10_L17:
       test      r9d,r9d
       jne       short M10_L22
M10_L18:
       mov       r10d,1
M10_L19:
       mov       eax,r10d
M10_L20:
       jmp       near ptr M10_L09
M10_L21:
       mov       edi,[rcx+rdx]
       mov       eax,[r8+rdx]
       mov       r10d,edi
       or        r10d,eax
       test      r10d,0FF80FF80
       jne       near ptr M10_L40
       xor       eax,edi
       shl       eax,2
       add       edi,50005
       or        edi,0A000A0
       add       edi,1A001A
       or        edi,0FF7FFF7F
       test      edi,eax
       jne       short M10_L23
       add       rdx,4
       add       r9d,0FFFFFFFE
       jmp       short M10_L17
M10_L22:
       movzx     edi,word ptr [rcx+rdx]
       movzx     eax,word ptr [r8+rdx]
       mov       r10d,edi
       or        r10d,eax
       cmp       r10d,7F
       ja        near ptr M10_L40
       cmp       edi,eax
       je        short M10_L18
       or        edi,20
       lea       r10d,[rdi-61]
       cmp       r10d,19
       ja        short M10_L23
       or        eax,20
       cmp       edi,eax
       sete      r10b
       movzx     r10d,r10b
       jmp       near ptr M10_L19
M10_L23:
       xor       r10d,r10d
       jmp       near ptr M10_L19
M10_L24:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Core.Data.Models.CountryPhonePostalInfo>
       cmp       [r15],rcx
       jne       near ptr M10_L46
       mov       r10d,[r15+8]
       cmp       r10d,[r15+0C]
       jae       near ptr M10_L56
       mov       rdi,[r15+10]
       cmp       r10d,[rdi+8]
       jae       near ptr M10_L57
       mov       ecx,r10d
       mov       r14,[rdi+rcx*8+10]
       mov       rcx,offset DotNetTips.Spargine.Core.Data.CountryPhonePostalInfoRepository+<>c__DisplayClass2_0.<GetCountryPhonePostalInfo>b__2(DotNetTips.Spargine.Core.Data.Models.CountryPhonePostalInfo)
       cmp       [rsi+18],rcx
       jne       near ptr M10_L47
       mov       r13,[rsi+8]
       mov       rcx,[r14+18]
       mov       r12,[r13+8]
       cmp       rcx,r12
       je        near ptr M10_L55
       test      rcx,rcx
       je        short M10_L25
       test      r12,r12
       je        short M10_L25
       mov       edx,[rcx+8]
       cmp       edx,[r12+8]
       je        short M10_L30
M10_L25:
       xor       eax,eax
M10_L26:
       test      eax,eax
       jne       near ptr M10_L11
M10_L27:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Core.Data.Models.CountryPhonePostalInfo>
       mov       r15,[rbp-48]
       cmp       [r15],rcx
       jne       near ptr M10_L44
       mov       eax,[r15+8]
       inc       eax
       cmp       eax,[r15+0C]
       jae       near ptr M10_L45
       mov       [r15+8],eax
M10_L28:
       mov       rcx,[rbx+18]
       cmp       qword ptr [rcx+8],38
       jle       short M10_L29
       mov       r11,[rcx+38]
       test      r11,r11
       jne       near ptr M10_L24
M10_L29:
       mov       rcx,rbx
       mov       rdx,7FFE19123D48
       call      qword ptr [7FFE18C57B88]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M10_L24
M10_L30:
       add       rcx,0C
       lea       r8,[r12+0C]
       mov       r9d,[r12+8]
       cmp       r9d,8
       jl        short M10_L32
       cmp       r9d,10
       jl        short M10_L31
       mov       rdx,r8
       mov       r8d,r9d
       call      qword ptr [7FFE190E7348]
       jmp       near ptr M10_L38
M10_L31:
       mov       rdx,r8
       mov       r8d,r9d
       call      qword ptr [7FFE1905D710]; System.Globalization.Ordinal.EqualsIgnoreCase_Vector[[System.Runtime.Intrinsics.Vector128`1[[System.UInt16, System.Private.CoreLib]], System.Private.CoreLib]](Char ByRef, Char ByRef, Int32)
       jmp       near ptr M10_L38
M10_L32:
       xor       edx,edx
       cmp       r9d,4
       jb        short M10_L34
M10_L33:
       mov       rax,[rcx+rdx]
       mov       r10,[r8+rdx]
       mov       r11,rax
       or        r11,r10
       mov       rdi,r11
       shr       rdi,20
       or        edi,r11d
       test      edi,0FF80FF80
       jne       near ptr M10_L48
       xor       r10,rax
       shl       r10,2
       mov       r11,5000500050005
       add       r11,rax
       mov       rax,0A000A000A000A0
       or        rax,r11
       mov       r11,1A001A001A001A
       add       rax,r11
       mov       r11,0FF7FFF7FFF7FFF7F
       or        rax,r11
       test      rax,r10
       jne       near ptr M10_L54
       add       rdx,8
       add       r9d,0FFFFFFFC
       cmp       r9d,4
       jae       short M10_L33
M10_L34:
       cmp       r9d,2
       jae       near ptr M10_L49
M10_L35:
       test      r9d,r9d
       jne       near ptr M10_L50
M10_L36:
       mov       r10d,1
M10_L37:
       mov       eax,r10d
M10_L38:
       jmp       near ptr M10_L26
M10_L39:
       mov       eax,1
       jmp       near ptr M10_L09
M10_L40:
       test      edi,0FF80FF80
       je        near ptr M10_L23
       test      eax,0FF80FF80
       jne       short M10_L42
       jmp       near ptr M10_L23
M10_L41:
       mov       r11,0FF80FF80FF80FF80
       test      r11,rax
       je        near ptr M10_L23
       mov       rax,0FF80FF80FF80FF80
       test      rax,r10
       je        near ptr M10_L23
M10_L42:
       add       rcx,rdx
       add       r8,rdx
       mov       edx,r9d
       call      qword ptr [7FFE190E74E0]
       test      eax,eax
       sete      r10b
       movzx     r10d,r10b
       jmp       near ptr M10_L19
M10_L43:
       mov       ecx,[r15+0C]
       mov       [r15+8],ecx
       jmp       near ptr M10_L79
M10_L44:
       mov       rcx,r15
       mov       r11,7FFE18980998
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M10_L28
       jmp       near ptr M10_L79
M10_L45:
       mov       ecx,[r15+0C]
       mov       [r15+8],ecx
       jmp       near ptr M10_L79
M10_L46:
       mov       rcx,r15
       call      qword ptr [r11]
       mov       r14,rax
M10_L47:
       mov       rdx,r14
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       jmp       near ptr M10_L26
M10_L48:
       mov       r11,0FF80FF80FF80FF80
       test      r11,rax
       je        near ptr M10_L54
       mov       rax,0FF80FF80FF80FF80
       test      rax,r10
       je        near ptr M10_L54
       jmp       short M10_L52
M10_L49:
       mov       edi,[rcx+rdx]
       mov       eax,[r8+rdx]
       mov       r10d,edi
       or        r10d,eax
       test      r10d,0FF80FF80
       jne       short M10_L51
       xor       eax,edi
       shl       eax,2
       lea       r10d,[rdi+50005]
       or        r10d,0A000A0
       add       r10d,1A001A
       or        r10d,0FF7FFF7F
       test      r10d,eax
       jne       short M10_L54
       add       rdx,4
       add       r9d,0FFFFFFFE
       jmp       near ptr M10_L35
M10_L50:
       movzx     edi,word ptr [rcx+rdx]
       movzx     eax,word ptr [r8+rdx]
       mov       r10d,edi
       or        r10d,eax
       cmp       r10d,7F
       jbe       short M10_L53
M10_L51:
       test      edi,0FF80FF80
       je        short M10_L54
       test      eax,0FF80FF80
       je        short M10_L54
M10_L52:
       add       rcx,rdx
       add       r8,rdx
       mov       edx,r9d
       call      qword ptr [7FFE190E74E0]
       test      eax,eax
       sete      r10b
       movzx     r10d,r10b
       jmp       near ptr M10_L37
M10_L53:
       cmp       edi,eax
       je        near ptr M10_L36
       or        edi,20
       lea       r10d,[rdi-61]
       cmp       r10d,19
       ja        short M10_L54
       or        eax,20
       cmp       edi,eax
       sete      r10b
       movzx     r10d,r10b
       jmp       near ptr M10_L37
M10_L54:
       xor       r10d,r10d
       jmp       near ptr M10_L37
M10_L55:
       mov       eax,1
       jmp       near ptr M10_L26
M10_L56:
       mov       ecx,[r15+8]
       call      qword ptr [7FFE190E72A0]
       int       3
M10_L57:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M10_L58:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Core.Data.Models.CountryPhonePostalInfo>
       cmp       [r15],rcx
       jne       near ptr M10_L80
M10_L59:
       mov       rax,r14
       add       rsp,38
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M10_L60:
       mov       r15d,[rdi+10]
       mov       rbx,[rdi+8]
       cmp       [rbx+8],r15d
       jb        near ptr M10_L73
       add       rbx,10
       jmp       short M10_L62
M10_L61:
       lea       rbx,[rdi+10]
       mov       r15d,[rdi+8]
M10_L62:
       xor       edi,edi
       cmp       edi,r15d
       jge       short M10_L64
M10_L63:
       mov       r14,[rbx+rdi*8]
       mov       rdx,r14
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       test      eax,eax
       jne       short M10_L65
       inc       edi
       cmp       edi,r15d
       jl        short M10_L63
M10_L64:
       mov       r9,[rbp+28]
       mov       byte ptr [r9],0
       xor       eax,eax
       add       rsp,38
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M10_L65:
       mov       r9,[rbp+28]
       mov       byte ptr [r9],1
       mov       rax,r14
       add       rsp,38
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M10_L66:
       mov       rcx,rbx
       mov       rdx,7FFE19123BE8
       call      qword ptr [7FFE18C57B88]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r14,rax
       jmp       near ptr M10_L00
M10_L67:
       mov       rcx,r14
       mov       rdx,7FFE19123FA0
       call      qword ptr [7FFE18C57B88]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       jmp       near ptr M10_L01
M10_L68:
       mov       rcx,r14
       mov       rdx,7FFE19124030
       call      qword ptr [7FFE18C57B88]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       jmp       near ptr M10_L02
M10_L69:
       mov       rcx,rbx
       mov       rdx,7FFE19123C90
       call      qword ptr [7FFE18C57B88]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       r11,rax
       jmp       near ptr M10_L03
M10_L70:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Core.Data.Models.CountryPhonePostalInfo>
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       dword ptr [r15+8],0FFFFFFFF
       mov       [r15+0C],r14d
       lea       rcx,[r15+10]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M10_L06
M10_L71:
       mov       ecx,11
       call      qword ptr [7FFE18C57E88]
       int       3
M10_L72:
       mov       ecx,0C
       call      qword ptr [7FFE18C57E88]
       int       3
M10_L73:
       call      qword ptr [7FFE18C57A38]
       int       3
M10_L74:
       mov       r11,7FFE189809A8
       call      qword ptr [r11]
       mov       r14d,eax
       test      r14d,r14d
       je        short M10_L77
       jmp       near ptr M10_L04
M10_L75:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Core.Data.Models.CountryPhonePostalInfo>
       call      qword ptr [7FFE18A35728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M10_L05
M10_L76:
       mov       rcx,rdi
       mov       r11,7FFE189809B0
       call      qword ptr [r11]
       mov       r15,rax
       jmp       near ptr M10_L06
M10_L77:
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Core.Data.Models.CountryPhonePostalInfo>
       call      qword ptr [7FFE18A35728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,18F37400448
       mov       r15,[rcx]
       jmp       near ptr M10_L06
M10_L78:
       mov       rcx,rdi
       call      qword ptr [r11]
       mov       r15,rax
       jmp       near ptr M10_L06
M10_L79:
       call      M10_L81
       jmp       near ptr M10_L64
M10_L80:
       mov       rcx,r15
       mov       r11,7FFE189809A0
       call      qword ptr [r11]
       jmp       near ptr M10_L59
M10_L81:
       sub       rsp,28
       cmp       qword ptr [rbp-48],0
       je        short M10_L82
       mov       rcx,offset MT_System.SZGenericArrayEnumerator<DotNetTips.Spargine.Core.Data.Models.CountryPhonePostalInfo>
       mov       r15,[rbp-48]
       cmp       [r15],rcx
       je        short M10_L82
       mov       rcx,r15
       mov       r11,7FFE189809A0
       call      qword ptr [r11]
M10_L82:
       nop
       add       rsp,28
       ret
; Total bytes of code 2231
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.Data.CountryPhonePostalInfoRepositoryBenchmark.GetCountryPhonePostalInfo()
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       call      qword ptr [7FFE1906EBE0]; DotNetTips.Spargine.Core.Data.CountryPhonePostalInfoRepository.GetCountryPhonePostalInfo()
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
; DotNetTips.Spargine.Core.Data.CountryPhonePostalInfoRepository.GetCountryPhonePostalInfo()
; 		_countries ??= DeserializeCountryPhonePostalInfo();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		return _countries;
; 		^^^^^^^^^^^^^^^^^^
       push      rbp
       push      rsi
       push      rbx
       sub       rsp,30
       lea       rbp,[rsp+40]
       xor       edx,edx
       mov       [rbp-18],rdx
       lea       rdx,[rbp-18]
       mov       rbx,25209D213F0
       mov       rcx,rbx
       call      System.Threading.Monitor.Enter(System.Object, Boolean ByRef)
       mov       rsi,21174C02240
       cmp       qword ptr [rsi],0
       je        short M01_L01
M01_L00:
       mov       rsi,[rsi]
       lea       rdx,[rbp-18]
       mov       rcx,rbx
       call      System.Threading.Monitor.ExitIfLockTaken(System.Object, Boolean ByRef)
       jmp       short M01_L02
M01_L01:
       call      qword ptr [7FFE1906EBF8]; DotNetTips.Spargine.Core.Data.CountryPhonePostalInfoRepository.DeserializeCountryPhonePostalInfo()
       mov       rdx,rax
       mov       rcx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M01_L00
M01_L02:
       mov       rax,rsi
       add       rsp,30
       pop       rbx
       pop       rsi
       pop       rbp
       ret
       sub       rsp,28
       lea       rdx,[rbp-18]
       mov       rbx,25209D213F0
       mov       rcx,rbx
       call      System.Threading.Monitor.ExitIfLockTaken(System.Object, Boolean ByRef)
       nop
       add       rsp,28
       ret
; Total bytes of code 135
```

