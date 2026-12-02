# DotNetTips.Spargine.10.Tester - 2026.10.12.2

## DotNetTips.Spargine.Tester.Data.Converters.DateOnlyConverter

### System.DateOnly Read(System.Text.Json.Utf8JsonReader& reader, System.Type typeToConvert, System.Text.Json.JsonSerializerOptions options)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** Read
* **Modified On:** 1/1/0001

### System.Void Write(System.Text.Json.Utf8JsonWriter writer, System.DateOnly value, System.Text.Json.JsonSerializerOptions options)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** Write
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Tester.Data.Converters.IsoDateTimeOffsetConverter

### System.DateTimeOffset Read(System.Text.Json.Utf8JsonReader& reader, System.Type typeToConvert, System.Text.Json.JsonSerializerOptions options)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** Read
* **Modified On:** 1/1/0001

### System.Void Write(System.Text.Json.Utf8JsonWriter writer, System.DateTimeOffset value, System.Text.Json.JsonSerializerOptions options)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** Write
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Tester.Data.Converters.RegionConverter

### System.Void Write(System.Text.Json.Utf8JsonWriter writer, DotNetTips.Spargine.Tester.Data.Region value, System.Text.Json.JsonSerializerOptions options)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** Write
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Tester.Data.Converters.TimeOnlyConverter

### System.TimeOnly Read(System.Text.Json.Utf8JsonReader& reader, System.Type typeToConvert, System.Text.Json.JsonSerializerOptions options)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** Read
* **Modified On:** 1/1/0001

### System.Void Write(System.Text.Json.Utf8JsonWriter writer, System.TimeOnly value, System.Text.Json.JsonSerializerOptions options)

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Description:** Write
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Tester.Data.CountryRepository

### System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Data.Models.Country> GetCountries()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetCountries
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Tester.Data.Models.Country GetCountry(DotNetTips.Spargine.Tester.Data.CountryName countryName)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetCountry
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Tester.Data.Models.Country GetCountry(System.String countryNameOrIso)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GetCountry
* **Documentation:** https://bit.ly/SpargineTester
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Tester.Extensions.AddressValidationExtensions

### Microsoft.Extensions.Options.ValidateOptionsResult Validate(DotNetTips.Spargine.Tester.Models.RefTypes.Address address)

* **Status:** New
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Validate
* **Modified On:** 1/1/0001

### Microsoft.Extensions.Options.ValidateOptionsResult Validate(DotNetTips.Spargine.Tester.Models.ValueTypes.Address address)

* **Status:** New
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Validate
* **Modified On:** 1/1/0001

### Microsoft.Extensions.Options.ValidateOptionsResult Validate(DotNetTips.Spargine.Tester.Models.RefTypes.AddressRecord address)

* **Status:** New
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Validate
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Tester.Extensions.PersonExtensions

*****
## DotNetTips.Spargine.Tester.Extensions.PersonExtensions.<G>$8CE121D0C326519C166F2930EF8E0D92<$T0, $T1>

### System.TimeSpan Age { get; set; }

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** get_Age
* **Modified On:** 1/1/0001

### System.String FullName { get; set; }

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** get_FullName
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Tester.Extensions.PersonValidationExtensions

### Microsoft.Extensions.Options.ValidateOptionsResult Validate(DotNetTips.Spargine.Tester.Models.RefTypes.Person person)

* **Status:** New
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Validate
* **Modified On:** 1/1/0001

### Microsoft.Extensions.Options.ValidateOptionsResult Validate(DotNetTips.Spargine.Tester.Models.ValueTypes.Person person)

* **Status:** New
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Validate
* **Modified On:** 1/1/0001

### Microsoft.Extensions.Options.ValidateOptionsResult Validate(DotNetTips.Spargine.Tester.Models.RefTypes.PersonRecord person)

* **Status:** New
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Validate
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Tester.Models.Common.AddressValidator

### Microsoft.Extensions.Options.ValidateOptionsResult Validate(System.String name, DotNetTips.Spargine.Tester.Models.ValueTypes.Address address)

* **Status:** New
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Validate
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Tester.Models.Common.ICoordinate

*****
## DotNetTips.Spargine.Tester.Models.Common.IPerson<TSelf, TAddress>

*****
## DotNetTips.Spargine.Tester.Models.Common.PersonValidator

### Microsoft.Extensions.Options.ValidateOptionsResult Validate(System.String name, DotNetTips.Spargine.Tester.Models.ValueTypes.Person person)

* **Status:** New
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Validate
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Tester.Models.Common.ValueAddressOptions

### DotNetTips.Spargine.Tester.Models.ValueTypes.Address Address { get; set; }

* **Status:** New
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** None
* **Description:** Address
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Tester.Models.Common.ValuePersonOptions

*****
## DotNetTips.Spargine.Tester.Models.RefTypes.Address

### System.String Address1 { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Address1
* **Modified On:** 1/1/0001

### System.String Address2 { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Address2
* **Modified On:** 1/1/0001

### System.String City { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** City
* **Modified On:** 1/1/0001

### System.String Country { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Country
* **Modified On:** 1/1/0001

### System.String CountyProvince { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** CountyProvince
* **Modified On:** 1/1/0001

### System.String Id { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Id
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Tester.Models.RefTypes.Address op_Implicit(DotNetTips.Spargine.Tester.Models.ValueTypes.Address& address)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Address Operator
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Tester.Models.RefTypes.Address op_Implicit(DotNetTips.Spargine.Tester.Models.RefTypes.AddressRecord& address)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Address Operator
* **Modified On:** 1/1/0001

### System.String Phone { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Phone
* **Modified On:** 1/1/0001

### System.String PostalCode { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** PostalCode
* **Modified On:** 1/1/0001

### System.String State { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** State
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Tester.Models.RefTypes.Address ToAddress(DotNetTips.Spargine.Tester.Models.RefTypes.AddressRecord& address)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** ToAddress
* **Modified On:** 1/1/0001

### System.String ToString()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** ToString
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Tester.Models.RefTypes.AddressRecord

### DotNetTips.Spargine.Tester.Models.RefTypes.AddressRecord (System.String id)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** AddressRecord
* **Modified On:** 1/1/0001

### System.String Address1 { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Address1
* **Modified On:** 1/1/0001

### System.String Address2 { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Address2
* **Modified On:** 1/1/0001

### System.String City { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** City
* **Modified On:** 1/1/0001

### System.Int32 CompareTo(DotNetTips.Spargine.Tester.Models.RefTypes.AddressRecord& other)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** CompareTo
* **Modified On:** 1/1/0001

### System.String Country { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Country
* **Modified On:** 1/1/0001

### System.String CountyProvince { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** CountyProvince
* **Modified On:** 1/1/0001

### System.Boolean Equals(DotNetTips.Spargine.Tester.Models.RefTypes.AddressRecord& other)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Equals
* **Modified On:** 1/1/0001

### System.String Id { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Id
* **Modified On:** 1/1/0001

### System.Boolean op_GreaterThan(DotNetTips.Spargine.Tester.Models.RefTypes.AddressRecord& left, DotNetTips.Spargine.Tester.Models.RefTypes.AddressRecord& right)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Modified By:** UNKNOWN
* **Modified On:** 1/1/0001

### System.Boolean op_GreaterThanOrEqual(DotNetTips.Spargine.Tester.Models.RefTypes.AddressRecord& left, DotNetTips.Spargine.Tester.Models.RefTypes.AddressRecord& right)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Modified By:** UNKNOWN
* **Modified On:** 1/1/0001

### System.Boolean op_LessThan(DotNetTips.Spargine.Tester.Models.RefTypes.AddressRecord& left, DotNetTips.Spargine.Tester.Models.RefTypes.AddressRecord& right)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Modified By:** UNKNOWN
* **Modified On:** 1/1/0001

### System.Boolean op_LessThanOrEqual(DotNetTips.Spargine.Tester.Models.RefTypes.AddressRecord& left, DotNetTips.Spargine.Tester.Models.RefTypes.AddressRecord& right)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Modified By:** UNKNOWN
* **Modified On:** 1/1/0001

### System.String Phone { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Phone
* **Modified On:** 1/1/0001

### System.String PostalCode { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** PostalCode
* **Modified On:** 1/1/0001

### System.String State { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** State
* **Modified On:** 1/1/0001

### System.Int32 System.IComparable.CompareTo(System.Object obj)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** CompareTo
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Tester.Models.RefTypes.AddressRecord ToAddress(DotNetTips.Spargine.Tester.Models.RefTypes.Address& address)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** ToAddress
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Tester.Models.RefTypes.AddressRecord ToAddress(DotNetTips.Spargine.Tester.Models.ValueTypes.Address& address)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** ToAddress
* **Modified On:** 1/1/0001

### System.String ToString()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** ToString
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Tester.Models.RefTypes.Comparers.PersonComparerByIdThenLastName

*****
## DotNetTips.Spargine.Tester.Models.RefTypes.Comparers.PersonComparerByLastName

*****
## DotNetTips.Spargine.Tester.Models.RefTypes.Comparers.PersonComparerByLastNameThenFirstName

### System.Int32 Compare(DotNetTips.Spargine.Tester.Models.RefTypes.Person x, DotNetTips.Spargine.Tester.Models.RefTypes.Person y)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Description:** Compare
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Tester.Models.RefTypes.Comparers.PersonEqualityComparerByEmail

### System.Boolean Equals(DotNetTips.Spargine.Tester.Models.RefTypes.Person x, DotNetTips.Spargine.Tester.Models.RefTypes.Person y)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Description:** Equals
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Tester.Models.RefTypes.Comparers.PersonRecordEqualityComparerByEmail

### System.Boolean Equals(DotNetTips.Spargine.Tester.Models.RefTypes.PersonRecord x, DotNetTips.Spargine.Tester.Models.RefTypes.PersonRecord y)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Description:** Equals
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Tester.Models.RefTypes.Coordinate

### System.Int32 CompareTo(System.Object obj)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** CompareTo
* **Modified On:** 1/1/0001

### System.Int32 CompareTo(DotNetTips.Spargine.Tester.Models.RefTypes.Coordinate other)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** CompareTo
* **Modified On:** 1/1/0001

### System.Boolean Equals(DotNetTips.Spargine.Tester.Models.RefTypes.Coordinate other)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Equals
* **Modified On:** 1/1/0001

### System.Boolean Equals(System.Object obj)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Equals
* **Modified On:** 1/1/0001

### System.Int32 GetHashCode()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** GetHashCode
* **Modified On:** 1/1/0001

### System.String ToString()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** ToString
* **Modified On:** 1/1/0001

### System.Int32 X { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** X
* **Modified On:** 1/1/0001

### System.Int32 Y { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Y
* **Modified On:** 1/1/0001

### System.Int32 Z { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Z
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Tester.Models.RefTypes.Person

### DotNetTips.Spargine.Tester.Models.RefTypes.Person (System.String email, System.String id)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** IPerson
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.Collection<DotNetTips.Spargine.Tester.Models.RefTypes.Address> Addresses { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Addresses
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.Collection<DotNetTips.Spargine.Tester.Models.RefTypes.Address> AddressesSerialization { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** AddressesSerialization
* **Modified On:** 1/1/0001

### System.Nullable<System.DateTimeOffset> BornOn { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** BornOn
* **Modified On:** 1/1/0001

### System.String CellPhone { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** CellPhone
* **Modified On:** 1/1/0001

### System.String Email { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Email
* **Modified On:** 1/1/0001

### System.String FirstName { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** FirstName
* **Modified On:** 1/1/0001

### System.String Id { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Id
* **Modified On:** 1/1/0001

### System.String LastName { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** LastName
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Tester.Models.RefTypes.Person op_Implicit(DotNetTips.Spargine.Tester.Models.ValueTypes.Person& person)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Person Operator
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Tester.Models.RefTypes.Person op_Implicit(DotNetTips.Spargine.Tester.Models.RefTypes.PersonRecord& person)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Address Operator
* **Modified On:** 1/1/0001

### System.String Phone { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Phone
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Tester.Models.RefTypes.Person ToPerson(DotNetTips.Spargine.Tester.Models.ValueTypes.Person& person)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** ToPerson
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Tester.Models.RefTypes.Person ToPerson(DotNetTips.Spargine.Tester.Models.RefTypes.PersonRecord& person)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** ToPerson
* **Modified On:** 1/1/0001

### System.String ToString()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** ToString
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Tester.Models.RefTypes.PersonRecord

### DotNetTips.Spargine.Tester.Models.RefTypes.PersonRecord (System.String email, System.String id)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** PersonRecord
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.Collection<DotNetTips.Spargine.Tester.Models.RefTypes.AddressRecord> Addresses { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Addresses
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.Collection<DotNetTips.Spargine.Tester.Models.RefTypes.AddressRecord> AddressesSerialization { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** AddressesSerialization
* **Modified On:** 1/1/0001

### System.Nullable<System.DateTimeOffset> BornOn { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** BornOn
* **Modified On:** 1/1/0001

### System.String CellPhone { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** CellPhone
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Tester.Models.RefTypes.PersonRecord Create(System.String id, System.String email, System.String firstName, System.String lastName, System.Nullable<System.DateTimeOffset> bornOn, System.Collections.ObjectModel.Collection<DotNetTips.Spargine.Tester.Models.RefTypes.AddressRecord> addresses, System.String cellPhone, System.String phone)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Description:** Create
* **Modified On:** 1/1/0001

### System.String Email { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Email
* **Modified On:** 1/1/0001

### System.String FirstName { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** FirstName
* **Modified On:** 1/1/0001

### System.String Id { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Id
* **Modified On:** 1/1/0001

### System.String LastName { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** LastName
* **Modified On:** 1/1/0001

### System.Boolean op_GreaterThan(DotNetTips.Spargine.Tester.Models.RefTypes.PersonRecord& left, DotNetTips.Spargine.Tester.Models.RefTypes.PersonRecord& right)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Modified By:** UNKNOWN
* **Modified On:** 1/1/0001

### System.Boolean op_GreaterThanOrEqual(DotNetTips.Spargine.Tester.Models.RefTypes.PersonRecord& left, DotNetTips.Spargine.Tester.Models.RefTypes.PersonRecord& right)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Modified By:** UNKNOWN
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Tester.Models.RefTypes.PersonRecord op_Implicit(DotNetTips.Spargine.Tester.Models.RefTypes.Person& person)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** PersonRecord Operator
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Tester.Models.RefTypes.PersonRecord op_Implicit(DotNetTips.Spargine.Tester.Models.ValueTypes.Person& person)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** PersonRecord Operator
* **Modified On:** 1/1/0001

### System.Boolean op_LessThan(DotNetTips.Spargine.Tester.Models.RefTypes.PersonRecord& left, DotNetTips.Spargine.Tester.Models.RefTypes.PersonRecord& right)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Modified By:** UNKNOWN
* **Modified On:** 1/1/0001

### System.Boolean op_LessThanOrEqual(DotNetTips.Spargine.Tester.Models.RefTypes.PersonRecord& left, DotNetTips.Spargine.Tester.Models.RefTypes.PersonRecord& right)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Modified By:** UNKNOWN
* **Modified On:** 1/1/0001

### System.String Phone { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Phone
* **Modified On:** 1/1/0001

### System.Int32 System.IComparable.CompareTo(System.Object obj)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** CompareTo
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Tester.Models.RefTypes.PersonRecord ToPersonRecord(DotNetTips.Spargine.Tester.Models.RefTypes.Person& person)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** ToPersonRecord
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Tester.Models.RefTypes.PersonRecord ToPersonRecord(DotNetTips.Spargine.Tester.Models.ValueTypes.Person& person)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** ToPersonRecord
* **Modified On:** 1/1/0001

### System.String ToString()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** ToString
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Tester.Models.RefTypes.SerializerContexts.PersonRecordJsonSerializerContext

*****
## DotNetTips.Spargine.Tester.Models.RefTypes.SerializerContexts.PersonRefJsonSerializerContext

*****
## DotNetTips.Spargine.Tester.Models.ValueTypes.Address

### DotNetTips.Spargine.Tester.Models.ValueTypes.Address (System.String id)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Address
* **Modified On:** 1/1/0001

### System.String Address1 { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Address1
* **Modified On:** 1/1/0001

### System.String Address2 { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Address2
* **Modified On:** 1/1/0001

### System.String City { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** City
* **Modified On:** 1/1/0001

### System.String Country { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Country
* **Modified On:** 1/1/0001

### System.String CountyProvince { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** CountyProvince
* **Modified On:** 1/1/0001

### System.String Id { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Id
* **Modified On:** 1/1/0001

### System.String Phone { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Phone
* **Modified On:** 1/1/0001

### System.String PostalCode { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** PostalCode
* **Modified On:** 1/1/0001

### System.String State { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** State
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Tester.Models.ValueTypes.Address ToAddress(DotNetTips.Spargine.Tester.Models.RefTypes.AddressRecord& address)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** ToAddress
* **Modified On:** 1/1/0001

### System.String ToString()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** ToString
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Tester.Models.ValueTypes.Comparers.PersonComparerByIdThenLastName

*****
## DotNetTips.Spargine.Tester.Models.ValueTypes.Comparers.PersonComparerByLastName

### System.Int32 Compare(DotNetTips.Spargine.Tester.Models.ValueTypes.Person x, DotNetTips.Spargine.Tester.Models.ValueTypes.Person y)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Description:** Compare
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Tester.Models.ValueTypes.Comparers.PersonComparerByLastNameThenFirstName

### System.Int32 Compare(DotNetTips.Spargine.Tester.Models.ValueTypes.Person x, DotNetTips.Spargine.Tester.Models.ValueTypes.Person y)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Description:** Compare
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Tester.Models.ValueTypes.Comparers.PersonEqualityComparer

### System.Boolean Equals(DotNetTips.Spargine.Tester.Models.ValueTypes.Person x, DotNetTips.Spargine.Tester.Models.ValueTypes.Person y)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Description:** Equals
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Tester.Models.ValueTypes.Comparers.PersonEqualityComparerByEmail

### System.Boolean Equals(DotNetTips.Spargine.Tester.Models.ValueTypes.Person x, DotNetTips.Spargine.Tester.Models.ValueTypes.Person y)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Description:** Equals
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Tester.Models.ValueTypes.Coordinate

### System.Int32 CompareTo(System.Object obj)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** CompareTo
* **Modified On:** 1/1/0001

### System.Int32 CompareTo(DotNetTips.Spargine.Tester.Models.ValueTypes.Coordinate other)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** CompareTo
* **Modified On:** 1/1/0001

### System.Boolean Equals(System.Object obj)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Equals
* **Modified On:** 1/1/0001

### System.Boolean Equals(DotNetTips.Spargine.Tester.Models.ValueTypes.Coordinate other)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Equals
* **Modified On:** 1/1/0001

### System.Int32 GetHashCode()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** GetHashCode
* **Modified On:** 1/1/0001

### System.Boolean op_Equality(DotNetTips.Spargine.Tester.Models.ValueTypes.Coordinate cord1, DotNetTips.Spargine.Tester.Models.ValueTypes.Coordinate cord2)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Modified By:** UNKNOWN
* **Modified On:** 1/1/0001

### System.Boolean op_GreaterThan(DotNetTips.Spargine.Tester.Models.ValueTypes.Coordinate left, DotNetTips.Spargine.Tester.Models.ValueTypes.Coordinate right)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Modified By:** UNKNOWN
* **Modified On:** 1/1/0001

### System.Boolean op_GreaterThanOrEqual(DotNetTips.Spargine.Tester.Models.ValueTypes.Coordinate left, DotNetTips.Spargine.Tester.Models.ValueTypes.Coordinate right)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Modified By:** UNKNOWN
* **Modified On:** 1/1/0001

### System.Boolean op_Inequality(DotNetTips.Spargine.Tester.Models.ValueTypes.Coordinate cord1, DotNetTips.Spargine.Tester.Models.ValueTypes.Coordinate cord2)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Modified By:** UNKNOWN
* **Modified On:** 1/1/0001

### System.Boolean op_LessThan(DotNetTips.Spargine.Tester.Models.ValueTypes.Coordinate left, DotNetTips.Spargine.Tester.Models.ValueTypes.Coordinate right)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Modified By:** UNKNOWN
* **Modified On:** 1/1/0001

### System.Boolean op_LessThanOrEqual(DotNetTips.Spargine.Tester.Models.ValueTypes.Coordinate left, DotNetTips.Spargine.Tester.Models.ValueTypes.Coordinate right)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Modified By:** UNKNOWN
* **Modified On:** 1/1/0001

### System.String ToString()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** ToString
* **Modified On:** 1/1/0001

### System.Int32 X { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** X
* **Modified On:** 1/1/0001

### System.Int32 Y { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Y
* **Modified On:** 1/1/0001

### System.Int32 Z { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Z
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Tester.Models.ValueTypes.Person

### DotNetTips.Spargine.Tester.Models.ValueTypes.Person (System.String email, System.String id)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Person
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.Collection<DotNetTips.Spargine.Tester.Models.ValueTypes.Address> Addresses { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Addresses
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.Collection<DotNetTips.Spargine.Tester.Models.ValueTypes.Address> AddressesSerialization { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** AddressesSerialization
* **Modified On:** 1/1/0001

### System.Nullable<System.DateTimeOffset> BornOn { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** BornOn
* **Modified On:** 1/1/0001

### System.String CellPhone { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** CellPhone
* **Modified On:** 1/1/0001

### System.String Email { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Email
* **Modified On:** 1/1/0001

### System.String FirstName { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** FirstName
* **Modified On:** 1/1/0001

### System.String Id { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Id
* **Modified On:** 1/1/0001

### System.String LastName { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** LastName
* **Modified On:** 1/1/0001

### System.String Phone { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** Phone
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Tester.Models.ValueTypes.Person ToPerson(DotNetTips.Spargine.Tester.Models.RefTypes.PersonRecord& person)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Description:** ToPerson
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Tester.Models.ValueTypes.Person ToPerson(DotNetTips.Spargine.Tester.Models.RefTypes.Person& person)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Description:** ToPerson
* **Modified On:** 1/1/0001

### System.String ToString()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** ToString
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Tester.Models.ValueTypes.SerializerContexts.PersonValJsonSerializerContext

*****
## DotNetTips.Spargine.Tester.PersonData

### DotNetTips.Spargine.Tester.PersonData (System.DateTimeOffset bornOn, System.String cellPhone, DotNetTips.Spargine.Tester.Data.Models.Country country, System.String email, System.String firstName, System.String lastName, System.String phone)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** PersonData
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Tester.PersonName

### DotNetTips.Spargine.Tester.PersonName ()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** PersonName
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Tester.PersonName (System.String firstName, System.String lastName)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** PersonName
* **Modified On:** 1/1/0001

### System.String FirstName { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** FirstName
* **Modified On:** 1/1/0001

### System.String LastName { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Description:** LastName
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Tester.RandomCreditCardNumberGenerator

### System.String GetCreditCardNumber()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Description:** GetCreditCardNumber
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.String> GetCreditCardNumbers(System.Int32 count)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Description:** GetCreditCardNumbers
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Tester.RandomData

### System.Void AppendPostalCodeFormatChar(System.Text.StringBuilder sb, System.Char character)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** AppendPostalCodeFormatChar
* **Modified On:** 1/1/0001

### System.Void ApplyCityReplacement(System.Text.StringBuilder sb, System.String format, DotNetTips.Spargine.Tester.Data.Models.City city)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** ApplyCityReplacement
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Tester.RandomData.AddressComponents BuildAddressComponents(DotNetTips.Spargine.Tester.Data.Models.Country country, System.Int32 addressLength, System.Int32 countyProvinceLength)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** BuildAddressComponents
* **Modified On:** 1/1/0001

### System.ValueTuple<System.Int32[], System.Int32> ComputeWordLengths(System.Int32 count, System.Int32 minLength, System.Int32 maxLength)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** ComputeWordLengths
* **Modified On:** 1/1/0001

### System.Void FillPostalCodeFromFormat(System.Text.StringBuilder sb, System.String format)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** FillPostalCodeFromFormat
* **Modified On:** 1/1/0001

### System.Void FillWordChars(System.Span<System.Char> chars, System.ReadOnlySpan<System.Byte> randomBytes, System.Char minCharacter, System.Int32 range)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** FillWordChars
* **Modified On:** 1/1/0001

### TAddress GenerateAddress(DotNetTips.Spargine.Tester.Data.Models.Country country, System.Int32 addressLength, System.Int32 countyProvinceLength)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateAddress
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.Collection<TAddress> GenerateAddressCollection(System.Int32& count, System.Int32& addressLength, System.Int32& countyProvinceLength)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** None
* **Author:** David McCarter
* **Description:** GenerateAddressCollection
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.Collection<TAddress> GenerateAddressCollection(DotNetTips.Spargine.Tester.Data.Models.Country country, System.Int32 count, System.Int32 addressLength, System.Int32 countyProvinceLength)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateAddressCollection
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Boolean GenerateBoolean()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** GenerateBoolean
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Byte[] GenerateByteArray(System.Int32 count)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateByteArray
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Char GenerateCharacter()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateCharacter
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Char GenerateCharacter(System.Char minValue, System.Char maxValue)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateCharacter
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String GenerateCompanyName()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** GenerateCompanyName
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### T GenerateCoordinate()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateCoordinate
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<T> GenerateCoordinateCollection(System.Int32 count)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateCoordinateCollection
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String GenerateCreditCard()

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateCreditCard
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.String> GenerateCreditCards(System.Int32 count)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateCreditCard
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Decimal GenerateCurrencyAmount(System.Decimal minValue, System.Decimal maxValue)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** GenerateCurrencyAmount
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.DateOnly GenerateDateOnly(System.Nullable<System.DateOnly> minValue, System.Nullable<System.DateOnly> maxValue)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** GenerateDateOnly
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.DateTimeOffset GenerateDateTimeOffset(System.Nullable<System.DateTimeOffset> minValue, System.Nullable<System.DateTimeOffset> maxValue)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** GenerateDateTimeOffset
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Decimal GenerateDecimal(System.Decimal& minValue, System.Decimal& maxValue, System.Int32 decimalPlaces)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateDecimal
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String GenerateDomainExtension()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateDomainExtension
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String GenerateEmailAddress()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateEmailAddress
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### TEnum GenerateEnum()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** GenerateEnum
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.String GenerateFile(System.String fileName, System.Int32 fileLength)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateFile
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.ValueTuple<System.String, System.Collections.ObjectModel.ReadOnlyCollection<System.String>> GenerateFiles(System.Int32 count, System.Int32 fileLength, System.String fileExtension)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateFiles
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.String> GenerateFiles(System.String path, System.Int32 count, System.Int32 fileLength)

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateFiles
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String GenerateFirstName()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateFirstName
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Guid GenerateGuid()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** GenerateGuid
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.String GenerateHashString(System.Int32 length)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** GenerateHashString
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.Int32 GenerateInteger(System.Int32& min, System.Int32 max)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateInteger
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String GenerateIPv4Address()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** GenerateIPv4Address
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.String GenerateIPv6Address()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** GenerateIPv6Address
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.String GenerateJsonObject(System.Int32 propertyCount)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** GenerateJsonObject
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.String GenerateKey()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** None
* **Author:** David McCarter
* **Description:** GenerateKey
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String GenerateLastName()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateLastName
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Byte[] GenerateNonZeroByteArray(System.Int32 count)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateNonZeroByteArray
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String GenerateNumber(System.Int32 length)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateNumber
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String GenerateParagraph(System.Int32 sentenceCount, System.Int32 wordsPerSentence)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** GenerateParagraph
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### TPerson GeneratePerson(System.Int32& addressCount, System.Int32& addressLength, System.Int32& countyProvinceLength)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GeneratePerson
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Tester.PersonName GeneratePersonNameInternal()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** GeneratePersonNameInternal
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.PersonName> GeneratePersonNames(System.Int32 count)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GeneratePersonNames
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Tester.Models.RefTypes.PersonRecord GeneratePersonRecord(System.Int32 addressCount, System.Int32& addressLength, System.Int32& countyProvinceLength)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** GeneratePersonRecord
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.PersonRecord> GeneratePersonRecordCollection(System.Int32 count)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GeneratePersonRecordCollection
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Tester.Models.RefTypes.Person GeneratePersonRef(System.Int32 addressCount, System.Int32 addressLength, System.Int32 countyProvinceLength)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GeneratePersonRef
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.RefTypes.Person> GeneratePersonRefCollection(System.Int32 count)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GeneratePersonRefCollection
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Tester.Models.ValueTypes.Person GeneratePersonVal(System.Int32 addressCount, System.Int32 addressLength, System.Int32 countyProvinceLength)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GeneratePersonVal
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<DotNetTips.Spargine.Tester.Models.ValueTypes.Person> GeneratePersonValCollection(System.Int32 count)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GeneratePersonValCollection
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String GeneratePhoneNumber(DotNetTips.Spargine.Tester.Data.Models.Country country, System.Boolean includeCountryCode)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GeneratePhoneNumber
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String GeneratePhoneNumber(DotNetTips.Spargine.Tester.Data.CountryName countryName, System.Boolean includeCountryCode)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GeneratePhoneNumber
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String GenerateRandomFileName(System.Int32 fileNameLength, System.String extension)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateRandomFileName
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String GenerateRandomFileName(System.String path, System.Int32 fileNameLength, System.String extension)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateRandomFileName
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.ValueTuple<DotNetTips.Spargine.Tester.Data.Models.Country, DotNetTips.Spargine.Tester.Data.Models.State, DotNetTips.Spargine.Tester.Data.Models.City> GenerateRandomLocationData()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** GenerateRandomLocationData
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Tester.PersonData GenerateRandomPersonData()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** GenerateRandomPersonData
* **Modified On:** 1/1/0001

### System.ValueTuple<System.String, System.String> GenerateRandomPersonName()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** GenerateRandomLocationData
* **Modified On:** 1/1/0001

### System.String GenerateRelativeUrl()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateRelativeUrl
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String GenerateSentence(System.Int32 wordCount)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** GenerateSentence
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.String GenerateTempFile(System.Int32 fileLength)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateTempFile
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.TimeOnly GenerateTimeOnly(System.Nullable<System.TimeOnly> minValue, System.Nullable<System.TimeOnly> maxValue)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** GenerateTimeOnly
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.TimeSpan GenerateTimeSpan(System.Nullable<System.TimeSpan> minValue, System.Nullable<System.TimeSpan> maxValue)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** Copilot Agent
* **Description:** GenerateTimeSpan
* **Modified By:** Copilot Agent
* **Modified On:** 1/1/0001

### System.String GenerateUrl()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateUrl
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String GenerateUrlFragment()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateUrlFragment
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String GenerateUrlHostName()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateUrlHostName
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String GenerateUrlHostNameNoProtocol()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateUrlHostNameNoProtocol
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String GenerateUrlHostNameNoSubDomain()

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateUrlHostNameNoSubDomain
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String GenerateWord(System.Int32 length)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateWord
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String GenerateWord(System.Int32 minLength, System.Int32 maxLength)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateWord
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String GenerateWord(System.Int32 length, System.Char minCharacter, System.Char maxCharacter)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateWord
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.String GenerateWord(System.Int32 minLength, System.Int32 maxLength, System.Char minCharacter, System.Char maxCharacter)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateWord
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.Collections.ObjectModel.ReadOnlyCollection<System.String> GenerateWords(System.Int32 count, System.Int32 minLength, System.Int32 maxLength)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** GenerateWords
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### DotNetTips.Spargine.Tester.Data.Models.City GetCityFromState(DotNetTips.Spargine.Tester.Data.Models.State state)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** GetCityFromState
* **Modified On:** 1/1/0001

### System.String GetCityName(DotNetTips.Spargine.Tester.Data.Models.City city)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** GetCityName
* **Modified On:** 1/1/0001

### System.Int32 GetCountryPhoneLength(DotNetTips.Spargine.Tester.Data.Models.Country country)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** GetCountryPhoneLength
* **Modified On:** 1/1/0001

### System.String GetPhoneCode(DotNetTips.Spargine.Tester.Data.Models.Country country)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** GetPhoneCode
* **Modified On:** 1/1/0001

### System.String GetPhoneCodeString(DotNetTips.Spargine.Tester.Data.Models.Country country)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** GetPhoneCodeString
* **Modified On:** 1/1/0001

### System.String GetStateName(DotNetTips.Spargine.Tester.Data.Models.State state)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** GetStateName
* **Modified On:** 1/1/0001

### System.String LongTestString { get; set; }

* **Status:** Available
* **Optimization Status:** None
* **BenchMarkStatus:** None
* **Unit Test Status:** Completed
* **Author:** David McCarter
* **Description:** LongTestString
* **Modified By:** David McCarter
* **Modified On:** 1/1/0001

### System.ValueTuple<DotNetTips.Spargine.Tester.Data.Models.State, DotNetTips.Spargine.Tester.Data.Models.City> PickStateAndCity(DotNetTips.Spargine.Tester.Data.Models.Country country)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Not Required
* **Description:** PickStateAndCity
* **Modified On:** 1/1/0001

*****
## DotNetTips.Spargine.Tester.UnitTester

### System.Int32 CleanupOutputDirectory(System.String searchPattern)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Description:** CleanupOutputDirectory
* **Modified On:** 1/1/0001

### System.TimeSpan MeasureAction(System.Action action, System.Boolean printResult, System.String methodName)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Description:** MeasureAction
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.TimeSpan> MeasureActionAsync(System.Func<System.Threading.Tasks.Task> asyncAction, System.Boolean printResult, System.String methodName)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Description:** MeasureActionAsync
* **Modified On:** 1/1/0001

### System.String OutputDirectory { get; set; }

* **Status:** Available
* **Optimization Status:** Not Required
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Description:** OutputDirectory
* **Modified On:** 1/1/0001

### System.Void PrintToDebug(System.String input, System.String methodName)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Description:** PrintToDebug
* **Modified On:** 1/1/0001

### System.Void PrintToDebug(System.Collections.Generic.IEnumerable<T> collection, System.Func<System.Reflection.PropertyInfo, System.Boolean> propertySelector, System.String methodName)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Description:** PrintToDebug
* **Modified On:** 1/1/0001

### System.Void PrintToDebug(T input, System.Func<System.Reflection.PropertyInfo, System.Boolean> propertySelector, System.String methodName)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Description:** PrintToDebug
* **Modified On:** 1/1/0001

### System.String SaveAsJsonToFile(T input, System.String methodName)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Description:** SaveAsJsonToFile
* **Modified On:** 1/1/0001

### System.String SaveToFile(System.String input, System.String methodName)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Description:** SaveToFile
* **Modified On:** 1/1/0001

### System.String SaveToFile(System.String input, System.IO.DirectoryInfo directory, System.String methodName)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** SaveToFile
* **Modified On:** 1/1/0001

### System.String SaveToFile(System.Collections.Generic.IEnumerable<T> collection, System.Func<System.Reflection.PropertyInfo, System.Boolean> propertySelector, System.String methodName)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** SaveToFile
* **Modified On:** 1/1/0001

### System.String SaveToFile(T input, System.Func<System.Reflection.PropertyInfo, System.Boolean> propertySelector, System.String methodName)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Description:** SaveToFile
* **Modified On:** 1/1/0001

### System.String SaveToFile(T input, System.Func<System.Reflection.PropertyInfo, System.Boolean> propertySelector, System.IO.DirectoryInfo directory, System.String methodName)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Description:** SaveToFile
* **Modified On:** 1/1/0001

### System.String SaveToFile(System.Collections.Generic.IEnumerable<T> collection, System.Func<System.Reflection.PropertyInfo, System.Boolean> propertySelector, System.IO.DirectoryInfo directory, System.String methodName)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** SaveToFile
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.String> SaveToFileAsync(System.String input, System.String methodName)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Description:** SaveToFileAsync
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.String> SaveToFileAsync(System.Collections.Generic.IEnumerable<T> collection, System.Func<System.Reflection.PropertyInfo, System.Boolean> propertySelector, System.String methodName)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** SaveToFileAsync
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.String> SaveToFileAsync(T input, System.Func<System.Reflection.PropertyInfo, System.Boolean> propertySelector, System.String methodName)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Not Required
* **Unit Test Status:** Completed
* **Description:** SaveToFileAsync
* **Modified On:** 1/1/0001

### System.Threading.Tasks.Task<System.String> SaveToFileAsync(System.Collections.Generic.IEnumerable<T> collection, System.Func<System.Reflection.PropertyInfo, System.Boolean> propertySelector, System.IO.DirectoryInfo directory, System.String methodName)

* **Status:** Available
* **Optimization Status:** Completed
* **BenchMarkStatus:** Completed
* **Unit Test Status:** Completed
* **Description:** SaveToFileAsync
* **Modified On:** 1/1/0001

*****
**Generated by Spargine - dotNetTips.com on 12/2/2026 4:10:27 PM UTC**
