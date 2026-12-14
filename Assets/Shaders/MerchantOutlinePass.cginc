#ifndef OUTLINE_OFFSET
#define OUTLINE_OFFSET float2(0, 0)
#endif

#include "UnitySprites.cginc"

float _OutlinePixelSize;
float _PixelsPerUnit;
fixed4 _OutlineColor;

v2f OutlineVert(appdata_t IN)
{
    v2f OUT;

    UNITY_SETUP_INSTANCE_ID(IN);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);

    float4 pos = UnityFlipSprite(IN.vertex, _Flip);
    pos.xy += OUTLINE_OFFSET * (_OutlinePixelSize / _PixelsPerUnit);
    OUT.vertex = UnityObjectToClipPos(pos);
    OUT.texcoord = IN.texcoord;
    OUT.color = IN.color * _Color * _RendererColor;

    #ifdef PIXELSNAP_ON
    OUT.vertex = UnityPixelSnap(OUT.vertex);
    #endif

    return OUT;
}

fixed4 OutlineFrag(v2f IN) : SV_Target
{
    fixed4 sprite = SampleSpriteTexture(IN.texcoord);
    fixed4 c = _OutlineColor;
    c.a *= sprite.a * IN.color.a;
    c.rgb *= c.a;
    return c;
}
