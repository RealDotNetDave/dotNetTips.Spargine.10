# DotNetTips.Spargine.10.Extensions - 2026.10.11.24

## DotNetTips.Spargine.Extensions.ArrayExtensions

### T[] AddFirst(T[] array, T& item)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AddFirst
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### T[] AddIf(T[] array, T& item, System.Boolean condition)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AddIf
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### T[] AddLast(T[] array, T& item)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AddLast
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean AreEqual(T[] array, T[]& arrayToCheck)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AreEqual
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.ReadOnlySpan<T> AsReadOnlySpan(T[] array)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AsReadOnlySpan
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String BytesToString(System.Byte[] array)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** BytesToString
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### T[] FastClone(T[] array)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastClone
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Byte[] FastConvertToBytes(T[] array)

* **Status:** New
* **Optimization Status:** Optimize
* **BenchMarkStatus:** Benchmark
* **Unit Test Status:** None
* **Description:** FastConvertToBytes
* **Modified On:** 1/1/0001

### System.Byte[] FastHashData(System.Byte[] array)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastHashData
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int64 FastLongCount(T[] array)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastLongCount
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void FastProcessor(T[] array, System.Action<T> action)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastProcessor
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### T[] FastSelectItems(T[] array, System.Int32 startIndex, System.Int32 count)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastSelectItems
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Memory<T> FastSliceToMemory(T[] array, System.Int32 start, System.Int32 length)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastSliceToMemory
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.ReadOnlyMemory<T> FastSliceToReadOnlyMemory(T[] array, System.Int32 start, System.Int32 length)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastSliceToReadOnlyMemory
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.ReadOnlySpan<T> FastSliceToReadOnlySpan(T[] array, System.Int32 start, System.Int32 length)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastSliceToReadOnlySpan
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Span<T> FastSliceToSpan(T[] array, System.Int32 start, System.Int32 length)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastSliceToSpan
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int32 GenerateHashCode(T[] array)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateHashCode
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int32 IndexOf(T[] array, T item)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IndexOf
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty(T[] array)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty(T[] array, Func`2& actionFunction)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty(T[] array, System.Int32 count)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int32 LastIndexOf(T[] array, T item)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** LastIndexOf
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void PerformAction(T[] array, System.Action<T> action)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** PerformAction
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### T[] RemoveFirst(T[] array)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** RemoveFirst
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### T[] RemoveLast(T[] array)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** RemoveLast
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### T[] ToDistinct(T[] array, System.Collections.Generic.IEqualityComparer<T> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToDistinct
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Frozen.FrozenSet<T> ToFrozenSet(T[] array, System.Collections.Generic.IEqualityComparer<T> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToFrozenSet
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### T[] Upsert(T[] array, T& item)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Upsert
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.ArrayExtensions.<G>$51ABFD8B8D8A5142371F514AE52D9AA9<$T0>

### $T0[] AddFirst($T0& item)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AddFirst
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### $T0[] AddIf($T0& item, System.Boolean condition)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AddIf
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### $T0[] AddLast($T0& item)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AddLast
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean AreEqual($T0[]& arrayToCheck)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AreEqual
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.ReadOnlySpan<$T0> AsReadOnlySpan()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AsReadOnlySpan
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### $T0[] FastClone()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastClone
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int64 FastLongCount()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastLongCount
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void FastProcessor(System.Action<$T0> action)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastProcessor
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### $T0[] FastSelectItems(System.Int32 startIndex, System.Int32 count)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastSelectItems
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Memory<$T0> FastSliceToMemory(System.Int32 start, System.Int32 length)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastSliceToMemory
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.ReadOnlyMemory<$T0> FastSliceToReadOnlyMemory(System.Int32 start, System.Int32 length)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastSliceToReadOnlyMemory
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.ReadOnlySpan<$T0> FastSliceToReadOnlySpan(System.Int32 start, System.Int32 length)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastSliceToReadOnlySpan
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Span<$T0> FastSliceToSpan(System.Int32 start, System.Int32 length)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastSliceToSpan
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int32 GenerateHashCode()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateHashCode
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int32 IndexOf($T0 item)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IndexOf
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty(Func`2& actionFunction)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty(System.Int32 count)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int32 LastIndexOf($T0 item)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** LastIndexOf
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void PerformAction(System.Action<$T0> action)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** PerformAction
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### $T0[] RemoveFirst()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** RemoveFirst
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### $T0[] RemoveLast()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** RemoveLast
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### $T0[] ToDistinct(System.Collections.Generic.IEqualityComparer<$T0> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToDistinct
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Frozen.FrozenSet<$T0> ToFrozenSet(System.Collections.Generic.IEqualityComparer<$T0> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToFrozenSet
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### $T0[] Upsert($T0& item)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Upsert
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.ArrayExtensions.<G>$78B8F6DC30834CBDCE6521323ABE99B5<$T0>

### System.Byte[] FastConvertToBytes()

* **Status:** New
* **Optimization Status:** Optimize
* **BenchMarkStatus:** Benchmark
* **Unit Test Status:** None
* **Description:** FastConvertToBytes
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.ArrayExtensions.<G>$CFF5569F447ACD79F0E183612A282817

### System.String BytesToString()

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** BytesToString
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Byte[] FastHashData()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastHashData
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.AssemblyExtensions

### System.Collections.ObjectModel.ReadOnlyCollection<System.Type> GetAllInterfaces(System.Reflection.Assembly assembly)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetAllInterfaces
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.Type> GetAllTypes(System.Reflection.Assembly assembly)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetAllTypes
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<T> GetInstances(System.Reflection.Assembly assembly)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetInstances
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.Type> GetTypes(System.Reflection.Assembly assembly, System.Type type)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetTypes
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.AssemblyExtensions.<G>$9EA1809196CC07098857FF38CF65557B

### System.Collections.ObjectModel.ReadOnlyCollection<System.Type> GetAllInterfaces()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetAllInterfaces
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.Type> GetAllTypes()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetAllTypes
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<T> GetInstances()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetInstances
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.Type> GetTypes(System.Type type)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetTypes
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.BooleanExtensions

### System.String ToLowerCase(System.Boolean value)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** None
* **Author:** David McCarter
* **Description:** Original Code from: https://github.com/dotnet/BenchmarkDotNet.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.CharacterExtensions

### System.Int32 GetDigitValue(System.Char character)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetDigitValue
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Char ToAsciiLower(System.Char character)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToAsciiLower
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Char ToAsciiUpper(System.Char character)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToAsciiUpper
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.CharacterExtensions.<G>$617F055EF883302AD66AFAF0ACA83DC6

### System.Int32 GetDigitValue()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetDigitValue
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsAsciiControl { get; set; }

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsAsciiControl
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsAsciiPunctuation { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsAsciiPunctuation
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsAsciiUpper { get; set; }

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsAsciiUpper
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsAsciiWhitespace { get; set; }

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsAsciiWhitespace
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsHexDigit { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsHexDigit
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNewLine { get; set; }

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNewLine
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsUnicodeDigit { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsUnicodeDigit
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Char ToAsciiLower()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToAsciiLower
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Char ToAsciiUpper()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToAsciiUpper
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.CollectionExtensions

### System.Void AddIf(System.Collections.Generic.ICollection<T> collection, T& item, System.Boolean condition)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AddIf
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean AddIfNotExists(System.Collections.Generic.ICollection<T> collection, T item, System.Collections.Generic.IEqualityComparer<T> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AddIfNotExists
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean AddRange(System.Collections.Generic.ICollection<T> collection, System.Collections.Generic.IEnumerable<T> items, System.Boolean ensureUnique, System.Collections.Generic.IEqualityComparer<T> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AddRange
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int32 AddRangeIfNotExists(System.Collections.Generic.ICollection<T> collection, System.Collections.Generic.IEnumerable<T> items)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AddRangeIfNotExists
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.ReadOnlySpan<T> AsReadOnlySpan(System.Collections.Generic.ICollection<T> collection)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AsReadOnlySpan
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Span<T> AsSpan(System.Collections.Generic.ICollection<T> collection)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AsSpan
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int32 RemoveWhere(System.Collections.Generic.ICollection<T> collection, System.Predicate<T> match)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** RemoveWhere
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Frozen.FrozenSet<T> ToFrozenSet(System.Collections.Generic.ICollection<T> collection, System.Collections.Generic.IEqualityComparer<T> comparer)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToFrozenSet
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean TryGetFirst(System.Collections.Generic.IEnumerable<T> source, T& first)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** TryGetFirst
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void Upsert(System.Collections.Generic.ICollection<T> collection, T item)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Upsert
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void Upsert(System.Collections.Generic.ICollection<T> collection, T item)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Upsert
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.CollectionExtensions.<G>$847CB318C385471B1F4E7BD0A197DBCA<$T0>

### System.Void AddIf($T0& item, System.Boolean condition)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AddIf
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean AddIfNotExists($T0 item, System.Collections.Generic.IEqualityComparer<$T0> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AddIfNotExists
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean AddRange(System.Collections.Generic.IEnumerable<$T0> items, System.Boolean ensureUnique, System.Collections.Generic.IEqualityComparer<$T0> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AddRange
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int32 AddRangeIfNotExists(System.Collections.Generic.IEnumerable<$T0> items)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AddRangeIfNotExists
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.ReadOnlySpan<$T0> AsReadOnlySpan()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AsReadOnlySpan
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Span<$T0> AsSpan()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AsSpan
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int32 RemoveWhere(System.Predicate<$T0> match)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** RemoveWhere
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Frozen.FrozenSet<$T0> ToFrozenSet(System.Collections.Generic.IEqualityComparer<$T0> comparer)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToFrozenSet
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void Upsert($T0 item)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Upsert
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.CollectionExtensions.<G>$E09FCB5EB13C1AE2FC524F6744DE5322<$T0>

### System.Boolean TryGetFirst($T0& first)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** TryGetFirst
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.ColorExtensions

### System.Drawing.Color Average(System.Collections.Generic.IEnumerable<System.Drawing.Color> colors)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Average
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.CompositeFormatCache

### System.Text.CompositeFormat GetOrAdd(System.String format)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** GetOrAdd
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.ConcurrentBagExtensions

### System.Void AddRange(System.Collections.Concurrent.ConcurrentBag<T> bag, IEnumerable`1& items)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AddRange
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Concurrent.ConcurrentBag<T> RemoveRange(System.Collections.Concurrent.ConcurrentBag<T> bag, System.Collections.Generic.IEnumerable<T> items, System.Collections.Generic.IEqualityComparer<T> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** RemoveRange
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.List<T> ToList(System.Collections.Concurrent.ConcurrentBag<T> bag)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToList
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.ConcurrentBagExtensions.<G>$1D90C0F02B06BBD557137A5910AAF907<$T0>

### System.Void AddRange(IEnumerable`1& items)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AddRange
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Concurrent.ConcurrentBag<$T0> RemoveRange(System.Collections.Generic.IEnumerable<$T0> items, System.Collections.Generic.IEqualityComparer<$T0> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** RemoveRange
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.List<$T0> ToList()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToList
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.DataContextExtensions

### System.Threading.Tasks.Task<System.Int32> DeleteCollectionAsync(LinqToDB.DataContext context, System.Collections.Generic.IEnumerable<T> entities, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** DeleteCollectionAsync
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task ExecuteInTransactionAsync(LinqToDB.DataContext context, System.Func<LinqToDB.DataContext, System.Threading.CancellationToken, System.Threading.Tasks.Task> action, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** ExecuteInTransactionAsync
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.Int32> GetRecordCountAsync(LinqToDB.DataContext context, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** GetRecordCountAsync
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.Int32> GetRecordCountAsync(LinqToDB.DataContext context, System.Linq.Expressions.Expression<System.Func<T, System.Boolean>> predicate, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** GetRecordCountAsync
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.Tuple<T, T>> GetTrackedObjects(LinqToDB.DataContext context)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Check Performance
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetTrackedObjects
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.Boolean> HasRecordsAsync(LinqToDB.DataContext context, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** HasRecordsAsync
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.Boolean> HasRecordsAsync(LinqToDB.DataContext context, System.Linq.Expressions.Expression<System.Func<T, System.Boolean>> predicate, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** HasRecordsAsync
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.Int32> InsertCollectionAsync(LinqToDB.DataContext context, System.Collections.Generic.IEnumerable<T> entities, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** InsertCollectionAsync
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.Int32> UpsertCollectionAsync(LinqToDB.DataContext context, System.Collections.Generic.IEnumerable<T> entities, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** UpsertCollectionAsync
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.DataReaderExtensions

### System.Collections.ObjectModel.ReadOnlyCollection<System.String> ToCsv(System.Data.IDataReader dataReader, System.Boolean includeHeaderAsFirstRow, System.Char delimiter)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToCsv
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.DataTableExtensions

### System.Boolean HasRows(System.Data.DataTable table)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** HasRows
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsDBNull(System.Object value)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsDBNull
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.DateTimeExtensions

### System.DateTime Clamp(System.DateTime& value, System.DateTime& minimum, System.DateTime& maximum)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** Clamp
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.DateTime EndOfDay(System.DateTime& value)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** EndOfDay
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.DateTimeOffset EndOfDay(System.DateTimeOffset& value)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** EndOfDay
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.DateTime FromMilliEpochTime(System.Int64& epochTime)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FromMilliEpochTime
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.DateTimeOffset GetLastDayOfWeek(System.DateTimeOffset& input, System.DayOfWeek dayOfWeek)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** From .NET Core source.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.DateTimeOffset GetNextDayOfWeek(System.DateTimeOffset& input, System.DayOfWeek dayOfWeek)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** From .NET Core source.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int32 GetWeekOfTheYear(System.DateOnly& input)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetWeekOfTheYear
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int32 GetWeekOfTheYear(System.DateTime& input)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetWeekOfTheYear
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int32 GetWeeksInTheYear(System.Int32& input)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetWeeksInTheYear
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int32 GetYear(System.DateTime& input)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetYear
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int32 GetYear(System.DateOnly& input)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetYear
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.DateTime GetYearEnd(System.Int32& input)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetYearEnd
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.DateTime GetYearStart(System.Int32& input)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetYearStart
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean Intersects(System.DateTime& startDate, System.DateTime& endDate, System.DateTime& intersectingStartDate, System.DateTime& intersectingEndDate)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Intersects
* **Modified On:** 1/1/0001

### System.Boolean Intersects(System.DateTimeOffset& startDate, System.DateTimeOffset& endDate, System.DateTimeOffset& intersectingStartDate, System.DateTimeOffset& intersectingEndDate)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** From .NET Core source.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsInRange(System.DateTime& value, System.DateTime& beginningTime, System.DateTime& endTime)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsInRange
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsInRange(System.TimeSpan& value, System.TimeSpan& beginningTime, System.TimeSpan& endTime)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsInRange
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsInRange(System.DateTimeOffset& value, System.DateTimeOffset& beginningTime, System.DateTimeOffset& endTime)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsInRange
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsInRangeThrowsException(System.DateTime& value, System.DateTime& beginningTime, System.DateTime& endTime, System.String paramName)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsInRangeThrowsException
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsInRangeThrowsException(System.TimeSpan& value, System.TimeSpan& beginningTime, System.TimeSpan& endTime, System.String paramName)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsInRangeThrowsException
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsInRangeThrowsException(System.DateTimeOffset& value, System.DateTimeOffset& beginningTime, System.DateTimeOffset& endTime, System.String paramName)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsInRangeThrowsException
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.DateTime LocalTimeFromUtc(System.DateTime& date, System.Int32 timezoneFromUtc)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** LocalTimeFromUtc
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.DateTime Max(System.DateTime& date, System.DateTime& compareTo)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Max
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.DateTimeOffset Max(System.DateTimeOffset& date, System.DateTimeOffset& compareTo)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Max
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.DateTime RoundToNearestMultiple(System.DateTime& value, System.TimeSpan& multiple)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** RoundToNearestMultiple
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.DateTime StartOfDay(System.DateTime& value)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** StartOfDay
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.DateTimeOffset StartOfDay(System.DateTimeOffset& value)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** StartOfDay
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.TimeSpan TimeUntilNextHour(System.DateTime& dateTime)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** GitHub Copilot
* **Description:** TimeUntilNextHour
* **Modified By:** GitHub Copilot
* **Modified On:** 1/1/0001

### System.TimeSpan TimeUntilNextHour(System.DateTimeOffset& dateTime)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** GitHub Copilot
* **Description:** TimeUntilNextHour
* **Modified By:** GitHub Copilot
* **Modified On:** 1/1/0001

### System.TimeSpan TimeUntilNextMinute(System.DateTime& dateTime)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** GitHub Copilot
* **Description:** TimeUntilNextMinute
* **Modified By:** GitHub Copilot
* **Modified On:** 1/1/0001

### System.TimeSpan TimeUntilNextMinute(System.DateTimeOffset& dateTime)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** GitHub Copilot
* **Description:** TimeUntilNextMinute
* **Modified By:** GitHub Copilot
* **Modified On:** 1/1/0001

### System.DateOnly ToDateOnly(System.DateTime& value)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToDateOnly
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String ToFormattedString(System.DateTime& input, DotNetTips.Spargine.Core.DateTimeFormat format)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToFormattedString
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String ToFormattedString(System.DateTimeOffset input, DotNetTips.Spargine.Core.DateTimeFormat format)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToFormattedString
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String ToFriendlyDateString(System.DateTime& input)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToFriendlyDateString
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String ToFriendlyDateString(System.DateTimeOffset& input)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** From .NET Core source.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int64 ToMilliEpochTime(System.DateTime& date)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToMilliEpochTime
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.TimeOnly ToTimeOnly(System.DateTime& value)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToTimeOnly
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean TryParseInvariant(System.ReadOnlySpan<System.Char> input, System.DateTime& value)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** TryParseInvariant
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.DbContextExtensions

### System.Threading.Tasks.Task<System.Int32> AddAndSaveAsync(Microsoft.EntityFrameworkCore.DbContext context, System.Collections.Generic.IEnumerable<T> entities, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** AddAndSaveAsync
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.Int32> DeleteAndSaveAsync(Microsoft.EntityFrameworkCore.DbContext context, System.Collections.Generic.IEnumerable<T> entities, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** DeleteAndSaveAsync
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task ExecuteInTransactionAsync(Microsoft.EntityFrameworkCore.DbContext context, System.Func<Microsoft.EntityFrameworkCore.DbContext, System.Threading.CancellationToken, System.Threading.Tasks.Task> action, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** ExecuteInTransactionAsync
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<T> GetChangedEntities(Microsoft.EntityFrameworkCore.DbContext context, Microsoft.EntityFrameworkCore.EntityState state)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** GetChangedEntities
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.Int32> GetRecordCountAsync(Microsoft.EntityFrameworkCore.DbContext context, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** GetRecordCountAsync
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.Int32> GetRecordCountAsync(Microsoft.EntityFrameworkCore.DbContext context, System.Linq.Expressions.Expression<System.Func<T, System.Boolean>> predicate, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** GetRecordCountAsync
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Boolean HasChanges(Microsoft.EntityFrameworkCore.DbContext context)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** HasChanges
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.Boolean> HasRecordsAsync(Microsoft.EntityFrameworkCore.DbContext context, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** HasRecordsAsync
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.Boolean> HasRecordsAsync(Microsoft.EntityFrameworkCore.DbContext context, System.Linq.Expressions.Expression<System.Func<T, System.Boolean>> predicate, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** HasRecordsAsync
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.DictionaryExtensions

### System.Boolean AddIfNotExists(System.Collections.Generic.IDictionary<TKey, TValue> collection, TKey key, TValue& value)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** From .NET Core source.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean AddRange(System.Collections.Generic.IDictionary<TKey, TValue> collection, System.Collections.Generic.IEnumerable<T> items, System.Func<T, TKey> keyFunction, System.Func<T, TValue> valueFunction)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AddRange
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void DisposeCollection(System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<System.Object, System.IDisposable>> collection)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** DisposeCollection
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### TValue GetOrAdd(System.Collections.Generic.IDictionary<TKey, TValue> collection, TKey key, TValue value)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetOrAdd
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### TValue GetOrAdd(System.Collections.Generic.IDictionary<TKey, TValue> collection, TKey key, System.Func<TKey, TValue> valueFactory)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Check Performance
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** GetOrAdd
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty(System.Collections.Generic.IDictionary<TKey, TValue> collection, System.Func<System.Collections.Generic.KeyValuePair<TKey, TValue>, System.Boolean> actionPredicate)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Concurrent.ConcurrentDictionary<TKey, TValue> ToConcurrentDictionary(System.Collections.Generic.IDictionary<TKey, TValue> collection, System.Collections.Generic.IEqualityComparer<TKey> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToConcurrentDictionary
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String ToDelimitedString(System.Collections.Generic.IDictionary<TKey, TValue> collection, System.Char delimiter)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToDelimitedString
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Frozen.FrozenDictionary<TKey, TValue> ToFrozen(System.Collections.Generic.IDictionary<TKey, TValue> list, System.Collections.Generic.IEqualityComparer<TKey> comparer)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToFrozen
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Frozen.FrozenDictionary<TKey, TValue> ToFrozenDictionary(System.Collections.Generic.IDictionary<TKey, TValue> list)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToFrozenDictionary
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Immutable.ImmutableDictionary<TKey, TValue> ToImmutable(System.Collections.Generic.IDictionary<TKey, TValue> collection, System.Collections.Generic.IEqualityComparer<TKey> keyComparer)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToImmutable
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Immutable.ImmutableDictionary<TKey, TValue> ToImmutableDictionary(System.Collections.Generic.IDictionary<TKey, TValue> collection)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToImmutableDictionary
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Immutable.ImmutableSortedDictionary<TKey, TValue> ToImmutableSorted(System.Collections.Generic.IDictionary<TKey, TValue> collection, System.Collections.Generic.IComparer<TKey> keyComparer)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToImmutableSorted
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Immutable.ImmutableSortedDictionary<TKey, TValue> ToImmutableSortedDictionary(System.Collections.Generic.IDictionary<TKey, TValue> collection)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToImmutableSortedDictionary
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Func<TKey, TValue> ToLookupWithDefault(System.Collections.Generic.IDictionary<TKey, TValue> collection, TValue defaultValue)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Original code by Simon Painter.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyDictionary<TKey, TValue> ToReadOnly(System.Collections.Generic.IDictionary<TKey, TValue> dictionary)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToReadOnly
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyDictionary<TKey, TValue> ToReadOnlyCollection(System.Collections.Generic.IDictionary<TKey, TValue> dictionary)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToReadOnlyCollection
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyDictionary<TKey, TValue> ToReadOnlyDictionary(System.Collections.Generic.IDictionary<TKey, TValue> collection)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToReadOnlyDictionary
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.SortedDictionary<TKey, TValue> ToSorted(System.Collections.Generic.IDictionary<TKey, TValue> collection)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToSorted
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.SortedDictionary<TKey, TValue> ToSorted(System.Collections.Generic.IDictionary<TKey, TValue> collection, System.Collections.Generic.IComparer<TKey> comparer)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** ToSorted
* **Modified On:** 1/1/0001

### System.Collections.Generic.SortedDictionary<TKey, TValue> ToSortedDictionary(System.Collections.Generic.IDictionary<TKey, TValue> collection)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToSortedDictionary
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.SortedDictionary<TKey, TValue> ToSortedDictionary(System.Collections.Generic.IDictionary<TKey, TValue> collection, System.Collections.Generic.IComparer<TKey> comparer)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** ToSortedDictionary
* **Modified On:** 1/1/0001

### TValue TryGetValue(System.Collections.Generic.IDictionary<TKey, TValue> collection, TKey key, System.Func<TKey, TValue> valueFunction)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Original code by Simon Painter.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### TValue TryGetValueOrDefault(System.Collections.Generic.IDictionary<TKey, TValue> collection, TKey key, TValue defaultValue)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** TryGetValueOrDefault
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Boolean TryRemoveAndReturn(System.Collections.Generic.IDictionary<TKey, TValue> collection, TKey key, TValue& value)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** TryRemoveAndReturn
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Void Upsert(System.Collections.Generic.IDictionary<TKey, TValue> collection, TValue& item)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Upsert
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void Upsert(System.Collections.Generic.IDictionary<TKey, TValue> collection, TKey key, TValue& item)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Upsert
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.DirectoryInfoExtensions

### System.IO.FileInfo CreateTempFileThenMove(System.IO.DirectoryInfo directory, System.String destinationFileName, System.String content, System.Text.Encoding encoding)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** CreateTempFileThenMove
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Int64 GetSize(System.IO.DirectoryInfo path, System.String searchPattern, System.IO.SearchOption searchOption)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetSize
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String ReadAllTextSafe(System.IO.DirectoryInfo directory, System.String fileName, System.String fallback, System.Text.Encoding encoding)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** ReadAllTextSafe
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.IO.FileInfo WriteAllTextAtomic(System.IO.DirectoryInfo directory, System.String fileName, System.String content, System.Text.Encoding encoding)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** WriteAllTextAtomic
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.EfCoreModelBuilderExtensions

### Microsoft.EntityFrameworkCore.ModelBuilder RegisterEnumAsStringConverters(Microsoft.EntityFrameworkCore.ModelBuilder modelBuilder)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** RegisterEnumAsStringConverters
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### Microsoft.EntityFrameworkCore.ModelBuilder RegisterGuidAsStringConverters(Microsoft.EntityFrameworkCore.ModelBuilder modelBuilder)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** RegisterGuidAsStringConverters
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.EnumerableExtensions

### System.Collections.Generic.IEnumerable<T> AddDistinct(System.Collections.Generic.IEnumerable<T> collection, System.Collections.Generic.IEnumerable<T> items)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AddDistinct
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<T> AddFirst(System.Collections.Generic.IEnumerable<T> collection, T item)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AddFirst
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<T> AddIf(System.Collections.Generic.IEnumerable<T> collection, T item, System.Boolean condition)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AddIf
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<T> AddLast(System.Collections.Generic.IEnumerable<T> collection, T item)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AddLast
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean ContainsAny(System.Collections.Generic.IEnumerable<T> collection, System.Collections.ObjectModel.ReadOnlyCollection<T> items)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ContainsAny
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.Int32> CountAsync(System.Collections.Generic.IEnumerable<T> collection, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** CountAsync
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean FastAny(System.Collections.Generic.IEnumerable<T> collection, System.Func<T, System.Boolean> accumulatorPredicate)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastAny
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean FastContains(System.Collections.Generic.IEnumerable<T> list, T searchItem, System.Collections.Generic.IComparer<T> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastContains
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<T> FastDistinct(System.Collections.Generic.IEnumerable<T> collection, System.Collections.Generic.IEqualityComparer<T> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastDistinct
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int64 FastLongCount(System.Collections.Generic.IEnumerable<T> collection)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastLongCount
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int64 FastLongCount(System.Collections.Generic.IEnumerable<T> collection, System.Func<T, System.Boolean> accumulatorPredicate)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastLongCount
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void FastProcessor(System.Collections.Generic.IEnumerable<T> collection, System.Action<T> action)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastProcessor
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<T> FastProcessor(System.Collections.Generic.IEnumerable<T> collection, System.Func<T, T> action)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastProcessor
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<T> FastShuffle(System.Collections.Generic.IEnumerable<T> collection, System.Int32 count)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastShuffle
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<T> FastShuffle(System.Collections.Generic.IEnumerable<T> collection)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastShuffle
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### T FirstOrDefault(System.Collections.Generic.IEnumerable<T> collection, T alternate)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FirstOrDefault
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### T FirstOrDefault(System.Collections.Generic.IEnumerable<T> collection, System.Func<T, System.Boolean> accumulatorPredicate, T alternate)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FirstOrDefault
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### T FirstOrNull(System.Collections.Generic.IEnumerable<T> collection, System.Func<T, System.Boolean> accumulatorPredicate)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FirstOrNull
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean HasDuplicates(System.Collections.Generic.IEnumerable<T> collection, System.Collections.Generic.IEqualityComparer<T> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** HasDuplicates
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int32 IndexOf(System.Collections.Generic.IEnumerable<T> collection, T item, System.Collections.Generic.IEqualityComparer<T> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IndexOf
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int32 IndexOf(System.Collections.Generic.IEnumerable<T> collection, System.Func<T, System.Boolean> accumulatorPredicate)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** Original code by Simon Painter.
* **Modified On:** 1/1/0001

### System.Boolean IsEmpty(System.Collections.Generic.IEnumerable<T> collection)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty(System.Collections.Generic.IEnumerable<T> collection, System.Int32& count)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty(System.Collections.Generic.IEnumerable<T> collection)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNullOrEmpty(System.Collections.Generic.IEnumerable<T> collection)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNullOrEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String Join(System.Collections.Generic.IEnumerable<T> collection, System.String separator)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Join
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<T> OrderBy(System.Collections.Generic.IEnumerable<T> collection, System.String sortExpression)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** OrderBy
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<T> OrderByOrdinal(System.Collections.Generic.IEnumerable<T> collection, System.Func<T, System.String> accumulatorFunction)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** OrderByOrdinal
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IAsyncEnumerable<System.Collections.Generic.List<T>> PageAsync(System.Collections.Generic.IAsyncEnumerable<T> collection, System.Int32 pageSize, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** PageAsync
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<System.Collections.Generic.IEnumerable<T>> Partition(System.Collections.Generic.IEnumerable<T> collection, System.Int32 pageCount)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Partition
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### T PickRandom(System.Collections.Generic.IEnumerable<T> collection)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** PickRandom
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<T> RemoveDuplicates(System.Collections.Generic.IEnumerable<T> collection)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** RemoveDuplicates
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<T> RemoveNulls(System.Collections.Generic.IEnumerable<T> collection)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** RemoveNulls
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<T> ReplaceIf(System.Collections.Generic.IEnumerable<T> collection, System.Func<T, System.Int32, System.Boolean> accumulatorPredicate, T replacement)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** Original code by Simon Painter.
* **Modified On:** 1/1/0001

### System.Boolean StartsWith(System.Collections.Generic.IEnumerable<T> collection, IEnumerable`1& second)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** StartsWith
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean StructuralSequenceEqual(System.Collections.Generic.IEnumerable<T> collection, System.Collections.Generic.IEnumerable<T> second)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** StructuralSequenceEqual
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Concurrent.BlockingCollection<T> ToBlockingCollection(System.Collections.Generic.IEnumerable<T> collection)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToBlockingCollection
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.Collection<T> ToCollection(System.Collections.Generic.IEnumerable<T> collection)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToCollection
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String ToDelimitedString(System.Collections.Generic.IEnumerable<T> collection, System.Char delimiter)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToDelimitedString
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Frozen.FrozenSet<T> ToFrozenSet(System.Collections.Generic.IEnumerable<T> collection, System.Collections.Generic.IEqualityComparer<T> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToFrozenSet
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Immutable.ImmutableArray<T> ToImmutableArray(System.Collections.Generic.IEnumerable<T> collection)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToImmutableArray
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.LinkedList<T> ToLinkedList(System.Collections.Generic.IEnumerable<T> collection)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToLinkedList
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.Collections.Generic.List<T>> ToListAsync(System.Collections.Generic.IEnumerable<T> collection, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToListAsync
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<T> ToReadOnlyCollection(System.Collections.Generic.IEnumerable<T> collection)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToReadOnlyCollection
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.Collection<T> ToUniqueCollection(System.Collections.Generic.IEnumerable<T> collection, System.Collections.Generic.IEqualityComparer<T> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToUniqueCollection
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<T> Upsert(System.Collections.Generic.IEnumerable<T> collection, T item, System.Collections.Generic.IEqualityComparer<T> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Upsert
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.EnumerableExtensions.<G>$80073E1EF8BFBE3894A8F13DEEA08DF4<$T0>

### System.Collections.Generic.IAsyncEnumerable<System.Collections.Generic.List<$T0>> PageAsync(System.Int32 pageSize, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** PageAsync
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.EnumerableExtensions.<G>$9F2EA1267A6B318485A46F259A84D27C<$T0>

### System.Boolean FastContains($T0 searchItem, System.Collections.Generic.IComparer<$T0> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastContains
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.EnumerableExtensions.<G>$E09FCB5EB13C1AE2FC524F6744DE5322<$T0>

### System.Collections.Generic.IEnumerable<$T0> AddDistinct(System.Collections.Generic.IEnumerable<$T0> items)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AddDistinct
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<$T0> AddFirst($T0 item)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AddFirst
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<$T0> AddIf($T0 item, System.Boolean condition)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AddIf
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<$T0> AddLast($T0 item)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AddLast
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean ContainsAny(System.Collections.ObjectModel.ReadOnlyCollection<$T0> items)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ContainsAny
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.Int32> CountAsync(System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** CountAsync
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean FastAny(System.Func<$T0, System.Boolean> accumulatorPredicate)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastAny
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<$T0> FastDistinct(System.Collections.Generic.IEqualityComparer<$T0> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastDistinct
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int64 FastLongCount()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastLongCount
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int64 FastLongCount(System.Func<$T0, System.Boolean> accumulatorPredicate)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastLongCount
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void FastProcessor(System.Action<$T0> action)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastProcessor
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<$T0> FastProcessor(System.Func<$T0, $T0> action)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastProcessor
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<$T0> FastShuffle(System.Int32 count)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastShuffle
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<$T0> FastShuffle()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastShuffle
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### $T0 FirstOrDefault($T0 alternate)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FirstOrDefault
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### $T0 FirstOrDefault(System.Func<$T0, System.Boolean> accumulatorPredicate, $T0 alternate)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FirstOrDefault
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### $T0 FirstOrNull(System.Func<$T0, System.Boolean> accumulatorPredicate)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FirstOrNull
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean HasDuplicates(System.Collections.Generic.IEqualityComparer<$T0> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** HasDuplicates
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int32 IndexOf($T0 item, System.Collections.Generic.IEqualityComparer<$T0> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IndexOf
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int32 IndexOf(System.Func<$T0, System.Boolean> accumulatorPredicate)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** Original code by Simon Painter.
* **Modified On:** 1/1/0001

### System.Boolean IsEmpty()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty(System.Int32& count)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNullOrEmpty()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNullOrEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String Join(System.String separator)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Join
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<$T0> OrderBy(System.String sortExpression)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** OrderBy
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<$T0> OrderByOrdinal(System.Func<$T0, System.String> accumulatorFunction)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** OrderByOrdinal
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<System.Collections.Generic.IEnumerable<$T0>> Partition(System.Int32 pageCount)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Partition
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### $T0 PickRandom()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** PickRandom
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<$T0> RemoveDuplicates()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** RemoveDuplicates
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<$T0> RemoveNulls()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** RemoveNulls
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<$T0> ReplaceIf(System.Func<$T0, System.Int32, System.Boolean> accumulatorPredicate, $T0 replacement)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** Original code by Simon Painter.
* **Modified On:** 1/1/0001

### System.Boolean StartsWith(IEnumerable`1& second)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** StartsWith
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean StructuralSequenceEqual(System.Collections.Generic.IEnumerable<$T0> second)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** StructuralSequenceEqual
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Concurrent.BlockingCollection<$T0> ToBlockingCollection()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToBlockingCollection
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.Collection<$T0> ToCollection()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToCollection
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String ToDelimitedString(System.Char delimiter)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToDelimitedString
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Frozen.FrozenSet<$T0> ToFrozenSet(System.Collections.Generic.IEqualityComparer<$T0> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToFrozenSet
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Immutable.ImmutableArray<$T0> ToImmutableArray()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToImmutableArray
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.LinkedList<$T0> ToLinkedList()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToLinkedList
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.Collections.Generic.List<$T0>> ToListAsync(System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToListAsync
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<$T0> ToReadOnlyCollection()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToReadOnlyCollection
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.Collection<$T0> ToUniqueCollection(System.Collections.Generic.IEqualityComparer<$T0> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToUniqueCollection
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<$T0> Upsert($T0 item, System.Collections.Generic.IEqualityComparer<$T0> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Upsert
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.EnumExtensions

### TAttribute GetAttribute(System.Enum input)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** GetAttribute
* **Modified On:** 1/1/0001

### System.String GetDescription(TEnum input)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** GetDescription
* **Modified On:** 1/1/0001

### System.String GetDescription(System.Enum input)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** GetDescription
* **Modified On:** 1/1/0001

### System.String GetDisplayName(System.Enum input)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** GetDisplayName
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.ValueTuple<System.String, System.Int32>> GetItems(TEnum input)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** GetItems
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.ValueTuple<System.String, System.Int32>> GetItems(System.Enum input)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** GetItems
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.Enum> GetSetFlags(System.Enum input)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** GetSetFlags
* **Modified On:** 1/1/0001

### System.Enum Next(System.Enum input)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Next
* **Modified On:** 1/1/0001

### T Parse(System.String name)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Parse
* **Modified On:** 1/1/0001

### System.Enum Previous(System.Enum input)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Previous
* **Modified On:** 1/1/0001

### System.Int32 ToInt32(System.Enum input)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** ToInt32
* **Modified On:** 1/1/0001

### System.Int64 ToInt64(System.Enum input)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** ToInt64
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.EnumExtensions.<G>$1AEBB925A470955AA56007A9C9196757<$T0>

### System.String GetDescription()

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** GetDescription
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.ValueTuple<System.String, System.Int32>> GetItems()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** GetItems
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.EnumExtensions.<G>$8E5C3F0AE356A7A1CAD4B372112D6A6D

### System.Int32 FlagCount { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** get_FlagCount
* **Modified On:** 1/1/0001

### TAttribute GetAttribute()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** GetAttribute
* **Modified On:** 1/1/0001

### System.String GetDescription()

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** GetDescription
* **Modified On:** 1/1/0001

### System.String GetDisplayName()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** GetDisplayName
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.ValueTuple<System.String, System.Int32>> GetItems()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** GetItems
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.Enum> GetSetFlags()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** GetSetFlags
* **Modified On:** 1/1/0001

### System.Enum Next()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Next
* **Modified On:** 1/1/0001

### System.Enum Previous()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Previous
* **Modified On:** 1/1/0001

### System.Int32 ToInt32()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** ToInt32
* **Modified On:** 1/1/0001

### System.Int64 ToInt64()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** ToInt64
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.FileInfoExtensions

### System.String ReadAllTextSafe(System.IO.FileInfo file, System.String fallback, System.Text.Encoding encoding)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Check Performance
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** ReadAllTextSafe
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.String> ReadAllTextSafeAsync(System.IO.FileInfo file, System.String fallback, System.Text.Encoding encoding, System.Threading.CancellationToken cancellationToken)

* **Status:** New
* **Optimization Status:** Optimize
* **BenchMarkStatus:** Benchmark
* **Unit Test Status:** None
* **Description:** ReadAllTextSafeAsync
* **Modified On:** 1/1/0001

### System.Void WriteAllTextAtomic(System.IO.FileInfo file, System.String content, System.Text.Encoding encoding)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** WriteAllTextAtomic
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task WriteAllTextAtomicAsync(System.IO.FileInfo file, System.String content, System.Text.Encoding encoding, System.Threading.CancellationToken cancellationToken)

* **Status:** New
* **Optimization Status:** None
* **BenchMarkStatus:** Benchmark
* **Unit Test Status:** None
* **Description:** WriteAllTextAtomicAsync
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.GuidExtensions

### System.String ToDigits(System.Guid input)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** ToDigits
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.HashSetExtensions

### System.Void AddIf(System.Collections.Generic.HashSet<T> collection, T item, System.Boolean condition)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AddIf
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<T> ToConcurrent(System.Collections.Generic.HashSet<T> collection)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToConcurrent
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<T> ToConcurrentHashSet(System.Collections.Generic.HashSet<T> collection)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToConcurrentHashSet
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Immutable.ImmutableHashSet<T> ToImmutable(System.Collections.Generic.HashSet<T> collection, System.Collections.Generic.IEqualityComparer<T> comparer)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToImmutable
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Immutable.ImmutableHashSet<T> ToImmutableHashSet(System.Collections.Generic.HashSet<T> collection)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToImmutableHashSet
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void Upsert(System.Collections.Generic.HashSet<T> collection, T item)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Upsert
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.HashSetExtensions.<G>$48D993973B7F81786721B9597BB507D2<$T0>

### System.Void AddIf($T0 item, System.Boolean condition)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AddIf
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<$T0> ToConcurrent()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToConcurrent
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Core.Collections.Generic.Concurrent.ConcurrentHashSet<$T0> ToConcurrentHashSet()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToConcurrentHashSet
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Immutable.ImmutableHashSet<$T0> ToImmutable(System.Collections.Generic.IEqualityComparer<$T0> comparer)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToImmutable
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Immutable.ImmutableHashSet<$T0> ToImmutableHashSet()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToImmutableHashSet
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void Upsert($T0 item)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Upsert
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.HttpClientExtensions

### System.Threading.Tasks.Task<TResponse> DeleteAndDeserializeAsync(System.Net.Http.HttpClient client, System.Uri url, System.Text.Json.JsonSerializerOptions options, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** DeleteAndDeserializeAsync
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task DownloadToStreamAsync(System.Net.Http.HttpClient client, System.Uri url, System.IO.Stream destination, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** DownloadToStreamAsync
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<T> GetAndDeserializeAsync(System.Net.Http.HttpClient client, System.Uri url, System.Text.Json.JsonSerializerOptions options, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Original code from: https://ardalis.com/keep-tests-short-and-dry-with-extensions
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<T> GetAndDeserializeFromStreamAsync(System.Net.Http.HttpClient client, System.Uri url, System.Text.Json.Serialization.Metadata.JsonTypeInfo<T> typeInfo, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** GetAndDeserializeFromStreamAsync
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<T> GetAndDeserializeFromStreamAsync(System.Net.Http.HttpClient client, System.Uri url, System.Text.Json.JsonSerializerOptions options, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** GetAndDeserializeFromStreamAsync
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.IO.Stream> GetStreamAsync(System.Net.Http.HttpClient client, System.Uri url, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** GetStreamAsync
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.Net.Http.Headers.HttpResponseHeaders> HeadersAsync(System.Net.Http.HttpClient client, System.Uri url, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** HeadersAsync
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<TResponse> PatchAndDeserializeAsync(System.Net.Http.HttpClient client, System.Uri url, TRequest request, System.Text.Json.JsonSerializerOptions options, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** PatchAndDeserializeAsync
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<TResponse> PostAndDeserializeAsync(System.Net.Http.HttpClient client, System.Uri url, TRequest request, System.Text.Json.JsonSerializerOptions options, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** PostAndDeserializeAsync
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<TResponse> PostAndDeserializeAsync(System.Net.Http.HttpClient client, System.Uri url, TRequest request, System.Text.Json.Serialization.Metadata.JsonTypeInfo<TRequest> requestTypeInfo, System.Text.Json.Serialization.Metadata.JsonTypeInfo<TResponse> responseTypeInfo, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** PostAndDeserializeAsync
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.Net.HttpStatusCode> PostAndEnsureSuccessAsync(System.Net.Http.HttpClient client, System.Uri url, TRequest request, System.Text.Json.Serialization.Metadata.JsonTypeInfo<TRequest> requestTypeInfo, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** PostAndEnsureSuccessAsync
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.Net.HttpStatusCode> PostAndEnsureSuccessAsync(System.Net.Http.HttpClient client, System.Uri url, TRequest request, System.Text.Json.JsonSerializerOptions options, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** PostAndEnsureSuccessAsync
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<TResponse> PutAndDeserializeAsync(System.Net.Http.HttpClient client, System.Uri url, TRequest request, System.Text.Json.JsonSerializerOptions options, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** PutAndDeserializeAsync
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.HttpContextExtensions

### System.Uri GetAbsoluteUri(Microsoft.AspNetCore.Http.HttpContext context)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetAbsoluteUri
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String GetBearerToken(Microsoft.AspNetCore.Http.HttpContext context)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetBearerToken
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String GetRemoteIPAddress(Microsoft.AspNetCore.Http.HttpContext context)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Original code from: https://edi.wang/post/2017/10/16/get-client-ip-aspnet-20
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String GetRequestHeaderValue(Microsoft.AspNetCore.Http.HttpContext context, System.String headerName)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetRequestHeaderValue
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String GetUserClaim(Microsoft.AspNetCore.Http.HttpContext context, System.String claimType)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetUserClaim
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsAuthenticated(Microsoft.AspNetCore.Http.HttpContext context)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsAuthenticated
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.HttpRequestExtensions

### System.String AddRequestId(System.Net.Http.Headers.HttpRequestHeaders headers)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AddRequestId
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Uri GetAbsoluteUri(Microsoft.AspNetCore.Http.HttpRequest request)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetAbsoluteUri
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String GetBearerToken(Microsoft.AspNetCore.Http.HttpRequest request)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetBearerToken
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String GetHeaderValue(Microsoft.AspNetCore.Http.HttpRequest request, System.String headerName)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetHeaderValue
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.Byte[]> GetRawBodyBytesAsync(Microsoft.AspNetCore.Http.HttpRequest request, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetRawBodyBytesAsync
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.String> GetRawBodyStringAsync(Microsoft.AspNetCore.Http.HttpRequest request, System.Text.Encoding encoding, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetRawBodyStringAsync
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean HasJsonContentType(Microsoft.AspNetCore.Http.HttpRequest request)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** HasJsonContentType
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsContentType(Microsoft.AspNetCore.Http.HttpRequest request, System.String contentType)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsContentType
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean TryGetBody(Microsoft.AspNetCore.Http.HttpRequest request, T& value)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** TryGetBody
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean TryGetBody(Microsoft.AspNetCore.Http.HttpRequest request, System.Byte[]& value)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** TryGetBody
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean TryGetBody(Microsoft.AspNetCore.Http.HttpRequest request, System.Text.Json.Serialization.Metadata.JsonTypeInfo<T> typeInfo, T& value)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** TryGetBody
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.HttpResponseHeaderExtensions

### System.String AddRequestId(System.Net.Http.Headers.HttpResponseHeaders headers)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AddRequestId
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String GetETagValue(System.Net.Http.Headers.HttpResponseHeaders headers)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetETagValue
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String GetHeaderValue(System.Net.Http.Headers.HttpResponseHeaders headers, System.String headerName)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetHeaderValue
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String GetName(System.Net.HttpResponseHeader header)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** From .NET Core source.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String GetRequestId(System.Net.Http.Headers.HttpResponseHeaders headers)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetRequestId
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean HasHeader(System.Net.Http.Headers.HttpResponseHeaders headers, System.String headerName)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** HasHeader
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean TryGetRetryAfterDelay(System.Net.Http.Headers.HttpResponseHeaders headers, System.TimeSpan& delay)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** TryGetRetryAfterDelay
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.ImmutableArrayExtensions

### System.Collections.Immutable.ImmutableArray<T> FastShuffle(System.Collections.Immutable.ImmutableArray<T> collection)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastShuffle
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty(System.Collections.Immutable.ImmutableArray<T> collection)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty(System.Collections.Immutable.ImmutableArray<T> collection, System.Func<T, System.Boolean> actionPredicate)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty(System.Collections.Immutable.ImmutableArray<T> collection, System.Int32 count)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.ImmutableArrayExtensions.<G>$B0784DA6F5DE9D376CAEFA40F4909FA5<$T0>

### System.Collections.Immutable.ImmutableArray<$T0> FastShuffle()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastShuffle
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty(System.Func<$T0, System.Boolean> actionPredicate)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty(System.Int32 count)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.LinqExtensions

### System.Linq.IQueryable<T> If(System.Linq.IQueryable<T> input, System.Boolean should, System.Func<System.Linq.IQueryable<T>, System.Linq.IQueryable<T>>[] transformsFunction)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Original code from https://github.com/exceptionnotfound/ConditionalLinqQueryEngine
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<T> If(System.Collections.Generic.IEnumerable<T> input, System.Boolean should, System.Func<System.Collections.Generic.IEnumerable<T>, System.Collections.Generic.IEnumerable<T>>[] transformsFunction)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Original code from https://github.com/exceptionnotfound/ConditionalLinqQueryEngine
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.ListExtensions

### System.Void AddFirst(System.Collections.Generic.List<T> list, T item)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** From .NET Core source.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void AddLast(System.Collections.Generic.List<T> list, T item)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** From .NET Core source.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void AddRangeIfNotExists(System.Collections.Generic.List<T> list, System.Collections.Generic.IEnumerable<T> items, System.Collections.Generic.IEqualityComparer<T> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AddRangeIfNotExists
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.ReadOnlySpan<T> AsReadOnlySpan(System.Collections.Generic.List<T> list)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AsReadOnlySpan
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Span<T> AsSpan(System.Collections.Generic.List<T> list)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AsSpan
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean ClearNulls(System.Collections.Generic.List<T> list)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ClearNulls
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int32 FastCount(System.Collections.Generic.List<T> list)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastCount
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.List<T> FastShuffle(System.Collections.Generic.List<T> list)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastShuffle
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int32 GenerateHashCode(System.Collections.Generic.List<T> list, System.Collections.Generic.IEqualityComparer<T> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** From .NET Core source.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### T IndexAtLooped(System.Collections.Generic.List<T> list, System.Int32& index)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IndexAtLooped
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsEqualTo(System.Collections.Generic.List<T> list, System.Collections.Generic.List<T> collectionToCheck, System.Collections.Generic.IEqualityComparer<T> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsEqualTo
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty(System.Collections.Generic.List<T> list)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty(System.Collections.Generic.List<T> list, System.Predicate<T> action)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty(System.Collections.Generic.List<T> list, System.Int32& count)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void PerformAction(System.Collections.Generic.List<T> list, System.Action<T> action)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** PerformAction
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean RemoveFirst(System.Collections.Generic.List<T> list, T item)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** RemoveFirst
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean RemoveLast(System.Collections.Generic.List<T> list, T item)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** RemoveLast
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.Collections.ObjectModel.ReadOnlyCollection<T>> Split(System.Collections.Generic.List<T> list, System.Int32 size)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Split
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.Collection<T> ToCollection(System.Collections.Generic.List<T> list)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToCollection
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Core.Collections.Generic.Concurrent.DistinctBlockingCollection<T> ToDistinctBlockingCollection(System.Collections.Generic.List<T> list, System.Boolean completeAdding)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToDistinctBlockingCollection
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Core.Collections.Generic.Concurrent.DistinctConcurrentBag<T> ToDistinctConcurrentBag(System.Collections.Generic.List<T> list)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToDistinctConcurrentBag
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Core.Collections.Generic.FastSortedList<T> ToFastSortedList(System.Collections.Generic.List<T> list)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToFastSortedList
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Core.Collections.Generic.FastSortedList<T> ToFastSortedList(System.Collections.Generic.List<T> list, System.Collections.Generic.IComparer<T> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** ToFastSortedList
* **Modified On:** 1/1/0001

### System.Collections.Frozen.FrozenSet<T> ToFrozenSet(System.Collections.Generic.List<T> list, System.Collections.Generic.IEqualityComparer<T> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToFrozenSet
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Immutable.ImmutableArray<T> ToImmutableArray(System.Collections.Generic.List<T> list)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToImmutableArray
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.Collections.Generic.List<T>> ToListAsync(System.Collections.Generic.List<T> list, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToListAsync
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Core.Collections.Generic.ObservableList<T> ToObservable(System.Collections.Generic.List<T> list)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToObservable
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ObservableCollection<T> ToObservableCollection(System.Collections.Generic.List<T> list)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** None
* **Author:** David McCarter
* **Description:** ToObservableCollection
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Core.Collections.Generic.ObservableList<T> ToObservableList(System.Collections.Generic.List<T> list)

* **Status:** Not Used
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToObservableList
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IReadOnlyList<T> ToReadOnly(System.Collections.Generic.List<T> list)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToReadOnly
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IReadOnlyList<T> ToReadOnlyList(System.Collections.Generic.List<T> list)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** None
* **Author:** David McCarter
* **Description:** ToReadOnlyList
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyObservableCollection<T> ToReadOnlyObservableCollection(System.Collections.Generic.List<T> list)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToReadOnlyObservableCollection
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.ListExtensions.<G>$64B67F85FE78DDA587BDEEBA2FF0A5A2<$T0>

### System.Void AddFirst($T0 item)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** From .NET Core source.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void AddLast($T0 item)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** From .NET Core source.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void AddRangeIfNotExists(System.Collections.Generic.IEnumerable<$T0> items, System.Collections.Generic.IEqualityComparer<$T0> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AddRangeIfNotExists
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.ReadOnlySpan<$T0> AsReadOnlySpan()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AsReadOnlySpan
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Span<$T0> AsSpan()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AsSpan
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean ClearNulls()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ClearNulls
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int32 FastCount()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastCount
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.List<$T0> FastShuffle()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastShuffle
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int32 GenerateHashCode(System.Collections.Generic.IEqualityComparer<$T0> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** From .NET Core source.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### $T0 IndexAtLooped(System.Int32& index)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IndexAtLooped
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsEqualTo(System.Collections.Generic.List<$T0> collectionToCheck, System.Collections.Generic.IEqualityComparer<$T0> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsEqualTo
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty(System.Predicate<$T0> action)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty(System.Int32& count)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void PerformAction(System.Action<$T0> action)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** PerformAction
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean RemoveFirst($T0 item)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** RemoveFirst
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean RemoveLast($T0 item)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** RemoveLast
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.Collections.ObjectModel.ReadOnlyCollection<$T0>> Split(System.Int32 size)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Split
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.Collection<$T0> ToCollection()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToCollection
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Core.Collections.Generic.Concurrent.DistinctBlockingCollection<$T0> ToDistinctBlockingCollection(System.Boolean completeAdding)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToDistinctBlockingCollection
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Core.Collections.Generic.Concurrent.DistinctConcurrentBag<$T0> ToDistinctConcurrentBag()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToDistinctConcurrentBag
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Core.Collections.Generic.FastSortedList<$T0> ToFastSortedList()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToFastSortedList
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Core.Collections.Generic.FastSortedList<$T0> ToFastSortedList(System.Collections.Generic.IComparer<$T0> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** ToFastSortedList
* **Modified On:** 1/1/0001

### System.Collections.Frozen.FrozenSet<$T0> ToFrozenSet(System.Collections.Generic.IEqualityComparer<$T0> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToFrozenSet
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Immutable.ImmutableArray<$T0> ToImmutableArray()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToImmutableArray
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.Collections.Generic.List<$T0>> ToListAsync(System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToListAsync
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Core.Collections.Generic.ObservableList<$T0> ToObservable()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToObservable
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ObservableCollection<$T0> ToObservableCollection()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** None
* **Author:** David McCarter
* **Description:** ToObservableCollection
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Core.Collections.Generic.ObservableList<$T0> ToObservableList()

* **Status:** Not Used
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToObservableList
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IReadOnlyList<$T0> ToReadOnly()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToReadOnly
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IReadOnlyList<$T0> ToReadOnlyList()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** None
* **Author:** David McCarter
* **Description:** ToReadOnlyList
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyObservableCollection<$T0> ToReadOnlyObservableCollection()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToReadOnlyObservableCollection
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.MathExtensions

### System.Double Add(System.Int32 input, System.Int32 add)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Add
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### T Average(System.ReadOnlySpan<T> values)

* **Status:** Available
* **Optimization Status:** Optimize
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Average
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Double CalculatePercent(System.TimeSpan& first, System.TimeSpan& second)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** CalculatePercent
* **Modified On:** 1/1/0001

### System.Double CalculatePercent(System.Int32 first, System.Int32 second)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** CalculatePercent
* **Modified On:** 1/1/0001

### System.Double CalculatePercent(System.Double& first, System.Double& second)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** CalculatePercent
* **Modified On:** 1/1/0001

### System.Double CalculatePercent(System.Int64& first, System.Int64& second)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** CalculatePercent
* **Modified On:** 1/1/0001

### T FindMax(System.ReadOnlySpan<T> values)

* **Status:** Available
* **Optimization Status:** Optimize
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FindMax
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### T FindMin(System.ReadOnlySpan<T> values)

* **Status:** Available
* **Optimization Status:** Optimize
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FindMin
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsPrime(System.Int32 number)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsPrime
* **Documentation:** https://bit.ly/SpargineAug2022
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.ValueTuple<T, T> MinMax(System.ReadOnlySpan<T> values)

* **Status:** Available
* **Optimization Status:** Optimize
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** MinMax
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int32 Round(System.Double& value)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Round
* **Modified On:** 1/1/0001

### System.Int32 Round(System.Decimal& value)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Round
* **Modified On:** 1/1/0001

### System.Int32 Round(System.Double& value, System.Int32 digits)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Round
* **Modified On:** 1/1/0001

### System.Int32 Round(System.Double& value, System.MidpointRounding mode)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Round
* **Modified On:** 1/1/0001

### System.Int32 Round(System.Decimal& value, System.Int32 digits)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Round
* **Modified On:** 1/1/0001

### System.Int32 Round(System.Decimal& value, System.MidpointRounding mode)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Round
* **Modified On:** 1/1/0001

### System.Int32 Round(System.Double& value, System.Int32 digits, System.MidpointRounding mode)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Round
* **Modified On:** 1/1/0001

### System.Int32 Round(System.Decimal& value, System.Int32 digits, System.MidpointRounding mode)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Round
* **Modified On:** 1/1/0001

### System.Double Subtract(System.Int32 input, System.Int32 subtract)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Subtract
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### T Sum(System.ReadOnlySpan<T> values)

* **Status:** Available
* **Optimization Status:** Optimize
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Sum
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.MemoryExtensions

### System.Boolean IsEqualTo(System.Memory<T> memory, System.Memory<T> other, System.Collections.Generic.IEqualityComparer<T> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** IsEqualTo
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty(System.Memory<T> memory)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** IsNotEmpty
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### T[] ToArrayIfNeeded(System.Memory<T> memory)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** ToArrayIfNeeded
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Boolean TryGetArraySegment(System.Memory<T> memory, ArraySegment`1& segment)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** TryGetArraySegment
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.MemoryExtensions.<G>$193157265A52AD952DC093DB64F5C131<$T0>

### System.Boolean IsEqualTo(System.Memory<$T0> other, System.Collections.Generic.IEqualityComparer<$T0> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** IsEqualTo
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty()

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** IsNotEmpty
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### $T0[] ToArrayIfNeeded()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** ToArrayIfNeeded
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Boolean TryGetArraySegment(ArraySegment`1& segment)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** TryGetArraySegment
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.MessagePackExtensions

### T FromMessagePack(System.Byte[] bytes)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** FromMessagePack
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Byte[] ToMessagePackBytes(T value)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** ToMessagePackBytes
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.NumericExtensions

### System.Double Average(System.Double& a, System.Double& b)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Average
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int64 Average(System.Int64& a, System.Int64& b)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Average
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int32 Average(System.Int32 a, System.Int32 b)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Average
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Decimal Average(System.Decimal& a, System.Decimal& b)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Average
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Double BytesToMegabytes(System.Int64 bytes)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** BytesToMegabytes
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int32 Clamp(System.Int32 value, System.Int32 minimum, System.Int32 maximum)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** Clamp
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Int32 Decrement(System.Int32 value, System.Int32 lowerBound, System.Int32 step)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Decrement
* **Modified On:** 1/1/0001

### System.Int32 EnsureMinimum(System.Int32 value, System.Int32 minValue)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** EnsureMinimum
* **Modified On:** 1/1/0001

### System.String FormatSize(System.Int64& fileSize)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** FormatSize
* **Modified On:** 1/1/0001

### System.String FormatSize(System.Double fileSize)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** FormatSize
* **Modified On:** 1/1/0001

### System.String FormatTime(System.Double milliseconds)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** FormatTime
* **Modified On:** 1/1/0001

### System.String FormatTime(System.Int64 milliseconds)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** FormatTime
* **Modified On:** 1/1/0001

### System.Int32 Increment(System.Int32 value, System.Int32 upperBound, System.Int32 step)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Increment
* **Modified On:** 1/1/0001

### System.Boolean IsEven(System.Decimal& value)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** IsEven
* **Modified On:** 1/1/0001

### System.Boolean IsEven(System.Double& value)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** IsEven
* **Modified On:** 1/1/0001

### System.Boolean IsEven(System.Single& value)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** IsEven
* **Modified On:** 1/1/0001

### System.Boolean IsEven(System.Int32 value)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** IsEven
* **Modified On:** 1/1/0001

### System.Boolean IsEven(System.Int64& value)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** IsEven
* **Modified On:** 1/1/0001

### System.Boolean IsEven(System.SByte& value)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** IsEven
* **Modified On:** 1/1/0001

### System.Boolean IsEven(System.Int16& value)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** IsEven
* **Modified On:** 1/1/0001

### System.Boolean IsInRange(System.Int32 value, System.Int32 lower, System.Int32 upper)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** IsInRange
* **Modified On:** 1/1/0001

### System.Boolean IsInRange(System.Int64& value, System.Int64& lower, System.Int64& upper)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** IsInRange
* **Modified On:** 1/1/0001

### System.Boolean IsInRange(System.Double& value, System.Double& lower, System.Double& upper)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** IsInRange
* **Modified On:** 1/1/0001

### System.Boolean IsInRange(System.Decimal& value, System.Decimal& lower, System.Decimal& upper)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** IsInRange
* **Modified On:** 1/1/0001

### System.Boolean IsInRangeThrowsException(System.Double& value, System.Double& lower, System.Double& upper)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsInRangeThrowsException
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsInRangeThrowsException(System.Decimal& value, System.Decimal& lower, System.Decimal& upper)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsInRangeThrowsException
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsInRangeThrowsException(System.Int32 value, System.Int32 lower, System.Int32 upper)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsInRangeThrowsException
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsInRangeThrowsException(System.Int64& value, System.Int64& lower, System.Int64& upper)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsInRangeThrowsException
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsInterval(System.Int32 value, System.Int32 interval)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** IsInterval
* **Modified On:** 1/1/0001

### System.Boolean IsIntervalThrowsException(System.Int32 value, System.Int32 interval, System.String paramName)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsIntervalThrowsException
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNegative(System.Double& value)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** From .NET Core source.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNegative(System.Int32 value)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** From .NET Core source.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNegative(System.Int64& value)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** From .NET Core source.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNegative(System.SByte& value)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** From .NET Core source.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNegative(System.Int16& value)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** From .NET Core source.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNegative(System.Decimal& value)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** From .NET Core source.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNegative(System.Single& value)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** From .NET Core source.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String MillisecondsToString(System.Int64 totalMilliseconds)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** MillisecondsToString
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String MillisecondsToString(System.TimeSpan& input)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** MillisecondsToString
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String MillisecondsToString(System.Int32 totalMilliseconds)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** MillisecondsToString
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int32 RoundToNearestMultiple(System.Int32 value, System.Int32 multiple)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** RoundToNearestMultiple
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Int32 RoundToPowerOf2(System.Int32 value)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** RoundToPowerOf2
* **Modified On:** 1/1/0001

### System.String ToFormattedString(System.Int32 input, DotNetTips.Spargine.Extensions.NumericFormat format)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToFormattedString
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String ToFormattedString(System.Double& input, DotNetTips.Spargine.Extensions.NumericFormat format)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToFormattedString
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String ToFormattedString(System.Int64& input, DotNetTips.Spargine.Extensions.NumericFormat format)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToFormattedString
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String ToFormattedString(System.UInt64& input, DotNetTips.Spargine.Extensions.NumericFormat format)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToFormattedString
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String ToFormattedString(System.UInt32& input, DotNetTips.Spargine.Extensions.NumericFormat format)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToFormattedString
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String ToFormattedString(System.Int16& input, DotNetTips.Spargine.Extensions.NumericFormat format)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToFormattedString
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String ToFormattedString(System.UInt16& input, DotNetTips.Spargine.Extensions.NumericFormat format)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToFormattedString
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int32 ToPositiveValue(System.Int32 value)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** ToPositiveValue
* **Modified On:** 1/1/0001

### System.Int64 ToPositiveValue(System.Int64& value)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** ToPositiveValue
* **Modified On:** 1/1/0001

### System.Decimal ToPositiveValue(System.Decimal& value)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** ToPositiveValue
* **Modified On:** 1/1/0001

### System.String ToRomanNumeral(System.Int32 number)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** ToRomanNumeral
* **Modified On:** 1/1/0001

### System.String ToStringOrEmpty(System.Int32 value, System.Int32 lowerLimit, System.Int32 upperLimit, System.String defaultText)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** ToStringOrEmpty
* **Modified On:** 1/1/0001

### System.String ToWords(System.Int32 value)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** ToWords
* **Modified On:** 1/1/0001

### System.Boolean TryParseInvariant(System.ReadOnlySpan<System.Char> input, System.Int32& value)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** TryParseInvariant
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Boolean TryParseInvariant(System.ReadOnlySpan<System.Char> input, System.Double& value)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** TryParseInvariant
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Boolean TryParseInvariant(System.ReadOnlySpan<System.Char> input, System.Decimal& value)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** TryParseInvariant
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.NumericFormat

### System.Int32 CompareTo(System.Object obj)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Modified By:** UNKNOWN
* **Modified On:** 1/1/0001

### System.String DisplayName { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** DisplayName
* **Modified On:** 1/1/0001

### System.Int32 Value { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Value
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.ObjectExtensions

### System.Void AddPropertyError(System.Collections.Generic.Dictionary<System.String, System.String> properties, System.Reflection.PropertyInfo property, System.String typeName, System.Boolean ignoreNulls, System.String errorTypeName)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** AddPropertyError
* **Modified On:** 1/1/0001

### System.Void AddSelectedPropertyValueCore(System.Collections.Generic.Dictionary<System.String, System.String> properties, System.Reflection.PropertyInfo property, System.Object obj, System.String typeName, System.Boolean ignoreNulls)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** AddSelectedPropertyValueCore
* **Modified On:** 1/1/0001

### System.Void AppendPropertiesPairs(System.Text.StringBuilder sb, System.Collections.Generic.IReadOnlyDictionary<System.String, System.String> properties, System.String sequenceSeparator, System.Char keyValueSeparator)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** AppendPropertiesPairs
* **Modified On:** 1/1/0001

### T As(System.Object obj)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** As
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyDictionary<System.String, System.String> BuildComplexTypeFieldsDictionary(System.String memberName, System.Object obj, System.Type objectType, System.Boolean ignoreEmptyValues)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** BuildComplexTypeFieldsDictionary
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyDictionary<System.String, System.String> BuildComplexTypePropertiesDictionary(System.String memberName, System.Object obj, System.Boolean ignoreNulls)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** BuildComplexTypePropertiesDictionary
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyDictionary<System.String, System.String> BuildEnumerableFieldsDictionary(System.String memberName, System.Collections.IEnumerable items, System.Boolean ignoreEmptyValues)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** BuildEnumerableFieldsDictionary
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyDictionary<System.String, System.String> BuildEnumerablePropertiesDictionary(System.String memberName, System.Collections.IEnumerable items)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** BuildEnumerablePropertiesDictionary
* **Modified On:** 1/1/0001

### System.String BuildKeyValueString(System.Collections.Generic.IReadOnlyDictionary<System.String, System.String> properties, System.String header, System.String sequenceSeparator, System.Char keyValueSeparator)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** BuildKeyValueString
* **Modified On:** 1/1/0001

### System.String BuildPrefixedMemberName(System.String memberName)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** BuildPrefixedMemberName
* **Modified On:** 1/1/0001

### System.String BuildPropertyName(System.String name, System.String typeName)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** BuildPropertyName
* **Modified On:** 1/1/0001

### System.Collections.Generic.Dictionary<System.String, System.String> BuildSelectedPropertiesDictionary(System.Object obj, System.Func<System.Reflection.PropertyInfo, System.Boolean> propertySelector, System.String typeName, System.Boolean ignoreNulls)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** BuildSelectedPropertiesDictionary
* **Modified On:** 1/1/0001

### System.String ComputeSha256Hash(System.Object obj, System.Text.Json.Serialization.Metadata.JsonTypeInfo<T> typeInfo)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** ComputeSha256Hash
* **Modified On:** 1/1/0001

### System.String ComputeSha256Hash(System.Object obj)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** ComputeSha256Hash
* **Modified On:** 1/1/0001

### System.Void DisposeAllFields(System.Reflection.FieldInfo[] fields, System.IDisposable obj)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** DisposeAllFields
* **Modified On:** 1/1/0001

### System.Void DisposeCollection(System.Collections.Generic.IEnumerable<T> items)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Description:** DisposeCollection
* **Modified On:** 1/1/0001

### System.Void DisposeEachItem(System.Collections.Generic.IEnumerable<T> items)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** DisposeEachItem
* **Modified On:** 1/1/0001

### System.Void DisposeField(System.Reflection.FieldInfo field, System.IDisposable obj)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** DisposeField
* **Modified On:** 1/1/0001

### System.Void DisposeFields(System.IDisposable obj)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** DisposeFields
* **Modified On:** 1/1/0001

### System.Void DisposeObjectInternal(System.IDisposable obj)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** None
* **Description:** DisposeObjectInternal
* **Modified On:** 1/1/0001

### T FastBinaryClone(System.Object obj)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** FastBinaryClone
* **Modified On:** 1/1/0001

### T FastBinaryClone(System.Object obj, MessagePack.MessagePackSerializerOptions options)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** FastBinaryClone
* **Modified On:** 1/1/0001

### T FastClone(System.Object obj, System.Text.Json.Serialization.Metadata.JsonTypeInfo<T> typeInfo)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** FastClone
* **Modified On:** 1/1/0001

### T FastClone(System.Object obj, System.Text.Json.JsonSerializerOptions options)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** FastClone
* **Modified On:** 1/1/0001

### T FastClone(System.Object obj)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** FastClone
* **Modified On:** 1/1/0001

### System.Int32 FastHashCode(System.Object obj)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** FastHashCode
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyDictionary<System.String, System.String> FieldsToDictionary(System.Object obj, System.String memberName, System.Boolean ignoreEmptyValues)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FieldsToDictionary
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String FieldsToString(System.Object obj, System.String header, System.Char keyValueSeparator, System.String sequenceSeparator, System.Boolean ignoreNulls, System.Boolean includeMemberName)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FieldsToString
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void FillSelectedPropertiesDictionary(System.Collections.Generic.Dictionary<System.String, System.String> properties, System.Reflection.PropertyInfo[] allProperties, System.Func<System.Reflection.PropertyInfo, System.Boolean> propertySelector, System.Object obj, System.String typeName, System.Boolean ignoreNulls)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** FillSelectedPropertiesDictionary
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyDictionary<System.String, System.String> FilterEmptyProperties(System.Collections.ObjectModel.ReadOnlyDictionary<System.String, System.String> properties)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** FilterEmptyProperties
* **Modified On:** 1/1/0001

### System.Collections.Generic.Dictionary<System.String, System.String> FilterEmptyPropertiesDict(System.Collections.Generic.Dictionary<System.String, System.String> properties)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** FilterEmptyPropertiesDict
* **Modified On:** 1/1/0001

### TResult FromJson(System.String json)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FromJson
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### TResult FromJson(System.String json, System.Text.Json.JsonSerializerOptions options)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** FromJson
* **Modified On:** 1/1/0001

### TResult FromJson(System.String json, System.Text.Json.Serialization.Metadata.JsonTypeInfo<TResult> typeInfo)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** FromJson
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.String> GetImplementedInterfaces(System.Object obj)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** GetImplementedInterfaces
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.String> GetImplementedInterfaces(System.Object obj, System.Collections.ObjectModel.ReadOnlyCollection<System.String> interfaceNames)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** GetImplementedInterfaces
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.Type> GetImplementedInterfaceTypes(System.Object obj)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** GetImplementedInterfaceTypes
* **Modified On:** 1/1/0001

### System.Boolean HasProperty(System.Object obj, System.String propertyName)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** HasProperty
* **Modified On:** 1/1/0001

### System.Void InitializeFields(System.Object obj)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** InitializeFields
* **Modified On:** 1/1/0001

### System.Boolean IsNotNull(System.Object obj)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** IsNotNull
* **Modified On:** 1/1/0001

### System.Boolean IsNull(System.Object obj)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** IsNull
* **Modified On:** 1/1/0001

### System.Boolean IsString(System.Object obj)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Description:** IsString
* **Modified On:** 1/1/0001

### T Max(System.Object obj, T obj2)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Max
* **Modified On:** 1/1/0001

### System.Void MergeEligibleFieldsToResult(System.Collections.Generic.Dictionary<System.String, System.String> result, System.Reflection.FieldInfo[] fields, System.Object obj, System.String newMemberName, System.Boolean ignoreEmptyValues)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** MergeEligibleFieldsToResult
* **Modified On:** 1/1/0001

### System.Void MergeEligiblePropertiesToResult(System.Collections.Generic.Dictionary<System.String, System.String> result, System.Reflection.PropertyInfo[] properties, System.Object obj, System.String newMemberName, System.Boolean ignoreNulls)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** MergeEligiblePropertiesToResult
* **Modified On:** 1/1/0001

### System.Void MergeFieldsDictionaryToResult(System.Collections.Generic.Dictionary<System.String, System.String> result, System.Collections.ObjectModel.ReadOnlyDictionary<System.String, System.String> source, System.Boolean ignoreEmptyValues)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** MergeFieldsDictionaryToResult
* **Modified On:** 1/1/0001

### System.Void MergeNestedPropertiesDictionary(System.Collections.Generic.Dictionary<System.String, System.String> result, System.Collections.ObjectModel.ReadOnlyDictionary<System.String, System.String> source)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** MergeNestedPropertiesDictionary
* **Modified On:** 1/1/0001

### System.Void MergePropertyValueToResult(System.Collections.Generic.Dictionary<System.String, System.String> result, System.Reflection.PropertyInfo property, System.Object obj, System.String memberPrefix, System.Boolean ignoreNulls)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** MergePropertyValueToResult
* **Modified On:** 1/1/0001

### T Min(System.Object obj, T obj2)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Min
* **Modified On:** 1/1/0001

### System.Void ProcessCollectionToDispose(System.Collections.Generic.IEnumerable<T> items)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** ProcessCollectionToDispose
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyDictionary<System.String, System.String> PropertiesToDictionary(System.Object obj, System.String memberName, System.Boolean ignoreNulls)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Original code by: Diego De Vita
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String PropertiesToString(System.Object obj, System.String header, System.Char keyValueSeparator, System.String sequenceSeparator, System.Boolean ignoreNulls, System.Boolean includeMemberName)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** PropertiesToString
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String PropertiesToString(System.Object obj, System.Func<System.Reflection.PropertyInfo, System.Boolean> propertySelector, System.String header, System.Char keyValueSeparator, System.String sequenceSeparator, System.Boolean ignoreNulls, System.Boolean includeMemberName)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** PropertiesToString
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Func<System.Object> ResolveOrCreateFieldFactory(System.Type fieldType)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** ResolveOrCreateFieldFactory
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyDictionary<System.String, System.String> ResolvePropertiesDictionary(System.String memberName, System.Object obj, System.Boolean ignoreNulls, System.Type objectType)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** ResolvePropertiesDictionary
* **Modified On:** 1/1/0001

### System.String ResolveStringTypeName(System.String typeName, System.Boolean includeMemberName)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** ResolveStringTypeName
* **Modified On:** 1/1/0001

### System.Void SetNullPropertyValue(System.Collections.Generic.Dictionary<System.String, System.String> properties, System.String propertyName, System.Boolean ignoreNulls)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** SetNullPropertyValue
* **Modified On:** 1/1/0001

### System.Void SetPropertyValue(System.Collections.Generic.Dictionary<System.String, System.String> properties, System.String propertyName, System.Object value, System.Boolean ignoreNulls)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** SetPropertyValue
* **Modified On:** 1/1/0001

### System.Boolean ShouldIncludeProperty(System.Reflection.PropertyInfo property)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** ShouldIncludeProperty
* **Modified On:** 1/1/0001

### System.Boolean ShouldReturnNullPlaceholder(System.String memberName, System.Object obj, System.Boolean ignoreNulls)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** ShouldReturnNullPlaceholder
* **Modified On:** 1/1/0001

### System.Boolean ShouldSkipEmptyEntry(System.String value, System.Boolean ignoreEmptyValues)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** ShouldSkipEmptyEntry
* **Modified On:** 1/1/0001

### System.Boolean ShouldSkipNullValue(System.Object value, System.Boolean ignoreNulls)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** ShouldSkipNullValue
* **Modified On:** 1/1/0001

### System.String StripNull(System.Object obj)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** StripNull
* **Modified On:** 1/1/0001

### System.String ToJson(System.Object obj, System.Text.Json.Serialization.Metadata.JsonTypeInfo<T> typeInfo)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** ToJson
* **Modified On:** 1/1/0001

### System.String ToJson(System.Object obj, System.Text.Json.JsonSerializerOptions& options)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** ToJson
* **Modified On:** 1/1/0001

### System.String ToJson(System.Object obj)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** ToJson
* **Modified On:** 1/1/0001

### System.Void ToJsonFile(System.Object obj, System.IO.FileInfo file, System.Text.Json.Serialization.Metadata.JsonTypeInfo<T> typeInfo)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** ToJsonFile
* **Modified On:** 1/1/0001

### System.Void ToJsonFile(System.Object obj, System.IO.FileInfo file)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** ToJsonFile
* **Modified On:** 1/1/0001

### System.Lazy<T> ToLazy(T value)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToLazy
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void TryAddSelectedPropertyValue(System.Collections.Generic.Dictionary<System.String, System.String> properties, System.Reflection.PropertyInfo property, System.Object obj, System.String typeName, System.Boolean ignoreNulls)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** TryAddSelectedPropertyValue
* **Modified On:** 1/1/0001

### System.Void TryDispose(System.IDisposable obj)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** TryDispose
* **Modified On:** 1/1/0001

### System.Void TryDispose(System.IDisposable obj, System.Boolean throwException)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** TryDispose
* **Modified On:** 1/1/0001

### System.Void TryInitializeField(System.Reflection.FieldInfo field, System.Object obj)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** TryInitializeField
* **Modified On:** 1/1/0001

### System.Void TryMergeFieldToResult(System.Collections.Generic.Dictionary<System.String, System.String> result, System.Reflection.FieldInfo field, System.Object obj, System.String memberPrefix, System.Boolean ignoreEmptyValues)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** TryMergeFieldToResult
* **Modified On:** 1/1/0001

### System.Void TryMergeItemProperties(System.Collections.Generic.Dictionary<System.String, System.String> result, System.Object item, System.String itemMemberName)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** TryMergeItemProperties
* **Modified On:** 1/1/0001

### System.Void TryMergePropertyToResult(System.Collections.Generic.Dictionary<System.String, System.String> result, System.Reflection.PropertyInfo property, System.Object obj, System.String memberPrefix, System.Boolean ignoreNulls)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** TryMergePropertyToResult
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.ObjectExtensions.<G>$C43E2675C7BBF9284AF22FB8A9BF0280

### T As()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** As
* **Modified On:** 1/1/0001

### System.String ComputeSha256Hash(System.Text.Json.Serialization.Metadata.JsonTypeInfo<T> typeInfo)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** ComputeSha256Hash
* **Modified On:** 1/1/0001

### System.String ComputeSha256Hash()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** ComputeSha256Hash
* **Modified On:** 1/1/0001

### T FastBinaryClone()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** FastBinaryClone
* **Modified On:** 1/1/0001

### T FastBinaryClone(MessagePack.MessagePackSerializerOptions options)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** FastBinaryClone
* **Modified On:** 1/1/0001

### T FastClone(System.Text.Json.Serialization.Metadata.JsonTypeInfo<T> typeInfo)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** FastClone
* **Modified On:** 1/1/0001

### T FastClone(System.Text.Json.JsonSerializerOptions options)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** FastClone
* **Modified On:** 1/1/0001

### T FastClone()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** FastClone
* **Modified On:** 1/1/0001

### System.Int32 FastHashCode()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** FastHashCode
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyDictionary<System.String, System.String> FieldsToDictionary(System.String memberName, System.Boolean ignoreEmptyValues)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FieldsToDictionary
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String FieldsToString(System.String header, System.Char keyValueSeparator, System.String sequenceSeparator, System.Boolean ignoreNulls, System.Boolean includeMemberName)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FieldsToString
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.String> GetImplementedInterfaces()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** GetImplementedInterfaces
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.String> GetImplementedInterfaces(System.Collections.ObjectModel.ReadOnlyCollection<System.String> interfaceNames)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** GetImplementedInterfaces
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.Type> GetImplementedInterfaceTypes()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** GetImplementedInterfaceTypes
* **Modified On:** 1/1/0001

### System.Boolean HasProperty(System.String propertyName)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** HasProperty
* **Modified On:** 1/1/0001

### System.Void InitializeFields()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** InitializeFields
* **Modified On:** 1/1/0001

### System.Boolean IsNotNull()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** IsNotNull
* **Modified On:** 1/1/0001

### System.Boolean IsNull()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** IsNull
* **Modified On:** 1/1/0001

### System.Boolean IsString()

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Description:** IsString
* **Modified On:** 1/1/0001

### T Max(T obj2)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Max
* **Modified On:** 1/1/0001

### T Min(T obj2)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Min
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyDictionary<System.String, System.String> PropertiesToDictionary(System.String memberName, System.Boolean ignoreNulls)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Original code by: Diego De Vita
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String PropertiesToString(System.String header, System.Char keyValueSeparator, System.String sequenceSeparator, System.Boolean ignoreNulls, System.Boolean includeMemberName)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** PropertiesToString
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String PropertiesToString(System.Func<System.Reflection.PropertyInfo, System.Boolean> propertySelector, System.String header, System.Char keyValueSeparator, System.String sequenceSeparator, System.Boolean ignoreNulls, System.Boolean includeMemberName)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** PropertiesToString
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String StripNull()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** StripNull
* **Modified On:** 1/1/0001

### System.String ToJson(System.Text.Json.Serialization.Metadata.JsonTypeInfo<T> typeInfo)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** ToJson
* **Modified On:** 1/1/0001

### System.String ToJson(System.Text.Json.JsonSerializerOptions& options)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** ToJson
* **Modified On:** 1/1/0001

### System.String ToJson()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** ToJson
* **Modified On:** 1/1/0001

### System.Void ToJsonFile(System.IO.FileInfo file, System.Text.Json.Serialization.Metadata.JsonTypeInfo<T> typeInfo)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** ToJsonFile
* **Modified On:** 1/1/0001

### System.Void ToJsonFile(System.IO.FileInfo file)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** ToJsonFile
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.ObservableCollectionExtensions

### System.Boolean IsNotEmpty(System.Collections.ObjectModel.ObservableCollection<T> collection)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty(System.Collections.ObjectModel.ObservableCollection<T> collection, System.Func<T, System.Boolean> actionPredicate)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty(System.Collections.ObjectModel.ObservableCollection<T> collection, System.Int32& count)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.ObservableCollectionExtensions.<G>$0832E250D9FA01DAD1E4F9BD1FC45BF2<$T0>

### System.Boolean IsNotEmpty()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty(System.Func<$T0, System.Boolean> actionPredicate)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty(System.Int32& count)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.OpenTelemetryExtensions

### System.Diagnostics.Activity AddTagsIfPresent(System.Diagnostics.Activity activity, System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<System.String, System.Object>> tags)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** AddTagsIfPresent
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Diagnostics.Activity SetStatusIfError(System.Diagnostics.Activity activity, System.Exception exception)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** SetStatusIfError
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.ProcessExtensions

### System.Void EnsureHighPriority(System.Diagnostics.Process process, Microsoft.Extensions.Logging.ILogger logger)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Original Code from: https://github.com/dotnet/BenchmarkDotNet.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void EnsureLowPriority(System.Diagnostics.Process process, Microsoft.Extensions.Logging.ILogger logger)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Original Code from: https://github.com/dotnet/BenchmarkDotNet.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int32 RunProcessAndIgnoreOutput(System.String fileName, System.String arguments, System.TimeSpan& timeout)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Original Code from: https://github.com/dotnet/BenchmarkDotNet.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.ValueTuple<System.Int32, System.String> RunProcessAndReadOutput(System.String fileName, System.String arguments, System.TimeSpan& timeout)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Original Code from: https://github.com/dotnet/BenchmarkDotNet.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean TrySetPriority(System.Diagnostics.Process process, System.Diagnostics.ProcessPriorityClass priority, Microsoft.Extensions.Logging.ILogger logger)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Original Code from: https://github.com/dotnet/BenchmarkDotNet.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.ReadOnlyCollectionExtensions

### System.Int32 GenerateHashCode(System.Collections.Generic.IReadOnlyCollection<T> collection, System.Collections.Generic.IEqualityComparer<T> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateHashCode
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### T GetValueOrDefault(System.Collections.Generic.IReadOnlyCollection<T> collection, System.Int32 index, T defaultValue)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetValueOrDefault
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty(System.Collections.Generic.IReadOnlyCollection<T> collection, System.Func<T, System.Boolean> actionPredicate)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean TryGetValue(System.Collections.Generic.IReadOnlyCollection<T> collection, System.Int32 index, T& value)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** TryGetValue
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.ReadOnlyCollectionExtensions.<G>$DC550F3D42D3085FE7D720396E05FB19<$T0>

### System.Int32 GenerateHashCode(System.Collections.Generic.IEqualityComparer<$T0> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateHashCode
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### $T0 GetValueOrDefault(System.Int32 index, $T0 defaultValue)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetValueOrDefault
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty(System.Func<$T0, System.Boolean> actionPredicate)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean TryGetValue(System.Int32 index, $T0& value)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** TryGetValue
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.ReadOnlyMemoryExtensions

### System.Boolean IsEqualTo(System.ReadOnlyMemory<T> memory, System.ReadOnlyMemory<T> other, System.Collections.Generic.IEqualityComparer<T> comparer)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** IsEqualTo
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty(System.ReadOnlyMemory<T> memory)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** IsNotEmpty
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### T[] ToArrayIfNeeded(System.ReadOnlyMemory<T> memory)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** ToArrayIfNeeded
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Boolean TryGetArraySegment(System.ReadOnlyMemory<T> memory, ArraySegment`1& segment)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** TryGetArraySegment
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.ReadOnlyMemoryExtensions.<G>$3387D7F181FA234A9158DADA9224047F<$T0>

### System.Boolean IsEqualTo(System.ReadOnlyMemory<$T0> other, System.Collections.Generic.IEqualityComparer<$T0> comparer)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** IsEqualTo
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty()

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** IsNotEmpty
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### $T0[] ToArrayIfNeeded()

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** ToArrayIfNeeded
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Boolean TryGetArraySegment(ArraySegment`1& segment)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** TryGetArraySegment
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.ReadOnlySpanExtensions

### System.String BytesToString(System.ReadOnlySpan<System.Byte> array)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** BytesToString
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### T PickRandom(System.ReadOnlySpan<T> span)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** PickRandom
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.SocketExtensions

### System.Int32 BindToAnonymousPort(System.Net.Sockets.Socket socket, System.Net.IPAddress address)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** BindToAnonymousPort
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Net.Sockets.Socket ConfigureBufferSizes(System.Net.Sockets.Socket socket, System.Int32 sendBufferSize, System.Int32 receiveBufferSize)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ConfigureBufferSizes
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Net.Sockets.Socket ConfigureKeepAlive(System.Net.Sockets.Socket socket, System.Int32 keepAliveTimeSeconds, System.Int32 keepAliveIntervalSeconds)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ConfigureKeepAlive
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Net.Sockets.Socket ConfigureLinger(System.Net.Sockets.Socket socket, System.Boolean enable, System.Int32 lingerTimeSeconds)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ConfigureLinger
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Threading.Tasks.ValueTask<System.IO.Stream> ConnectTcpAsync(System.Net.Http.SocketsHttpConnectionContext context, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ConnectTcpAsync
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void ForceNonBlocking(System.Net.Sockets.Socket socket, System.Boolean force)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** From .NET Core source.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean TryConnect(System.Net.Sockets.Socket socket, System.Net.EndPoint remoteEndpoint, System.Int32 millisecondsTimeout)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** From .NET Core source.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Threading.Tasks.ValueTask<System.Boolean> TryConnectAsync(System.Net.Sockets.Socket socket, System.Net.EndPoint remoteEndpoint, System.Int32 millisecondsTimeout, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** TryConnectAsync
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.SortedDictionaryExtensions

### System.Boolean IsEmpty(System.Collections.Generic.SortedDictionary<TKey, TValue> collection)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty(System.Collections.Generic.SortedDictionary<TKey, TValue> collection)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty(System.Collections.Generic.SortedDictionary<TKey, TValue> collection, System.Func<System.Collections.Generic.KeyValuePair<TKey, TValue>, System.Boolean> actionPredicate)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty(System.Collections.Generic.SortedDictionary<TKey, TValue> collection, System.Int32 count)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Immutable.ImmutableSortedDictionary<TKey, TValue> ToImmutable(System.Collections.Generic.SortedDictionary<TKey, TValue> collection, System.Collections.Generic.IComparer<TKey> keyComparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToImmutable
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### TValue Upsert(System.Collections.Generic.SortedDictionary<TKey, TValue> collection, TKey key, TValue value)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Upsert
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.SortedSetExtensions

### System.Boolean IsNotEmpty(System.Collections.Generic.SortedSet<T> collection)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty(System.Collections.Generic.SortedSet<T> collection, System.Func<T, System.Boolean> actionPredicate)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Immutable.ImmutableSortedSet<T> ToImmutable(System.Collections.Generic.SortedSet<T> collection, System.Collections.Generic.IComparer<T> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToImmutable
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Immutable.ImmutableSortedSet<T> ToImmutableSortedSet(System.Collections.Generic.SortedSet<T> collection)

* **Status:** Not Used
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToImmutableSortedSet
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.SortedSetExtensions.<G>$F1C0CBBD0AD4EAFCC53922F46F921833<$T0>

### System.Boolean IsNotEmpty()

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty(System.Func<$T0, System.Boolean> actionPredicate)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Immutable.ImmutableSortedSet<$T0> ToImmutable(System.Collections.Generic.IComparer<$T0> comparer)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToImmutable
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Immutable.ImmutableSortedSet<$T0> ToImmutableSortedSet()

* **Status:** Not Used
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToImmutableSortedSet
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.StreamExtensions

### System.Threading.Tasks.Task<System.Int64> CopyToAsyncPooled(System.IO.Stream source, System.IO.Stream destination, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** CopyToAsyncPooled
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.Int64> CopyToAsyncPooled(System.IO.Stream source, System.IO.Stream destination, System.Int32 bufferSize, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** CopyToAsyncPooled
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Void FlushClose(System.IO.Stream stream)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FlushClose
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.Int32> ReadExactlyAsync(System.IO.Stream stream, System.Memory<System.Byte> buffer, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** ReadExactlyAsync
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.Int32> WriteAllAsync(System.IO.Stream stream, System.ReadOnlyMemory<System.Byte> buffer, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** WriteAllAsync
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.StringBuilderExtensions

### System.Void AppendBytes(System.Text.StringBuilder sb, System.Byte[] bytes)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AppendBytes
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void AppendKeyValue(System.Text.StringBuilder sb, System.String key, System.String value, System.Boolean includeQuotes, System.Boolean includeComma)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AppendKeyValue
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void AppendValues(System.Text.StringBuilder sb, System.String separator, System.Collections.Generic.IEnumerable<System.String> values)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AppendValues
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void AppendValues(System.Text.StringBuilder sb, System.String separator, System.Collections.ObjectModel.ReadOnlyCollection<System.String> values)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AppendValues
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void AppendValues(System.Text.StringBuilder sb, System.String separator, System.Collections.Generic.IEnumerable<T> values, System.Action<T> joinAction)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AppendValues
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void AppendValues(System.Text.StringBuilder sb, System.String separator, System.Collections.Generic.IEnumerable<T> values, TParam param, System.Action<T, TParam> joinAction)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AppendValues
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void AppendValues(System.Text.StringBuilder sb, System.String separator, System.Collections.Generic.IEnumerable<T> values, TParam1 param1, TParam2 param2, System.Action<System.Text.StringBuilder, T, TParam1, TParam2> joinAction)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AppendValues
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Text.StringBuilder ClearSetCapacity(System.Text.StringBuilder sb, System.Int32& capacity)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ClearSetCapacity
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Text.StringBuilder SetCapacity(System.Text.StringBuilder sb, System.Int32& capacity)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** SetCapacity
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.StringBuilderExtensions.<G>$CD29E70E0DCA5BBFCFAC7C2BEF3C5C99

### System.Void AppendBytes(System.Byte[] bytes)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AppendBytes
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void AppendKeyValue(System.String key, System.String value, System.Boolean includeQuotes, System.Boolean includeComma)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AppendKeyValue
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void AppendValues(System.String separator, System.Collections.Generic.IEnumerable<System.String> values)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AppendValues
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void AppendValues(System.String separator, System.Collections.ObjectModel.ReadOnlyCollection<System.String> values)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AppendValues
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void AppendValues(System.String separator, System.Collections.Generic.IEnumerable<T> values, System.Action<T> joinAction)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AppendValues
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void AppendValues(System.String separator, System.Collections.Generic.IEnumerable<T> values, TParam param, System.Action<T, TParam> joinAction)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AppendValues
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void AppendValues(System.String separator, System.Collections.Generic.IEnumerable<T> values, TParam1 param1, TParam2 param2, System.Action<System.Text.StringBuilder, T, TParam1, TParam2> joinAction)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** AppendValues
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Text.StringBuilder ClearSetCapacity(System.Int32& capacity)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ClearSetCapacity
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Text.StringBuilder SetCapacity(System.Int32& capacity)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** SetCapacity
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.StringExtensions

### System.Int32 CalculateByteArraySize(System.String input, System.Text.Encoding encoding)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** CalculateByteArraySize
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Int32 CalculateTotalLength(System.String[] args)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** CalculateTotalLength
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String CombineToString(System.String input, System.String[] args)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Concat
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String ComputeHash(System.String input, DotNetTips.Spargine.Extensions.HashType hashType)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ComputeHash
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String Concat(System.String input, System.String delimiter, System.Boolean addLineFeed, System.Collections.ObjectModel.ReadOnlyCollection<System.String> args)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Concat
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean ContainsAny(System.String input, System.StringComparison stringComparison, System.ReadOnlySpan<System.String> characters)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ContainsAny
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String DefaultIfNull(System.String input)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** DefaultIfNull
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String DefaultIfNull(System.String value, System.String defaultValue)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** DefaultIfNull
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String DefaultIfNullOrEmpty(System.String input, System.String defaultValue)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** DefaultIfNullOrEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String[] DelimitedStringToArray(System.String input, System.Char delimiter)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** DelimitedStringToArray
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean EqualsIgnoreCase(System.String input, System.String inputToCompare)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** EqualsIgnoreCase
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean EqualsOrBothNullOrEmpty(System.String input, System.String inputToCompare)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** EqualsOrBothNullOrEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String Extract(System.String input, System.String start, System.String end)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Extract
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean FastEquals(System.String value, System.String valueToCompare, System.StringComparison& comparison)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastEquals
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean FastIsNullOrEmpty(System.String input)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** FastIsNullOrEmpty
* **Modified On:** 1/1/0001

### System.ValueTuple<System.String, System.String, System.String, System.String> FastParseUrl(System.String url)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FastParseUrl
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String FastReplace(System.String input, System.String oldValue, System.String newValue)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** FastReplace
* **Modified On:** 1/1/0001

### System.String FormatCurrentCulture(System.String format, System.Object[] args)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** FormatCurrentCulture
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.String FormatInvariant(System.String format, System.Object[] args)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** FormatInvariant
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.String FromBase64(System.String base64Input)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FromBase64
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.String> FromBrotliStringAsync(System.String value, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FromBrotliStringAsync
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.String> FromDeflateStringAsync(System.String value, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FromDeflateStringAsync
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.String> FromGZipStringAsync(System.String value, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FromGZipStringAsync
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.String> FromZLibStringAsync(System.String value, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** FromZLibStringAsync
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String HashPassword(System.String input, DotNetTips.Spargine.Core.Security.HashAlgorithmType algorithmType)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** HashPassword
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean HasValue(System.String input)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** HasValue
* **Modified On:** 1/1/0001

### System.Boolean HasValue(System.String input, System.Int32 length)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** HasValue
* **Modified On:** 1/1/0001

### System.Boolean HasValue(System.String input, System.String value)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** HasValue
* **Modified On:** 1/1/0001

### System.Boolean HasValue(System.String input, System.Int32 minLength, System.Int32 maxLength)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** HasValue
* **Modified On:** 1/1/0001

### System.Boolean HasWhitespace(System.String input)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** From .NET Core source.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String Indent(System.String input, System.Int32& length, System.Char indentationCharacter)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** Indent
* **Modified On:** 1/1/0001

### System.Boolean IsCreditCardNumber(System.String input)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** IsCreditCardNumber
* **Modified On:** 1/1/0001

### System.Boolean IsCurrencyCode(System.String input)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** IsCurrencyCode
* **Modified On:** 1/1/0001

### System.Boolean IsDomainAddress(System.String input)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** IsDomainAddress
* **Modified On:** 1/1/0001

### System.Boolean IsEmailAddress(System.String input)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** IsEmailAddress
* **Modified On:** 1/1/0001

### System.Boolean IsEmpty(System.String input)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsFirstLastName(System.String input)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** IsFirstLastName
* **Modified On:** 1/1/0001

### System.Boolean IsGuid(System.String input)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsGuid
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsISBN(System.String input)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** IsISBN
* **Modified On:** 1/1/0001

### System.Boolean IsMacAddress(System.String input)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsMacAddress
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsNotEmpty(System.String input)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsNotEmpty
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsOneToSevenAlpha(System.String input)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** IsOneToSevenAlpha
* **Modified On:** 1/1/0001

### System.Boolean IsScientific(System.String input)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** IsScientific
* **Modified On:** 1/1/0001

### System.Boolean IsStringSHA1Hash(System.String input)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** IsStringSHA1Hash
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean IsUrl(System.String input)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** IsUrl
* **Modified On:** 1/1/0001

### System.Boolean IsValidString(System.String input)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** IsValidString
* **Modified On:** 1/1/0001

### System.String JoinFormatted(System.String format, System.String delimiter, System.Object[] args)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** JoinFormatted
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.String RemoveCRLF(System.String input, System.String replacement)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Kristine Tran
* **Description:** RemoveCRLF
* **Modified By:** Kristine Tran
* **Modified On:** 1/1/0001

### System.String ReplaceEllipsisWithPeriod(System.String input)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** ReplaceEllipsisWithPeriod
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.String> Split(System.String input, System.StringSplitOptions options, System.Char delimiter)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** From .NET Core source.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.String> Split(System.String input, System.StringSplitOptions options, System.Int32 count, System.Char delimiter)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** From .NET Core source.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.String> Split(System.String input, System.StringSplitOptions options, System.Int32 count, System.String separator)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** From .NET Core source.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Core.LineSplitEnumerator SplitLines(System.String input)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** SplitLines
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.String> SplitRemoveEmpty(System.String input)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** SplitRemoveEmpty
* **Modified On:** 1/1/0001

### System.Boolean StartsWithOrdinal(System.String input, System.String inputToCompare)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** StartsWithOrdinal
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean StartsWithOrdinalIgnoreCase(System.String input, System.String inputToCompare)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** From .NET Core source.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String SubstringTrim(System.String input, System.Int32 startIndex, System.Int32 length)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** SubstringTrim
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String ToBase64(System.String input)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToBase64
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Byte[] ToBase64Bytes(System.String input)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToBase64Bytes
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.String> ToBrotliStringAsync(System.String input, System.IO.Compression.CompressionLevel level, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToBrotliStringAsync
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Byte[] ToByteArray(System.String input, System.Text.Encoding encoding)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToByteArray
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Byte[] ToByteArrayFromBase64(System.String base64String)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToByteArrayFromBase64
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.String> ToDeflateStringAsync(System.String input, System.IO.Compression.CompressionLevel level, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToDeflateStringAsync
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.String> ToGZipStringAsync(System.String input, System.IO.Compression.CompressionLevel level, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToGZipStringAsync
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String ToTitleCase(System.String input)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToTitleCase
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String ToTrimmed(System.String input)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** ToTrimmed
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.String> ToZLibStringAsync(System.String input, System.IO.Compression.CompressionLevel level, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** ToZLibStringAsync
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Core.Security.PasswordVerificationResult VerifyHashedPassword(System.String hashedPassword, System.String input, DotNetTips.Spargine.Core.Security.HashAlgorithmType algorithmType)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** VerifyHashedPassword
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.TaskExtensions

### System.Void FireAndForget(System.Threading.Tasks.Task task)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Original code from: https://weblog.west-wind.com/posts/2021/Jul/07/Thoughts-on-AsyncAwait-Conversion-in-a-Desktop-App
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void FireAndForget(System.Threading.Tasks.Task task, System.Action<System.Exception> action)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Original code from: https://weblog.west-wind.com/posts/2021/Jul/07/Thoughts-on-AsyncAwait-Conversion-in-a-Desktop-App
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task IgnoreCancellation(System.Threading.Tasks.Task task)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** IgnoreCancellation
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Exception UnwrapAggregate(System.Exception exception)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** UnwrapAggregate
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task WithTimeoutAsync(System.Threading.Tasks.Task task, System.TimeSpan timeout, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** WithTimeoutAsync
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<T> WithTimeoutAsync(System.Threading.Tasks.Task<T> task, System.TimeSpan timeout, System.Threading.CancellationToken cancellationToken)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** WithTimeoutAsync
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.ThreadExtensions

### System.Boolean TrySetPriority(System.Threading.Thread thread, System.Threading.ThreadPriority priority)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Original Code from: https://github.com/dotnet/BenchmarkDotNet.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Void WaitUntil(System.Threading.Thread thread, System.TimeSpan interval)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** WaitUntil
* **Modified On:** 1/1/0001

### System.Void WaitUntil(System.Threading.Thread thread, System.TimeSpan interval, System.Int32 waitIterations)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** WaitUntil
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.TypeExtensions

### System.Collections.ObjectModel.ReadOnlyCollection<System.Reflection.MethodInfo> GetAllAbstractMethods(System.Type type)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** GetAllAbstractMethods
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo> GetAllConstructors(System.Type type)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** GetAllConstructors
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo> GetAllDeclaredFields(System.Type type)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetAllDeclaredFields
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo> GetAllDeclaredMethods(System.Type type)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetAllDeclaredMethods
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo> GetAllFields(System.Type type)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** GetAllFields
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.Reflection.MethodInfo> GetAllGenericMethods(System.Type type)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetAllGenericMethods
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo> GetAllMethods(System.Type type)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetAllMethods
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo> GetAllProperties(System.Type type)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetAllProperties
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.Reflection.MethodInfo> GetAllPublicMethods(System.Type type)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetAllPublicMethods
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.Reflection.MethodInfo> GetAllStaticMethods(System.Type type)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetAllStaticMethods
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### TAttribute GetAttribute(System.Reflection.MethodInfo methodInfo)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetAttribute
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### TAttribute GetAttribute(System.Reflection.PropertyInfo propertyInfo)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Original Code from: https://github.com/dotnet/BenchmarkDotNet.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### TAttribute GetAttribute(System.Reflection.FieldInfo fieldInfo)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Original Code from: https://github.com/dotnet/BenchmarkDotNet.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### TAttribute GetAttribute(System.Type type)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetAttribute
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Type[] GetGenericArguments(System.Type type)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** GetGenericArguments
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.Reflection.MemberInfo> GetTypeMembersWithAttribute(System.Type type)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetTypeMembersWithAttribute
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean HasAttribute(System.Reflection.MethodInfo methodInfo)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** Original Code from: https://github.com/dotnet/BenchmarkDotNet.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean HasBaseClass(System.Type type, System.Type baseClass)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** HasBaseClass
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean HasMethod(System.Type type, System.String methodName, System.Reflection.BindingFlags bindingFlags)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** HasMethod
* **Modified On:** 1/1/0001

### System.Boolean HasParameterlessConstructor(System.Type type)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** HasParameterlessConstructor
* **Modified On:** 1/1/0001

### System.Boolean HasProperty(System.Type type, System.String propertyName)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** HasProperty
* **Modified On:** 1/1/0001

### System.Boolean ImplementsInterface(System.Type type, System.Type interfaceType)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** ImplementsInterface
* **Modified On:** 1/1/0001

### System.Boolean IsAssignableTo(System.Type type, System.Type targetType)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** IsAssignableTo
* **Modified On:** 1/1/0001

### System.Boolean IsClosedGeneric(System.Type type)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** IsClosedGeneric
* **Modified On:** 1/1/0001

### System.Boolean IsEnumerable(System.Type type)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** IsEnumerable
* **Modified On:** 1/1/0001

### System.Boolean IsNullable(System.Type type)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** IsNullable
* **Modified On:** 1/1/0001

### System.Boolean IsOpenGeneric(System.Type type)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** IsOpenGeneric
* **Modified On:** 1/1/0001

### System.Boolean IsStatic(System.Reflection.PropertyInfo property)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** From .NET EF Core source.
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.TypeExtensions.<G>$6B6159A298CA62A8C577E514BE40E3DD

### System.Collections.ObjectModel.ReadOnlyCollection<System.Reflection.MethodInfo> GetAllAbstractMethods()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** GetAllAbstractMethods
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<System.Reflection.ConstructorInfo> GetAllConstructors()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** GetAllConstructors
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo> GetAllDeclaredFields()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetAllDeclaredFields
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo> GetAllDeclaredMethods()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetAllDeclaredMethods
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo> GetAllFields()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** GetAllFields
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.Reflection.MethodInfo> GetAllGenericMethods()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetAllGenericMethods
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo> GetAllMethods()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetAllMethods
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo> GetAllProperties()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetAllProperties
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.Reflection.MethodInfo> GetAllPublicMethods()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetAllPublicMethods
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.Reflection.MethodInfo> GetAllStaticMethods()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetAllStaticMethods
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### TAttribute GetAttribute()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetAttribute
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Type[] GetGenericArguments()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** GetGenericArguments
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.Reflection.MemberInfo> GetTypeMembersWithAttribute()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetTypeMembersWithAttribute
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean HasBaseClass(System.Type baseClass)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** HasBaseClass
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean HasMethod(System.String methodName, System.Reflection.BindingFlags bindingFlags)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** HasMethod
* **Modified On:** 1/1/0001

### System.Boolean HasParameterlessConstructor()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** HasParameterlessConstructor
* **Modified On:** 1/1/0001

### System.Boolean HasProperty(System.String propertyName)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** HasProperty
* **Modified On:** 1/1/0001

### System.Boolean ImplementsInterface(System.Type interfaceType)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** ImplementsInterface
* **Modified On:** 1/1/0001

### System.Boolean IsAssignableTo(System.Type targetType)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** IsAssignableTo
* **Modified On:** 1/1/0001

### System.Boolean IsClosedGeneric()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** IsClosedGeneric
* **Modified On:** 1/1/0001

### System.Boolean IsEnumerable()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** IsEnumerable
* **Modified On:** 1/1/0001

### System.Boolean IsNullable()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** IsNullable
* **Modified On:** 1/1/0001

### System.Boolean IsOpenGeneric()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** IsOpenGeneric
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Extensions.WebClientExtensions

### T ConvertFrom(System.Net.WebClient client, System.Uri url)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** ConvertFrom
* **Modified On:** 1/1/0001

*****
**Generated by Spargine - dotNetTips.com on 12/1/2026 1:02:25 PM UTC**
