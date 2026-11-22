namespace Belin.Html.Elements

open Belin.Html
open System
open System.Collections.Generic
open System.Management.Automation

/// Creates a new `li` element.
[<Cmdlet(VerbsCommon.New, "HtmlLiElement"); Alias("li"); OutputType(typeof<string>)>]
type NewLiElement() =
  inherit NewElement("li", isVoid = false)

  /// The ordinal value of the list item as defined by the `ol` element.
  [<Parameter>]
  member val Value = Nullable<int>() with get, set

  /// Populates the specified attribute collection with the element attributes.
  override this.RenderAttributes(attributes: Dictionary<string, objnull>) =
    base.RenderAttributes attributes
    match this.Value with NullV -> () | NonNullV value -> attributes["value"] <- value
