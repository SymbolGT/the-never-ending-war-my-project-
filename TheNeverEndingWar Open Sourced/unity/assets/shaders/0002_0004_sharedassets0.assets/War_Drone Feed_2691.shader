//////////////////////////////////////////
//
// NOTE: This is *not* a valid shader file
//
///////////////////////////////////////////
Shader "War/Drone Feed" {
Properties {

_MainTex ("Picture", 2D) = "black" { }

_Static ("Static", Range(0, 2)) = 0.0

_Curve ("Lens Curve", Range(0, 1)) = 0.10000000149011612

_Color ("Tint", Color) = (1,0.99,0.97,1)

}
SubShader {
 Tags { "QUEUE" = "Geometry" "RenderType" = "Opaque" }
 Pass {
  Tags { "QUEUE" = "Geometry" "RenderType" = "Opaque" }
 Cull Off
  GpuProgramID 61004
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
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
in highp vec4 in_POSITION0;
in highp vec2 in_TEXCOORD0;
out highp vec2 vs_TEXCOORD0;
vec4 u_xlat0;
vec4 u_xlat1;
void main()
{
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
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
uniform 	vec4 _Time;
uniform 	float _Static;
uniform 	float _Curve;
uniform 	mediump vec4 _Color;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec2 u_xlatb2;
vec4 u_xlat3;
vec4 u_xlat4;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
mediump vec3 u_xlat16_6;
float u_xlat7;
bool u_xlatb7;
vec3 u_xlat8;
vec3 u_xlat9;
bool u_xlatb9;
vec2 u_xlat10;
vec2 u_xlat14;
mediump vec2 u_xlat16_14;
vec2 u_xlat15;
mediump float u_xlat16_20;
float u_xlat21;
bool u_xlatb21;
float u_xlat23;
void main()
{
    u_xlat0.x = _Static;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat7 = u_xlat0.x * u_xlat0.x;
    u_xlat14.x = _Time.y * 0.0500000007;
    u_xlat14.x = fract(u_xlat14.x);
    u_xlat14.x = u_xlat14.x * 600.0;
    u_xlat1.w = floor(u_xlat14.x);
    u_xlat2.xyz = vs_TEXCOORD0.yxy * vec3(360.0, 544.0, 384.0);
    u_xlat1.xyz = floor(u_xlat2.xyz);
    u_xlat14.x = u_xlat1.w * 0.200000003;
    u_xlat14.x = floor(u_xlat14.x);
    u_xlat2.xyz = u_xlat1.xwx * vec3(0.103100002, 0.109700002, 0.370000005);
    u_xlat2.xy = fract(u_xlat2.xy);
    u_xlat3.xy = u_xlat2.yx + vec2(33.3300018, 33.3300018);
    u_xlat21 = dot(u_xlat2.xy, u_xlat3.xy);
    u_xlat2.xy = vec2(u_xlat21) + u_xlat2.xy;
    u_xlat21 = u_xlat2.y + u_xlat2.x;
    u_xlat21 = u_xlat2.x * u_xlat21;
    u_xlat21 = fract(u_xlat21);
    u_xlat21 = u_xlat21 + -0.5;
    u_xlat21 = u_xlat7 * u_xlat21;
    u_xlat3.xz = u_xlat14.xx * vec2(0.103100002, 0.103100002);
    u_xlat3.y = float(0.405890018);
    u_xlat3.w = float(0.998270035);
    u_xlat3 = fract(u_xlat3);
    u_xlat4 = u_xlat3.yxwz + vec4(33.3300018, 33.3300018, 33.3300018, 33.3300018);
    u_xlat2.x = dot(u_xlat3.xy, u_xlat4.xy);
    u_xlat2.xy = u_xlat2.xx + u_xlat3.xy;
    u_xlat9.x = u_xlat2.y + u_xlat2.x;
    u_xlat2.x = u_xlat2.x * u_xlat9.x;
    u_xlat2.x = fract(u_xlat2.x);
    u_xlatb2.y = u_xlat0.x>=0.300000012;
    u_xlat2.x = (-u_xlat2.x) + vs_TEXCOORD0.y;
    u_xlat23 = u_xlat0.x * 0.0500000007;
    u_xlatb2.x = u_xlat23>=abs(u_xlat2.x);
    u_xlat2.x = u_xlatb2.x ? float(1.0) : 0.0;
    u_xlat2.y = u_xlatb2.y ? float(1.0) : 0.0;
;
    u_xlat2.x = u_xlat2.x * u_xlat2.y;
    u_xlat9.x = (-u_xlat0.x) * 0.5 + 0.75;
    u_xlat23 = dot(u_xlat3.zw, u_xlat4.zw);
    u_xlat3.xy = vec2(u_xlat23) + u_xlat3.zw;
    u_xlat23 = u_xlat3.y + u_xlat3.x;
    u_xlat23 = u_xlat3.x * u_xlat23;
    u_xlat23 = fract(u_xlat23);
    u_xlatb9 = u_xlat23>=u_xlat9.x;
    u_xlat9.x = u_xlatb9 ? 1.0 : float(0.0);
    u_xlat2.x = u_xlat9.x * u_xlat2.x;
    u_xlat3.x = u_xlat14.x * 0.103100002;
    u_xlat3.y = 0.58141005;
    u_xlat9.xz = fract(u_xlat3.xy);
    u_xlat3.xy = u_xlat9.zx + vec2(33.3300018, 33.3300018);
    u_xlat14.x = dot(u_xlat9.xz, u_xlat3.xy);
    u_xlat9.xz = u_xlat14.xx + u_xlat9.xz;
    u_xlat14.x = u_xlat9.z + u_xlat9.x;
    u_xlat14.x = u_xlat9.x * u_xlat14.x;
    u_xlat14.x = fract(u_xlat14.x);
    u_xlat14.x = u_xlat14.x + -0.5;
    u_xlat14.x = u_xlat14.x * u_xlat2.x;
    u_xlat14.x = u_xlat14.x * 0.119999997;
    u_xlat14.x = u_xlat21 * 0.0500000007 + u_xlat14.x;
    u_xlat2.x = u_xlat14.x + vs_TEXCOORD0.x;
    u_xlat2.y = vs_TEXCOORD0.y;
    u_xlat14.xy = u_xlat2.xy * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
    u_xlat2.xy = u_xlat14.xy * vec2(1.0, 0.699999988);
    u_xlat2.x = dot(u_xlat14.xy, u_xlat2.xy);
    u_xlat2.x = _Curve * u_xlat2.x + 1.0;
    u_xlat9.x = _Curve * 1.70000005 + 1.0;
    u_xlat2.x = u_xlat2.x / u_xlat9.x;
    u_xlat14.xy = u_xlat14.xy * u_xlat2.xx;
    u_xlat10.x = u_xlat14.y * 0.5;
    u_xlat2.xy = u_xlat14.xy * vec2(0.5, 0.5) + vec2(0.5, 0.5);
    u_xlat16_4.xyz = texture(_MainTex, u_xlat2.xy).xyz;
    u_xlatb21 = 0.0500000007<u_xlat0.x;
    if(u_xlatb21){
        u_xlat5.x = u_xlat7 * 0.00600000005;
        u_xlat10.y = u_xlat14.x * 0.5 + 0.5;
        u_xlat5.y = float(0.5);
        u_xlat5.z = float(0.0);
        u_xlat14.xy = u_xlat10.yx + u_xlat5.xy;
        u_xlat16_14.x = texture(_MainTex, u_xlat14.xy).x;
        u_xlat2.xy = u_xlat2.xy + (-u_xlat5.xz);
        u_xlat16_14.y = texture(_MainTex, u_xlat2.xy).z;
        u_xlat16_6.xy = u_xlat16_14.xy;
    } else {
        u_xlat16_6.xy = u_xlat16_4.xz;
    }
    u_xlat16_4.xz = u_xlat16_6.xy;
    u_xlat16_20 = dot(u_xlat16_4.xyz, vec3(0.300000012, 0.589999974, 0.109999999));
    u_xlat14.x = u_xlat7 * 0.5;
    u_xlat3.xz = (-u_xlat16_6.xy);
    u_xlat3.y = (-u_xlat16_4.y);
    u_xlat2.xyw = u_xlat3.xyz + vec3(u_xlat16_20);
    u_xlat3.xz = u_xlat14.xx * u_xlat2.xw + u_xlat16_6.xy;
    u_xlat3.y = u_xlat14.x * u_xlat2.y + u_xlat16_4.y;
    u_xlat1.yzw = u_xlat1.www * vec3(1.70000005, 3.0999999, 2.29999995) + u_xlat1.yzx;
    u_xlat14.xy = u_xlat1.yz * vec2(0.103100002, 0.109700002);
    u_xlat14.xy = fract(u_xlat14.xy);
    u_xlat8.xy = u_xlat14.yx + vec2(33.3300018, 33.3300018);
    u_xlat8.x = dot(u_xlat14.xy, u_xlat8.xy);
    u_xlat14.xy = u_xlat14.xy + u_xlat8.xx;
    u_xlat21 = u_xlat14.y + u_xlat14.x;
    u_xlat14.x = u_xlat14.x * u_xlat21;
    u_xlat21 = vs_TEXCOORD0.x * 20.0 + u_xlat2.z;
    u_xlat1.x = floor(u_xlat21);
    u_xlat1.xy = u_xlat1.xw * vec2(0.103100002, 0.109700002);
    u_xlat1.xy = fract(u_xlat1.xy);
    u_xlat15.xy = u_xlat1.yx + vec2(33.3300018, 33.3300018);
    u_xlat21 = dot(u_xlat1.xy, u_xlat15.xy);
    u_xlat1.xy = vec2(u_xlat21) + u_xlat1.xy;
    u_xlat21 = u_xlat1.y + u_xlat1.x;
    u_xlat14.y = u_xlat1.x * u_xlat21;
    u_xlat14.xy = fract(u_xlat14.xy);
    u_xlat16_6.xyz = max(u_xlat3.xyz, vec3(0.0, 0.0, 0.0));
    u_xlat16_6.xyz = sqrt(u_xlat16_6.xyz);
    u_xlat1.x = u_xlat14.x + -0.5;
    u_xlat8.x = u_xlat7 * 0.360000014 + 0.0179999992;
    u_xlat1.xyz = u_xlat1.xxx * u_xlat8.xxx + u_xlat16_6.xyz;
    u_xlat7 = (-u_xlat7) * 0.0500000007 + 1.0;
    u_xlatb7 = u_xlat14.y>=u_xlat7;
    u_xlat7 = u_xlatb7 ? 1.0 : float(0.0);
    u_xlat0.x = u_xlat0.x * u_xlat7;
    u_xlat0.xyw = u_xlat0.xxx * vec3(0.349999994, 0.349999994, 0.349999994) + u_xlat1.xyz;
    u_xlat1.x = _Static + -1.0;
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat8.xyz = u_xlat14.xxx * vec3(0.800000012, 0.800000012, 0.800000012) + (-u_xlat0.xyw);
    u_xlat16_6.xyz = u_xlat1.xxx * u_xlat8.xyz + u_xlat0.xyw;
    u_xlat16_6.xyz = clamp(u_xlat16_6.xyz, 0.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_6.xyz;
    u_xlat0.xy = vs_TEXCOORD0.xy * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
    u_xlat14.xy = abs(u_xlat0.xy) + vec2(-0.800000012, -0.800000012);
    u_xlat14.xy = max(u_xlat14.xy, vec2(0.0, 0.0));
    u_xlat14.xy = u_xlat14.xy * vec2(5.0, 5.0);
    u_xlat14.x = dot(u_xlat14.xy, u_xlat14.xy);
    u_xlat14.x = sqrt(u_xlat14.x);
    u_xlat14.x = u_xlat14.x + -0.819999993;
    u_xlat14.x = u_xlat14.x * 5.55555534;
    u_xlat14.x = clamp(u_xlat14.x, 0.0, 1.0);
    u_xlat21 = u_xlat14.x * -2.0 + 3.0;
    u_xlat14.x = u_xlat14.x * u_xlat14.x;
    u_xlat14.x = (-u_xlat21) * u_xlat14.x + 1.0;
    u_xlat1.xyz = u_xlat14.xxx * u_xlat16_6.xyz;
    u_xlat0.x = dot(abs(u_xlat0.xy), abs(u_xlat0.xy));
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat0.x = u_xlat0.x + -0.699999988;
    u_xlat0.x = u_xlat0.x * 1.66666675;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat7 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat7;
    u_xlat0.x = (-u_xlat0.x) * 0.219999999 + 1.0;
    u_xlat0.xyz = u_xlat0.xxx * u_xlat1.xyz;
    SV_Target0.xyz = u_xlat0.xyz * _Color.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
"// 6172 bytes of SPIR-V for Vulkan, which is not text"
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
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3 Xhlslcc_UnusedXunity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec2 in_TEXCOORD0;
out highp vec2 vs_TEXCOORD0;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
int u_xlati1;
vec4 u_xlat2;
void main()
{
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlati1 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat2 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati1 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati1] * u_xlat0.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati1 + 2)] * u_xlat0.zzzz + u_xlat2;
    gl_Position = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati1 + 3)] * u_xlat0.wwww + u_xlat2;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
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
uniform 	vec4 _Time;
uniform 	float _Static;
uniform 	float _Curve;
uniform 	mediump vec4 _Color;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec2 u_xlatb2;
vec4 u_xlat3;
vec4 u_xlat4;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
mediump vec3 u_xlat16_6;
float u_xlat7;
bool u_xlatb7;
vec3 u_xlat8;
vec3 u_xlat9;
bool u_xlatb9;
vec2 u_xlat10;
vec2 u_xlat14;
mediump vec2 u_xlat16_14;
vec2 u_xlat15;
mediump float u_xlat16_20;
float u_xlat21;
bool u_xlatb21;
float u_xlat23;
void main()
{
    u_xlat0.x = _Static;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat7 = u_xlat0.x * u_xlat0.x;
    u_xlat14.x = _Time.y * 0.0500000007;
    u_xlat14.x = fract(u_xlat14.x);
    u_xlat14.x = u_xlat14.x * 600.0;
    u_xlat1.w = floor(u_xlat14.x);
    u_xlat2.xyz = vs_TEXCOORD0.yxy * vec3(360.0, 544.0, 384.0);
    u_xlat1.xyz = floor(u_xlat2.xyz);
    u_xlat14.x = u_xlat1.w * 0.200000003;
    u_xlat14.x = floor(u_xlat14.x);
    u_xlat2.xyz = u_xlat1.xwx * vec3(0.103100002, 0.109700002, 0.370000005);
    u_xlat2.xy = fract(u_xlat2.xy);
    u_xlat3.xy = u_xlat2.yx + vec2(33.3300018, 33.3300018);
    u_xlat21 = dot(u_xlat2.xy, u_xlat3.xy);
    u_xlat2.xy = vec2(u_xlat21) + u_xlat2.xy;
    u_xlat21 = u_xlat2.y + u_xlat2.x;
    u_xlat21 = u_xlat2.x * u_xlat21;
    u_xlat21 = fract(u_xlat21);
    u_xlat21 = u_xlat21 + -0.5;
    u_xlat21 = u_xlat7 * u_xlat21;
    u_xlat3.xz = u_xlat14.xx * vec2(0.103100002, 0.103100002);
    u_xlat3.y = float(0.405890018);
    u_xlat3.w = float(0.998270035);
    u_xlat3 = fract(u_xlat3);
    u_xlat4 = u_xlat3.yxwz + vec4(33.3300018, 33.3300018, 33.3300018, 33.3300018);
    u_xlat2.x = dot(u_xlat3.xy, u_xlat4.xy);
    u_xlat2.xy = u_xlat2.xx + u_xlat3.xy;
    u_xlat9.x = u_xlat2.y + u_xlat2.x;
    u_xlat2.x = u_xlat2.x * u_xlat9.x;
    u_xlat2.x = fract(u_xlat2.x);
    u_xlatb2.y = u_xlat0.x>=0.300000012;
    u_xlat2.x = (-u_xlat2.x) + vs_TEXCOORD0.y;
    u_xlat23 = u_xlat0.x * 0.0500000007;
    u_xlatb2.x = u_xlat23>=abs(u_xlat2.x);
    u_xlat2.x = u_xlatb2.x ? float(1.0) : 0.0;
    u_xlat2.y = u_xlatb2.y ? float(1.0) : 0.0;
;
    u_xlat2.x = u_xlat2.x * u_xlat2.y;
    u_xlat9.x = (-u_xlat0.x) * 0.5 + 0.75;
    u_xlat23 = dot(u_xlat3.zw, u_xlat4.zw);
    u_xlat3.xy = vec2(u_xlat23) + u_xlat3.zw;
    u_xlat23 = u_xlat3.y + u_xlat3.x;
    u_xlat23 = u_xlat3.x * u_xlat23;
    u_xlat23 = fract(u_xlat23);
    u_xlatb9 = u_xlat23>=u_xlat9.x;
    u_xlat9.x = u_xlatb9 ? 1.0 : float(0.0);
    u_xlat2.x = u_xlat9.x * u_xlat2.x;
    u_xlat3.x = u_xlat14.x * 0.103100002;
    u_xlat3.y = 0.58141005;
    u_xlat9.xz = fract(u_xlat3.xy);
    u_xlat3.xy = u_xlat9.zx + vec2(33.3300018, 33.3300018);
    u_xlat14.x = dot(u_xlat9.xz, u_xlat3.xy);
    u_xlat9.xz = u_xlat14.xx + u_xlat9.xz;
    u_xlat14.x = u_xlat9.z + u_xlat9.x;
    u_xlat14.x = u_xlat9.x * u_xlat14.x;
    u_xlat14.x = fract(u_xlat14.x);
    u_xlat14.x = u_xlat14.x + -0.5;
    u_xlat14.x = u_xlat14.x * u_xlat2.x;
    u_xlat14.x = u_xlat14.x * 0.119999997;
    u_xlat14.x = u_xlat21 * 0.0500000007 + u_xlat14.x;
    u_xlat2.x = u_xlat14.x + vs_TEXCOORD0.x;
    u_xlat2.y = vs_TEXCOORD0.y;
    u_xlat14.xy = u_xlat2.xy * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
    u_xlat2.xy = u_xlat14.xy * vec2(1.0, 0.699999988);
    u_xlat2.x = dot(u_xlat14.xy, u_xlat2.xy);
    u_xlat2.x = _Curve * u_xlat2.x + 1.0;
    u_xlat9.x = _Curve * 1.70000005 + 1.0;
    u_xlat2.x = u_xlat2.x / u_xlat9.x;
    u_xlat14.xy = u_xlat14.xy * u_xlat2.xx;
    u_xlat10.x = u_xlat14.y * 0.5;
    u_xlat2.xy = u_xlat14.xy * vec2(0.5, 0.5) + vec2(0.5, 0.5);
    u_xlat16_4.xyz = texture(_MainTex, u_xlat2.xy).xyz;
    u_xlatb21 = 0.0500000007<u_xlat0.x;
    if(u_xlatb21){
        u_xlat5.x = u_xlat7 * 0.00600000005;
        u_xlat10.y = u_xlat14.x * 0.5 + 0.5;
        u_xlat5.y = float(0.5);
        u_xlat5.z = float(0.0);
        u_xlat14.xy = u_xlat10.yx + u_xlat5.xy;
        u_xlat16_14.x = texture(_MainTex, u_xlat14.xy).x;
        u_xlat2.xy = u_xlat2.xy + (-u_xlat5.xz);
        u_xlat16_14.y = texture(_MainTex, u_xlat2.xy).z;
        u_xlat16_6.xy = u_xlat16_14.xy;
    } else {
        u_xlat16_6.xy = u_xlat16_4.xz;
    }
    u_xlat16_4.xz = u_xlat16_6.xy;
    u_xlat16_20 = dot(u_xlat16_4.xyz, vec3(0.300000012, 0.589999974, 0.109999999));
    u_xlat14.x = u_xlat7 * 0.5;
    u_xlat3.xz = (-u_xlat16_6.xy);
    u_xlat3.y = (-u_xlat16_4.y);
    u_xlat2.xyw = u_xlat3.xyz + vec3(u_xlat16_20);
    u_xlat3.xz = u_xlat14.xx * u_xlat2.xw + u_xlat16_6.xy;
    u_xlat3.y = u_xlat14.x * u_xlat2.y + u_xlat16_4.y;
    u_xlat1.yzw = u_xlat1.www * vec3(1.70000005, 3.0999999, 2.29999995) + u_xlat1.yzx;
    u_xlat14.xy = u_xlat1.yz * vec2(0.103100002, 0.109700002);
    u_xlat14.xy = fract(u_xlat14.xy);
    u_xlat8.xy = u_xlat14.yx + vec2(33.3300018, 33.3300018);
    u_xlat8.x = dot(u_xlat14.xy, u_xlat8.xy);
    u_xlat14.xy = u_xlat14.xy + u_xlat8.xx;
    u_xlat21 = u_xlat14.y + u_xlat14.x;
    u_xlat14.x = u_xlat14.x * u_xlat21;
    u_xlat21 = vs_TEXCOORD0.x * 20.0 + u_xlat2.z;
    u_xlat1.x = floor(u_xlat21);
    u_xlat1.xy = u_xlat1.xw * vec2(0.103100002, 0.109700002);
    u_xlat1.xy = fract(u_xlat1.xy);
    u_xlat15.xy = u_xlat1.yx + vec2(33.3300018, 33.3300018);
    u_xlat21 = dot(u_xlat1.xy, u_xlat15.xy);
    u_xlat1.xy = vec2(u_xlat21) + u_xlat1.xy;
    u_xlat21 = u_xlat1.y + u_xlat1.x;
    u_xlat14.y = u_xlat1.x * u_xlat21;
    u_xlat14.xy = fract(u_xlat14.xy);
    u_xlat16_6.xyz = max(u_xlat3.xyz, vec3(0.0, 0.0, 0.0));
    u_xlat16_6.xyz = sqrt(u_xlat16_6.xyz);
    u_xlat1.x = u_xlat14.x + -0.5;
    u_xlat8.x = u_xlat7 * 0.360000014 + 0.0179999992;
    u_xlat1.xyz = u_xlat1.xxx * u_xlat8.xxx + u_xlat16_6.xyz;
    u_xlat7 = (-u_xlat7) * 0.0500000007 + 1.0;
    u_xlatb7 = u_xlat14.y>=u_xlat7;
    u_xlat7 = u_xlatb7 ? 1.0 : float(0.0);
    u_xlat0.x = u_xlat0.x * u_xlat7;
    u_xlat0.xyw = u_xlat0.xxx * vec3(0.349999994, 0.349999994, 0.349999994) + u_xlat1.xyz;
    u_xlat1.x = _Static + -1.0;
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat8.xyz = u_xlat14.xxx * vec3(0.800000012, 0.800000012, 0.800000012) + (-u_xlat0.xyw);
    u_xlat16_6.xyz = u_xlat1.xxx * u_xlat8.xyz + u_xlat0.xyw;
    u_xlat16_6.xyz = clamp(u_xlat16_6.xyz, 0.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_6.xyz;
    u_xlat0.xy = vs_TEXCOORD0.xy * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
    u_xlat14.xy = abs(u_xlat0.xy) + vec2(-0.800000012, -0.800000012);
    u_xlat14.xy = max(u_xlat14.xy, vec2(0.0, 0.0));
    u_xlat14.xy = u_xlat14.xy * vec2(5.0, 5.0);
    u_xlat14.x = dot(u_xlat14.xy, u_xlat14.xy);
    u_xlat14.x = sqrt(u_xlat14.x);
    u_xlat14.x = u_xlat14.x + -0.819999993;
    u_xlat14.x = u_xlat14.x * 5.55555534;
    u_xlat14.x = clamp(u_xlat14.x, 0.0, 1.0);
    u_xlat21 = u_xlat14.x * -2.0 + 3.0;
    u_xlat14.x = u_xlat14.x * u_xlat14.x;
    u_xlat14.x = (-u_xlat21) * u_xlat14.x + 1.0;
    u_xlat1.xyz = u_xlat14.xxx * u_xlat16_6.xyz;
    u_xlat0.x = dot(abs(u_xlat0.xy), abs(u_xlat0.xy));
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat0.x = u_xlat0.x + -0.699999988;
    u_xlat0.x = u_xlat0.x * 1.66666675;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat7 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat7;
    u_xlat0.x = (-u_xlat0.x) * 0.219999999 + 1.0;
    u_xlat0.xyz = u_xlat0.xxx * u_xlat1.xyz;
    SV_Target0.xyz = u_xlat0.xyz * _Color.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" }
"// 6476 bytes of SPIR-V for Vulkan, which is not text"
}
}
}
}
}