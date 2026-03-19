public class OccludePortal : UnityEngine.MonoBehaviour
{
    public AkSurfaceReflector blockingGeometry;
    public AkRoomPortal blockedPortal;

    private bool isSetInWwise = false;

    private void Update()
    {
        if (!isSetInWwise && blockedPortal != null && blockingGeometry != null)
        {
            if (blockedPortal.isSetInWwise())
            {
                if (AkUnitySoundEngine.SetPortalObstructionAndOcclusion(blockedPortal.GetID(), 0.5f, 0) == AKRESULT.AK_Success)
                {
                    isSetInWwise = true;
                }
            }
        }

        if (isSetInWwise && blockingGeometry == null && blockedPortal != null)
        {
            if (blockedPortal.isSetInWwise())
            {
                if (AkUnitySoundEngine.SetPortalObstructionAndOcclusion(blockedPortal.GetID(), 0, 0) == AKRESULT.AK_Success)
                {
                    isSetInWwise = false;
                }
            }
        }
    }
}
