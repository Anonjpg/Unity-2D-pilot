using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using NUnit.Framework;
using System;
using System.Collections;

public class AimController : MonoBehaviour
{
    [Header("References")]
    public PlayerEquipment playerEquipment;
    public PlayerMovement playerMovement;
    public Animator playerAnimator;
    public Animator playerAnimReload;

    [Header("Aim Pivots")]
    public GameObject aimPivotRight;
    public GameObject aimPivotLeft;

    [Header("Aim Mouse Controllers")]
    public AimMouseRight aimMouseRight;
    public AimMouseLeft aimMouseLeft;

    [Header("Visuals")]
    public SpriteRenderer normalBodyRenderer;
    public GameObject aimBody;
    public GameObject aimRightVisuals;
    public GameObject aimLeftVisuals;

    [Header("Input")]
    public Key aimKey = Key.Q;

    [Header("Player Body Position")]
    public SpriteRenderer playerBodyRenderer;

    public Vector3 bodyRightPosition;
    public Vector3 bodyLeftPosition;

    [Header("shoot")]
    public GameObject bullets;
    public Animator gunAnim;
    public Animator gunAnimLeft;
    public Transform ShootPointRight;
    public Transform ShootPointLeft;
    public float bulletspeed;
    public float fireRates;
    public Animator muzzleFlashAnim; 
    public Animator muzzleFlashAnimLeft;

    [Header("Ammo")]
    public int magazineAmmo = 8;
    public int currentAmmo = 8;
    public int reserveAmmo = 32;

    [Header("Recoil")]
    public float recoilForce = 10f;

    [Header("Ammo UI")]
    public TMP_Text ammoText;

    [Header("No Gun UI")]
    [SerializeField] private CanvasGroup noGunUI;
    [SerializeField, Min(0f)] private float noGunMessageDuration = 2f;

    private Coroutine noGunMessageRoutine;

    [Header("Out Of Ammo UI")]
    [SerializeField] private CanvasGroup outOfAmmoUI;
    [SerializeField, Min(0f)] private float outOfAmmoMessageDuration = 2f;

    private Coroutine outOfAmmoMessageRoutine;

    [Header("reload System")]
    public bool isReloading = false;
    public PlayerMovement playerMovementScript;

    [Header("Aim Cooldown")]
    public float aimCooldown = 10f;
    private bool isAimCoolDown = false;
    public Rigidbody2D rb;
    float ReadyForNextShot;
    public CameraRecoil cameraRecoil;

    public MuzzleFlashScript muzzleFlashScriptRight;
    public MuzzleFlashScript muzzleFlashScriptLeft;

    [Header("Audio")]
    public AudioSource weaponAudioSource;
    public AudioClip ShootSfx;
    public AudioClip ReloadSfx;

    public bool IsAiming { get; private set; }

    void Start()
    {
        HideNoGunMessage();
        HideOutOfAmmoMessage();
        SetAim(false);
        UpdateAmmoUI();
    }

    void Update()
    {
        if (noGunMessageRoutine != null && playerEquipment != null && playerEquipment.HasPistol)
            HideNoGunMessage();

        if (Keyboard.current == null)
            return;

        if (Keyboard.current[aimKey].wasPressedThisFrame)
        {
            if (!IsAiming)
            {
                if (playerEquipment == null ||
                    !playerEquipment.HasPistol)
                {
                    ShowNoGunMessage();
                    return;
                }

                ToggleAim();
            }
            else
            {
                SetAim(false);
            }
        }

        if (Keyboard.current[Key.R].wasPressedThisFrame)
            {
                Reload();
            }

        if (IsAiming)
        {
            if(!isReloading && Input.GetMouseButton(0))
                {
                    if (Time.time > ReadyForNextShot)
                    {
                        ReadyForNextShot = Time.time + 1/fireRates;
                        Shoot();
                    }
                    
                }
            

            UpdateAimDirection();
        }
            

    }

    private void ShowNoGunMessage()
    {
        if (noGunUI == null)
            return;

        if (noGunMessageRoutine != null)
            StopCoroutine(noGunMessageRoutine);

        noGunUI.alpha = 1f;
        noGunUI.interactable = false;
        noGunUI.blocksRaycasts = false;
        noGunMessageRoutine = StartCoroutine(HideNoGunMessageAfterDelay());
    }

    private IEnumerator HideNoGunMessageAfterDelay()
    {
        yield return new WaitForSecondsRealtime(noGunMessageDuration);
        noGunUI.alpha = 0f;
        noGunMessageRoutine = null;
    }

    private void HideNoGunMessage()
    {
        if (noGunMessageRoutine != null)
        {
            StopCoroutine(noGunMessageRoutine);
            noGunMessageRoutine = null;
        }

        if (noGunUI != null)
        {
            noGunUI.alpha = 0f;
            noGunUI.interactable = false;
            noGunUI.blocksRaycasts = false;
        }
    }

    void SetAim(bool aiming)
    {
        IsAiming = aiming;

        if (normalBodyRenderer != null)
            normalBodyRenderer.enabled = !aiming;

        if (aimBody != null)
            aimBody.SetActive(aiming);

        if (playerMovement != null)
            playerMovement.isAiming = aiming;

        if (playerAnimator != null)
            playerAnimator.SetBool("isAiming", aiming);

        if (aimMouseRight != null)
            aimMouseRight.enabled = false;

        if (aimMouseLeft != null)
            aimMouseLeft.enabled = false;

        if (!aiming)
        {
            if (aimPivotRight != null)
                aimPivotRight.SetActive(false);

            if (aimPivotLeft != null)
                aimPivotLeft.SetActive(false);

            if (aimRightVisuals != null)
                aimRightVisuals.SetActive(false);

            if (aimLeftVisuals != null)
                aimLeftVisuals.SetActive(false);
        }
        else
        {
            UpdateAimDirection();
        }
    }

    void UpdateAimDirection()
    {
        if (Camera.main == null || Mouse.current == null)
            return;

        Vector2 mouseScreen = Mouse.current.position.ReadValue();

        float depth = -Camera.main.transform.position.z;

        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(
            new Vector3(mouseScreen.x, mouseScreen.y, depth)
        );

        bool aimRight = mouseWorld.x >= transform.position.x;
        FlipPlayerBody(aimRight);

        if (aimPivotRight != null)
            aimPivotRight.SetActive(aimRight);

        if (aimPivotLeft != null)
            aimPivotLeft.SetActive(!aimRight);

        if (aimRightVisuals != null)
            aimRightVisuals.SetActive(aimRight);

        if (aimLeftVisuals != null)
            aimLeftVisuals.SetActive(!aimRight);

        if (aimMouseRight != null)
            aimMouseRight.enabled = aimRight;

        if (aimMouseLeft != null)
            aimMouseLeft.enabled = !aimRight;
    }

    public void ExitAim()
    {
        if (IsAiming)
            SetAim(false);
    }

    void FlipPlayerBody(bool faceRight)
    {
        if (playerBodyRenderer == null)
            return;

        playerBodyRenderer.flipX = !faceRight;

        playerBodyRenderer.transform.localPosition =
            faceRight ? bodyRightPosition : bodyLeftPosition;
    }

    void Shoot()
    {
        if (currentAmmo <= 0)
        {
            ShowOutOfAmmoMessage();
            return;
        }

        if (aimMouseRight != null && aimMouseRight.enabled)
        {
            GameObject bulletInsRight = Instantiate(bullets, ShootPointRight.position, ShootPointRight.rotation);
            Vector2 shootDirection = ShootPointRight.right;
            bulletInsRight.GetComponent<Rigidbody2D>().AddForce(shootDirection * bulletspeed);
            gunAnim.SetTrigger("Shoot");
            if (muzzleFlashAnim != null)
            {
                muzzleFlashAnim.SetTrigger("MuzzleFlash");
            }

            if (muzzleFlashScriptRight != null)
            {
                muzzleFlashScriptRight.Flash();
            }

            weaponAudioSource.PlayOneShot(ShootSfx);
            PlayerRecoil(shootDirection);
            Destroy(bulletInsRight, 3);
            currentAmmo--;
            UpdateAmmoUI();
        }
        if (aimMouseLeft != null && aimMouseLeft.enabled)
        {
            GameObject bulletInsLeft = Instantiate(bullets, ShootPointLeft.position, ShootPointLeft.rotation);
            Vector2 shootDirectionLeft = -ShootPointLeft.right;
            bulletInsLeft.GetComponent<Rigidbody2D>().AddForce(shootDirectionLeft * bulletspeed);
            gunAnimLeft.SetTrigger("Shoot1");

            if ( muzzleFlashAnimLeft != null)
            {
                muzzleFlashAnimLeft.SetTrigger("MuzzleFlashLeft");
            }

            if (muzzleFlashScriptLeft != null)
            {
                muzzleFlashScriptLeft.Flash();
            }

            weaponAudioSource.PlayOneShot(ShootSfx);
            PlayerRecoil(shootDirectionLeft);
            Destroy(bulletInsLeft, 3);
            currentAmmo--;
            UpdateAmmoUI();
        }
        
        cameraRecoil.ShakeCamera();
       
    }

    private void ShowOutOfAmmoMessage()
    {
        if (outOfAmmoUI == null)
            return;

        if (outOfAmmoMessageRoutine != null)
            StopCoroutine(outOfAmmoMessageRoutine);

        outOfAmmoUI.alpha = 1f;
        outOfAmmoUI.interactable = false;
        outOfAmmoUI.blocksRaycasts = false;
        outOfAmmoMessageRoutine = StartCoroutine(HideOutOfAmmoMessageAfterDelay());
    }

    private IEnumerator HideOutOfAmmoMessageAfterDelay()
    {
        yield return new WaitForSecondsRealtime(outOfAmmoMessageDuration);
        outOfAmmoUI.alpha = 0f;
        outOfAmmoMessageRoutine = null;
    }

    private void HideOutOfAmmoMessage()
    {
        if (outOfAmmoMessageRoutine != null)
        {
            StopCoroutine(outOfAmmoMessageRoutine);
            outOfAmmoMessageRoutine = null;
        }

        if (outOfAmmoUI != null)
        {
            outOfAmmoUI.alpha = 0f;
            outOfAmmoUI.interactable = false;
            outOfAmmoUI.blocksRaycasts = false;
        }
    }

    public void UpdateAmmoUI()
    {
        if (currentAmmo > 0 && outOfAmmoMessageRoutine != null)
            HideOutOfAmmoMessage();

        if (ammoText != null)
            {
                ammoText.text = currentAmmo.ToString("00")
                    + " / "
                    + reserveAmmo.ToString("00");
            }
    }

    void Reload()
    {
        if (isReloading)
            return;

        if (playerMovementScript.HorizontalInput != 0f)
            return;
            
        if (currentAmmo >= magazineAmmo)
        {
            return;
        }

        if (reserveAmmo <= 0)
        {
            return;
        }

            isReloading = true;
            weaponAudioSource.PlayOneShot(ReloadSfx);
            playerAnimReload.SetTrigger("Reload");
            rb.linearVelocity = Vector2.zero;
        
    }

    public void FinishReload()
    {
        int ammoNeeded = magazineAmmo - currentAmmo;

        int ammoToReload = Math.Min(ammoNeeded, reserveAmmo);

        currentAmmo += ammoToReload;
        reserveAmmo -= ammoToReload;

        isReloading = false;

        UpdateAmmoUI();
    }

    void ToggleAim()
    {
        if (isAimCoolDown)
            return;

        isAimCoolDown = true;

        SetAim(!IsAiming);

        StartCoroutine(AimCoolDown());
    }

    IEnumerator AimCoolDown()
    {
        yield return new WaitForSeconds(aimCooldown);
        isAimCoolDown = false;
        Debug.Log("Aim cooldown selesai. Sekarang bisa menembak lagi.");
    }

    void PlayerRecoil(Vector2 shootDirection)
    {
        Vector2 recoilDirection = -shootDirection.normalized;

        rb.AddForce(recoilDirection * recoilForce, ForceMode2D.Impulse);
    }
}
