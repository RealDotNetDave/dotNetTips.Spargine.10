## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.EnumHelperBenchmark.GetItems_FixNamesFalse()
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
       mov       rcx,22C84800260
       mov       rsi,[rcx]
       mov       rcx,22C84800250
       mov       rdi,[rcx]
       test      rsi,rsi
       je        near ptr M00_L09
M00_L00:
       mov       r14,[rdi+8]
       mov       rcx,[r14+8]
       mov       rax,26D036313F0
       mov       [rbp-50],rax
       mov       byte ptr [rbp-48],0
       test      rcx,rcx
       jne       near ptr M00_L10
       xor       ecx,ecx
       mov       [rbp-58],rcx
       lea       rcx,[rbp-50]
       cmp       qword ptr [rbp-58],0
       jne       short M00_L01
       mov       rcx,[rbp-50]
       mov       [rbp-58],rcx
       lea       rcx,[rbp-58]
       cmp       qword ptr [rbp-58],0
       je        near ptr M00_L11
M00_L01:
       mov       r15,[rcx]
       mov       rcx,offset MT_System.RuntimeType
       cmp       [r15],rcx
       jne       near ptr M00_L12
       mov       rcx,r15
       call      00007FFE78630F30
       test      eax,eax
       je        near ptr M00_L08
M00_L02:
       mov       r15d,eax
M00_L03:
       imul      edx,r15d,0C2B2AE3D
       add       edx,41B7AD85
       rol       edx,11
       imul      edx,27D4EB2F
       cmp       byte ptr [rbp-48],0
       setne     cl
       movzx     ecx,cl
       imul      ecx,0C2B2AE3D
       add       edx,ecx
       rol       edx,11
       imul      edx,27D4EB2F
       mov       ecx,edx
       shr       ecx,0F
       xor       ecx,edx
       imul      edx,ecx,85EBCA77
       mov       ecx,edx
       shr       ecx,0D
       xor       ecx,edx
       imul      edx,ecx,0C2B2AE3D
       mov       r15d,edx
       shr       r15d,10
       xor       r15d,edx
       xor       edx,edx
       mov       [rbp-58],rdx
M00_L04:
       mov       r13,[r14+8]
       test      r13,r13
       jne       near ptr M00_L16
       mov       rcx,[r14+10]
       mov       edx,r15d
       imul      rdx,[r14+28]
       shr       rdx,20
       inc       rdx
       mov       r13d,[rcx+8]
       mov       eax,r13d
       imul      rdx,rax
       shr       rdx,20
       cmp       edx,r13d
       jae       near ptr M00_L20
       mov       edx,edx
       mov       r13,[rcx+rdx*8+10]
       test      r13,r13
       je        near ptr M00_L15
M00_L05:
       cmp       r15d,[r13+18]
       jne       near ptr M00_L14
       mov       rcx,[r13+20]
       movzx     r12d,byte ptr [r13+28]
       test      rcx,rcx
       je        near ptr M00_L14
       mov       rdx,offset MT_System.RuntimeType
       cmp       [rcx],rdx
       jne       near ptr M00_L13
       mov       rdx,26D036313F0
       cmp       rcx,rdx
       sete      al
       movzx     eax,al
M00_L06:
       test      eax,eax
       je        near ptr M00_L14
       test      r12d,r12d
       jne       near ptr M00_L14
       mov       r8,[r13+8]
       mov       [rbp-40],r8
M00_L07:
       mov       rcx,[rbp-40]
       xor       edx,edx
       mov       [rbp-40],rdx
       mov       [rbp-60],rcx
       mov       rbx,[rbx+90]
       mov       rdx,[rbp-60]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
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
M00_L08:
       mov       rcx,r15
       call      qword ptr [7FFE18A0E970]; System.Runtime.CompilerServices.RuntimeHelpers.<GetHashCode>g__GetHashCodeWorker|15_0(System.Object)
       jmp       near ptr M00_L02
M00_L09:
       mov       rcx,offset MT_System.Func<System.ValueTuple<System.Type, System.Boolean>, System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Core.EnumValue>>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,22C84800258
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Core.EnumHelper+<>c__5`1[[System.Net.Cache.RequestCacheLevel, System.Net.Primitives]].<GetItems>b__5_0(System.ValueTuple`2<System.Type,Boolean>)
       call      qword ptr [7FFE18A06BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,22C84800260
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L10:
       vmovdqu   xmm0,xmmword ptr [rbp-50]
       vmovdqu   xmmword ptr [rbp-70],xmm0
       lea       rdx,[rbp-70]
       mov       r11,7FFE189509E0
       call      qword ptr [r11]
       mov       r15d,eax
       jmp       near ptr M00_L04
M00_L11:
       xor       r15d,r15d
       jmp       near ptr M00_L03
M00_L12:
       mov       rcx,r15
       mov       rax,[r15]
       mov       rax,[rax+40]
       call      qword ptr [rax+18]
       mov       r15d,eax
       jmp       near ptr M00_L03
M00_L13:
       mov       rdx,26D036313F0
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+10]
       jmp       near ptr M00_L06
M00_L14:
       mov       r13,[r13+10]
       test      r13,r13
       jne       near ptr M00_L05
M00_L15:
       xor       edx,edx
       mov       [rbp-40],rdx
       mov       rdx,26D036313F0
       mov       [rbp-70],rdx
       mov       byte ptr [rbp-68],0
       mov       [rbp-80],rdx
       mov       byte ptr [rbp-78],0
       lea       rdx,[rbp-80]
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       xor       r8d,r8d
       mov       [rsp+28],r8d
       mov       dword ptr [rsp+30],1
       lea       r8,[rbp-40]
       mov       [rsp+38],r8
       mov       [rsp+20],rax
       lea       r8,[rbp-70]
       mov       r9d,r15d
       shl       r9,20
       or        r9,1
       mov       rdx,r14
       mov       rcx,rdi
       call      qword ptr [7FFE1904EF88]; System.Collections.Concurrent.ConcurrentDictionary`2[[System.ValueTuple`2[[System.__Canon, System.Private.CoreLib],[System.Boolean, System.Private.CoreLib]], System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].TryAddInternal(Tables<System.ValueTuple`2<System.__Canon,Boolean>,System.__Canon>, System.ValueTuple`2<System.__Canon,Boolean>, System.Nullable`1<Int32>, System.__Canon, Boolean, Boolean, System.__Canon ByRef)
       jmp       near ptr M00_L07
M00_L16:
       mov       r8,[r14+10]
       mov       edx,r15d
       imul      rdx,[r14+28]
       shr       rdx,20
       inc       rdx
       mov       ecx,[r8+8]
       mov       r11d,ecx
       imul      rdx,r11
       shr       rdx,20
       cmp       edx,ecx
       jae       short M00_L20
       mov       edx,edx
       mov       r12,[r8+rdx*8+10]
       test      r12,r12
       je        near ptr M00_L15
M00_L17:
       cmp       r15d,[r12+18]
       jne       short M00_L18
       vmovdqu   xmm0,xmmword ptr [r12+20]
       vmovdqu   xmmword ptr [rbp-70],xmm0
       mov       r8,26D036313F0
       mov       [rbp-80],r8
       mov       byte ptr [rbp-78],0
       lea       r8,[rbp-80]
       lea       rdx,[rbp-70]
       mov       rcx,r13
       mov       r11,7FFE189509E8
       call      qword ptr [r11]
       test      eax,eax
       jne       short M00_L19
M00_L18:
       mov       r12,[r12+10]
       test      r12,r12
       jne       short M00_L17
       jmp       near ptr M00_L15
M00_L19:
       mov       rdx,[r12+8]
       mov       [rbp-40],rdx
       jmp       near ptr M00_L07
M00_L20:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 963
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
       call      qword ptr [7FFE6AC49030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rbp-98]
       call      qword ptr [rax]
       mov       ebx,eax
       lea       rcx,[rbp-90]
       call      qword ptr [7FFE6AC49038]; CORINFO_HELP_JIT_PINVOKE_END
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
; DotNetTips.Spargine.Core.EnumHelper+<>c__5`1[[System.Net.Cache.RequestCacheLevel, System.Net.Primitives]].<GetItems>b__5_0(System.ValueTuple`2<System.Type,Boolean>)
       push      rbp
       sub       rsp,0D0
       lea       rbp,[rsp+0D0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-0B0],ymm4
       vmovdqu   ymmword ptr [rbp-90],ymm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       xor       eax,eax
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       dword ptr [rbp-98],3E8
; 			var (cachedEnumType, cachedFixNames) = key;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+18]
       mov       rax,[rax]
       mov       [rbp-40],rax
       mov       rax,[rbp+18]
       movzx     eax,byte ptr [rax+8]
       mov       [rbp-44],eax
; 			var enumValues = (T[])Enum.GetValuesAsUnderlyingType(cachedEnumType);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rcx,[rbp-40]
       call      qword ptr [7FFE1904F0F0]; System.Enum.GetValuesAsUnderlyingType(System.Type)
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FFE190B9B80
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0A0],rax
       mov       rdx,[rbp-0A0]
       mov       rcx,offset MT_System.Net.Cache.RequestCacheLevel[]
       call      qword ptr [7FFE18A058D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       [rbp-50],rax
; 			var length = enumValues.Length;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp-50]
       mov       eax,[rax+8]
       mov       [rbp-54],eax
; 			var result = new EnumValue[length];
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       movsxd    rdx,dword ptr [rbp-54]
       mov       rcx,offset MT_DotNetTips.Spargine.Core.EnumValue[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rbp-60],rax
; 			var enumNames = GetNames(typeof(T), cachedFixNames);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       edx,[rbp-44]
       mov       rcx,26D036313F0
       call      qword ptr [7FFE1904F108]; DotNetTips.Spargine.Core.EnumHelper.GetNames(System.Type, Boolean)
       mov       [rbp-68],rax
; 			for (var valueIndex = 0; valueIndex < length; valueIndex++)
; 			     ^^^^^^^^^^^^^^^^^^
       xor       eax,eax
       mov       [rbp-6C],eax
       jmp       near ptr M02_L01
M02_L00:
       mov       rcx,7FFE190B9C88
       call      CORINFO_HELP_COUNTPROFILE32
; 				var value = Convert.ToInt32(enumValues[valueIndex], CultureInfo.InvariantCulture);
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rcx,offset MT_System.Net.Cache.RequestCacheLevel
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-80],rax
       mov       rax,[rbp-50]
       mov       ecx,[rbp-6C]
       cmp       ecx,[rax+8]
       jae       near ptr M02_L03
       mov       edx,ecx
       lea       rax,[rax+rdx*4+10]
       mov       eax,[rax]
       mov       rcx,[rbp-80]
       mov       [rcx+8],eax
       call      qword ptr [7FFE19045338]; System.Globalization.CultureInfo.get_InvariantCulture()
       mov       [rbp-0A8],rax
       mov       rdx,[rbp-0A8]
       mov       rcx,[rbp-80]
       call      qword ptr [7FFE1904F120]; System.Convert.ToInt32(System.Object, System.IFormatProvider)
       mov       [rbp-78],eax
; 				result[valueIndex] = new EnumValue(value, enumNames[valueIndex]);
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rcx,offset MT_DotNetTips.Spargine.Core.EnumValue
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-88],rax
       mov       rcx,[rbp-68]
       mov       edx,[rbp-6C]
       cmp       [rcx],ecx
       call      qword ptr [7FFE18AF3578]; Precode of System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].get_Item(Int32)
       mov       [rbp-0B0],rax
       mov       r8,[rbp-0B0]
       lea       rdx,[rbp-78]
       mov       rcx,[rbp-88]
       call      qword ptr [7FFE1904F138]; DotNetTips.Spargine.Core.EnumValue..ctor(Int32 ByRef, System.String)
       movsxd    rdx,dword ptr [rbp-6C]
       mov       rcx,[rbp-60]
       mov       r8,[rbp-88]
       call      qword ptr [7FFE18A057B8]; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       eax,[rbp-6C]
       add       eax,1
       jo        short M02_L04
       mov       [rbp-6C],eax
M02_L01:
       mov       eax,[rbp-98]
       dec       eax
       mov       [rbp-98],eax
       cmp       dword ptr [rbp-98],0
       jg        short M02_L02
       lea       rcx,[rbp-98]
       mov       edx,71
       call      CORINFO_HELP_PATCHPOINT
M02_L02:
       mov       eax,[rbp-6C]
       cmp       eax,[rbp-54]
       jl        near ptr M02_L00
       mov       rcx,7FFE190B9C8C
       call      CORINFO_HELP_COUNTPROFILE32
; 			return Array.AsReadOnly(result);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rdx,[rbp-60]
       mov       rcx,7FFE190B9AF8
       call      qword ptr [7FFE18F2D2A8]; System.Array.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.__Canon[])
       nop
       add       rsp,0D0
       pop       rbp
       ret
M02_L03:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M02_L04:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 546
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M03_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M03_L00:
       call      qword ptr [7FFE191260E8]
       int       3
; Total bytes of code 44
```
```assembly
; System.Collections.Concurrent.ConcurrentDictionary`2[[System.ValueTuple`2[[System.__Canon, System.Private.CoreLib],[System.Boolean, System.Private.CoreLib]], System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].TryAddInternal(Tables<System.ValueTuple`2<System.__Canon,Boolean>,System.__Canon>, System.ValueTuple`2<System.__Canon,Boolean>, System.Nullable`1<Int32>, System.__Canon, Boolean, Boolean, System.__Canon ByRef)
       push      rbp
       sub       rsp,180
       lea       rbp,[rsp+180]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-120],xmm4
       vmovdqa   xmmword ptr [rbp-110],xmm4
       mov       rax,0FFFFFFFFFFFFFF40
M04_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M04_L00
       mov       [rbp-40],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       [rbp+28],r9
       mov       dword ptr [rbp-0E0],3E8
       mov       rax,[rbp+18]
       mov       rax,[rax+8]
       mov       [rbp-48],rax
       mov       rax,[rbp+28]
       mov       [rbp-58],rax
       lea       rcx,[rbp-58]
       call      qword ptr [7FFE18F271C8]; System.Nullable`1[[System.Int32, System.Private.CoreLib]].get_HasValue()
       test      eax,eax
       jne       short M04_L01
       mov       rax,[rbp+20]
       vmovdqu   xmm0,xmmword ptr [rax]
       vmovdqu   xmmword ptr [rbp-0F0],xmm0
       lea       r8,[rbp-0F0]
       mov       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFE1904EF58]; System.Collections.Concurrent.ConcurrentDictionary`2[[System.ValueTuple`2[[System.__Canon, System.Private.CoreLib],[System.Boolean, System.Private.CoreLib]], System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].GetHashCode(System.Collections.Generic.IEqualityComparer`1<System.ValueTuple`2<System.__Canon,Boolean>>, System.ValueTuple`2<System.__Canon,Boolean>)
       mov       [rbp-0B0],eax
       jmp       short M04_L02
M04_L01:
       mov       rcx,7FFE190BBCE0
       call      CORINFO_HELP_COUNTPROFILE32
       lea       rcx,[rbp-58]
       call      qword ptr [7FFE18F271E0]; System.Nullable`1[[System.Int32, System.Private.CoreLib]].GetValueOrDefault()
       mov       [rbp-0B0],eax
M04_L02:
       mov       eax,[rbp-0B0]
       mov       [rbp-4C],eax
M04_L03:
       mov       eax,[rbp-0E0]
       dec       eax
       mov       [rbp-0E0],eax
       cmp       dword ptr [rbp-0E0],0
       jg        short M04_L04
       lea       rcx,[rbp-0E0]
       mov       edx,24
       call      CORINFO_HELP_PATCHPOINT
M04_L04:
       mov       rax,[rbp+18]
       mov       rax,[rax+18]
       mov       [rbp-60],rax
       mov       rax,[rbp+10]
       mov       rax,[rax]
       mov       [rbp-128],rax
       mov       rax,[rbp-128]
       mov       rax,[rax+30]
       mov       rax,[rax]
       mov       rax,[rax+18]
       mov       [rbp-130],rax
       cmp       qword ptr [rbp-130],0
       je        short M04_L05
       mov       rax,[rbp-130]
       mov       [rbp-0B8],rax
       jmp       short M04_L06
M04_L05:
       mov       rcx,[rbp-128]
       mov       rdx,7FFE1909B320
       call      qword ptr [7FFE18A0C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       [rbp-0B8],rax
M04_L06:
       lea       r9,[rbp-70]
       mov       rcx,[rbp-0B8]
       mov       rdx,[rbp+18]
       mov       r8d,[rbp-4C]
       call      qword ptr [7FFE1904F318]; System.Collections.Concurrent.ConcurrentDictionary`2[[System.ValueTuple`2[[System.__Canon, System.Private.CoreLib],[System.Boolean, System.Private.CoreLib]], System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].GetBucketAndLock(Tables<System.ValueTuple`2<System.__Canon,Boolean>,System.__Canon>, Int32, UInt32 ByRef)
       mov       [rbp-68],rax
       xor       eax,eax
       mov       [rbp-74],eax
       xor       eax,eax
       mov       [rbp-78],eax
       xor       eax,eax
       mov       [rbp-80],eax
       movzx     eax,byte ptr [rbp+40]
       test      eax,eax
       je        short M04_L07
       mov       rcx,7FFE190BBCE4
       call      CORINFO_HELP_COUNTPROFILE32
       lea       rdx,[rbp-80]
       mov       rax,[rbp-60]
       mov       ecx,[rbp-70]
       cmp       ecx,[rax+8]
       jae       near ptr M04_L20
       mov       r8d,ecx
       lea       rax,[rax+r8*8+10]
       mov       rcx,[rax]
       call      qword ptr [7FFE18A05998]; System.Threading.Monitor.Enter(System.Object, Boolean ByRef)
M04_L07:
       mov       rax,[rbp+10]
       mov       rax,[rax+8]
       cmp       rax,[rbp+18]
       je        short M04_L09
       mov       rax,[rbp+10]
       mov       rax,[rax+8]
       mov       [rbp+18],rax
       mov       rax,[rbp+18]
       mov       rax,[rax+8]
       cmp       rax,[rbp-48]
       je        short M04_L08
       mov       rcx,7FFE190BBCE8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+18]
       mov       rax,[rax+8]
       mov       [rbp-48],rax
       mov       rax,[rbp+20]
       vmovdqu   xmm0,xmmword ptr [rax]
       vmovdqu   xmmword ptr [rbp-100],xmm0
       lea       r8,[rbp-100]
       mov       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFE1904EF58]; System.Collections.Concurrent.ConcurrentDictionary`2[[System.ValueTuple`2[[System.__Canon, System.Private.CoreLib],[System.Boolean, System.Private.CoreLib]], System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].GetHashCode(System.Collections.Generic.IEqualityComparer`1<System.ValueTuple`2<System.__Canon,Boolean>>, System.ValueTuple`2<System.__Canon,Boolean>)
       mov       [rbp-4C],eax
M04_L08:
       mov       rcx,7FFE190BBCEC
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M04_L25
M04_L09:
       xor       eax,eax
       mov       [rbp-84],eax
       xor       eax,eax
       mov       [rbp-90],rax
       mov       rax,[rbp-68]
       mov       rax,[rax]
       mov       [rbp-0A0],rax
       jmp       near ptr M04_L18
M04_L10:
       mov       rax,[rbp-0A0]
       mov       eax,[rax+18]
       cmp       eax,[rbp-4C]
       jne       near ptr M04_L17
       mov       rax,[rbp+10]
       mov       rax,[rax]
       mov       [rbp-138],rax
       mov       rax,[rbp-138]
       mov       rax,[rax+30]
       mov       rax,[rax]
       mov       rax,[rax+18]
       mov       [rbp-140],rax
       cmp       qword ptr [rbp-140],0
       je        short M04_L11
       mov       rax,[rbp-140]
       mov       [rbp-0C0],rax
       jmp       short M04_L12
M04_L11:
       mov       rcx,[rbp-138]
       mov       rdx,7FFE1909B320
       call      qword ptr [7FFE18A0C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       [rbp-0C0],rax
M04_L12:
       mov       rax,[rbp+20]
       vmovdqu   xmm0,xmmword ptr [rax]
       vmovdqu   xmmword ptr [rbp-110],xmm0
       lea       r9,[rbp-110]
       mov       rdx,[rbp-48]
       mov       r8,[rbp-0A0]
       mov       rcx,[rbp-0C0]
       call      qword ptr [7FFE1904F330]
       test      eax,eax
       je        short M04_L13
       movzx     eax,byte ptr [rbp+38]
       test      eax,eax
       je        short M04_L15
       jmp       short M04_L14
M04_L13:
       mov       rcx,7FFE190BBCF0
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M04_L17
M04_L14:
       mov       rax,[rbp-0A0]
       lea       rcx,[rax+8]
       mov       rdx,[rbp+30]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rbp+48]
       mov       rdx,[rbp+30]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       jmp       short M04_L16
M04_L15:
       mov       rcx,7FFE190BBCF4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0A0]
       mov       rdx,[rax+8]
       mov       rcx,[rbp+48]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
M04_L16:
       xor       eax,eax
       mov       [rbp-0AC],eax
       jmp       near ptr M04_L26
M04_L17:
       mov       rax,[rbp-0A0]
       mov       [rbp-90],rax
       mov       rcx,7FFE190BBCF8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0A0]
       mov       rax,[rax+10]
       mov       [rbp-0A0],rax
M04_L18:
       mov       eax,[rbp-0E0]
       dec       eax
       mov       [rbp-0E0],eax
       cmp       dword ptr [rbp-0E0],0
       jg        short M04_L19
       lea       rcx,[rbp-0E0]
       mov       edx,148
       call      CORINFO_HELP_PATCHPOINT
M04_L19:
       cmp       qword ptr [rbp-0A0],0
       jne       near ptr M04_L10
       mov       rax,[rbp+10]
       mov       rax,[rax]
       mov       [rbp-148],rax
       mov       rax,[rbp-148]
       mov       rax,[rax+30]
       mov       rax,[rax]
       mov       rax,[rax+50]
       mov       [rbp-150],rax
       cmp       qword ptr [rbp-150],0
       je        short M04_L22
       mov       rax,[rbp-150]
       mov       [rbp-0D0],rax
       jmp       short M04_L23
M04_L20:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M04_L21:
       call      CORINFO_HELP_OVERFLOW
       int       3
M04_L22:
       mov       rcx,[rbp-148]
       mov       rdx,7FFE190FF838
       call      qword ptr [7FFE18A0C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       [rbp-0D0],rax
M04_L23:
       mov       rcx,[rbp-0D0]
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-0C8],rax
       mov       rax,[rbp+20]
       vmovdqu   xmm0,xmmword ptr [rax]
       vmovdqu   xmmword ptr [rbp-120],xmm0
       mov       rax,[rbp-68]
       mov       rax,[rax]
       mov       [rsp+20],rax
       lea       rdx,[rbp-120]
       mov       rcx,[rbp-0C8]
       mov       r8,[rbp+30]
       mov       r9d,[rbp-4C]
       call      qword ptr [7FFE1904F348]; System.Collections.Concurrent.ConcurrentDictionary`2+Node[[System.ValueTuple`2[[System.__Canon, System.Private.CoreLib],[System.Boolean, System.Private.CoreLib]], System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]]..ctor(System.ValueTuple`2<System.__Canon,Boolean>, System.__Canon, Int32, Node<System.ValueTuple`2<System.__Canon,Boolean>,System.__Canon>)
       mov       rax,[rbp-0C8]
       mov       [rbp-98],rax
       mov       rcx,[rbp-68]
       mov       rdx,[rbp-98]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rax,[rbp+18]
       mov       rax,[rax+20]
       mov       ecx,[rbp-70]
       cmp       ecx,[rax+8]
       jae       near ptr M04_L20
       mov       edx,ecx
       lea       rax,[rax+rdx*4+10]
       mov       [rbp-0D8],rax
       mov       rax,[rbp-0D8]
       mov       eax,[rax]
       add       eax,1
       jo        near ptr M04_L21
       mov       rcx,[rbp-0D8]
       mov       [rcx],eax
       mov       rax,[rbp+18]
       mov       rax,[rax+20]
       mov       ecx,[rbp-70]
       cmp       ecx,[rax+8]
       jae       near ptr M04_L20
       mov       edx,ecx
       lea       rax,[rax+rdx*4+10]
       mov       eax,[rax]
       mov       rcx,[rbp+10]
       cmp       eax,[rcx+10]
       jle       short M04_L24
       mov       rcx,7FFE190BBCFC
       call      CORINFO_HELP_COUNTPROFILE32
       mov       dword ptr [rbp-74],1
M04_L24:
       call      M04_L30
       jmp       short M04_L27
M04_L25:
       call      M04_L30
       jmp       near ptr M04_L03
M04_L26:
       call      M04_L30
       jmp       short M04_L29
M04_L27:
       mov       eax,[rbp-74]
       or        eax,[rbp-78]
       test      eax,eax
       je        short M04_L28
       mov       rcx,7FFE190BBD08
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,[rbp+10]
       mov       rdx,[rbp+18]
       mov       r8d,[rbp-74]
       mov       r9d,[rbp-78]
       call      qword ptr [7FFE1904F360]
M04_L28:
       mov       rcx,7FFE190BBD0C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,[rbp+48]
       mov       rdx,[rbp+30]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       eax,1
       add       rsp,180
       pop       rbp
       ret
M04_L29:
       mov       rcx,7FFE190BBD10
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,[rbp-0AC]
       add       rsp,180
       pop       rbp
       ret
M04_L30:
       sub       rsp,28
       movzx     eax,byte ptr [rbp-80]
       test      eax,eax
       je        short M04_L31
       mov       rcx,7FFE190BBD00
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-60]
       mov       ecx,[rbp-70]
       cmp       ecx,[rax+8]
       jae       short M04_L32
       mov       edx,ecx
       lea       rax,[rax+rdx*8+10]
       mov       rcx,[rax]
       call      qword ptr [7FFE18A06820]; System.Threading.Monitor.Exit(System.Object)
M04_L31:
       mov       rcx,7FFE190BBD04
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,28
       ret
M04_L32:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1567
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.EnumHelperBenchmark.GetItems_FixNamesTrue()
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
       mov       rcx,1BC1EC00260
       mov       rsi,[rcx]
       mov       rcx,1BC1EC00250
       mov       rdi,[rcx]
       test      rsi,rsi
       je        near ptr M00_L09
M00_L00:
       mov       r14,[rdi+8]
       mov       rcx,[r14+8]
       mov       rax,1FC9DA013F0
       mov       [rbp-50],rax
       mov       byte ptr [rbp-48],1
       test      rcx,rcx
       jne       near ptr M00_L10
       xor       ecx,ecx
       mov       [rbp-58],rcx
       lea       rcx,[rbp-50]
       cmp       qword ptr [rbp-58],0
       jne       short M00_L01
       mov       rcx,[rbp-50]
       mov       [rbp-58],rcx
       lea       rcx,[rbp-58]
       cmp       qword ptr [rbp-58],0
       je        near ptr M00_L11
M00_L01:
       mov       r15,[rcx]
       mov       rcx,offset MT_System.RuntimeType
       cmp       [r15],rcx
       jne       near ptr M00_L12
       mov       rcx,r15
       call      00007FFE78630F30
       test      eax,eax
       je        near ptr M00_L08
M00_L02:
       mov       r15d,eax
M00_L03:
       imul      edx,r15d,0C2B2AE3D
       add       edx,4BF46C3F
       rol       edx,11
       imul      edx,27D4EB2F
       cmp       byte ptr [rbp-48],0
       setne     cl
       movzx     ecx,cl
       imul      ecx,0C2B2AE3D
       add       edx,ecx
       rol       edx,11
       imul      edx,27D4EB2F
       mov       ecx,edx
       shr       ecx,0F
       xor       ecx,edx
       imul      edx,ecx,85EBCA77
       mov       ecx,edx
       shr       ecx,0D
       xor       ecx,edx
       imul      edx,ecx,0C2B2AE3D
       mov       r15d,edx
       shr       r15d,10
       xor       r15d,edx
       xor       edx,edx
       mov       [rbp-58],rdx
M00_L04:
       mov       r13,[r14+8]
       test      r13,r13
       jne       near ptr M00_L16
       mov       rcx,[r14+10]
       mov       edx,r15d
       imul      rdx,[r14+28]
       shr       rdx,20
       inc       rdx
       mov       r13d,[rcx+8]
       mov       eax,r13d
       imul      rdx,rax
       shr       rdx,20
       cmp       edx,r13d
       jae       near ptr M00_L20
       mov       edx,edx
       mov       r13,[rcx+rdx*8+10]
       test      r13,r13
       je        near ptr M00_L15
M00_L05:
       cmp       r15d,[r13+18]
       jne       near ptr M00_L14
       mov       rcx,[r13+20]
       movzx     r12d,byte ptr [r13+28]
       test      rcx,rcx
       je        near ptr M00_L14
       mov       rdx,offset MT_System.RuntimeType
       cmp       [rcx],rdx
       jne       near ptr M00_L13
       mov       rdx,1FC9DA013F0
       cmp       rcx,rdx
       sete      al
       movzx     eax,al
M00_L06:
       test      eax,eax
       je        near ptr M00_L14
       cmp       r12d,1
       jne       near ptr M00_L14
       mov       r8,[r13+8]
       mov       [rbp-40],r8
M00_L07:
       mov       rcx,[rbp-40]
       xor       edx,edx
       mov       [rbp-40],rdx
       mov       [rbp-60],rcx
       mov       rbx,[rbx+90]
       mov       rdx,[rbp-60]
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       xor       eax,eax
       mov       [rbx+8],rax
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
M00_L08:
       mov       rcx,r15
       call      qword ptr [7FFE18A4E970]; System.Runtime.CompilerServices.RuntimeHelpers.<GetHashCode>g__GetHashCodeWorker|15_0(System.Object)
       jmp       near ptr M00_L02
M00_L09:
       mov       rcx,offset MT_System.Func<System.ValueTuple<System.Type, System.Boolean>, System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Core.EnumValue>>
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       mov       rdx,1BC1EC00258
       mov       rdx,[rdx]
       mov       rcx,rsi
       mov       r8,offset DotNetTips.Spargine.Core.EnumHelper+<>c__5`1[[System.Net.Cache.RequestCacheLevel, System.Net.Primitives]].<GetItems>b__5_0(System.ValueTuple`2<System.Type,Boolean>)
       call      qword ptr [7FFE18A46BB0]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rcx,1BC1EC00260
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L10:
       vmovdqu   xmm0,xmmword ptr [rbp-50]
       vmovdqu   xmmword ptr [rbp-70],xmm0
       lea       rdx,[rbp-70]
       mov       r11,7FFE18990A40
       call      qword ptr [r11]
       mov       r15d,eax
       jmp       near ptr M00_L04
M00_L11:
       xor       r15d,r15d
       jmp       near ptr M00_L03
M00_L12:
       mov       rcx,r15
       mov       rax,[r15]
       mov       rax,[rax+40]
       call      qword ptr [rax+18]
       mov       r15d,eax
       jmp       near ptr M00_L03
M00_L13:
       mov       rdx,1FC9DA013F0
       mov       rax,[rcx]
       mov       rax,[rax+40]
       call      qword ptr [rax+10]
       jmp       near ptr M00_L06
M00_L14:
       mov       r13,[r13+10]
       test      r13,r13
       jne       near ptr M00_L05
M00_L15:
       xor       edx,edx
       mov       [rbp-40],rdx
       mov       rdx,1FC9DA013F0
       mov       [rbp-70],rdx
       mov       byte ptr [rbp-68],1
       mov       [rbp-80],rdx
       mov       byte ptr [rbp-78],1
       lea       rdx,[rbp-80]
       mov       rcx,[rsi+8]
       call      qword ptr [rsi+18]
       xor       r8d,r8d
       mov       [rsp+28],r8d
       mov       dword ptr [rsp+30],1
       lea       r8,[rbp-40]
       mov       [rsp+38],r8
       mov       [rsp+20],rax
       lea       r8,[rbp-70]
       mov       r9d,r15d
       shl       r9,20
       or        r9,1
       mov       rdx,r14
       mov       rcx,rdi
       call      qword ptr [7FFE1908EF58]; System.Collections.Concurrent.ConcurrentDictionary`2[[System.ValueTuple`2[[System.__Canon, System.Private.CoreLib],[System.Boolean, System.Private.CoreLib]], System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].TryAddInternal(Tables<System.ValueTuple`2<System.__Canon,Boolean>,System.__Canon>, System.ValueTuple`2<System.__Canon,Boolean>, System.Nullable`1<Int32>, System.__Canon, Boolean, Boolean, System.__Canon ByRef)
       jmp       near ptr M00_L07
M00_L16:
       mov       r8,[r14+10]
       mov       edx,r15d
       imul      rdx,[r14+28]
       shr       rdx,20
       inc       rdx
       mov       ecx,[r8+8]
       mov       r11d,ecx
       imul      rdx,r11
       shr       rdx,20
       cmp       edx,ecx
       jae       short M00_L20
       mov       edx,edx
       mov       r12,[r8+rdx*8+10]
       test      r12,r12
       je        near ptr M00_L15
M00_L17:
       cmp       r15d,[r12+18]
       jne       short M00_L18
       vmovdqu   xmm0,xmmword ptr [r12+20]
       vmovdqu   xmmword ptr [rbp-70],xmm0
       mov       r8,1FC9DA013F0
       mov       [rbp-80],r8
       mov       byte ptr [rbp-78],1
       lea       r8,[rbp-80]
       lea       rdx,[rbp-70]
       mov       rcx,r13
       mov       r11,7FFE18990A48
       call      qword ptr [r11]
       test      eax,eax
       jne       short M00_L19
M00_L18:
       mov       r12,[r12+10]
       test      r12,r12
       jne       short M00_L17
       jmp       near ptr M00_L15
M00_L19:
       mov       rdx,[r12+8]
       mov       [rbp-40],rdx
       jmp       near ptr M00_L07
M00_L20:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 964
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
       call      qword ptr [7FFE6AC49030]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Collections.Generic.CollectionExtensions.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IList`1<System.__Canon>)]
       mov       rcx,[rbp-98]
       call      qword ptr [rax]
       mov       ebx,eax
       lea       rcx,[rbp-90]
       call      qword ptr [7FFE6AC49038]; CORINFO_HELP_JIT_PINVOKE_END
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
; DotNetTips.Spargine.Core.EnumHelper+<>c__5`1[[System.Net.Cache.RequestCacheLevel, System.Net.Primitives]].<GetItems>b__5_0(System.ValueTuple`2<System.Type,Boolean>)
       push      rbp
       sub       rsp,0D0
       lea       rbp,[rsp+0D0]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-0B0],ymm4
       vmovdqu   ymmword ptr [rbp-90],ymm4
       vmovdqu   ymmword ptr [rbp-70],ymm4
       vmovdqa   xmmword ptr [rbp-50],xmm4
       xor       eax,eax
       mov       [rbp-40],rax
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       dword ptr [rbp-98],3E8
; 			var (cachedEnumType, cachedFixNames) = key;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp+18]
       mov       rax,[rax]
       mov       [rbp-40],rax
       mov       rax,[rbp+18]
       movzx     eax,byte ptr [rax+8]
       mov       [rbp-44],eax
; 			var enumValues = (T[])Enum.GetValuesAsUnderlyingType(cachedEnumType);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rcx,[rbp-40]
       call      qword ptr [7FFE1908F0C0]; System.Enum.GetValuesAsUnderlyingType(System.Type)
       mov       [rbp-90],rax
       mov       rcx,[rbp-90]
       mov       rdx,7FFE190F9D70
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-90]
       mov       [rbp-0A0],rax
       mov       rdx,[rbp-0A0]
       mov       rcx,offset MT_System.Net.Cache.RequestCacheLevel[]
       call      qword ptr [7FFE18A458D8]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       [rbp-50],rax
; 			var length = enumValues.Length;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rax,[rbp-50]
       mov       eax,[rax+8]
       mov       [rbp-54],eax
; 			var result = new EnumValue[length];
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       movsxd    rdx,dword ptr [rbp-54]
       mov       rcx,offset MT_DotNetTips.Spargine.Core.EnumValue[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rbp-60],rax
; 			var enumNames = GetNames(typeof(T), cachedFixNames);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       edx,[rbp-44]
       mov       rcx,1FC9DA013F0
       call      qword ptr [7FFE1908F0D8]; DotNetTips.Spargine.Core.EnumHelper.GetNames(System.Type, Boolean)
       mov       [rbp-68],rax
; 			for (var valueIndex = 0; valueIndex < length; valueIndex++)
; 			     ^^^^^^^^^^^^^^^^^^
       xor       eax,eax
       mov       [rbp-6C],eax
       jmp       near ptr M02_L01
M02_L00:
       mov       rcx,7FFE190F9E78
       call      CORINFO_HELP_COUNTPROFILE32
; 				var value = Convert.ToInt32(enumValues[valueIndex], CultureInfo.InvariantCulture);
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rcx,offset MT_System.Net.Cache.RequestCacheLevel
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-80],rax
       mov       rax,[rbp-50]
       mov       ecx,[rbp-6C]
       cmp       ecx,[rax+8]
       jae       near ptr M02_L03
       mov       edx,ecx
       lea       rax,[rax+rdx*4+10]
       mov       eax,[rax]
       mov       rcx,[rbp-80]
       mov       [rcx+8],eax
       call      qword ptr [7FFE19085308]; System.Globalization.CultureInfo.get_InvariantCulture()
       mov       [rbp-0A8],rax
       mov       rdx,[rbp-0A8]
       mov       rcx,[rbp-80]
       call      qword ptr [7FFE1908F0F0]; System.Convert.ToInt32(System.Object, System.IFormatProvider)
       mov       [rbp-78],eax
; 				result[valueIndex] = new EnumValue(value, enumNames[valueIndex]);
; 				^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rcx,offset MT_DotNetTips.Spargine.Core.EnumValue
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-88],rax
       mov       rcx,[rbp-68]
       mov       edx,[rbp-6C]
       cmp       [rcx],ecx
       call      qword ptr [7FFE18B33578]; Precode of System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].get_Item(Int32)
       mov       [rbp-0B0],rax
       mov       r8,[rbp-0B0]
       lea       rdx,[rbp-78]
       mov       rcx,[rbp-88]
       call      qword ptr [7FFE1908F108]; DotNetTips.Spargine.Core.EnumValue..ctor(Int32 ByRef, System.String)
       movsxd    rdx,dword ptr [rbp-6C]
       mov       rcx,[rbp-60]
       mov       r8,[rbp-88]
       call      qword ptr [7FFE18A457B8]; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       eax,[rbp-6C]
       add       eax,1
       jo        short M02_L04
       mov       [rbp-6C],eax
M02_L01:
       mov       eax,[rbp-98]
       dec       eax
       mov       [rbp-98],eax
       cmp       dword ptr [rbp-98],0
       jg        short M02_L02
       lea       rcx,[rbp-98]
       mov       edx,71
       call      CORINFO_HELP_PATCHPOINT
M02_L02:
       mov       eax,[rbp-6C]
       cmp       eax,[rbp-54]
       jl        near ptr M02_L00
       mov       rcx,7FFE190F9E7C
       call      CORINFO_HELP_COUNTPROFILE32
; 			return Array.AsReadOnly(result);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       mov       rdx,[rbp-60]
       mov       rcx,7FFE190F9CE8
       call      qword ptr [7FFE18F6D2A8]; System.Array.AsReadOnly[[System.__Canon, System.Private.CoreLib]](System.__Canon[])
       nop
       add       rsp,0D0
       pop       rbp
       ret
M02_L03:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M02_L04:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 546
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,r8
       test      rdx,rdx
       je        short M03_L00
       lea       rcx,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M03_L00:
       call      qword ptr [7FFE19176D18]
       int       3
; Total bytes of code 44
```
```assembly
; System.Collections.Concurrent.ConcurrentDictionary`2[[System.ValueTuple`2[[System.__Canon, System.Private.CoreLib],[System.Boolean, System.Private.CoreLib]], System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].TryAddInternal(Tables<System.ValueTuple`2<System.__Canon,Boolean>,System.__Canon>, System.ValueTuple`2<System.__Canon,Boolean>, System.Nullable`1<Int32>, System.__Canon, Boolean, Boolean, System.__Canon ByRef)
       push      rbp
       sub       rsp,180
       lea       rbp,[rsp+180]
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-120],xmm4
       vmovdqa   xmmword ptr [rbp-110],xmm4
       mov       rax,0FFFFFFFFFFFFFF40
M04_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M04_L00
       mov       [rbp-40],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       [rbp+28],r9
       mov       dword ptr [rbp-0E0],3E8
       mov       rax,[rbp+18]
       mov       rax,[rax+8]
       mov       [rbp-48],rax
       mov       rax,[rbp+28]
       mov       [rbp-58],rax
       lea       rcx,[rbp-58]
       call      qword ptr [7FFE18F671C8]; System.Nullable`1[[System.Int32, System.Private.CoreLib]].get_HasValue()
       test      eax,eax
       jne       short M04_L01
       mov       rax,[rbp+20]
       vmovdqu   xmm0,xmmword ptr [rax]
       vmovdqu   xmmword ptr [rbp-0F0],xmm0
       lea       r8,[rbp-0F0]
       mov       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFE1908EF28]; System.Collections.Concurrent.ConcurrentDictionary`2[[System.ValueTuple`2[[System.__Canon, System.Private.CoreLib],[System.Boolean, System.Private.CoreLib]], System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].GetHashCode(System.Collections.Generic.IEqualityComparer`1<System.ValueTuple`2<System.__Canon,Boolean>>, System.ValueTuple`2<System.__Canon,Boolean>)
       mov       [rbp-0B0],eax
       jmp       short M04_L02
M04_L01:
       mov       rcx,7FFE191635F0
       call      CORINFO_HELP_COUNTPROFILE32
       lea       rcx,[rbp-58]
       call      qword ptr [7FFE18F671E0]; System.Nullable`1[[System.Int32, System.Private.CoreLib]].GetValueOrDefault()
       mov       [rbp-0B0],eax
M04_L02:
       mov       eax,[rbp-0B0]
       mov       [rbp-4C],eax
M04_L03:
       mov       eax,[rbp-0E0]
       dec       eax
       mov       [rbp-0E0],eax
       cmp       dword ptr [rbp-0E0],0
       jg        short M04_L04
       lea       rcx,[rbp-0E0]
       mov       edx,24
       call      CORINFO_HELP_PATCHPOINT
M04_L04:
       mov       rax,[rbp+18]
       mov       rax,[rax+18]
       mov       [rbp-60],rax
       mov       rax,[rbp+10]
       mov       rax,[rax]
       mov       [rbp-128],rax
       mov       rax,[rbp-128]
       mov       rax,[rax+30]
       mov       rax,[rax]
       mov       rax,[rax+18]
       mov       [rbp-130],rax
       cmp       qword ptr [rbp-130],0
       je        short M04_L05
       mov       rax,[rbp-130]
       mov       [rbp-0B8],rax
       jmp       short M04_L06
M04_L05:
       mov       rcx,[rbp-128]
       mov       rdx,7FFE190DBEA0
       call      qword ptr [7FFE18A4C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       [rbp-0B8],rax
M04_L06:
       lea       r9,[rbp-70]
       mov       rcx,[rbp-0B8]
       mov       rdx,[rbp+18]
       mov       r8d,[rbp-4C]
       call      qword ptr [7FFE1908FEB8]; System.Collections.Concurrent.ConcurrentDictionary`2[[System.ValueTuple`2[[System.__Canon, System.Private.CoreLib],[System.Boolean, System.Private.CoreLib]], System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].GetBucketAndLock(Tables<System.ValueTuple`2<System.__Canon,Boolean>,System.__Canon>, Int32, UInt32 ByRef)
       mov       [rbp-68],rax
       xor       eax,eax
       mov       [rbp-74],eax
       xor       eax,eax
       mov       [rbp-78],eax
       xor       eax,eax
       mov       [rbp-80],eax
       movzx     eax,byte ptr [rbp+40]
       test      eax,eax
       je        short M04_L07
       mov       rcx,7FFE191635F4
       call      CORINFO_HELP_COUNTPROFILE32
       lea       rdx,[rbp-80]
       mov       rax,[rbp-60]
       mov       ecx,[rbp-70]
       cmp       ecx,[rax+8]
       jae       near ptr M04_L20
       mov       r8d,ecx
       lea       rax,[rax+r8*8+10]
       mov       rcx,[rax]
       call      qword ptr [7FFE18A45998]; System.Threading.Monitor.Enter(System.Object, Boolean ByRef)
M04_L07:
       mov       rax,[rbp+10]
       mov       rax,[rax+8]
       cmp       rax,[rbp+18]
       je        short M04_L09
       mov       rax,[rbp+10]
       mov       rax,[rax+8]
       mov       [rbp+18],rax
       mov       rax,[rbp+18]
       mov       rax,[rax+8]
       cmp       rax,[rbp-48]
       je        short M04_L08
       mov       rcx,7FFE191635F8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+18]
       mov       rax,[rax+8]
       mov       [rbp-48],rax
       mov       rax,[rbp+20]
       vmovdqu   xmm0,xmmword ptr [rax]
       vmovdqu   xmmword ptr [rbp-100],xmm0
       lea       r8,[rbp-100]
       mov       rdx,[rbp-48]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFE1908EF28]; System.Collections.Concurrent.ConcurrentDictionary`2[[System.ValueTuple`2[[System.__Canon, System.Private.CoreLib],[System.Boolean, System.Private.CoreLib]], System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].GetHashCode(System.Collections.Generic.IEqualityComparer`1<System.ValueTuple`2<System.__Canon,Boolean>>, System.ValueTuple`2<System.__Canon,Boolean>)
       mov       [rbp-4C],eax
M04_L08:
       mov       rcx,7FFE191635FC
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M04_L25
M04_L09:
       xor       eax,eax
       mov       [rbp-84],eax
       xor       eax,eax
       mov       [rbp-90],rax
       mov       rax,[rbp-68]
       mov       rax,[rax]
       mov       [rbp-0A0],rax
       jmp       near ptr M04_L18
M04_L10:
       mov       rax,[rbp-0A0]
       mov       eax,[rax+18]
       cmp       eax,[rbp-4C]
       jne       near ptr M04_L17
       mov       rax,[rbp+10]
       mov       rax,[rax]
       mov       [rbp-138],rax
       mov       rax,[rbp-138]
       mov       rax,[rax+30]
       mov       rax,[rax]
       mov       rax,[rax+18]
       mov       [rbp-140],rax
       cmp       qword ptr [rbp-140],0
       je        short M04_L11
       mov       rax,[rbp-140]
       mov       [rbp-0C0],rax
       jmp       short M04_L12
M04_L11:
       mov       rcx,[rbp-138]
       mov       rdx,7FFE190DBEA0
       call      qword ptr [7FFE18A4C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       [rbp-0C0],rax
M04_L12:
       mov       rax,[rbp+20]
       vmovdqu   xmm0,xmmword ptr [rax]
       vmovdqu   xmmword ptr [rbp-110],xmm0
       lea       r9,[rbp-110]
       mov       rdx,[rbp-48]
       mov       r8,[rbp-0A0]
       mov       rcx,[rbp-0C0]
       call      qword ptr [7FFE1908FED0]
       test      eax,eax
       je        short M04_L13
       movzx     eax,byte ptr [rbp+38]
       test      eax,eax
       je        short M04_L15
       jmp       short M04_L14
M04_L13:
       mov       rcx,7FFE19163600
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M04_L17
M04_L14:
       mov       rax,[rbp-0A0]
       lea       rcx,[rax+8]
       mov       rdx,[rbp+30]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rbp+48]
       mov       rdx,[rbp+30]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       jmp       short M04_L16
M04_L15:
       mov       rcx,7FFE19163604
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0A0]
       mov       rdx,[rax+8]
       mov       rcx,[rbp+48]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
M04_L16:
       xor       eax,eax
       mov       [rbp-0AC],eax
       jmp       near ptr M04_L26
M04_L17:
       mov       rax,[rbp-0A0]
       mov       [rbp-90],rax
       mov       rcx,7FFE19163608
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0A0]
       mov       rax,[rax+10]
       mov       [rbp-0A0],rax
M04_L18:
       mov       eax,[rbp-0E0]
       dec       eax
       mov       [rbp-0E0],eax
       cmp       dword ptr [rbp-0E0],0
       jg        short M04_L19
       lea       rcx,[rbp-0E0]
       mov       edx,148
       call      CORINFO_HELP_PATCHPOINT
M04_L19:
       cmp       qword ptr [rbp-0A0],0
       jne       near ptr M04_L10
       mov       rax,[rbp+10]
       mov       rax,[rax]
       mov       [rbp-148],rax
       mov       rax,[rbp-148]
       mov       rax,[rax+30]
       mov       rax,[rax]
       mov       rax,[rax+50]
       mov       [rbp-150],rax
       cmp       qword ptr [rbp-150],0
       je        short M04_L22
       mov       rax,[rbp-150]
       mov       [rbp-0D0],rax
       jmp       short M04_L23
M04_L20:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M04_L21:
       call      CORINFO_HELP_OVERFLOW
       int       3
M04_L22:
       mov       rcx,[rbp-148]
       mov       rdx,7FFE19151DB0
       call      qword ptr [7FFE18A4C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       [rbp-0D0],rax
M04_L23:
       mov       rcx,[rbp-0D0]
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-0C8],rax
       mov       rax,[rbp+20]
       vmovdqu   xmm0,xmmword ptr [rax]
       vmovdqu   xmmword ptr [rbp-120],xmm0
       mov       rax,[rbp-68]
       mov       rax,[rax]
       mov       [rsp+20],rax
       lea       rdx,[rbp-120]
       mov       rcx,[rbp-0C8]
       mov       r8,[rbp+30]
       mov       r9d,[rbp-4C]
       call      qword ptr [7FFE1908FEE8]; System.Collections.Concurrent.ConcurrentDictionary`2+Node[[System.ValueTuple`2[[System.__Canon, System.Private.CoreLib],[System.Boolean, System.Private.CoreLib]], System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]]..ctor(System.ValueTuple`2<System.__Canon,Boolean>, System.__Canon, Int32, Node<System.ValueTuple`2<System.__Canon,Boolean>,System.__Canon>)
       mov       rax,[rbp-0C8]
       mov       [rbp-98],rax
       mov       rcx,[rbp-68]
       mov       rdx,[rbp-98]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rax,[rbp+18]
       mov       rax,[rax+20]
       mov       ecx,[rbp-70]
       cmp       ecx,[rax+8]
       jae       near ptr M04_L20
       mov       edx,ecx
       lea       rax,[rax+rdx*4+10]
       mov       [rbp-0D8],rax
       mov       rax,[rbp-0D8]
       mov       eax,[rax]
       add       eax,1
       jo        near ptr M04_L21
       mov       rcx,[rbp-0D8]
       mov       [rcx],eax
       mov       rax,[rbp+18]
       mov       rax,[rax+20]
       mov       ecx,[rbp-70]
       cmp       ecx,[rax+8]
       jae       near ptr M04_L20
       mov       edx,ecx
       lea       rax,[rax+rdx*4+10]
       mov       eax,[rax]
       mov       rcx,[rbp+10]
       cmp       eax,[rcx+10]
       jle       short M04_L24
       mov       rcx,7FFE1916360C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       dword ptr [rbp-74],1
M04_L24:
       call      M04_L30
       jmp       short M04_L27
M04_L25:
       call      M04_L30
       jmp       near ptr M04_L03
M04_L26:
       call      M04_L30
       jmp       short M04_L29
M04_L27:
       mov       eax,[rbp-74]
       or        eax,[rbp-78]
       test      eax,eax
       je        short M04_L28
       mov       rcx,7FFE19163618
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,[rbp+10]
       mov       rdx,[rbp+18]
       mov       r8d,[rbp-74]
       mov       r9d,[rbp-78]
       call      qword ptr [7FFE1908FF00]
M04_L28:
       mov       rcx,7FFE1916361C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,[rbp+48]
       mov       rdx,[rbp+30]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       eax,1
       add       rsp,180
       pop       rbp
       ret
M04_L29:
       mov       rcx,7FFE19163620
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,[rbp-0AC]
       add       rsp,180
       pop       rbp
       ret
M04_L30:
       sub       rsp,28
       movzx     eax,byte ptr [rbp-80]
       test      eax,eax
       je        short M04_L31
       mov       rcx,7FFE19163610
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-60]
       mov       ecx,[rbp-70]
       cmp       ecx,[rax+8]
       jae       short M04_L32
       mov       edx,ecx
       lea       rax,[rax+rdx*8+10]
       mov       rcx,[rax]
       call      qword ptr [7FFE18A46820]; System.Threading.Monitor.Exit(System.Object)
M04_L31:
       mov       rcx,7FFE19163614
       call      CORINFO_HELP_COUNTPROFILE32
       nop
       add       rsp,28
       ret
M04_L32:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1567
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.EnumHelperBenchmark.FlagCount()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rcx,offset MT_System.AttributeTargets
       call      CORINFO_HELP_NEWSFAST
       mov       rcx,rax
       mov       dword ptr [rcx+8],1C4
       call      qword ptr [7FFE19046F40]; System.Enum.GetValue()
       test      rax,rax
       jne       short M00_L00
       xor       esi,esi
       jmp       short M00_L01
M00_L00:
       mov       rdx,rax
       mov       rcx,offset MT_System.IConvertible
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastInterface(Void*, System.Object)
       mov       rcx,rax
       mov       r11,7FFE189708B8
       xor       edx,edx
       call      qword ptr [r11]
       mov       rsi,rax
M00_L01:
       xor       eax,eax
       popcnt    rax,rsi
       mov       rcx,[rbx+90]
       mov       [rcx+38],eax
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 112
```
```assembly
; System.Enum.GetValue()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
M01_L00:
       lea       rsi,[rbx+8]
       mov       rcx,[rbx]
       call      00007FFE78672970
       add       eax,0FFFFFFFE
       cmp       eax,6
       jne       short M01_L02
       mov       rcx,offset MT_System.Int32
       call      CORINFO_HELP_NEWSFAST
       mov       ecx,[rsi]
       mov       [rax+8],ecx
M01_L01:
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M01_L02:
       cmp       eax,17
       ja        short M01_L03
       mov       ecx,eax
       lea       rax,[7FFE18ABFEA0]
       mov       eax,[rax+rcx*4]
       lea       rdx,[M01_L00]
       add       rax,rdx
       jmp       rax
M01_L03:
       call      qword ptr [7FFE1904F450]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
       mov       rcx,offset MT_System.SByte
       call      CORINFO_HELP_NEWSFAST
       movsx     rcx,byte ptr [rsi]
       mov       [rax+8],cl
       jmp       short M01_L01
       mov       rcx,offset MT_System.Byte
       call      CORINFO_HELP_NEWSFAST
       movzx     ecx,byte ptr [rsi]
       mov       [rax+8],cl
       jmp       short M01_L01
       mov       rcx,offset MT_System.Int16
       call      CORINFO_HELP_NEWSFAST
       movsx     rcx,word ptr [rsi]
       mov       [rax+8],cx
       jmp       short M01_L01
       mov       rcx,offset MT_System.UInt16
       call      CORINFO_HELP_NEWSFAST
       movzx     ecx,word ptr [rsi]
       mov       [rax+8],cx
       jmp       near ptr M01_L01
       mov       rcx,offset MT_System.UInt32
       call      CORINFO_HELP_NEWSFAST
       mov       ecx,[rsi]
       mov       [rax+8],ecx
       jmp       near ptr M01_L01
       mov       rcx,offset MT_System.Int64
       call      CORINFO_HELP_NEWSFAST
       mov       rcx,[rsi]
       mov       [rax+8],rcx
       jmp       near ptr M01_L01
       mov       rcx,offset MT_System.UInt64
       call      CORINFO_HELP_NEWSFAST
       mov       rcx,[rsi]
       mov       [rax+8],rcx
       jmp       near ptr M01_L01
       mov       rcx,offset MT_System.Single
       call      CORINFO_HELP_NEWSFAST
       vmovss    xmm0,dword ptr [rsi]
       vmovss    dword ptr [rax+8],xmm0
       jmp       near ptr M01_L01
       mov       rcx,offset MT_System.Double
       call      CORINFO_HELP_NEWSFAST
       vmovsd    xmm0,qword ptr [rsi]
       vmovsd    qword ptr [rax+8],xmm0
       jmp       near ptr M01_L01
       mov       rcx,offset MT_System.IntPtr
       call      CORINFO_HELP_NEWSFAST
       mov       rcx,[rsi]
       mov       [rax+8],rcx
       jmp       near ptr M01_L01
       mov       rcx,offset MT_System.UIntPtr
       call      CORINFO_HELP_NEWSFAST
       mov       rcx,[rsi]
       mov       [rax+8],rcx
       jmp       near ptr M01_L01
       mov       rcx,offset MT_System.Char
       call      CORINFO_HELP_NEWSFAST
       movzx     ecx,word ptr [rsi]
       mov       [rax+8],cx
       jmp       near ptr M01_L01
       mov       rcx,offset MT_System.Boolean
       call      CORINFO_HELP_NEWSFAST
       movzx     ecx,byte ptr [rsi]
       mov       [rax+8],cl
       jmp       near ptr M01_L01
; Total bytes of code 443
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.ChkCastInterface(Void*, System.Object)
       test      rdx,rdx
       je        short M02_L01
       mov       rax,[rdx]
       movzx     r8d,word ptr [rax+0E]
       test      r8,r8
       je        short M02_L05
       mov       rax,[rax+38]
       cmp       r8,4
       jl        short M02_L04
       cmp       [rax],rcx
       je        short M02_L01
M02_L00:
       cmp       [rax+8],rcx
       je        short M02_L01
       cmp       [rax+10],rcx
       je        short M02_L01
       cmp       [rax+18],rcx
       jne       short M02_L03
M02_L01:
       mov       rax,rdx
       ret
M02_L02:
       cmp       [rax],rcx
       je        short M02_L01
       jmp       short M02_L00
M02_L03:
       add       rax,20
       add       r8,0FFFFFFFFFFFFFFFC
       cmp       r8,4
       jge       short M02_L02
       test      r8,r8
       je        short M02_L05
M02_L04:
       cmp       [rax],rcx
       je        short M02_L01
       add       rax,8
       dec       r8
       test      r8,r8
       jg        short M02_L04
M02_L05:
       jmp       qword ptr [7FFE1904F2D0]
; Total bytes of code 104
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.EnumHelperBenchmark.GetDescription()
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,38
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       dword ptr [rsp+34],6D
       mov       rcx,offset MT_System.RuntimeType+IGenericCacheEntry<System.Enum+EnumInfo<System.UInt32>>
       mov       rsi,210632813F0
       mov       rdx,rsi
       call      qword ptr [7FFE190ED0E0]; System.RuntimeType+IGenericCacheEntry`1[[System.__Canon, System.Private.CoreLib]].Find(System.RuntimeType)
       mov       rcx,rax
       test      rcx,rcx
       je        near ptr M00_L03
       cmp       qword ptr [rcx+10],0
       je        near ptr M00_L03
M00_L00:
       mov       edx,[rsp+34]
       call      qword ptr [7FFE1905E688]; System.Enum.GetNameInlined[[System.UInt32, System.Private.CoreLib]](EnumInfo`1<UInt32>, UInt32)
       mov       rdi,rax
       test      rdi,rdi
       je        near ptr M00_L04
       mov       rdx,rdi
       mov       rcx,rsi
       mov       r8d,1C
       call      qword ptr [7FFE1896A490]; System.RuntimeType.GetField(System.String, System.Reflection.BindingFlags)
       mov       rsi,rax
       test      rsi,rsi
       je        near ptr M00_L05
       mov       rdx,rsi
       mov       rcx,7FFE190B16D0
       xor       r8d,r8d
       call      qword ptr [7FFE18F467A8]; System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.MemberInfo, Boolean)
       mov       rbp,rax
       test      rbp,rbp
       jne       near ptr M00_L06
M00_L01:
       mov       rdx,rsi
       mov       rcx,7FFE190B1758
       xor       r8d,r8d
       call      qword ptr [7FFE18F467A8]; System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.MemberInfo, Boolean)
       mov       rbp,rax
       test      rbp,rbp
       je        short M00_L05
       mov       rcx,[rbp+8]
       call      qword ptr [7FFE18C4E4F0]; System.String.IsNullOrEmpty(System.String)
       test      eax,eax
       jne       short M00_L05
       mov       rsi,[rbp+8]
M00_L02:
       mov       [rsp+28],rsi
       mov       rcx,[rbx+90]
       lea       r8,[rsp+28]
       mov       rdx,7FFE190B41C8
       cmp       [rcx],ecx
       call      qword ptr [7FFE1905E7F0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,38
       pop       rbx
       pop       rbp
       pop       rsi
       pop       rdi
       ret
M00_L03:
       mov       rcx,rsi
       mov       edx,1
       call      qword ptr [7FFE18C4DF50]; System.Enum.<GetEnumInfo>g__InitializeEnumInfo|5_0[[System.UInt32, System.Private.CoreLib]](System.RuntimeType, Boolean)
       mov       rcx,rax
       jmp       near ptr M00_L00
M00_L04:
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Data.CountryName
       call      CORINFO_HELP_NEWSFAST
       mov       dword ptr [rax+8],6D
       mov       rcx,rax
       call      qword ptr [7FFE18966098]; System.Enum.ToString()
       mov       rsi,rax
       jmp       short M00_L02
M00_L05:
       mov       rsi,rdi
       jmp       short M00_L02
M00_L06:
       mov       rcx,rbp
       mov       rax,[rbp]
       mov       rax,[rax+40]
       call      qword ptr [rax+38]
       mov       rcx,rax
       call      qword ptr [7FFE18C4E4F0]; System.String.IsNullOrEmpty(System.String)
       test      eax,eax
       jne       near ptr M00_L01
       mov       rcx,rbp
       mov       rax,[rbp]
       mov       rax,[rax+40]
       call      qword ptr [rax+38]
       mov       rsi,rax
       jmp       near ptr M00_L02
; Total bytes of code 373
```
```assembly
; System.RuntimeType+IGenericCacheEntry`1[[System.__Canon, System.Private.CoreLib]].Find(System.RuntimeType)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       [rsp+20],rcx
       mov       rbx,rcx
       mov       rcx,[rdx+10]
       test      rcx,rcx
       je        short M01_L01
       mov       rax,[rcx]
       test      rax,rax
       je        short M01_L01
M01_L00:
       mov       rsi,[rax+80]
       test      rsi,rsi
       je        short M01_L05
       mov       rcx,[rbx+30]
       mov       rcx,[rcx]
       mov       rcx,[rcx]
       mov       rdx,rsi
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfAny(Void*, System.Object)
       test      rax,rax
       je        short M01_L02
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M01_L01:
       mov       rcx,rdx
       call      qword ptr [7FFE18A27C30]; System.RuntimeType.InitializeCache()
       jmp       short M01_L00
M01_L02:
       mov       rdx,rsi
       mov       rcx,offset MT_System.RuntimeType+CompositeCacheEntry
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
       test      rsi,rsi
       je        short M01_L05
       mov       rcx,[rbx+30]
       mov       rcx,[rcx]
       mov       rax,[rcx+18]
       test      rax,rax
       je        short M01_L03
       jmp       short M01_L04
M01_L03:
       mov       rcx,rbx
       mov       rdx,7FFE18B50C98
       call      qword ptr [7FFE18A2C5A0]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
M01_L04:
       mov       rcx,rsi
       call      rax
       mov       rax,[rax]
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M01_L05:
       xor       eax,eax
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 171
```
```assembly
; System.Enum.GetNameInlined[[System.UInt32, System.Private.CoreLib]](EnumInfo`1<UInt32>, UInt32)
       push      rsi
       push      rbx
       sub       rsp,28
       mov       r8d,edx
       mov       rbx,[rcx+10]
       cmp       byte ptr [rcx+19],0
       je        short M02_L00
       mov       esi,[rbx+8]
       cmp       esi,r8d
       jbe       short M02_L05
       mov       eax,r8d
       mov       rax,[rbx+rax*8+10]
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M02_L00:
       mov       rcx,[rcx+8]
       test      rcx,rcx
       jne       short M02_L01
       xor       eax,eax
       xor       r10d,r10d
       jmp       short M02_L02
M02_L01:
       lea       rax,[rcx+10]
       mov       r10d,[rcx+8]
M02_L02:
       cmp       dword ptr [rcx+8],20
       jle       short M02_L03
       mov       rcx,rax
       mov       edx,r10d
       call      qword ptr [7FFE190E7048]
       jmp       short M02_L04
M02_L03:
       mov       rcx,rax
       mov       edx,r8d
       mov       r8d,r10d
       call      qword ptr [7FFE190E7258]; System.SpanHelpers.NonPackedIndexOfValueType[[System.Int32, System.Private.CoreLib],[System.SpanHelpers+DontNegate`1[[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](Int32 ByRef, Int32, Int32)
M02_L04:
       mov       esi,[rbx+8]
       cmp       esi,eax
       jbe       short M02_L05
       mov       eax,eax
       mov       rax,[rbx+rax*8+10]
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M02_L05:
       xor       eax,eax
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
; Total bytes of code 131
```
```assembly
; System.RuntimeType.GetField(System.String, System.Reflection.BindingFlags)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,28
       mov       rsi,rcx
       mov       rdi,rdx
       mov       ebx,r8d
       test      rdi,rdi
       je        near ptr M03_L16
       test      bl,1
       jne       short M03_L01
       mov       ebp,1
M03_L00:
       cmp       qword ptr [rsi+10],0
       je        short M03_L02
       mov       rcx,[rsi+10]
       mov       r14,[rcx]
       test      r14,r14
       je        short M03_L02
       mov       rsi,r14
       jmp       short M03_L03
M03_L01:
       mov       rcx,1CFE4400100
       mov       rcx,[rcx]
       mov       rdx,rdi
       call      qword ptr [7FFE190E6088]
       mov       rdi,rax
       mov       ebp,2
       jmp       short M03_L00
M03_L02:
       mov       rcx,rsi
       call      qword ptr [7FFE18A27C30]; System.RuntimeType.InitializeCache()
       mov       rsi,rax
M03_L03:
       mov       r14d,ebp
       mov       r15,rdi
       cmp       [rsi],sil
       lea       r13,[rsi+50]
       mov       r12,[r13]
       test      r12,r12
       je        near ptr M03_L17
M03_L04:
       mov       rsi,r12
       cmp       [rsi],sil
       cmp       r14d,1
       jne       near ptr M03_L18
       mov       rbp,[rsi+20]
       test      rbp,rbp
       je        near ptr M03_L21
       test      r15,r15
       je        short M03_L05
       mov       rcx,r15
       call      qword ptr [7FFE18A266D0]; System.String.GetNonRandomizedHashCode()
       jmp       short M03_L06
M03_L05:
       movsx     rdx,byte ptr [0]
       mov       edx,[0]
       add       edx,edx
       movsx     rcx,byte ptr [0]
       xor       ecx,ecx
       mov       r8d,0BE7A73BD
       mov       r9d,50C7B984
       call      qword ptr [7FFE18E5D9B0]; System.Marvin.ComputeHash32(Byte ByRef, UInt32, UInt32, UInt32)
M03_L06:
       mov       edx,eax
       not       eax
       test      edx,edx
       cmovl     edx,eax
       mov       r12,[rbp+8]
       mov       edi,[r12+8]
       mov       eax,edx
       cdq
       idiv      edi
       mov       r14d,edx
       cmp       r14d,edi
       jae       near ptr M03_L31
       mov       r8d,r14d
       mov       rcx,[r12+r8*8+10]
       test      rcx,rcx
       je        near ptr M03_L21
M03_L07:
       cmp       rcx,r15
       je        short M03_L08
       test      r15,r15
       je        near ptr M03_L20
       mov       r8d,[rcx+8]
       cmp       r8d,[r15+8]
       jne       near ptr M03_L20
       add       rcx,0C
       add       r8d,r8d
       lea       rdx,[r15+0C]
       call      qword ptr [7FFE18A2FBB8]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       test      eax,eax
       je        near ptr M03_L20
M03_L08:
       mov       rcx,[rbp+10]
       cmp       r14d,[rcx+8]
       jae       near ptr M03_L31
       mov       edx,r14d
       mov       rdi,[rcx+rdx*8+10]
M03_L09:
       test      rdi,rdi
       je        near ptr M03_L22
M03_L10:
       xor       esi,esi
       xor       ebx,2
       xor       ebp,ebp
       mov       r14d,[rdi+8]
       mov       r15d,10
       inc       r14d
       jmp       short M03_L14
M03_L11:
       mov       r13,[rdi+r15]
       mov       ecx,[r13+18]
       mov       eax,ebx
       and       eax,ecx
       cmp       eax,ecx
       jne       short M03_L13
       test      rsi,rsi
       jne       near ptr M03_L27
M03_L12:
       mov       rsi,r13
M03_L13:
       add       r15,8
M03_L14:
       dec       r14d
       jne       short M03_L11
       test      ebp,ebp
       jne       near ptr M03_L29
M03_L15:
       mov       rax,rsi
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
M03_L16:
       mov       ecx,3E7
       mov       rdx,7FFE18964000
       call      qword ptr [7FFE18C47798]
       mov       rcx,rax
       call      qword ptr [7FFE190E4F90]
       int       3
M03_L17:
       mov       rcx,offset MT_System.RuntimeType+RuntimeTypeCache+MemberInfoCache<System.Reflection.RuntimeFieldInfo>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       lea       rcx,[r12+10]
       mov       rdx,rsi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,r13
       mov       rdx,r12
       xor       r8d,r8d
       call      00007FFE786557D0
       mov       rsi,rax
       test      rsi,rsi
       cmove     rsi,r12
       mov       r12,rsi
       jmp       near ptr M03_L04
M03_L18:
       cmp       ebp,2
       je        short M03_L23
       cmp       byte ptr [r12+18],0
       je        near ptr M03_L26
       jmp       near ptr M03_L25
M03_L19:
       cmp       r14d,edi
       jae       near ptr M03_L31
       mov       ecx,r14d
       mov       rcx,[r12+rcx*8+10]
       test      rcx,rcx
       je        short M03_L21
       jmp       near ptr M03_L07
M03_L20:
       inc       r14d
       mov       edi,[r12+8]
       cmp       edi,r14d
       jg        short M03_L19
       sub       r14d,edi
       jmp       short M03_L19
M03_L21:
       xor       edi,edi
       jmp       near ptr M03_L09
M03_L22:
       mov       rcx,rsi
       mov       rdx,r15
       mov       r8d,1
       mov       r9d,2
       call      qword ptr [7FFE18A2D2C0]; System.RuntimeType+RuntimeTypeCache+MemberInfoCache`1[[System.__Canon, System.Private.CoreLib]].Populate(System.String, MemberListType, CacheType)
       mov       rdi,rax
       jmp       near ptr M03_L10
M03_L23:
       lea       rcx,[r12+28]
       mov       r8,rdi
       mov       rdx,offset MT_System.Reflection.CerHashtable<System.String, System.Reflection.RuntimeFieldInfo[]>
       call      qword ptr [7FFE18A2F408]; System.Reflection.CerHashtable`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].get_Item(System.__Canon)
       test      rax,rax
       jne       short M03_L24
       mov       rcx,r12
       mov       rdx,rdi
       mov       r8d,2
       mov       r9d,2
       call      qword ptr [7FFE18A2D2C0]; System.RuntimeType+RuntimeTypeCache+MemberInfoCache`1[[System.__Canon, System.Private.CoreLib]].Populate(System.String, MemberListType, CacheType)
M03_L24:
       mov       rdi,rax
       jmp       near ptr M03_L10
M03_L25:
       mov       rdi,[r12+8]
       jmp       near ptr M03_L10
M03_L26:
       mov       rcx,r12
       mov       r8d,ebp
       xor       edx,edx
       mov       r9d,2
       call      qword ptr [7FFE18A2D2C0]; System.RuntimeType+RuntimeTypeCache+MemberInfoCache`1[[System.__Canon, System.Private.CoreLib]].Populate(System.String, MemberListType, CacheType)
       mov       rdi,rax
       jmp       near ptr M03_L10
M03_L27:
       mov       rcx,r13
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+38]
       mov       r12,rax
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+40]
       call      qword ptr [rax+38]
       cmp       r12,rax
       je        near ptr M03_L30
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+40]
       call      qword ptr [rax+38]
       mov       rcx,rax
       cmp       [rcx],ecx
       call      qword ptr [7FFE18A2ED78]; System.Type.get_IsInterface()
       test      eax,eax
       je        short M03_L28
       mov       rcx,r13
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+38]
       mov       rcx,rax
       cmp       [rcx],ecx
       call      qword ptr [7FFE18A2ED78]; System.Type.get_IsInterface()
       test      eax,eax
       je        short M03_L28
       mov       ebp,1
M03_L28:
       mov       rcx,r13
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+38]
       mov       r12,rax
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+40]
       call      qword ptr [rax+38]
       mov       rdx,rax
       mov       rcx,r12
       mov       rax,[r12]
       mov       rax,[rax+0B0]
       call      qword ptr [rax+18]
       test      eax,eax
       jne       near ptr M03_L12
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+40]
       call      qword ptr [rax+38]
       mov       rcx,rax
       cmp       [rcx],ecx
       call      qword ptr [7FFE18A2ED78]; System.Type.get_IsInterface()
       test      eax,eax
       je        near ptr M03_L13
       jmp       near ptr M03_L12
M03_L29:
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+40]
       call      qword ptr [rax+38]
       mov       rcx,rax
       cmp       [rcx],ecx
       call      qword ptr [7FFE18A2ED78]; System.Type.get_IsInterface()
       test      eax,eax
       je        near ptr M03_L15
M03_L30:
       mov       rcx,rsi
       call      qword ptr [7FFE190E6370]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M03_L31:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1004
```
```assembly
; System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.MemberInfo, Boolean)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,78
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+40],ymm4
       vmovdqa   xmmword ptr [rsp+60],xmm4
       mov       [rsp+70],rcx
       mov       rbx,rdx
       mov       esi,r8d
       test      rbx,rbx
       je        near ptr M04_L21
       mov       rcx,[rcx+18]
       mov       rdi,[rcx]
       mov       rcx,rdi
       call      System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       mov       rbp,rax
       mov       rcx,[rbp+18]
       test      cl,2
       jne       near ptr M04_L22
       mov       ecx,[rcx]
       and       ecx,0F0000
       cmp       ecx,0C0000
       sete      cl
       movzx     ecx,cl
M04_L00:
       test      ecx,ecx
       jne       near ptr M04_L23
       mov       rcx,rbp
       call      00007FFE7865F330
       test      eax,eax
       jne       near ptr M04_L24
       mov       rcx,[rbp+18]
       test      cl,2
       jne       near ptr M04_L16
       mov       rcx,[rcx+10]
       test      rcx,rcx
       je        near ptr M04_L16
       mov       rax,[rcx+20]
       add       rax,10
       mov       rax,[rax]
       test      rax,rax
       je        near ptr M04_L30
M04_L01:
       mov       rcx,rax
M04_L02:
       test      rcx,rcx
       je        near ptr M04_L32
M04_L03:
       mov       rax,21063271A60
       cmp       rcx,rax
       jne       near ptr M04_L31
M04_L04:
       mov       rcx,offset MT_System.Reflection.MdFieldInfo
       cmp       [rbx],rcx
       jne       near ptr M04_L33
       mov       r14d,4
M04_L05:
       cmp       r14d,2
       je        near ptr M04_L35
       cmp       r14d,10
       je        near ptr M04_L34
       mov       rcx,offset MT_System.Reflection.MdFieldInfo
       cmp       [rbx],rcx
       jne       near ptr M04_L56
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rsp+58],xmm0
       vmovdqu   xmmword ptr [rsp+60],xmm0
       mov       rcx,210632719B8
       cmp       rbp,rcx
       je        near ptr M04_L36
       mov       rcx,21063271A60
       cmp       rbp,rcx
       sete      sil
       movzx     esi,sil
M04_L06:
       test      esi,esi
       jne       near ptr M04_L44
       mov       rcx,1CFCE4001C8
       mov       r14,[rcx]
       mov       rdx,rbp
       cmp       qword ptr [r14+8],0
       je        near ptr M04_L10
       mov       r15,[r14+10]
       xor       r13d,r13d
       mov       r12,[r14+18]
       mov       rcx,offset MT_System.Collections.Generic.ObjectEqualityComparer<System.RuntimeType>
       cmp       [r12],rcx
       jne       near ptr M04_L39
       mov       [rsp+48],rdx
       xor       ecx,ecx
       mov       [rsp+40],rcx
       lea       rcx,[rsp+48]
       cmp       qword ptr [rsp+40],0
       jne       short M04_L07
       mov       rcx,[rsp+48]
       mov       [rsp+40],rcx
       lea       rcx,[rsp+40]
       cmp       qword ptr [rsp+40],0
       je        near ptr M04_L37
M04_L07:
       mov       rax,[rcx]
       mov       [rsp+30],rax
       mov       rcx,offset MT_System.RuntimeType
       cmp       [rax],rcx
       jne       near ptr M04_L38
       mov       rcx,rax
       call      00007FFE78630F30
       test      eax,eax
       je        near ptr M04_L17
M04_L08:
       xor       ecx,ecx
       mov       [rsp+40],rcx
M04_L09:
       mov       [rsp+54],eax
       mov       rdx,[r14+8]
       mov       ecx,eax
       imul      rcx,[r14+20]
       shr       rcx,20
       inc       rcx
       mov       r8d,[rdx+8]
       imul      rcx,r8
       shr       rcx,20
       cmp       ecx,[rdx+8]
       jae       near ptr M04_L58
       mov       ecx,ecx
       lea       rdx,[rdx+rcx*4+10]
       mov       r10d,[rdx]
       dec       r10d
       jns       near ptr M04_L40
M04_L10:
       mov       rsi,[rbx+10]
       cmp       [rsi],sil
       mov       rcx,rsi
       call      00007FFE7865C870
       mov       rcx,rax
       test      rcx,rcx
       je        near ptr M04_L51
M04_L11:
       mov       edx,[rbx+1C]
       mov       r8d,[rsp+68]
       mov       r9,rbp
       call      qword ptr [7FFE18A2E9B8]; System.Reflection.CustomAttribute.GetCustomAttributes(System.Reflection.RuntimeModule, Int32, Int32, System.RuntimeType)
       mov       rbx,rax
       cmp       dword ptr [rsp+68],0
       jle       short M04_L12
       mov       r9d,[rbx+8]
       sub       r9d,[rsp+68]
       cmp       dword ptr [rsp+68],1
       jne       near ptr M04_L18
       movsxd    rdx,r9d
       mov       rcx,rbx
       mov       r8,[rsp+60]
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
M04_L12:
       mov       rbp,rbx
       test      rbp,rbp
       je        short M04_L13
       mov       rdx,offset MT_System.ComponentModel.DescriptionAttribute[]
       cmp       [rbp],rdx
       je        short M04_L13
       mov       rdx,rbx
       mov       rcx,offset MT_System.Attribute[]
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       rbp,rax
M04_L13:
       test      rbp,rbp
       je        near ptr M04_L20
       mov       ecx,[rbp+8]
       test      ecx,ecx
       je        near ptr M04_L20
       test      ecx,ecx
       je        near ptr M04_L58
       mov       rax,[rbp+10]
       mov       rdx,rax
       cmp       ecx,1
       jne       near ptr M04_L57
M04_L14:
       mov       rax,rdx
       test      rax,rax
       je        short M04_L15
       mov       rcx,rdi
       cmp       [rax],rcx
       je        short M04_L15
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
M04_L15:
       nop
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
M04_L16:
       xor       eax,eax
       jmp       near ptr M04_L01
M04_L17:
       mov       rcx,[rsp+30]
       call      qword ptr [7FFE18A2E970]; System.Runtime.CompilerServices.RuntimeHelpers.<GetHashCode>g__GetHashCodeWorker|15_0(System.Object)
       jmp       near ptr M04_L08
M04_L18:
       mov       rcx,[rsp+58]
       mov       esi,[rsp+68]
       test      rcx,rcx
       je        near ptr M04_L55
       mov       rdx,[rcx]
       cmp       rdx,[rbx]
       jne       near ptr M04_L55
       cmp       dword ptr [rdx+4],18
       jne       near ptr M04_L55
       test      r9d,r9d
       jl        near ptr M04_L55
       cmp       esi,[rcx+8]
       ja        near ptr M04_L55
       lea       r8d,[r9+rsi]
       cmp       r8d,[rbx+8]
       ja        near ptr M04_L55
       movzx     r8d,word ptr [rdx]
       mov       eax,esi
       imul      rax,r8
       add       rcx,10
       mov       r10,rcx
       mov       ecx,r9d
       imul      rcx,r8
       lea       rcx,[rbx+rcx+10]
       test      dword ptr [rdx],1000000
       je        near ptr M04_L53
       cmp       rax,4000
       jbe       short M04_L19
       mov       rdx,r10
       mov       r8,rax
       call      qword ptr [7FFE1905FDE0]
       jmp       near ptr M04_L12
M04_L19:
       mov       rdx,r10
       mov       r8,rax
       call      00007FFE786306F0
       cmp       dword ptr [7FFE78973B10],0
       je        near ptr M04_L12
       jmp       near ptr M04_L52
M04_L20:
       xor       edx,edx
       jmp       near ptr M04_L14
M04_L21:
       mov       ecx,1A1
       mov       rdx,7FFE18964000
       call      qword ptr [7FFE18C47798]
       mov       rcx,rax
       call      qword ptr [7FFE190E4F90]
       int       3
M04_L22:
       xor       ecx,ecx
       jmp       near ptr M04_L00
M04_L23:
       xor       ecx,ecx
       jmp       near ptr M04_L02
M04_L24:
       mov       rcx,rbp
       call      qword ptr [7FFE1896A400]
       mov       r14,rax
       mov       r15,210632719B8
       xor       r13d,r13d
       jmp       short M04_L28
M04_L25:
       mov       rdx,[r14+r13*8+10]
       mov       rcx,offset MT_System.RuntimeType
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastClass(Void*, System.Object)
       mov       r12,rax
       mov       rcx,r12
       cmp       [rcx],ecx
       call      qword ptr [7FFE18A2D398]; System.RuntimeType.get_IsActualInterface()
       test      eax,eax
       jne       short M04_L27
       mov       rcx,r12
       call      00007FFE7865F330
       test      eax,eax
       je        short M04_L26
       mov       rcx,r12
       call      qword ptr [7FFE1896A3F8]
       mov       ecx,eax
       and       ecx,4
       and       eax,8
       or        ecx,eax
       je        short M04_L27
M04_L26:
       mov       r15,r12
M04_L27:
       inc       r13d
M04_L28:
       cmp       [r14+8],r13d
       jg        short M04_L25
       mov       rcx,210632719B8
       cmp       r15,rcx
       jne       short M04_L29
       mov       rcx,rbp
       call      qword ptr [7FFE1896A3F8]
       mov       rcx,21063274B90
       test      al,8
       cmovne    r15,rcx
M04_L29:
       mov       rcx,r15
       jmp       near ptr M04_L02
M04_L30:
       call      qword ptr [7FFE18A25C80]; System.RuntimeTypeHandle.GetRuntimeTypeFromHandleSlow(IntPtr)
       jmp       near ptr M04_L01
M04_L31:
       call      qword ptr [7FFE18A2DB00]; System.RuntimeType.GetBaseType()
       mov       rcx,rax
       test      rcx,rcx
       jne       near ptr M04_L03
M04_L32:
       mov       rcx,offset MT_System.Attribute
       cmp       rdi,rcx
       je        near ptr M04_L04
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFE190E5E18]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFE18DA43C0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M04_L33:
       mov       rcx,rbx
       mov       rax,[rbx]
       mov       rax,[rax+40]
       call      qword ptr [rax+28]
       mov       r14d,eax
       jmp       near ptr M04_L05
M04_L34:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Reflection.PropertyInfo
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastClass(Void*, System.Object)
       mov       rcx,rax
       mov       rdx,rbp
       movzx     r8d,sil
       call      qword ptr [7FFE18F4CFA8]; System.Attribute.InternalGetCustomAttributes(System.Reflection.PropertyInfo, System.Type, Boolean)
       mov       rbp,rax
       jmp       near ptr M04_L13
M04_L35:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Reflection.EventInfo
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastClass(Void*, System.Object)
       mov       rcx,rax
       mov       rdx,rbp
       movzx     r8d,sil
       call      qword ptr [7FFE190E5E30]
       mov       rbp,rax
       jmp       near ptr M04_L13
M04_L36:
       mov       esi,1
       jmp       near ptr M04_L06
M04_L37:
       xor       eax,eax
       jmp       near ptr M04_L08
M04_L38:
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+40]
       call      qword ptr [rax+18]
       jmp       near ptr M04_L08
M04_L39:
       mov       rcx,r12
       mov       r11,7FFE18970AB0
       call      qword ptr [r11]
       jmp       near ptr M04_L09
M04_L40:
       mov       r14d,[r15+8]
       cmp       r10d,r14d
       jae       near ptr M04_L58
       mov       edx,r10d
       shl       rdx,4
       lea       r10,[r15+rdx+10]
       mov       [rsp+38],r10
       cmp       [r10+8],eax
       jne       short M04_L41
       mov       rdx,[r10]
       mov       rcx,r12
       mov       r8,rbp
       mov       r11,7FFE18970AB8
       call      qword ptr [r11]
       test      eax,eax
       mov       r10,[rsp+38]
       jne       short M04_L42
M04_L41:
       mov       r10d,[r10+0C]
       inc       r13d
       cmp       r14d,r13d
       jb        short M04_L43
       test      r10d,r10d
       mov       eax,[rsp+54]
       jge       short M04_L40
       jmp       near ptr M04_L10
M04_L42:
       mov       rcx,21063271AF8
       cmp       rbp,rcx
       jne       short M04_L46
       jmp       short M04_L44
M04_L43:
       call      qword ptr [7FFE18C47A08]
       int       3
M04_L44:
       mov       rcx,rbx
       call      qword ptr [7FFE190E6190]
       test      rax,rax
       je        short M04_L45
       lea       rcx,[rsp+58]
       mov       r8,rax
       mov       rdx,offset MT_System.RuntimeType+ListBuilder<System.Attribute>
       call      qword ptr [7FFE18A2D4B8]; System.RuntimeType+ListBuilder`1[[System.__Canon, System.Private.CoreLib]].Add(System.__Canon)
M04_L45:
       test      esi,esi
       jne       short M04_L47
M04_L46:
       mov       rcx,21063271AA8
       cmp       rbp,rcx
       jne       short M04_L49
M04_L47:
       mov       rcx,rbx
       call      qword ptr [7FFE190E61A8]
       test      rax,rax
       je        short M04_L48
       lea       rcx,[rsp+58]
       mov       r8,rax
       mov       rdx,offset MT_System.RuntimeType+ListBuilder<System.Attribute>
       call      qword ptr [7FFE18A2D4B8]; System.RuntimeType+ListBuilder`1[[System.__Canon, System.Private.CoreLib]].Add(System.__Canon)
M04_L48:
       test      esi,esi
       jne       short M04_L50
M04_L49:
       mov       rcx,21063271B48
       cmp       rbp,rcx
       jne       near ptr M04_L10
M04_L50:
       test      byte ptr [rbx+30],80
       je        near ptr M04_L10
       mov       rcx,offset MT_System.NonSerializedAttribute
       call      CORINFO_HELP_NEWSFAST
       mov       r8,rax
       lea       rcx,[rsp+58]
       mov       rdx,offset MT_System.RuntimeType+ListBuilder<System.Attribute>
       call      qword ptr [7FFE18A2D4B8]; System.RuntimeType+ListBuilder`1[[System.__Canon, System.Private.CoreLib]].Add(System.__Canon)
       jmp       near ptr M04_L10
M04_L51:
       mov       rcx,rsi
       call      qword ptr [7FFE18A27C78]; System.RuntimeTypeHandle.<GetModule>g__GetModuleWorker|48_0(System.RuntimeType)
       mov       rcx,rax
       jmp       near ptr M04_L11
M04_L52:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M04_L12
M04_L53:
       cmp       rax,10
       jne       short M04_L54
       vmovdqu   xmm0,xmmword ptr [r10]
       vmovdqu   xmmword ptr [rcx],xmm0
       jmp       near ptr M04_L12
M04_L54:
       mov       rdx,r10
       mov       r8,rax
       call      qword ptr [7FFE18A25818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M04_L12
M04_L55:
       mov       [rsp+20],esi
       xor       r8d,r8d
       mov       [rsp+28],r8d
       mov       r8,rbx
       xor       edx,edx
       call      qword ptr [7FFE19056628]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M04_L12
M04_L56:
       movzx     r8d,sil
       mov       rcx,rbx
       mov       rdx,rbp
       mov       rax,[rbx]
       mov       rax,[rax+48]
       call      qword ptr [rax+28]
       mov       rbx,rax
       jmp       near ptr M04_L12
M04_L57:
       mov       rcx,rdx
       call      qword ptr [7FFE190E5DB8]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M04_L58:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1859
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
; System.Enum.<GetEnumInfo>g__InitializeEnumInfo|5_0[[System.UInt32, System.Private.CoreLib]](System.RuntimeType, Boolean)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,1B8
       vzeroupper
       lea       rbp,[rsp+1F0]
       xor       eax,eax
       mov       [rbp-188],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqa   xmmword ptr [rbp-180],xmm4
       vmovdqa   xmmword ptr [rbp-170],xmm4
       mov       rax,0FFFFFFFFFFFFFEE0
M07_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm4
       vmovdqa   xmmword ptr [rbp+rax-30],xmm4
       vmovdqa   xmmword ptr [rbp+rax-20],xmm4
       add       rax,30
       jne       short M07_L00
       mov       [rbp-40],rax
       mov       rbx,rcx
       mov       esi,edx
       lea       rcx,[rbp-158]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rdi,rax
       mov       rcx,rsp
       mov       [rbp-140],rcx
       mov       rcx,rbp
       mov       [rbp-130],rcx
       test      sil,sil
       je        near ptr M07_L35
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
       je        near ptr M07_L41
       mov       rcx,[rcx+18]
M07_L01:
       mov       [rbp-58],rcx
       vmovups   xmm0,[rbp-60]
       vmovups   [rbp-168],xmm0
       lea       rcx,[rbp-168]
       lea       rdx,[rbp-40]
       lea       r8,[rbp-48]
       mov       r9d,1
       mov       rax,7FFE18964EE8
       mov       [rbp-148],rax
       lea       rax,[M07_L02]
       mov       [rbp-138],rax
       lea       rax,[rbp-158]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFE785C1C20
       call      rax
M07_L02:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFE78973B10],0
       je        short M07_L03
       call      qword ptr [7FFE78962648]; CORINFO_HELP_STOP_FOR_GC
M07_L03:
       mov       rcx,[rbp-150]
       mov       [rdi+8],rcx
       mov       rbx,[rbp-50]
       cmp       [rbx],bl
       mov       rcx,[rbx+18]
       call      00007FFE78670410
       test      rax,rax
       jne       near ptr M07_L19
M07_L04:
       mov       rcx,1CFCE4001C8
       mov       rsi,[rcx]
       cmp       qword ptr [rsi+8],0
       je        near ptr M07_L09
       mov       r14,[rsi+10]
       xor       r15d,r15d
       mov       r13,[rsi+18]
       mov       rcx,offset MT_System.Collections.Generic.ObjectEqualityComparer<System.RuntimeType>
       cmp       [r13],rcx
       jne       near ptr M07_L44
       mov       rcx,21063275F08
       mov       [rbp-68],rcx
       xor       ecx,ecx
       mov       [rbp-70],rcx
       lea       rcx,[rbp-68]
       cmp       qword ptr [rbp-70],0
       jne       short M07_L05
       mov       rcx,[rbp-68]
       mov       [rbp-70],rcx
       lea       rcx,[rbp-70]
       cmp       qword ptr [rbp-70],0
       je        near ptr M07_L42
M07_L05:
       mov       r12,[rcx]
       mov       rcx,offset MT_System.RuntimeType
       cmp       [r12],rcx
       jne       near ptr M07_L43
       mov       rcx,r12
       call      00007FFE78630F30
       test      eax,eax
       je        near ptr M07_L20
M07_L06:
       mov       r12d,eax
M07_L07:
       xor       ecx,ecx
       mov       [rbp-70],rcx
M07_L08:
       mov       rdx,[rsi+8]
       mov       ecx,r12d
       imul      rcx,[rsi+20]
       shr       rcx,20
       inc       rcx
       mov       r8d,[rdx+8]
       mov       r11d,r8d
       imul      rcx,r11
       shr       rcx,20
       cmp       ecx,r8d
       jae       near ptr M07_L55
       mov       ecx,ecx
       lea       rdx,[rdx+rcx*4+10]
       mov       eax,[rdx]
       dec       eax
       jns       near ptr M07_L45
M07_L09:
       mov       rcx,rbx
       call      00007FFE7865C870
       mov       rsi,rax
       test      rsi,rsi
       je        near ptr M07_L49
M07_L10:
       mov       [rbp-190],rsi
       mov       rcx,rbx
       call      00007FFE7866BC90
       mov       ebx,eax
       cmp       [rsi],sil
       mov       rcx,rsi
       call      00007FFE786B1B30
       mov       [rbp-78],rax
       vxorps    ymm0,ymm0,ymm0
       vmovdqu   ymmword ptr [rbp-0C8],ymm0
       vmovdqu   ymmword ptr [rbp-0A8],ymm0
       vmovdqu   xmmword ptr [rbp-88],xmm0
       mov       dword ptr [rbp-118],10
       mov       rcx,[rbp-78]
       lea       r9,[rbp-0BC]
       mov       [rsp+20],r9
       lea       r9,[rbp-0C8]
       mov       [rsp+28],r9
       lea       r9,[rbp-118]
       mov       r8d,ebx
       mov       edx,0C000000
       mov       rax,7FFE18B6B2A0
       mov       [rbp-148],rax
       lea       rax,[M07_L11]
       mov       [rbp-138],rax
       lea       rax,[rbp-158]
       mov       [rdi+8],rax
       mov       byte ptr [rdi+4],0
       mov       rax,7FFE785C2510
       call      rax
M07_L11:
       mov       byte ptr [rdi+4],1
       cmp       dword ptr [7FFE78973B10],0
       je        short M07_L12
       call      qword ptr [7FFE78962648]; CORINFO_HELP_STOP_FOR_GC
M07_L12:
       mov       r8,[rbp-150]
       mov       [rdi+8],r8
       mov       r8d,[rbp-118]
       mov       [rbp-0C0],r8d
       cmp       dword ptr [rbp-0C0],0
       jne       near ptr M07_L21
M07_L13:
       xor       ecx,ecx
M07_L14:
       xor       eax,eax
       mov       [rbp-100],rax
       mov       [rbp-108],rax
       test      ecx,ecx
       jne       near ptr M07_L48
M07_L15:
       xor       ebx,ebx
M07_L16:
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
       mov       ecx,1
       mov       ebx,[rdi+8]
       cmp       ebx,1
       jle       near ptr M07_L29
M07_L17:
       lea       eax,[rcx-1]
       cmp       eax,ebx
       jae       near ptr M07_L55
       lea       rax,[rdi+rax*4+10]
       mov       edx,[rdi+rcx*4+10]
       cmp       [rax],edx
       jae       near ptr M07_L26
M07_L18:
       inc       ecx
       cmp       ebx,ecx
       jg        short M07_L17
       jmp       near ptr M07_L29
M07_L19:
       mov       rcx,rax
       call      qword ptr [7FFE18A25860]; System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       test      rax,rax
       jne       short M07_L15
       jmp       near ptr M07_L04
M07_L20:
       mov       rcx,r12
       call      qword ptr [7FFE18A2E970]; System.Runtime.CompilerServices.RuntimeHelpers.<GetHashCode>g__GetHashCodeWorker|15_0(System.Object)
       jmp       near ptr M07_L06
M07_L21:
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-0E0],xmm0
       vmovdqu   xmmword ptr [rbp-0D8],xmm0
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rbp-0F8],xmm0
       vmovdqu   xmmword ptr [rbp-0F0],xmm0
       xor       esi,esi
       cmp       dword ptr [rbp-0C0],0
       jle       near ptr M07_L24
M07_L22:
       cmp       qword ptr [rbp-0C8],0
       jne       near ptr M07_L25
       cmp       esi,10
       jae       near ptr M07_L55
       lea       r8,[rbp-0BC]
       mov       edx,[r8+rsi*4]
M07_L23:
       lea       r8,[rbp-0D0]
       lea       r9,[rbp-0E0]
       mov       rcx,[rbp-78]
       call      00007FFE7866C5F0
       test      eax,eax
       jl        near ptr M07_L50
       mov       ecx,[rbp-0D0]
       mov       rdx,21063275F08
       mov       [rsp+20],rdx
       xor       edx,edx
       mov       [rsp+28],edx
       lea       rdx,[rbp-0F8]
       mov       [rsp+30],rdx
       lea       rdx,[rbp-100]
       mov       [rsp+38],rdx
       lea       rdx,[rbp-108]
       mov       [rsp+40],rdx
       lea       rdx,[rbp-110]
       mov       [rsp+48],rdx
       lea       rdx,[rbp-78]
       mov       r8,[rbp-190]
       mov       r9d,ebx
       call      qword ptr [7FFE18A2EBB0]; System.Reflection.CustomAttribute.FilterCustomAttributeRecord(System.Reflection.MetadataToken, System.Reflection.MetadataImport ByRef, System.Reflection.RuntimeModule, System.Reflection.MetadataToken, System.RuntimeType, Boolean, ListBuilder`1<System.Object> ByRef, System.RuntimeType ByRef, System.IRuntimeMethodInfo ByRef, Boolean ByRef)
       test      eax,eax
       jne       near ptr M07_L51
       inc       esi
       cmp       esi,[rbp-0C0]
       jl        near ptr M07_L22
M07_L24:
       jmp       near ptr M07_L13
M07_L25:
       mov       rdx,[rbp-0C8]
       cmp       esi,[rdx+8]
       jae       near ptr M07_L55
       mov       edx,[rdx+rsi*4+10]
       jmp       near ptr M07_L23
M07_L26:
       cmp       [rax],edx
       jbe       near ptr M07_L18
       mov       r15d,ebx
       test      r14,r14
       je        short M07_L27
       mov       ecx,[r14+8]
       sub       ecx,r15d
       js        near ptr M07_L52
M07_L27:
       test      r14,r14
       je        near ptr M07_L34
       lea       r13,[rdi+10]
       add       r14,10
       test      byte ptr [7FFE191B5090],1
       je        near ptr M07_L53
M07_L28:
       mov       rcx,1CFE44003D8
       mov       rcx,[rcx]
       mov       [rbp-178],r13
       mov       [rbp-170],r15d
       mov       [rbp-188],r14
       mov       [rbp-180],r15d
       lea       r8,[rbp-188]
       lea       rdx,[rbp-178]
       mov       r11,7FFE18970C50
       xor       r9d,r9d
       call      qword ptr [r11]
M07_L29:
       xor       r8d,r8d
       test      ebx,ebx
       jle       short M07_L31
M07_L30:
       mov       edx,[rdi+r8*4+10]
       mov       [rbp-120],rdx
       movsxd    rdx,r8d
       cmp       [rbp-120],rdx
       jne       near ptr M07_L54
       inc       r8d
       cmp       ebx,r8d
       jg        short M07_L30
M07_L31:
       mov       r8d,1
M07_L32:
       mov       [rsi+19],r8b
       xor       r8d,r8d
       mov       [rbp-40],r8
       mov       [rbp-48],r8
       mov       rbx,[rbp+10]
       cmp       [rbx],bl
       mov       r8,rsi
       mov       rdx,rbx
       mov       rcx,offset MT_System.RuntimeType+IGenericCacheEntry<System.Enum+EnumInfo<System.UInt32>>
       call      qword ptr [7FFE18C4E070]; System.RuntimeType+IGenericCacheEntry`1[[System.__Canon, System.Private.CoreLib]].Replace(System.RuntimeType, System.__Canon)
M07_L33:
       mov       rax,rsi
       add       rsp,1B8
       pop       rbx
       pop       rsi
       pop       rdi
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M07_L34:
       mov       rcx,rdi
       mov       r8d,r15d
       xor       edx,edx
       xor       r9d,r9d
       call      qword ptr [7FFE190E74C8]
       jmp       near ptr M07_L29
M07_L35:
       cmp       qword ptr [rbx+10],0
       je        short M07_L36
       mov       rcx,[rbx+10]
       mov       rax,[rcx]
       test      rax,rax
       je        short M07_L36
       jmp       short M07_L37
M07_L36:
       mov       rcx,rbx
       call      qword ptr [7FFE18A27C30]; System.RuntimeType.InitializeCache()
M07_L37:
       mov       rsi,[rax+80]
       test      rsi,rsi
       je        short M07_L39
       mov       rdx,rsi
       mov       rcx,offset MT_System.Enum+EnumInfo<System.UInt32>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M07_L38
       mov       rsi,rax
       jmp       short M07_L40
M07_L38:
       mov       rdx,rsi
       mov       rcx,offset MT_System.RuntimeType+CompositeCacheEntry
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M07_L39
       mov       rsi,[rax+28]
       test      rsi,rsi
       je        short M07_L39
       jmp       short M07_L40
M07_L39:
       mov       rdx,rbx
       mov       rcx,offset MT_System.RuntimeType+IGenericCacheEntry<System.Enum+EnumInfo<System.UInt32>>
       call      qword ptr [7FFE18A2C4F8]; System.RuntimeType+IGenericCacheEntry`1[[System.__Canon, System.Private.CoreLib]].CreateAndCache(System.RuntimeType)
       mov       rsi,rax
M07_L40:
       jmp       near ptr M07_L33
M07_L41:
       xor       ecx,ecx
       jmp       near ptr M07_L01
M07_L42:
       xor       r12d,r12d
       jmp       near ptr M07_L07
M07_L43:
       mov       rcx,r12
       mov       rax,[r12]
       mov       rax,[rax+40]
       call      qword ptr [rax+18]
       mov       r12d,eax
       jmp       near ptr M07_L07
M07_L44:
       mov       rcx,r13
       mov       rdx,21063275F08
       mov       r11,7FFE18970C40
       call      qword ptr [r11]
       mov       r12d,eax
       jmp       near ptr M07_L08
M07_L45:
       mov       esi,[r14+8]
       cmp       eax,esi
       jae       near ptr M07_L55
       mov       edx,eax
       shl       rdx,4
       lea       rax,[r14+rdx+10]
       mov       [rbp-198],rax
       cmp       [rax+8],r12d
       jne       short M07_L46
       mov       rdx,[rax]
       mov       rcx,r13
       mov       r8,21063275F08
       mov       r11,7FFE18970C48
       call      qword ptr [r11]
       test      eax,eax
       mov       rax,[rbp-198]
       jne       near ptr M07_L09
M07_L46:
       mov       eax,[rax+0C]
       inc       r15d
       cmp       esi,r15d
       jb        short M07_L47
       test      eax,eax
       jge       short M07_L45
       jmp       near ptr M07_L09
M07_L47:
       call      qword ptr [7FFE18C47A08]
       int       3
M07_L48:
       mov       ebx,1
       jmp       near ptr M07_L16
M07_L49:
       mov       rcx,rbx
       call      qword ptr [7FFE18A27C78]; System.RuntimeTypeHandle.<GetModule>g__GetModuleWorker|48_0(System.RuntimeType)
       mov       rsi,rax
       jmp       near ptr M07_L10
M07_L50:
       mov       rcx,offset MT_System.BadImageFormatException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rcx,rbx
       call      qword ptr [7FFE190E5B78]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M07_L51:
       mov       ecx,1
       jmp       near ptr M07_L14
M07_L52:
       mov       ecx,10
       call      qword ptr [7FFE190EE2E0]
       int       3
M07_L53:
       mov       rcx,offset MT_System.Collections.Generic.ArraySortHelper<System.UInt32, System.String>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M07_L28
M07_L54:
       xor       r8d,r8d
       jmp       near ptr M07_L32
M07_L55:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1945
```
```assembly
; System.Enum.ToString()
       push      rdi
       push      rsi
       push      rbx
       sub       rsp,20
       mov       rbx,rcx
M08_L00:
       mov       rcx,rbx
       call      qword ptr [7FFE18A2C9A8]; System.Object.GetType()
       mov       rsi,rax
       lea       rdi,[rbx+8]
       mov       rcx,[rbx]
       call      00007FFE78672970
       add       eax,0FFFFFFFC
       cmp       eax,4
       jne       near ptr M08_L08
       mov       edi,[rdi]
       mov       rbx,[rsi+10]
       test      rbx,rbx
       je        near ptr M08_L27
       mov       rax,[rbx]
       test      rax,rax
       je        near ptr M08_L27
M08_L01:
       mov       rcx,[rax+80]
       test      rcx,rcx
       je        short M08_L07
       mov       rdx,offset MT_System.Enum+EnumInfo<System.UInt32>
       cmp       [rcx],rdx
       je        short M08_L03
       mov       rdx,offset MT_System.RuntimeType+CompositeCacheEntry
       cmp       [rcx],rdx
       je        short M08_L02
       xor       ecx,ecx
M08_L02:
       test      rcx,rcx
       je        short M08_L07
       mov       rcx,[rcx+28]
M08_L03:
       test      rcx,rcx
       je        near ptr M08_L28
       cmp       qword ptr [rcx+10],0
       je        near ptr M08_L28
M08_L04:
       cmp       byte ptr [rcx+18],0
       jne       near ptr M08_L35
       mov       rsi,[rcx+10]
       cmp       byte ptr [rcx+19],0
       je        near ptr M08_L29
       mov       ebx,[rsi+8]
       cmp       ebx,edi
       jbe       near ptr M08_L34
       mov       ecx,edi
       mov       rax,[rsi+rcx*8+10]
M08_L05:
       test      rax,rax
       je        near ptr M08_L36
M08_L06:
       add       rsp,20
       pop       rbx
       pop       rsi
       pop       rdi
       ret
M08_L07:
       xor       ecx,ecx
       jmp       short M08_L03
M08_L08:
       cmp       eax,7
       ja        short M08_L09
       mov       ecx,eax
       lea       rdx,[7FFE1915B1B0]
       mov       edx,[rdx+rcx*4]
       lea       rax,[M08_L00]
       add       rdx,rax
       jmp       rdx
M08_L09:
       mov       rcx,rsi
       mov       rdx,rdi
       call      qword ptr [7FFE190E7A08]
       jmp       short M08_L06
       mov       rcx,rsi
       mov       rdx,rdi
       call      qword ptr [7FFE190E7780]
       jmp       short M08_L06
       movzx     edi,byte ptr [rdi]
       mov       rbx,[rsi+10]
       test      rbx,rbx
       je        short M08_L10
       mov       rax,[rbx]
       test      rax,rax
       je        short M08_L10
       jmp       short M08_L11
M08_L10:
       mov       rcx,rsi
       call      qword ptr [7FFE18A27C30]; System.RuntimeType.InitializeCache()
M08_L11:
       mov       rbx,[rax+80]
       test      rbx,rbx
       je        short M08_L13
       mov       rdx,rbx
       mov       rcx,offset MT_System.Enum+EnumInfo<System.Byte>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M08_L12
       mov       rcx,rax
       jmp       short M08_L14
M08_L12:
       mov       rdx,rbx
       mov       rcx,offset MT_System.RuntimeType+CompositeCacheEntry
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M08_L13
       mov       rcx,[rax+28]
       jmp       short M08_L14
M08_L13:
       xor       ecx,ecx
M08_L14:
       test      rcx,rcx
       je        short M08_L15
       cmp       qword ptr [rcx+10],0
       jne       short M08_L16
M08_L15:
       mov       rcx,rsi
       mov       edx,1
       call      qword ptr [7FFE190E7840]
       mov       rcx,rax
M08_L16:
       cmp       byte ptr [rcx+18],0
       jne       short M08_L24
       mov       rsi,[rcx+10]
       cmp       byte ptr [rcx+19],0
       je        short M08_L17
       cmp       [rsi+8],edi
       jbe       short M08_L22
       mov       eax,edi
       mov       rax,[rsi+rax*8+10]
       jmp       short M08_L23
M08_L17:
       mov       rcx,[rcx+8]
       test      rcx,rcx
       jne       short M08_L18
       xor       eax,eax
       xor       r8d,r8d
       jmp       short M08_L19
M08_L18:
       lea       rax,[rcx+10]
       mov       r8d,[rcx+8]
M08_L19:
       cmp       dword ptr [rcx+8],20
       jle       short M08_L20
       mov       rcx,rax
       mov       edx,r8d
       mov       r8d,edi
       call      qword ptr [7FFE190E7960]
       jmp       short M08_L21
M08_L20:
       mov       rcx,rax
       mov       edx,edi
       call      qword ptr [7FFE18FC66D0]; System.SpanHelpers.NonPackedIndexOfValueType[[System.Byte, System.Private.CoreLib],[System.SpanHelpers+DontNegate`1[[System.Byte, System.Private.CoreLib]], System.Private.CoreLib]](Byte ByRef, Byte, Int32)
M08_L21:
       cmp       [rsi+8],eax
       jbe       short M08_L22
       mov       ecx,eax
       mov       rax,[rsi+rcx*8+10]
       jmp       short M08_L23
M08_L22:
       xor       eax,eax
M08_L23:
       jmp       short M08_L25
M08_L24:
       mov       edx,edi
       call      qword ptr [7FFE190E7798]
M08_L25:
       test      rax,rax
       jne       short M08_L26
       mov       ecx,edi
       call      qword ptr [7FFE18A279F0]; System.Number.UInt32ToDecStr(UInt32)
M08_L26:
       jmp       near ptr M08_L06
       mov       rcx,rsi
       mov       rdx,rdi
       call      qword ptr [7FFE190E7750]
       jmp       near ptr M08_L06
       mov       rcx,rsi
       mov       rdx,rdi
       call      qword ptr [7FFE190E7738]
       jmp       near ptr M08_L06
M08_L27:
       mov       rcx,rsi
       call      qword ptr [7FFE18A27C30]; System.RuntimeType.InitializeCache()
       jmp       near ptr M08_L01
M08_L28:
       mov       rcx,rsi
       mov       edx,1
       call      qword ptr [7FFE18C4DF50]; System.Enum.<GetEnumInfo>g__InitializeEnumInfo|5_0[[System.UInt32, System.Private.CoreLib]](System.RuntimeType, Boolean)
       mov       rcx,rax
       jmp       near ptr M08_L04
M08_L29:
       mov       rcx,[rcx+8]
       test      rcx,rcx
       jne       short M08_L30
       xor       eax,eax
       xor       r8d,r8d
       jmp       short M08_L31
M08_L30:
       lea       rax,[rcx+10]
       mov       r8d,[rcx+8]
M08_L31:
       cmp       dword ptr [rcx+8],20
       jle       short M08_L32
       mov       rcx,rax
       mov       edx,r8d
       mov       r8d,edi
       call      qword ptr [7FFE190E7048]
       jmp       short M08_L33
M08_L32:
       mov       rcx,rax
       mov       edx,edi
       call      qword ptr [7FFE190E7258]; System.SpanHelpers.NonPackedIndexOfValueType[[System.Int32, System.Private.CoreLib],[System.SpanHelpers+DontNegate`1[[System.Int32, System.Private.CoreLib]], System.Private.CoreLib]](Int32 ByRef, Int32, Int32)
M08_L33:
       mov       ebx,[rsi+8]
       cmp       ebx,eax
       jbe       short M08_L34
       mov       ecx,eax
       mov       rax,[rsi+rcx*8+10]
       jmp       near ptr M08_L05
M08_L34:
       xor       eax,eax
       jmp       near ptr M08_L05
M08_L35:
       mov       edx,edi
       call      qword ptr [7FFE190E79C0]
       jmp       near ptr M08_L05
M08_L36:
       mov       ecx,edi
       call      qword ptr [7FFE18B9F210]; System.Number.Int32ToDecStr(Int32)
       jmp       near ptr M08_L06
       mov       rcx,rsi
       mov       rdx,rdi
       call      qword ptr [7FFE190E7708]
       jmp       near ptr M08_L06
       mov       rcx,rsi
       mov       rdx,rdi
       call      qword ptr [7FFE190E76F0]
       jmp       near ptr M08_L06
       mov       rcx,rsi
       mov       rdx,rdi
       call      qword ptr [7FFE190E76D8]
       jmp       near ptr M08_L06
; Total bytes of code 761
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.EnumHelperBenchmark.GetDescription_NoCache_ForComparison()
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       rcx,offset MT_DotNetTips.Spargine.Tester.Data.CountryName
       call      CORINFO_HELP_NEWSFAST
       mov       dword ptr [rax+8],6D
       mov       rcx,rax
       call      qword ptr [7FFE1904EC70]; DotNetTips.Spargine.Core.BenchmarkTests.EnumHelperBenchmark.GetDescriptionNoCache(System.Enum)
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
; Total bytes of code 84
```
```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.EnumHelperBenchmark.GetDescriptionNoCache(System.Enum)
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,0A8
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rsp+50],ymm4
       vmovdqu   ymmword ptr [rsp+70],ymm4
       vmovdqa   xmmword ptr [rsp+90],xmm4
       xor       eax,eax
       mov       [rsp+0A0],rax
       mov       rbx,rcx
       test      rbx,rbx
       je        near ptr M01_L43
       mov       rcx,rbx
       call      qword ptr [7FFE18A0C9A8]; System.Object.GetType()
       mov       rsi,rax
       mov       rcx,[rsi+18]
       test      cl,2
       jne       near ptr M01_L44
       mov       rcx,[rcx+10]
       mov       rdx,offset MT_System.Enum
       cmp       rcx,rdx
       sete      al
       movzx     eax,al
M01_L00:
       test      eax,eax
       je        near ptr M01_L45
       mov       rcx,[rsi+18]
       test      cl,2
       jne       near ptr M01_L15
       mov       rcx,[rcx+10]
       mov       rax,offset MT_System.Enum
       cmp       rcx,rax
       sete      cl
       movzx     ecx,cl
M01_L01:
       test      ecx,ecx
       je        near ptr M01_L46
M01_L02:
       mov       rcx,rbx
       call      qword ptr [7FFE1904ED78]; System.Enum.ToUInt64(System.Object)
       mov       rdx,rax
       mov       rcx,rsi
       call      qword ptr [7FFE1904EDD8]; System.Enum.GetName(System.RuntimeType, UInt64)
       mov       rdi,rax
       test      rdi,rdi
       je        near ptr M01_L47
       mov       rcx,rsi
       mov       rdx,rdi
       mov       r8d,1C
       call      qword ptr [7FFE1894A490]; System.RuntimeType.GetField(System.String, System.Reflection.BindingFlags)
       mov       rbx,rax
       test      rbx,rbx
       je        near ptr M01_L101
       mov       rsi,22A31531418
       mov       rcx,offset MT_System.ComponentModel.DescriptionAttribute
       mov       ecx,[rcx]
       and       ecx,0F0000
       cmp       ecx,0C0000
       sete      cl
       movzx     ecx,cl
       test      ecx,ecx
       jne       near ptr M01_L48
       mov       rcx,rsi
       call      00007FFE7865F330
       test      eax,eax
       jne       near ptr M01_L49
       mov       rcx,[7FFE190B3E40]
       test      rcx,rcx
       je        near ptr M01_L16
       mov       rax,[rcx+20]
       add       rax,10
       mov       rax,[rax]
       test      rax,rax
       je        near ptr M01_L55
M01_L03:
       mov       rcx,rax
M01_L04:
       test      rcx,rcx
       je        near ptr M01_L57
M01_L05:
       mov       rax,22A31521A60
       cmp       rcx,rax
       jne       near ptr M01_L56
       mov       rbp,[rbx]
       mov       r14,offset MT_System.Reflection.MdFieldInfo
       cmp       rbp,r14
       jne       near ptr M01_L58
       mov       r15d,4
M01_L06:
       cmp       r15d,2
       je        near ptr M01_L60
       cmp       r15d,10
       je        near ptr M01_L59
       cmp       rbp,r14
       jne       near ptr M01_L71
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rsp+90],xmm0
       vmovdqu   xmmword ptr [rsp+98],xmm0
       mov       rcx,1E99C4001C8
       mov       rsi,[rcx]
       cmp       qword ptr [rsi+8],0
       je        near ptr M01_L10
       mov       r15,[rsi+10]
       xor       r13d,r13d
       mov       r12,[rsi+18]
       mov       rcx,offset MT_System.Collections.Generic.ObjectEqualityComparer<System.RuntimeType>
       cmp       [r12],rcx
       jne       near ptr M01_L63
       mov       rcx,22A31531418
       mov       [rsp+80],rcx
       xor       ecx,ecx
       mov       [rsp+78],rcx
       lea       rcx,[rsp+80]
       cmp       qword ptr [rsp+78],0
       jne       short M01_L07
       mov       rcx,[rsp+80]
       mov       [rsp+78],rcx
       lea       rcx,[rsp+78]
       cmp       qword ptr [rsp+78],0
       je        near ptr M01_L61
M01_L07:
       mov       rax,[rcx]
       mov       [rsp+40],rax
       mov       rcx,offset MT_System.RuntimeType
       cmp       [rax],rcx
       jne       near ptr M01_L62
       mov       rcx,rax
       call      00007FFE78630F30
       test      eax,eax
       je        near ptr M01_L17
M01_L08:
       xor       ecx,ecx
       mov       [rsp+78],rcx
M01_L09:
       mov       [rsp+8C],eax
       mov       rdx,[rsi+8]
       mov       ecx,eax
       imul      rcx,[rsi+20]
       shr       rcx,20
       inc       rcx
       mov       r8d,[rdx+8]
       mov       r11d,r8d
       imul      rcx,r11
       shr       rcx,20
       cmp       ecx,r8d
       jae       near ptr M01_L102
       mov       ecx,ecx
       lea       rdx,[rdx+rcx*4+10]
       mov       r10d,[rdx]
       dec       r10d
       jns       near ptr M01_L64
M01_L10:
       mov       rsi,[rbx+10]
       cmp       [rsi],sil
       mov       rcx,rsi
       call      00007FFE7865C870
       mov       rcx,rax
       test      rcx,rcx
       je        near ptr M01_L66
M01_L11:
       mov       edx,[rbx+1C]
       mov       r8d,[rsp+0A0]
       mov       r9,22A31531418
       call      qword ptr [7FFE18A0E9B8]; System.Reflection.CustomAttribute.GetCustomAttributes(System.Reflection.RuntimeModule, Int32, Int32, System.RuntimeType)
       mov       rsi,rax
       cmp       dword ptr [rsp+0A0],0
       jle       short M01_L12
       mov       r9d,[rsi+8]
       sub       r9d,[rsp+0A0]
       cmp       dword ptr [rsp+0A0],1
       jne       short M01_L18
       movsxd    rdx,r9d
       mov       rcx,rsi
       mov       r8,[rsp+98]
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
M01_L12:
       mov       r15,rsi
       test      r15,r15
       je        short M01_L13
       mov       rdx,offset MT_System.ComponentModel.DescriptionAttribute[]
       cmp       [r15],rdx
       je        short M01_L13
       mov       rdx,rsi
       mov       rcx,offset MT_System.Attribute[]
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       r15,rax
M01_L13:
       test      r15,r15
       je        short M01_L14
       mov       ecx,[r15+8]
       test      ecx,ecx
       jne       near ptr M01_L19
M01_L14:
       xor       edx,edx
       jmp       near ptr M01_L20
M01_L15:
       xor       ecx,ecx
       jmp       near ptr M01_L01
M01_L16:
       xor       eax,eax
       jmp       near ptr M01_L03
M01_L17:
       mov       rcx,[rsp+40]
       call      qword ptr [7FFE18A0E970]; System.Runtime.CompilerServices.RuntimeHelpers.<GetHashCode>g__GetHashCodeWorker|15_0(System.Object)
       jmp       near ptr M01_L08
M01_L18:
       mov       rcx,[rsp+90]
       mov       r15d,[rsp+0A0]
       test      rcx,rcx
       je        near ptr M01_L70
       mov       rdx,[rcx]
       cmp       rdx,[rsi]
       jne       near ptr M01_L70
       cmp       dword ptr [rdx+4],18
       jne       near ptr M01_L70
       test      r9d,r9d
       jl        near ptr M01_L70
       cmp       r15d,[rcx+8]
       ja        near ptr M01_L70
       lea       r8d,[r9+r15]
       cmp       r8d,[rsi+8]
       ja        near ptr M01_L70
       movzx     r8d,word ptr [rdx]
       mov       eax,r15d
       imul      rax,r8
       add       rcx,10
       mov       r10,rcx
       mov       ecx,r9d
       imul      rcx,r8
       lea       rcx,[rsi+rcx+10]
       test      dword ptr [rdx],1000000
       je        near ptr M01_L69
       cmp       rax,4000
       ja        near ptr M01_L68
       mov       rdx,r10
       mov       r8,rax
       call      00007FFE786306F0
       cmp       dword ptr [7FFE78973B10],0
       je        near ptr M01_L12
       jmp       near ptr M01_L67
M01_L19:
       test      ecx,ecx
       je        near ptr M01_L102
       mov       rax,[r15+10]
       mov       rdx,rax
       cmp       ecx,1
       jne       near ptr M01_L72
M01_L20:
       mov       rsi,rdx
       test      rsi,rsi
       je        short M01_L21
       mov       rcx,offset MT_System.ComponentModel.DescriptionAttribute
       cmp       [rsi],rcx
       je        short M01_L21
       call      qword ptr [7FFE18A0FD08]; System.Runtime.CompilerServices.CastHelpers.ChkCastClassSpecial(Void*, System.Object)
       mov       rsi,rax
M01_L21:
       test      rsi,rsi
       jne       near ptr M01_L73
M01_L22:
       mov       rsi,22A31531440
       mov       rcx,offset MT_System.Runtime.Serialization.EnumMemberAttribute
       mov       ecx,[rcx]
       and       ecx,0F0000
       cmp       ecx,0C0000
       sete      cl
       movzx     ecx,cl
       test      ecx,ecx
       jne       near ptr M01_L74
       mov       rcx,rsi
       call      00007FFE7865F330
       test      eax,eax
       jne       near ptr M01_L75
       mov       rcx,[7FFE190B4000]
       test      rcx,rcx
       je        near ptr M01_L36
       mov       rax,[rcx+20]
       add       rax,10
       mov       rax,[rax]
       test      rax,rax
       je        near ptr M01_L81
M01_L23:
       mov       rcx,rax
M01_L24:
       test      rcx,rcx
       je        near ptr M01_L83
M01_L25:
       mov       rax,22A31521A60
       cmp       rcx,rax
       jne       near ptr M01_L82
       cmp       rbp,r14
       jne       near ptr M01_L84
       mov       r15d,4
M01_L26:
       cmp       r15d,2
       je        near ptr M01_L86
       cmp       r15d,10
       je        near ptr M01_L85
       cmp       rbp,r14
       jne       near ptr M01_L98
       vxorps    xmm0,xmm0,xmm0
       vmovdqu   xmmword ptr [rsp+60],xmm0
       vmovdqu   xmmword ptr [rsp+68],xmm0
       mov       rcx,1E99C4001C8
       mov       rsi,[rcx]
       cmp       qword ptr [rsi+8],0
       je        near ptr M01_L31
       mov       rbp,[rsi+10]
       xor       r14d,r14d
       mov       r15,[rsi+18]
       mov       rcx,offset MT_System.Collections.Generic.ObjectEqualityComparer<System.RuntimeType>
       cmp       [r15],rcx
       jne       near ptr M01_L89
       mov       rcx,22A31531440
       mov       [rsp+58],rcx
       xor       ecx,ecx
       mov       [rsp+50],rcx
       lea       rcx,[rsp+58]
       cmp       qword ptr [rsp+50],0
       jne       short M01_L27
       mov       rcx,[rsp+58]
       mov       [rsp+50],rcx
       lea       rcx,[rsp+50]
       cmp       qword ptr [rsp+50],0
       je        near ptr M01_L87
M01_L27:
       mov       r13,[rcx]
       mov       rcx,offset MT_System.RuntimeType
       cmp       [r13],rcx
       jne       near ptr M01_L88
       mov       rcx,r13
       call      00007FFE78630F30
       test      eax,eax
       je        near ptr M01_L37
M01_L28:
       mov       r13d,eax
M01_L29:
       xor       ecx,ecx
       mov       [rsp+50],rcx
M01_L30:
       mov       rdx,[rsi+8]
       mov       ecx,r13d
       imul      rcx,[rsi+20]
       shr       rcx,20
       inc       rcx
       mov       r8d,[rdx+8]
       mov       r11d,r8d
       imul      rcx,r11
       shr       rcx,20
       cmp       ecx,r8d
       jae       near ptr M01_L102
       mov       ecx,ecx
       lea       rdx,[rdx+rcx*4+10]
       mov       eax,[rdx]
       dec       eax
       jns       near ptr M01_L90
M01_L31:
       mov       rsi,[rbx+10]
       cmp       [rsi],sil
       mov       rcx,rsi
       call      00007FFE7865C870
       mov       rcx,rax
       test      rcx,rcx
       je        near ptr M01_L93
M01_L32:
       mov       edx,[rbx+1C]
       mov       r8d,[rsp+70]
       mov       r9,22A31531440
       call      qword ptr [7FFE18A0E9B8]; System.Reflection.CustomAttribute.GetCustomAttributes(System.Reflection.RuntimeModule, Int32, Int32, System.RuntimeType)
       mov       rbx,rax
       cmp       dword ptr [rsp+70],0
       jle       short M01_L33
       mov       r9d,[rbx+8]
       sub       r9d,[rsp+70]
       cmp       dword ptr [rsp+70],1
       jne       short M01_L38
       movsxd    rdx,r9d
       mov       rcx,rbx
       mov       r8,[rsp+68]
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
M01_L33:
       mov       rbp,rbx
       test      rbp,rbp
       je        short M01_L34
       mov       rdx,offset MT_System.ComponentModel.DescriptionAttribute[]
       cmp       [rbp],rdx
       je        short M01_L34
       mov       rdx,rbx
       mov       rcx,offset MT_System.Attribute[]
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       rbp,rax
M01_L34:
       test      rbp,rbp
       je        short M01_L35
       mov       ecx,[rbp+8]
       test      ecx,ecx
       jne       near ptr M01_L39
M01_L35:
       xor       edx,edx
       jmp       near ptr M01_L40
M01_L36:
       xor       eax,eax
       jmp       near ptr M01_L23
M01_L37:
       mov       rcx,r13
       call      qword ptr [7FFE18A0E970]; System.Runtime.CompilerServices.RuntimeHelpers.<GetHashCode>g__GetHashCodeWorker|15_0(System.Object)
       jmp       near ptr M01_L28
M01_L38:
       mov       rcx,[rsp+60]
       mov       esi,[rsp+70]
       test      rcx,rcx
       je        near ptr M01_L97
       mov       rdx,[rcx]
       cmp       rdx,[rbx]
       jne       near ptr M01_L97
       cmp       dword ptr [rdx+4],18
       jne       near ptr M01_L97
       test      r9d,r9d
       jl        near ptr M01_L97
       cmp       esi,[rcx+8]
       ja        near ptr M01_L97
       lea       r8d,[r9+rsi]
       cmp       r8d,[rbx+8]
       ja        near ptr M01_L97
       movzx     r8d,word ptr [rdx]
       mov       eax,esi
       imul      rax,r8
       add       rcx,10
       mov       r10,rcx
       mov       ecx,r9d
       imul      rcx,r8
       lea       rcx,[rbx+rcx+10]
       test      dword ptr [rdx],1000000
       je        near ptr M01_L96
       cmp       rax,4000
       ja        near ptr M01_L95
       mov       rdx,r10
       mov       r8,rax
       call      00007FFE786306F0
       cmp       dword ptr [7FFE78973B10],0
       je        near ptr M01_L33
       jmp       near ptr M01_L94
M01_L39:
       test      ecx,ecx
       je        near ptr M01_L102
       mov       rax,[rbp+10]
       mov       rdx,rax
       cmp       ecx,1
       jne       near ptr M01_L99
M01_L40:
       mov       rcx,rdx
       test      rcx,rcx
       je        short M01_L41
       mov       rax,offset MT_System.Runtime.Serialization.EnumMemberAttribute
       cmp       [rcx],rax
       jne       near ptr M01_L100
M01_L41:
       test      rcx,rcx
       je        near ptr M01_L101
       mov       rax,[rcx+8]
       mov       rdx,rax
       test      rdx,rdx
       je        near ptr M01_L101
       cmp       dword ptr [rdx+8],0
       je        near ptr M01_L101
M01_L42:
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
M01_L43:
       call      qword ptr [7FFE18FAF048]
       mov       ecx,7
       mov       rdx,7FFE18CD2E38
       call      qword ptr [7FFE18C27798]
       mov       rbx,rax
       mov       ecx,1AD3
       mov       rdx,7FFE18CD4F20
       call      qword ptr [7FFE18C27798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFE18A07840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       ecx,5
       mov       rdx,7FFE18CD2E38
       call      qword ptr [7FFE18C27798]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFE18A07840]; System.String.Concat(System.String, System.String)
       mov       rbx,rax
       mov       rcx,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rsi,rax
       call      qword ptr [7FFE190CD428]
       mov       r8,rax
       mov       rdx,rbx
       mov       rcx,rsi
       call      qword ptr [7FFE190C5F38]
       mov       rcx,rsi
       call      CORINFO_HELP_THROW
       int       3
M01_L44:
       mov       rcx,rsi
       mov       rdx,22A31525F30
       call      qword ptr [7FFE1894A608]; System.RuntimeType.IsSubclassOf(System.Type)
       jmp       near ptr M01_L00
M01_L45:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       ecx,13
       mov       rdx,7FFE18CD2E38
       call      qword ptr [7FFE18C27798]
       mov       rsi,rax
       mov       ecx,7
       mov       rdx,7FFE18CD2E38
       call      qword ptr [7FFE18C27798]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFE18D862B0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M01_L46:
       mov       rcx,rsi
       call      qword ptr [7FFE190C73D8]; System.Type.IsIntegerType(System.Type)
       test      eax,eax
       jne       near ptr M01_L02
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFE190C73F0]
       mov       rsi,rax
       mov       ecx,3AD
       mov       rdx,7FFE18944000
       call      qword ptr [7FFE18C27798]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFE18D862B0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M01_L47:
       mov       rcx,rbx
       mov       rax,[rbx]
       mov       rax,[rax+40]
       call      qword ptr [rax+8]
       jmp       near ptr M01_L42
M01_L48:
       xor       ecx,ecx
       jmp       near ptr M01_L04
M01_L49:
       mov       rcx,rsi
       call      qword ptr [7FFE1894A400]
       mov       rbp,rax
       mov       r14,22A315219B8
       xor       r15d,r15d
       jmp       short M01_L53
M01_L50:
       mov       rdx,[rbp+r15*8+10]
       mov       rcx,offset MT_System.RuntimeType
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastClass(Void*, System.Object)
       mov       r13,rax
       mov       rcx,r13
       cmp       [rcx],ecx
       call      qword ptr [7FFE18A0D398]; System.RuntimeType.get_IsActualInterface()
       test      eax,eax
       jne       short M01_L52
       mov       rcx,r13
       call      00007FFE7865F330
       test      eax,eax
       je        short M01_L51
       mov       rcx,r13
       call      qword ptr [7FFE1894A3F8]
       mov       ecx,eax
       and       ecx,4
       and       eax,8
       or        ecx,eax
       je        short M01_L52
M01_L51:
       mov       r14,r13
M01_L52:
       inc       r15d
M01_L53:
       cmp       [rbp+8],r15d
       jg        short M01_L50
       mov       rcx,22A315219B8
       cmp       r14,rcx
       jne       short M01_L54
       mov       rcx,rsi
       call      qword ptr [7FFE1894A3F8]
       mov       rcx,22A31524B90
       test      al,8
       cmovne    r14,rcx
M01_L54:
       mov       rcx,r14
       jmp       near ptr M01_L04
M01_L55:
       call      qword ptr [7FFE18A05C80]; System.RuntimeTypeHandle.GetRuntimeTypeFromHandleSlow(IntPtr)
       jmp       near ptr M01_L03
M01_L56:
       call      qword ptr [7FFE18A0DB00]; System.RuntimeType.GetBaseType()
       mov       rcx,rax
       test      rcx,rcx
       jne       near ptr M01_L05
M01_L57:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFE190C63D0]
       mov       rdx,rax
       mov       rcx,rbx
       call      qword ptr [7FFE18D843C0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M01_L58:
       mov       rcx,rbx
       mov       rax,[rbp+40]
       call      qword ptr [rax+28]
       mov       r15d,eax
       jmp       near ptr M01_L06
M01_L59:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Reflection.PropertyInfo
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastClass(Void*, System.Object)
       mov       rcx,rbx
       mov       rdx,rsi
       xor       r8d,r8d
       call      qword ptr [7FFE18F2CFA8]; System.Attribute.InternalGetCustomAttributes(System.Reflection.PropertyInfo, System.Type, Boolean)
       mov       r15,rax
       jmp       near ptr M01_L13
M01_L60:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Reflection.EventInfo
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastClass(Void*, System.Object)
       mov       rcx,rbx
       mov       rdx,rsi
       xor       r8d,r8d
       call      qword ptr [7FFE190C63E8]
       mov       r15,rax
       jmp       near ptr M01_L13
M01_L61:
       xor       eax,eax
       jmp       near ptr M01_L08
M01_L62:
       mov       rcx,rax
       mov       rax,[rax]
       mov       rax,[rax+40]
       call      qword ptr [rax+18]
       jmp       near ptr M01_L08
M01_L63:
       mov       rcx,r12
       mov       rdx,22A31531418
       mov       r11,7FFE18950AD8
       call      qword ptr [r11]
       jmp       near ptr M01_L09
M01_L64:
       mov       esi,[r15+8]
       cmp       r10d,esi
       jae       near ptr M01_L102
       mov       edx,r10d
       shl       rdx,4
       lea       r10,[r15+rdx+10]
       mov       [rsp+48],r10
       cmp       [r10+8],eax
       jne       short M01_L65
       mov       rdx,[r10]
       mov       rcx,r12
       mov       r8,22A31531418
       mov       r11,7FFE18950AE0
       call      qword ptr [r11]
       test      eax,eax
       mov       r10,[rsp+48]
       jne       near ptr M01_L10
M01_L65:
       mov       r10d,[r10+0C]
       inc       r13d
       cmp       esi,r13d
       jb        near ptr M01_L92
       test      r10d,r10d
       mov       eax,[rsp+8C]
       jge       short M01_L64
       jmp       near ptr M01_L10
M01_L66:
       mov       rcx,rsi
       call      qword ptr [7FFE18A07C78]; System.RuntimeTypeHandle.<GetModule>g__GetModuleWorker|48_0(System.RuntimeType)
       mov       rcx,rax
       jmp       near ptr M01_L11
M01_L67:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L12
M01_L68:
       mov       rdx,r10
       mov       r8,rax
       call      qword ptr [7FFE18FAEE98]
       jmp       near ptr M01_L12
M01_L69:
       mov       rdx,r10
       mov       r8,rax
       call      qword ptr [7FFE18A05818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L12
M01_L70:
       mov       [rsp+20],r15d
       xor       r8d,r8d
       mov       [rsp+28],r8d
       mov       r8,rsi
       xor       edx,edx
       call      qword ptr [7FFE19046DA8]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L12
M01_L71:
       mov       rcx,rbx
       mov       rdx,rsi
       xor       r8d,r8d
       mov       rax,[rbp+48]
       call      qword ptr [rax+28]
       mov       rsi,rax
       jmp       near ptr M01_L12
M01_L72:
       mov       rcx,rdx
       call      qword ptr [7FFE190C6370]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M01_L73:
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+40]
       call      qword ptr [rax+38]
       test      rax,rax
       je        near ptr M01_L22
       cmp       dword ptr [rax+8],0
       sete      cl
       movzx     ecx,cl
       test      ecx,ecx
       jne       near ptr M01_L22
       mov       rcx,rsi
       mov       rax,[rsi]
       mov       rax,[rax+40]
       call      qword ptr [rax+38]
       jmp       near ptr M01_L42
M01_L74:
       xor       ecx,ecx
       jmp       near ptr M01_L24
M01_L75:
       mov       rcx,rsi
       call      qword ptr [7FFE1894A400]
       mov       r15,rax
       mov       r13,22A315219B8
       xor       r12d,r12d
       jmp       short M01_L79
M01_L76:
       cmp       r12d,[r15+8]
       jae       near ptr M01_L102
       mov       rdx,[r15+r12*8+10]
       mov       rcx,offset MT_System.RuntimeType
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastClass(Void*, System.Object)
       mov       [rsp+38],rax
       mov       rcx,rax
       cmp       [rcx],ecx
       call      qword ptr [7FFE18A0D398]; System.RuntimeType.get_IsActualInterface()
       test      eax,eax
       jne       short M01_L78
       mov       rcx,[rsp+38]
       call      00007FFE7865F330
       test      eax,eax
       je        short M01_L77
       mov       rcx,[rsp+38]
       call      qword ptr [7FFE1894A3F8]
       mov       ecx,eax
       and       ecx,4
       and       eax,8
       or        ecx,eax
       je        short M01_L78
M01_L77:
       mov       r13,[rsp+38]
M01_L78:
       inc       r12d
M01_L79:
       cmp       [r15+8],r12d
       jg        short M01_L76
       mov       rcx,22A315219B8
       cmp       r13,rcx
       jne       short M01_L80
       mov       rcx,rsi
       call      qword ptr [7FFE1894A3F8]
       mov       rcx,22A31524B90
       test      al,8
       cmovne    r13,rcx
M01_L80:
       mov       rcx,r13
       jmp       near ptr M01_L24
M01_L81:
       call      qword ptr [7FFE18A05C80]; System.RuntimeTypeHandle.GetRuntimeTypeFromHandleSlow(IntPtr)
       jmp       near ptr M01_L23
M01_L82:
       call      qword ptr [7FFE18A0DB00]; System.RuntimeType.GetBaseType()
       mov       rcx,rax
       test      rcx,rcx
       jne       near ptr M01_L25
M01_L83:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFE190C63D0]
       mov       rdx,rax
       mov       rcx,rdi
       call      qword ptr [7FFE18D843C0]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
M01_L84:
       mov       rcx,rbx
       mov       rax,[rbp+40]
       call      qword ptr [rax+28]
       mov       r15d,eax
       jmp       near ptr M01_L26
M01_L85:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Reflection.PropertyInfo
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastClass(Void*, System.Object)
       mov       rcx,rax
       mov       rdx,rsi
       xor       r8d,r8d
       call      qword ptr [7FFE18F2CFA8]; System.Attribute.InternalGetCustomAttributes(System.Reflection.PropertyInfo, System.Type, Boolean)
       mov       rbp,rax
       jmp       near ptr M01_L34
M01_L86:
       mov       rdx,rbx
       mov       rcx,offset MT_System.Reflection.EventInfo
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastClass(Void*, System.Object)
       mov       rcx,rax
       mov       rdx,rsi
       xor       r8d,r8d
       call      qword ptr [7FFE190C63E8]
       mov       rbp,rax
       jmp       near ptr M01_L34
M01_L87:
       xor       r13d,r13d
       jmp       near ptr M01_L29
M01_L88:
       mov       rcx,r13
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+18]
       mov       r13d,eax
       jmp       near ptr M01_L29
M01_L89:
       mov       rcx,r15
       mov       rdx,22A31531440
       mov       r11,7FFE18950AE8
       call      qword ptr [r11]
       mov       r13d,eax
       jmp       near ptr M01_L30
M01_L90:
       mov       esi,[rbp+8]
       cmp       eax,esi
       jae       near ptr M01_L102
       mov       edx,eax
       shl       rdx,4
       lea       r12,[rbp+rdx+10]
       cmp       [r12+8],r13d
       jne       short M01_L91
       mov       rdx,[r12]
       mov       rcx,r15
       mov       r8,22A31531440
       mov       r11,7FFE18950AF0
       call      qword ptr [r11]
       test      eax,eax
       jne       near ptr M01_L31
M01_L91:
       mov       eax,[r12+0C]
       inc       r14d
       cmp       esi,r14d
       jb        short M01_L92
       test      eax,eax
       jge       short M01_L90
       jmp       near ptr M01_L31
M01_L92:
       call      qword ptr [7FFE18C27A08]
       int       3
M01_L93:
       mov       rcx,rsi
       call      qword ptr [7FFE18A07C78]; System.RuntimeTypeHandle.<GetModule>g__GetModuleWorker|48_0(System.RuntimeType)
       mov       rcx,rax
       jmp       near ptr M01_L32
M01_L94:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M01_L33
M01_L95:
       mov       rdx,r10
       mov       r8,rax
       call      qword ptr [7FFE18FAEE98]
       jmp       near ptr M01_L33
M01_L96:
       mov       rdx,r10
       mov       r8,rax
       call      qword ptr [7FFE18A05818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L33
M01_L97:
       mov       [rsp+20],esi
       xor       r8d,r8d
       mov       [rsp+28],r8d
       mov       r8,rbx
       xor       edx,edx
       call      qword ptr [7FFE19046DA8]; System.Array.CopyImpl(System.Array, Int32, System.Array, Int32, Int32, Boolean)
       jmp       near ptr M01_L33
M01_L98:
       mov       rcx,rbx
       mov       rdx,rsi
       xor       r8d,r8d
       mov       rax,[rbp+48]
       call      qword ptr [rax+28]
       mov       rbx,rax
       jmp       near ptr M01_L33
M01_L99:
       mov       rcx,rdx
       call      qword ptr [7FFE190C6370]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
M01_L100:
       mov       rcx,rax
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastClass(Void*, System.Object)
       int       3
M01_L101:
       mov       rax,rdi
       jmp       near ptr M01_L42
M01_L102:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 3710
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-PSYKRA(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True))

```assembly
; DotNetTips.Spargine.Core.BenchmarkTests.EnumHelperBenchmark.GetSetFlags()
       push      rbx
       sub       rsp,30
       xor       eax,eax
       mov       [rsp+28],rax
       mov       rbx,rcx
       mov       ecx,1C4
       call      qword ptr [7FFE19036F58]; DotNetTips.Spargine.Core.EnumHelper.GetSetFlags[[System.AttributeTargets, System.Private.CoreLib]](System.AttributeTargets)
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
; DotNetTips.Spargine.Core.EnumHelper.GetSetFlags[[System.AttributeTargets, System.Private.CoreLib]](System.AttributeTargets)
; 		if (EnumMetadata<TEnum>.IsFlags is false)
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			var type = typeof(TEnum);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^
; 			throw new ArgumentException($"Enum type {type.Name} is not a flags enumeration.", nameof(input));
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		var inputValue = Convert.ToUInt64(input, CultureInfo.InvariantCulture);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		var values = Enum.GetValues<TEnum>();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		var items = new List<TEnum>(values.Length);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		for (var index = 0; index < values.Length; index++)
; 		     ^^^^^^^^^^^^^
; 			var value = values[index];
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			var valueBits = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			if (valueBits != 0 && (inputValue & valueBits) == valueBits)
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 				items.Add(value);
; 				^^^^^^^^^^^^^^^^^
; 		return new ReadOnlyCollection<TEnum>(items);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      r15
       push      r14
       push      r13
       push      r12
       push      rdi
       push      rsi
       push      rbp
       push      rbx
       sub       rsp,38
       mov       ebx,ecx
M01_L00:
       mov       rsi,offset MT_System.AttributeTargets
       mov       rcx,rsi
       call      CORINFO_HELP_NEWSFAST
       mov       rcx,rax
       mov       [rcx+8],ebx
       call      qword ptr [7FFE190370D8]; System.Enum.GetValue()
       test      rax,rax
       jne       short M01_L01
       xor       ebx,ebx
       jmp       short M01_L02
M01_L01:
       mov       rdx,rax
       mov       rcx,offset MT_System.IConvertible
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastInterface(Void*, System.Object)
       mov       rcx,rax
       mov       r11,7FFE189608D0
       xor       edx,edx
       call      qword ptr [r11]
       mov       rbx,rax
M01_L02:
       mov       rdi,293A4C013F0
       mov       rcx,offset MT_System.AttributeTargets
       call      00007FFE78672970
       add       eax,0FFFFFFFD
       cmp       eax,5
       jne       near ptr M01_L30
       mov       rcx,2530DBD1158
       mov       rax,[rcx]
       test      rax,rax
       je        near ptr M01_L26
M01_L03:
       mov       rcx,[rax+80]
       test      rcx,rcx
       je        near ptr M01_L28
       mov       rdx,offset MT_System.Enum+EnumInfo<System.UInt32>
       cmp       [rcx],rdx
       jne       near ptr M01_L27
       mov       rax,rcx
M01_L04:
       test      rax,rax
       je        near ptr M01_L29
M01_L05:
       mov       rbp,[rax+8]
M01_L06:
       mov       edx,[rbp+8]
       test      edx,edx
       jl        near ptr M01_L117
       mov       edi,edx
       mov       edx,edi
       mov       rcx,offset MT_System.AttributeTargets[]
       call      CORINFO_HELP_NEWARR_1_VC
       mov       r14,rax
       mov       r15,[rbp]
       mov       rcx,r15
       cmp       rcx,[r14]
       je        near ptr M01_L104
M01_L07:
       mov       rcx,r15
       mov       eax,[rcx+4]
       add       eax,0FFFFFFE8
       shr       eax,3
       mov       ecx,eax
       test      ecx,ecx
       jne       near ptr M01_L18
       xor       r13d,r13d
M01_L08:
       mov       rcx,[r14]
       mov       edx,[rcx+4]
       add       edx,0FFFFFFE8
       shr       edx,3
       mov       ecx,edx
       test      ecx,ecx
       jne       near ptr M01_L19
       xor       r12d,r12d
M01_L09:
       cmp       r15,[r14]
       je        short M01_L10
       mov       ecx,eax
       mov       r8d,1
       test      ecx,ecx
       cmove     ecx,r8d
       mov       r8d,edx
       mov       r10d,1
       test      r8d,r8d
       cmove     r8d,r10d
       cmp       ecx,r8d
       jne       near ptr M01_L106
M01_L10:
       test      edi,edi
       jl        near ptr M01_L107
       test      eax,eax
       jne       near ptr M01_L20
       xor       r8d,r8d
M01_L11:
       cmp       r13d,r8d
       jl        near ptr M01_L108
       sub       r13d,r8d
       js        near ptr M01_L109
       lea       ecx,[rdi+r13]
       cmp       ecx,[rbp+8]
       ja        near ptr M01_L109
       test      edx,edx
       jne       near ptr M01_L21
       xor       eax,eax
M01_L12:
       cmp       r12d,eax
       jl        near ptr M01_L110
       sub       r12d,eax
       js        near ptr M01_L111
       lea       ecx,[r12+rdi]
       cmp       ecx,[r14+8]
       ja        near ptr M01_L111
       cmp       r15,[r14]
       je        short M01_L13
       mov       rcx,rbp
       mov       rdx,r14
       call      qword ptr [7FFE18FBF0D8]; System.Array.CanAssignArrayType(System.Array, System.Array)
       test      eax,eax
       jne       near ptr M01_L113
M01_L13:
       mov       rcx,r15
       movzx     edx,word ptr [rcx]
       mov       r8d,edi
       imul      r8,rdx
       lea       rax,[rbp+8]
       mov       r10d,[r15+4]
       add       r10,0FFFFFFFFFFFFFFF0
       add       rax,r10
       mov       r10d,r13d
       imul      r10,rdx
       add       r10,rax
       lea       rax,[r14+8]
       mov       r9,[r14]
       mov       r9d,[r9+4]
       add       r9,0FFFFFFFFFFFFFFF0
       add       rax,r9
       mov       r9d,r12d
       imul      rdx,r9
       add       rdx,rax
       test      dword ptr [rcx],1000000
       jne       near ptr M01_L112
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFE18A15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
M01_L14:
       mov       rcx,offset MT_System.Collections.Generic.List<System.AttributeTargets>
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       mov       ebp,[r14+8]
       mov       edx,ebp
       test      edx,edx
       je        near ptr M01_L114
       movsxd    rdx,edx
       mov       rcx,offset MT_System.AttributeTargets[]
       call      CORINFO_HELP_NEWARR_1_VC
       lea       rcx,[rdi+8]
       mov       rdx,rax
       call      CORINFO_HELP_ASSIGN_REF
M01_L15:
       xor       r15d,r15d
       test      ebp,ebp
       jg        near ptr M01_L25
M01_L16:
       mov       rcx,offset MT_System.Collections.ObjectModel.ReadOnlyCollection<System.AttributeTargets>
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       lea       rcx,[rbx+8]
       mov       rdx,rdi
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,rbx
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
M01_L17:
       inc       dword ptr [rdi+14]
       mov       rcx,[rdi+8]
       mov       edx,[rdi+10]
       mov       eax,[rcx+8]
       cmp       eax,edx
       jbe       near ptr M01_L115
       lea       r8d,[rdx+1]
       mov       [rdi+10],r8d
       cmp       edx,eax
       jae       near ptr M01_L116
       mov       [rcx+rdx*4+10],r13d
       jmp       short M01_L24
M01_L18:
       movsxd    rcx,ecx
       mov       r13d,[rbp+rcx*4+10]
       jmp       near ptr M01_L08
M01_L19:
       movsxd    rcx,ecx
       mov       r12d,[r14+rcx*4+10]
       jmp       near ptr M01_L09
M01_L20:
       movsxd    r8,eax
       mov       r8d,[rbp+r8*4+10]
       mov       eax,r8d
       mov       r8d,eax
       jmp       near ptr M01_L11
M01_L21:
       movsxd    rax,edx
       mov       eax,[r14+rax*4+10]
       jmp       near ptr M01_L12
M01_L22:
       xor       r12d,r12d
M01_L23:
       test      r12,r12
       je        short M01_L24
       mov       rcx,rbx
       and       rcx,r12
       cmp       rcx,r12
       je        short M01_L17
M01_L24:
       add       r15d,1
       jo        near ptr M01_L117
       cmp       ebp,r15d
       jle       near ptr M01_L16
M01_L25:
       mov       r13d,[r14+r15*4+10]
       mov       rcx,rsi
       call      CORINFO_HELP_NEWSFAST
       mov       rcx,rax
       mov       [rcx+8],r13d
       call      qword ptr [7FFE190370D8]; System.Enum.GetValue()
       test      rax,rax
       je        short M01_L22
       mov       rdx,rax
       mov       rcx,offset MT_System.IConvertible
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastInterface(Void*, System.Object)
       mov       rcx,rax
       mov       r11,7FFE189608E0
       xor       edx,edx
       call      qword ptr [r11]
       mov       r12,rax
       jmp       short M01_L23
M01_L26:
       mov       rcx,rdi
       call      qword ptr [7FFE18A17C30]; System.RuntimeType.InitializeCache()
       jmp       near ptr M01_L03
M01_L27:
       mov       rdx,offset MT_System.RuntimeType+CompositeCacheEntry
       cmp       [rcx],rdx
       jne       short M01_L28
       mov       rax,[rcx+28]
       jmp       near ptr M01_L04
M01_L28:
       xor       eax,eax
       jmp       near ptr M01_L04
M01_L29:
       mov       rcx,rdi
       xor       edx,edx
       call      qword ptr [7FFE18C3DF50]; System.Enum.<GetEnumInfo>g__InitializeEnumInfo|5_0[[System.UInt32, System.Private.CoreLib]](System.RuntimeType, Boolean)
       jmp       near ptr M01_L05
M01_L30:
       cmp       eax,16
       ja        short M01_L31
       mov       ecx,eax
       lea       rax,[7FFE18AB2E10]
       mov       eax,[rax+rcx*4]
       lea       rdx,[M01_L00]
       add       rax,rdx
       jmp       rax
M01_L31:
       call      qword ptr [7FFE1903F588]
       mov       rcx,rax
       call      CORINFO_HELP_THROW
       int       3
       mov       rcx,2530DBD1158
       mov       rax,[rcx]
       test      rax,rax
       je        short M01_L32
       jmp       short M01_L33
M01_L32:
       mov       rcx,rdi
       call      qword ptr [7FFE18A17C30]; System.RuntimeType.InitializeCache()
M01_L33:
       mov       rbp,[rax+80]
       test      rbp,rbp
       je        short M01_L35
       mov       rdx,rbp
       mov       rcx,offset MT_System.Enum+EnumInfo<System.Byte>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M01_L34
       jmp       short M01_L36
M01_L34:
       mov       rdx,rbp
       mov       rcx,offset MT_System.RuntimeType+CompositeCacheEntry
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M01_L35
       mov       rax,[rax+28]
       jmp       short M01_L36
M01_L35:
       xor       eax,eax
M01_L36:
       test      rax,rax
       jne       short M01_L37
       mov       rcx,rdi
       xor       edx,edx
       call      qword ptr [7FFE1903F858]
M01_L37:
       mov       rbp,[rax+8]
       jmp       near ptr M01_L06
       mov       rcx,2530DBD1158
       mov       rax,[rcx]
       test      rax,rax
       je        short M01_L38
       jmp       short M01_L39
M01_L38:
       mov       rcx,rdi
       call      qword ptr [7FFE18A17C30]; System.RuntimeType.InitializeCache()
M01_L39:
       mov       rbp,[rax+80]
       test      rbp,rbp
       je        short M01_L41
       mov       rdx,rbp
       mov       rcx,offset MT_System.Enum+EnumInfo<System.Byte>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M01_L40
       jmp       short M01_L42
M01_L40:
       mov       rdx,rbp
       mov       rcx,offset MT_System.RuntimeType+CompositeCacheEntry
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M01_L41
       mov       rax,[rax+28]
       jmp       short M01_L42
M01_L41:
       xor       eax,eax
M01_L42:
       test      rax,rax
       jne       short M01_L43
       mov       rcx,rdi
       xor       edx,edx
       call      qword ptr [7FFE1903F858]
M01_L43:
       mov       rbp,[rax+8]
       jmp       near ptr M01_L06
       mov       rcx,2530DBD1158
       mov       rax,[rcx]
       test      rax,rax
       je        short M01_L44
       jmp       short M01_L45
M01_L44:
       mov       rcx,rdi
       call      qword ptr [7FFE18A17C30]; System.RuntimeType.InitializeCache()
M01_L45:
       mov       rbp,[rax+80]
       test      rbp,rbp
       je        short M01_L47
       mov       rdx,rbp
       mov       rcx,offset MT_System.Enum+EnumInfo<System.UInt16>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M01_L46
       jmp       short M01_L48
M01_L46:
       mov       rdx,rbp
       mov       rcx,offset MT_System.RuntimeType+CompositeCacheEntry
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M01_L47
       mov       rax,[rax+28]
       jmp       short M01_L48
M01_L47:
       xor       eax,eax
M01_L48:
       test      rax,rax
       jne       short M01_L49
       mov       rcx,rdi
       xor       edx,edx
       call      qword ptr [7FFE1903F930]
M01_L49:
       mov       rbp,[rax+8]
       jmp       near ptr M01_L06
       mov       rcx,2530DBD1158
       mov       rax,[rcx]
       test      rax,rax
       je        short M01_L50
       jmp       short M01_L51
M01_L50:
       mov       rcx,rdi
       call      qword ptr [7FFE18A17C30]; System.RuntimeType.InitializeCache()
M01_L51:
       mov       rbp,[rax+80]
       test      rbp,rbp
       je        short M01_L53
       mov       rdx,rbp
       mov       rcx,offset MT_System.Enum+EnumInfo<System.UInt16>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M01_L52
       jmp       short M01_L54
M01_L52:
       mov       rdx,rbp
       mov       rcx,offset MT_System.RuntimeType+CompositeCacheEntry
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M01_L53
       mov       rax,[rax+28]
       jmp       short M01_L54
M01_L53:
       xor       eax,eax
M01_L54:
       test      rax,rax
       jne       short M01_L55
       mov       rcx,rdi
       xor       edx,edx
       call      qword ptr [7FFE1903F930]
M01_L55:
       mov       rbp,[rax+8]
       jmp       near ptr M01_L06
       mov       rcx,2530DBD1158
       mov       rax,[rcx]
       test      rax,rax
       je        short M01_L56
       jmp       short M01_L57
M01_L56:
       mov       rcx,rdi
       call      qword ptr [7FFE18A17C30]; System.RuntimeType.InitializeCache()
M01_L57:
       mov       rbp,[rax+80]
       test      rbp,rbp
       je        short M01_L59
       mov       rdx,rbp
       mov       rcx,offset MT_System.Enum+EnumInfo<System.UInt32>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M01_L58
       jmp       short M01_L60
M01_L58:
       mov       rdx,rbp
       mov       rcx,offset MT_System.RuntimeType+CompositeCacheEntry
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M01_L59
       mov       rax,[rax+28]
       jmp       short M01_L60
M01_L59:
       xor       eax,eax
M01_L60:
       test      rax,rax
       jne       short M01_L61
       mov       rcx,rdi
       xor       edx,edx
       call      qword ptr [7FFE18C3DF50]; System.Enum.<GetEnumInfo>g__InitializeEnumInfo|5_0[[System.UInt32, System.Private.CoreLib]](System.RuntimeType, Boolean)
M01_L61:
       mov       rbp,[rax+8]
       jmp       near ptr M01_L06
       mov       rcx,2530DBD1158
       mov       rax,[rcx]
       test      rax,rax
       je        short M01_L62
       jmp       short M01_L63
M01_L62:
       mov       rcx,rdi
       call      qword ptr [7FFE18A17C30]; System.RuntimeType.InitializeCache()
M01_L63:
       mov       rbp,[rax+80]
       test      rbp,rbp
       je        short M01_L65
       mov       rdx,rbp
       mov       rcx,offset MT_System.Enum+EnumInfo<System.UInt64>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M01_L64
       jmp       short M01_L66
M01_L64:
       mov       rdx,rbp
       mov       rcx,offset MT_System.RuntimeType+CompositeCacheEntry
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M01_L65
       mov       rax,[rax+28]
       jmp       short M01_L66
M01_L65:
       xor       eax,eax
M01_L66:
       test      rax,rax
       jne       short M01_L67
       mov       rcx,rdi
       xor       edx,edx
       call      qword ptr [7FFE1903F9D8]
M01_L67:
       mov       rbp,[rax+8]
       jmp       near ptr M01_L06
       mov       rcx,2530DBD1158
       mov       rax,[rcx]
       test      rax,rax
       je        short M01_L68
       jmp       short M01_L69
M01_L68:
       mov       rcx,rdi
       call      qword ptr [7FFE18A17C30]; System.RuntimeType.InitializeCache()
M01_L69:
       mov       rbp,[rax+80]
       test      rbp,rbp
       je        short M01_L71
       mov       rdx,rbp
       mov       rcx,offset MT_System.Enum+EnumInfo<System.UInt64>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M01_L70
       jmp       short M01_L72
M01_L70:
       mov       rdx,rbp
       mov       rcx,offset MT_System.RuntimeType+CompositeCacheEntry
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M01_L71
       mov       rax,[rax+28]
       jmp       short M01_L72
M01_L71:
       xor       eax,eax
M01_L72:
       test      rax,rax
       jne       short M01_L73
       mov       rcx,rdi
       xor       edx,edx
       call      qword ptr [7FFE1903F9D8]
M01_L73:
       mov       rbp,[rax+8]
       jmp       near ptr M01_L06
       mov       rcx,2530DBD1158
       mov       rax,[rcx]
       test      rax,rax
       je        short M01_L74
       jmp       short M01_L75
M01_L74:
       mov       rcx,rdi
       call      qword ptr [7FFE18A17C30]; System.RuntimeType.InitializeCache()
M01_L75:
       mov       rbp,[rax+80]
       test      rbp,rbp
       je        short M01_L77
       mov       rdx,rbp
       mov       rcx,offset MT_System.Enum+EnumInfo<System.UIntPtr>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M01_L76
       jmp       short M01_L78
M01_L76:
       mov       rdx,rbp
       mov       rcx,offset MT_System.RuntimeType+CompositeCacheEntry
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M01_L77
       mov       rax,[rax+28]
       jmp       short M01_L78
M01_L77:
       xor       eax,eax
M01_L78:
       test      rax,rax
       jne       short M01_L79
       mov       rcx,rdi
       xor       edx,edx
       call      qword ptr [7FFE1903FA38]
M01_L79:
       mov       rbp,[rax+8]
       jmp       near ptr M01_L06
       mov       rcx,2530DBD1158
       mov       rax,[rcx]
       test      rax,rax
       je        short M01_L80
       jmp       short M01_L81
M01_L80:
       mov       rcx,rdi
       call      qword ptr [7FFE18A17C30]; System.RuntimeType.InitializeCache()
M01_L81:
       mov       rbp,[rax+80]
       test      rbp,rbp
       je        short M01_L83
       mov       rdx,rbp
       mov       rcx,offset MT_System.Enum+EnumInfo<System.UIntPtr>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M01_L82
       jmp       short M01_L84
M01_L82:
       mov       rdx,rbp
       mov       rcx,offset MT_System.RuntimeType+CompositeCacheEntry
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M01_L83
       mov       rax,[rax+28]
       jmp       short M01_L84
M01_L83:
       xor       eax,eax
M01_L84:
       test      rax,rax
       jne       short M01_L85
       mov       rcx,rdi
       xor       edx,edx
       call      qword ptr [7FFE1903FA38]
M01_L85:
       mov       rbp,[rax+8]
       jmp       near ptr M01_L06
       mov       rcx,2530DBD1158
       mov       rax,[rcx]
       test      rax,rax
       je        short M01_L86
       jmp       short M01_L87
M01_L86:
       mov       rcx,rdi
       call      qword ptr [7FFE18A17C30]; System.RuntimeType.InitializeCache()
M01_L87:
       mov       rbp,[rax+80]
       test      rbp,rbp
       je        short M01_L89
       mov       rdx,rbp
       mov       rcx,offset MT_System.Enum+EnumInfo<System.Single>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M01_L88
       jmp       short M01_L90
M01_L88:
       mov       rdx,rbp
       mov       rcx,offset MT_System.RuntimeType+CompositeCacheEntry
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M01_L89
       mov       rax,[rax+28]
       jmp       short M01_L90
M01_L89:
       xor       eax,eax
M01_L90:
       test      rax,rax
       jne       short M01_L91
       mov       rcx,rdi
       xor       edx,edx
       call      qword ptr [7FFE1903FA98]
M01_L91:
       mov       rbp,[rax+8]
       jmp       near ptr M01_L06
       mov       rcx,2530DBD1158
       mov       rax,[rcx]
       test      rax,rax
       je        short M01_L92
       jmp       short M01_L93
M01_L92:
       mov       rcx,rdi
       call      qword ptr [7FFE18A17C30]; System.RuntimeType.InitializeCache()
M01_L93:
       mov       rbp,[rax+80]
       test      rbp,rbp
       je        short M01_L95
       mov       rdx,rbp
       mov       rcx,offset MT_System.Enum+EnumInfo<System.Double>
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M01_L94
       jmp       short M01_L96
M01_L94:
       mov       rdx,rbp
       mov       rcx,offset MT_System.RuntimeType+CompositeCacheEntry
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       je        short M01_L95
       mov       rax,[rax+28]
       jmp       short M01_L96
M01_L95:
       xor       eax,eax
M01_L96:
       test      rax,rax
       jne       short M01_L97
       mov       rcx,rdi
       xor       edx,edx
       call      qword ptr [7FFE1903FAF8]
M01_L97:
       mov       rbp,[rax+8]
       jmp       near ptr M01_L06
       mov       rcx,2530DBD1158
       mov       rax,[rcx]
       test      rax,rax
       je        short M01_L98
       jmp       short M01_L99
M01_L98:
       mov       rcx,rdi
       call      qword ptr [7FFE18A17C30]; System.RuntimeType.InitializeCache()
M01_L99:
       mov       rcx,[rax+80]
       test      rcx,rcx
       je        short M01_L101
       mov       rdx,[rcx]
       mov       rax,offset MT_System.Enum+EnumInfo<System.Char>
       cmp       rdx,rax
       jne       short M01_L100
       mov       rax,rcx
       jmp       short M01_L102
M01_L100:
       mov       rax,offset MT_System.RuntimeType+CompositeCacheEntry
       cmp       rdx,rax
       jne       short M01_L101
       mov       rax,[rcx+28]
       jmp       short M01_L102
M01_L101:
       xor       eax,eax
M01_L102:
       test      rax,rax
       jne       short M01_L103
       mov       rcx,rdi
       xor       edx,edx
       call      qword ptr [7FFE1903FB58]
M01_L103:
       mov       rbp,[rax+8]
       jmp       near ptr M01_L06
M01_L104:
       cmp       dword ptr [rcx+4],18
       jne       near ptr M01_L07
       cmp       edi,[rbp+8]
       ja        near ptr M01_L07
       cmp       edi,[r14+8]
       ja        near ptr M01_L07
       mov       r8d,edi
       movzx     edx,word ptr [rcx]
       imul      r8,rdx
       lea       rdx,[rbp+10]
       lea       rax,[r14+10]
       test      dword ptr [rcx],1000000
       je        short M01_L105
       mov       rcx,rax
       call      qword ptr [7FFE18A157A0]; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L14
M01_L105:
       mov       rcx,rax
       call      qword ptr [7FFE18A15818]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L14
M01_L106:
       mov       rcx,offset MT_System.RankException
       call      CORINFO_HELP_NEWSFAST
       mov       rdi,rax
       call      qword ptr [7FFE1903FC60]
       mov       rdx,rax
       mov       rcx,rdi
       call      qword ptr [7FFE1903FC78]
       mov       rcx,rdi
       call      CORINFO_HELP_THROW
       int       3
M01_L107:
       mov       ecx,0B3
       mov       rdx,7FFE18954000
       call      qword ptr [7FFE18C37798]
       mov       rdx,rax
       mov       ecx,edi
       call      qword ptr [7FFE1903FBD0]
       int       3
M01_L108:
       mov       [rsp+34],r8d
       mov       ecx,167
       mov       rdx,7FFE18954000
       call      qword ptr [7FFE18C37798]
       mov       r8,rax
       mov       edx,[rsp+34]
       mov       ecx,r13d
       call      qword ptr [7FFE1903FC00]
       int       3
M01_L109:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFE1903FC90]
       mov       rsi,rax
       mov       ecx,12D
       mov       rdx,7FFE18954000
       call      qword ptr [7FFE18C37798]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFE18D962B0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M01_L110:
       mov       [rsp+30],eax
       mov       ecx,17F
       mov       rdx,7FFE18954000
       call      qword ptr [7FFE18C37798]
       mov       r8,rax
       mov       edx,[rsp+30]
       mov       ecx,r12d
       call      qword ptr [7FFE1903FC00]
       int       3
M01_L111:
       mov       rcx,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FFE1903FCA8]
       mov       rsi,rax
       mov       ecx,145
       mov       rdx,7FFE18954000
       call      qword ptr [7FFE18C37798]
       mov       r8,rax
       mov       rdx,rsi
       mov       rcx,rbx
       call      qword ptr [7FFE18D962B0]
       mov       rcx,rbx
       call      CORINFO_HELP_THROW
       int       3
M01_L112:
       mov       rcx,rdx
       mov       rdx,r10
       call      qword ptr [7FFE18A157A0]; System.Buffer.BulkMoveWithWriteBarrier(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       near ptr M01_L14
M01_L113:
       mov       [rsp+20],edi
       mov       [rsp+28],eax
       mov       rcx,rbp
       mov       edx,r13d
       mov       r8,r14
       mov       r9d,r12d
       call      qword ptr [7FFE1903FCF0]
       jmp       near ptr M01_L14
M01_L114:
       mov       rcx,offset MT_System.Collections.Generic.List<System.AttributeTargets>
       call      qword ptr [7FFE18A15728]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rcx,25325C00230
       mov       rdx,[rcx]
       lea       rcx,[rdi+8]
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M01_L15
M01_L115:
       mov       rcx,rdi
       mov       edx,r13d
       call      qword ptr [7FFE19037138]
       jmp       near ptr M01_L24
M01_L116:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L117:
       call      CORINFO_HELP_OVERFLOW
       int       3
; Total bytes of code 2960
```

