using System.Text.Json.Serialization;
using GameService.Model.Fields;

namespace GameService.Serialization;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "fieldType")]
[JsonDerivedType(typeof(GoField), nameof(GoField))]
[JsonDerivedType(typeof(CityField), nameof(CityField))]
[JsonDerivedType(typeof(UtilityField), nameof(UtilityField))]
[JsonDerivedType(typeof(NationalParkField), nameof(NationalParkField))]
[JsonDerivedType(typeof(TaxField), nameof(TaxField))]
[JsonDerivedType(typeof(CardField), nameof(CardField))]
[JsonDerivedType(typeof(JailField), nameof(JailField))]
[JsonDerivedType(typeof(GoToJailField), nameof(GoToJailField))]
[JsonDerivedType(typeof(FreeParkingField), nameof(FreeParkingField))]
public partial class Field { }