using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Extensions.Generic;

namespace DnD
{
    public partial class EntryForm : Form
    {
        public EntryForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            FileInfo spellFile = new FileInfo(@"D:\Programs\DnD\Data\Spells.xml");
            SpellList spellList = spellFile.Deserialize<SpellList>();

            SpellType spell = new SpellType
            {
                Name = txtName.Text,
                Level = cbxLevel.SelectedItem.AsEnum<SpellTypeLevel>(),
                School = cbxSchool.SelectedItem.AsEnum<SpellTypeSchool>(),
                Ritual = chkRitual.Checked,
                CastingTime = txtCastTime.Text,
                Range = txtRange.Text,
                Components = new ComponentsType
                {
                    Verbal = clbComponents.CheckedItems.Contains("Verbal"),
                    Somatic = clbComponents.CheckedItems.Contains("Somatic"),
                    Material = clbComponents.CheckedItems.Contains("Material"),
                },
                Materials = txtMaterials.Text,
                Duration = txtDuration.Text,
                Concentration = chkConcentration.Checked,
                Description = txtDescription.Text
            };

            List<SpellType> spells = spellList.Spell?.ToList() ?? new List<SpellType>();
            spells.Add(spell);

            spellList.Spell = spells.ToArray();

            File.WriteAllText(spellFile.FullName, spellList.Serialize(new UTF8Encoding(false)));

            MessageBox.Show("Saved!", "", MessageBoxButtons.OK);
        }
    }
}
