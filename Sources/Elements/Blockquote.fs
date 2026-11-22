namespace Belin.Html.Elements

open Belin.Html
open System
open System.Collections.Generic
open System.Management.Automation

/// Creates a new `blockquote` element.
[<Cmdlet(VerbsCommon.New, "HtmlBlockquoteElement"); Alias("blockquote"); OutputType(typeof<string>)>]
type NewBlockquoteElement() =
  inherit NewElement("blockquote", isVoid = false)

  /// A URL that designates a source document or message for the information quoted.
  [<Parameter>]
  member val Cite: Uri | null = null with get, set

  /// Populates the specified attribute collection with the element attributes.
  override this.RenderAttributes(attributes: Dictionary<string, objnull>) =
    base.RenderAttributes attributes
    match this.Cite with Null -> () | NonNull value -> attributes["cite"] <- value
