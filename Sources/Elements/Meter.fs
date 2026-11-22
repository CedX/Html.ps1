namespace Belin.Html.Elements

open Belin.Html
open System
open System.Collections.Generic
open System.Management.Automation

/// Creates a new `meter` element.
[<Cmdlet(VerbsCommon.New, "HtmlMeterElement"); Alias("meter"); OutputType(typeof<string>)>]
type NewMeterElement() =
  inherit NewElement("meter", isVoid = false)

  /// The lower numeric bound of the high end of the measured range.
  [<Parameter>]
  member val High = Nullable<double>() with get, set

  /// The upper numeric bound of the low end of the measured range.
  [<Parameter>]
  member val Low = Nullable<double>() with get, set

  /// The upper numeric bound of the measured range.
  [<Parameter>]
  member val Max = Nullable<double>() with get, set

  /// The lower numeric bound of the measured range.
  [<Parameter>]
  member val Min = Nullable<double>() with get, set

  /// The optimal numeric value.
  [<Parameter>]
  member val Optimum = Nullable<double>() with get, set

  /// The current numeric value.
  [<Parameter>]
  member val Value = Nullable<double>() with get, set

  /// Populates the specified attribute collection with the element attributes.
  override this.RenderAttributes(attributes: Dictionary<string, objnull>) =
    base.RenderAttributes attributes
    match this.High with NullV -> () | NonNullV value -> attributes["high"] <- value
    match this.Low with NullV -> () | NonNullV value -> attributes["low"] <- value
    match this.Max with NullV -> () | NonNullV value -> attributes["max"] <- value
    match this.Min with NullV -> () | NonNullV value -> attributes["min"] <- value
    match this.Optimum with NullV -> () | NonNullV value -> attributes["optimum"] <- value
    match this.Value with NullV -> () | NonNullV value -> attributes["value"] <- value
