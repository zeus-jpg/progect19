using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace WinFormsApp1;

/// <summary>
/// DataGridView wrapper whose designer prevents .NET 9 DesignerHost.Unload() from querying
/// DataGridViewChooseDataSourceActionList after the designer has already been disposed.
/// </summary>
[DesignerCategory("Code")]
[ToolboxItem(true)]
[Designer(typeof(SafeDataGridViewDesigner))]
public class SafeDataGridView : DataGridView
{
}

[DesignerCategory("Code")]
public class SafeDataGridViewDesigner : ControlDesigner
{
    private bool _disposed;

    protected override void Dispose(bool disposing)
    {
        _disposed = true;
        base.Dispose(disposing);
    }

    public override DesignerActionListCollection ActionLists
    {
        get
        {
            if (_disposed)
            {
                return new DesignerActionListCollection();
            }

            try
            {
                return base.ActionLists;
            }
            catch (InvalidOperationException)
            {
                return new DesignerActionListCollection();
            }
        }
    }
}
