namespace Belin.Html.Elements

open Belin.Html
open System
open System.Collections.Generic
open System.Management.Automation

/// Creates a new `progress` element.
[<Cmdlet(VerbsCommon.New, "HtmlProgressElement"); Alias("progress"); OutputType(typeof<string>)>]
type NewProgressElement() =
  inherit NewElement("progress", isVoid = false)

  /// Describes how much work the task requires.
  [<Parameter; ValidateRange(ValidateRangeKind.NonNegative)>]
  member val Max = Nullable<double>() with get, set

  /// Specifies how much of the task that has been completed.
  [<Parameter; ValidateRange(ValidateRangeKind.NonNegative)>]
  member val Value = Nullable<double>() with get, set

  /// Populates the specified attribute collection with the element attributes.
  override this.RenderAttributes(attributes: Dictionary<string, objnull>) =
    base.RenderAttributes attributes
    match this.Max with NullV -> () | NonNullV value -> attributes["max"] <- value
    match this.Value with NullV -> () | NonNullV value -> attributes["value"] <- value
