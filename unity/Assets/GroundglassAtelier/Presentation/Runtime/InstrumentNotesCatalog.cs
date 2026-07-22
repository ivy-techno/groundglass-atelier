namespace GroundglassAtelier.Presentation.Runtime
{
    public readonly struct InstrumentNote
    {
        public InstrumentNote(
            string title,
            string period,
            string definition,
            string setting,
            string sourceLabel,
            string sourceUrl,
            string imageResource = "")
        {
            Title = title;
            Period = period;
            Definition = definition;
            Setting = setting;
            SourceLabel = sourceLabel;
            SourceUrl = sourceUrl;
            ImageResource = imageResource;
        }

        public string Title { get; }
        public string Period { get; }
        public string Definition { get; }
        public string Setting { get; }
        public string SourceLabel { get; }
        public string SourceUrl { get; }
        public string ImageResource { get; }

        public string DisplayText =>
            "Period  /  " + Period + "\n\n" +
            "Definition  /  " + Definition + "\n\n" +
            "Typical setting  /  " + Setting + "\n\n" +
            "Source  /  " + SourceLabel;
    }

    /// <summary>
    /// Short, source-led introductions. Dates distinguish a securely documented
    /// introduction from a practice that developed across a longer period.
    /// Optional image resources remain empty until redistribution rights and
    /// attribution are recorded alongside the imported asset.
    /// </summary>
    public static class InstrumentNotesCatalog
    {
        public static bool TryGet(InstrumentChoice choice, out InstrumentNote note)
        {
            switch (choice)
            {
                case InstrumentChoice.DirectView:
                    note = new InstrumentNote(
                        "Ground-glass screen",
                        "Established in nineteenth-century view-camera practice",
                        "A translucent, finely roughened screen receives the lens image so it can be composed and focused before the sensitive plate or film is inserted.",
                        "Photographic studios, field cameras and architectural photography, often viewed beneath a dark cloth.",
                        "Museums Victoria, View camera, c. 1895",
                        "https://collections.museumsvictoria.com.au/items/398587");
                    return true;

                case InstrumentChoice.CameraLucida:
                    note = new InstrumentNote(
                        "Camera Lucida",
                        "Patented by William Hyde Wollaston in 1806; named in 1807",
                        "A prism lets the eye see the subject and drawing surface together, supporting placement and proportion without projecting an image onto the paper.",
                        "Outdoor and studio sketching; later also scientific and microscope illustration.",
                        "Smithsonian, Camera Lucida",
                        "https://www.si.edu/object/camera-lucida%3Anmah_1184286");
                    return true;

                case InstrumentChoice.CameraObscura:
                    note = new InstrumentNote(
                        "Camera Obscura",
                        "The principle was known in antiquity and examined in detail by Ibn al-Haytham around 1027; artists' forms developed later",
                        "Light entering a dark room or box through a small opening forms an inverted view on the opposite surface. Lenses and mirrors later made the image easier to inspect or trace.",
                        "Optical study, darkened rooms and portable drawing boxes used indoors or in the landscape.",
                        "Wellcome Collection, camera obscura engraving, 1752",
                        "https://wellcomecollection.org/works/fkvmntbq/images?id=x3nzn9jk");
                    return true;

                case InstrumentChoice.ClaudeGlassFrozen:
                    note = new InstrumentNote(
                        "Claude Glass",
                        "Documented artists' examples survive from the mid-eighteenth century",
                        "A dark, often convex mirror compresses a broad landscape and reduces colour and detail, making large tonal relationships easier to compare.",
                        "Landscape sketching and picturesque tourism; the viewer commonly faced away from the scene and studied its reflection.",
                        "British Museum, Gainsborough study, 1750–1755",
                        "https://www.britishmuseum.org/collection/object/P_Oo-2-27");
                    return true;

                case InstrumentChoice.Mural:
                    note = new InstrumentNote(
                        "Squaring and mural transfer",
                        "A common workshop method by the fourteenth and fifteenth centuries; no single first-use year is secure",
                        "Corresponding grids divide a design and its destination so the artist can compare and transfer one section at a time, including at a different scale.",
                        "Workshop drawings, cartoons, walls, panels and canvases—especially for enlargement and complex compositions.",
                        "Getty Art & Architecture Thesaurus, squaring",
                        "https://www.getty.edu/vow/AATFullDisplay?subjectid=300053431");
                    return true;

                default:
                    note = default;
                    return false;
            }
        }
    }
}
