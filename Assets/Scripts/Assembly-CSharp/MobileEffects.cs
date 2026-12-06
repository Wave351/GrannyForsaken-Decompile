using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class MobileEffects : MonoBehaviour
{
	public PostProcessProfile normalProfile;

	public PostProcessProfile blurProfile;

	private void Start()
	{
		if (Application.isMobilePlatform)
		{
			DisableAllExceptVHS(normalProfile);
			DisableAllExceptVHS(blurProfile);
		}
	}

	private void DisableAllExceptVHS(PostProcessProfile profile)
	{
		if (profile != null && profile.settings != null)
		{
			profile.settings.RemoveAll((PostProcessEffectSettings s) => !(s is VHS));
		}
	}
}
