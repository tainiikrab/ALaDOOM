using System.Collections.Generic;
using UnityEngine;

namespace ALaDoom.Weapons
{
    public interface IWeaponViewmodel
    {
        void ShowFrame(Sprite sprite);

        /// <summary>0 = raised (ready), 1 = fully lowered.</summary>
        void SetLowered(float lowered01);

        void PlayFlash(IReadOnlyList<FlashFrame> frames);

        void Hide();
    }
}
