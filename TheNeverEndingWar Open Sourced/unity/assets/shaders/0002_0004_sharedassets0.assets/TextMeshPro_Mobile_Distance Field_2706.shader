//////////////////////////////////////////
//
// NOTE: This is *not* a valid shader file
//
///////////////////////////////////////////
Shader "TextMeshPro/Mobile/Distance Field" {
Properties {

_FaceColor ("Face Color", Color) = (1,1,1,1)

_FaceDilate ("Face Dilate", Range(-1, 1)) = 0.0

_OutlineColor ("Outline Color", Color) = (0,0,0,1)

_OutlineWidth ("Outline Thickness", Range(0, 1)) = 0.0

_OutlineSoftness ("Outline Softness", Range(0, 1)) = 0.0

_UnderlayColor ("Border Color", Color) = (0,0,0,0.5)

_UnderlayOffsetX ("Border OffsetX", Range(-1, 1)) = 0.0

_UnderlayOffsetY ("Border OffsetY", Range(-1, 1)) = 0.0

_UnderlayDilate ("Border Dilate", Range(-1, 1)) = 0.0

_UnderlaySoftness ("Border Softness", Range(0, 1)) = 0.0

_WeightNormal ("Weight Normal", Float) = 0.0

_WeightBold ("Weight Bold", Float) = 0.5

_ShaderFlags ("Flags", Float) = 0.0

_ScaleRatioA ("Scale RatioA", Float) = 1.0

_ScaleRatioB ("Scale RatioB", Float) = 1.0

_ScaleRatioC ("Scale RatioC", Float) = 1.0

_MainTex ("Font Atlas", 2D) = "white" { }

_TextureWidth ("Texture Width", Float) = 512.0

_TextureHeight ("Texture Height", Float) = 512.0

_GradientScale ("Gradient Scale", Float) = 5.0

_ScaleX ("Scale X", Float) = 1.0

_ScaleY ("Scale Y", Float) = 1.0

_PerspectiveFilter ("Perspective Correction", Range(0, 1)) = 0.875

_Sharpness ("Sharpness", Range(-1, 1)) = 0.0

_VertexOffsetX ("Vertex OffsetX", Float) = 0.0

_VertexOffsetY ("Vertex OffsetY", Float) = 0.0

_ClipRect ("Clip Rect", Vector) = (-32767,-32767,32767,32767)

_MaskSoftnessX ("Mask SoftnessX", Float) = 0.0

_MaskSoftnessY ("Mask SoftnessY", Float) = 0.0

_StencilComp ("Stencil Comparison", Float) = 8.0

_Stencil ("Stencil ID", Float) = 0.0

_StencilOp ("Stencil Operation", Float) = 0.0

_StencilWriteMask ("Stencil Write Mask", Float) = 255.0

_StencilReadMask ("Stencil Read Mask", Float) = 255.0

_CullMode ("Cull Mode", Float) = 0.0

_ColorMask ("Color Mask", Float) = 15.0

}
SubShader {
 Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
 Pass {
  Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent" "RenderType" = "Transparent" }
 ZTest Off
 ZWrite Off
 Cull Off
  GpuProgramID 36118
Program "vp" {
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ScreenParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _FaceColor;
uniform 	float _FaceDilate;
uniform 	float _OutlineSoftness;
uniform 	mediump vec4 _OutlineColor;
uniform 	float _OutlineWidth;
uniform 	float _WeightNormal;
uniform 	float _WeightBold;
uniform 	float _ScaleRatioA;
uniform 	float _VertexOffsetX;
uniform 	float _VertexOffsetY;
uniform 	vec4 _ClipRect;
uniform 	float _MaskSoftnessX;
uniform 	float _MaskSoftnessY;
uniform 	float _GradientScale;
uniform 	float _ScaleX;
uniform 	float _ScaleY;
uniform 	float _PerspectiveFilter;
uniform 	float _Sharpness;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
uniform 	int _UIVertexColorAlwaysGammaSpace;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
mediump vec4 vs_COLOR1;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_TEXCOORD1;
mediump vec4 vs_TEXCOORD2;
vec2 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec3 u_xlatb2;
vec4 u_xlat3;
mediump vec4 u_xlat16_3;
vec4 u_xlat4;
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
float u_xlat6;
float u_xlat12;
vec2 u_xlat13;
float u_xlat18;
bool u_xlatb18;
float u_xlat19;
void main()
{
    u_xlat0.xy = in_POSITION0.xy + vec2(_VertexOffsetX, _VertexOffsetY);
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat2 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlat1.xyz = (-u_xlat1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat3 = u_xlat2.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat2.xxxx + u_xlat3;
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat2.zzzz + u_xlat3;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat2.wwww + u_xlat3;
    gl_Position = u_xlat2;
    u_xlat16_4.xyz = in_COLOR0.xyz * vec3(0.265884995, 0.265884995, 0.265884995) + vec3(0.736584008, 0.736584008, 0.736584008);
    u_xlat16_4.xyz = in_COLOR0.xyz * u_xlat16_4.xyz + vec3(-0.00980184041, -0.00980184041, -0.00980184041);
    u_xlat16_4.xyz = in_COLOR0.xyz * u_xlat16_4.xyz + vec3(0.00319697009, 0.00319697009, 0.00319697009);
    u_xlat16_5.xyz = in_COLOR0.xyz * vec3(0.0849710032, 0.0849710032, 0.0849710032) + vec3(-0.000163029006, -0.000163029006, -0.000163029006);
    u_xlatb2.xyz = lessThan(in_COLOR0.xyzx, vec4(0.0725490004, 0.0725490004, 0.0725490004, 0.0)).xyz;
    {
        vec3 hlslcc_movcTemp = u_xlat16_4;
        hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16_5.x : u_xlat16_4.x;
        hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16_5.y : u_xlat16_4.y;
        hlslcc_movcTemp.z = (u_xlatb2.z) ? u_xlat16_5.z : u_xlat16_4.z;
        u_xlat16_4 = hlslcc_movcTemp;
    }
    u_xlat16_3.xyz = (int(_UIVertexColorAlwaysGammaSpace) != 0) ? u_xlat16_4.xyz : in_COLOR0.xyz;
    u_xlat16_3.w = in_COLOR0.w;
    u_xlat16_3 = u_xlat16_3 * _FaceColor;
    u_xlat16_3.xyz = u_xlat16_3.www * u_xlat16_3.xyz;
    vs_COLOR0 = u_xlat16_3;
    u_xlat12 = in_COLOR0.w * _OutlineColor.w;
    u_xlat4.xyz = _OutlineColor.xyz * vec3(u_xlat12) + (-u_xlat16_3.xyz);
    u_xlat4.w = _OutlineColor.w * in_COLOR0.w + (-u_xlat16_3.w);
    u_xlat12 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat12 = inversesqrt(u_xlat12);
    u_xlat1.xyz = vec3(u_xlat12) * u_xlat1.xyz;
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat12 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat12 = inversesqrt(u_xlat12);
    u_xlat2.xyz = vec3(u_xlat12) * u_xlat2.xyz;
    u_xlat12 = dot(u_xlat2.xyz, u_xlat1.xyz);
    u_xlat1.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat1.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat1.xy;
    u_xlat1.xy = abs(u_xlat1.xy) * vec2(_ScaleX, _ScaleY);
    u_xlat1.xy = u_xlat2.ww / u_xlat1.xy;
    u_xlat18 = dot(u_xlat1.xy, u_xlat1.xy);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat13.x = abs(in_TEXCOORD0.w) * _GradientScale;
    u_xlat19 = _Sharpness + 1.0;
    u_xlat13.x = u_xlat19 * u_xlat13.x;
    u_xlat19 = u_xlat18 * u_xlat13.x;
    u_xlat2.x = (-_PerspectiveFilter) + 1.0;
    u_xlat2.x = abs(u_xlat19) * u_xlat2.x;
    u_xlat18 = u_xlat18 * u_xlat13.x + (-u_xlat2.x);
    u_xlat12 = abs(u_xlat12) * u_xlat18 + u_xlat2.x;
    u_xlatb18 = hlslcc_mtx4x4glstate_matrix_projection[3].w==0.0;
    u_xlat12 = (u_xlatb18) ? u_xlat12 : u_xlat19;
    u_xlat18 = _OutlineSoftness * _ScaleRatioA;
    u_xlat18 = u_xlat18 * u_xlat12 + 1.0;
    u_xlat2.x = u_xlat12 / u_xlat18;
    u_xlat12 = _OutlineWidth * _ScaleRatioA;
    u_xlat12 = u_xlat2.x * u_xlat12;
    u_xlat18 = min(u_xlat12, 1.0);
    u_xlat18 = sqrt(u_xlat18);
    u_xlat3 = vec4(u_xlat18) * u_xlat4 + u_xlat16_3;
    vs_COLOR1 = u_xlat3;
    u_xlat3 = max(_ClipRect, vec4(-2e+10, -2e+10, -2e+10, -2e+10));
    u_xlat3 = min(u_xlat3, vec4(2e+10, 2e+10, 2e+10, 2e+10));
    u_xlat13.xy = u_xlat0.xy + (-u_xlat3.xy);
    u_xlat0.xy = u_xlat0.xy * vec2(2.0, 2.0) + (-u_xlat3.xy);
    u_xlat4.xy = (-u_xlat3.zw) + u_xlat0.xy;
    u_xlat0.xy = (-u_xlat3.xy) + u_xlat3.zw;
    vs_TEXCOORD0.zw = u_xlat13.xy / u_xlat0.xy;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlatb0 = 0.0>=in_TEXCOORD0.w;
    u_xlat0.x = u_xlatb0 ? 1.0 : float(0.0);
    u_xlat6 = (-_WeightNormal) + _WeightBold;
    u_xlat0.x = u_xlat0.x * u_xlat6 + _WeightNormal;
    u_xlat0.x = u_xlat0.x * 0.25 + _FaceDilate;
    u_xlat0.x = u_xlat0.x * _ScaleRatioA;
    u_xlat0.x = (-u_xlat0.x) * 0.5 + 0.5;
    u_xlat2.w = u_xlat0.x * u_xlat2.x + -0.5;
    u_xlat2.y = (-u_xlat12) * 0.5 + u_xlat2.w;
    u_xlat2.z = u_xlat12 * 0.5 + u_xlat2.w;
    vs_TEXCOORD1 = u_xlat2;
    u_xlat0.xy = max(vec2(_MaskSoftnessX, _MaskSoftnessY), vec2(_UIMaskSoftnessX, _UIMaskSoftnessY));
    u_xlat0.xy = u_xlat0.xy * vec2(0.25, 0.25) + u_xlat1.xy;
    u_xlat4.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    vs_TEXCOORD2 = u_xlat4;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in highp  vec4 vs_TEXCOORD0;
in mediump  vec4 vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
mediump float u_xlat16_0;
mediump float u_xlat16_1;
void main()
{
    u_xlat16_0 = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat16_1 = u_xlat16_0 * vs_TEXCOORD1.x + (-vs_TEXCOORD1.w);
    u_xlat16_1 = clamp(u_xlat16_1, 0.0, 1.0);
    SV_Target0 = vec4(u_xlat16_1) * vs_COLOR0;
    return;
}

#endif
"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ScreenParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _FaceColor;
uniform 	float _FaceDilate;
uniform 	float _OutlineSoftness;
uniform 	mediump vec4 _OutlineColor;
uniform 	float _OutlineWidth;
uniform 	float _WeightNormal;
uniform 	float _WeightBold;
uniform 	float _ScaleRatioA;
uniform 	float _VertexOffsetX;
uniform 	float _VertexOffsetY;
uniform 	vec4 _ClipRect;
uniform 	float _MaskSoftnessX;
uniform 	float _MaskSoftnessY;
uniform 	float _GradientScale;
uniform 	float _ScaleX;
uniform 	float _ScaleY;
uniform 	float _PerspectiveFilter;
uniform 	float _Sharpness;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
uniform 	int _UIVertexColorAlwaysGammaSpace;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
flat out highp uint vs_BLENDINDICES0;
out mediump vec4 vs_COLOR0;
mediump vec4 vs_COLOR1;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_TEXCOORD1;
mediump vec4 vs_TEXCOORD2;
vec4 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec3 u_xlat4;
mediump vec4 u_xlat16_4;
bvec3 u_xlatb4;
vec4 u_xlat5;
mediump vec3 u_xlat16_5;
vec4 u_xlat6;
mediump vec3 u_xlat16_6;
vec2 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat11;
vec2 u_xlat18;
float u_xlat24;
int u_xlati24;
bool u_xlatb24;
float u_xlat26;
float u_xlat28;
uint u_xlatu28;
void main()
{
    u_xlatb0 = 0.0>=in_TEXCOORD0.w;
    u_xlat0.x = u_xlatb0 ? 1.0 : float(0.0);
    u_xlat8.xy = in_POSITION0.xy + vec2(_VertexOffsetX, _VertexOffsetY);
    u_xlati24 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat8.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat8.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati24] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 2)] * u_xlat1.zzzz + u_xlat2;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 3)] * u_xlat1.wwww + u_xlat2;
    u_xlat2.xy = _ScreenParams.yy * hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati24 + 1)].xy;
    u_xlat2.xy = hlslcc_mtx4x4unity_StereoMatrixP[u_xlati24].xy * _ScreenParams.xx + u_xlat2.xy;
    u_xlat2.xy = abs(u_xlat2.xy) * vec2(_ScaleX, _ScaleY);
    u_xlat2.xy = u_xlat1.ww / u_xlat2.xy;
    u_xlat18.x = dot(u_xlat2.xy, u_xlat2.xy);
    u_xlat18.x = inversesqrt(u_xlat18.x);
    u_xlat26 = abs(in_TEXCOORD0.w) * _GradientScale;
    u_xlat3.x = _Sharpness + 1.0;
    u_xlat26 = u_xlat26 * u_xlat3.x;
    u_xlat3.x = u_xlat26 * u_xlat18.x;
    u_xlatb24 = 0.0==hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati24 + 3)].w;
    if(u_xlatb24){
        u_xlat24 = (-_PerspectiveFilter) + 1.0;
        u_xlat24 = u_xlat24 * abs(u_xlat3.x);
        u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
        u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
        u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
        u_xlat11.x = dot(u_xlat4.xyz, u_xlat4.xyz);
        u_xlat11.x = inversesqrt(u_xlat11.x);
        u_xlat11.xyz = u_xlat11.xxx * u_xlat4.xyz;
        u_xlat4.xyz = u_xlat8.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat8.xxx + u_xlat4.xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat4.xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat4.xyz;
        u_xlatu28 = gl_ViewID_OVR;
        u_xlat4.xyz = (-u_xlat4.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu28)].xyz;
        u_xlat28 = dot(u_xlat4.xyz, u_xlat4.xyz);
        u_xlat28 = inversesqrt(u_xlat28);
        u_xlat4.xyz = vec3(u_xlat28) * u_xlat4.xyz;
        u_xlat11.x = dot(u_xlat11.xyz, u_xlat4.xyz);
        u_xlat18.x = u_xlat18.x * u_xlat26 + (-u_xlat24);
        u_xlat3.x = abs(u_xlat11.x) * u_xlat18.x + u_xlat24;
    }
    u_xlat24 = (-_WeightNormal) + _WeightBold;
    u_xlat0.x = u_xlat0.x * u_xlat24 + _WeightNormal;
    u_xlat0.x = u_xlat0.x * 0.25 + _FaceDilate;
    u_xlat0.x = u_xlat0.x * _ScaleRatioA;
    u_xlat24 = _OutlineSoftness * _ScaleRatioA;
    u_xlat24 = u_xlat24 * u_xlat3.x + 1.0;
    u_xlat3.x = u_xlat3.x / u_xlat24;
    u_xlat0.x = (-u_xlat0.x) * 0.5 + 0.5;
    u_xlat3.w = u_xlat0.x * u_xlat3.x + -0.5;
    u_xlat0.x = _OutlineWidth * _ScaleRatioA;
    u_xlat0.x = u_xlat3.x * u_xlat0.x;
    u_xlat16_5.xyz = in_COLOR0.xyz * vec3(0.0849710032, 0.0849710032, 0.0849710032) + vec3(-0.000163029006, -0.000163029006, -0.000163029006);
    u_xlat16_6.xyz = in_COLOR0.xyz * vec3(0.265884995, 0.265884995, 0.265884995) + vec3(0.736584008, 0.736584008, 0.736584008);
    u_xlat16_6.xyz = in_COLOR0.xyz * u_xlat16_6.xyz + vec3(-0.00980184041, -0.00980184041, -0.00980184041);
    u_xlat16_6.xyz = in_COLOR0.xyz * u_xlat16_6.xyz + vec3(0.00319697009, 0.00319697009, 0.00319697009);
    u_xlatb4.xyz = lessThan(in_COLOR0.xyzx, vec4(0.0725490004, 0.0725490004, 0.0725490004, 0.0)).xyz;
    {
        vec3 hlslcc_movcTemp = u_xlat16_5;
        hlslcc_movcTemp.x = (u_xlatb4.x) ? u_xlat16_5.x : u_xlat16_6.x;
        hlslcc_movcTemp.y = (u_xlatb4.y) ? u_xlat16_5.y : u_xlat16_6.y;
        hlslcc_movcTemp.z = (u_xlatb4.z) ? u_xlat16_5.z : u_xlat16_6.z;
        u_xlat16_5 = hlslcc_movcTemp;
    }
    u_xlat16_4.xyz = (int(_UIVertexColorAlwaysGammaSpace) != 0) ? u_xlat16_5.xyz : in_COLOR0.xyz;
    u_xlat16_4.w = in_COLOR0.w;
    u_xlat16_4 = u_xlat16_4 * _FaceColor;
    u_xlat16_4.xyz = u_xlat16_4.www * u_xlat16_4.xyz;
    u_xlat24 = in_COLOR0.w * _OutlineColor.w;
    u_xlat18.x = min(u_xlat0.x, 1.0);
    u_xlat18.x = sqrt(u_xlat18.x);
    u_xlat5.xyz = _OutlineColor.xyz * vec3(u_xlat24) + (-u_xlat16_4.xyz);
    u_xlat5.w = _OutlineColor.w * in_COLOR0.w + (-u_xlat16_4.w);
    u_xlat5 = u_xlat18.xxxx * u_xlat5 + u_xlat16_4;
    u_xlat6 = max(_ClipRect, vec4(-2e+10, -2e+10, -2e+10, -2e+10));
    u_xlat6 = min(u_xlat6, vec4(2e+10, 2e+10, 2e+10, 2e+10));
    u_xlat18.xy = u_xlat8.xy + (-u_xlat6.xy);
    u_xlat7.xy = (-u_xlat6.xy) + u_xlat6.zw;
    vs_TEXCOORD0.zw = u_xlat18.xy / u_xlat7.xy;
    u_xlat3.y = (-u_xlat0.x) * 0.5 + u_xlat3.w;
    u_xlat3.z = u_xlat0.x * 0.5 + u_xlat3.w;
    u_xlat0.xw = max(vec2(_MaskSoftnessX, _MaskSoftnessY), vec2(_UIMaskSoftnessX, _UIMaskSoftnessY));
    u_xlat8.xy = u_xlat8.xy * vec2(2.0, 2.0) + (-u_xlat6.xy);
    u_xlat6.xy = (-u_xlat6.zw) + u_xlat8.xy;
    u_xlat0.xy = u_xlat0.xw * vec2(0.25, 0.25) + u_xlat2.xy;
    u_xlat6.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    gl_Position = u_xlat1;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    vs_COLOR0 = u_xlat16_4;
    vs_COLOR1 = u_xlat5;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1 = u_xlat3;
    vs_TEXCOORD2 = u_xlat6;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in highp  vec4 vs_TEXCOORD0;
in mediump  vec4 vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
mediump float u_xlat16_0;
mediump float u_xlat16_1;
void main()
{
    u_xlat16_0 = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat16_1 = u_xlat16_0 * vs_TEXCOORD1.x + (-vs_TEXCOORD1.w);
    u_xlat16_1 = clamp(u_xlat16_1, 0.0, 1.0);
    SV_Target0 = vec4(u_xlat16_1) * vs_COLOR0;
    return;
}

#endif
"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "OUTLINE_ON" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ScreenParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _FaceColor;
uniform 	float _FaceDilate;
uniform 	float _OutlineSoftness;
uniform 	mediump vec4 _OutlineColor;
uniform 	float _OutlineWidth;
uniform 	float _WeightNormal;
uniform 	float _WeightBold;
uniform 	float _ScaleRatioA;
uniform 	float _VertexOffsetX;
uniform 	float _VertexOffsetY;
uniform 	vec4 _ClipRect;
uniform 	float _MaskSoftnessX;
uniform 	float _MaskSoftnessY;
uniform 	float _GradientScale;
uniform 	float _ScaleX;
uniform 	float _ScaleY;
uniform 	float _PerspectiveFilter;
uniform 	float _Sharpness;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
uniform 	int _UIVertexColorAlwaysGammaSpace;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out mediump vec4 vs_COLOR1;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_TEXCOORD1;
mediump vec4 vs_TEXCOORD2;
vec2 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec3 u_xlatb2;
vec4 u_xlat3;
mediump vec4 u_xlat16_3;
vec4 u_xlat4;
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
float u_xlat6;
float u_xlat12;
vec2 u_xlat13;
float u_xlat18;
bool u_xlatb18;
float u_xlat19;
void main()
{
    u_xlat0.xy = in_POSITION0.xy + vec2(_VertexOffsetX, _VertexOffsetY);
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat2 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlat1.xyz = (-u_xlat1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat3 = u_xlat2.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat2.xxxx + u_xlat3;
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat2.zzzz + u_xlat3;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat2.wwww + u_xlat3;
    gl_Position = u_xlat2;
    u_xlat16_4.xyz = in_COLOR0.xyz * vec3(0.265884995, 0.265884995, 0.265884995) + vec3(0.736584008, 0.736584008, 0.736584008);
    u_xlat16_4.xyz = in_COLOR0.xyz * u_xlat16_4.xyz + vec3(-0.00980184041, -0.00980184041, -0.00980184041);
    u_xlat16_4.xyz = in_COLOR0.xyz * u_xlat16_4.xyz + vec3(0.00319697009, 0.00319697009, 0.00319697009);
    u_xlat16_5.xyz = in_COLOR0.xyz * vec3(0.0849710032, 0.0849710032, 0.0849710032) + vec3(-0.000163029006, -0.000163029006, -0.000163029006);
    u_xlatb2.xyz = lessThan(in_COLOR0.xyzx, vec4(0.0725490004, 0.0725490004, 0.0725490004, 0.0)).xyz;
    {
        vec3 hlslcc_movcTemp = u_xlat16_4;
        hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16_5.x : u_xlat16_4.x;
        hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16_5.y : u_xlat16_4.y;
        hlslcc_movcTemp.z = (u_xlatb2.z) ? u_xlat16_5.z : u_xlat16_4.z;
        u_xlat16_4 = hlslcc_movcTemp;
    }
    u_xlat16_3.xyz = (int(_UIVertexColorAlwaysGammaSpace) != 0) ? u_xlat16_4.xyz : in_COLOR0.xyz;
    u_xlat16_3.w = in_COLOR0.w;
    u_xlat16_3 = u_xlat16_3 * _FaceColor;
    u_xlat16_3.xyz = u_xlat16_3.www * u_xlat16_3.xyz;
    vs_COLOR0 = u_xlat16_3;
    u_xlat12 = in_COLOR0.w * _OutlineColor.w;
    u_xlat4.xyz = _OutlineColor.xyz * vec3(u_xlat12) + (-u_xlat16_3.xyz);
    u_xlat4.w = _OutlineColor.w * in_COLOR0.w + (-u_xlat16_3.w);
    u_xlat12 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat12 = inversesqrt(u_xlat12);
    u_xlat1.xyz = vec3(u_xlat12) * u_xlat1.xyz;
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat12 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat12 = inversesqrt(u_xlat12);
    u_xlat2.xyz = vec3(u_xlat12) * u_xlat2.xyz;
    u_xlat12 = dot(u_xlat2.xyz, u_xlat1.xyz);
    u_xlat1.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat1.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat1.xy;
    u_xlat1.xy = abs(u_xlat1.xy) * vec2(_ScaleX, _ScaleY);
    u_xlat1.xy = u_xlat2.ww / u_xlat1.xy;
    u_xlat18 = dot(u_xlat1.xy, u_xlat1.xy);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat13.x = abs(in_TEXCOORD0.w) * _GradientScale;
    u_xlat19 = _Sharpness + 1.0;
    u_xlat13.x = u_xlat19 * u_xlat13.x;
    u_xlat19 = u_xlat18 * u_xlat13.x;
    u_xlat2.x = (-_PerspectiveFilter) + 1.0;
    u_xlat2.x = abs(u_xlat19) * u_xlat2.x;
    u_xlat18 = u_xlat18 * u_xlat13.x + (-u_xlat2.x);
    u_xlat12 = abs(u_xlat12) * u_xlat18 + u_xlat2.x;
    u_xlatb18 = hlslcc_mtx4x4glstate_matrix_projection[3].w==0.0;
    u_xlat12 = (u_xlatb18) ? u_xlat12 : u_xlat19;
    u_xlat18 = _OutlineSoftness * _ScaleRatioA;
    u_xlat18 = u_xlat18 * u_xlat12 + 1.0;
    u_xlat2.x = u_xlat12 / u_xlat18;
    u_xlat12 = _OutlineWidth * _ScaleRatioA;
    u_xlat12 = u_xlat2.x * u_xlat12;
    u_xlat18 = min(u_xlat12, 1.0);
    u_xlat18 = sqrt(u_xlat18);
    u_xlat3 = vec4(u_xlat18) * u_xlat4 + u_xlat16_3;
    vs_COLOR1 = u_xlat3;
    u_xlat3 = max(_ClipRect, vec4(-2e+10, -2e+10, -2e+10, -2e+10));
    u_xlat3 = min(u_xlat3, vec4(2e+10, 2e+10, 2e+10, 2e+10));
    u_xlat13.xy = u_xlat0.xy + (-u_xlat3.xy);
    u_xlat0.xy = u_xlat0.xy * vec2(2.0, 2.0) + (-u_xlat3.xy);
    u_xlat4.xy = (-u_xlat3.zw) + u_xlat0.xy;
    u_xlat0.xy = (-u_xlat3.xy) + u_xlat3.zw;
    vs_TEXCOORD0.zw = u_xlat13.xy / u_xlat0.xy;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlatb0 = 0.0>=in_TEXCOORD0.w;
    u_xlat0.x = u_xlatb0 ? 1.0 : float(0.0);
    u_xlat6 = (-_WeightNormal) + _WeightBold;
    u_xlat0.x = u_xlat0.x * u_xlat6 + _WeightNormal;
    u_xlat0.x = u_xlat0.x * 0.25 + _FaceDilate;
    u_xlat0.x = u_xlat0.x * _ScaleRatioA;
    u_xlat0.x = (-u_xlat0.x) * 0.5 + 0.5;
    u_xlat2.w = u_xlat0.x * u_xlat2.x + -0.5;
    u_xlat2.y = (-u_xlat12) * 0.5 + u_xlat2.w;
    u_xlat2.z = u_xlat12 * 0.5 + u_xlat2.w;
    vs_TEXCOORD1 = u_xlat2;
    u_xlat0.xy = max(vec2(_MaskSoftnessX, _MaskSoftnessY), vec2(_UIMaskSoftnessX, _UIMaskSoftnessY));
    u_xlat0.xy = u_xlat0.xy * vec2(0.25, 0.25) + u_xlat1.xy;
    u_xlat4.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    vs_TEXCOORD2 = u_xlat4;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in mediump  vec4 vs_COLOR1;
in highp  vec4 vs_TEXCOORD0;
in mediump  vec4 vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec4 u_xlat16_0;
mediump float u_xlat16_1;
mediump vec2 u_xlat16_2;
void main()
{
    u_xlat16_0 = vs_COLOR0 + (-vs_COLOR1);
    u_xlat16_1 = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat16_2.xy = vec2(u_xlat16_1) * vs_TEXCOORD1.xx + (-vs_TEXCOORD1.zy);
    u_xlat16_2.xy = clamp(u_xlat16_2.xy, 0.0, 1.0);
    u_xlat16_0 = u_xlat16_2.xxxx * u_xlat16_0 + vs_COLOR1;
    SV_Target0 = u_xlat16_2.yyyy * u_xlat16_0;
    return;
}

#endif
"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "OUTLINE_ON" "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ScreenParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _FaceColor;
uniform 	float _FaceDilate;
uniform 	float _OutlineSoftness;
uniform 	mediump vec4 _OutlineColor;
uniform 	float _OutlineWidth;
uniform 	float _WeightNormal;
uniform 	float _WeightBold;
uniform 	float _ScaleRatioA;
uniform 	float _VertexOffsetX;
uniform 	float _VertexOffsetY;
uniform 	vec4 _ClipRect;
uniform 	float _MaskSoftnessX;
uniform 	float _MaskSoftnessY;
uniform 	float _GradientScale;
uniform 	float _ScaleX;
uniform 	float _ScaleY;
uniform 	float _PerspectiveFilter;
uniform 	float _Sharpness;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
uniform 	int _UIVertexColorAlwaysGammaSpace;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
flat out highp uint vs_BLENDINDICES0;
out mediump vec4 vs_COLOR0;
out mediump vec4 vs_COLOR1;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_TEXCOORD1;
mediump vec4 vs_TEXCOORD2;
vec4 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec3 u_xlat4;
mediump vec4 u_xlat16_4;
bvec3 u_xlatb4;
vec4 u_xlat5;
mediump vec3 u_xlat16_5;
vec4 u_xlat6;
mediump vec3 u_xlat16_6;
vec2 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat11;
vec2 u_xlat18;
float u_xlat24;
int u_xlati24;
bool u_xlatb24;
float u_xlat26;
float u_xlat28;
uint u_xlatu28;
void main()
{
    u_xlatb0 = 0.0>=in_TEXCOORD0.w;
    u_xlat0.x = u_xlatb0 ? 1.0 : float(0.0);
    u_xlat8.xy = in_POSITION0.xy + vec2(_VertexOffsetX, _VertexOffsetY);
    u_xlati24 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat8.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat8.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati24] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 2)] * u_xlat1.zzzz + u_xlat2;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 3)] * u_xlat1.wwww + u_xlat2;
    u_xlat2.xy = _ScreenParams.yy * hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati24 + 1)].xy;
    u_xlat2.xy = hlslcc_mtx4x4unity_StereoMatrixP[u_xlati24].xy * _ScreenParams.xx + u_xlat2.xy;
    u_xlat2.xy = abs(u_xlat2.xy) * vec2(_ScaleX, _ScaleY);
    u_xlat2.xy = u_xlat1.ww / u_xlat2.xy;
    u_xlat18.x = dot(u_xlat2.xy, u_xlat2.xy);
    u_xlat18.x = inversesqrt(u_xlat18.x);
    u_xlat26 = abs(in_TEXCOORD0.w) * _GradientScale;
    u_xlat3.x = _Sharpness + 1.0;
    u_xlat26 = u_xlat26 * u_xlat3.x;
    u_xlat3.x = u_xlat26 * u_xlat18.x;
    u_xlatb24 = 0.0==hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati24 + 3)].w;
    if(u_xlatb24){
        u_xlat24 = (-_PerspectiveFilter) + 1.0;
        u_xlat24 = u_xlat24 * abs(u_xlat3.x);
        u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
        u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
        u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
        u_xlat11.x = dot(u_xlat4.xyz, u_xlat4.xyz);
        u_xlat11.x = inversesqrt(u_xlat11.x);
        u_xlat11.xyz = u_xlat11.xxx * u_xlat4.xyz;
        u_xlat4.xyz = u_xlat8.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat8.xxx + u_xlat4.xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat4.xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat4.xyz;
        u_xlatu28 = gl_ViewID_OVR;
        u_xlat4.xyz = (-u_xlat4.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu28)].xyz;
        u_xlat28 = dot(u_xlat4.xyz, u_xlat4.xyz);
        u_xlat28 = inversesqrt(u_xlat28);
        u_xlat4.xyz = vec3(u_xlat28) * u_xlat4.xyz;
        u_xlat11.x = dot(u_xlat11.xyz, u_xlat4.xyz);
        u_xlat18.x = u_xlat18.x * u_xlat26 + (-u_xlat24);
        u_xlat3.x = abs(u_xlat11.x) * u_xlat18.x + u_xlat24;
    }
    u_xlat24 = (-_WeightNormal) + _WeightBold;
    u_xlat0.x = u_xlat0.x * u_xlat24 + _WeightNormal;
    u_xlat0.x = u_xlat0.x * 0.25 + _FaceDilate;
    u_xlat0.x = u_xlat0.x * _ScaleRatioA;
    u_xlat24 = _OutlineSoftness * _ScaleRatioA;
    u_xlat24 = u_xlat24 * u_xlat3.x + 1.0;
    u_xlat3.x = u_xlat3.x / u_xlat24;
    u_xlat0.x = (-u_xlat0.x) * 0.5 + 0.5;
    u_xlat3.w = u_xlat0.x * u_xlat3.x + -0.5;
    u_xlat0.x = _OutlineWidth * _ScaleRatioA;
    u_xlat0.x = u_xlat3.x * u_xlat0.x;
    u_xlat16_5.xyz = in_COLOR0.xyz * vec3(0.0849710032, 0.0849710032, 0.0849710032) + vec3(-0.000163029006, -0.000163029006, -0.000163029006);
    u_xlat16_6.xyz = in_COLOR0.xyz * vec3(0.265884995, 0.265884995, 0.265884995) + vec3(0.736584008, 0.736584008, 0.736584008);
    u_xlat16_6.xyz = in_COLOR0.xyz * u_xlat16_6.xyz + vec3(-0.00980184041, -0.00980184041, -0.00980184041);
    u_xlat16_6.xyz = in_COLOR0.xyz * u_xlat16_6.xyz + vec3(0.00319697009, 0.00319697009, 0.00319697009);
    u_xlatb4.xyz = lessThan(in_COLOR0.xyzx, vec4(0.0725490004, 0.0725490004, 0.0725490004, 0.0)).xyz;
    {
        vec3 hlslcc_movcTemp = u_xlat16_5;
        hlslcc_movcTemp.x = (u_xlatb4.x) ? u_xlat16_5.x : u_xlat16_6.x;
        hlslcc_movcTemp.y = (u_xlatb4.y) ? u_xlat16_5.y : u_xlat16_6.y;
        hlslcc_movcTemp.z = (u_xlatb4.z) ? u_xlat16_5.z : u_xlat16_6.z;
        u_xlat16_5 = hlslcc_movcTemp;
    }
    u_xlat16_4.xyz = (int(_UIVertexColorAlwaysGammaSpace) != 0) ? u_xlat16_5.xyz : in_COLOR0.xyz;
    u_xlat16_4.w = in_COLOR0.w;
    u_xlat16_4 = u_xlat16_4 * _FaceColor;
    u_xlat16_4.xyz = u_xlat16_4.www * u_xlat16_4.xyz;
    u_xlat24 = in_COLOR0.w * _OutlineColor.w;
    u_xlat18.x = min(u_xlat0.x, 1.0);
    u_xlat18.x = sqrt(u_xlat18.x);
    u_xlat5.xyz = _OutlineColor.xyz * vec3(u_xlat24) + (-u_xlat16_4.xyz);
    u_xlat5.w = _OutlineColor.w * in_COLOR0.w + (-u_xlat16_4.w);
    u_xlat5 = u_xlat18.xxxx * u_xlat5 + u_xlat16_4;
    u_xlat6 = max(_ClipRect, vec4(-2e+10, -2e+10, -2e+10, -2e+10));
    u_xlat6 = min(u_xlat6, vec4(2e+10, 2e+10, 2e+10, 2e+10));
    u_xlat18.xy = u_xlat8.xy + (-u_xlat6.xy);
    u_xlat7.xy = (-u_xlat6.xy) + u_xlat6.zw;
    vs_TEXCOORD0.zw = u_xlat18.xy / u_xlat7.xy;
    u_xlat3.y = (-u_xlat0.x) * 0.5 + u_xlat3.w;
    u_xlat3.z = u_xlat0.x * 0.5 + u_xlat3.w;
    u_xlat0.xw = max(vec2(_MaskSoftnessX, _MaskSoftnessY), vec2(_UIMaskSoftnessX, _UIMaskSoftnessY));
    u_xlat8.xy = u_xlat8.xy * vec2(2.0, 2.0) + (-u_xlat6.xy);
    u_xlat6.xy = (-u_xlat6.zw) + u_xlat8.xy;
    u_xlat0.xy = u_xlat0.xw * vec2(0.25, 0.25) + u_xlat2.xy;
    u_xlat6.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    gl_Position = u_xlat1;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    vs_COLOR0 = u_xlat16_4;
    vs_COLOR1 = u_xlat5;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1 = u_xlat3;
    vs_TEXCOORD2 = u_xlat6;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in mediump  vec4 vs_COLOR1;
in highp  vec4 vs_TEXCOORD0;
in mediump  vec4 vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec4 u_xlat16_0;
mediump float u_xlat16_1;
mediump vec2 u_xlat16_2;
void main()
{
    u_xlat16_0 = vs_COLOR0 + (-vs_COLOR1);
    u_xlat16_1 = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat16_2.xy = vec2(u_xlat16_1) * vs_TEXCOORD1.xx + (-vs_TEXCOORD1.zy);
    u_xlat16_2.xy = clamp(u_xlat16_2.xy, 0.0, 1.0);
    u_xlat16_0 = u_xlat16_2.xxxx * u_xlat16_0 + vs_COLOR1;
    SV_Target0 = u_xlat16_2.yyyy * u_xlat16_0;
    return;
}

#endif
"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "OUTLINE_ON" "UNDERLAY_ON" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ScreenParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _FaceColor;
uniform 	float _FaceDilate;
uniform 	float _OutlineSoftness;
uniform 	mediump vec4 _OutlineColor;
uniform 	float _OutlineWidth;
uniform 	float _UnderlayOffsetX;
uniform 	float _UnderlayOffsetY;
uniform 	float _UnderlayDilate;
uniform 	float _UnderlaySoftness;
uniform 	float _WeightNormal;
uniform 	float _WeightBold;
uniform 	float _ScaleRatioA;
uniform 	float _ScaleRatioC;
uniform 	float _VertexOffsetX;
uniform 	float _VertexOffsetY;
uniform 	vec4 _ClipRect;
uniform 	float _MaskSoftnessX;
uniform 	float _MaskSoftnessY;
uniform 	float _TextureWidth;
uniform 	float _TextureHeight;
uniform 	float _GradientScale;
uniform 	float _ScaleX;
uniform 	float _ScaleY;
uniform 	float _PerspectiveFilter;
uniform 	float _Sharpness;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
uniform 	int _UIVertexColorAlwaysGammaSpace;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out mediump vec4 vs_COLOR1;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_TEXCOORD1;
mediump vec4 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out mediump vec2 vs_TEXCOORD4;
vec2 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec3 u_xlatb2;
vec4 u_xlat3;
mediump vec4 u_xlat16_3;
vec4 u_xlat4;
mediump vec4 u_xlat16_4;
vec4 u_xlat5;
mediump vec3 u_xlat16_5;
mediump vec4 u_xlat16_6;
vec3 u_xlat7;
float u_xlat14;
vec2 u_xlat15;
float u_xlat21;
bool u_xlatb21;
float u_xlat22;
void main()
{
    u_xlat0.xy = in_POSITION0.xy + vec2(_VertexOffsetX, _VertexOffsetY);
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat2 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlat1.xyz = (-u_xlat1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat3 = u_xlat2.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat2.xxxx + u_xlat3;
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat2.zzzz + u_xlat3;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat2.wwww + u_xlat3;
    gl_Position = u_xlat2;
    u_xlat16_4.xyz = in_COLOR0.xyz * vec3(0.265884995, 0.265884995, 0.265884995) + vec3(0.736584008, 0.736584008, 0.736584008);
    u_xlat16_4.xyz = in_COLOR0.xyz * u_xlat16_4.xyz + vec3(-0.00980184041, -0.00980184041, -0.00980184041);
    u_xlat16_4.xyz = in_COLOR0.xyz * u_xlat16_4.xyz + vec3(0.00319697009, 0.00319697009, 0.00319697009);
    u_xlat16_5.xyz = in_COLOR0.xyz * vec3(0.0849710032, 0.0849710032, 0.0849710032) + vec3(-0.000163029006, -0.000163029006, -0.000163029006);
    u_xlatb2.xyz = lessThan(in_COLOR0.xyzx, vec4(0.0725490004, 0.0725490004, 0.0725490004, 0.0)).xyz;
    {
        vec4 hlslcc_movcTemp = u_xlat16_4;
        hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16_5.x : u_xlat16_4.x;
        hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16_5.y : u_xlat16_4.y;
        hlslcc_movcTemp.z = (u_xlatb2.z) ? u_xlat16_5.z : u_xlat16_4.z;
        u_xlat16_4 = hlslcc_movcTemp;
    }
    u_xlat16_3.xyz = (int(_UIVertexColorAlwaysGammaSpace) != 0) ? u_xlat16_4.xyz : in_COLOR0.xyz;
    u_xlat16_3.w = 1.0;
    u_xlat16_4 = u_xlat16_3 * _FaceColor;
    u_xlat16_5.xyz = u_xlat16_4.www * u_xlat16_4.xyz;
    vs_COLOR0.xyz = u_xlat16_5.xyz;
    u_xlat5.xyz = (-u_xlat16_5.xyz);
    vs_COLOR0.w = _FaceColor.w;
    u_xlat5.w = (-u_xlat16_4.w);
    u_xlat16_6.xyz = _OutlineColor.www * _OutlineColor.xyz;
    u_xlat16_6.w = _OutlineColor.w;
    u_xlat5 = u_xlat5 + u_xlat16_6;
    u_xlat14 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat14 = inversesqrt(u_xlat14);
    u_xlat1.xyz = vec3(u_xlat14) * u_xlat1.xyz;
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat14 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat14 = inversesqrt(u_xlat14);
    u_xlat2.xyz = vec3(u_xlat14) * u_xlat2.xyz;
    u_xlat14 = dot(u_xlat2.xyz, u_xlat1.xyz);
    u_xlat1.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat1.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat1.xy;
    u_xlat1.xy = abs(u_xlat1.xy) * vec2(_ScaleX, _ScaleY);
    u_xlat1.xy = u_xlat2.ww / u_xlat1.xy;
    u_xlat21 = dot(u_xlat1.xy, u_xlat1.xy);
    u_xlat21 = inversesqrt(u_xlat21);
    u_xlat15.x = abs(in_TEXCOORD0.w) * _GradientScale;
    u_xlat22 = _Sharpness + 1.0;
    u_xlat15.x = u_xlat22 * u_xlat15.x;
    u_xlat22 = u_xlat21 * u_xlat15.x;
    u_xlat2.x = (-_PerspectiveFilter) + 1.0;
    u_xlat2.x = abs(u_xlat22) * u_xlat2.x;
    u_xlat21 = u_xlat21 * u_xlat15.x + (-u_xlat2.x);
    u_xlat14 = abs(u_xlat14) * u_xlat21 + u_xlat2.x;
    u_xlatb21 = hlslcc_mtx4x4glstate_matrix_projection[3].w==0.0;
    u_xlat14 = (u_xlatb21) ? u_xlat14 : u_xlat22;
    u_xlat21 = _OutlineSoftness * _ScaleRatioA;
    u_xlat21 = u_xlat21 * u_xlat14 + 1.0;
    u_xlat2.x = u_xlat14 / u_xlat21;
    u_xlat21 = _OutlineWidth * _ScaleRatioA;
    u_xlat21 = u_xlat2.x * u_xlat21;
    u_xlat15.x = min(u_xlat21, 1.0);
    u_xlat15.x = sqrt(u_xlat15.x);
    u_xlat5 = u_xlat5 * u_xlat15.xxxx;
    u_xlat4.xyz = u_xlat16_4.xyz * u_xlat16_4.www + u_xlat5.xyz;
    u_xlat4.w = u_xlat16_3.w * _FaceColor.w + u_xlat5.w;
    vs_COLOR1 = u_xlat4;
    u_xlat3 = max(_ClipRect, vec4(-2e+10, -2e+10, -2e+10, -2e+10));
    u_xlat3 = min(u_xlat3, vec4(2e+10, 2e+10, 2e+10, 2e+10));
    u_xlat15.xy = u_xlat0.xy + (-u_xlat3.xy);
    u_xlat0.xy = u_xlat0.xy * vec2(2.0, 2.0) + (-u_xlat3.xy);
    u_xlat4.xy = (-u_xlat3.zw) + u_xlat0.xy;
    u_xlat0.xy = (-u_xlat3.xy) + u_xlat3.zw;
    vs_TEXCOORD0.zw = u_xlat15.xy / u_xlat0.xy;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlatb0 = 0.0>=in_TEXCOORD0.w;
    u_xlat0.x = u_xlatb0 ? 1.0 : float(0.0);
    u_xlat7.x = (-_WeightNormal) + _WeightBold;
    u_xlat0.x = u_xlat0.x * u_xlat7.x + _WeightNormal;
    u_xlat0.x = u_xlat0.x * 0.25 + _FaceDilate;
    u_xlat0.x = u_xlat0.x * _ScaleRatioA;
    u_xlat0.x = (-u_xlat0.x) * 0.5 + 0.5;
    u_xlat2.w = u_xlat0.x * u_xlat2.x + -0.5;
    u_xlat2.y = (-u_xlat21) * 0.5 + u_xlat2.w;
    u_xlat2.z = u_xlat21 * 0.5 + u_xlat2.w;
    vs_TEXCOORD1 = u_xlat2;
    u_xlat7.xz = max(vec2(_MaskSoftnessX, _MaskSoftnessY), vec2(_UIMaskSoftnessX, _UIMaskSoftnessY));
    u_xlat7.xz = u_xlat7.xz * vec2(0.25, 0.25) + u_xlat1.xy;
    u_xlat4.zw = vec2(0.25, 0.25) / u_xlat7.xz;
    vs_TEXCOORD2 = u_xlat4;
    vs_TEXCOORD3.z = in_COLOR0.w;
    vs_TEXCOORD3.w = 0.0;
    u_xlat1 = vec4(_UnderlaySoftness, _UnderlayDilate, _UnderlayOffsetX, _UnderlayOffsetY) * vec4(vec4(_ScaleRatioC, _ScaleRatioC, _ScaleRatioC, _ScaleRatioC));
    u_xlat7.xz = (-u_xlat1.zw) * vec2(_GradientScale);
    u_xlat7.xz = u_xlat7.xz / vec2(_TextureWidth, _TextureHeight);
    vs_TEXCOORD3.xy = u_xlat7.xz + in_TEXCOORD0.xy;
    u_xlat7.x = u_xlat1.x * u_xlat14 + 1.0;
    u_xlat2.x = u_xlat14 / u_xlat7.x;
    u_xlat7.x = u_xlat1.y * u_xlat2.x;
    u_xlat0.x = u_xlat0.x * u_xlat2.x + -0.5;
    u_xlat2.y = (-u_xlat7.x) * 0.5 + u_xlat0.x;
    vs_TEXCOORD4.xy = u_xlat2.xy;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	mediump vec4 _UnderlayColor;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in mediump  vec4 vs_COLOR1;
in highp  vec4 vs_TEXCOORD0;
in mediump  vec4 vs_TEXCOORD1;
in highp  vec4 vs_TEXCOORD3;
in mediump  vec2 vs_TEXCOORD4;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
mediump vec4 u_xlat16_1;
mediump vec4 u_xlat16_2;
mediump vec2 u_xlat16_3;
void main()
{
    u_xlat16_0.x = texture(_MainTex, vs_TEXCOORD3.xy).w;
    u_xlat16_1.x = u_xlat16_0.x * vs_TEXCOORD4.x + (-vs_TEXCOORD4.y);
    u_xlat16_1.x = clamp(u_xlat16_1.x, 0.0, 1.0);
    u_xlat16_0.xyz = _UnderlayColor.www * _UnderlayColor.xyz;
    u_xlat16_0.w = _UnderlayColor.w;
    u_xlat0 = u_xlat16_1.xxxx * u_xlat16_0;
    u_xlat16_1 = vs_COLOR0 + (-vs_COLOR1);
    u_xlat16_2.x = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat16_3.xy = u_xlat16_2.xx * vs_TEXCOORD1.xx + (-vs_TEXCOORD1.zy);
    u_xlat16_3.xy = clamp(u_xlat16_3.xy, 0.0, 1.0);
    u_xlat16_1 = u_xlat16_3.xxxx * u_xlat16_1 + vs_COLOR1;
    u_xlat16_2 = u_xlat16_3.yyyy * u_xlat16_1;
    u_xlat16_1.x = (-u_xlat16_1.w) * u_xlat16_3.y + 1.0;
    u_xlat0 = u_xlat0 * u_xlat16_1.xxxx + u_xlat16_2;
    u_xlat0 = u_xlat0 * vs_TEXCOORD3.zzzz;
    SV_Target0 = u_xlat0;
    return;
}

#endif
"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "OUTLINE_ON" "STEREO_MULTIVIEW_ON" "UNDERLAY_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ScreenParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _FaceColor;
uniform 	float _FaceDilate;
uniform 	float _OutlineSoftness;
uniform 	mediump vec4 _OutlineColor;
uniform 	float _OutlineWidth;
uniform 	float _UnderlayOffsetX;
uniform 	float _UnderlayOffsetY;
uniform 	float _UnderlayDilate;
uniform 	float _UnderlaySoftness;
uniform 	float _WeightNormal;
uniform 	float _WeightBold;
uniform 	float _ScaleRatioA;
uniform 	float _ScaleRatioC;
uniform 	float _VertexOffsetX;
uniform 	float _VertexOffsetY;
uniform 	vec4 _ClipRect;
uniform 	float _MaskSoftnessX;
uniform 	float _MaskSoftnessY;
uniform 	float _TextureWidth;
uniform 	float _TextureHeight;
uniform 	float _GradientScale;
uniform 	float _ScaleX;
uniform 	float _ScaleY;
uniform 	float _PerspectiveFilter;
uniform 	float _Sharpness;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
uniform 	int _UIVertexColorAlwaysGammaSpace;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
flat out highp uint vs_BLENDINDICES0;
out mediump vec4 vs_COLOR0;
out mediump vec4 vs_COLOR1;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_TEXCOORD1;
mediump vec4 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out mediump vec2 vs_TEXCOORD4;
vec4 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
vec2 u_xlat3;
vec4 u_xlat4;
mediump vec4 u_xlat16_5;
vec4 u_xlat6;
mediump vec4 u_xlat16_6;
vec4 u_xlat7;
mediump vec4 u_xlat16_7;
vec4 u_xlat8;
vec2 u_xlat9;
vec3 u_xlat12;
bvec3 u_xlatb12;
vec2 u_xlat20;
vec2 u_xlat21;
float u_xlat27;
int u_xlati27;
bool u_xlatb27;
float u_xlat29;
float u_xlat31;
uint u_xlatu31;
void main()
{
    u_xlatb0 = 0.0>=in_TEXCOORD0.w;
    u_xlat0.x = u_xlatb0 ? 1.0 : float(0.0);
    u_xlat9.xy = in_POSITION0.xy + vec2(_VertexOffsetX, _VertexOffsetY);
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat9.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat9.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat1.zzzz + u_xlat2;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)] * u_xlat1.wwww + u_xlat2;
    u_xlat2.xy = _ScreenParams.yy * hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati27 + 1)].xy;
    u_xlat2.xy = hlslcc_mtx4x4unity_StereoMatrixP[u_xlati27].xy * _ScreenParams.xx + u_xlat2.xy;
    u_xlat2.xy = abs(u_xlat2.xy) * vec2(_ScaleX, _ScaleY);
    u_xlat2.xy = u_xlat1.ww / u_xlat2.xy;
    u_xlat20.x = dot(u_xlat2.xy, u_xlat2.xy);
    u_xlat20.x = inversesqrt(u_xlat20.x);
    u_xlat29 = abs(in_TEXCOORD0.w) * _GradientScale;
    u_xlat3.x = _Sharpness + 1.0;
    u_xlat29 = u_xlat29 * u_xlat3.x;
    u_xlat3.x = u_xlat29 * u_xlat20.x;
    u_xlatb27 = 0.0==hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati27 + 3)].w;
    if(u_xlatb27){
        u_xlat27 = (-_PerspectiveFilter) + 1.0;
        u_xlat27 = u_xlat27 * abs(u_xlat3.x);
        u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
        u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
        u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
        u_xlat12.x = dot(u_xlat4.xyz, u_xlat4.xyz);
        u_xlat12.x = inversesqrt(u_xlat12.x);
        u_xlat12.xyz = u_xlat12.xxx * u_xlat4.xyz;
        u_xlat4.xyz = u_xlat9.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat9.xxx + u_xlat4.xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat4.xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat4.xyz;
        u_xlatu31 = gl_ViewID_OVR;
        u_xlat4.xyz = (-u_xlat4.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu31)].xyz;
        u_xlat31 = dot(u_xlat4.xyz, u_xlat4.xyz);
        u_xlat31 = inversesqrt(u_xlat31);
        u_xlat4.xyz = vec3(u_xlat31) * u_xlat4.xyz;
        u_xlat12.x = dot(u_xlat12.xyz, u_xlat4.xyz);
        u_xlat20.x = u_xlat20.x * u_xlat29 + (-u_xlat27);
        u_xlat3.x = abs(u_xlat12.x) * u_xlat20.x + u_xlat27;
    }
    u_xlat27 = (-_WeightNormal) + _WeightBold;
    u_xlat0.x = u_xlat0.x * u_xlat27 + _WeightNormal;
    u_xlat0.x = u_xlat0.x * 0.25 + _FaceDilate;
    u_xlat0.x = u_xlat0.x * _ScaleRatioA;
    u_xlat27 = _OutlineSoftness * _ScaleRatioA;
    u_xlat27 = u_xlat27 * u_xlat3.x + 1.0;
    u_xlat4.x = u_xlat3.x / u_xlat27;
    u_xlat0.x = (-u_xlat0.x) * 0.5 + 0.5;
    u_xlat4.w = u_xlat0.x * u_xlat4.x + -0.5;
    u_xlat27 = _OutlineWidth * _ScaleRatioA;
    u_xlat27 = u_xlat4.x * u_xlat27;
    u_xlat16_5.xyz = in_COLOR0.xyz * vec3(0.0849710032, 0.0849710032, 0.0849710032) + vec3(-0.000163029006, -0.000163029006, -0.000163029006);
    u_xlat16_6.xyz = in_COLOR0.xyz * vec3(0.265884995, 0.265884995, 0.265884995) + vec3(0.736584008, 0.736584008, 0.736584008);
    u_xlat16_6.xyz = in_COLOR0.xyz * u_xlat16_6.xyz + vec3(-0.00980184041, -0.00980184041, -0.00980184041);
    u_xlat16_6.xyz = in_COLOR0.xyz * u_xlat16_6.xyz + vec3(0.00319697009, 0.00319697009, 0.00319697009);
    u_xlatb12.xyz = lessThan(in_COLOR0.xyzz, vec4(0.0725490004, 0.0725490004, 0.0725490004, 0.0725490004)).xyz;
    {
        vec4 hlslcc_movcTemp = u_xlat16_5;
        hlslcc_movcTemp.x = (u_xlatb12.x) ? u_xlat16_5.x : u_xlat16_6.x;
        hlslcc_movcTemp.y = (u_xlatb12.y) ? u_xlat16_5.y : u_xlat16_6.y;
        hlslcc_movcTemp.z = (u_xlatb12.z) ? u_xlat16_5.z : u_xlat16_6.z;
        u_xlat16_5 = hlslcc_movcTemp;
    }
    u_xlat16_5.xyz = (int(_UIVertexColorAlwaysGammaSpace) != 0) ? u_xlat16_5.xyz : in_COLOR0.xyz;
    u_xlat16_5.w = 1.0;
    u_xlat16_6 = u_xlat16_5 * _FaceColor;
    u_xlat16_5.xyz = u_xlat16_6.www * u_xlat16_6.xyz;
    u_xlat16_7.xyz = _OutlineColor.www * _OutlineColor.xyz;
    u_xlat20.x = min(u_xlat27, 1.0);
    u_xlat20.x = sqrt(u_xlat20.x);
    u_xlat8.xyz = (-u_xlat16_5.xyz);
    u_xlat8.w = (-u_xlat16_6.w);
    u_xlat16_7.w = _OutlineColor.w;
    u_xlat7 = u_xlat16_7 + u_xlat8;
    u_xlat7 = u_xlat20.xxxx * u_xlat7;
    u_xlat6.xyz = u_xlat16_6.xyz * u_xlat16_6.www + u_xlat7.xyz;
    u_xlat6.w = u_xlat16_5.w * _FaceColor.w + u_xlat7.w;
    u_xlat7 = vec4(_UnderlaySoftness, _UnderlayDilate, _UnderlayOffsetX, _UnderlayOffsetY) * vec4(vec4(_ScaleRatioC, _ScaleRatioC, _ScaleRatioC, _ScaleRatioC));
    u_xlat20.x = u_xlat7.x * u_xlat3.x + 1.0;
    u_xlat3.x = u_xlat3.x / u_xlat20.x;
    u_xlat0.x = u_xlat0.x * u_xlat3.x + -0.5;
    u_xlat20.x = u_xlat3.x * u_xlat7.y;
    u_xlat3.y = (-u_xlat20.x) * 0.5 + u_xlat0.x;
    u_xlat20.xy = (-u_xlat7.zw) * vec2(_GradientScale);
    u_xlat20.xy = u_xlat20.xy / vec2(_TextureWidth, _TextureHeight);
    u_xlat7 = max(_ClipRect, vec4(-2e+10, -2e+10, -2e+10, -2e+10));
    u_xlat7 = min(u_xlat7, vec4(2e+10, 2e+10, 2e+10, 2e+10));
    u_xlat21.xy = u_xlat9.xy + (-u_xlat7.xy);
    u_xlat8.xy = (-u_xlat7.xy) + u_xlat7.zw;
    vs_TEXCOORD0.zw = u_xlat21.xy / u_xlat8.xy;
    u_xlat4.y = (-u_xlat27) * 0.5 + u_xlat4.w;
    u_xlat4.z = u_xlat27 * 0.5 + u_xlat4.w;
    u_xlat0.xw = max(vec2(_MaskSoftnessX, _MaskSoftnessY), vec2(_UIMaskSoftnessX, _UIMaskSoftnessY));
    u_xlat9.xy = u_xlat9.xy * vec2(2.0, 2.0) + (-u_xlat7.xy);
    u_xlat7.xy = (-u_xlat7.zw) + u_xlat9.xy;
    u_xlat0.xy = u_xlat0.xw * vec2(0.25, 0.25) + u_xlat2.xy;
    u_xlat7.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    vs_TEXCOORD3.xy = u_xlat20.xy + in_TEXCOORD0.xy;
    gl_Position = u_xlat1;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    vs_COLOR0.w = _FaceColor.w;
    vs_COLOR0.xyz = u_xlat16_5.xyz;
    vs_COLOR1 = u_xlat6;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1 = u_xlat4;
    vs_TEXCOORD2 = u_xlat7;
    vs_TEXCOORD3.z = in_COLOR0.w;
    vs_TEXCOORD3.w = 0.0;
    vs_TEXCOORD4.xy = u_xlat3.xy;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	mediump vec4 _UnderlayColor;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in mediump  vec4 vs_COLOR1;
in highp  vec4 vs_TEXCOORD0;
in mediump  vec4 vs_TEXCOORD1;
in highp  vec4 vs_TEXCOORD3;
in mediump  vec2 vs_TEXCOORD4;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
mediump vec4 u_xlat16_1;
mediump vec4 u_xlat16_2;
mediump vec2 u_xlat16_3;
void main()
{
    u_xlat16_0.x = texture(_MainTex, vs_TEXCOORD3.xy).w;
    u_xlat16_1.x = u_xlat16_0.x * vs_TEXCOORD4.x + (-vs_TEXCOORD4.y);
    u_xlat16_1.x = clamp(u_xlat16_1.x, 0.0, 1.0);
    u_xlat16_0.xyz = _UnderlayColor.www * _UnderlayColor.xyz;
    u_xlat16_0.w = _UnderlayColor.w;
    u_xlat0 = u_xlat16_1.xxxx * u_xlat16_0;
    u_xlat16_1 = vs_COLOR0 + (-vs_COLOR1);
    u_xlat16_2.x = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat16_3.xy = u_xlat16_2.xx * vs_TEXCOORD1.xx + (-vs_TEXCOORD1.zy);
    u_xlat16_3.xy = clamp(u_xlat16_3.xy, 0.0, 1.0);
    u_xlat16_1 = u_xlat16_3.xxxx * u_xlat16_1 + vs_COLOR1;
    u_xlat16_2 = u_xlat16_3.yyyy * u_xlat16_1;
    u_xlat16_1.x = (-u_xlat16_1.w) * u_xlat16_3.y + 1.0;
    u_xlat0 = u_xlat0 * u_xlat16_1.xxxx + u_xlat16_2;
    u_xlat0 = u_xlat0 * vs_TEXCOORD3.zzzz;
    SV_Target0 = u_xlat0;
    return;
}

#endif
"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "UNITY_UI_ALPHACLIP" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ScreenParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _FaceColor;
uniform 	float _FaceDilate;
uniform 	float _OutlineSoftness;
uniform 	mediump vec4 _OutlineColor;
uniform 	float _OutlineWidth;
uniform 	float _WeightNormal;
uniform 	float _WeightBold;
uniform 	float _ScaleRatioA;
uniform 	float _VertexOffsetX;
uniform 	float _VertexOffsetY;
uniform 	vec4 _ClipRect;
uniform 	float _MaskSoftnessX;
uniform 	float _MaskSoftnessY;
uniform 	float _GradientScale;
uniform 	float _ScaleX;
uniform 	float _ScaleY;
uniform 	float _PerspectiveFilter;
uniform 	float _Sharpness;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
uniform 	int _UIVertexColorAlwaysGammaSpace;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
mediump vec4 vs_COLOR1;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_TEXCOORD1;
mediump vec4 vs_TEXCOORD2;
vec2 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec3 u_xlatb2;
vec4 u_xlat3;
mediump vec4 u_xlat16_3;
vec4 u_xlat4;
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
float u_xlat6;
float u_xlat12;
vec2 u_xlat13;
float u_xlat18;
bool u_xlatb18;
float u_xlat19;
void main()
{
    u_xlat0.xy = in_POSITION0.xy + vec2(_VertexOffsetX, _VertexOffsetY);
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat2 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlat1.xyz = (-u_xlat1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat3 = u_xlat2.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat2.xxxx + u_xlat3;
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat2.zzzz + u_xlat3;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat2.wwww + u_xlat3;
    gl_Position = u_xlat2;
    u_xlat16_4.xyz = in_COLOR0.xyz * vec3(0.265884995, 0.265884995, 0.265884995) + vec3(0.736584008, 0.736584008, 0.736584008);
    u_xlat16_4.xyz = in_COLOR0.xyz * u_xlat16_4.xyz + vec3(-0.00980184041, -0.00980184041, -0.00980184041);
    u_xlat16_4.xyz = in_COLOR0.xyz * u_xlat16_4.xyz + vec3(0.00319697009, 0.00319697009, 0.00319697009);
    u_xlat16_5.xyz = in_COLOR0.xyz * vec3(0.0849710032, 0.0849710032, 0.0849710032) + vec3(-0.000163029006, -0.000163029006, -0.000163029006);
    u_xlatb2.xyz = lessThan(in_COLOR0.xyzx, vec4(0.0725490004, 0.0725490004, 0.0725490004, 0.0)).xyz;
    {
        vec3 hlslcc_movcTemp = u_xlat16_4;
        hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16_5.x : u_xlat16_4.x;
        hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16_5.y : u_xlat16_4.y;
        hlslcc_movcTemp.z = (u_xlatb2.z) ? u_xlat16_5.z : u_xlat16_4.z;
        u_xlat16_4 = hlslcc_movcTemp;
    }
    u_xlat16_3.xyz = (int(_UIVertexColorAlwaysGammaSpace) != 0) ? u_xlat16_4.xyz : in_COLOR0.xyz;
    u_xlat16_3.w = in_COLOR0.w;
    u_xlat16_3 = u_xlat16_3 * _FaceColor;
    u_xlat16_3.xyz = u_xlat16_3.www * u_xlat16_3.xyz;
    vs_COLOR0 = u_xlat16_3;
    u_xlat12 = in_COLOR0.w * _OutlineColor.w;
    u_xlat4.xyz = _OutlineColor.xyz * vec3(u_xlat12) + (-u_xlat16_3.xyz);
    u_xlat4.w = _OutlineColor.w * in_COLOR0.w + (-u_xlat16_3.w);
    u_xlat12 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat12 = inversesqrt(u_xlat12);
    u_xlat1.xyz = vec3(u_xlat12) * u_xlat1.xyz;
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat12 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat12 = inversesqrt(u_xlat12);
    u_xlat2.xyz = vec3(u_xlat12) * u_xlat2.xyz;
    u_xlat12 = dot(u_xlat2.xyz, u_xlat1.xyz);
    u_xlat1.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat1.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat1.xy;
    u_xlat1.xy = abs(u_xlat1.xy) * vec2(_ScaleX, _ScaleY);
    u_xlat1.xy = u_xlat2.ww / u_xlat1.xy;
    u_xlat18 = dot(u_xlat1.xy, u_xlat1.xy);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat13.x = abs(in_TEXCOORD0.w) * _GradientScale;
    u_xlat19 = _Sharpness + 1.0;
    u_xlat13.x = u_xlat19 * u_xlat13.x;
    u_xlat19 = u_xlat18 * u_xlat13.x;
    u_xlat2.x = (-_PerspectiveFilter) + 1.0;
    u_xlat2.x = abs(u_xlat19) * u_xlat2.x;
    u_xlat18 = u_xlat18 * u_xlat13.x + (-u_xlat2.x);
    u_xlat12 = abs(u_xlat12) * u_xlat18 + u_xlat2.x;
    u_xlatb18 = hlslcc_mtx4x4glstate_matrix_projection[3].w==0.0;
    u_xlat12 = (u_xlatb18) ? u_xlat12 : u_xlat19;
    u_xlat18 = _OutlineSoftness * _ScaleRatioA;
    u_xlat18 = u_xlat18 * u_xlat12 + 1.0;
    u_xlat2.x = u_xlat12 / u_xlat18;
    u_xlat12 = _OutlineWidth * _ScaleRatioA;
    u_xlat12 = u_xlat2.x * u_xlat12;
    u_xlat18 = min(u_xlat12, 1.0);
    u_xlat18 = sqrt(u_xlat18);
    u_xlat3 = vec4(u_xlat18) * u_xlat4 + u_xlat16_3;
    vs_COLOR1 = u_xlat3;
    u_xlat3 = max(_ClipRect, vec4(-2e+10, -2e+10, -2e+10, -2e+10));
    u_xlat3 = min(u_xlat3, vec4(2e+10, 2e+10, 2e+10, 2e+10));
    u_xlat13.xy = u_xlat0.xy + (-u_xlat3.xy);
    u_xlat0.xy = u_xlat0.xy * vec2(2.0, 2.0) + (-u_xlat3.xy);
    u_xlat4.xy = (-u_xlat3.zw) + u_xlat0.xy;
    u_xlat0.xy = (-u_xlat3.xy) + u_xlat3.zw;
    vs_TEXCOORD0.zw = u_xlat13.xy / u_xlat0.xy;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlatb0 = 0.0>=in_TEXCOORD0.w;
    u_xlat0.x = u_xlatb0 ? 1.0 : float(0.0);
    u_xlat6 = (-_WeightNormal) + _WeightBold;
    u_xlat0.x = u_xlat0.x * u_xlat6 + _WeightNormal;
    u_xlat0.x = u_xlat0.x * 0.25 + _FaceDilate;
    u_xlat0.x = u_xlat0.x * _ScaleRatioA;
    u_xlat0.x = (-u_xlat0.x) * 0.5 + 0.5;
    u_xlat2.w = u_xlat0.x * u_xlat2.x + -0.5;
    u_xlat2.y = (-u_xlat12) * 0.5 + u_xlat2.w;
    u_xlat2.z = u_xlat12 * 0.5 + u_xlat2.w;
    vs_TEXCOORD1 = u_xlat2;
    u_xlat0.xy = max(vec2(_MaskSoftnessX, _MaskSoftnessY), vec2(_UIMaskSoftnessX, _UIMaskSoftnessY));
    u_xlat0.xy = u_xlat0.xy * vec2(0.25, 0.25) + u_xlat1.xy;
    u_xlat4.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    vs_TEXCOORD2 = u_xlat4;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in highp  vec4 vs_TEXCOORD0;
in mediump  vec4 vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec4 u_xlat16_0;
mediump float u_xlat16_1;
bool u_xlatb2;
mediump float u_xlat16_4;
void main()
{
    u_xlat16_0.x = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat16_1 = u_xlat16_0.x * vs_TEXCOORD1.x + (-vs_TEXCOORD1.w);
    u_xlat16_1 = clamp(u_xlat16_1, 0.0, 1.0);
    u_xlat16_4 = vs_COLOR0.w * u_xlat16_1 + -0.00100000005;
    u_xlat16_0 = vec4(u_xlat16_1) * vs_COLOR0;
    SV_Target0 = u_xlat16_0;
    u_xlatb2 = u_xlat16_4<0.0;
    if(u_xlatb2){discard;}
    return;
}

#endif
"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" "UNITY_UI_ALPHACLIP" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ScreenParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _FaceColor;
uniform 	float _FaceDilate;
uniform 	float _OutlineSoftness;
uniform 	mediump vec4 _OutlineColor;
uniform 	float _OutlineWidth;
uniform 	float _WeightNormal;
uniform 	float _WeightBold;
uniform 	float _ScaleRatioA;
uniform 	float _VertexOffsetX;
uniform 	float _VertexOffsetY;
uniform 	vec4 _ClipRect;
uniform 	float _MaskSoftnessX;
uniform 	float _MaskSoftnessY;
uniform 	float _GradientScale;
uniform 	float _ScaleX;
uniform 	float _ScaleY;
uniform 	float _PerspectiveFilter;
uniform 	float _Sharpness;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
uniform 	int _UIVertexColorAlwaysGammaSpace;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
flat out highp uint vs_BLENDINDICES0;
out mediump vec4 vs_COLOR0;
mediump vec4 vs_COLOR1;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_TEXCOORD1;
mediump vec4 vs_TEXCOORD2;
vec4 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec3 u_xlat4;
mediump vec4 u_xlat16_4;
bvec3 u_xlatb4;
vec4 u_xlat5;
mediump vec3 u_xlat16_5;
vec4 u_xlat6;
mediump vec3 u_xlat16_6;
vec2 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat11;
vec2 u_xlat18;
float u_xlat24;
int u_xlati24;
bool u_xlatb24;
float u_xlat26;
float u_xlat28;
uint u_xlatu28;
void main()
{
    u_xlatb0 = 0.0>=in_TEXCOORD0.w;
    u_xlat0.x = u_xlatb0 ? 1.0 : float(0.0);
    u_xlat8.xy = in_POSITION0.xy + vec2(_VertexOffsetX, _VertexOffsetY);
    u_xlati24 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat8.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat8.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati24] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 2)] * u_xlat1.zzzz + u_xlat2;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 3)] * u_xlat1.wwww + u_xlat2;
    u_xlat2.xy = _ScreenParams.yy * hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati24 + 1)].xy;
    u_xlat2.xy = hlslcc_mtx4x4unity_StereoMatrixP[u_xlati24].xy * _ScreenParams.xx + u_xlat2.xy;
    u_xlat2.xy = abs(u_xlat2.xy) * vec2(_ScaleX, _ScaleY);
    u_xlat2.xy = u_xlat1.ww / u_xlat2.xy;
    u_xlat18.x = dot(u_xlat2.xy, u_xlat2.xy);
    u_xlat18.x = inversesqrt(u_xlat18.x);
    u_xlat26 = abs(in_TEXCOORD0.w) * _GradientScale;
    u_xlat3.x = _Sharpness + 1.0;
    u_xlat26 = u_xlat26 * u_xlat3.x;
    u_xlat3.x = u_xlat26 * u_xlat18.x;
    u_xlatb24 = 0.0==hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati24 + 3)].w;
    if(u_xlatb24){
        u_xlat24 = (-_PerspectiveFilter) + 1.0;
        u_xlat24 = u_xlat24 * abs(u_xlat3.x);
        u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
        u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
        u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
        u_xlat11.x = dot(u_xlat4.xyz, u_xlat4.xyz);
        u_xlat11.x = inversesqrt(u_xlat11.x);
        u_xlat11.xyz = u_xlat11.xxx * u_xlat4.xyz;
        u_xlat4.xyz = u_xlat8.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat8.xxx + u_xlat4.xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat4.xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat4.xyz;
        u_xlatu28 = gl_ViewID_OVR;
        u_xlat4.xyz = (-u_xlat4.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu28)].xyz;
        u_xlat28 = dot(u_xlat4.xyz, u_xlat4.xyz);
        u_xlat28 = inversesqrt(u_xlat28);
        u_xlat4.xyz = vec3(u_xlat28) * u_xlat4.xyz;
        u_xlat11.x = dot(u_xlat11.xyz, u_xlat4.xyz);
        u_xlat18.x = u_xlat18.x * u_xlat26 + (-u_xlat24);
        u_xlat3.x = abs(u_xlat11.x) * u_xlat18.x + u_xlat24;
    }
    u_xlat24 = (-_WeightNormal) + _WeightBold;
    u_xlat0.x = u_xlat0.x * u_xlat24 + _WeightNormal;
    u_xlat0.x = u_xlat0.x * 0.25 + _FaceDilate;
    u_xlat0.x = u_xlat0.x * _ScaleRatioA;
    u_xlat24 = _OutlineSoftness * _ScaleRatioA;
    u_xlat24 = u_xlat24 * u_xlat3.x + 1.0;
    u_xlat3.x = u_xlat3.x / u_xlat24;
    u_xlat0.x = (-u_xlat0.x) * 0.5 + 0.5;
    u_xlat3.w = u_xlat0.x * u_xlat3.x + -0.5;
    u_xlat0.x = _OutlineWidth * _ScaleRatioA;
    u_xlat0.x = u_xlat3.x * u_xlat0.x;
    u_xlat16_5.xyz = in_COLOR0.xyz * vec3(0.0849710032, 0.0849710032, 0.0849710032) + vec3(-0.000163029006, -0.000163029006, -0.000163029006);
    u_xlat16_6.xyz = in_COLOR0.xyz * vec3(0.265884995, 0.265884995, 0.265884995) + vec3(0.736584008, 0.736584008, 0.736584008);
    u_xlat16_6.xyz = in_COLOR0.xyz * u_xlat16_6.xyz + vec3(-0.00980184041, -0.00980184041, -0.00980184041);
    u_xlat16_6.xyz = in_COLOR0.xyz * u_xlat16_6.xyz + vec3(0.00319697009, 0.00319697009, 0.00319697009);
    u_xlatb4.xyz = lessThan(in_COLOR0.xyzx, vec4(0.0725490004, 0.0725490004, 0.0725490004, 0.0)).xyz;
    {
        vec3 hlslcc_movcTemp = u_xlat16_5;
        hlslcc_movcTemp.x = (u_xlatb4.x) ? u_xlat16_5.x : u_xlat16_6.x;
        hlslcc_movcTemp.y = (u_xlatb4.y) ? u_xlat16_5.y : u_xlat16_6.y;
        hlslcc_movcTemp.z = (u_xlatb4.z) ? u_xlat16_5.z : u_xlat16_6.z;
        u_xlat16_5 = hlslcc_movcTemp;
    }
    u_xlat16_4.xyz = (int(_UIVertexColorAlwaysGammaSpace) != 0) ? u_xlat16_5.xyz : in_COLOR0.xyz;
    u_xlat16_4.w = in_COLOR0.w;
    u_xlat16_4 = u_xlat16_4 * _FaceColor;
    u_xlat16_4.xyz = u_xlat16_4.www * u_xlat16_4.xyz;
    u_xlat24 = in_COLOR0.w * _OutlineColor.w;
    u_xlat18.x = min(u_xlat0.x, 1.0);
    u_xlat18.x = sqrt(u_xlat18.x);
    u_xlat5.xyz = _OutlineColor.xyz * vec3(u_xlat24) + (-u_xlat16_4.xyz);
    u_xlat5.w = _OutlineColor.w * in_COLOR0.w + (-u_xlat16_4.w);
    u_xlat5 = u_xlat18.xxxx * u_xlat5 + u_xlat16_4;
    u_xlat6 = max(_ClipRect, vec4(-2e+10, -2e+10, -2e+10, -2e+10));
    u_xlat6 = min(u_xlat6, vec4(2e+10, 2e+10, 2e+10, 2e+10));
    u_xlat18.xy = u_xlat8.xy + (-u_xlat6.xy);
    u_xlat7.xy = (-u_xlat6.xy) + u_xlat6.zw;
    vs_TEXCOORD0.zw = u_xlat18.xy / u_xlat7.xy;
    u_xlat3.y = (-u_xlat0.x) * 0.5 + u_xlat3.w;
    u_xlat3.z = u_xlat0.x * 0.5 + u_xlat3.w;
    u_xlat0.xw = max(vec2(_MaskSoftnessX, _MaskSoftnessY), vec2(_UIMaskSoftnessX, _UIMaskSoftnessY));
    u_xlat8.xy = u_xlat8.xy * vec2(2.0, 2.0) + (-u_xlat6.xy);
    u_xlat6.xy = (-u_xlat6.zw) + u_xlat8.xy;
    u_xlat0.xy = u_xlat0.xw * vec2(0.25, 0.25) + u_xlat2.xy;
    u_xlat6.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    gl_Position = u_xlat1;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    vs_COLOR0 = u_xlat16_4;
    vs_COLOR1 = u_xlat5;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1 = u_xlat3;
    vs_TEXCOORD2 = u_xlat6;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in highp  vec4 vs_TEXCOORD0;
in mediump  vec4 vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec4 u_xlat16_0;
mediump float u_xlat16_1;
bool u_xlatb2;
mediump float u_xlat16_4;
void main()
{
    u_xlat16_0.x = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat16_1 = u_xlat16_0.x * vs_TEXCOORD1.x + (-vs_TEXCOORD1.w);
    u_xlat16_1 = clamp(u_xlat16_1, 0.0, 1.0);
    u_xlat16_4 = vs_COLOR0.w * u_xlat16_1 + -0.00100000005;
    u_xlat16_0 = vec4(u_xlat16_1) * vs_COLOR0;
    SV_Target0 = u_xlat16_0;
    u_xlatb2 = u_xlat16_4<0.0;
    if(u_xlatb2){discard;}
    return;
}

#endif
"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "OUTLINE_ON" "UNITY_UI_ALPHACLIP" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ScreenParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _FaceColor;
uniform 	float _FaceDilate;
uniform 	float _OutlineSoftness;
uniform 	mediump vec4 _OutlineColor;
uniform 	float _OutlineWidth;
uniform 	float _WeightNormal;
uniform 	float _WeightBold;
uniform 	float _ScaleRatioA;
uniform 	float _VertexOffsetX;
uniform 	float _VertexOffsetY;
uniform 	vec4 _ClipRect;
uniform 	float _MaskSoftnessX;
uniform 	float _MaskSoftnessY;
uniform 	float _GradientScale;
uniform 	float _ScaleX;
uniform 	float _ScaleY;
uniform 	float _PerspectiveFilter;
uniform 	float _Sharpness;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
uniform 	int _UIVertexColorAlwaysGammaSpace;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out mediump vec4 vs_COLOR1;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_TEXCOORD1;
mediump vec4 vs_TEXCOORD2;
vec2 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec3 u_xlatb2;
vec4 u_xlat3;
mediump vec4 u_xlat16_3;
vec4 u_xlat4;
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
float u_xlat6;
float u_xlat12;
vec2 u_xlat13;
float u_xlat18;
bool u_xlatb18;
float u_xlat19;
void main()
{
    u_xlat0.xy = in_POSITION0.xy + vec2(_VertexOffsetX, _VertexOffsetY);
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat2 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlat1.xyz = (-u_xlat1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat3 = u_xlat2.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat2.xxxx + u_xlat3;
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat2.zzzz + u_xlat3;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat2.wwww + u_xlat3;
    gl_Position = u_xlat2;
    u_xlat16_4.xyz = in_COLOR0.xyz * vec3(0.265884995, 0.265884995, 0.265884995) + vec3(0.736584008, 0.736584008, 0.736584008);
    u_xlat16_4.xyz = in_COLOR0.xyz * u_xlat16_4.xyz + vec3(-0.00980184041, -0.00980184041, -0.00980184041);
    u_xlat16_4.xyz = in_COLOR0.xyz * u_xlat16_4.xyz + vec3(0.00319697009, 0.00319697009, 0.00319697009);
    u_xlat16_5.xyz = in_COLOR0.xyz * vec3(0.0849710032, 0.0849710032, 0.0849710032) + vec3(-0.000163029006, -0.000163029006, -0.000163029006);
    u_xlatb2.xyz = lessThan(in_COLOR0.xyzx, vec4(0.0725490004, 0.0725490004, 0.0725490004, 0.0)).xyz;
    {
        vec3 hlslcc_movcTemp = u_xlat16_4;
        hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16_5.x : u_xlat16_4.x;
        hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16_5.y : u_xlat16_4.y;
        hlslcc_movcTemp.z = (u_xlatb2.z) ? u_xlat16_5.z : u_xlat16_4.z;
        u_xlat16_4 = hlslcc_movcTemp;
    }
    u_xlat16_3.xyz = (int(_UIVertexColorAlwaysGammaSpace) != 0) ? u_xlat16_4.xyz : in_COLOR0.xyz;
    u_xlat16_3.w = in_COLOR0.w;
    u_xlat16_3 = u_xlat16_3 * _FaceColor;
    u_xlat16_3.xyz = u_xlat16_3.www * u_xlat16_3.xyz;
    vs_COLOR0 = u_xlat16_3;
    u_xlat12 = in_COLOR0.w * _OutlineColor.w;
    u_xlat4.xyz = _OutlineColor.xyz * vec3(u_xlat12) + (-u_xlat16_3.xyz);
    u_xlat4.w = _OutlineColor.w * in_COLOR0.w + (-u_xlat16_3.w);
    u_xlat12 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat12 = inversesqrt(u_xlat12);
    u_xlat1.xyz = vec3(u_xlat12) * u_xlat1.xyz;
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat12 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat12 = inversesqrt(u_xlat12);
    u_xlat2.xyz = vec3(u_xlat12) * u_xlat2.xyz;
    u_xlat12 = dot(u_xlat2.xyz, u_xlat1.xyz);
    u_xlat1.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat1.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat1.xy;
    u_xlat1.xy = abs(u_xlat1.xy) * vec2(_ScaleX, _ScaleY);
    u_xlat1.xy = u_xlat2.ww / u_xlat1.xy;
    u_xlat18 = dot(u_xlat1.xy, u_xlat1.xy);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat13.x = abs(in_TEXCOORD0.w) * _GradientScale;
    u_xlat19 = _Sharpness + 1.0;
    u_xlat13.x = u_xlat19 * u_xlat13.x;
    u_xlat19 = u_xlat18 * u_xlat13.x;
    u_xlat2.x = (-_PerspectiveFilter) + 1.0;
    u_xlat2.x = abs(u_xlat19) * u_xlat2.x;
    u_xlat18 = u_xlat18 * u_xlat13.x + (-u_xlat2.x);
    u_xlat12 = abs(u_xlat12) * u_xlat18 + u_xlat2.x;
    u_xlatb18 = hlslcc_mtx4x4glstate_matrix_projection[3].w==0.0;
    u_xlat12 = (u_xlatb18) ? u_xlat12 : u_xlat19;
    u_xlat18 = _OutlineSoftness * _ScaleRatioA;
    u_xlat18 = u_xlat18 * u_xlat12 + 1.0;
    u_xlat2.x = u_xlat12 / u_xlat18;
    u_xlat12 = _OutlineWidth * _ScaleRatioA;
    u_xlat12 = u_xlat2.x * u_xlat12;
    u_xlat18 = min(u_xlat12, 1.0);
    u_xlat18 = sqrt(u_xlat18);
    u_xlat3 = vec4(u_xlat18) * u_xlat4 + u_xlat16_3;
    vs_COLOR1 = u_xlat3;
    u_xlat3 = max(_ClipRect, vec4(-2e+10, -2e+10, -2e+10, -2e+10));
    u_xlat3 = min(u_xlat3, vec4(2e+10, 2e+10, 2e+10, 2e+10));
    u_xlat13.xy = u_xlat0.xy + (-u_xlat3.xy);
    u_xlat0.xy = u_xlat0.xy * vec2(2.0, 2.0) + (-u_xlat3.xy);
    u_xlat4.xy = (-u_xlat3.zw) + u_xlat0.xy;
    u_xlat0.xy = (-u_xlat3.xy) + u_xlat3.zw;
    vs_TEXCOORD0.zw = u_xlat13.xy / u_xlat0.xy;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlatb0 = 0.0>=in_TEXCOORD0.w;
    u_xlat0.x = u_xlatb0 ? 1.0 : float(0.0);
    u_xlat6 = (-_WeightNormal) + _WeightBold;
    u_xlat0.x = u_xlat0.x * u_xlat6 + _WeightNormal;
    u_xlat0.x = u_xlat0.x * 0.25 + _FaceDilate;
    u_xlat0.x = u_xlat0.x * _ScaleRatioA;
    u_xlat0.x = (-u_xlat0.x) * 0.5 + 0.5;
    u_xlat2.w = u_xlat0.x * u_xlat2.x + -0.5;
    u_xlat2.y = (-u_xlat12) * 0.5 + u_xlat2.w;
    u_xlat2.z = u_xlat12 * 0.5 + u_xlat2.w;
    vs_TEXCOORD1 = u_xlat2;
    u_xlat0.xy = max(vec2(_MaskSoftnessX, _MaskSoftnessY), vec2(_UIMaskSoftnessX, _UIMaskSoftnessY));
    u_xlat0.xy = u_xlat0.xy * vec2(0.25, 0.25) + u_xlat1.xy;
    u_xlat4.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    vs_TEXCOORD2 = u_xlat4;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in mediump  vec4 vs_COLOR1;
in highp  vec4 vs_TEXCOORD0;
in mediump  vec4 vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec4 u_xlat16_0;
mediump float u_xlat16_1;
bool u_xlatb1;
mediump vec2 u_xlat16_2;
void main()
{
    u_xlat16_0 = vs_COLOR0 + (-vs_COLOR1);
    u_xlat16_1 = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat16_2.xy = vec2(u_xlat16_1) * vs_TEXCOORD1.xx + (-vs_TEXCOORD1.zy);
    u_xlat16_2.xy = clamp(u_xlat16_2.xy, 0.0, 1.0);
    u_xlat16_0 = u_xlat16_2.xxxx * u_xlat16_0 + vs_COLOR1;
    u_xlat16_2.x = u_xlat16_0.w * u_xlat16_2.y + -0.00100000005;
    u_xlat16_0 = u_xlat16_2.yyyy * u_xlat16_0;
    SV_Target0 = u_xlat16_0;
    u_xlatb1 = u_xlat16_2.x<0.0;
    if(u_xlatb1){discard;}
    return;
}

#endif
"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "OUTLINE_ON" "STEREO_MULTIVIEW_ON" "UNITY_UI_ALPHACLIP" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ScreenParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _FaceColor;
uniform 	float _FaceDilate;
uniform 	float _OutlineSoftness;
uniform 	mediump vec4 _OutlineColor;
uniform 	float _OutlineWidth;
uniform 	float _WeightNormal;
uniform 	float _WeightBold;
uniform 	float _ScaleRatioA;
uniform 	float _VertexOffsetX;
uniform 	float _VertexOffsetY;
uniform 	vec4 _ClipRect;
uniform 	float _MaskSoftnessX;
uniform 	float _MaskSoftnessY;
uniform 	float _GradientScale;
uniform 	float _ScaleX;
uniform 	float _ScaleY;
uniform 	float _PerspectiveFilter;
uniform 	float _Sharpness;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
uniform 	int _UIVertexColorAlwaysGammaSpace;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
flat out highp uint vs_BLENDINDICES0;
out mediump vec4 vs_COLOR0;
out mediump vec4 vs_COLOR1;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_TEXCOORD1;
mediump vec4 vs_TEXCOORD2;
vec4 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec3 u_xlat4;
mediump vec4 u_xlat16_4;
bvec3 u_xlatb4;
vec4 u_xlat5;
mediump vec3 u_xlat16_5;
vec4 u_xlat6;
mediump vec3 u_xlat16_6;
vec2 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat11;
vec2 u_xlat18;
float u_xlat24;
int u_xlati24;
bool u_xlatb24;
float u_xlat26;
float u_xlat28;
uint u_xlatu28;
void main()
{
    u_xlatb0 = 0.0>=in_TEXCOORD0.w;
    u_xlat0.x = u_xlatb0 ? 1.0 : float(0.0);
    u_xlat8.xy = in_POSITION0.xy + vec2(_VertexOffsetX, _VertexOffsetY);
    u_xlati24 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat8.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat8.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati24] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 2)] * u_xlat1.zzzz + u_xlat2;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 3)] * u_xlat1.wwww + u_xlat2;
    u_xlat2.xy = _ScreenParams.yy * hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati24 + 1)].xy;
    u_xlat2.xy = hlslcc_mtx4x4unity_StereoMatrixP[u_xlati24].xy * _ScreenParams.xx + u_xlat2.xy;
    u_xlat2.xy = abs(u_xlat2.xy) * vec2(_ScaleX, _ScaleY);
    u_xlat2.xy = u_xlat1.ww / u_xlat2.xy;
    u_xlat18.x = dot(u_xlat2.xy, u_xlat2.xy);
    u_xlat18.x = inversesqrt(u_xlat18.x);
    u_xlat26 = abs(in_TEXCOORD0.w) * _GradientScale;
    u_xlat3.x = _Sharpness + 1.0;
    u_xlat26 = u_xlat26 * u_xlat3.x;
    u_xlat3.x = u_xlat26 * u_xlat18.x;
    u_xlatb24 = 0.0==hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati24 + 3)].w;
    if(u_xlatb24){
        u_xlat24 = (-_PerspectiveFilter) + 1.0;
        u_xlat24 = u_xlat24 * abs(u_xlat3.x);
        u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
        u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
        u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
        u_xlat11.x = dot(u_xlat4.xyz, u_xlat4.xyz);
        u_xlat11.x = inversesqrt(u_xlat11.x);
        u_xlat11.xyz = u_xlat11.xxx * u_xlat4.xyz;
        u_xlat4.xyz = u_xlat8.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat8.xxx + u_xlat4.xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat4.xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat4.xyz;
        u_xlatu28 = gl_ViewID_OVR;
        u_xlat4.xyz = (-u_xlat4.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu28)].xyz;
        u_xlat28 = dot(u_xlat4.xyz, u_xlat4.xyz);
        u_xlat28 = inversesqrt(u_xlat28);
        u_xlat4.xyz = vec3(u_xlat28) * u_xlat4.xyz;
        u_xlat11.x = dot(u_xlat11.xyz, u_xlat4.xyz);
        u_xlat18.x = u_xlat18.x * u_xlat26 + (-u_xlat24);
        u_xlat3.x = abs(u_xlat11.x) * u_xlat18.x + u_xlat24;
    }
    u_xlat24 = (-_WeightNormal) + _WeightBold;
    u_xlat0.x = u_xlat0.x * u_xlat24 + _WeightNormal;
    u_xlat0.x = u_xlat0.x * 0.25 + _FaceDilate;
    u_xlat0.x = u_xlat0.x * _ScaleRatioA;
    u_xlat24 = _OutlineSoftness * _ScaleRatioA;
    u_xlat24 = u_xlat24 * u_xlat3.x + 1.0;
    u_xlat3.x = u_xlat3.x / u_xlat24;
    u_xlat0.x = (-u_xlat0.x) * 0.5 + 0.5;
    u_xlat3.w = u_xlat0.x * u_xlat3.x + -0.5;
    u_xlat0.x = _OutlineWidth * _ScaleRatioA;
    u_xlat0.x = u_xlat3.x * u_xlat0.x;
    u_xlat16_5.xyz = in_COLOR0.xyz * vec3(0.0849710032, 0.0849710032, 0.0849710032) + vec3(-0.000163029006, -0.000163029006, -0.000163029006);
    u_xlat16_6.xyz = in_COLOR0.xyz * vec3(0.265884995, 0.265884995, 0.265884995) + vec3(0.736584008, 0.736584008, 0.736584008);
    u_xlat16_6.xyz = in_COLOR0.xyz * u_xlat16_6.xyz + vec3(-0.00980184041, -0.00980184041, -0.00980184041);
    u_xlat16_6.xyz = in_COLOR0.xyz * u_xlat16_6.xyz + vec3(0.00319697009, 0.00319697009, 0.00319697009);
    u_xlatb4.xyz = lessThan(in_COLOR0.xyzx, vec4(0.0725490004, 0.0725490004, 0.0725490004, 0.0)).xyz;
    {
        vec3 hlslcc_movcTemp = u_xlat16_5;
        hlslcc_movcTemp.x = (u_xlatb4.x) ? u_xlat16_5.x : u_xlat16_6.x;
        hlslcc_movcTemp.y = (u_xlatb4.y) ? u_xlat16_5.y : u_xlat16_6.y;
        hlslcc_movcTemp.z = (u_xlatb4.z) ? u_xlat16_5.z : u_xlat16_6.z;
        u_xlat16_5 = hlslcc_movcTemp;
    }
    u_xlat16_4.xyz = (int(_UIVertexColorAlwaysGammaSpace) != 0) ? u_xlat16_5.xyz : in_COLOR0.xyz;
    u_xlat16_4.w = in_COLOR0.w;
    u_xlat16_4 = u_xlat16_4 * _FaceColor;
    u_xlat16_4.xyz = u_xlat16_4.www * u_xlat16_4.xyz;
    u_xlat24 = in_COLOR0.w * _OutlineColor.w;
    u_xlat18.x = min(u_xlat0.x, 1.0);
    u_xlat18.x = sqrt(u_xlat18.x);
    u_xlat5.xyz = _OutlineColor.xyz * vec3(u_xlat24) + (-u_xlat16_4.xyz);
    u_xlat5.w = _OutlineColor.w * in_COLOR0.w + (-u_xlat16_4.w);
    u_xlat5 = u_xlat18.xxxx * u_xlat5 + u_xlat16_4;
    u_xlat6 = max(_ClipRect, vec4(-2e+10, -2e+10, -2e+10, -2e+10));
    u_xlat6 = min(u_xlat6, vec4(2e+10, 2e+10, 2e+10, 2e+10));
    u_xlat18.xy = u_xlat8.xy + (-u_xlat6.xy);
    u_xlat7.xy = (-u_xlat6.xy) + u_xlat6.zw;
    vs_TEXCOORD0.zw = u_xlat18.xy / u_xlat7.xy;
    u_xlat3.y = (-u_xlat0.x) * 0.5 + u_xlat3.w;
    u_xlat3.z = u_xlat0.x * 0.5 + u_xlat3.w;
    u_xlat0.xw = max(vec2(_MaskSoftnessX, _MaskSoftnessY), vec2(_UIMaskSoftnessX, _UIMaskSoftnessY));
    u_xlat8.xy = u_xlat8.xy * vec2(2.0, 2.0) + (-u_xlat6.xy);
    u_xlat6.xy = (-u_xlat6.zw) + u_xlat8.xy;
    u_xlat0.xy = u_xlat0.xw * vec2(0.25, 0.25) + u_xlat2.xy;
    u_xlat6.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    gl_Position = u_xlat1;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    vs_COLOR0 = u_xlat16_4;
    vs_COLOR1 = u_xlat5;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1 = u_xlat3;
    vs_TEXCOORD2 = u_xlat6;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in mediump  vec4 vs_COLOR1;
in highp  vec4 vs_TEXCOORD0;
in mediump  vec4 vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec4 u_xlat16_0;
mediump float u_xlat16_1;
bool u_xlatb1;
mediump vec2 u_xlat16_2;
void main()
{
    u_xlat16_0 = vs_COLOR0 + (-vs_COLOR1);
    u_xlat16_1 = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat16_2.xy = vec2(u_xlat16_1) * vs_TEXCOORD1.xx + (-vs_TEXCOORD1.zy);
    u_xlat16_2.xy = clamp(u_xlat16_2.xy, 0.0, 1.0);
    u_xlat16_0 = u_xlat16_2.xxxx * u_xlat16_0 + vs_COLOR1;
    u_xlat16_2.x = u_xlat16_0.w * u_xlat16_2.y + -0.00100000005;
    u_xlat16_0 = u_xlat16_2.yyyy * u_xlat16_0;
    SV_Target0 = u_xlat16_0;
    u_xlatb1 = u_xlat16_2.x<0.0;
    if(u_xlatb1){discard;}
    return;
}

#endif
"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "OUTLINE_ON" "UNDERLAY_ON" "UNITY_UI_ALPHACLIP" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ScreenParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _FaceColor;
uniform 	float _FaceDilate;
uniform 	float _OutlineSoftness;
uniform 	mediump vec4 _OutlineColor;
uniform 	float _OutlineWidth;
uniform 	float _UnderlayOffsetX;
uniform 	float _UnderlayOffsetY;
uniform 	float _UnderlayDilate;
uniform 	float _UnderlaySoftness;
uniform 	float _WeightNormal;
uniform 	float _WeightBold;
uniform 	float _ScaleRatioA;
uniform 	float _ScaleRatioC;
uniform 	float _VertexOffsetX;
uniform 	float _VertexOffsetY;
uniform 	vec4 _ClipRect;
uniform 	float _MaskSoftnessX;
uniform 	float _MaskSoftnessY;
uniform 	float _TextureWidth;
uniform 	float _TextureHeight;
uniform 	float _GradientScale;
uniform 	float _ScaleX;
uniform 	float _ScaleY;
uniform 	float _PerspectiveFilter;
uniform 	float _Sharpness;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
uniform 	int _UIVertexColorAlwaysGammaSpace;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out mediump vec4 vs_COLOR1;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_TEXCOORD1;
mediump vec4 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out mediump vec2 vs_TEXCOORD4;
vec2 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec3 u_xlatb2;
vec4 u_xlat3;
mediump vec4 u_xlat16_3;
vec4 u_xlat4;
mediump vec4 u_xlat16_4;
vec4 u_xlat5;
mediump vec3 u_xlat16_5;
mediump vec4 u_xlat16_6;
vec3 u_xlat7;
float u_xlat14;
vec2 u_xlat15;
float u_xlat21;
bool u_xlatb21;
float u_xlat22;
void main()
{
    u_xlat0.xy = in_POSITION0.xy + vec2(_VertexOffsetX, _VertexOffsetY);
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat2 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlat1.xyz = (-u_xlat1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat3 = u_xlat2.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat2.xxxx + u_xlat3;
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat2.zzzz + u_xlat3;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat2.wwww + u_xlat3;
    gl_Position = u_xlat2;
    u_xlat16_4.xyz = in_COLOR0.xyz * vec3(0.265884995, 0.265884995, 0.265884995) + vec3(0.736584008, 0.736584008, 0.736584008);
    u_xlat16_4.xyz = in_COLOR0.xyz * u_xlat16_4.xyz + vec3(-0.00980184041, -0.00980184041, -0.00980184041);
    u_xlat16_4.xyz = in_COLOR0.xyz * u_xlat16_4.xyz + vec3(0.00319697009, 0.00319697009, 0.00319697009);
    u_xlat16_5.xyz = in_COLOR0.xyz * vec3(0.0849710032, 0.0849710032, 0.0849710032) + vec3(-0.000163029006, -0.000163029006, -0.000163029006);
    u_xlatb2.xyz = lessThan(in_COLOR0.xyzx, vec4(0.0725490004, 0.0725490004, 0.0725490004, 0.0)).xyz;
    {
        vec4 hlslcc_movcTemp = u_xlat16_4;
        hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16_5.x : u_xlat16_4.x;
        hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16_5.y : u_xlat16_4.y;
        hlslcc_movcTemp.z = (u_xlatb2.z) ? u_xlat16_5.z : u_xlat16_4.z;
        u_xlat16_4 = hlslcc_movcTemp;
    }
    u_xlat16_3.xyz = (int(_UIVertexColorAlwaysGammaSpace) != 0) ? u_xlat16_4.xyz : in_COLOR0.xyz;
    u_xlat16_3.w = 1.0;
    u_xlat16_4 = u_xlat16_3 * _FaceColor;
    u_xlat16_5.xyz = u_xlat16_4.www * u_xlat16_4.xyz;
    vs_COLOR0.xyz = u_xlat16_5.xyz;
    u_xlat5.xyz = (-u_xlat16_5.xyz);
    vs_COLOR0.w = _FaceColor.w;
    u_xlat5.w = (-u_xlat16_4.w);
    u_xlat16_6.xyz = _OutlineColor.www * _OutlineColor.xyz;
    u_xlat16_6.w = _OutlineColor.w;
    u_xlat5 = u_xlat5 + u_xlat16_6;
    u_xlat14 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat14 = inversesqrt(u_xlat14);
    u_xlat1.xyz = vec3(u_xlat14) * u_xlat1.xyz;
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat14 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat14 = inversesqrt(u_xlat14);
    u_xlat2.xyz = vec3(u_xlat14) * u_xlat2.xyz;
    u_xlat14 = dot(u_xlat2.xyz, u_xlat1.xyz);
    u_xlat1.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat1.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat1.xy;
    u_xlat1.xy = abs(u_xlat1.xy) * vec2(_ScaleX, _ScaleY);
    u_xlat1.xy = u_xlat2.ww / u_xlat1.xy;
    u_xlat21 = dot(u_xlat1.xy, u_xlat1.xy);
    u_xlat21 = inversesqrt(u_xlat21);
    u_xlat15.x = abs(in_TEXCOORD0.w) * _GradientScale;
    u_xlat22 = _Sharpness + 1.0;
    u_xlat15.x = u_xlat22 * u_xlat15.x;
    u_xlat22 = u_xlat21 * u_xlat15.x;
    u_xlat2.x = (-_PerspectiveFilter) + 1.0;
    u_xlat2.x = abs(u_xlat22) * u_xlat2.x;
    u_xlat21 = u_xlat21 * u_xlat15.x + (-u_xlat2.x);
    u_xlat14 = abs(u_xlat14) * u_xlat21 + u_xlat2.x;
    u_xlatb21 = hlslcc_mtx4x4glstate_matrix_projection[3].w==0.0;
    u_xlat14 = (u_xlatb21) ? u_xlat14 : u_xlat22;
    u_xlat21 = _OutlineSoftness * _ScaleRatioA;
    u_xlat21 = u_xlat21 * u_xlat14 + 1.0;
    u_xlat2.x = u_xlat14 / u_xlat21;
    u_xlat21 = _OutlineWidth * _ScaleRatioA;
    u_xlat21 = u_xlat2.x * u_xlat21;
    u_xlat15.x = min(u_xlat21, 1.0);
    u_xlat15.x = sqrt(u_xlat15.x);
    u_xlat5 = u_xlat5 * u_xlat15.xxxx;
    u_xlat4.xyz = u_xlat16_4.xyz * u_xlat16_4.www + u_xlat5.xyz;
    u_xlat4.w = u_xlat16_3.w * _FaceColor.w + u_xlat5.w;
    vs_COLOR1 = u_xlat4;
    u_xlat3 = max(_ClipRect, vec4(-2e+10, -2e+10, -2e+10, -2e+10));
    u_xlat3 = min(u_xlat3, vec4(2e+10, 2e+10, 2e+10, 2e+10));
    u_xlat15.xy = u_xlat0.xy + (-u_xlat3.xy);
    u_xlat0.xy = u_xlat0.xy * vec2(2.0, 2.0) + (-u_xlat3.xy);
    u_xlat4.xy = (-u_xlat3.zw) + u_xlat0.xy;
    u_xlat0.xy = (-u_xlat3.xy) + u_xlat3.zw;
    vs_TEXCOORD0.zw = u_xlat15.xy / u_xlat0.xy;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlatb0 = 0.0>=in_TEXCOORD0.w;
    u_xlat0.x = u_xlatb0 ? 1.0 : float(0.0);
    u_xlat7.x = (-_WeightNormal) + _WeightBold;
    u_xlat0.x = u_xlat0.x * u_xlat7.x + _WeightNormal;
    u_xlat0.x = u_xlat0.x * 0.25 + _FaceDilate;
    u_xlat0.x = u_xlat0.x * _ScaleRatioA;
    u_xlat0.x = (-u_xlat0.x) * 0.5 + 0.5;
    u_xlat2.w = u_xlat0.x * u_xlat2.x + -0.5;
    u_xlat2.y = (-u_xlat21) * 0.5 + u_xlat2.w;
    u_xlat2.z = u_xlat21 * 0.5 + u_xlat2.w;
    vs_TEXCOORD1 = u_xlat2;
    u_xlat7.xz = max(vec2(_MaskSoftnessX, _MaskSoftnessY), vec2(_UIMaskSoftnessX, _UIMaskSoftnessY));
    u_xlat7.xz = u_xlat7.xz * vec2(0.25, 0.25) + u_xlat1.xy;
    u_xlat4.zw = vec2(0.25, 0.25) / u_xlat7.xz;
    vs_TEXCOORD2 = u_xlat4;
    vs_TEXCOORD3.z = in_COLOR0.w;
    vs_TEXCOORD3.w = 0.0;
    u_xlat1 = vec4(_UnderlaySoftness, _UnderlayDilate, _UnderlayOffsetX, _UnderlayOffsetY) * vec4(vec4(_ScaleRatioC, _ScaleRatioC, _ScaleRatioC, _ScaleRatioC));
    u_xlat7.xz = (-u_xlat1.zw) * vec2(_GradientScale);
    u_xlat7.xz = u_xlat7.xz / vec2(_TextureWidth, _TextureHeight);
    vs_TEXCOORD3.xy = u_xlat7.xz + in_TEXCOORD0.xy;
    u_xlat7.x = u_xlat1.x * u_xlat14 + 1.0;
    u_xlat2.x = u_xlat14 / u_xlat7.x;
    u_xlat7.x = u_xlat1.y * u_xlat2.x;
    u_xlat0.x = u_xlat0.x * u_xlat2.x + -0.5;
    u_xlat2.y = (-u_xlat7.x) * 0.5 + u_xlat0.x;
    vs_TEXCOORD4.xy = u_xlat2.xy;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	mediump vec4 _UnderlayColor;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in mediump  vec4 vs_COLOR1;
in highp  vec4 vs_TEXCOORD0;
in mediump  vec4 vs_TEXCOORD1;
in highp  vec4 vs_TEXCOORD3;
in mediump  vec2 vs_TEXCOORD4;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
mediump vec4 u_xlat16_1;
mediump vec4 u_xlat16_2;
mediump vec2 u_xlat16_3;
bool u_xlatb4;
void main()
{
    u_xlat16_0.x = texture(_MainTex, vs_TEXCOORD3.xy).w;
    u_xlat16_1.x = u_xlat16_0.x * vs_TEXCOORD4.x + (-vs_TEXCOORD4.y);
    u_xlat16_1.x = clamp(u_xlat16_1.x, 0.0, 1.0);
    u_xlat16_0.xyz = _UnderlayColor.www * _UnderlayColor.xyz;
    u_xlat16_0.w = _UnderlayColor.w;
    u_xlat0 = u_xlat16_1.xxxx * u_xlat16_0;
    u_xlat16_1 = vs_COLOR0 + (-vs_COLOR1);
    u_xlat16_2.x = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat16_3.xy = u_xlat16_2.xx * vs_TEXCOORD1.xx + (-vs_TEXCOORD1.zy);
    u_xlat16_3.xy = clamp(u_xlat16_3.xy, 0.0, 1.0);
    u_xlat16_1 = u_xlat16_3.xxxx * u_xlat16_1 + vs_COLOR1;
    u_xlat16_2 = u_xlat16_3.yyyy * u_xlat16_1;
    u_xlat16_1.x = (-u_xlat16_1.w) * u_xlat16_3.y + 1.0;
    u_xlat0 = u_xlat0 * u_xlat16_1.xxxx + u_xlat16_2;
    u_xlat16_1.x = u_xlat0.w * vs_TEXCOORD3.z + -0.00100000005;
    u_xlat0 = u_xlat0 * vs_TEXCOORD3.zzzz;
    SV_Target0 = u_xlat0;
    u_xlatb4 = u_xlat16_1.x<0.0;
    if(u_xlatb4){discard;}
    return;
}

#endif
"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "OUTLINE_ON" "STEREO_MULTIVIEW_ON" "UNDERLAY_ON" "UNITY_UI_ALPHACLIP" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ScreenParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _FaceColor;
uniform 	float _FaceDilate;
uniform 	float _OutlineSoftness;
uniform 	mediump vec4 _OutlineColor;
uniform 	float _OutlineWidth;
uniform 	float _UnderlayOffsetX;
uniform 	float _UnderlayOffsetY;
uniform 	float _UnderlayDilate;
uniform 	float _UnderlaySoftness;
uniform 	float _WeightNormal;
uniform 	float _WeightBold;
uniform 	float _ScaleRatioA;
uniform 	float _ScaleRatioC;
uniform 	float _VertexOffsetX;
uniform 	float _VertexOffsetY;
uniform 	vec4 _ClipRect;
uniform 	float _MaskSoftnessX;
uniform 	float _MaskSoftnessY;
uniform 	float _TextureWidth;
uniform 	float _TextureHeight;
uniform 	float _GradientScale;
uniform 	float _ScaleX;
uniform 	float _ScaleY;
uniform 	float _PerspectiveFilter;
uniform 	float _Sharpness;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
uniform 	int _UIVertexColorAlwaysGammaSpace;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
flat out highp uint vs_BLENDINDICES0;
out mediump vec4 vs_COLOR0;
out mediump vec4 vs_COLOR1;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_TEXCOORD1;
mediump vec4 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out mediump vec2 vs_TEXCOORD4;
vec4 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
vec2 u_xlat3;
vec4 u_xlat4;
mediump vec4 u_xlat16_5;
vec4 u_xlat6;
mediump vec4 u_xlat16_6;
vec4 u_xlat7;
mediump vec4 u_xlat16_7;
vec4 u_xlat8;
vec2 u_xlat9;
vec3 u_xlat12;
bvec3 u_xlatb12;
vec2 u_xlat20;
vec2 u_xlat21;
float u_xlat27;
int u_xlati27;
bool u_xlatb27;
float u_xlat29;
float u_xlat31;
uint u_xlatu31;
void main()
{
    u_xlatb0 = 0.0>=in_TEXCOORD0.w;
    u_xlat0.x = u_xlatb0 ? 1.0 : float(0.0);
    u_xlat9.xy = in_POSITION0.xy + vec2(_VertexOffsetX, _VertexOffsetY);
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat9.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat9.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat1.zzzz + u_xlat2;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)] * u_xlat1.wwww + u_xlat2;
    u_xlat2.xy = _ScreenParams.yy * hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati27 + 1)].xy;
    u_xlat2.xy = hlslcc_mtx4x4unity_StereoMatrixP[u_xlati27].xy * _ScreenParams.xx + u_xlat2.xy;
    u_xlat2.xy = abs(u_xlat2.xy) * vec2(_ScaleX, _ScaleY);
    u_xlat2.xy = u_xlat1.ww / u_xlat2.xy;
    u_xlat20.x = dot(u_xlat2.xy, u_xlat2.xy);
    u_xlat20.x = inversesqrt(u_xlat20.x);
    u_xlat29 = abs(in_TEXCOORD0.w) * _GradientScale;
    u_xlat3.x = _Sharpness + 1.0;
    u_xlat29 = u_xlat29 * u_xlat3.x;
    u_xlat3.x = u_xlat29 * u_xlat20.x;
    u_xlatb27 = 0.0==hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati27 + 3)].w;
    if(u_xlatb27){
        u_xlat27 = (-_PerspectiveFilter) + 1.0;
        u_xlat27 = u_xlat27 * abs(u_xlat3.x);
        u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
        u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
        u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
        u_xlat12.x = dot(u_xlat4.xyz, u_xlat4.xyz);
        u_xlat12.x = inversesqrt(u_xlat12.x);
        u_xlat12.xyz = u_xlat12.xxx * u_xlat4.xyz;
        u_xlat4.xyz = u_xlat9.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat9.xxx + u_xlat4.xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat4.xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat4.xyz;
        u_xlatu31 = gl_ViewID_OVR;
        u_xlat4.xyz = (-u_xlat4.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu31)].xyz;
        u_xlat31 = dot(u_xlat4.xyz, u_xlat4.xyz);
        u_xlat31 = inversesqrt(u_xlat31);
        u_xlat4.xyz = vec3(u_xlat31) * u_xlat4.xyz;
        u_xlat12.x = dot(u_xlat12.xyz, u_xlat4.xyz);
        u_xlat20.x = u_xlat20.x * u_xlat29 + (-u_xlat27);
        u_xlat3.x = abs(u_xlat12.x) * u_xlat20.x + u_xlat27;
    }
    u_xlat27 = (-_WeightNormal) + _WeightBold;
    u_xlat0.x = u_xlat0.x * u_xlat27 + _WeightNormal;
    u_xlat0.x = u_xlat0.x * 0.25 + _FaceDilate;
    u_xlat0.x = u_xlat0.x * _ScaleRatioA;
    u_xlat27 = _OutlineSoftness * _ScaleRatioA;
    u_xlat27 = u_xlat27 * u_xlat3.x + 1.0;
    u_xlat4.x = u_xlat3.x / u_xlat27;
    u_xlat0.x = (-u_xlat0.x) * 0.5 + 0.5;
    u_xlat4.w = u_xlat0.x * u_xlat4.x + -0.5;
    u_xlat27 = _OutlineWidth * _ScaleRatioA;
    u_xlat27 = u_xlat4.x * u_xlat27;
    u_xlat16_5.xyz = in_COLOR0.xyz * vec3(0.0849710032, 0.0849710032, 0.0849710032) + vec3(-0.000163029006, -0.000163029006, -0.000163029006);
    u_xlat16_6.xyz = in_COLOR0.xyz * vec3(0.265884995, 0.265884995, 0.265884995) + vec3(0.736584008, 0.736584008, 0.736584008);
    u_xlat16_6.xyz = in_COLOR0.xyz * u_xlat16_6.xyz + vec3(-0.00980184041, -0.00980184041, -0.00980184041);
    u_xlat16_6.xyz = in_COLOR0.xyz * u_xlat16_6.xyz + vec3(0.00319697009, 0.00319697009, 0.00319697009);
    u_xlatb12.xyz = lessThan(in_COLOR0.xyzz, vec4(0.0725490004, 0.0725490004, 0.0725490004, 0.0725490004)).xyz;
    {
        vec4 hlslcc_movcTemp = u_xlat16_5;
        hlslcc_movcTemp.x = (u_xlatb12.x) ? u_xlat16_5.x : u_xlat16_6.x;
        hlslcc_movcTemp.y = (u_xlatb12.y) ? u_xlat16_5.y : u_xlat16_6.y;
        hlslcc_movcTemp.z = (u_xlatb12.z) ? u_xlat16_5.z : u_xlat16_6.z;
        u_xlat16_5 = hlslcc_movcTemp;
    }
    u_xlat16_5.xyz = (int(_UIVertexColorAlwaysGammaSpace) != 0) ? u_xlat16_5.xyz : in_COLOR0.xyz;
    u_xlat16_5.w = 1.0;
    u_xlat16_6 = u_xlat16_5 * _FaceColor;
    u_xlat16_5.xyz = u_xlat16_6.www * u_xlat16_6.xyz;
    u_xlat16_7.xyz = _OutlineColor.www * _OutlineColor.xyz;
    u_xlat20.x = min(u_xlat27, 1.0);
    u_xlat20.x = sqrt(u_xlat20.x);
    u_xlat8.xyz = (-u_xlat16_5.xyz);
    u_xlat8.w = (-u_xlat16_6.w);
    u_xlat16_7.w = _OutlineColor.w;
    u_xlat7 = u_xlat16_7 + u_xlat8;
    u_xlat7 = u_xlat20.xxxx * u_xlat7;
    u_xlat6.xyz = u_xlat16_6.xyz * u_xlat16_6.www + u_xlat7.xyz;
    u_xlat6.w = u_xlat16_5.w * _FaceColor.w + u_xlat7.w;
    u_xlat7 = vec4(_UnderlaySoftness, _UnderlayDilate, _UnderlayOffsetX, _UnderlayOffsetY) * vec4(vec4(_ScaleRatioC, _ScaleRatioC, _ScaleRatioC, _ScaleRatioC));
    u_xlat20.x = u_xlat7.x * u_xlat3.x + 1.0;
    u_xlat3.x = u_xlat3.x / u_xlat20.x;
    u_xlat0.x = u_xlat0.x * u_xlat3.x + -0.5;
    u_xlat20.x = u_xlat3.x * u_xlat7.y;
    u_xlat3.y = (-u_xlat20.x) * 0.5 + u_xlat0.x;
    u_xlat20.xy = (-u_xlat7.zw) * vec2(_GradientScale);
    u_xlat20.xy = u_xlat20.xy / vec2(_TextureWidth, _TextureHeight);
    u_xlat7 = max(_ClipRect, vec4(-2e+10, -2e+10, -2e+10, -2e+10));
    u_xlat7 = min(u_xlat7, vec4(2e+10, 2e+10, 2e+10, 2e+10));
    u_xlat21.xy = u_xlat9.xy + (-u_xlat7.xy);
    u_xlat8.xy = (-u_xlat7.xy) + u_xlat7.zw;
    vs_TEXCOORD0.zw = u_xlat21.xy / u_xlat8.xy;
    u_xlat4.y = (-u_xlat27) * 0.5 + u_xlat4.w;
    u_xlat4.z = u_xlat27 * 0.5 + u_xlat4.w;
    u_xlat0.xw = max(vec2(_MaskSoftnessX, _MaskSoftnessY), vec2(_UIMaskSoftnessX, _UIMaskSoftnessY));
    u_xlat9.xy = u_xlat9.xy * vec2(2.0, 2.0) + (-u_xlat7.xy);
    u_xlat7.xy = (-u_xlat7.zw) + u_xlat9.xy;
    u_xlat0.xy = u_xlat0.xw * vec2(0.25, 0.25) + u_xlat2.xy;
    u_xlat7.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    vs_TEXCOORD3.xy = u_xlat20.xy + in_TEXCOORD0.xy;
    gl_Position = u_xlat1;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    vs_COLOR0.w = _FaceColor.w;
    vs_COLOR0.xyz = u_xlat16_5.xyz;
    vs_COLOR1 = u_xlat6;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1 = u_xlat4;
    vs_TEXCOORD2 = u_xlat7;
    vs_TEXCOORD3.z = in_COLOR0.w;
    vs_TEXCOORD3.w = 0.0;
    vs_TEXCOORD4.xy = u_xlat3.xy;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	mediump vec4 _UnderlayColor;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in mediump  vec4 vs_COLOR1;
in highp  vec4 vs_TEXCOORD0;
in mediump  vec4 vs_TEXCOORD1;
in highp  vec4 vs_TEXCOORD3;
in mediump  vec2 vs_TEXCOORD4;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
mediump vec4 u_xlat16_1;
mediump vec4 u_xlat16_2;
mediump vec2 u_xlat16_3;
bool u_xlatb4;
void main()
{
    u_xlat16_0.x = texture(_MainTex, vs_TEXCOORD3.xy).w;
    u_xlat16_1.x = u_xlat16_0.x * vs_TEXCOORD4.x + (-vs_TEXCOORD4.y);
    u_xlat16_1.x = clamp(u_xlat16_1.x, 0.0, 1.0);
    u_xlat16_0.xyz = _UnderlayColor.www * _UnderlayColor.xyz;
    u_xlat16_0.w = _UnderlayColor.w;
    u_xlat0 = u_xlat16_1.xxxx * u_xlat16_0;
    u_xlat16_1 = vs_COLOR0 + (-vs_COLOR1);
    u_xlat16_2.x = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat16_3.xy = u_xlat16_2.xx * vs_TEXCOORD1.xx + (-vs_TEXCOORD1.zy);
    u_xlat16_3.xy = clamp(u_xlat16_3.xy, 0.0, 1.0);
    u_xlat16_1 = u_xlat16_3.xxxx * u_xlat16_1 + vs_COLOR1;
    u_xlat16_2 = u_xlat16_3.yyyy * u_xlat16_1;
    u_xlat16_1.x = (-u_xlat16_1.w) * u_xlat16_3.y + 1.0;
    u_xlat0 = u_xlat0 * u_xlat16_1.xxxx + u_xlat16_2;
    u_xlat16_1.x = u_xlat0.w * vs_TEXCOORD3.z + -0.00100000005;
    u_xlat0 = u_xlat0 * vs_TEXCOORD3.zzzz;
    SV_Target0 = u_xlat0;
    u_xlatb4 = u_xlat16_1.x<0.0;
    if(u_xlatb4){discard;}
    return;
}

#endif
"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "UNITY_UI_CLIP_RECT" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ScreenParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _FaceColor;
uniform 	float _FaceDilate;
uniform 	float _OutlineSoftness;
uniform 	mediump vec4 _OutlineColor;
uniform 	float _OutlineWidth;
uniform 	float _WeightNormal;
uniform 	float _WeightBold;
uniform 	float _ScaleRatioA;
uniform 	float _VertexOffsetX;
uniform 	float _VertexOffsetY;
uniform 	vec4 _ClipRect;
uniform 	float _MaskSoftnessX;
uniform 	float _MaskSoftnessY;
uniform 	float _GradientScale;
uniform 	float _ScaleX;
uniform 	float _ScaleY;
uniform 	float _PerspectiveFilter;
uniform 	float _Sharpness;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
uniform 	int _UIVertexColorAlwaysGammaSpace;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
mediump vec4 vs_COLOR1;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_TEXCOORD1;
out mediump vec4 vs_TEXCOORD2;
vec2 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec3 u_xlatb2;
vec4 u_xlat3;
mediump vec4 u_xlat16_3;
vec4 u_xlat4;
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
float u_xlat6;
float u_xlat12;
vec2 u_xlat13;
float u_xlat18;
bool u_xlatb18;
float u_xlat19;
void main()
{
    u_xlat0.xy = in_POSITION0.xy + vec2(_VertexOffsetX, _VertexOffsetY);
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat2 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlat1.xyz = (-u_xlat1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat3 = u_xlat2.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat2.xxxx + u_xlat3;
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat2.zzzz + u_xlat3;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat2.wwww + u_xlat3;
    gl_Position = u_xlat2;
    u_xlat16_4.xyz = in_COLOR0.xyz * vec3(0.265884995, 0.265884995, 0.265884995) + vec3(0.736584008, 0.736584008, 0.736584008);
    u_xlat16_4.xyz = in_COLOR0.xyz * u_xlat16_4.xyz + vec3(-0.00980184041, -0.00980184041, -0.00980184041);
    u_xlat16_4.xyz = in_COLOR0.xyz * u_xlat16_4.xyz + vec3(0.00319697009, 0.00319697009, 0.00319697009);
    u_xlat16_5.xyz = in_COLOR0.xyz * vec3(0.0849710032, 0.0849710032, 0.0849710032) + vec3(-0.000163029006, -0.000163029006, -0.000163029006);
    u_xlatb2.xyz = lessThan(in_COLOR0.xyzx, vec4(0.0725490004, 0.0725490004, 0.0725490004, 0.0)).xyz;
    {
        vec3 hlslcc_movcTemp = u_xlat16_4;
        hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16_5.x : u_xlat16_4.x;
        hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16_5.y : u_xlat16_4.y;
        hlslcc_movcTemp.z = (u_xlatb2.z) ? u_xlat16_5.z : u_xlat16_4.z;
        u_xlat16_4 = hlslcc_movcTemp;
    }
    u_xlat16_3.xyz = (int(_UIVertexColorAlwaysGammaSpace) != 0) ? u_xlat16_4.xyz : in_COLOR0.xyz;
    u_xlat16_3.w = in_COLOR0.w;
    u_xlat16_3 = u_xlat16_3 * _FaceColor;
    u_xlat16_3.xyz = u_xlat16_3.www * u_xlat16_3.xyz;
    vs_COLOR0 = u_xlat16_3;
    u_xlat12 = in_COLOR0.w * _OutlineColor.w;
    u_xlat4.xyz = _OutlineColor.xyz * vec3(u_xlat12) + (-u_xlat16_3.xyz);
    u_xlat4.w = _OutlineColor.w * in_COLOR0.w + (-u_xlat16_3.w);
    u_xlat12 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat12 = inversesqrt(u_xlat12);
    u_xlat1.xyz = vec3(u_xlat12) * u_xlat1.xyz;
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat12 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat12 = inversesqrt(u_xlat12);
    u_xlat2.xyz = vec3(u_xlat12) * u_xlat2.xyz;
    u_xlat12 = dot(u_xlat2.xyz, u_xlat1.xyz);
    u_xlat1.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat1.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat1.xy;
    u_xlat1.xy = abs(u_xlat1.xy) * vec2(_ScaleX, _ScaleY);
    u_xlat1.xy = u_xlat2.ww / u_xlat1.xy;
    u_xlat18 = dot(u_xlat1.xy, u_xlat1.xy);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat13.x = abs(in_TEXCOORD0.w) * _GradientScale;
    u_xlat19 = _Sharpness + 1.0;
    u_xlat13.x = u_xlat19 * u_xlat13.x;
    u_xlat19 = u_xlat18 * u_xlat13.x;
    u_xlat2.x = (-_PerspectiveFilter) + 1.0;
    u_xlat2.x = abs(u_xlat19) * u_xlat2.x;
    u_xlat18 = u_xlat18 * u_xlat13.x + (-u_xlat2.x);
    u_xlat12 = abs(u_xlat12) * u_xlat18 + u_xlat2.x;
    u_xlatb18 = hlslcc_mtx4x4glstate_matrix_projection[3].w==0.0;
    u_xlat12 = (u_xlatb18) ? u_xlat12 : u_xlat19;
    u_xlat18 = _OutlineSoftness * _ScaleRatioA;
    u_xlat18 = u_xlat18 * u_xlat12 + 1.0;
    u_xlat2.x = u_xlat12 / u_xlat18;
    u_xlat12 = _OutlineWidth * _ScaleRatioA;
    u_xlat12 = u_xlat2.x * u_xlat12;
    u_xlat18 = min(u_xlat12, 1.0);
    u_xlat18 = sqrt(u_xlat18);
    u_xlat3 = vec4(u_xlat18) * u_xlat4 + u_xlat16_3;
    vs_COLOR1 = u_xlat3;
    u_xlat3 = max(_ClipRect, vec4(-2e+10, -2e+10, -2e+10, -2e+10));
    u_xlat3 = min(u_xlat3, vec4(2e+10, 2e+10, 2e+10, 2e+10));
    u_xlat13.xy = u_xlat0.xy + (-u_xlat3.xy);
    u_xlat0.xy = u_xlat0.xy * vec2(2.0, 2.0) + (-u_xlat3.xy);
    u_xlat4.xy = (-u_xlat3.zw) + u_xlat0.xy;
    u_xlat0.xy = (-u_xlat3.xy) + u_xlat3.zw;
    vs_TEXCOORD0.zw = u_xlat13.xy / u_xlat0.xy;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlatb0 = 0.0>=in_TEXCOORD0.w;
    u_xlat0.x = u_xlatb0 ? 1.0 : float(0.0);
    u_xlat6 = (-_WeightNormal) + _WeightBold;
    u_xlat0.x = u_xlat0.x * u_xlat6 + _WeightNormal;
    u_xlat0.x = u_xlat0.x * 0.25 + _FaceDilate;
    u_xlat0.x = u_xlat0.x * _ScaleRatioA;
    u_xlat0.x = (-u_xlat0.x) * 0.5 + 0.5;
    u_xlat2.w = u_xlat0.x * u_xlat2.x + -0.5;
    u_xlat2.y = (-u_xlat12) * 0.5 + u_xlat2.w;
    u_xlat2.z = u_xlat12 * 0.5 + u_xlat2.w;
    vs_TEXCOORD1 = u_xlat2;
    u_xlat0.xy = max(vec2(_MaskSoftnessX, _MaskSoftnessY), vec2(_UIMaskSoftnessX, _UIMaskSoftnessY));
    u_xlat0.xy = u_xlat0.xy * vec2(0.25, 0.25) + u_xlat1.xy;
    u_xlat4.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    vs_TEXCOORD2 = u_xlat4;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ClipRect;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in highp  vec4 vs_TEXCOORD0;
in mediump  vec4 vs_TEXCOORD1;
in mediump  vec4 vs_TEXCOORD2;
layout(location = 0) out mediump vec4 SV_Target0;
vec2 u_xlat0;
mediump vec4 u_xlat16_0;
mediump float u_xlat16_1;
mediump float u_xlat16_3;
void main()
{
    u_xlat0.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat0.xy = u_xlat0.xy + -abs(vs_TEXCOORD2.xy);
    u_xlat0.xy = u_xlat0.xy * vs_TEXCOORD2.zw;
    u_xlat0.xy = clamp(u_xlat0.xy, 0.0, 1.0);
    u_xlat16_1 = u_xlat0.y * u_xlat0.x;
    u_xlat16_0.x = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat16_3 = u_xlat16_0.x * vs_TEXCOORD1.x + (-vs_TEXCOORD1.w);
    u_xlat16_3 = clamp(u_xlat16_3, 0.0, 1.0);
    u_xlat16_0 = vec4(u_xlat16_3) * vs_COLOR0;
    SV_Target0 = vec4(u_xlat16_1) * u_xlat16_0;
    return;
}

#endif
"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" "UNITY_UI_CLIP_RECT" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ScreenParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _FaceColor;
uniform 	float _FaceDilate;
uniform 	float _OutlineSoftness;
uniform 	mediump vec4 _OutlineColor;
uniform 	float _OutlineWidth;
uniform 	float _WeightNormal;
uniform 	float _WeightBold;
uniform 	float _ScaleRatioA;
uniform 	float _VertexOffsetX;
uniform 	float _VertexOffsetY;
uniform 	vec4 _ClipRect;
uniform 	float _MaskSoftnessX;
uniform 	float _MaskSoftnessY;
uniform 	float _GradientScale;
uniform 	float _ScaleX;
uniform 	float _ScaleY;
uniform 	float _PerspectiveFilter;
uniform 	float _Sharpness;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
uniform 	int _UIVertexColorAlwaysGammaSpace;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
flat out highp uint vs_BLENDINDICES0;
out mediump vec4 vs_COLOR0;
mediump vec4 vs_COLOR1;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_TEXCOORD1;
out mediump vec4 vs_TEXCOORD2;
vec4 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec3 u_xlat4;
mediump vec4 u_xlat16_4;
bvec3 u_xlatb4;
vec4 u_xlat5;
mediump vec3 u_xlat16_5;
vec4 u_xlat6;
mediump vec3 u_xlat16_6;
vec2 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat11;
vec2 u_xlat18;
float u_xlat24;
int u_xlati24;
bool u_xlatb24;
float u_xlat26;
float u_xlat28;
uint u_xlatu28;
void main()
{
    u_xlatb0 = 0.0>=in_TEXCOORD0.w;
    u_xlat0.x = u_xlatb0 ? 1.0 : float(0.0);
    u_xlat8.xy = in_POSITION0.xy + vec2(_VertexOffsetX, _VertexOffsetY);
    u_xlati24 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat8.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat8.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati24] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 2)] * u_xlat1.zzzz + u_xlat2;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 3)] * u_xlat1.wwww + u_xlat2;
    u_xlat2.xy = _ScreenParams.yy * hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati24 + 1)].xy;
    u_xlat2.xy = hlslcc_mtx4x4unity_StereoMatrixP[u_xlati24].xy * _ScreenParams.xx + u_xlat2.xy;
    u_xlat2.xy = abs(u_xlat2.xy) * vec2(_ScaleX, _ScaleY);
    u_xlat2.xy = u_xlat1.ww / u_xlat2.xy;
    u_xlat18.x = dot(u_xlat2.xy, u_xlat2.xy);
    u_xlat18.x = inversesqrt(u_xlat18.x);
    u_xlat26 = abs(in_TEXCOORD0.w) * _GradientScale;
    u_xlat3.x = _Sharpness + 1.0;
    u_xlat26 = u_xlat26 * u_xlat3.x;
    u_xlat3.x = u_xlat26 * u_xlat18.x;
    u_xlatb24 = 0.0==hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati24 + 3)].w;
    if(u_xlatb24){
        u_xlat24 = (-_PerspectiveFilter) + 1.0;
        u_xlat24 = u_xlat24 * abs(u_xlat3.x);
        u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
        u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
        u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
        u_xlat11.x = dot(u_xlat4.xyz, u_xlat4.xyz);
        u_xlat11.x = inversesqrt(u_xlat11.x);
        u_xlat11.xyz = u_xlat11.xxx * u_xlat4.xyz;
        u_xlat4.xyz = u_xlat8.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat8.xxx + u_xlat4.xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat4.xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat4.xyz;
        u_xlatu28 = gl_ViewID_OVR;
        u_xlat4.xyz = (-u_xlat4.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu28)].xyz;
        u_xlat28 = dot(u_xlat4.xyz, u_xlat4.xyz);
        u_xlat28 = inversesqrt(u_xlat28);
        u_xlat4.xyz = vec3(u_xlat28) * u_xlat4.xyz;
        u_xlat11.x = dot(u_xlat11.xyz, u_xlat4.xyz);
        u_xlat18.x = u_xlat18.x * u_xlat26 + (-u_xlat24);
        u_xlat3.x = abs(u_xlat11.x) * u_xlat18.x + u_xlat24;
    }
    u_xlat24 = (-_WeightNormal) + _WeightBold;
    u_xlat0.x = u_xlat0.x * u_xlat24 + _WeightNormal;
    u_xlat0.x = u_xlat0.x * 0.25 + _FaceDilate;
    u_xlat0.x = u_xlat0.x * _ScaleRatioA;
    u_xlat24 = _OutlineSoftness * _ScaleRatioA;
    u_xlat24 = u_xlat24 * u_xlat3.x + 1.0;
    u_xlat3.x = u_xlat3.x / u_xlat24;
    u_xlat0.x = (-u_xlat0.x) * 0.5 + 0.5;
    u_xlat3.w = u_xlat0.x * u_xlat3.x + -0.5;
    u_xlat0.x = _OutlineWidth * _ScaleRatioA;
    u_xlat0.x = u_xlat3.x * u_xlat0.x;
    u_xlat16_5.xyz = in_COLOR0.xyz * vec3(0.0849710032, 0.0849710032, 0.0849710032) + vec3(-0.000163029006, -0.000163029006, -0.000163029006);
    u_xlat16_6.xyz = in_COLOR0.xyz * vec3(0.265884995, 0.265884995, 0.265884995) + vec3(0.736584008, 0.736584008, 0.736584008);
    u_xlat16_6.xyz = in_COLOR0.xyz * u_xlat16_6.xyz + vec3(-0.00980184041, -0.00980184041, -0.00980184041);
    u_xlat16_6.xyz = in_COLOR0.xyz * u_xlat16_6.xyz + vec3(0.00319697009, 0.00319697009, 0.00319697009);
    u_xlatb4.xyz = lessThan(in_COLOR0.xyzx, vec4(0.0725490004, 0.0725490004, 0.0725490004, 0.0)).xyz;
    {
        vec3 hlslcc_movcTemp = u_xlat16_5;
        hlslcc_movcTemp.x = (u_xlatb4.x) ? u_xlat16_5.x : u_xlat16_6.x;
        hlslcc_movcTemp.y = (u_xlatb4.y) ? u_xlat16_5.y : u_xlat16_6.y;
        hlslcc_movcTemp.z = (u_xlatb4.z) ? u_xlat16_5.z : u_xlat16_6.z;
        u_xlat16_5 = hlslcc_movcTemp;
    }
    u_xlat16_4.xyz = (int(_UIVertexColorAlwaysGammaSpace) != 0) ? u_xlat16_5.xyz : in_COLOR0.xyz;
    u_xlat16_4.w = in_COLOR0.w;
    u_xlat16_4 = u_xlat16_4 * _FaceColor;
    u_xlat16_4.xyz = u_xlat16_4.www * u_xlat16_4.xyz;
    u_xlat24 = in_COLOR0.w * _OutlineColor.w;
    u_xlat18.x = min(u_xlat0.x, 1.0);
    u_xlat18.x = sqrt(u_xlat18.x);
    u_xlat5.xyz = _OutlineColor.xyz * vec3(u_xlat24) + (-u_xlat16_4.xyz);
    u_xlat5.w = _OutlineColor.w * in_COLOR0.w + (-u_xlat16_4.w);
    u_xlat5 = u_xlat18.xxxx * u_xlat5 + u_xlat16_4;
    u_xlat6 = max(_ClipRect, vec4(-2e+10, -2e+10, -2e+10, -2e+10));
    u_xlat6 = min(u_xlat6, vec4(2e+10, 2e+10, 2e+10, 2e+10));
    u_xlat18.xy = u_xlat8.xy + (-u_xlat6.xy);
    u_xlat7.xy = (-u_xlat6.xy) + u_xlat6.zw;
    vs_TEXCOORD0.zw = u_xlat18.xy / u_xlat7.xy;
    u_xlat3.y = (-u_xlat0.x) * 0.5 + u_xlat3.w;
    u_xlat3.z = u_xlat0.x * 0.5 + u_xlat3.w;
    u_xlat0.xw = max(vec2(_MaskSoftnessX, _MaskSoftnessY), vec2(_UIMaskSoftnessX, _UIMaskSoftnessY));
    u_xlat8.xy = u_xlat8.xy * vec2(2.0, 2.0) + (-u_xlat6.xy);
    u_xlat6.xy = (-u_xlat6.zw) + u_xlat8.xy;
    u_xlat0.xy = u_xlat0.xw * vec2(0.25, 0.25) + u_xlat2.xy;
    u_xlat6.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    gl_Position = u_xlat1;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    vs_COLOR0 = u_xlat16_4;
    vs_COLOR1 = u_xlat5;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1 = u_xlat3;
    vs_TEXCOORD2 = u_xlat6;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ClipRect;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in highp  vec4 vs_TEXCOORD0;
in mediump  vec4 vs_TEXCOORD1;
in mediump  vec4 vs_TEXCOORD2;
layout(location = 0) out mediump vec4 SV_Target0;
vec2 u_xlat0;
mediump vec4 u_xlat16_0;
mediump float u_xlat16_1;
mediump float u_xlat16_3;
void main()
{
    u_xlat0.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat0.xy = u_xlat0.xy + -abs(vs_TEXCOORD2.xy);
    u_xlat0.xy = u_xlat0.xy * vs_TEXCOORD2.zw;
    u_xlat0.xy = clamp(u_xlat0.xy, 0.0, 1.0);
    u_xlat16_1 = u_xlat0.y * u_xlat0.x;
    u_xlat16_0.x = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat16_3 = u_xlat16_0.x * vs_TEXCOORD1.x + (-vs_TEXCOORD1.w);
    u_xlat16_3 = clamp(u_xlat16_3, 0.0, 1.0);
    u_xlat16_0 = vec4(u_xlat16_3) * vs_COLOR0;
    SV_Target0 = vec4(u_xlat16_1) * u_xlat16_0;
    return;
}

#endif
"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "OUTLINE_ON" "UNITY_UI_CLIP_RECT" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ScreenParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _FaceColor;
uniform 	float _FaceDilate;
uniform 	float _OutlineSoftness;
uniform 	mediump vec4 _OutlineColor;
uniform 	float _OutlineWidth;
uniform 	float _WeightNormal;
uniform 	float _WeightBold;
uniform 	float _ScaleRatioA;
uniform 	float _VertexOffsetX;
uniform 	float _VertexOffsetY;
uniform 	vec4 _ClipRect;
uniform 	float _MaskSoftnessX;
uniform 	float _MaskSoftnessY;
uniform 	float _GradientScale;
uniform 	float _ScaleX;
uniform 	float _ScaleY;
uniform 	float _PerspectiveFilter;
uniform 	float _Sharpness;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
uniform 	int _UIVertexColorAlwaysGammaSpace;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out mediump vec4 vs_COLOR1;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_TEXCOORD1;
out mediump vec4 vs_TEXCOORD2;
vec2 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec3 u_xlatb2;
vec4 u_xlat3;
mediump vec4 u_xlat16_3;
vec4 u_xlat4;
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
float u_xlat6;
float u_xlat12;
vec2 u_xlat13;
float u_xlat18;
bool u_xlatb18;
float u_xlat19;
void main()
{
    u_xlat0.xy = in_POSITION0.xy + vec2(_VertexOffsetX, _VertexOffsetY);
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat2 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlat1.xyz = (-u_xlat1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat3 = u_xlat2.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat2.xxxx + u_xlat3;
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat2.zzzz + u_xlat3;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat2.wwww + u_xlat3;
    gl_Position = u_xlat2;
    u_xlat16_4.xyz = in_COLOR0.xyz * vec3(0.265884995, 0.265884995, 0.265884995) + vec3(0.736584008, 0.736584008, 0.736584008);
    u_xlat16_4.xyz = in_COLOR0.xyz * u_xlat16_4.xyz + vec3(-0.00980184041, -0.00980184041, -0.00980184041);
    u_xlat16_4.xyz = in_COLOR0.xyz * u_xlat16_4.xyz + vec3(0.00319697009, 0.00319697009, 0.00319697009);
    u_xlat16_5.xyz = in_COLOR0.xyz * vec3(0.0849710032, 0.0849710032, 0.0849710032) + vec3(-0.000163029006, -0.000163029006, -0.000163029006);
    u_xlatb2.xyz = lessThan(in_COLOR0.xyzx, vec4(0.0725490004, 0.0725490004, 0.0725490004, 0.0)).xyz;
    {
        vec3 hlslcc_movcTemp = u_xlat16_4;
        hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16_5.x : u_xlat16_4.x;
        hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16_5.y : u_xlat16_4.y;
        hlslcc_movcTemp.z = (u_xlatb2.z) ? u_xlat16_5.z : u_xlat16_4.z;
        u_xlat16_4 = hlslcc_movcTemp;
    }
    u_xlat16_3.xyz = (int(_UIVertexColorAlwaysGammaSpace) != 0) ? u_xlat16_4.xyz : in_COLOR0.xyz;
    u_xlat16_3.w = in_COLOR0.w;
    u_xlat16_3 = u_xlat16_3 * _FaceColor;
    u_xlat16_3.xyz = u_xlat16_3.www * u_xlat16_3.xyz;
    vs_COLOR0 = u_xlat16_3;
    u_xlat12 = in_COLOR0.w * _OutlineColor.w;
    u_xlat4.xyz = _OutlineColor.xyz * vec3(u_xlat12) + (-u_xlat16_3.xyz);
    u_xlat4.w = _OutlineColor.w * in_COLOR0.w + (-u_xlat16_3.w);
    u_xlat12 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat12 = inversesqrt(u_xlat12);
    u_xlat1.xyz = vec3(u_xlat12) * u_xlat1.xyz;
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat12 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat12 = inversesqrt(u_xlat12);
    u_xlat2.xyz = vec3(u_xlat12) * u_xlat2.xyz;
    u_xlat12 = dot(u_xlat2.xyz, u_xlat1.xyz);
    u_xlat1.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat1.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat1.xy;
    u_xlat1.xy = abs(u_xlat1.xy) * vec2(_ScaleX, _ScaleY);
    u_xlat1.xy = u_xlat2.ww / u_xlat1.xy;
    u_xlat18 = dot(u_xlat1.xy, u_xlat1.xy);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat13.x = abs(in_TEXCOORD0.w) * _GradientScale;
    u_xlat19 = _Sharpness + 1.0;
    u_xlat13.x = u_xlat19 * u_xlat13.x;
    u_xlat19 = u_xlat18 * u_xlat13.x;
    u_xlat2.x = (-_PerspectiveFilter) + 1.0;
    u_xlat2.x = abs(u_xlat19) * u_xlat2.x;
    u_xlat18 = u_xlat18 * u_xlat13.x + (-u_xlat2.x);
    u_xlat12 = abs(u_xlat12) * u_xlat18 + u_xlat2.x;
    u_xlatb18 = hlslcc_mtx4x4glstate_matrix_projection[3].w==0.0;
    u_xlat12 = (u_xlatb18) ? u_xlat12 : u_xlat19;
    u_xlat18 = _OutlineSoftness * _ScaleRatioA;
    u_xlat18 = u_xlat18 * u_xlat12 + 1.0;
    u_xlat2.x = u_xlat12 / u_xlat18;
    u_xlat12 = _OutlineWidth * _ScaleRatioA;
    u_xlat12 = u_xlat2.x * u_xlat12;
    u_xlat18 = min(u_xlat12, 1.0);
    u_xlat18 = sqrt(u_xlat18);
    u_xlat3 = vec4(u_xlat18) * u_xlat4 + u_xlat16_3;
    vs_COLOR1 = u_xlat3;
    u_xlat3 = max(_ClipRect, vec4(-2e+10, -2e+10, -2e+10, -2e+10));
    u_xlat3 = min(u_xlat3, vec4(2e+10, 2e+10, 2e+10, 2e+10));
    u_xlat13.xy = u_xlat0.xy + (-u_xlat3.xy);
    u_xlat0.xy = u_xlat0.xy * vec2(2.0, 2.0) + (-u_xlat3.xy);
    u_xlat4.xy = (-u_xlat3.zw) + u_xlat0.xy;
    u_xlat0.xy = (-u_xlat3.xy) + u_xlat3.zw;
    vs_TEXCOORD0.zw = u_xlat13.xy / u_xlat0.xy;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlatb0 = 0.0>=in_TEXCOORD0.w;
    u_xlat0.x = u_xlatb0 ? 1.0 : float(0.0);
    u_xlat6 = (-_WeightNormal) + _WeightBold;
    u_xlat0.x = u_xlat0.x * u_xlat6 + _WeightNormal;
    u_xlat0.x = u_xlat0.x * 0.25 + _FaceDilate;
    u_xlat0.x = u_xlat0.x * _ScaleRatioA;
    u_xlat0.x = (-u_xlat0.x) * 0.5 + 0.5;
    u_xlat2.w = u_xlat0.x * u_xlat2.x + -0.5;
    u_xlat2.y = (-u_xlat12) * 0.5 + u_xlat2.w;
    u_xlat2.z = u_xlat12 * 0.5 + u_xlat2.w;
    vs_TEXCOORD1 = u_xlat2;
    u_xlat0.xy = max(vec2(_MaskSoftnessX, _MaskSoftnessY), vec2(_UIMaskSoftnessX, _UIMaskSoftnessY));
    u_xlat0.xy = u_xlat0.xy * vec2(0.25, 0.25) + u_xlat1.xy;
    u_xlat4.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    vs_TEXCOORD2 = u_xlat4;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ClipRect;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in mediump  vec4 vs_COLOR1;
in highp  vec4 vs_TEXCOORD0;
in mediump  vec4 vs_TEXCOORD1;
in mediump  vec4 vs_TEXCOORD2;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec4 u_xlat16_0;
vec2 u_xlat1;
mediump float u_xlat16_1;
mediump vec2 u_xlat16_2;
void main()
{
    u_xlat16_0 = vs_COLOR0 + (-vs_COLOR1);
    u_xlat16_1 = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat16_2.xy = vec2(u_xlat16_1) * vs_TEXCOORD1.xx + (-vs_TEXCOORD1.zy);
    u_xlat16_2.xy = clamp(u_xlat16_2.xy, 0.0, 1.0);
    u_xlat16_0 = u_xlat16_2.xxxx * u_xlat16_0 + vs_COLOR1;
    u_xlat16_0 = u_xlat16_2.yyyy * u_xlat16_0;
    u_xlat1.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat1.xy = u_xlat1.xy + -abs(vs_TEXCOORD2.xy);
    u_xlat1.xy = u_xlat1.xy * vs_TEXCOORD2.zw;
    u_xlat1.xy = clamp(u_xlat1.xy, 0.0, 1.0);
    u_xlat16_2.x = u_xlat1.y * u_xlat1.x;
    SV_Target0 = u_xlat16_0 * u_xlat16_2.xxxx;
    return;
}

#endif
"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "OUTLINE_ON" "STEREO_MULTIVIEW_ON" "UNITY_UI_CLIP_RECT" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ScreenParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _FaceColor;
uniform 	float _FaceDilate;
uniform 	float _OutlineSoftness;
uniform 	mediump vec4 _OutlineColor;
uniform 	float _OutlineWidth;
uniform 	float _WeightNormal;
uniform 	float _WeightBold;
uniform 	float _ScaleRatioA;
uniform 	float _VertexOffsetX;
uniform 	float _VertexOffsetY;
uniform 	vec4 _ClipRect;
uniform 	float _MaskSoftnessX;
uniform 	float _MaskSoftnessY;
uniform 	float _GradientScale;
uniform 	float _ScaleX;
uniform 	float _ScaleY;
uniform 	float _PerspectiveFilter;
uniform 	float _Sharpness;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
uniform 	int _UIVertexColorAlwaysGammaSpace;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
flat out highp uint vs_BLENDINDICES0;
out mediump vec4 vs_COLOR0;
out mediump vec4 vs_COLOR1;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_TEXCOORD1;
out mediump vec4 vs_TEXCOORD2;
vec4 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec3 u_xlat4;
mediump vec4 u_xlat16_4;
bvec3 u_xlatb4;
vec4 u_xlat5;
mediump vec3 u_xlat16_5;
vec4 u_xlat6;
mediump vec3 u_xlat16_6;
vec2 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat11;
vec2 u_xlat18;
float u_xlat24;
int u_xlati24;
bool u_xlatb24;
float u_xlat26;
float u_xlat28;
uint u_xlatu28;
void main()
{
    u_xlatb0 = 0.0>=in_TEXCOORD0.w;
    u_xlat0.x = u_xlatb0 ? 1.0 : float(0.0);
    u_xlat8.xy = in_POSITION0.xy + vec2(_VertexOffsetX, _VertexOffsetY);
    u_xlati24 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat8.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat8.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati24] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 2)] * u_xlat1.zzzz + u_xlat2;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 3)] * u_xlat1.wwww + u_xlat2;
    u_xlat2.xy = _ScreenParams.yy * hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati24 + 1)].xy;
    u_xlat2.xy = hlslcc_mtx4x4unity_StereoMatrixP[u_xlati24].xy * _ScreenParams.xx + u_xlat2.xy;
    u_xlat2.xy = abs(u_xlat2.xy) * vec2(_ScaleX, _ScaleY);
    u_xlat2.xy = u_xlat1.ww / u_xlat2.xy;
    u_xlat18.x = dot(u_xlat2.xy, u_xlat2.xy);
    u_xlat18.x = inversesqrt(u_xlat18.x);
    u_xlat26 = abs(in_TEXCOORD0.w) * _GradientScale;
    u_xlat3.x = _Sharpness + 1.0;
    u_xlat26 = u_xlat26 * u_xlat3.x;
    u_xlat3.x = u_xlat26 * u_xlat18.x;
    u_xlatb24 = 0.0==hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati24 + 3)].w;
    if(u_xlatb24){
        u_xlat24 = (-_PerspectiveFilter) + 1.0;
        u_xlat24 = u_xlat24 * abs(u_xlat3.x);
        u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
        u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
        u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
        u_xlat11.x = dot(u_xlat4.xyz, u_xlat4.xyz);
        u_xlat11.x = inversesqrt(u_xlat11.x);
        u_xlat11.xyz = u_xlat11.xxx * u_xlat4.xyz;
        u_xlat4.xyz = u_xlat8.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat8.xxx + u_xlat4.xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat4.xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat4.xyz;
        u_xlatu28 = gl_ViewID_OVR;
        u_xlat4.xyz = (-u_xlat4.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu28)].xyz;
        u_xlat28 = dot(u_xlat4.xyz, u_xlat4.xyz);
        u_xlat28 = inversesqrt(u_xlat28);
        u_xlat4.xyz = vec3(u_xlat28) * u_xlat4.xyz;
        u_xlat11.x = dot(u_xlat11.xyz, u_xlat4.xyz);
        u_xlat18.x = u_xlat18.x * u_xlat26 + (-u_xlat24);
        u_xlat3.x = abs(u_xlat11.x) * u_xlat18.x + u_xlat24;
    }
    u_xlat24 = (-_WeightNormal) + _WeightBold;
    u_xlat0.x = u_xlat0.x * u_xlat24 + _WeightNormal;
    u_xlat0.x = u_xlat0.x * 0.25 + _FaceDilate;
    u_xlat0.x = u_xlat0.x * _ScaleRatioA;
    u_xlat24 = _OutlineSoftness * _ScaleRatioA;
    u_xlat24 = u_xlat24 * u_xlat3.x + 1.0;
    u_xlat3.x = u_xlat3.x / u_xlat24;
    u_xlat0.x = (-u_xlat0.x) * 0.5 + 0.5;
    u_xlat3.w = u_xlat0.x * u_xlat3.x + -0.5;
    u_xlat0.x = _OutlineWidth * _ScaleRatioA;
    u_xlat0.x = u_xlat3.x * u_xlat0.x;
    u_xlat16_5.xyz = in_COLOR0.xyz * vec3(0.0849710032, 0.0849710032, 0.0849710032) + vec3(-0.000163029006, -0.000163029006, -0.000163029006);
    u_xlat16_6.xyz = in_COLOR0.xyz * vec3(0.265884995, 0.265884995, 0.265884995) + vec3(0.736584008, 0.736584008, 0.736584008);
    u_xlat16_6.xyz = in_COLOR0.xyz * u_xlat16_6.xyz + vec3(-0.00980184041, -0.00980184041, -0.00980184041);
    u_xlat16_6.xyz = in_COLOR0.xyz * u_xlat16_6.xyz + vec3(0.00319697009, 0.00319697009, 0.00319697009);
    u_xlatb4.xyz = lessThan(in_COLOR0.xyzx, vec4(0.0725490004, 0.0725490004, 0.0725490004, 0.0)).xyz;
    {
        vec3 hlslcc_movcTemp = u_xlat16_5;
        hlslcc_movcTemp.x = (u_xlatb4.x) ? u_xlat16_5.x : u_xlat16_6.x;
        hlslcc_movcTemp.y = (u_xlatb4.y) ? u_xlat16_5.y : u_xlat16_6.y;
        hlslcc_movcTemp.z = (u_xlatb4.z) ? u_xlat16_5.z : u_xlat16_6.z;
        u_xlat16_5 = hlslcc_movcTemp;
    }
    u_xlat16_4.xyz = (int(_UIVertexColorAlwaysGammaSpace) != 0) ? u_xlat16_5.xyz : in_COLOR0.xyz;
    u_xlat16_4.w = in_COLOR0.w;
    u_xlat16_4 = u_xlat16_4 * _FaceColor;
    u_xlat16_4.xyz = u_xlat16_4.www * u_xlat16_4.xyz;
    u_xlat24 = in_COLOR0.w * _OutlineColor.w;
    u_xlat18.x = min(u_xlat0.x, 1.0);
    u_xlat18.x = sqrt(u_xlat18.x);
    u_xlat5.xyz = _OutlineColor.xyz * vec3(u_xlat24) + (-u_xlat16_4.xyz);
    u_xlat5.w = _OutlineColor.w * in_COLOR0.w + (-u_xlat16_4.w);
    u_xlat5 = u_xlat18.xxxx * u_xlat5 + u_xlat16_4;
    u_xlat6 = max(_ClipRect, vec4(-2e+10, -2e+10, -2e+10, -2e+10));
    u_xlat6 = min(u_xlat6, vec4(2e+10, 2e+10, 2e+10, 2e+10));
    u_xlat18.xy = u_xlat8.xy + (-u_xlat6.xy);
    u_xlat7.xy = (-u_xlat6.xy) + u_xlat6.zw;
    vs_TEXCOORD0.zw = u_xlat18.xy / u_xlat7.xy;
    u_xlat3.y = (-u_xlat0.x) * 0.5 + u_xlat3.w;
    u_xlat3.z = u_xlat0.x * 0.5 + u_xlat3.w;
    u_xlat0.xw = max(vec2(_MaskSoftnessX, _MaskSoftnessY), vec2(_UIMaskSoftnessX, _UIMaskSoftnessY));
    u_xlat8.xy = u_xlat8.xy * vec2(2.0, 2.0) + (-u_xlat6.xy);
    u_xlat6.xy = (-u_xlat6.zw) + u_xlat8.xy;
    u_xlat0.xy = u_xlat0.xw * vec2(0.25, 0.25) + u_xlat2.xy;
    u_xlat6.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    gl_Position = u_xlat1;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    vs_COLOR0 = u_xlat16_4;
    vs_COLOR1 = u_xlat5;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1 = u_xlat3;
    vs_TEXCOORD2 = u_xlat6;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ClipRect;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in mediump  vec4 vs_COLOR1;
in highp  vec4 vs_TEXCOORD0;
in mediump  vec4 vs_TEXCOORD1;
in mediump  vec4 vs_TEXCOORD2;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec4 u_xlat16_0;
vec2 u_xlat1;
mediump float u_xlat16_1;
mediump vec2 u_xlat16_2;
void main()
{
    u_xlat16_0 = vs_COLOR0 + (-vs_COLOR1);
    u_xlat16_1 = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat16_2.xy = vec2(u_xlat16_1) * vs_TEXCOORD1.xx + (-vs_TEXCOORD1.zy);
    u_xlat16_2.xy = clamp(u_xlat16_2.xy, 0.0, 1.0);
    u_xlat16_0 = u_xlat16_2.xxxx * u_xlat16_0 + vs_COLOR1;
    u_xlat16_0 = u_xlat16_2.yyyy * u_xlat16_0;
    u_xlat1.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat1.xy = u_xlat1.xy + -abs(vs_TEXCOORD2.xy);
    u_xlat1.xy = u_xlat1.xy * vs_TEXCOORD2.zw;
    u_xlat1.xy = clamp(u_xlat1.xy, 0.0, 1.0);
    u_xlat16_2.x = u_xlat1.y * u_xlat1.x;
    SV_Target0 = u_xlat16_0 * u_xlat16_2.xxxx;
    return;
}

#endif
"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "OUTLINE_ON" "UNDERLAY_ON" "UNITY_UI_CLIP_RECT" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ScreenParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _FaceColor;
uniform 	float _FaceDilate;
uniform 	float _OutlineSoftness;
uniform 	mediump vec4 _OutlineColor;
uniform 	float _OutlineWidth;
uniform 	float _UnderlayOffsetX;
uniform 	float _UnderlayOffsetY;
uniform 	float _UnderlayDilate;
uniform 	float _UnderlaySoftness;
uniform 	float _WeightNormal;
uniform 	float _WeightBold;
uniform 	float _ScaleRatioA;
uniform 	float _ScaleRatioC;
uniform 	float _VertexOffsetX;
uniform 	float _VertexOffsetY;
uniform 	vec4 _ClipRect;
uniform 	float _MaskSoftnessX;
uniform 	float _MaskSoftnessY;
uniform 	float _TextureWidth;
uniform 	float _TextureHeight;
uniform 	float _GradientScale;
uniform 	float _ScaleX;
uniform 	float _ScaleY;
uniform 	float _PerspectiveFilter;
uniform 	float _Sharpness;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
uniform 	int _UIVertexColorAlwaysGammaSpace;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out mediump vec4 vs_COLOR1;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_TEXCOORD1;
out mediump vec4 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out mediump vec2 vs_TEXCOORD4;
vec2 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec3 u_xlatb2;
vec4 u_xlat3;
mediump vec4 u_xlat16_3;
vec4 u_xlat4;
mediump vec4 u_xlat16_4;
vec4 u_xlat5;
mediump vec3 u_xlat16_5;
mediump vec4 u_xlat16_6;
vec3 u_xlat7;
float u_xlat14;
vec2 u_xlat15;
float u_xlat21;
bool u_xlatb21;
float u_xlat22;
void main()
{
    u_xlat0.xy = in_POSITION0.xy + vec2(_VertexOffsetX, _VertexOffsetY);
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat2 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlat1.xyz = (-u_xlat1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat3 = u_xlat2.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat2.xxxx + u_xlat3;
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat2.zzzz + u_xlat3;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat2.wwww + u_xlat3;
    gl_Position = u_xlat2;
    u_xlat16_4.xyz = in_COLOR0.xyz * vec3(0.265884995, 0.265884995, 0.265884995) + vec3(0.736584008, 0.736584008, 0.736584008);
    u_xlat16_4.xyz = in_COLOR0.xyz * u_xlat16_4.xyz + vec3(-0.00980184041, -0.00980184041, -0.00980184041);
    u_xlat16_4.xyz = in_COLOR0.xyz * u_xlat16_4.xyz + vec3(0.00319697009, 0.00319697009, 0.00319697009);
    u_xlat16_5.xyz = in_COLOR0.xyz * vec3(0.0849710032, 0.0849710032, 0.0849710032) + vec3(-0.000163029006, -0.000163029006, -0.000163029006);
    u_xlatb2.xyz = lessThan(in_COLOR0.xyzx, vec4(0.0725490004, 0.0725490004, 0.0725490004, 0.0)).xyz;
    {
        vec4 hlslcc_movcTemp = u_xlat16_4;
        hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16_5.x : u_xlat16_4.x;
        hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16_5.y : u_xlat16_4.y;
        hlslcc_movcTemp.z = (u_xlatb2.z) ? u_xlat16_5.z : u_xlat16_4.z;
        u_xlat16_4 = hlslcc_movcTemp;
    }
    u_xlat16_3.xyz = (int(_UIVertexColorAlwaysGammaSpace) != 0) ? u_xlat16_4.xyz : in_COLOR0.xyz;
    u_xlat16_3.w = 1.0;
    u_xlat16_4 = u_xlat16_3 * _FaceColor;
    u_xlat16_5.xyz = u_xlat16_4.www * u_xlat16_4.xyz;
    vs_COLOR0.xyz = u_xlat16_5.xyz;
    u_xlat5.xyz = (-u_xlat16_5.xyz);
    vs_COLOR0.w = _FaceColor.w;
    u_xlat5.w = (-u_xlat16_4.w);
    u_xlat16_6.xyz = _OutlineColor.www * _OutlineColor.xyz;
    u_xlat16_6.w = _OutlineColor.w;
    u_xlat5 = u_xlat5 + u_xlat16_6;
    u_xlat14 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat14 = inversesqrt(u_xlat14);
    u_xlat1.xyz = vec3(u_xlat14) * u_xlat1.xyz;
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat14 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat14 = inversesqrt(u_xlat14);
    u_xlat2.xyz = vec3(u_xlat14) * u_xlat2.xyz;
    u_xlat14 = dot(u_xlat2.xyz, u_xlat1.xyz);
    u_xlat1.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat1.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat1.xy;
    u_xlat1.xy = abs(u_xlat1.xy) * vec2(_ScaleX, _ScaleY);
    u_xlat1.xy = u_xlat2.ww / u_xlat1.xy;
    u_xlat21 = dot(u_xlat1.xy, u_xlat1.xy);
    u_xlat21 = inversesqrt(u_xlat21);
    u_xlat15.x = abs(in_TEXCOORD0.w) * _GradientScale;
    u_xlat22 = _Sharpness + 1.0;
    u_xlat15.x = u_xlat22 * u_xlat15.x;
    u_xlat22 = u_xlat21 * u_xlat15.x;
    u_xlat2.x = (-_PerspectiveFilter) + 1.0;
    u_xlat2.x = abs(u_xlat22) * u_xlat2.x;
    u_xlat21 = u_xlat21 * u_xlat15.x + (-u_xlat2.x);
    u_xlat14 = abs(u_xlat14) * u_xlat21 + u_xlat2.x;
    u_xlatb21 = hlslcc_mtx4x4glstate_matrix_projection[3].w==0.0;
    u_xlat14 = (u_xlatb21) ? u_xlat14 : u_xlat22;
    u_xlat21 = _OutlineSoftness * _ScaleRatioA;
    u_xlat21 = u_xlat21 * u_xlat14 + 1.0;
    u_xlat2.x = u_xlat14 / u_xlat21;
    u_xlat21 = _OutlineWidth * _ScaleRatioA;
    u_xlat21 = u_xlat2.x * u_xlat21;
    u_xlat15.x = min(u_xlat21, 1.0);
    u_xlat15.x = sqrt(u_xlat15.x);
    u_xlat5 = u_xlat5 * u_xlat15.xxxx;
    u_xlat4.xyz = u_xlat16_4.xyz * u_xlat16_4.www + u_xlat5.xyz;
    u_xlat4.w = u_xlat16_3.w * _FaceColor.w + u_xlat5.w;
    vs_COLOR1 = u_xlat4;
    u_xlat3 = max(_ClipRect, vec4(-2e+10, -2e+10, -2e+10, -2e+10));
    u_xlat3 = min(u_xlat3, vec4(2e+10, 2e+10, 2e+10, 2e+10));
    u_xlat15.xy = u_xlat0.xy + (-u_xlat3.xy);
    u_xlat0.xy = u_xlat0.xy * vec2(2.0, 2.0) + (-u_xlat3.xy);
    u_xlat4.xy = (-u_xlat3.zw) + u_xlat0.xy;
    u_xlat0.xy = (-u_xlat3.xy) + u_xlat3.zw;
    vs_TEXCOORD0.zw = u_xlat15.xy / u_xlat0.xy;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlatb0 = 0.0>=in_TEXCOORD0.w;
    u_xlat0.x = u_xlatb0 ? 1.0 : float(0.0);
    u_xlat7.x = (-_WeightNormal) + _WeightBold;
    u_xlat0.x = u_xlat0.x * u_xlat7.x + _WeightNormal;
    u_xlat0.x = u_xlat0.x * 0.25 + _FaceDilate;
    u_xlat0.x = u_xlat0.x * _ScaleRatioA;
    u_xlat0.x = (-u_xlat0.x) * 0.5 + 0.5;
    u_xlat2.w = u_xlat0.x * u_xlat2.x + -0.5;
    u_xlat2.y = (-u_xlat21) * 0.5 + u_xlat2.w;
    u_xlat2.z = u_xlat21 * 0.5 + u_xlat2.w;
    vs_TEXCOORD1 = u_xlat2;
    u_xlat7.xz = max(vec2(_MaskSoftnessX, _MaskSoftnessY), vec2(_UIMaskSoftnessX, _UIMaskSoftnessY));
    u_xlat7.xz = u_xlat7.xz * vec2(0.25, 0.25) + u_xlat1.xy;
    u_xlat4.zw = vec2(0.25, 0.25) / u_xlat7.xz;
    vs_TEXCOORD2 = u_xlat4;
    vs_TEXCOORD3.z = in_COLOR0.w;
    vs_TEXCOORD3.w = 0.0;
    u_xlat1 = vec4(_UnderlaySoftness, _UnderlayDilate, _UnderlayOffsetX, _UnderlayOffsetY) * vec4(vec4(_ScaleRatioC, _ScaleRatioC, _ScaleRatioC, _ScaleRatioC));
    u_xlat7.xz = (-u_xlat1.zw) * vec2(_GradientScale);
    u_xlat7.xz = u_xlat7.xz / vec2(_TextureWidth, _TextureHeight);
    vs_TEXCOORD3.xy = u_xlat7.xz + in_TEXCOORD0.xy;
    u_xlat7.x = u_xlat1.x * u_xlat14 + 1.0;
    u_xlat2.x = u_xlat14 / u_xlat7.x;
    u_xlat7.x = u_xlat1.y * u_xlat2.x;
    u_xlat0.x = u_xlat0.x * u_xlat2.x + -0.5;
    u_xlat2.y = (-u_xlat7.x) * 0.5 + u_xlat0.x;
    vs_TEXCOORD4.xy = u_xlat2.xy;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	mediump vec4 _UnderlayColor;
uniform 	vec4 _ClipRect;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in mediump  vec4 vs_COLOR1;
in highp  vec4 vs_TEXCOORD0;
in mediump  vec4 vs_TEXCOORD1;
in mediump  vec4 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in mediump  vec2 vs_TEXCOORD4;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
mediump vec4 u_xlat16_1;
mediump vec4 u_xlat16_2;
mediump vec2 u_xlat16_3;
vec2 u_xlat4;
void main()
{
    u_xlat16_0.x = texture(_MainTex, vs_TEXCOORD3.xy).w;
    u_xlat16_1.x = u_xlat16_0.x * vs_TEXCOORD4.x + (-vs_TEXCOORD4.y);
    u_xlat16_1.x = clamp(u_xlat16_1.x, 0.0, 1.0);
    u_xlat16_0.xyz = _UnderlayColor.www * _UnderlayColor.xyz;
    u_xlat16_0.w = _UnderlayColor.w;
    u_xlat0 = u_xlat16_1.xxxx * u_xlat16_0;
    u_xlat16_1 = vs_COLOR0 + (-vs_COLOR1);
    u_xlat16_2.x = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat16_3.xy = u_xlat16_2.xx * vs_TEXCOORD1.xx + (-vs_TEXCOORD1.zy);
    u_xlat16_3.xy = clamp(u_xlat16_3.xy, 0.0, 1.0);
    u_xlat16_1 = u_xlat16_3.xxxx * u_xlat16_1 + vs_COLOR1;
    u_xlat16_2 = u_xlat16_3.yyyy * u_xlat16_1;
    u_xlat16_1.x = (-u_xlat16_1.w) * u_xlat16_3.y + 1.0;
    u_xlat0 = u_xlat0 * u_xlat16_1.xxxx + u_xlat16_2;
    u_xlat4.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat4.xy = u_xlat4.xy + -abs(vs_TEXCOORD2.xy);
    u_xlat4.xy = u_xlat4.xy * vs_TEXCOORD2.zw;
    u_xlat4.xy = clamp(u_xlat4.xy, 0.0, 1.0);
    u_xlat16_1.x = u_xlat4.y * u_xlat4.x;
    u_xlat16_0 = u_xlat0 * u_xlat16_1.xxxx;
    u_xlat0 = u_xlat16_0 * vs_TEXCOORD3.zzzz;
    SV_Target0 = u_xlat0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
"// 5080 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "OUTLINE_ON" "STEREO_MULTIVIEW_ON" "UNDERLAY_ON" "UNITY_UI_CLIP_RECT" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ScreenParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _FaceColor;
uniform 	float _FaceDilate;
uniform 	float _OutlineSoftness;
uniform 	mediump vec4 _OutlineColor;
uniform 	float _OutlineWidth;
uniform 	float _UnderlayOffsetX;
uniform 	float _UnderlayOffsetY;
uniform 	float _UnderlayDilate;
uniform 	float _UnderlaySoftness;
uniform 	float _WeightNormal;
uniform 	float _WeightBold;
uniform 	float _ScaleRatioA;
uniform 	float _ScaleRatioC;
uniform 	float _VertexOffsetX;
uniform 	float _VertexOffsetY;
uniform 	vec4 _ClipRect;
uniform 	float _MaskSoftnessX;
uniform 	float _MaskSoftnessY;
uniform 	float _TextureWidth;
uniform 	float _TextureHeight;
uniform 	float _GradientScale;
uniform 	float _ScaleX;
uniform 	float _ScaleY;
uniform 	float _PerspectiveFilter;
uniform 	float _Sharpness;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
uniform 	int _UIVertexColorAlwaysGammaSpace;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
flat out highp uint vs_BLENDINDICES0;
out mediump vec4 vs_COLOR0;
out mediump vec4 vs_COLOR1;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_TEXCOORD1;
out mediump vec4 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out mediump vec2 vs_TEXCOORD4;
vec4 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
vec2 u_xlat3;
vec4 u_xlat4;
mediump vec4 u_xlat16_5;
vec4 u_xlat6;
mediump vec4 u_xlat16_6;
vec4 u_xlat7;
mediump vec4 u_xlat16_7;
vec4 u_xlat8;
vec2 u_xlat9;
vec3 u_xlat12;
bvec3 u_xlatb12;
vec2 u_xlat20;
vec2 u_xlat21;
float u_xlat27;
int u_xlati27;
bool u_xlatb27;
float u_xlat29;
float u_xlat31;
uint u_xlatu31;
void main()
{
    u_xlatb0 = 0.0>=in_TEXCOORD0.w;
    u_xlat0.x = u_xlatb0 ? 1.0 : float(0.0);
    u_xlat9.xy = in_POSITION0.xy + vec2(_VertexOffsetX, _VertexOffsetY);
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat9.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat9.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat1.zzzz + u_xlat2;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)] * u_xlat1.wwww + u_xlat2;
    u_xlat2.xy = _ScreenParams.yy * hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati27 + 1)].xy;
    u_xlat2.xy = hlslcc_mtx4x4unity_StereoMatrixP[u_xlati27].xy * _ScreenParams.xx + u_xlat2.xy;
    u_xlat2.xy = abs(u_xlat2.xy) * vec2(_ScaleX, _ScaleY);
    u_xlat2.xy = u_xlat1.ww / u_xlat2.xy;
    u_xlat20.x = dot(u_xlat2.xy, u_xlat2.xy);
    u_xlat20.x = inversesqrt(u_xlat20.x);
    u_xlat29 = abs(in_TEXCOORD0.w) * _GradientScale;
    u_xlat3.x = _Sharpness + 1.0;
    u_xlat29 = u_xlat29 * u_xlat3.x;
    u_xlat3.x = u_xlat29 * u_xlat20.x;
    u_xlatb27 = 0.0==hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati27 + 3)].w;
    if(u_xlatb27){
        u_xlat27 = (-_PerspectiveFilter) + 1.0;
        u_xlat27 = u_xlat27 * abs(u_xlat3.x);
        u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
        u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
        u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
        u_xlat12.x = dot(u_xlat4.xyz, u_xlat4.xyz);
        u_xlat12.x = inversesqrt(u_xlat12.x);
        u_xlat12.xyz = u_xlat12.xxx * u_xlat4.xyz;
        u_xlat4.xyz = u_xlat9.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat9.xxx + u_xlat4.xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat4.xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat4.xyz;
        u_xlatu31 = gl_ViewID_OVR;
        u_xlat4.xyz = (-u_xlat4.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu31)].xyz;
        u_xlat31 = dot(u_xlat4.xyz, u_xlat4.xyz);
        u_xlat31 = inversesqrt(u_xlat31);
        u_xlat4.xyz = vec3(u_xlat31) * u_xlat4.xyz;
        u_xlat12.x = dot(u_xlat12.xyz, u_xlat4.xyz);
        u_xlat20.x = u_xlat20.x * u_xlat29 + (-u_xlat27);
        u_xlat3.x = abs(u_xlat12.x) * u_xlat20.x + u_xlat27;
    }
    u_xlat27 = (-_WeightNormal) + _WeightBold;
    u_xlat0.x = u_xlat0.x * u_xlat27 + _WeightNormal;
    u_xlat0.x = u_xlat0.x * 0.25 + _FaceDilate;
    u_xlat0.x = u_xlat0.x * _ScaleRatioA;
    u_xlat27 = _OutlineSoftness * _ScaleRatioA;
    u_xlat27 = u_xlat27 * u_xlat3.x + 1.0;
    u_xlat4.x = u_xlat3.x / u_xlat27;
    u_xlat0.x = (-u_xlat0.x) * 0.5 + 0.5;
    u_xlat4.w = u_xlat0.x * u_xlat4.x + -0.5;
    u_xlat27 = _OutlineWidth * _ScaleRatioA;
    u_xlat27 = u_xlat4.x * u_xlat27;
    u_xlat16_5.xyz = in_COLOR0.xyz * vec3(0.0849710032, 0.0849710032, 0.0849710032) + vec3(-0.000163029006, -0.000163029006, -0.000163029006);
    u_xlat16_6.xyz = in_COLOR0.xyz * vec3(0.265884995, 0.265884995, 0.265884995) + vec3(0.736584008, 0.736584008, 0.736584008);
    u_xlat16_6.xyz = in_COLOR0.xyz * u_xlat16_6.xyz + vec3(-0.00980184041, -0.00980184041, -0.00980184041);
    u_xlat16_6.xyz = in_COLOR0.xyz * u_xlat16_6.xyz + vec3(0.00319697009, 0.00319697009, 0.00319697009);
    u_xlatb12.xyz = lessThan(in_COLOR0.xyzz, vec4(0.0725490004, 0.0725490004, 0.0725490004, 0.0725490004)).xyz;
    {
        vec4 hlslcc_movcTemp = u_xlat16_5;
        hlslcc_movcTemp.x = (u_xlatb12.x) ? u_xlat16_5.x : u_xlat16_6.x;
        hlslcc_movcTemp.y = (u_xlatb12.y) ? u_xlat16_5.y : u_xlat16_6.y;
        hlslcc_movcTemp.z = (u_xlatb12.z) ? u_xlat16_5.z : u_xlat16_6.z;
        u_xlat16_5 = hlslcc_movcTemp;
    }
    u_xlat16_5.xyz = (int(_UIVertexColorAlwaysGammaSpace) != 0) ? u_xlat16_5.xyz : in_COLOR0.xyz;
    u_xlat16_5.w = 1.0;
    u_xlat16_6 = u_xlat16_5 * _FaceColor;
    u_xlat16_5.xyz = u_xlat16_6.www * u_xlat16_6.xyz;
    u_xlat16_7.xyz = _OutlineColor.www * _OutlineColor.xyz;
    u_xlat20.x = min(u_xlat27, 1.0);
    u_xlat20.x = sqrt(u_xlat20.x);
    u_xlat8.xyz = (-u_xlat16_5.xyz);
    u_xlat8.w = (-u_xlat16_6.w);
    u_xlat16_7.w = _OutlineColor.w;
    u_xlat7 = u_xlat16_7 + u_xlat8;
    u_xlat7 = u_xlat20.xxxx * u_xlat7;
    u_xlat6.xyz = u_xlat16_6.xyz * u_xlat16_6.www + u_xlat7.xyz;
    u_xlat6.w = u_xlat16_5.w * _FaceColor.w + u_xlat7.w;
    u_xlat7 = vec4(_UnderlaySoftness, _UnderlayDilate, _UnderlayOffsetX, _UnderlayOffsetY) * vec4(vec4(_ScaleRatioC, _ScaleRatioC, _ScaleRatioC, _ScaleRatioC));
    u_xlat20.x = u_xlat7.x * u_xlat3.x + 1.0;
    u_xlat3.x = u_xlat3.x / u_xlat20.x;
    u_xlat0.x = u_xlat0.x * u_xlat3.x + -0.5;
    u_xlat20.x = u_xlat3.x * u_xlat7.y;
    u_xlat3.y = (-u_xlat20.x) * 0.5 + u_xlat0.x;
    u_xlat20.xy = (-u_xlat7.zw) * vec2(_GradientScale);
    u_xlat20.xy = u_xlat20.xy / vec2(_TextureWidth, _TextureHeight);
    u_xlat7 = max(_ClipRect, vec4(-2e+10, -2e+10, -2e+10, -2e+10));
    u_xlat7 = min(u_xlat7, vec4(2e+10, 2e+10, 2e+10, 2e+10));
    u_xlat21.xy = u_xlat9.xy + (-u_xlat7.xy);
    u_xlat8.xy = (-u_xlat7.xy) + u_xlat7.zw;
    vs_TEXCOORD0.zw = u_xlat21.xy / u_xlat8.xy;
    u_xlat4.y = (-u_xlat27) * 0.5 + u_xlat4.w;
    u_xlat4.z = u_xlat27 * 0.5 + u_xlat4.w;
    u_xlat0.xw = max(vec2(_MaskSoftnessX, _MaskSoftnessY), vec2(_UIMaskSoftnessX, _UIMaskSoftnessY));
    u_xlat9.xy = u_xlat9.xy * vec2(2.0, 2.0) + (-u_xlat7.xy);
    u_xlat7.xy = (-u_xlat7.zw) + u_xlat9.xy;
    u_xlat0.xy = u_xlat0.xw * vec2(0.25, 0.25) + u_xlat2.xy;
    u_xlat7.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    vs_TEXCOORD3.xy = u_xlat20.xy + in_TEXCOORD0.xy;
    gl_Position = u_xlat1;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    vs_COLOR0.w = _FaceColor.w;
    vs_COLOR0.xyz = u_xlat16_5.xyz;
    vs_COLOR1 = u_xlat6;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1 = u_xlat4;
    vs_TEXCOORD2 = u_xlat7;
    vs_TEXCOORD3.z = in_COLOR0.w;
    vs_TEXCOORD3.w = 0.0;
    vs_TEXCOORD4.xy = u_xlat3.xy;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	mediump vec4 _UnderlayColor;
uniform 	vec4 _ClipRect;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in mediump  vec4 vs_COLOR1;
in highp  vec4 vs_TEXCOORD0;
in mediump  vec4 vs_TEXCOORD1;
in mediump  vec4 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in mediump  vec2 vs_TEXCOORD4;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
mediump vec4 u_xlat16_1;
mediump vec4 u_xlat16_2;
mediump vec2 u_xlat16_3;
vec2 u_xlat4;
void main()
{
    u_xlat16_0.x = texture(_MainTex, vs_TEXCOORD3.xy).w;
    u_xlat16_1.x = u_xlat16_0.x * vs_TEXCOORD4.x + (-vs_TEXCOORD4.y);
    u_xlat16_1.x = clamp(u_xlat16_1.x, 0.0, 1.0);
    u_xlat16_0.xyz = _UnderlayColor.www * _UnderlayColor.xyz;
    u_xlat16_0.w = _UnderlayColor.w;
    u_xlat0 = u_xlat16_1.xxxx * u_xlat16_0;
    u_xlat16_1 = vs_COLOR0 + (-vs_COLOR1);
    u_xlat16_2.x = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat16_3.xy = u_xlat16_2.xx * vs_TEXCOORD1.xx + (-vs_TEXCOORD1.zy);
    u_xlat16_3.xy = clamp(u_xlat16_3.xy, 0.0, 1.0);
    u_xlat16_1 = u_xlat16_3.xxxx * u_xlat16_1 + vs_COLOR1;
    u_xlat16_2 = u_xlat16_3.yyyy * u_xlat16_1;
    u_xlat16_1.x = (-u_xlat16_1.w) * u_xlat16_3.y + 1.0;
    u_xlat0 = u_xlat0 * u_xlat16_1.xxxx + u_xlat16_2;
    u_xlat4.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat4.xy = u_xlat4.xy + -abs(vs_TEXCOORD2.xy);
    u_xlat4.xy = u_xlat4.xy * vs_TEXCOORD2.zw;
    u_xlat4.xy = clamp(u_xlat4.xy, 0.0, 1.0);
    u_xlat16_1.x = u_xlat4.y * u_xlat4.x;
    u_xlat16_0 = u_xlat0 * u_xlat16_1.xxxx;
    u_xlat0 = u_xlat16_0 * vs_TEXCOORD3.zzzz;
    SV_Target0 = u_xlat0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" }
"// 5468 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "UNITY_UI_ALPHACLIP" "UNITY_UI_CLIP_RECT" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ScreenParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _FaceColor;
uniform 	float _FaceDilate;
uniform 	float _OutlineSoftness;
uniform 	mediump vec4 _OutlineColor;
uniform 	float _OutlineWidth;
uniform 	float _WeightNormal;
uniform 	float _WeightBold;
uniform 	float _ScaleRatioA;
uniform 	float _VertexOffsetX;
uniform 	float _VertexOffsetY;
uniform 	vec4 _ClipRect;
uniform 	float _MaskSoftnessX;
uniform 	float _MaskSoftnessY;
uniform 	float _GradientScale;
uniform 	float _ScaleX;
uniform 	float _ScaleY;
uniform 	float _PerspectiveFilter;
uniform 	float _Sharpness;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
uniform 	int _UIVertexColorAlwaysGammaSpace;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
mediump vec4 vs_COLOR1;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_TEXCOORD1;
out mediump vec4 vs_TEXCOORD2;
vec2 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec3 u_xlatb2;
vec4 u_xlat3;
mediump vec4 u_xlat16_3;
vec4 u_xlat4;
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
float u_xlat6;
float u_xlat12;
vec2 u_xlat13;
float u_xlat18;
bool u_xlatb18;
float u_xlat19;
void main()
{
    u_xlat0.xy = in_POSITION0.xy + vec2(_VertexOffsetX, _VertexOffsetY);
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat2 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlat1.xyz = (-u_xlat1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat3 = u_xlat2.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat2.xxxx + u_xlat3;
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat2.zzzz + u_xlat3;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat2.wwww + u_xlat3;
    gl_Position = u_xlat2;
    u_xlat16_4.xyz = in_COLOR0.xyz * vec3(0.265884995, 0.265884995, 0.265884995) + vec3(0.736584008, 0.736584008, 0.736584008);
    u_xlat16_4.xyz = in_COLOR0.xyz * u_xlat16_4.xyz + vec3(-0.00980184041, -0.00980184041, -0.00980184041);
    u_xlat16_4.xyz = in_COLOR0.xyz * u_xlat16_4.xyz + vec3(0.00319697009, 0.00319697009, 0.00319697009);
    u_xlat16_5.xyz = in_COLOR0.xyz * vec3(0.0849710032, 0.0849710032, 0.0849710032) + vec3(-0.000163029006, -0.000163029006, -0.000163029006);
    u_xlatb2.xyz = lessThan(in_COLOR0.xyzx, vec4(0.0725490004, 0.0725490004, 0.0725490004, 0.0)).xyz;
    {
        vec3 hlslcc_movcTemp = u_xlat16_4;
        hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16_5.x : u_xlat16_4.x;
        hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16_5.y : u_xlat16_4.y;
        hlslcc_movcTemp.z = (u_xlatb2.z) ? u_xlat16_5.z : u_xlat16_4.z;
        u_xlat16_4 = hlslcc_movcTemp;
    }
    u_xlat16_3.xyz = (int(_UIVertexColorAlwaysGammaSpace) != 0) ? u_xlat16_4.xyz : in_COLOR0.xyz;
    u_xlat16_3.w = in_COLOR0.w;
    u_xlat16_3 = u_xlat16_3 * _FaceColor;
    u_xlat16_3.xyz = u_xlat16_3.www * u_xlat16_3.xyz;
    vs_COLOR0 = u_xlat16_3;
    u_xlat12 = in_COLOR0.w * _OutlineColor.w;
    u_xlat4.xyz = _OutlineColor.xyz * vec3(u_xlat12) + (-u_xlat16_3.xyz);
    u_xlat4.w = _OutlineColor.w * in_COLOR0.w + (-u_xlat16_3.w);
    u_xlat12 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat12 = inversesqrt(u_xlat12);
    u_xlat1.xyz = vec3(u_xlat12) * u_xlat1.xyz;
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat12 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat12 = inversesqrt(u_xlat12);
    u_xlat2.xyz = vec3(u_xlat12) * u_xlat2.xyz;
    u_xlat12 = dot(u_xlat2.xyz, u_xlat1.xyz);
    u_xlat1.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat1.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat1.xy;
    u_xlat1.xy = abs(u_xlat1.xy) * vec2(_ScaleX, _ScaleY);
    u_xlat1.xy = u_xlat2.ww / u_xlat1.xy;
    u_xlat18 = dot(u_xlat1.xy, u_xlat1.xy);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat13.x = abs(in_TEXCOORD0.w) * _GradientScale;
    u_xlat19 = _Sharpness + 1.0;
    u_xlat13.x = u_xlat19 * u_xlat13.x;
    u_xlat19 = u_xlat18 * u_xlat13.x;
    u_xlat2.x = (-_PerspectiveFilter) + 1.0;
    u_xlat2.x = abs(u_xlat19) * u_xlat2.x;
    u_xlat18 = u_xlat18 * u_xlat13.x + (-u_xlat2.x);
    u_xlat12 = abs(u_xlat12) * u_xlat18 + u_xlat2.x;
    u_xlatb18 = hlslcc_mtx4x4glstate_matrix_projection[3].w==0.0;
    u_xlat12 = (u_xlatb18) ? u_xlat12 : u_xlat19;
    u_xlat18 = _OutlineSoftness * _ScaleRatioA;
    u_xlat18 = u_xlat18 * u_xlat12 + 1.0;
    u_xlat2.x = u_xlat12 / u_xlat18;
    u_xlat12 = _OutlineWidth * _ScaleRatioA;
    u_xlat12 = u_xlat2.x * u_xlat12;
    u_xlat18 = min(u_xlat12, 1.0);
    u_xlat18 = sqrt(u_xlat18);
    u_xlat3 = vec4(u_xlat18) * u_xlat4 + u_xlat16_3;
    vs_COLOR1 = u_xlat3;
    u_xlat3 = max(_ClipRect, vec4(-2e+10, -2e+10, -2e+10, -2e+10));
    u_xlat3 = min(u_xlat3, vec4(2e+10, 2e+10, 2e+10, 2e+10));
    u_xlat13.xy = u_xlat0.xy + (-u_xlat3.xy);
    u_xlat0.xy = u_xlat0.xy * vec2(2.0, 2.0) + (-u_xlat3.xy);
    u_xlat4.xy = (-u_xlat3.zw) + u_xlat0.xy;
    u_xlat0.xy = (-u_xlat3.xy) + u_xlat3.zw;
    vs_TEXCOORD0.zw = u_xlat13.xy / u_xlat0.xy;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlatb0 = 0.0>=in_TEXCOORD0.w;
    u_xlat0.x = u_xlatb0 ? 1.0 : float(0.0);
    u_xlat6 = (-_WeightNormal) + _WeightBold;
    u_xlat0.x = u_xlat0.x * u_xlat6 + _WeightNormal;
    u_xlat0.x = u_xlat0.x * 0.25 + _FaceDilate;
    u_xlat0.x = u_xlat0.x * _ScaleRatioA;
    u_xlat0.x = (-u_xlat0.x) * 0.5 + 0.5;
    u_xlat2.w = u_xlat0.x * u_xlat2.x + -0.5;
    u_xlat2.y = (-u_xlat12) * 0.5 + u_xlat2.w;
    u_xlat2.z = u_xlat12 * 0.5 + u_xlat2.w;
    vs_TEXCOORD1 = u_xlat2;
    u_xlat0.xy = max(vec2(_MaskSoftnessX, _MaskSoftnessY), vec2(_UIMaskSoftnessX, _UIMaskSoftnessY));
    u_xlat0.xy = u_xlat0.xy * vec2(0.25, 0.25) + u_xlat1.xy;
    u_xlat4.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    vs_TEXCOORD2 = u_xlat4;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ClipRect;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in highp  vec4 vs_TEXCOORD0;
in mediump  vec4 vs_TEXCOORD1;
in mediump  vec4 vs_TEXCOORD2;
layout(location = 0) out mediump vec4 SV_Target0;
vec2 u_xlat0;
mediump vec4 u_xlat16_0;
mediump float u_xlat16_1;
bool u_xlatb2;
mediump float u_xlat16_4;
void main()
{
    u_xlat0.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat0.xy = u_xlat0.xy + -abs(vs_TEXCOORD2.xy);
    u_xlat0.xy = u_xlat0.xy * vs_TEXCOORD2.zw;
    u_xlat0.xy = clamp(u_xlat0.xy, 0.0, 1.0);
    u_xlat16_1 = u_xlat0.y * u_xlat0.x;
    u_xlat16_0.x = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat16_4 = u_xlat16_0.x * vs_TEXCOORD1.x + (-vs_TEXCOORD1.w);
    u_xlat16_4 = clamp(u_xlat16_4, 0.0, 1.0);
    u_xlat16_0 = vec4(u_xlat16_4) * vs_COLOR0;
    u_xlat16_4 = u_xlat16_0.w * u_xlat16_1 + -0.00100000005;
    u_xlat16_0 = vec4(u_xlat16_1) * u_xlat16_0;
    SV_Target0 = u_xlat16_0;
    u_xlatb2 = u_xlat16_4<0.0;
    if(u_xlatb2){discard;}
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "OUTLINE_ON" }
"// 5210 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" "UNITY_UI_ALPHACLIP" "UNITY_UI_CLIP_RECT" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ScreenParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _FaceColor;
uniform 	float _FaceDilate;
uniform 	float _OutlineSoftness;
uniform 	mediump vec4 _OutlineColor;
uniform 	float _OutlineWidth;
uniform 	float _WeightNormal;
uniform 	float _WeightBold;
uniform 	float _ScaleRatioA;
uniform 	float _VertexOffsetX;
uniform 	float _VertexOffsetY;
uniform 	vec4 _ClipRect;
uniform 	float _MaskSoftnessX;
uniform 	float _MaskSoftnessY;
uniform 	float _GradientScale;
uniform 	float _ScaleX;
uniform 	float _ScaleY;
uniform 	float _PerspectiveFilter;
uniform 	float _Sharpness;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
uniform 	int _UIVertexColorAlwaysGammaSpace;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
flat out highp uint vs_BLENDINDICES0;
out mediump vec4 vs_COLOR0;
mediump vec4 vs_COLOR1;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_TEXCOORD1;
out mediump vec4 vs_TEXCOORD2;
vec4 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec3 u_xlat4;
mediump vec4 u_xlat16_4;
bvec3 u_xlatb4;
vec4 u_xlat5;
mediump vec3 u_xlat16_5;
vec4 u_xlat6;
mediump vec3 u_xlat16_6;
vec2 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat11;
vec2 u_xlat18;
float u_xlat24;
int u_xlati24;
bool u_xlatb24;
float u_xlat26;
float u_xlat28;
uint u_xlatu28;
void main()
{
    u_xlatb0 = 0.0>=in_TEXCOORD0.w;
    u_xlat0.x = u_xlatb0 ? 1.0 : float(0.0);
    u_xlat8.xy = in_POSITION0.xy + vec2(_VertexOffsetX, _VertexOffsetY);
    u_xlati24 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat8.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat8.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati24] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 2)] * u_xlat1.zzzz + u_xlat2;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 3)] * u_xlat1.wwww + u_xlat2;
    u_xlat2.xy = _ScreenParams.yy * hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati24 + 1)].xy;
    u_xlat2.xy = hlslcc_mtx4x4unity_StereoMatrixP[u_xlati24].xy * _ScreenParams.xx + u_xlat2.xy;
    u_xlat2.xy = abs(u_xlat2.xy) * vec2(_ScaleX, _ScaleY);
    u_xlat2.xy = u_xlat1.ww / u_xlat2.xy;
    u_xlat18.x = dot(u_xlat2.xy, u_xlat2.xy);
    u_xlat18.x = inversesqrt(u_xlat18.x);
    u_xlat26 = abs(in_TEXCOORD0.w) * _GradientScale;
    u_xlat3.x = _Sharpness + 1.0;
    u_xlat26 = u_xlat26 * u_xlat3.x;
    u_xlat3.x = u_xlat26 * u_xlat18.x;
    u_xlatb24 = 0.0==hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati24 + 3)].w;
    if(u_xlatb24){
        u_xlat24 = (-_PerspectiveFilter) + 1.0;
        u_xlat24 = u_xlat24 * abs(u_xlat3.x);
        u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
        u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
        u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
        u_xlat11.x = dot(u_xlat4.xyz, u_xlat4.xyz);
        u_xlat11.x = inversesqrt(u_xlat11.x);
        u_xlat11.xyz = u_xlat11.xxx * u_xlat4.xyz;
        u_xlat4.xyz = u_xlat8.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat8.xxx + u_xlat4.xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat4.xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat4.xyz;
        u_xlatu28 = gl_ViewID_OVR;
        u_xlat4.xyz = (-u_xlat4.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu28)].xyz;
        u_xlat28 = dot(u_xlat4.xyz, u_xlat4.xyz);
        u_xlat28 = inversesqrt(u_xlat28);
        u_xlat4.xyz = vec3(u_xlat28) * u_xlat4.xyz;
        u_xlat11.x = dot(u_xlat11.xyz, u_xlat4.xyz);
        u_xlat18.x = u_xlat18.x * u_xlat26 + (-u_xlat24);
        u_xlat3.x = abs(u_xlat11.x) * u_xlat18.x + u_xlat24;
    }
    u_xlat24 = (-_WeightNormal) + _WeightBold;
    u_xlat0.x = u_xlat0.x * u_xlat24 + _WeightNormal;
    u_xlat0.x = u_xlat0.x * 0.25 + _FaceDilate;
    u_xlat0.x = u_xlat0.x * _ScaleRatioA;
    u_xlat24 = _OutlineSoftness * _ScaleRatioA;
    u_xlat24 = u_xlat24 * u_xlat3.x + 1.0;
    u_xlat3.x = u_xlat3.x / u_xlat24;
    u_xlat0.x = (-u_xlat0.x) * 0.5 + 0.5;
    u_xlat3.w = u_xlat0.x * u_xlat3.x + -0.5;
    u_xlat0.x = _OutlineWidth * _ScaleRatioA;
    u_xlat0.x = u_xlat3.x * u_xlat0.x;
    u_xlat16_5.xyz = in_COLOR0.xyz * vec3(0.0849710032, 0.0849710032, 0.0849710032) + vec3(-0.000163029006, -0.000163029006, -0.000163029006);
    u_xlat16_6.xyz = in_COLOR0.xyz * vec3(0.265884995, 0.265884995, 0.265884995) + vec3(0.736584008, 0.736584008, 0.736584008);
    u_xlat16_6.xyz = in_COLOR0.xyz * u_xlat16_6.xyz + vec3(-0.00980184041, -0.00980184041, -0.00980184041);
    u_xlat16_6.xyz = in_COLOR0.xyz * u_xlat16_6.xyz + vec3(0.00319697009, 0.00319697009, 0.00319697009);
    u_xlatb4.xyz = lessThan(in_COLOR0.xyzx, vec4(0.0725490004, 0.0725490004, 0.0725490004, 0.0)).xyz;
    {
        vec3 hlslcc_movcTemp = u_xlat16_5;
        hlslcc_movcTemp.x = (u_xlatb4.x) ? u_xlat16_5.x : u_xlat16_6.x;
        hlslcc_movcTemp.y = (u_xlatb4.y) ? u_xlat16_5.y : u_xlat16_6.y;
        hlslcc_movcTemp.z = (u_xlatb4.z) ? u_xlat16_5.z : u_xlat16_6.z;
        u_xlat16_5 = hlslcc_movcTemp;
    }
    u_xlat16_4.xyz = (int(_UIVertexColorAlwaysGammaSpace) != 0) ? u_xlat16_5.xyz : in_COLOR0.xyz;
    u_xlat16_4.w = in_COLOR0.w;
    u_xlat16_4 = u_xlat16_4 * _FaceColor;
    u_xlat16_4.xyz = u_xlat16_4.www * u_xlat16_4.xyz;
    u_xlat24 = in_COLOR0.w * _OutlineColor.w;
    u_xlat18.x = min(u_xlat0.x, 1.0);
    u_xlat18.x = sqrt(u_xlat18.x);
    u_xlat5.xyz = _OutlineColor.xyz * vec3(u_xlat24) + (-u_xlat16_4.xyz);
    u_xlat5.w = _OutlineColor.w * in_COLOR0.w + (-u_xlat16_4.w);
    u_xlat5 = u_xlat18.xxxx * u_xlat5 + u_xlat16_4;
    u_xlat6 = max(_ClipRect, vec4(-2e+10, -2e+10, -2e+10, -2e+10));
    u_xlat6 = min(u_xlat6, vec4(2e+10, 2e+10, 2e+10, 2e+10));
    u_xlat18.xy = u_xlat8.xy + (-u_xlat6.xy);
    u_xlat7.xy = (-u_xlat6.xy) + u_xlat6.zw;
    vs_TEXCOORD0.zw = u_xlat18.xy / u_xlat7.xy;
    u_xlat3.y = (-u_xlat0.x) * 0.5 + u_xlat3.w;
    u_xlat3.z = u_xlat0.x * 0.5 + u_xlat3.w;
    u_xlat0.xw = max(vec2(_MaskSoftnessX, _MaskSoftnessY), vec2(_UIMaskSoftnessX, _UIMaskSoftnessY));
    u_xlat8.xy = u_xlat8.xy * vec2(2.0, 2.0) + (-u_xlat6.xy);
    u_xlat6.xy = (-u_xlat6.zw) + u_xlat8.xy;
    u_xlat0.xy = u_xlat0.xw * vec2(0.25, 0.25) + u_xlat2.xy;
    u_xlat6.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    gl_Position = u_xlat1;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    vs_COLOR0 = u_xlat16_4;
    vs_COLOR1 = u_xlat5;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1 = u_xlat3;
    vs_TEXCOORD2 = u_xlat6;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ClipRect;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in highp  vec4 vs_TEXCOORD0;
in mediump  vec4 vs_TEXCOORD1;
in mediump  vec4 vs_TEXCOORD2;
layout(location = 0) out mediump vec4 SV_Target0;
vec2 u_xlat0;
mediump vec4 u_xlat16_0;
mediump float u_xlat16_1;
bool u_xlatb2;
mediump float u_xlat16_4;
void main()
{
    u_xlat0.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat0.xy = u_xlat0.xy + -abs(vs_TEXCOORD2.xy);
    u_xlat0.xy = u_xlat0.xy * vs_TEXCOORD2.zw;
    u_xlat0.xy = clamp(u_xlat0.xy, 0.0, 1.0);
    u_xlat16_1 = u_xlat0.y * u_xlat0.x;
    u_xlat16_0.x = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat16_4 = u_xlat16_0.x * vs_TEXCOORD1.x + (-vs_TEXCOORD1.w);
    u_xlat16_4 = clamp(u_xlat16_4, 0.0, 1.0);
    u_xlat16_0 = vec4(u_xlat16_4) * vs_COLOR0;
    u_xlat16_4 = u_xlat16_0.w * u_xlat16_1 + -0.00100000005;
    u_xlat16_0 = vec4(u_xlat16_1) * u_xlat16_0;
    SV_Target0 = u_xlat16_0;
    u_xlatb2 = u_xlat16_4<0.0;
    if(u_xlatb2){discard;}
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "OUTLINE_ON" "STEREO_MULTIVIEW_ON" }
"// 5598 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "OUTLINE_ON" "UNITY_UI_ALPHACLIP" "UNITY_UI_CLIP_RECT" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ScreenParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _FaceColor;
uniform 	float _FaceDilate;
uniform 	float _OutlineSoftness;
uniform 	mediump vec4 _OutlineColor;
uniform 	float _OutlineWidth;
uniform 	float _WeightNormal;
uniform 	float _WeightBold;
uniform 	float _ScaleRatioA;
uniform 	float _VertexOffsetX;
uniform 	float _VertexOffsetY;
uniform 	vec4 _ClipRect;
uniform 	float _MaskSoftnessX;
uniform 	float _MaskSoftnessY;
uniform 	float _GradientScale;
uniform 	float _ScaleX;
uniform 	float _ScaleY;
uniform 	float _PerspectiveFilter;
uniform 	float _Sharpness;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
uniform 	int _UIVertexColorAlwaysGammaSpace;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out mediump vec4 vs_COLOR1;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_TEXCOORD1;
out mediump vec4 vs_TEXCOORD2;
vec2 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec3 u_xlatb2;
vec4 u_xlat3;
mediump vec4 u_xlat16_3;
vec4 u_xlat4;
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
float u_xlat6;
float u_xlat12;
vec2 u_xlat13;
float u_xlat18;
bool u_xlatb18;
float u_xlat19;
void main()
{
    u_xlat0.xy = in_POSITION0.xy + vec2(_VertexOffsetX, _VertexOffsetY);
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat2 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlat1.xyz = (-u_xlat1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat3 = u_xlat2.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat2.xxxx + u_xlat3;
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat2.zzzz + u_xlat3;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat2.wwww + u_xlat3;
    gl_Position = u_xlat2;
    u_xlat16_4.xyz = in_COLOR0.xyz * vec3(0.265884995, 0.265884995, 0.265884995) + vec3(0.736584008, 0.736584008, 0.736584008);
    u_xlat16_4.xyz = in_COLOR0.xyz * u_xlat16_4.xyz + vec3(-0.00980184041, -0.00980184041, -0.00980184041);
    u_xlat16_4.xyz = in_COLOR0.xyz * u_xlat16_4.xyz + vec3(0.00319697009, 0.00319697009, 0.00319697009);
    u_xlat16_5.xyz = in_COLOR0.xyz * vec3(0.0849710032, 0.0849710032, 0.0849710032) + vec3(-0.000163029006, -0.000163029006, -0.000163029006);
    u_xlatb2.xyz = lessThan(in_COLOR0.xyzx, vec4(0.0725490004, 0.0725490004, 0.0725490004, 0.0)).xyz;
    {
        vec3 hlslcc_movcTemp = u_xlat16_4;
        hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16_5.x : u_xlat16_4.x;
        hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16_5.y : u_xlat16_4.y;
        hlslcc_movcTemp.z = (u_xlatb2.z) ? u_xlat16_5.z : u_xlat16_4.z;
        u_xlat16_4 = hlslcc_movcTemp;
    }
    u_xlat16_3.xyz = (int(_UIVertexColorAlwaysGammaSpace) != 0) ? u_xlat16_4.xyz : in_COLOR0.xyz;
    u_xlat16_3.w = in_COLOR0.w;
    u_xlat16_3 = u_xlat16_3 * _FaceColor;
    u_xlat16_3.xyz = u_xlat16_3.www * u_xlat16_3.xyz;
    vs_COLOR0 = u_xlat16_3;
    u_xlat12 = in_COLOR0.w * _OutlineColor.w;
    u_xlat4.xyz = _OutlineColor.xyz * vec3(u_xlat12) + (-u_xlat16_3.xyz);
    u_xlat4.w = _OutlineColor.w * in_COLOR0.w + (-u_xlat16_3.w);
    u_xlat12 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat12 = inversesqrt(u_xlat12);
    u_xlat1.xyz = vec3(u_xlat12) * u_xlat1.xyz;
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat12 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat12 = inversesqrt(u_xlat12);
    u_xlat2.xyz = vec3(u_xlat12) * u_xlat2.xyz;
    u_xlat12 = dot(u_xlat2.xyz, u_xlat1.xyz);
    u_xlat1.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat1.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat1.xy;
    u_xlat1.xy = abs(u_xlat1.xy) * vec2(_ScaleX, _ScaleY);
    u_xlat1.xy = u_xlat2.ww / u_xlat1.xy;
    u_xlat18 = dot(u_xlat1.xy, u_xlat1.xy);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat13.x = abs(in_TEXCOORD0.w) * _GradientScale;
    u_xlat19 = _Sharpness + 1.0;
    u_xlat13.x = u_xlat19 * u_xlat13.x;
    u_xlat19 = u_xlat18 * u_xlat13.x;
    u_xlat2.x = (-_PerspectiveFilter) + 1.0;
    u_xlat2.x = abs(u_xlat19) * u_xlat2.x;
    u_xlat18 = u_xlat18 * u_xlat13.x + (-u_xlat2.x);
    u_xlat12 = abs(u_xlat12) * u_xlat18 + u_xlat2.x;
    u_xlatb18 = hlslcc_mtx4x4glstate_matrix_projection[3].w==0.0;
    u_xlat12 = (u_xlatb18) ? u_xlat12 : u_xlat19;
    u_xlat18 = _OutlineSoftness * _ScaleRatioA;
    u_xlat18 = u_xlat18 * u_xlat12 + 1.0;
    u_xlat2.x = u_xlat12 / u_xlat18;
    u_xlat12 = _OutlineWidth * _ScaleRatioA;
    u_xlat12 = u_xlat2.x * u_xlat12;
    u_xlat18 = min(u_xlat12, 1.0);
    u_xlat18 = sqrt(u_xlat18);
    u_xlat3 = vec4(u_xlat18) * u_xlat4 + u_xlat16_3;
    vs_COLOR1 = u_xlat3;
    u_xlat3 = max(_ClipRect, vec4(-2e+10, -2e+10, -2e+10, -2e+10));
    u_xlat3 = min(u_xlat3, vec4(2e+10, 2e+10, 2e+10, 2e+10));
    u_xlat13.xy = u_xlat0.xy + (-u_xlat3.xy);
    u_xlat0.xy = u_xlat0.xy * vec2(2.0, 2.0) + (-u_xlat3.xy);
    u_xlat4.xy = (-u_xlat3.zw) + u_xlat0.xy;
    u_xlat0.xy = (-u_xlat3.xy) + u_xlat3.zw;
    vs_TEXCOORD0.zw = u_xlat13.xy / u_xlat0.xy;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlatb0 = 0.0>=in_TEXCOORD0.w;
    u_xlat0.x = u_xlatb0 ? 1.0 : float(0.0);
    u_xlat6 = (-_WeightNormal) + _WeightBold;
    u_xlat0.x = u_xlat0.x * u_xlat6 + _WeightNormal;
    u_xlat0.x = u_xlat0.x * 0.25 + _FaceDilate;
    u_xlat0.x = u_xlat0.x * _ScaleRatioA;
    u_xlat0.x = (-u_xlat0.x) * 0.5 + 0.5;
    u_xlat2.w = u_xlat0.x * u_xlat2.x + -0.5;
    u_xlat2.y = (-u_xlat12) * 0.5 + u_xlat2.w;
    u_xlat2.z = u_xlat12 * 0.5 + u_xlat2.w;
    vs_TEXCOORD1 = u_xlat2;
    u_xlat0.xy = max(vec2(_MaskSoftnessX, _MaskSoftnessY), vec2(_UIMaskSoftnessX, _UIMaskSoftnessY));
    u_xlat0.xy = u_xlat0.xy * vec2(0.25, 0.25) + u_xlat1.xy;
    u_xlat4.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    vs_TEXCOORD2 = u_xlat4;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ClipRect;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in mediump  vec4 vs_COLOR1;
in highp  vec4 vs_TEXCOORD0;
in mediump  vec4 vs_TEXCOORD1;
in mediump  vec4 vs_TEXCOORD2;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec4 u_xlat16_0;
vec2 u_xlat1;
mediump float u_xlat16_1;
bool u_xlatb1;
mediump vec2 u_xlat16_2;
mediump float u_xlat16_5;
void main()
{
    u_xlat16_0 = vs_COLOR0 + (-vs_COLOR1);
    u_xlat16_1 = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat16_2.xy = vec2(u_xlat16_1) * vs_TEXCOORD1.xx + (-vs_TEXCOORD1.zy);
    u_xlat16_2.xy = clamp(u_xlat16_2.xy, 0.0, 1.0);
    u_xlat16_0 = u_xlat16_2.xxxx * u_xlat16_0 + vs_COLOR1;
    u_xlat16_0 = u_xlat16_2.yyyy * u_xlat16_0;
    u_xlat1.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat1.xy = u_xlat1.xy + -abs(vs_TEXCOORD2.xy);
    u_xlat1.xy = u_xlat1.xy * vs_TEXCOORD2.zw;
    u_xlat1.xy = clamp(u_xlat1.xy, 0.0, 1.0);
    u_xlat16_2.x = u_xlat1.y * u_xlat1.x;
    u_xlat16_5 = u_xlat16_0.w * u_xlat16_2.x + -0.00100000005;
    u_xlat16_0 = u_xlat16_0 * u_xlat16_2.xxxx;
    SV_Target0 = u_xlat16_0;
    u_xlatb1 = u_xlat16_5<0.0;
    if(u_xlatb1){discard;}
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "OUTLINE_ON" "UNDERLAY_ON" }
"// 6727 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "OUTLINE_ON" "STEREO_MULTIVIEW_ON" "UNITY_UI_ALPHACLIP" "UNITY_UI_CLIP_RECT" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ScreenParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _FaceColor;
uniform 	float _FaceDilate;
uniform 	float _OutlineSoftness;
uniform 	mediump vec4 _OutlineColor;
uniform 	float _OutlineWidth;
uniform 	float _WeightNormal;
uniform 	float _WeightBold;
uniform 	float _ScaleRatioA;
uniform 	float _VertexOffsetX;
uniform 	float _VertexOffsetY;
uniform 	vec4 _ClipRect;
uniform 	float _MaskSoftnessX;
uniform 	float _MaskSoftnessY;
uniform 	float _GradientScale;
uniform 	float _ScaleX;
uniform 	float _ScaleY;
uniform 	float _PerspectiveFilter;
uniform 	float _Sharpness;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
uniform 	int _UIVertexColorAlwaysGammaSpace;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
flat out highp uint vs_BLENDINDICES0;
out mediump vec4 vs_COLOR0;
out mediump vec4 vs_COLOR1;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_TEXCOORD1;
out mediump vec4 vs_TEXCOORD2;
vec4 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec3 u_xlat4;
mediump vec4 u_xlat16_4;
bvec3 u_xlatb4;
vec4 u_xlat5;
mediump vec3 u_xlat16_5;
vec4 u_xlat6;
mediump vec3 u_xlat16_6;
vec2 u_xlat7;
vec2 u_xlat8;
vec3 u_xlat11;
vec2 u_xlat18;
float u_xlat24;
int u_xlati24;
bool u_xlatb24;
float u_xlat26;
float u_xlat28;
uint u_xlatu28;
void main()
{
    u_xlatb0 = 0.0>=in_TEXCOORD0.w;
    u_xlat0.x = u_xlatb0 ? 1.0 : float(0.0);
    u_xlat8.xy = in_POSITION0.xy + vec2(_VertexOffsetX, _VertexOffsetY);
    u_xlati24 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat8.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat8.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati24] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 2)] * u_xlat1.zzzz + u_xlat2;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati24 + 3)] * u_xlat1.wwww + u_xlat2;
    u_xlat2.xy = _ScreenParams.yy * hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati24 + 1)].xy;
    u_xlat2.xy = hlslcc_mtx4x4unity_StereoMatrixP[u_xlati24].xy * _ScreenParams.xx + u_xlat2.xy;
    u_xlat2.xy = abs(u_xlat2.xy) * vec2(_ScaleX, _ScaleY);
    u_xlat2.xy = u_xlat1.ww / u_xlat2.xy;
    u_xlat18.x = dot(u_xlat2.xy, u_xlat2.xy);
    u_xlat18.x = inversesqrt(u_xlat18.x);
    u_xlat26 = abs(in_TEXCOORD0.w) * _GradientScale;
    u_xlat3.x = _Sharpness + 1.0;
    u_xlat26 = u_xlat26 * u_xlat3.x;
    u_xlat3.x = u_xlat26 * u_xlat18.x;
    u_xlatb24 = 0.0==hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati24 + 3)].w;
    if(u_xlatb24){
        u_xlat24 = (-_PerspectiveFilter) + 1.0;
        u_xlat24 = u_xlat24 * abs(u_xlat3.x);
        u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
        u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
        u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
        u_xlat11.x = dot(u_xlat4.xyz, u_xlat4.xyz);
        u_xlat11.x = inversesqrt(u_xlat11.x);
        u_xlat11.xyz = u_xlat11.xxx * u_xlat4.xyz;
        u_xlat4.xyz = u_xlat8.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat8.xxx + u_xlat4.xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat4.xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat4.xyz;
        u_xlatu28 = gl_ViewID_OVR;
        u_xlat4.xyz = (-u_xlat4.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu28)].xyz;
        u_xlat28 = dot(u_xlat4.xyz, u_xlat4.xyz);
        u_xlat28 = inversesqrt(u_xlat28);
        u_xlat4.xyz = vec3(u_xlat28) * u_xlat4.xyz;
        u_xlat11.x = dot(u_xlat11.xyz, u_xlat4.xyz);
        u_xlat18.x = u_xlat18.x * u_xlat26 + (-u_xlat24);
        u_xlat3.x = abs(u_xlat11.x) * u_xlat18.x + u_xlat24;
    }
    u_xlat24 = (-_WeightNormal) + _WeightBold;
    u_xlat0.x = u_xlat0.x * u_xlat24 + _WeightNormal;
    u_xlat0.x = u_xlat0.x * 0.25 + _FaceDilate;
    u_xlat0.x = u_xlat0.x * _ScaleRatioA;
    u_xlat24 = _OutlineSoftness * _ScaleRatioA;
    u_xlat24 = u_xlat24 * u_xlat3.x + 1.0;
    u_xlat3.x = u_xlat3.x / u_xlat24;
    u_xlat0.x = (-u_xlat0.x) * 0.5 + 0.5;
    u_xlat3.w = u_xlat0.x * u_xlat3.x + -0.5;
    u_xlat0.x = _OutlineWidth * _ScaleRatioA;
    u_xlat0.x = u_xlat3.x * u_xlat0.x;
    u_xlat16_5.xyz = in_COLOR0.xyz * vec3(0.0849710032, 0.0849710032, 0.0849710032) + vec3(-0.000163029006, -0.000163029006, -0.000163029006);
    u_xlat16_6.xyz = in_COLOR0.xyz * vec3(0.265884995, 0.265884995, 0.265884995) + vec3(0.736584008, 0.736584008, 0.736584008);
    u_xlat16_6.xyz = in_COLOR0.xyz * u_xlat16_6.xyz + vec3(-0.00980184041, -0.00980184041, -0.00980184041);
    u_xlat16_6.xyz = in_COLOR0.xyz * u_xlat16_6.xyz + vec3(0.00319697009, 0.00319697009, 0.00319697009);
    u_xlatb4.xyz = lessThan(in_COLOR0.xyzx, vec4(0.0725490004, 0.0725490004, 0.0725490004, 0.0)).xyz;
    {
        vec3 hlslcc_movcTemp = u_xlat16_5;
        hlslcc_movcTemp.x = (u_xlatb4.x) ? u_xlat16_5.x : u_xlat16_6.x;
        hlslcc_movcTemp.y = (u_xlatb4.y) ? u_xlat16_5.y : u_xlat16_6.y;
        hlslcc_movcTemp.z = (u_xlatb4.z) ? u_xlat16_5.z : u_xlat16_6.z;
        u_xlat16_5 = hlslcc_movcTemp;
    }
    u_xlat16_4.xyz = (int(_UIVertexColorAlwaysGammaSpace) != 0) ? u_xlat16_5.xyz : in_COLOR0.xyz;
    u_xlat16_4.w = in_COLOR0.w;
    u_xlat16_4 = u_xlat16_4 * _FaceColor;
    u_xlat16_4.xyz = u_xlat16_4.www * u_xlat16_4.xyz;
    u_xlat24 = in_COLOR0.w * _OutlineColor.w;
    u_xlat18.x = min(u_xlat0.x, 1.0);
    u_xlat18.x = sqrt(u_xlat18.x);
    u_xlat5.xyz = _OutlineColor.xyz * vec3(u_xlat24) + (-u_xlat16_4.xyz);
    u_xlat5.w = _OutlineColor.w * in_COLOR0.w + (-u_xlat16_4.w);
    u_xlat5 = u_xlat18.xxxx * u_xlat5 + u_xlat16_4;
    u_xlat6 = max(_ClipRect, vec4(-2e+10, -2e+10, -2e+10, -2e+10));
    u_xlat6 = min(u_xlat6, vec4(2e+10, 2e+10, 2e+10, 2e+10));
    u_xlat18.xy = u_xlat8.xy + (-u_xlat6.xy);
    u_xlat7.xy = (-u_xlat6.xy) + u_xlat6.zw;
    vs_TEXCOORD0.zw = u_xlat18.xy / u_xlat7.xy;
    u_xlat3.y = (-u_xlat0.x) * 0.5 + u_xlat3.w;
    u_xlat3.z = u_xlat0.x * 0.5 + u_xlat3.w;
    u_xlat0.xw = max(vec2(_MaskSoftnessX, _MaskSoftnessY), vec2(_UIMaskSoftnessX, _UIMaskSoftnessY));
    u_xlat8.xy = u_xlat8.xy * vec2(2.0, 2.0) + (-u_xlat6.xy);
    u_xlat6.xy = (-u_xlat6.zw) + u_xlat8.xy;
    u_xlat0.xy = u_xlat0.xw * vec2(0.25, 0.25) + u_xlat2.xy;
    u_xlat6.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    gl_Position = u_xlat1;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    vs_COLOR0 = u_xlat16_4;
    vs_COLOR1 = u_xlat5;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1 = u_xlat3;
    vs_TEXCOORD2 = u_xlat6;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ClipRect;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in mediump  vec4 vs_COLOR1;
in highp  vec4 vs_TEXCOORD0;
in mediump  vec4 vs_TEXCOORD1;
in mediump  vec4 vs_TEXCOORD2;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec4 u_xlat16_0;
vec2 u_xlat1;
mediump float u_xlat16_1;
bool u_xlatb1;
mediump vec2 u_xlat16_2;
mediump float u_xlat16_5;
void main()
{
    u_xlat16_0 = vs_COLOR0 + (-vs_COLOR1);
    u_xlat16_1 = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat16_2.xy = vec2(u_xlat16_1) * vs_TEXCOORD1.xx + (-vs_TEXCOORD1.zy);
    u_xlat16_2.xy = clamp(u_xlat16_2.xy, 0.0, 1.0);
    u_xlat16_0 = u_xlat16_2.xxxx * u_xlat16_0 + vs_COLOR1;
    u_xlat16_0 = u_xlat16_2.yyyy * u_xlat16_0;
    u_xlat1.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat1.xy = u_xlat1.xy + -abs(vs_TEXCOORD2.xy);
    u_xlat1.xy = u_xlat1.xy * vs_TEXCOORD2.zw;
    u_xlat1.xy = clamp(u_xlat1.xy, 0.0, 1.0);
    u_xlat16_2.x = u_xlat1.y * u_xlat1.x;
    u_xlat16_5 = u_xlat16_0.w * u_xlat16_2.x + -0.00100000005;
    u_xlat16_0 = u_xlat16_0 * u_xlat16_2.xxxx;
    SV_Target0 = u_xlat16_0;
    u_xlatb1 = u_xlat16_5<0.0;
    if(u_xlatb1){discard;}
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "OUTLINE_ON" "STEREO_MULTIVIEW_ON" "UNDERLAY_ON" }
"// 7171 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "OUTLINE_ON" "UNDERLAY_ON" "UNITY_UI_ALPHACLIP" "UNITY_UI_CLIP_RECT" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ScreenParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _FaceColor;
uniform 	float _FaceDilate;
uniform 	float _OutlineSoftness;
uniform 	mediump vec4 _OutlineColor;
uniform 	float _OutlineWidth;
uniform 	float _UnderlayOffsetX;
uniform 	float _UnderlayOffsetY;
uniform 	float _UnderlayDilate;
uniform 	float _UnderlaySoftness;
uniform 	float _WeightNormal;
uniform 	float _WeightBold;
uniform 	float _ScaleRatioA;
uniform 	float _ScaleRatioC;
uniform 	float _VertexOffsetX;
uniform 	float _VertexOffsetY;
uniform 	vec4 _ClipRect;
uniform 	float _MaskSoftnessX;
uniform 	float _MaskSoftnessY;
uniform 	float _TextureWidth;
uniform 	float _TextureHeight;
uniform 	float _GradientScale;
uniform 	float _ScaleX;
uniform 	float _ScaleY;
uniform 	float _PerspectiveFilter;
uniform 	float _Sharpness;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
uniform 	int _UIVertexColorAlwaysGammaSpace;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out mediump vec4 vs_COLOR1;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_TEXCOORD1;
out mediump vec4 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out mediump vec2 vs_TEXCOORD4;
vec2 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec3 u_xlatb2;
vec4 u_xlat3;
mediump vec4 u_xlat16_3;
vec4 u_xlat4;
mediump vec4 u_xlat16_4;
vec4 u_xlat5;
mediump vec3 u_xlat16_5;
mediump vec4 u_xlat16_6;
vec3 u_xlat7;
float u_xlat14;
vec2 u_xlat15;
float u_xlat21;
bool u_xlatb21;
float u_xlat22;
void main()
{
    u_xlat0.xy = in_POSITION0.xy + vec2(_VertexOffsetX, _VertexOffsetY);
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat2 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlat1.xyz = (-u_xlat1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat3 = u_xlat2.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat2.xxxx + u_xlat3;
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat2.zzzz + u_xlat3;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat2.wwww + u_xlat3;
    gl_Position = u_xlat2;
    u_xlat16_4.xyz = in_COLOR0.xyz * vec3(0.265884995, 0.265884995, 0.265884995) + vec3(0.736584008, 0.736584008, 0.736584008);
    u_xlat16_4.xyz = in_COLOR0.xyz * u_xlat16_4.xyz + vec3(-0.00980184041, -0.00980184041, -0.00980184041);
    u_xlat16_4.xyz = in_COLOR0.xyz * u_xlat16_4.xyz + vec3(0.00319697009, 0.00319697009, 0.00319697009);
    u_xlat16_5.xyz = in_COLOR0.xyz * vec3(0.0849710032, 0.0849710032, 0.0849710032) + vec3(-0.000163029006, -0.000163029006, -0.000163029006);
    u_xlatb2.xyz = lessThan(in_COLOR0.xyzx, vec4(0.0725490004, 0.0725490004, 0.0725490004, 0.0)).xyz;
    {
        vec4 hlslcc_movcTemp = u_xlat16_4;
        hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16_5.x : u_xlat16_4.x;
        hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16_5.y : u_xlat16_4.y;
        hlslcc_movcTemp.z = (u_xlatb2.z) ? u_xlat16_5.z : u_xlat16_4.z;
        u_xlat16_4 = hlslcc_movcTemp;
    }
    u_xlat16_3.xyz = (int(_UIVertexColorAlwaysGammaSpace) != 0) ? u_xlat16_4.xyz : in_COLOR0.xyz;
    u_xlat16_3.w = 1.0;
    u_xlat16_4 = u_xlat16_3 * _FaceColor;
    u_xlat16_5.xyz = u_xlat16_4.www * u_xlat16_4.xyz;
    vs_COLOR0.xyz = u_xlat16_5.xyz;
    u_xlat5.xyz = (-u_xlat16_5.xyz);
    vs_COLOR0.w = _FaceColor.w;
    u_xlat5.w = (-u_xlat16_4.w);
    u_xlat16_6.xyz = _OutlineColor.www * _OutlineColor.xyz;
    u_xlat16_6.w = _OutlineColor.w;
    u_xlat5 = u_xlat5 + u_xlat16_6;
    u_xlat14 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat14 = inversesqrt(u_xlat14);
    u_xlat1.xyz = vec3(u_xlat14) * u_xlat1.xyz;
    u_xlat2.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat14 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat14 = inversesqrt(u_xlat14);
    u_xlat2.xyz = vec3(u_xlat14) * u_xlat2.xyz;
    u_xlat14 = dot(u_xlat2.xyz, u_xlat1.xyz);
    u_xlat1.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat1.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat1.xy;
    u_xlat1.xy = abs(u_xlat1.xy) * vec2(_ScaleX, _ScaleY);
    u_xlat1.xy = u_xlat2.ww / u_xlat1.xy;
    u_xlat21 = dot(u_xlat1.xy, u_xlat1.xy);
    u_xlat21 = inversesqrt(u_xlat21);
    u_xlat15.x = abs(in_TEXCOORD0.w) * _GradientScale;
    u_xlat22 = _Sharpness + 1.0;
    u_xlat15.x = u_xlat22 * u_xlat15.x;
    u_xlat22 = u_xlat21 * u_xlat15.x;
    u_xlat2.x = (-_PerspectiveFilter) + 1.0;
    u_xlat2.x = abs(u_xlat22) * u_xlat2.x;
    u_xlat21 = u_xlat21 * u_xlat15.x + (-u_xlat2.x);
    u_xlat14 = abs(u_xlat14) * u_xlat21 + u_xlat2.x;
    u_xlatb21 = hlslcc_mtx4x4glstate_matrix_projection[3].w==0.0;
    u_xlat14 = (u_xlatb21) ? u_xlat14 : u_xlat22;
    u_xlat21 = _OutlineSoftness * _ScaleRatioA;
    u_xlat21 = u_xlat21 * u_xlat14 + 1.0;
    u_xlat2.x = u_xlat14 / u_xlat21;
    u_xlat21 = _OutlineWidth * _ScaleRatioA;
    u_xlat21 = u_xlat2.x * u_xlat21;
    u_xlat15.x = min(u_xlat21, 1.0);
    u_xlat15.x = sqrt(u_xlat15.x);
    u_xlat5 = u_xlat5 * u_xlat15.xxxx;
    u_xlat4.xyz = u_xlat16_4.xyz * u_xlat16_4.www + u_xlat5.xyz;
    u_xlat4.w = u_xlat16_3.w * _FaceColor.w + u_xlat5.w;
    vs_COLOR1 = u_xlat4;
    u_xlat3 = max(_ClipRect, vec4(-2e+10, -2e+10, -2e+10, -2e+10));
    u_xlat3 = min(u_xlat3, vec4(2e+10, 2e+10, 2e+10, 2e+10));
    u_xlat15.xy = u_xlat0.xy + (-u_xlat3.xy);
    u_xlat0.xy = u_xlat0.xy * vec2(2.0, 2.0) + (-u_xlat3.xy);
    u_xlat4.xy = (-u_xlat3.zw) + u_xlat0.xy;
    u_xlat0.xy = (-u_xlat3.xy) + u_xlat3.zw;
    vs_TEXCOORD0.zw = u_xlat15.xy / u_xlat0.xy;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlatb0 = 0.0>=in_TEXCOORD0.w;
    u_xlat0.x = u_xlatb0 ? 1.0 : float(0.0);
    u_xlat7.x = (-_WeightNormal) + _WeightBold;
    u_xlat0.x = u_xlat0.x * u_xlat7.x + _WeightNormal;
    u_xlat0.x = u_xlat0.x * 0.25 + _FaceDilate;
    u_xlat0.x = u_xlat0.x * _ScaleRatioA;
    u_xlat0.x = (-u_xlat0.x) * 0.5 + 0.5;
    u_xlat2.w = u_xlat0.x * u_xlat2.x + -0.5;
    u_xlat2.y = (-u_xlat21) * 0.5 + u_xlat2.w;
    u_xlat2.z = u_xlat21 * 0.5 + u_xlat2.w;
    vs_TEXCOORD1 = u_xlat2;
    u_xlat7.xz = max(vec2(_MaskSoftnessX, _MaskSoftnessY), vec2(_UIMaskSoftnessX, _UIMaskSoftnessY));
    u_xlat7.xz = u_xlat7.xz * vec2(0.25, 0.25) + u_xlat1.xy;
    u_xlat4.zw = vec2(0.25, 0.25) / u_xlat7.xz;
    vs_TEXCOORD2 = u_xlat4;
    vs_TEXCOORD3.z = in_COLOR0.w;
    vs_TEXCOORD3.w = 0.0;
    u_xlat1 = vec4(_UnderlaySoftness, _UnderlayDilate, _UnderlayOffsetX, _UnderlayOffsetY) * vec4(vec4(_ScaleRatioC, _ScaleRatioC, _ScaleRatioC, _ScaleRatioC));
    u_xlat7.xz = (-u_xlat1.zw) * vec2(_GradientScale);
    u_xlat7.xz = u_xlat7.xz / vec2(_TextureWidth, _TextureHeight);
    vs_TEXCOORD3.xy = u_xlat7.xz + in_TEXCOORD0.xy;
    u_xlat7.x = u_xlat1.x * u_xlat14 + 1.0;
    u_xlat2.x = u_xlat14 / u_xlat7.x;
    u_xlat7.x = u_xlat1.y * u_xlat2.x;
    u_xlat0.x = u_xlat0.x * u_xlat2.x + -0.5;
    u_xlat2.y = (-u_xlat7.x) * 0.5 + u_xlat0.x;
    vs_TEXCOORD4.xy = u_xlat2.xy;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	mediump vec4 _UnderlayColor;
uniform 	vec4 _ClipRect;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in mediump  vec4 vs_COLOR1;
in highp  vec4 vs_TEXCOORD0;
in mediump  vec4 vs_TEXCOORD1;
in mediump  vec4 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in mediump  vec2 vs_TEXCOORD4;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
mediump vec4 u_xlat16_1;
mediump vec4 u_xlat16_2;
mediump vec2 u_xlat16_3;
vec2 u_xlat4;
bool u_xlatb4;
void main()
{
    u_xlat16_0.x = texture(_MainTex, vs_TEXCOORD3.xy).w;
    u_xlat16_1.x = u_xlat16_0.x * vs_TEXCOORD4.x + (-vs_TEXCOORD4.y);
    u_xlat16_1.x = clamp(u_xlat16_1.x, 0.0, 1.0);
    u_xlat16_0.xyz = _UnderlayColor.www * _UnderlayColor.xyz;
    u_xlat16_0.w = _UnderlayColor.w;
    u_xlat0 = u_xlat16_1.xxxx * u_xlat16_0;
    u_xlat16_1 = vs_COLOR0 + (-vs_COLOR1);
    u_xlat16_2.x = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat16_3.xy = u_xlat16_2.xx * vs_TEXCOORD1.xx + (-vs_TEXCOORD1.zy);
    u_xlat16_3.xy = clamp(u_xlat16_3.xy, 0.0, 1.0);
    u_xlat16_1 = u_xlat16_3.xxxx * u_xlat16_1 + vs_COLOR1;
    u_xlat16_2 = u_xlat16_3.yyyy * u_xlat16_1;
    u_xlat16_1.x = (-u_xlat16_1.w) * u_xlat16_3.y + 1.0;
    u_xlat0 = u_xlat0 * u_xlat16_1.xxxx + u_xlat16_2;
    u_xlat4.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat4.xy = u_xlat4.xy + -abs(vs_TEXCOORD2.xy);
    u_xlat4.xy = u_xlat4.xy * vs_TEXCOORD2.zw;
    u_xlat4.xy = clamp(u_xlat4.xy, 0.0, 1.0);
    u_xlat16_1.x = u_xlat4.y * u_xlat4.x;
    u_xlat16_0 = u_xlat0 * u_xlat16_1.xxxx;
    u_xlat16_1.x = u_xlat16_0.w * vs_TEXCOORD3.z + -0.00100000005;
    u_xlat0 = u_xlat16_0 * vs_TEXCOORD3.zzzz;
    SV_Target0 = u_xlat0;
    u_xlatb4 = u_xlat16_1.x<0.0;
    if(u_xlatb4){discard;}
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "UNITY_UI_ALPHACLIP" }
"// 5246 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "OUTLINE_ON" "STEREO_MULTIVIEW_ON" "UNDERLAY_ON" "UNITY_UI_ALPHACLIP" "UNITY_UI_CLIP_RECT" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ScreenParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _FaceColor;
uniform 	float _FaceDilate;
uniform 	float _OutlineSoftness;
uniform 	mediump vec4 _OutlineColor;
uniform 	float _OutlineWidth;
uniform 	float _UnderlayOffsetX;
uniform 	float _UnderlayOffsetY;
uniform 	float _UnderlayDilate;
uniform 	float _UnderlaySoftness;
uniform 	float _WeightNormal;
uniform 	float _WeightBold;
uniform 	float _ScaleRatioA;
uniform 	float _ScaleRatioC;
uniform 	float _VertexOffsetX;
uniform 	float _VertexOffsetY;
uniform 	vec4 _ClipRect;
uniform 	float _MaskSoftnessX;
uniform 	float _MaskSoftnessY;
uniform 	float _TextureWidth;
uniform 	float _TextureHeight;
uniform 	float _GradientScale;
uniform 	float _ScaleX;
uniform 	float _ScaleY;
uniform 	float _PerspectiveFilter;
uniform 	float _Sharpness;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
uniform 	int _UIVertexColorAlwaysGammaSpace;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
flat out highp uint vs_BLENDINDICES0;
out mediump vec4 vs_COLOR0;
out mediump vec4 vs_COLOR1;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_TEXCOORD1;
out mediump vec4 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out mediump vec2 vs_TEXCOORD4;
vec4 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
vec2 u_xlat3;
vec4 u_xlat4;
mediump vec4 u_xlat16_5;
vec4 u_xlat6;
mediump vec4 u_xlat16_6;
vec4 u_xlat7;
mediump vec4 u_xlat16_7;
vec4 u_xlat8;
vec2 u_xlat9;
vec3 u_xlat12;
bvec3 u_xlatb12;
vec2 u_xlat20;
vec2 u_xlat21;
float u_xlat27;
int u_xlati27;
bool u_xlatb27;
float u_xlat29;
float u_xlat31;
uint u_xlatu31;
void main()
{
    u_xlatb0 = 0.0>=in_TEXCOORD0.w;
    u_xlat0.x = u_xlatb0 ? 1.0 : float(0.0);
    u_xlat9.xy = in_POSITION0.xy + vec2(_VertexOffsetX, _VertexOffsetY);
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat9.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat9.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat1.zzzz + u_xlat2;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)] * u_xlat1.wwww + u_xlat2;
    u_xlat2.xy = _ScreenParams.yy * hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati27 + 1)].xy;
    u_xlat2.xy = hlslcc_mtx4x4unity_StereoMatrixP[u_xlati27].xy * _ScreenParams.xx + u_xlat2.xy;
    u_xlat2.xy = abs(u_xlat2.xy) * vec2(_ScaleX, _ScaleY);
    u_xlat2.xy = u_xlat1.ww / u_xlat2.xy;
    u_xlat20.x = dot(u_xlat2.xy, u_xlat2.xy);
    u_xlat20.x = inversesqrt(u_xlat20.x);
    u_xlat29 = abs(in_TEXCOORD0.w) * _GradientScale;
    u_xlat3.x = _Sharpness + 1.0;
    u_xlat29 = u_xlat29 * u_xlat3.x;
    u_xlat3.x = u_xlat29 * u_xlat20.x;
    u_xlatb27 = 0.0==hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati27 + 3)].w;
    if(u_xlatb27){
        u_xlat27 = (-_PerspectiveFilter) + 1.0;
        u_xlat27 = u_xlat27 * abs(u_xlat3.x);
        u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
        u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
        u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
        u_xlat12.x = dot(u_xlat4.xyz, u_xlat4.xyz);
        u_xlat12.x = inversesqrt(u_xlat12.x);
        u_xlat12.xyz = u_xlat12.xxx * u_xlat4.xyz;
        u_xlat4.xyz = u_xlat9.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat9.xxx + u_xlat4.xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat4.xyz;
        u_xlat4.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat4.xyz;
        u_xlatu31 = gl_ViewID_OVR;
        u_xlat4.xyz = (-u_xlat4.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu31)].xyz;
        u_xlat31 = dot(u_xlat4.xyz, u_xlat4.xyz);
        u_xlat31 = inversesqrt(u_xlat31);
        u_xlat4.xyz = vec3(u_xlat31) * u_xlat4.xyz;
        u_xlat12.x = dot(u_xlat12.xyz, u_xlat4.xyz);
        u_xlat20.x = u_xlat20.x * u_xlat29 + (-u_xlat27);
        u_xlat3.x = abs(u_xlat12.x) * u_xlat20.x + u_xlat27;
    }
    u_xlat27 = (-_WeightNormal) + _WeightBold;
    u_xlat0.x = u_xlat0.x * u_xlat27 + _WeightNormal;
    u_xlat0.x = u_xlat0.x * 0.25 + _FaceDilate;
    u_xlat0.x = u_xlat0.x * _ScaleRatioA;
    u_xlat27 = _OutlineSoftness * _ScaleRatioA;
    u_xlat27 = u_xlat27 * u_xlat3.x + 1.0;
    u_xlat4.x = u_xlat3.x / u_xlat27;
    u_xlat0.x = (-u_xlat0.x) * 0.5 + 0.5;
    u_xlat4.w = u_xlat0.x * u_xlat4.x + -0.5;
    u_xlat27 = _OutlineWidth * _ScaleRatioA;
    u_xlat27 = u_xlat4.x * u_xlat27;
    u_xlat16_5.xyz = in_COLOR0.xyz * vec3(0.0849710032, 0.0849710032, 0.0849710032) + vec3(-0.000163029006, -0.000163029006, -0.000163029006);
    u_xlat16_6.xyz = in_COLOR0.xyz * vec3(0.265884995, 0.265884995, 0.265884995) + vec3(0.736584008, 0.736584008, 0.736584008);
    u_xlat16_6.xyz = in_COLOR0.xyz * u_xlat16_6.xyz + vec3(-0.00980184041, -0.00980184041, -0.00980184041);
    u_xlat16_6.xyz = in_COLOR0.xyz * u_xlat16_6.xyz + vec3(0.00319697009, 0.00319697009, 0.00319697009);
    u_xlatb12.xyz = lessThan(in_COLOR0.xyzz, vec4(0.0725490004, 0.0725490004, 0.0725490004, 0.0725490004)).xyz;
    {
        vec4 hlslcc_movcTemp = u_xlat16_5;
        hlslcc_movcTemp.x = (u_xlatb12.x) ? u_xlat16_5.x : u_xlat16_6.x;
        hlslcc_movcTemp.y = (u_xlatb12.y) ? u_xlat16_5.y : u_xlat16_6.y;
        hlslcc_movcTemp.z = (u_xlatb12.z) ? u_xlat16_5.z : u_xlat16_6.z;
        u_xlat16_5 = hlslcc_movcTemp;
    }
    u_xlat16_5.xyz = (int(_UIVertexColorAlwaysGammaSpace) != 0) ? u_xlat16_5.xyz : in_COLOR0.xyz;
    u_xlat16_5.w = 1.0;
    u_xlat16_6 = u_xlat16_5 * _FaceColor;
    u_xlat16_5.xyz = u_xlat16_6.www * u_xlat16_6.xyz;
    u_xlat16_7.xyz = _OutlineColor.www * _OutlineColor.xyz;
    u_xlat20.x = min(u_xlat27, 1.0);
    u_xlat20.x = sqrt(u_xlat20.x);
    u_xlat8.xyz = (-u_xlat16_5.xyz);
    u_xlat8.w = (-u_xlat16_6.w);
    u_xlat16_7.w = _OutlineColor.w;
    u_xlat7 = u_xlat16_7 + u_xlat8;
    u_xlat7 = u_xlat20.xxxx * u_xlat7;
    u_xlat6.xyz = u_xlat16_6.xyz * u_xlat16_6.www + u_xlat7.xyz;
    u_xlat6.w = u_xlat16_5.w * _FaceColor.w + u_xlat7.w;
    u_xlat7 = vec4(_UnderlaySoftness, _UnderlayDilate, _UnderlayOffsetX, _UnderlayOffsetY) * vec4(vec4(_ScaleRatioC, _ScaleRatioC, _ScaleRatioC, _ScaleRatioC));
    u_xlat20.x = u_xlat7.x * u_xlat3.x + 1.0;
    u_xlat3.x = u_xlat3.x / u_xlat20.x;
    u_xlat0.x = u_xlat0.x * u_xlat3.x + -0.5;
    u_xlat20.x = u_xlat3.x * u_xlat7.y;
    u_xlat3.y = (-u_xlat20.x) * 0.5 + u_xlat0.x;
    u_xlat20.xy = (-u_xlat7.zw) * vec2(_GradientScale);
    u_xlat20.xy = u_xlat20.xy / vec2(_TextureWidth, _TextureHeight);
    u_xlat7 = max(_ClipRect, vec4(-2e+10, -2e+10, -2e+10, -2e+10));
    u_xlat7 = min(u_xlat7, vec4(2e+10, 2e+10, 2e+10, 2e+10));
    u_xlat21.xy = u_xlat9.xy + (-u_xlat7.xy);
    u_xlat8.xy = (-u_xlat7.xy) + u_xlat7.zw;
    vs_TEXCOORD0.zw = u_xlat21.xy / u_xlat8.xy;
    u_xlat4.y = (-u_xlat27) * 0.5 + u_xlat4.w;
    u_xlat4.z = u_xlat27 * 0.5 + u_xlat4.w;
    u_xlat0.xw = max(vec2(_MaskSoftnessX, _MaskSoftnessY), vec2(_UIMaskSoftnessX, _UIMaskSoftnessY));
    u_xlat9.xy = u_xlat9.xy * vec2(2.0, 2.0) + (-u_xlat7.xy);
    u_xlat7.xy = (-u_xlat7.zw) + u_xlat9.xy;
    u_xlat0.xy = u_xlat0.xw * vec2(0.25, 0.25) + u_xlat2.xy;
    u_xlat7.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    vs_TEXCOORD3.xy = u_xlat20.xy + in_TEXCOORD0.xy;
    gl_Position = u_xlat1;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    vs_COLOR0.w = _FaceColor.w;
    vs_COLOR0.xyz = u_xlat16_5.xyz;
    vs_COLOR1 = u_xlat6;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1 = u_xlat4;
    vs_TEXCOORD2 = u_xlat7;
    vs_TEXCOORD3.z = in_COLOR0.w;
    vs_TEXCOORD3.w = 0.0;
    vs_TEXCOORD4.xy = u_xlat3.xy;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	mediump vec4 _UnderlayColor;
uniform 	vec4 _ClipRect;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in mediump  vec4 vs_COLOR1;
in highp  vec4 vs_TEXCOORD0;
in mediump  vec4 vs_TEXCOORD1;
in mediump  vec4 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD3;
in mediump  vec2 vs_TEXCOORD4;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
mediump vec4 u_xlat16_1;
mediump vec4 u_xlat16_2;
mediump vec2 u_xlat16_3;
vec2 u_xlat4;
bool u_xlatb4;
void main()
{
    u_xlat16_0.x = texture(_MainTex, vs_TEXCOORD3.xy).w;
    u_xlat16_1.x = u_xlat16_0.x * vs_TEXCOORD4.x + (-vs_TEXCOORD4.y);
    u_xlat16_1.x = clamp(u_xlat16_1.x, 0.0, 1.0);
    u_xlat16_0.xyz = _UnderlayColor.www * _UnderlayColor.xyz;
    u_xlat16_0.w = _UnderlayColor.w;
    u_xlat0 = u_xlat16_1.xxxx * u_xlat16_0;
    u_xlat16_1 = vs_COLOR0 + (-vs_COLOR1);
    u_xlat16_2.x = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat16_3.xy = u_xlat16_2.xx * vs_TEXCOORD1.xx + (-vs_TEXCOORD1.zy);
    u_xlat16_3.xy = clamp(u_xlat16_3.xy, 0.0, 1.0);
    u_xlat16_1 = u_xlat16_3.xxxx * u_xlat16_1 + vs_COLOR1;
    u_xlat16_2 = u_xlat16_3.yyyy * u_xlat16_1;
    u_xlat16_1.x = (-u_xlat16_1.w) * u_xlat16_3.y + 1.0;
    u_xlat0 = u_xlat0 * u_xlat16_1.xxxx + u_xlat16_2;
    u_xlat4.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat4.xy = u_xlat4.xy + -abs(vs_TEXCOORD2.xy);
    u_xlat4.xy = u_xlat4.xy * vs_TEXCOORD2.zw;
    u_xlat4.xy = clamp(u_xlat4.xy, 0.0, 1.0);
    u_xlat16_1.x = u_xlat4.y * u_xlat4.x;
    u_xlat16_0 = u_xlat0 * u_xlat16_1.xxxx;
    u_xlat16_1.x = u_xlat16_0.w * vs_TEXCOORD3.z + -0.00100000005;
    u_xlat0 = u_xlat16_0 * vs_TEXCOORD3.zzzz;
    SV_Target0 = u_xlat0;
    u_xlatb4 = u_xlat16_1.x<0.0;
    if(u_xlatb4){discard;}
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" "UNITY_UI_ALPHACLIP" }
"// 5634 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "OUTLINE_ON" "UNITY_UI_ALPHACLIP" }
"// 5385 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "OUTLINE_ON" "STEREO_MULTIVIEW_ON" "UNITY_UI_ALPHACLIP" }
"// 5773 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "OUTLINE_ON" "UNDERLAY_ON" "UNITY_UI_ALPHACLIP" }
"// 6873 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "OUTLINE_ON" "STEREO_MULTIVIEW_ON" "UNDERLAY_ON" "UNITY_UI_ALPHACLIP" }
"// 7317 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "UNITY_UI_CLIP_RECT" }
"// 5397 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" "UNITY_UI_CLIP_RECT" }
"// 5785 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "OUTLINE_ON" "UNITY_UI_CLIP_RECT" }
"// 5514 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "OUTLINE_ON" "STEREO_MULTIVIEW_ON" "UNITY_UI_CLIP_RECT" }
"// 5902 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "OUTLINE_ON" "UNDERLAY_ON" "UNITY_UI_CLIP_RECT" }
"// 6995 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "OUTLINE_ON" "STEREO_MULTIVIEW_ON" "UNDERLAY_ON" "UNITY_UI_CLIP_RECT" }
"// 7439 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "UNITY_UI_ALPHACLIP" "UNITY_UI_CLIP_RECT" }
"// 5534 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" "UNITY_UI_ALPHACLIP" "UNITY_UI_CLIP_RECT" }
"// 5922 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "OUTLINE_ON" "UNITY_UI_ALPHACLIP" "UNITY_UI_CLIP_RECT" }
"// 5670 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "OUTLINE_ON" "STEREO_MULTIVIEW_ON" "UNITY_UI_ALPHACLIP" "UNITY_UI_CLIP_RECT" }
"// 6058 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "OUTLINE_ON" "UNDERLAY_ON" "UNITY_UI_ALPHACLIP" "UNITY_UI_CLIP_RECT" }
"// 7134 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "OUTLINE_ON" "STEREO_MULTIVIEW_ON" "UNDERLAY_ON" "UNITY_UI_ALPHACLIP" "UNITY_UI_CLIP_RECT" }
"// 7578 bytes of SPIR-V for Vulkan, which is not text"
}
}
}
}
CustomEditor "TMPro.EditorUtilities.TMP_SDFShaderGUI"
}