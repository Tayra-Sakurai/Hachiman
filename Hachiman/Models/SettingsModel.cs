// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: AGPL-3.0-or-later

using Microsoft.Windows.Storage;
using System;
using System.Collections.Generic;
using System.Text;
using Windows.Foundation.Collections;

namespace Hachiman.Models
{
    public class SettingsModel
    {
        public IPropertySet SettingsValues { get; set; }

        public SettingsModel()
        {
            SettingsValues = ApplicationData.GetDefault().LocalSettings.Values;
        }

        public string? ConnectionString
        {
            get => SettingsValues["ConnectionString"] as string;
            set => SettingsValues["ConnectionString"] = value;
        }
    }
}
