using UnityEngine;

namespace Powerfish.Utilities
{
    /*
     * This class holds utility methods for working with LayerMasks
    */
    public static class LayerMaskUtilities
    {
        // This function uses bit shifting to determine if a particular layer is contained within a LayerMask
        public static bool IsLayerInMask(int layer, LayerMask mask) => ((1 << layer) & mask) > 0;

        public static bool IsLayerInMask(RaycastHit2D hit, LayerMask mask) => IsLayerInMask(hit.collider.gameObject.layer, mask);


    }
}
