## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.HttpRequestExtensionsBenchmark.TryGetBodyBytes()
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-4],eax
       mov       [rbp-10],rax
       mov       [rbp+10],rcx
       lea       rdx,[rbp-10]
       mov       rax,[rbp+10]
       mov       rcx,[rax+1A8]
       call      qword ptr [7FFAB582FE28]; DotNetTips.Spargine.Extensions.HttpRequestExtensions.TryGetBody(Microsoft.AspNetCore.Http.HttpRequest, Byte[] ByRef)
       mov       [rbp-4],eax
       mov       rcx,[rbp+10]
       mov       edx,[rbp-4]
       call      qword ptr [7FFAB582FDF8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.Boolean, System.Private.CoreLib]](Boolean)
       mov       rax,[rbp-10]
       mov       edx,[rax+8]
       mov       rcx,[rbp+10]
       call      qword ptr [7FFAB582FE10]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.Int32, System.Private.CoreLib]](Int32)
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 84
```
```assembly
; DotNetTips.Spargine.Extensions.HttpRequestExtensions.TryGetBody(Microsoft.AspNetCore.Http.HttpRequest, Byte[] ByRef)
; 		request = request.ArgumentNotNull();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		if ((request.Body?.Length ?? 0) == 0)
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			ExceptionThrower.ThrowArgumentException(Resources.HttpRequestHasNoBody, nameof(request.Body));
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		value = GetBytes(request);
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		return value.IsNotEmpty();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^
       push      rbp
       sub       rsp,60
       lea       rbp,[rsp+60]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-30],ymm4
       vmovdqa   xmmword ptr [rbp-10],xmm4
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       rax,2A9B8392D28
       mov       [rsp+20],rax
       mov       rdx,[rbp+10]
       mov       rcx,7FFAB58D6000
       xor       r8d,r8d
       mov       r9,2A9B8380008
       call      qword ptr [7FFAB559E6A0]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+10],rax
       mov       rax,[rbp+10]
       mov       [rbp-20],rax
       mov       rcx,[rbp-20]
       mov       rdx,7FFAB5A7C5B8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rcx,[rbp-20]
       mov       rax,[rbp-20]
       mov       rax,[rax]
       mov       rax,[rax+58]
       call      qword ptr [rax+30]
       mov       [rbp-8],rax
       mov       rax,[rbp-8]
       mov       [rbp-10],rax
       cmp       qword ptr [rbp-8],0
       jne       short M01_L00
       xor       eax,eax
       mov       [rbp-18],rax
       jmp       short M01_L01
M01_L00:
       mov       rcx,7FFAB5A7C6C0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-10]
       mov       [rbp-28],rax
       mov       rcx,[rbp-28]
       mov       rdx,7FFAB5A7C6C8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rcx,[rbp-28]
       mov       rax,[rbp-28]
       mov       rax,[rax]
       mov       rax,[rax+48]
       call      qword ptr [rax+8]
       mov       [rbp-18],rax
M01_L01:
       cmp       qword ptr [rbp-18],0
       jne       short M01_L02
       mov       rcx,7FFAB5A7C7D0
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [7FFAB582FE70]
       mov       [rbp-30],rax
       mov       rcx,[rbp-30]
       mov       rdx,2A9B8392D50
       call      qword ptr [7FFAB5825470]
M01_L02:
       mov       rcx,7FFAB5A7C7D4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,[rbp+10]
       call      qword ptr [7FFAB582FE88]; DotNetTips.Spargine.Extensions.HttpRequestExtensions.<TryGetBody>g__GetBytes|10_0(Microsoft.AspNetCore.Http.HttpRequest)
       mov       rcx,[rbp+18]
       mov       rdx,rax
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rax,[rbp+18]
       mov       rcx,[rax]
       call      qword ptr [7FFAB582FE58]; DotNetTips.Spargine.Extensions.ArrayExtensions.IsNotEmpty[[System.Byte, System.Private.CoreLib]](Byte[])
       nop
       add       rsp,60
       pop       rbp
       ret
; Total bytes of code 329
```
```assembly
; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.Boolean, System.Private.CoreLib]](Boolean)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       [rbp+18],edx
       mov       rcx,[rbp+10]
       call      qword ptr [7FFAB582FFC0]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-8],rax
       mov       rcx,[rbp-8]
       lea       rdx,[rbp+18]
       cmp       [rcx],ecx
       call      qword ptr [7FFAB582FF90]; BenchmarkDotNet.Engines.Consumer.Consume[[System.Boolean, System.Private.CoreLib]](Boolean ByRef)
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 60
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
       call      qword ptr [7FFAB582FFC0]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-8],rax
       mov       rcx,[rbp-8]
       lea       rdx,[rbp+18]
       cmp       [rcx],ecx
       call      qword ptr [7FFAB582FFD8]; BenchmarkDotNet.Engines.Consumer.Consume[[System.Int32, System.Private.CoreLib]](Int32 ByRef)
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 60
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.HttpRequestExtensionsBenchmark.TryGetBodyGeneric()
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-4],eax
       mov       [rbp-10],rax
       mov       [rbp+10],rcx
       mov       rax,[rbp+10]
       mov       rdx,[rax+1A8]
       lea       r8,[rbp-10]
       mov       rcx,7FFAB58A5B60
       call      qword ptr [7FFAB583CA80]; DotNetTips.Spargine.Extensions.HttpRequestExtensions.TryGetBody[[System.__Canon, System.Private.CoreLib]](Microsoft.AspNetCore.Http.HttpRequest, System.__Canon ByRef)
       mov       [rbp-4],eax
       mov       rcx,[rbp+10]
       mov       edx,[rbp-4]
       call      qword ptr [7FFAB583CAB0]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.Boolean, System.Private.CoreLib]](Boolean)
       mov       rcx,[rbp+10]
       mov       r8,[rbp-10]
       mov       rdx,7FFAB58A5CE0
       call      qword ptr [7FFAB583CAC8]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 101
```
```assembly
; DotNetTips.Spargine.Extensions.HttpRequestExtensions.TryGetBody[[System.__Canon, System.Private.CoreLib]](Microsoft.AspNetCore.Http.HttpRequest, System.__Canon ByRef)
; 		request = request.ArgumentNotNull();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		if (!request.TryGetBody(out var bytes))
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			value = default;
; 			^^^^^^^^^^^^^^^^
; 			return false;
; 			^^^^^^^^^^^^^
; 			var json = Encoding.UTF8.GetString(bytes);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			value = JsonSerializer.Deserialize<T>(json);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			return value is not null;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^
; 	}
; 	^
; 		catch (JsonException)
; 		^^^^^^^^^^^^^^^^^^^^^
; 			value = default;
; 			^^^^^^^^^^^^^^^^
; 			return false;
; 			^^^^^^^^^^^^^
       push      rbp
       sub       rsp,70
       lea       rbp,[rsp+70]
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       vmovdqa   xmmword ptr [rbp-20],xmm4
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp-8],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       rax,1B794C02D28
       mov       [rsp+20],rax
       mov       rdx,[rbp+18]
       mov       rcx,7FFAB58A5D68
       xor       r8d,r8d
       mov       r9,1B794BF0008
       call      qword ptr [7FFAB559E6A0]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+18],rax
       lea       rdx,[rbp-10]
       mov       rcx,[rbp+18]
       call      qword ptr [7FFAB583CB58]; DotNetTips.Spargine.Extensions.HttpRequestExtensions.TryGetBody(Microsoft.AspNetCore.Http.HttpRequest, Byte[] ByRef)
       test      eax,eax
       jne       short M01_L00
       mov       rcx,7FFAB5A74EE0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+20]
       xor       ecx,ecx
       mov       [rax],rcx
       xor       eax,eax
       add       rsp,70
       pop       rbp
       ret
M01_L00:
       call      qword ptr [7FFAB573F948]; System.Text.Encoding.get_UTF8()
       mov       [rbp-38],rax
       mov       rcx,[rbp-38]
       mov       rdx,7FFAB5A74EE8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-38]
       mov       [rbp-40],rax
       mov       rcx,[rbp-40]
       mov       rdx,[rbp-10]
       mov       rax,[rbp-40]
       mov       rax,[rax]
       mov       rax,[rax+68]
       call      qword ptr [rax+38]
       mov       [rbp-18],rax
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-48],rax
       cmp       qword ptr [rbp-48],0
       je        short M01_L01
       mov       rax,[rbp-48]
       mov       [rbp-28],rax
       jmp       short M01_L02
M01_L01:
       mov       rcx,[rbp+10]
       mov       rdx,7FFAB5886518
       call      qword ptr [7FFAB5437B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-28],rax
M01_L02:
       mov       rcx,[rbp-28]
       mov       rdx,[rbp-18]
       xor       r8d,r8d
       call      qword ptr [7FFAB583CB10]; System.Text.Json.JsonSerializer.Deserialize[[System.__Canon, System.Private.CoreLib]](System.String, System.Text.Json.JsonSerializerOptions)
       mov       rcx,[rbp+20]
       mov       rdx,rax
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rax,[rbp+20]
       cmp       qword ptr [rax],0
       setne     al
       movzx     eax,al
       mov       [rbp-1C],eax
M01_L03:
       mov       rcx,7FFAB5A74FF4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,[rbp-1C]
       add       rsp,70
       pop       rbp
       ret
       sub       rsp,28
       mov       [rbp-30],rcx
       mov       rcx,7FFAB5A74FF0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+20]
       xor       ecx,ecx
       mov       [rax],rcx
       xor       eax,eax
       mov       [rbp-1C],eax
       lea       rax,[M01_L03]
       add       rsp,28
       ret
; Total bytes of code 387
```
```assembly
; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.Boolean, System.Private.CoreLib]](Boolean)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       [rbp+18],edx
       mov       rcx,[rbp+10]
       call      qword ptr [7FFAB583D248]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-8],rax
       mov       rcx,[rbp-8]
       lea       rdx,[rbp+18]
       cmp       [rcx],ecx
       call      qword ptr [7FFAB583D218]; BenchmarkDotNet.Engines.Consumer.Consume[[System.Boolean, System.Private.CoreLib]](Boolean ByRef)
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 60
```
```assembly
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
       je        short M03_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M03_L01
M03_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFAB5888C58
       call      qword ptr [7FFAB5437B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M03_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFAB583D248]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFAB583D260]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.HttpRequestExtensionsBenchmark.TryGetBodyTypeInfo()
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-4],eax
       mov       [rbp-10],rax
       mov       [rbp+10],rcx
       mov       rax,17390C00DD8
       mov       r8,[rax]
       lea       r9,[rbp-10]
       mov       rax,[rbp+10]
       mov       rdx,[rax+1A8]
       mov       rcx,7FFAB58E0AC0
       call      qword ptr [7FFAB58D4EE8]; DotNetTips.Spargine.Extensions.HttpRequestExtensions.TryGetBody[[System.__Canon, System.Private.CoreLib]](Microsoft.AspNetCore.Http.HttpRequest, System.Text.Json.Serialization.Metadata.JsonTypeInfo`1<System.__Canon>, System.__Canon ByRef)
       mov       [rbp-4],eax
       mov       rcx,[rbp+10]
       mov       edx,[rbp-4]
       call      qword ptr [7FFAB58D4F18]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.Boolean, System.Private.CoreLib]](Boolean)
       mov       rcx,[rbp+10]
       mov       r8,[rbp-10]
       mov       rdx,7FFAB58E0C40
       call      qword ptr [7FFAB58D4F30]; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 114
```
```assembly
; DotNetTips.Spargine.Extensions.HttpRequestExtensions.TryGetBody[[System.__Canon, System.Private.CoreLib]](Microsoft.AspNetCore.Http.HttpRequest, System.Text.Json.Serialization.Metadata.JsonTypeInfo`1<System.__Canon>, System.__Canon ByRef)
; 		request = request.ArgumentNotNull();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		typeInfo = typeInfo.ArgumentNotNull();
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 		if (!request.TryGetBody(out var bytes))
; 		^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			value = default;
; 			^^^^^^^^^^^^^^^^
; 			return false;
; 			^^^^^^^^^^^^^
; 			var json = Encoding.UTF8.GetString(bytes);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			value = JsonSerializer.Deserialize(json, typeInfo);
; 			^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
; 			return value is not null;
; 			^^^^^^^^^^^^^^^^^^^^^^^^^
; 	}
; 	^
; 		catch (JsonException)
; 		^^^^^^^^^^^^^^^^^^^^^
; 			value = default;
; 			^^^^^^^^^^^^^^^^
; 			return false;
; 			^^^^^^^^^^^^^
       push      rbp
       sub       rsp,80
       lea       rbp,[rsp+80]
       xor       eax,eax
       mov       [rbp-48],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-40],ymm4
       vmovdqa   xmmword ptr [rbp-20],xmm4
       mov       [rbp-10],rax
       mov       [rbp-8],rcx
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       [rbp+20],r8
       mov       [rbp+28],r9
       mov       rax,1B425B12D28
       mov       [rsp+20],rax
       mov       rdx,[rbp+18]
       mov       rcx,7FFAB58E0CC8
       xor       r8d,r8d
       mov       r9,1B425B00008
       call      qword ptr [7FFAB556F240]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+18],rax
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+10]
       mov       [rbp-50],rax
       cmp       qword ptr [rbp-50],0
       je        short M01_L00
       mov       rax,[rbp-50]
       mov       [rbp-28],rax
       jmp       short M01_L01
M01_L00:
       mov       rcx,[rbp+10]
       mov       rdx,7FFAB58C4028
       call      qword ptr [7FFAB5407B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-28],rax
M01_L01:
       mov       rax,1B425B12D50
       mov       [rsp+20],rax
       mov       rcx,[rbp-28]
       mov       rdx,[rbp+20]
       xor       r8d,r8d
       mov       r9,1B425B00008
       call      qword ptr [7FFAB556F240]; DotNetTips.Spargine.Core.Validator.ArgumentNotNull[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.__Canon, System.String, System.String)
       mov       [rbp+20],rax
       lea       rdx,[rbp-10]
       mov       rcx,[rbp+18]
       call      qword ptr [7FFAB58D5110]; DotNetTips.Spargine.Extensions.HttpRequestExtensions.TryGetBody(Microsoft.AspNetCore.Http.HttpRequest, Byte[] ByRef)
       test      eax,eax
       jne       short M01_L02
       mov       rcx,7FFAB5A99D70
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+28]
       xor       ecx,ecx
       mov       [rax],rcx
       xor       eax,eax
       add       rsp,80
       pop       rbp
       ret
M01_L02:
       call      qword ptr [7FFAB57844F8]; System.Text.Encoding.get_UTF8()
       mov       [rbp-40],rax
       mov       rcx,[rbp-40]
       mov       rdx,7FFAB5A99D78
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-40]
       mov       [rbp-48],rax
       mov       rcx,[rbp-48]
       mov       rdx,[rbp-10]
       mov       rax,[rbp-48]
       mov       rax,[rax]
       mov       rax,[rax+68]
       call      qword ptr [rax+38]
       mov       [rbp-18],rax
       mov       rax,[rbp+10]
       mov       rax,[rax+18]
       mov       rax,[rax+18]
       mov       [rbp-58],rax
       cmp       qword ptr [rbp-58],0
       je        short M01_L03
       mov       rax,[rbp-58]
       mov       [rbp-30],rax
       jmp       short M01_L04
M01_L03:
       mov       rcx,[rbp+10]
       mov       rdx,7FFAB58C40E0
       call      qword ptr [7FFAB5407B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-30],rax
M01_L04:
       mov       rcx,[rbp-30]
       mov       rdx,[rbp-18]
       mov       r8,[rbp+20]
       call      qword ptr [7FFAB58D50C8]; System.Text.Json.JsonSerializer.Deserialize[[System.__Canon, System.Private.CoreLib]](System.String, System.Text.Json.Serialization.Metadata.JsonTypeInfo`1<System.__Canon>)
       mov       rcx,[rbp+28]
       mov       rdx,rax
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rax,[rbp+28]
       cmp       qword ptr [rax],0
       setne     al
       movzx     eax,al
       mov       [rbp-1C],eax
M01_L05:
       mov       rcx,7FFAB5A99E84
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,[rbp-1C]
       add       rsp,80
       pop       rbp
       ret
       sub       rsp,28
       mov       [rbp-38],rcx
       mov       rcx,7FFAB5A99E80
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp+28]
       xor       ecx,ecx
       mov       [rax],rcx
       xor       eax,eax
       mov       [rbp-1C],eax
       lea       rax,[M01_L05]
       add       rsp,28
       ret
; Total bytes of code 511
```
```assembly
; DotNetTips.Spargine.Benchmarking.Benchmark.Consume[[System.Boolean, System.Private.CoreLib]](Boolean)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       [rbp+18],edx
       mov       rcx,[rbp+10]
       call      qword ptr [7FFAB58D57B8]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-8],rax
       mov       rcx,[rbp-8]
       lea       rdx,[rbp+18]
       cmp       [rcx],ecx
       call      qword ptr [7FFAB58D5788]; BenchmarkDotNet.Engines.Consumer.Consume[[System.Boolean, System.Private.CoreLib]](Boolean ByRef)
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 60
```
```assembly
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
       je        short M03_L00
       mov       rax,[rbp-20]
       mov       [rbp-10],rax
       jmp       short M03_L01
M03_L00:
       mov       rcx,[rbp+18]
       mov       rdx,7FFAB58CB120
       call      qword ptr [7FFAB5407B58]; System.Runtime.CompilerServices.GenericsHelpers.Method(IntPtr, IntPtr)
       mov       [rbp-10],rax
M03_L01:
       mov       rcx,[rbp+10]
       call      qword ptr [7FFAB58D57B8]; DotNetTips.Spargine.Benchmarking.Benchmark.get_Consumer()
       mov       [rbp-18],rax
       mov       rcx,[rbp-18]
       lea       r8,[rbp+20]
       mov       rdx,[rbp-10]
       cmp       [rcx],ecx
       call      qword ptr [7FFAB58D57D0]; BenchmarkDotNet.Engines.Consumer.Consume[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef)
       nop
       add       rsp,40
       pop       rbp
       ret
; Total bytes of code 130
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.HttpRequestExtensionsBenchmark.GetRawBodyBytesAsync()
       push      rbp
       sub       rsp,50
       lea       rbp,[rsp+50]
       xor       eax,eax
       mov       [rbp-28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-20],ymm4
       mov       [rbp+10],rcx
       call      qword ptr [7FFAB580FF78]; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Create()
       mov       [rbp-18],rax
       mov       rax,[rbp+10]
       mov       [rbp-28],rax
       mov       dword ptr [rbp-20],0FFFFFFFF
       lea       rdx,[rbp-28]
       lea       rcx,[rbp-18]
       call      qword ptr [7FFAB580FF60]; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start[[DotNetTips.Spargine.Extensions.BenchmarkTests.HttpRequestExtensionsBenchmark+<GetRawBodyBytesAsync>d__4, DotNetTips.Spargine.Extensions.BenchmarkTests]](<GetRawBodyBytesAsync>d__4 ByRef)
       lea       rcx,[rbp-18]
       call      qword ptr [7FFAB580FF90]; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.get_Task()
       nop
       add       rsp,50
       pop       rbp
       ret
; Total bytes of code 85
```
```assembly
; BenchmarkDotNet.Helpers.AwaitHelper.GetResult(System.Threading.Tasks.Task)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       rcx,[rbp+10]
       cmp       [rcx],ecx
       call      qword ptr [7FFAB580C738]; System.Threading.Tasks.Task.GetAwaiter()
       mov       [rbp-8],rax
       lea       rcx,[rbp-8]
       call      qword ptr [7FFAB580C750]; System.Runtime.CompilerServices.TaskAwaiter.GetResult()
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 53
```
```assembly
; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Create()
       xor       eax,eax
       ret
; Total bytes of code 3
```
```assembly
; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start[[DotNetTips.Spargine.Extensions.BenchmarkTests.HttpRequestExtensionsBenchmark+<GetRawBodyBytesAsync>d__4, DotNetTips.Spargine.Extensions.BenchmarkTests]](<GetRawBodyBytesAsync>d__4 ByRef)
       push      rbp
       sub       rsp,20
       lea       rbp,[rsp+20]
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       rcx,[rbp+18]
       call      qword ptr [7FFAB580FFA8]; System.Runtime.CompilerServices.AsyncMethodBuilderCore.Start[[DotNetTips.Spargine.Extensions.BenchmarkTests.HttpRequestExtensionsBenchmark+<GetRawBodyBytesAsync>d__4, DotNetTips.Spargine.Extensions.BenchmarkTests]](<GetRawBodyBytesAsync>d__4 ByRef)
       nop
       add       rsp,20
       pop       rbp
       ret
; Total bytes of code 35
```
```assembly
; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.get_Task()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,[rbx]
       test      rsi,rsi
       je        short M04_L00
       mov       rcx,7FFAB5A55120
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M04_L00:
       mov       rcx,7FFAB5A55124
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFAB5A55120
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFAB59CCB40]
; Total bytes of code 87
```
```assembly
; System.Threading.Tasks.Task.GetAwaiter()
       mov       rax,rcx
       ret
; Total bytes of code 4
```
```assembly
; System.Runtime.CompilerServices.TaskAwaiter.GetResult()
       mov       rcx,[rcx]
       mov       edx,[rcx+34]
       and       edx,11000000
       cmp       edx,1000000
       jne       short M06_L00
       ret
M06_L00:
       xor       edx,edx
       jmp       qword ptr [7FFAB59CC9D8]
; Total bytes of code 29
```

## .NET 10.0.16 (10.0.16, 10.0.1626.57010), X64 RyuJIT x86-64-v3 (Job: Job-JZFTPE(EvaluateOverhead=True, Runtime=.NET 10.0, Server=True, InvocationCount=1, UnrollFactor=1))

```assembly
; DotNetTips.Spargine.Extensions.BenchmarkTests.HttpRequestExtensionsBenchmark.GetRawBodyStringAsync()
       push      rbp
       sub       rsp,50
       lea       rbp,[rsp+50]
       xor       eax,eax
       mov       [rbp-28],rax
       vxorps    xmm4,xmm4,xmm4
       vmovdqu   ymmword ptr [rbp-20],ymm4
       mov       [rbp+10],rcx
       call      qword ptr [7FFAB581FF90]; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Create()
       mov       [rbp-18],rax
       mov       rax,[rbp+10]
       mov       [rbp-28],rax
       mov       dword ptr [rbp-20],0FFFFFFFF
       lea       rdx,[rbp-28]
       lea       rcx,[rbp-18]
       call      qword ptr [7FFAB581FF78]; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start[[DotNetTips.Spargine.Extensions.BenchmarkTests.HttpRequestExtensionsBenchmark+<GetRawBodyStringAsync>d__5, DotNetTips.Spargine.Extensions.BenchmarkTests]](<GetRawBodyStringAsync>d__5 ByRef)
       lea       rcx,[rbp-18]
       call      qword ptr [7FFAB581FFA8]; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.get_Task()
       nop
       add       rsp,50
       pop       rbp
       ret
; Total bytes of code 85
```
```assembly
; BenchmarkDotNet.Helpers.AwaitHelper.GetResult(System.Threading.Tasks.Task)
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-8],rax
       mov       [rbp+10],rcx
       mov       rcx,[rbp+10]
       cmp       [rcx],ecx
       call      qword ptr [7FFAB581C738]; System.Threading.Tasks.Task.GetAwaiter()
       mov       [rbp-8],rax
       lea       rcx,[rbp-8]
       call      qword ptr [7FFAB581C750]; System.Runtime.CompilerServices.TaskAwaiter.GetResult()
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 53
```
```assembly
; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Create()
       xor       eax,eax
       ret
; Total bytes of code 3
```
```assembly
; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start[[DotNetTips.Spargine.Extensions.BenchmarkTests.HttpRequestExtensionsBenchmark+<GetRawBodyStringAsync>d__5, DotNetTips.Spargine.Extensions.BenchmarkTests]](<GetRawBodyStringAsync>d__5 ByRef)
       push      rbp
       sub       rsp,20
       lea       rbp,[rsp+20]
       mov       [rbp+10],rcx
       mov       [rbp+18],rdx
       mov       rcx,[rbp+18]
       call      qword ptr [7FFAB581FFC0]; System.Runtime.CompilerServices.AsyncMethodBuilderCore.Start[[DotNetTips.Spargine.Extensions.BenchmarkTests.HttpRequestExtensionsBenchmark+<GetRawBodyStringAsync>d__5, DotNetTips.Spargine.Extensions.BenchmarkTests]](<GetRawBodyStringAsync>d__5 ByRef)
       nop
       add       rsp,20
       pop       rbp
       ret
; Total bytes of code 35
```
```assembly
; System.Runtime.CompilerServices.AsyncTaskMethodBuilder.get_Task()
       push      rsi
       push      rbx
       sub       rsp,28
       mov       rbx,rcx
       mov       rsi,[rbx]
       test      rsi,rsi
       je        short M04_L00
       mov       rcx,7FFAB5A85B38
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,rsi
       add       rsp,28
       pop       rbx
       pop       rsi
       ret
M04_L00:
       mov       rcx,7FFAB5A85B3C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,7FFAB5A85B38
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rcx,rbx
       add       rsp,28
       pop       rbx
       pop       rsi
       jmp       qword ptr [7FFAB595DB90]
; Total bytes of code 87
```
```assembly
; System.Threading.Tasks.Task.GetAwaiter()
       mov       rax,rcx
       ret
; Total bytes of code 4
```
```assembly
; System.Runtime.CompilerServices.TaskAwaiter.GetResult()
       mov       rcx,[rcx]
       mov       edx,[rcx+34]
       and       edx,11000000
       cmp       edx,1000000
       jne       short M06_L00
       ret
M06_L00:
       xor       edx,edx
       jmp       qword ptr [7FFAB595D2D8]
; Total bytes of code 29
```

