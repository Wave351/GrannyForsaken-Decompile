using System.Collections;
using UnityEngine;

public class TeddyGoesInShit : MonoBehaviour
{
	public GameObject slendrina;

	public GameObject teddy;

	public Shader shader;

	public bool slendrinaFadeIn;

	public bool slendrinaFadeOut;

	public Transform playhouseKeyPrefab;

	public bool started;

	private void Start()
	{
		shader = Shader.Find("Legacy Shaders/Transparent/VertexLit");
	}

	private void Update()
	{
		if (teddy != null)
		{
			teddy.GetComponent<MeshRenderer>().material.shader = shader;
			Color color = teddy.GetComponent<MeshRenderer>().material.color;
			color.a -= Time.deltaTime * 0.5f;
			teddy.GetComponent<MeshRenderer>().material.color = color;
		}
		if (slendrinaFadeIn)
		{
			Material body = slendrina.transform.Find("Slendrina3").GetComponent<MeshRenderer>().material;
			body.shader = shader;
			Color color2 = slendrina.transform.Find("Slendrina3").GetComponent<MeshRenderer>().material.color;
			color2.a += Time.deltaTime * 0.5f;
			slendrina.transform.Find("Slendrina3").GetComponent<MeshRenderer>().material.color = color2;
		}
		if (slendrinaFadeOut)
		{
			slendrina.transform.Find("Slendrina3").GetComponent<MeshRenderer>().material.shader = shader;
			slendrina.transform.Find("Hair").GetComponent<MeshRenderer>().material.shader = shader;
			Color bodyColor = slendrina.transform.Find("Slendrina3").GetComponent<MeshRenderer>().material.color;
			float bodyFade = Time.deltaTime * 0.7f;
			Color hairColor = slendrina.transform.Find("Hair").GetComponent<MeshRenderer>().material.color;
			float hairFade = Time.deltaTime * 0.7f;
			bodyColor.a -= bodyFade;
			slendrina.transform.Find("Slendrina3").GetComponent<MeshRenderer>().material.color = bodyColor;
			hairColor.a -= hairFade;
			slendrina.transform.Find("Hair").GetComponent<MeshRenderer>().material.color = hairColor;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Teddy") && !started)
		{
			started = true;
			teddy = other.gameObject;
			teddy.GetComponent<Item>().canInteract = false;
			StartCoroutine(SlendinaSequence());
		}
	}

	public IEnumerator SlendinaSequence()
	{
		yield return new WaitForSeconds(2f);
		Object.Destroy(teddy.gameObject);
		teddy = null;
		yield return new WaitForSeconds(0.5f);
		slendrina.SetActive(true);
		slendrinaFadeIn = true;
		yield return new WaitForSeconds(15f);
		slendrinaFadeIn = false;
		slendrina.transform.Find("Slendrina3").GetComponent<MeshRenderer>().material.color = new Color(0.827451f, 0.827451f, 0.827451f, 1f);
		slendrina.transform.Find("Hair").GetComponent<MeshRenderer>().material.color = new Color(0f, 0f, 0f, 1f);
		slendrinaFadeOut = true;
		yield return new WaitForSeconds(2f);
		slendrinaFadeOut = false;
		slendrina.SetActive(false);
		Object.Instantiate(playhouseKeyPrefab, slendrina.transform.Find("KeySP").position, slendrina.transform.Find("KeySP").rotation);
	}
}
