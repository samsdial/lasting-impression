using System;
using GuardiansOfTheWetland.Audio;
using GuardiansOfTheWetland.Player;
using UnityEngine;

namespace GuardiansOfTheWetland.Gameplay
{
    /// <summary>Axis a moving platform travels on.</summary>
    public enum PlatformAxis
    {
        // Left and right, used to cross the polluted water.
        Horizontal,

        // Up and down, used to reach higher ledges.
        Vertical
    }

    /// <summary>
    /// Machine mechanic of the level: a wooden walkway that travels between two points
    /// on its own, with no input from the player (Stage 4 requirement).
    ///
    /// Design intent: it crosses the last polluted water gap, so the player can either
    /// jump the gap or ride the platform. Offering two ways through the same obstacle
    /// is an accessibility decision (WCAG 2.2 / UDL: multiple means of action).
    ///
    /// The body is kinematic, so the platform pushes the player and never the other way
    /// around, and whoever stands on top travels with it.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(BoxCollider2D))]
    public class MovingPlatform : MonoBehaviour
    {
        /// <summary>
        /// Raised when the player steps on a platform (true) or leaves it (false).
        /// The HUD listens to this event to show its on-screen indicator, so the
        /// mechanic is also readable for players who cannot hear the sound.
        /// </summary>
        public static event Action<bool> RiderChanged;

        [Header("Movement")]
        [Tooltip("Axis the platform travels on.")]
        public PlatformAxis axis = PlatformAxis.Horizontal;

        [Tooltip("Distance travelled from the starting position, in tiles.")]
        public float travelDistance = 5f;

        [Tooltip("Speed in tiles per second. Slower than the player so it is easy to follow.")]
        public float speed = 2f;

        [Tooltip("Seconds the platform waits at each end of its path.")]
        public float waitSeconds = 0.6f;

        // A rider is only accepted when it lands on the upper face of the platform.
        private const float TopTolerance = 0.12f;

        // Extra room allowed before a rider is considered to have left the platform.
        // It is generous on purpose: this check only catches teleports (respawn),
        // never a player walking normally from one end of the platform to the other.
        private const float RiderHorizontalMargin = 1.5f;
        private const float RiderVerticalMargin = 3f;

        private Rigidbody2D body;
        private BoxCollider2D platformCollider;

        // Both ends of the path, in world coordinates.
        private Vector2 startPoint;
        private Vector2 endPoint;

        // True while the platform travels towards endPoint.
        private bool movingToEnd = true;

        // The platform stays still until this moment (pause at each end).
        private float resumeTime;

        // Transform of the player while it stands on this platform, null otherwise.
        private Transform rider;

        // False until the path has been calculated.
        private bool pathReady;

        /// <summary>True while the player is standing on this platform.</summary>
        public bool HasRider => rider != null;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            platformCollider = GetComponent<BoxCollider2D>();

            // Kinematic: gravity and collisions never move the platform off its path.
            body.bodyType = RigidbodyType2D.Kinematic;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;

            // Makes Unity report collision callbacks for this kinematic body.
            body.useFullKinematicContacts = true;
        }

        /// <summary>
        /// Sets up the path. Called by the level builder right after the platform is created,
        /// which is why the path cannot be calculated in Awake.
        /// </summary>
        /// <param name="travelAxis">Direction the platform travels on.</param>
        /// <param name="distance">Length of the path in tiles.</param>
        /// <param name="travelSpeed">Speed in tiles per second.</param>
        public void Initialize(PlatformAxis travelAxis, float distance, float travelSpeed)
        {
            axis = travelAxis;
            travelDistance = distance;
            speed = travelSpeed;
            BuildPath();
        }

        private void Start()
        {
            // Safety net for a platform placed by hand in the editor: if nobody called
            // Initialize, the path is built from the values shown in the Inspector.
            if (!pathReady)
            {
                BuildPath();
            }
        }

        /// <summary>
        /// Calculates both ends of the path from the current position.
        /// </summary>
        private void BuildPath()
        {
            startPoint = transform.position;

            Vector2 offset = axis == PlatformAxis.Horizontal
                ? new Vector2(travelDistance, 0f)
                : new Vector2(0f, travelDistance);

            endPoint = startPoint + offset;
            pathReady = true;
        }

        private void FixedUpdate()
        {
            // A rider that is no longer above the platform is released even if no exit
            // event arrived, which happens when the player respawns while riding.
            if (rider != null && !IsRiderNearby())
            {
                ReleaseRider();
            }

            // Nothing to do before the path exists or while waiting at one end.
            if (!pathReady || Time.time < resumeTime)
            {
                return;
            }

            Vector2 target = movingToEnd ? endPoint : startPoint;
            Vector2 nextPosition = Vector2.MoveTowards(body.position, target, speed * Time.fixedDeltaTime);
            body.MovePosition(nextPosition);

            // On reaching one end, wait a moment and then travel back.
            if (nextPosition == target)
            {
                movingToEnd = !movingToEnd;
                resumeTime = Time.time + waitSeconds;
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            TryPickUpRider(collision);
        }

        // Stepping onto the platform sideways is reported as a "stay", not an "enter".
        private void OnCollisionStay2D(Collision2D collision)
        {
            TryPickUpRider(collision);
        }

        private void OnCollisionExit2D(Collision2D collision)
        {
            if (rider != null && collision.transform == rider)
            {
                ReleaseRider();
            }
        }

        private void OnDestroy()
        {
            // The player must never be destroyed together with the platform,
            // which is what would happen if it stayed parented to it.
            if (rider != null)
            {
                ReleaseRider();
            }
        }

        /// <summary>
        /// Takes the player as a rider when it lands on the upper face of the platform.
        /// </summary>
        private void TryPickUpRider(Collision2D collision)
        {
            // Only one rider at a time, and only the player.
            if (rider != null)
            {
                return;
            }

            PlayerController player = collision.collider.GetComponent<PlayerController>();
            if (player == null || !IsStandingOnTop(collision))
            {
                return;
            }

            rider = player.transform;

            // Parenting makes the player travel with the platform. The player's collider
            // has no friction (see PlayerController), so without this it would stay behind.
            rider.SetParent(transform);

            // The same event is heard and read: sound plus caption (WCAG 2.2 / UDL).
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySfx(SoundNames.Platform);
            }

            RiderChanged?.Invoke(true);
        }

        /// <summary>
        /// Gives the player back its independence, keeping its world position.
        /// </summary>
        private void ReleaseRider()
        {
            rider.SetParent(null);
            rider = null;

            RiderChanged?.Invoke(false);
        }

        /// <summary>
        /// True when the collision happened on the upper face of the platform.
        /// Contacts on the sides or from below do not turn the player into a rider.
        /// </summary>
        private bool IsStandingOnTop(Collision2D collision)
        {
            float platformTop = platformCollider.bounds.max.y;
            return collision.collider.bounds.min.y >= platformTop - TopTolerance;
        }

        /// <summary>
        /// True while the rider is still around the platform. Used to detect teleports.
        /// </summary>
        private bool IsRiderNearby()
        {
            Bounds platformBounds = platformCollider.bounds;
            Vector3 riderPosition = rider.position;

            bool insideHorizontally =
                Mathf.Abs(riderPosition.x - platformBounds.center.x) <= platformBounds.extents.x + RiderHorizontalMargin;

            bool insideVertically =
                riderPosition.y > platformBounds.min.y && riderPosition.y < platformBounds.max.y + RiderVerticalMargin;

            return insideHorizontally && insideVertically;
        }
    }
}
