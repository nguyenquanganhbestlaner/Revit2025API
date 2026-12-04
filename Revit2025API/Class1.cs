using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using RestSharp;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Revit2025API
{
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit.Attributes.TransactionMode.Manual)]
    public class Class1 : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            ICollection<ElementId> ids = uidoc.Selection.GetElementIds();
            Document doc = uidoc.Document;

            Transaction trans = new Transaction(doc);
            trans.Start("Delete element");
            List<ElementId> deletedTotal = new List<ElementId>();

            foreach (ElementId elemId in ids)
            {
                ICollection<ElementId> deletedItems = doc.Delete(elemId);
                foreach (ElementId id in deletedItems)
                {
                    deletedTotal.Add(id);
                    Element elem = doc.GetElement(id);
                }
            }

            trans.Commit();
            MessageBox.Show("Bạn đã xóa " + deletedTotal.Count + " đối tượng, bao gồm cả đối tượng invisible");
            return Result.Succeeded;
        }
    }
}