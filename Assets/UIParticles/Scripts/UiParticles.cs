using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UiParticles
{
    /// <summary>
    /// Ui Parcticles, requiere ParticleSystem component
    /// </summary>
    [RequireComponent (typeof(ParticleSystem))]
	public class UiParticles : MaskableGraphic
	{

		#region InspectorFields
	    
		/// <summary>
		/// ParticleSystem used for generate particles
		/// </summary>
		[SerializeField]
	    [FormerlySerializedAs ("m_ParticleSystem")]
		private ParticleSystem m_ParticleSystem;

	    /// <summary>
	    /// If true, particles renders in streched mode
	    /// </summary>
	    [FormerlySerializedAs ("m_RenderMode")]
	    [SerializeField]
	    [Tooltip("Render mode of particles")]
	    private UiParticleRenderMode m_RenderMode  = UiParticleRenderMode.Billboard;

	    /// <summary>
	    /// Scale particle size, depends on particle velocity
	    /// </summary>
	    [FormerlySerializedAs ("m_StretchedSpeedScale")]
	    [SerializeField]
	    [Tooltip("Speed Scale for streched billboards")]
	    private float m_StretchedSpeedScale = 1f;

	    /// <summary>
	    /// Sclae particle length in streched mode
	    /// </summary>
	    [FormerlySerializedAs ("m_StretchedLenghScale")]
	    [SerializeField]
	    [Tooltip("Speed Scale for streched billboards")]
	    private float m_StretchedLenghScale = 1f;


		[FormerlySerializedAs ("m_IgnoreTimescale")]
		[SerializeField]
		[Tooltip("If true, particles ignore timescale")]
		private bool m_IgnoreTimescale = false;

	    #endregion
		
		
		


		#region Public properties
		/// <summary>
		/// ParticleSystem used for generate particles
		/// </summary>
		/// <value>The particle system.</value>
		public ParticleSystem ParticleSystem {
			get { return m_ParticleSystem; }
			set {
				if (SetPropertyUtility.SetClass (ref m_ParticleSystem, value))
					SetAllDirty ();
			}
		}

		/// <summary>
		/// Texture used by the particles
		/// </summary>
		public override Texture mainTexture {
			get {
				if (material != null && material.mainTexture != null) {
					return material.mainTexture;
				}
				return s_WhiteTexture;
			}
		}

        /// <summary>
        /// Particle system render mode (billboard, strechedBillobard)
        /// </summary>
	    public UiParticleRenderMode RenderMode
	    {
	        get { return m_RenderMode; }
	        set
	        {
	            if(SetPropertyUtility.SetStruct(ref m_RenderMode, value))
	                SetAllDirty();
	        }
	    }
			
		#endregion

		
		private ParticleSystemRenderer m_ParticleSystemRenderer;
		private ParticleSystem.Particle[] m_Particles;
		readonly Vector2[] m_QuadUvs = new Vector2[4];
		float meshDelay;
		bool meshLive;
		CachedQuad[] cachedQuads;
		int cachedQuadCount;
		bool cachedQuadsInWorld;
		bool cacheInvalid = true;
		Vector3 bakedPosition;
		Quaternion bakedRotation;
		Vector3 bakedScale;
		bool bakedPoseValid;

		struct CachedQuad
		{
			public Vector3 c0, c1, c2, c3;
			public Color32 color;
			public Vector2 uv0, uv1, uv2, uv3;
		}

		static readonly Vector2 UvBottomLeft = new Vector2(0f, 0f);
		static readonly Vector2 UvTopLeft = new Vector2(0f, 1f);
		static readonly Vector2 UvTopRight = new Vector2(1f, 1f);
		static readonly Vector2 UvBottomRight = new Vector2(1f, 0f);
	

		protected override void Awake ()
		{
			var _particleSystem = GetComponent<ParticleSystem> ();
			var _particleSystemRenderer = GetComponent<ParticleSystemRenderer> ();
			if (m_Material == null) {
				m_Material = _particleSystemRenderer.sharedMaterial;
			}
		    if(_particleSystemRenderer.renderMode == ParticleSystemRenderMode.Stretch)
		        RenderMode = UiParticleRenderMode.StreachedBillboard;
			
			base.Awake ();
			ParticleSystem = _particleSystem;
			m_ParticleSystemRenderer = _particleSystemRenderer;
		}


		public override void SetMaterialDirty ()
		{
			base.SetMaterialDirty ();
			if (m_ParticleSystemRenderer != null)
				m_ParticleSystemRenderer.sharedMaterial = m_Material;
		}

		protected override void OnPopulateMesh (VertexHelper toFill)
		{
			if (ParticleSystem == null) {
				base.OnPopulateMesh (toFill);
				return;
			}

			bool world = ParticleSystem.main.simulationSpace == ParticleSystemSimulationSpace.World;
			if (cacheInvalid || cachedQuadsInWorld != world)
				RebuildQuadCache(world);

			WriteCachedQuads(toFill, world);
			RememberPose();
		}
		
		protected virtual void Update ()
		{
			if (m_ParticleSystemRenderer != null && m_ParticleSystemRenderer.enabled)
				m_ParticleSystemRenderer.enabled = false;

			if (ParticleSystem == null)
				return;

			if (m_IgnoreTimescale)
				ParticleSystem.Simulate(Time.unscaledDeltaTime, true, false);

			bool playing = m_IgnoreTimescale ? ParticleSystem.particleCount > 0 : ParticleSystem.isPlaying;
			if (!playing)
			{
				if (meshLive)
				{
					meshLive = false;
					cacheInvalid = true;
					SetVerticesDirty();
				}

				return;
			}

			meshLive = true;
			if (canvasRenderer != null && canvasRenderer.cull)
				return;

			int alive = ParticleSystem.particleCount;
			bool refresh = alive <= 64 || cacheInvalid;
			if (!refresh)
			{
				meshDelay += Time.deltaTime;
				refresh = meshDelay >= 0.04f;
				if (refresh)
					meshDelay = 0f;
			}

			if (!refresh)
				return;

			cacheInvalid = true;
			SetVerticesDirty();
		}

		// World quads are stored in world space and copied into this RectTransform.
		// The copy has to be refreshed after the emitter moves, or already-emitted particles slide with the finger.
		protected virtual void LateUpdate()
		{
			if (!meshLive || cachedQuadCount == 0 || ParticleSystem == null)
				return;
			if (canvasRenderer != null && canvasRenderer.cull)
				return;
			if (!cachedQuadsInWorld)
				return;
			if (!EmitterMoved())
				return;

			SetVerticesDirty();
		}

		bool EmitterMoved()
		{
			if (!bakedPoseValid)
				return true;

			var t = rectTransform;
			if ((t.position - bakedPosition).sqrMagnitude > 0.000001f)
				return true;
			if (Quaternion.Dot(t.rotation, bakedRotation) < 0.999999f)
				return true;
			return (t.lossyScale - bakedScale).sqrMagnitude > 0.000001f;
		}

		void RememberPose()
		{
			bakedPosition = rectTransform.position;
			bakedRotation = rectTransform.rotation;
			bakedScale = rectTransform.lossyScale;
			bakedPoseValid = true;
		}
			

		private void InitParticlesBuffer ()
		{
			if (m_Particles == null || m_Particles.Length < ParticleSystem.main.maxParticles)
				m_Particles = new ParticleSystem.Particle[ParticleSystem.main.maxParticles];
		}

		void RebuildQuadCache(bool world)
		{
			InitParticlesBuffer();
			int alive = ParticleSystem.GetParticles(m_Particles);
			bool sheet = ParticleSystem.textureSheetAnimation.enabled;
			if (!sheet)
				EvaluateQuadUVs(m_QuadUvs);

			if (alive > 0 && (cachedQuads == null || cachedQuads.Length < alive))
				cachedQuads = new CachedQuad[Mathf.Max(alive, ParticleSystem.main.maxParticles)];

			cachedQuadCount = alive;
			cachedQuadsInWorld = world;
			for (int i = 0; i < alive; i++)
				cachedQuads[i] = BuildQuad(m_Particles[i], sheet, world);

			cacheInvalid = false;
		}

		CachedQuad BuildQuad(ParticleSystem.Particle particle, bool sheet, bool world)
		{
			var center = particle.position;
			var rotation = Quaternion.Euler(particle.rotation3D);

			if (world)
				center = rectTransform.InverseTransformPoint(center);

			float timeAlive = particle.startLifetime - particle.remainingLifetime;
			float globalTimeAlive = timeAlive / particle.startLifetime;
			Vector3 size3D = particle.GetCurrentSize3D(ParticleSystem);

			if (m_RenderMode == UiParticleRenderMode.StreachedBillboard)
				GetStrechedBillboardsSizeAndRotation(particle, globalTimeAlive, ref size3D, out rotation);

			var leftTop = new Vector3(-size3D.x * 0.5f, size3D.y * 0.5f);
			var rightTop = new Vector3(size3D.x * 0.5f, size3D.y * 0.5f);
			var rightBottom = new Vector3(size3D.x * 0.5f, -size3D.y * 0.5f);
			var leftBottom = new Vector3(-size3D.x * 0.5f, -size3D.y * 0.5f);

			leftTop = rotation * leftTop + center;
			rightTop = rotation * rightTop + center;
			rightBottom = rotation * rightBottom + center;
			leftBottom = rotation * leftBottom + center;

			if (world)
			{
				leftBottom = rectTransform.TransformPoint(leftBottom);
				leftTop = rectTransform.TransformPoint(leftTop);
				rightTop = rectTransform.TransformPoint(rightTop);
				rightBottom = rectTransform.TransformPoint(rightBottom);
			}

			if (sheet)
				EvaluateTexturesheetUVs(particle, timeAlive, m_QuadUvs);

			return new CachedQuad
			{
				c0 = leftBottom,
				c1 = leftTop,
				c2 = rightTop,
				c3 = rightBottom,
				color = particle.GetCurrentColor(ParticleSystem),
				uv0 = m_QuadUvs[0],
				uv1 = m_QuadUvs[1],
				uv2 = m_QuadUvs[2],
				uv3 = m_QuadUvs[3]
			};
		}

		void WriteCachedQuads(VertexHelper vh, bool world)
		{
			vh.Clear();
			Matrix4x4 worldToLocal = world ? rectTransform.worldToLocalMatrix : Matrix4x4.identity;
			for (int i = 0; i < cachedQuadCount; i++)
			{
				CachedQuad quad = cachedQuads[i];
				Vector3 v0 = quad.c0;
				Vector3 v1 = quad.c1;
				Vector3 v2 = quad.c2;
				Vector3 v3 = quad.c3;
				if (world)
				{
					v0 = worldToLocal.MultiplyPoint3x4(v0);
					v1 = worldToLocal.MultiplyPoint3x4(v1);
					v2 = worldToLocal.MultiplyPoint3x4(v2);
					v3 = worldToLocal.MultiplyPoint3x4(v3);
				}

				int vertex = vh.currentVertCount;
				vh.AddVert(v0, quad.color, quad.uv0);
				vh.AddVert(v1, quad.color, quad.uv1);
				vh.AddVert(v2, quad.color, quad.uv2);
				vh.AddVert(v3, quad.color, quad.uv3);
				vh.AddTriangle(vertex, vertex + 1, vertex + 2);
				vh.AddTriangle(vertex + 2, vertex + 3, vertex);
			}
		}
		

		/// <summary>
		/// Evaluate uvs for simple billboard without animations
		/// </summary>
		/// <param name="uvs"></param>
		private void EvaluateQuadUVs(Vector2[] uvs)
		{
			uvs[0] = UvBottomLeft;
			uvs[1] = UvTopLeft;
			uvs[2] = UvTopRight;
			uvs[3] = UvBottomRight;
		}
		
		/// <summary>
		/// Evaluate uvs for billboard with texturesheet animation
		/// </summary>
		/// <param name="particle">target particle</param>
		/// <param name="timeAlive"></param>
		/// <param name="uvs"></param>
		private void EvaluateTexturesheetUVs(ParticleSystem.Particle particle, float timeAlive, Vector2[] uvs)
		{
			var textureAnimator = ParticleSystem.textureSheetAnimation;

			float lifeTimePerCycle = particle.startLifetime / textureAnimator.cycleCount;
			float timePerCycle = timeAlive % lifeTimePerCycle;
			float timeAliveAnim01 = timePerCycle / lifeTimePerCycle; // in percents


			var totalFramesCount = textureAnimator.numTilesY * textureAnimator.numTilesX;
			var frame01 = textureAnimator.frameOverTime.Evaluate(timeAliveAnim01);

			var frame = 0f;
			switch (textureAnimator.animation)
			{
				case ParticleSystemAnimationType.WholeSheet:
				{
					frame = Mathf.Clamp(Mathf.Floor(frame01 * totalFramesCount), 0, totalFramesCount - 1);
					break;
				}
				case ParticleSystemAnimationType.SingleRow:
				{
					frame = Mathf.Clamp(Mathf.Floor(frame01 * textureAnimator.numTilesX), 0, textureAnimator.numTilesX - 1);
					int row = textureAnimator.rowIndex;
					if (textureAnimator.useRandomRow)
					{
						Random.InitState((int) particle.randomSeed);
						row = Random.Range(0, textureAnimator.numTilesY);
					}
					frame += row * textureAnimator.numTilesX;
					break;
				}
			}

			int x = (int) frame % textureAnimator.numTilesX;
			int y = (int) frame / textureAnimator.numTilesX;


			var xDelta = 1f / textureAnimator.numTilesX;
			var yDelta = 1f / textureAnimator.numTilesY;
			y = textureAnimator.numTilesY - 1 - y;
			var sX = x * xDelta;
			var sY = y * yDelta;
			var eX = sX + xDelta;
			var eY = sY + yDelta;

			uvs[0] = new Vector2(sX, sY);
			uvs[1] = new Vector2(sX, eY);
			uvs[2] = new Vector2(eX, eY);
			uvs[3] = new Vector2(eX, sY);
		}
		
		
		/// <summary>
		/// Evaluate size and roatation of particle in streched billboard mode
		/// </summary>
		/// <param name="particle">particle</param>
		/// <param name="timeAlive01">current life time percent [0,1] range</param>
		/// <param name="size3D">particle size</param>
		/// <param name="rotation">particle rotation</param>
		private void GetStrechedBillboardsSizeAndRotation(ParticleSystem.Particle particle, float timeAlive01,
			ref Vector3 size3D, out Quaternion rotation)
		{
			var velocityOverLifeTime = Vector3.zero;

			if (ParticleSystem.velocityOverLifetime.enabled)
			{
				velocityOverLifeTime.x = ParticleSystem.velocityOverLifetime.x.Evaluate(timeAlive01);
				velocityOverLifeTime.y = ParticleSystem.velocityOverLifetime.y.Evaluate(timeAlive01);
				velocityOverLifeTime.z = ParticleSystem.velocityOverLifetime.z.Evaluate(timeAlive01);
			}
		    
			var finalVelocity = particle.velocity + velocityOverLifeTime;
			var ang = Vector3.Angle(finalVelocity,  Vector3.up);
			var horizontalDirection = finalVelocity.x < 0 ? 1 : -1;
			rotation = Quaternion.Euler(new Vector3(0,0, ang*horizontalDirection));
			size3D.y *=m_StretchedLenghScale;
			size3D+= new Vector3(0, m_StretchedSpeedScale*finalVelocity.magnitude);
		}
	}


	/// <summary>
	/// Particles Render Modes
	/// </summary>
    public enum UiParticleRenderMode
    {
        Billboard,
        StreachedBillboard
    }
}
