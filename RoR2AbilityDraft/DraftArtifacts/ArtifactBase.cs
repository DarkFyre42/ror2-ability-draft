using BepInEx.Configuration;
using R2API;
using RoR2;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace AbilityDraft.Artifacts
{
    public abstract class ArtifactBase
    {
        
        public abstract void Init(ConfigFile config);
        
        public abstract void Hooks();
    }
}