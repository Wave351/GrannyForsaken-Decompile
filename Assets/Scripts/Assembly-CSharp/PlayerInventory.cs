using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
	[Header("References")]
	public static PlayerInventory Instance;

	public ItemType holdingItem;

	public Transform dropPoint;

	public float dropForce;

	public GameObject spaceToDrop;

	public Transform playerCamera;

	public LayerMask dropCheckLayers;

	public AudioClip pickUp;

	public AudioClip pickUpKey;

	[Header("Items")]
	public GameObject vaseHand;

	public Transform vaseSpawn;

	public GameObject padlockKeyHand;

	public Transform padlockKeySpawn;

	public GameObject masterKeyHand;

	public Transform masterKeySpawn;

	public GameObject hammerHand;

	public Transform hammerSpawn;

	public GameObject cuttingPliersHand;

	public Transform cuttingPliersSpawn;

	public GameObject safeKeyHand;

	public Transform safeKeySpawn;

	public GameObject padlockCodeHand;

	public Transform padlockCodeSpawn;

	public GameObject batteryHand;

	public Transform batterySpawn;

	public GameObject screwdriverHand;

	public Transform screwdriverSpawn;

	public GameObject chestKeyHand;

	public Transform chestKeySpawn;

	public GameObject p1Hand;

	public Transform p1Spawn;

	public GameObject p2Hand;

	public Transform p2Spawn;

	public GameObject p3Hand;

	public Transform p3Spawn;

	public GameObject p4Hand;

	public Transform p4Spawn;

	public GameObject p5Hand;

	public Transform p5Spawn;

	public GameObject boxCodeHand;

	public Transform boxCodeSpawn;

	public GameObject cogHand;

	public Transform cogSpawn;

	public GameObject playhouseHand;

	public Transform playhouseSpawn;

	public GameObject melonHand;

	public Transform melonSpawn;

	public GameObject carKeyHand;

	public Transform carKeySpawn;

	public GameObject teddyHand;

	public Transform teddySpawn;

	public GameObject bookHand;

	public Transform bookSpawn;

	public GameObject meatHand;

	public Transform meatSpawn;

	public GameObject specialKeyHand;

	public Transform specialKeySpawn;

	private bool havePickedMelon;

	private void Awake()
	{
		Instance = this;
	}

	public void Update()
	{
		if ((bool)PlayerController.Instance && PlayerController.Instance.playerDead)
		{
			return;
		}
		if (ExitDoor.Instance.playerEscaping)
		{
			return;
		}
		if (Input.GetKeyDown(KeyCode.Space) && holdingItem != ItemType.None && PlayerController.Instance.gameObject.activeSelf && !Physics.Raycast(playerCamera.position, playerCamera.forward, 1f, dropCheckLayers))
		{
			DropItems();
		}
		if (holdingItem != ItemType.None && PlayerController.Instance.gameObject.activeSelf)
		{
			spaceToDrop.SetActive(true);
		}
		else
		{
			spaceToDrop.SetActive(false);
		}
	}

	public void DropItems()
	{
		Transform spawn = null;
		Transform dropped = null;
		switch (holdingItem)
		{
		case ItemType.Vase:
			vaseHand.SetActive(false);
			spawn = vaseSpawn;
			break;
		case ItemType.PadlockKey:
			padlockKeyHand.SetActive(false);
			spawn = padlockKeySpawn;
			break;
		case ItemType.MasterKey:
			masterKeyHand.SetActive(false);
			spawn = masterKeySpawn;
			break;
		case ItemType.Hammer:
			hammerHand.SetActive(false);
			spawn = hammerSpawn;
			break;
		case ItemType.CuttingPliers:
			cuttingPliersHand.SetActive(false);
			spawn = cuttingPliersSpawn;
			break;
		case ItemType.SafeKey:
			safeKeyHand.SetActive(false);
			spawn = safeKeySpawn;
			break;
		case ItemType.PadlockCode:
			padlockCodeHand.SetActive(false);
			spawn = padlockCodeSpawn;
			break;
		case ItemType.Battery:
			batteryHand.SetActive(false);
			spawn = batterySpawn;
			break;
		case ItemType.Screwdriver:
			screwdriverHand.SetActive(false);
			spawn = screwdriverSpawn;
			break;
		case ItemType.ChestKey:
			chestKeyHand.SetActive(false);
			spawn = chestKeySpawn;
			break;
		case ItemType.PaintingPicture1:
			p1Hand.SetActive(false);
			spawn = p1Spawn;
			break;
		case ItemType.PaintingPicture2:
			p2Hand.SetActive(false);
			spawn = p2Spawn;
			break;
		case ItemType.PaintingPicture3:
			p3Hand.SetActive(false);
			spawn = p3Spawn;
			break;
		case ItemType.PaintingPicture4:
			p4Hand.SetActive(false);
			spawn = p4Spawn;
			break;
		case ItemType.PaintingPicture5:
			p5Hand.SetActive(false);
			spawn = p5Spawn;
			break;
		case ItemType.BoxCode:
			boxCodeHand.SetActive(false);
			spawn = boxCodeSpawn;
			break;
		case ItemType.Cog:
			cogHand.SetActive(false);
			spawn = cogSpawn;
			break;
		case ItemType.PlayhouseKey:
			playhouseHand.SetActive(false);
			spawn = playhouseSpawn;
			break;
		case ItemType.Melon:
			melonHand.SetActive(false);
			spawn = melonSpawn;
			break;
		case ItemType.CarKey:
			carKeyHand.SetActive(false);
			spawn = carKeySpawn;
			break;
		case ItemType.Teddy:
			teddyHand.SetActive(false);
			spawn = teddySpawn;
			break;
		case ItemType.Book:
			bookHand.SetActive(false);
			spawn = bookSpawn;
			break;
		case ItemType.Meat:
			meatHand.SetActive(false);
			spawn = meatSpawn;
			break;
		case ItemType.SpecialKey:
			specialKeyHand.SetActive(false);
			spawn = specialKeySpawn;
			break;
		}
		if (spawn != null)
		{
			dropped = Object.Instantiate(spawn, dropPoint.position, dropPoint.rotation);
		}
		holdingItem = ItemType.None;
		if (dropped == null)
		{
			return;
		}
		GameObject go = dropped.gameObject;
		if (!go.name.ToLowerInvariant().Contains("vase") && go.GetComponent<ItemEmission>() == null)
		{
			go.AddComponent<ItemEmission>();
		}
		Rigidbody rb = dropped.GetComponent<Rigidbody>();
		if (rb != null)
		{
			rb.AddForce(dropPoint.forward * dropForce, ForceMode.Impulse);
		}
	}

	public void GetItemInHand(ItemType item, ItemSound itemSound)
	{
		switch (item)
		{
		case ItemType.Vase:
			vaseHand.SetActive(true);
			break;
		case ItemType.PadlockKey:
			padlockKeyHand.SetActive(true);
			break;
		case ItemType.MasterKey:
			masterKeyHand.SetActive(true);
			break;
		case ItemType.Hammer:
			hammerHand.SetActive(true);
			break;
		case ItemType.CuttingPliers:
			cuttingPliersHand.SetActive(true);
			break;
		case ItemType.SafeKey:
			safeKeyHand.SetActive(true);
			break;
		case ItemType.PadlockCode:
			padlockCodeHand.SetActive(true);
			break;
		case ItemType.Battery:
			batteryHand.SetActive(true);
			break;
		case ItemType.Screwdriver:
			screwdriverHand.SetActive(true);
			break;
		case ItemType.ChestKey:
			chestKeyHand.SetActive(true);
			break;
		case ItemType.PaintingPicture1:
			p1Hand.SetActive(true);
			break;
		case ItemType.PaintingPicture2:
			p2Hand.SetActive(true);
			break;
		case ItemType.PaintingPicture3:
			p3Hand.SetActive(true);
			break;
		case ItemType.PaintingPicture4:
			p4Hand.SetActive(true);
			break;
		case ItemType.PaintingPicture5:
			p5Hand.SetActive(true);
			break;
		case ItemType.BoxCode:
			boxCodeHand.SetActive(true);
			break;
		case ItemType.Cog:
			cogHand.SetActive(true);
			break;
		case ItemType.PlayhouseKey:
			playhouseHand.SetActive(true);
			break;
		case ItemType.Melon:
			melonHand.SetActive(true);
			if (!havePickedMelon)
			{
				havePickedMelon = true;
				UIItemText.Instance.ShowMessage("Something is inside of this melon");
			}
			break;
		case ItemType.CarKey:
			carKeyHand.SetActive(true);
			break;
		case ItemType.Teddy:
			teddyHand.SetActive(true);
			break;
		case ItemType.Book:
			bookHand.SetActive(true);
			break;
		case ItemType.Meat:
			meatHand.SetActive(true);
			break;
		case ItemType.SpecialKey:
			specialKeyHand.SetActive(true);
			break;
		}
		if (itemSound == ItemSound.Normal)
		{
			SoundEffects.Instance.audioSource.PlayOneShot(pickUp);
		}
		else if (itemSound == ItemSound.Key)
		{
			SoundEffects.Instance.audioSource.PlayOneShot(pickUpKey);
		}
	}
}
